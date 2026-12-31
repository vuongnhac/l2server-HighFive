using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>
/// Lucky pigs hide in their territories. Four times a game day every maker rolls a number; the pigs that hit it show themselves, eat the adena
/// thrown to them, grow or shrink, and leave a wingless pig behind whose prize depends on their size.
/// </summary>
internal sealed class LuckyPig:LongTimeEvent
{
    const int PRIZE=2502,PRIZE_HIGH=2503,FIREWORK=5758,SOUL_UNLEASH=6037,ENLARGE=23325,REDUCE=23326,CAST_TIME=2000;
    const int ADENA=57,LOOK_RANGE=500,MIN_PILE=900,EAT_RANGE=60,FULL=10,TALKS=3,BIG=5,STEP=2,THINK=2000,LOOK_EVERY=5,LIFE=600000,TRIES=3,DAY=4*3600*1000;
    static readonly int[] pigs=[2501,18665,18664];
    /// <summary>Minutes of the game day at which the pigs roll, told to them five seconds later.</summary>
    static readonly int[] hours=[70,430,790,1150];
    static readonly int[] crystals=[14678,14679,14680];
    static readonly int[][] small=[[8755],[5577,5578,5579],[9552,9553,9554,9555,9556,9557]];
    static readonly string[] clocks=["ROLL","THINK","LOOK_NOW","HUNGRY","DESPAWN"];
    sealed class Pig(Npc npc)
    {
        internal readonly Npc Npc=npc;
        /// <summary>Piles it could not reach.</summary>
        internal readonly HashSet<int> Failed=[];
        internal bool Seen,Gone,Strolls;
        internal int Piles,Size,Step,Goal,Ticks;
        internal bool Out=>Seen&&!Gone;
    }
    readonly Dictionary<int,Pig> all=[];
    public LuckyPig()
    {
        addSpawnId(pigs);addFirstTalkId(pigs);addMoveFinishedId(pigs);addKillId(pigs);addAttackId(PRIZE,PRIZE_HIGH);addKillId(PRIZE,PRIZE_HIGH);
    }
    static IEnumerable<SpawnTemplate> Makers()=>SpawnData.getInstance().getSpawns().Where(t=>t.getGroups().Any(g=>g.getSpawns().Any(e=>pigs.Contains(e.getId()))));
    static SpawnTemplate? MakerOf(Npc n)=>n.getSpawn()?.getNpcSpawnTemplate()?.getSpawnTemplate();
    protected override void startEvent()
    {
        base.startEvent();
        foreach(var maker in Makers().ToArray())maker.spawnAll(null);
        startScriptTimer("ROLL",NextRoll(),false);
    }
    protected override void stopEvent()
    {
        base.stopEvent();
        foreach(string clock in clocks)cancelScriptTimers(clock);
        foreach(var pig in all.Values)pig.Gone=true;
        all.Clear();
        foreach(var maker in Makers().ToArray())maker.despawnAll();
    }
    static long NextRoll()
    {
        long now=GameTimeTaskManager.getInstance().getGameTicks()*100L%DAY;
        const long minute=DAY/(24*60);
        long next=hours.Select(h=>h*minute).Where(at=>at>now).DefaultIfEmpty(hours[0]*minute+DAY).First();
        return next-now+5000;
    }
    public override void onSpawn(Npc npc)
    {
        npc.setInvisible(true);npc.disableCoreAI(true);npc.setRandomWalking(false);npc.setAutoAttackable(false);npc.setInvul(true);npc.setCanReturnToSpawnPoint(false);npc.setWalking();
        all[npc.ObjectId]=new(npc);
    }
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(player==null||npc==null||all.GetValueOrDefault(npc.ObjectId) is not {} pig)return null;
        switch(@event)
        {
            case "hello":return pig.Out?"luckpi_001.html":null;
            case "secret":return pig.Out?"luckpi_002.html":null;
            case "stop":
                if(!pig.Out)return null;
                if(pig.Piles<TALKS)return "luckpi_003.html";
                pig.Gone=true;Pop(pig,NpcStringId.LUCKY_NO_MORE_ADENA_OH_I_M_SO_HEAVY);return null;
            case "gm_wake":if(player.isGM())Reveal(pig);return null;
            case "gm_roll":
                if(!player.isGM())return null;
                if(MakerOf(npc) is {} maker)Roll(maker,player);else player.sendMessage("LuckyPig: this pig has no maker.");
                return null;
            default:return null;
        }
    }
    public override void onTimerEvent(string @event,Npc? npc,Player? player)
    {
        if(!isEventPeriod())return;
        if(@event=="ROLL"){startScriptTimer("ROLL",NextRoll(),false);Roll(null,null);return;}
        if(npc==null||all.GetValueOrDefault(npc.ObjectId) is not {Out:true} pig)return;
        switch(@event)
        {
            case "THINK":
                pig.Ticks++;
                if(pig.Goal!=0){if(!npc.isMoving())Eat(pig);}
                else if(npc.getAI().getIntention()==Intention.FOLLOW){if(pig.Ticks%LOOK_EVERY==0)SeekAdena(pig);}
                else Think(pig);
                break;
            case "LOOK_NOW":Think(pig);break;
            case "HUNGRY":npc.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.LUCKY_I_WANT_TO_EAT_ADENA_GIVE_IT_TO_ME);break;
            case "DESPAWN":Vanish(pig);break;
        }
    }
    /// <summary>Takes a pig out of sight without a corpse. It must be born invisible the next time.</summary>
    void Vanish(Pig pig)
    {
        pig.Gone=true;all.Remove(pig.Npc.ObjectId);
        foreach(string clock in clocks)cancelScriptTimer(clock,pig.Npc,null);
        pig.Npc.setInvisible(true);pig.Npc.deleteMe();
    }
    public override string? onFirstTalk(Npc npc,Player player)
    {
        if(all.GetValueOrDefault(npc.ObjectId) is not {Gone:false} pig)return null;
        if(pig.Seen)return "luckpi_001.html";
        if(!player.isGM())return null;
        return $"<html><body>Lucky Pig (GM)<br>Maker: {MakerOf(npc)?.getName()??"none"}<br>Piles {pig.Piles}, size {pig.Size}<br>"
            +"<a action=\"bypass -h Script LuckyPig gm_wake\">Wake this pig now</a><br><a action=\"bypass -h Script LuckyPig gm_roll\">Roll this maker now</a><br></body></html>";
    }
    public override void onMoveFinished(Npc npc)
    {
        if(all.GetValueOrDefault(npc.ObjectId) is not {Out:true} pig)return;
        bool first=pig.Strolls;pig.Strolls=false;
        if(pig.Goal!=0)Eat(pig);else if(first)Think(pig);
    }
    /// <summary>The wingless pig gives up everything at the first blow.</summary>
    public override void onAttack(Npc npc,Player attacker,int damage,bool isSummon,Skill? skill){if(!npc.isDead())npc.doDie(attacker);}
    public override void onKill(Npc npc,Player? killer,bool isSummon)
    {
        if(all.GetValueOrDefault(npc.ObjectId) is {} pig)
        {
            bool prize=pig.Out;pig.Gone=true;all.Remove(npc.ObjectId);npc.setInvisible(true);
            if(prize)Prize(npc.getLocation(),npc.getLevel(),pig.Size);
            return;
        }
        var kept=npc.getVariables();int level=kept.getInt("LEVEL",0),size=kept.getInt("SIZE",0);
        if(level==0||kept.getInt("DONE",0)!=0)return;
        kept.set("DONE",1);int grade=level==52?0:level==70?1:2;
        if(size>=BIG)Scatter(npc,crystals[grade],1);else Scatter(npc,getRandomEntry(small[grade]),size>=STEP?2:1);
    }
    void Roll(SpawnTemplate? only,Player? gm)
    {
        var numbers=new Dictionary<SpawnTemplate,int>();
        foreach(var pig in all.Values.ToArray())
        {
            if(!pig.Npc.isSpawned()){all.Remove(pig.Npc.ObjectId);continue;}
            if(MakerOf(pig.Npc) is not {} maker||only!=null&&maker!=only||pig.Seen||pig.Gone)continue;
            int rate=pig.Npc.getParameters().getInt("RandRate",0);if(rate<=0)continue;
            // One number for the maker, 0 to rate-1, against 1 to rate of each pig: the odds of the original.
            if(!numbers.TryGetValue(maker,out int number))numbers[maker]=number=getRandom(rate);
            int mine=getRandom(rate)+1;
            gm?.sendMessage($"LuckyPig: {maker.getName()} rolled {number}, pig {pig.Npc.ObjectId} rolled {mine}");
            if(mine==number)Reveal(pig);
        }
    }
    void Reveal(Pig pig)
    {
        if(pig.Seen||pig.Gone)return;
        var npc=pig.Npc;pig.Seen=pig.Strolls=true;npc.setInvisible(false);
        int? Region(WorldObject o)=>MapRegionData.getInstance().getMapRegion(o.X,o.Y)?.LocId;
        var shout=new NpcSay(npc,ChatType.NPC_SHOUT,NpcStringId.LUCKY_I_M_LUCKY_THE_SPIRIT_THAT_LOVES_ADENA);
        foreach(var p in World.getPlayers())if(p.InstanceId==npc.InstanceId&&Region(p)==Region(npc))p.sendPacket(shout);
        npc.setWalking();
        startScriptTimer("THINK",THINK,npc,true);startScriptTimer("HUNGRY",10000,npc,false);startScriptTimer("DESPAWN",LIFE,npc,false);
        if(Stroll(npc) is {} to)npc.getAI().setIntentionMoveTo(to);else{pig.Strolls=false;Think(pig);}
    }
    static Location? Stroll(Npc npc)
    {
        for(int i=0;i<TRIES;i++)
        {
            int most=NpcConfig.MAX_DRIFT_RANGE,dx=getRandom(most*2),dy=getRandom(dx,most*2);dy=(int)Math.Sqrt((double)dy*dy-(double)dx*dx);
            int x=npc.X+dx-most,y=npc.Y+dy-most;
            if(npc.getSpawn()?.isInsideSpawnTerritory(x,y)==false)continue;
            var at=GeoEngine.getInstance().getValidLocation(npc.X,npc.Y,npc.Z,x,y,npc.Z,npc.InstanceId);
            if(npc.getSpawn()?.isInsideSpawnTerritory(at.getX(),at.getY())!=false)return new(at.getX(),at.getY(),at.getZ());
        }
        return null;
    }
    static void Think(Pig pig){if(!SeekAdena(pig))SeekPlayer(pig);}
    static bool SeekAdena(Pig pig)
    {
        if(pig.Gone||pig.Goal!=0)return true;
        var npc=pig.Npc;pig.Failed.RemoveWhere(id=>World.findObject(id) is not {Present:true});
        var best=World.getVisibleObjectsInRange<DroppedItem>(npc,LOOK_RANGE).Where(i=>i.getId()==ADENA&&i.getCount()>=MIN_PILE&&i.Unclaimed&&!pig.Failed.Contains(i.ObjectId)).MinBy(i=>npc.calculateDistance3D(i));
        if(best==null)return false;
        pig.Goal=best.ObjectId;npc.setRunning();npc.getAI().setIntentionMoveTo(best.getLocation());return true;
    }
    static void SeekPlayer(Pig pig)
    {
        var npc=pig.Npc;if(npc.getAI().getIntention()==Intention.FOLLOW)return;
        if(World.getVisibleObjectsInRange<Player>(npc,npc.getAggroRange()).Where(p=>!p.isInvisible()&&!p.isDead()).MinBy(p=>npc.calculateDistance3D(p)) is not {} friend)return;
        npc.setRunning();npc.getAI().setIntentionFollow(friend);
    }
    void Eat(Pig pig)
    {
        int id=pig.Goal;pig.Goal=0;pig.Npc.setWalking();
        // Somebody else may have been faster; what lies out of reach is left alone while it lies there.
        if(World.findObject(id) is not DroppedItem {Present:true} pile)return;
        if(pig.Npc.calculateDistance3D(pile)>EAT_RANGE){pig.Failed.Add(id);return;}
        pile.EatenBy(pig.Npc);Fed(pig);
    }
    void Fed(Pig pig)
    {
        var npc=pig.Npc;pig.Piles++;npc.getAI().setIntentionActive();npc.setWalking();
        if(pig.Piles>=FULL){pig.Gone=true;Pop(pig,NpcStringId.LUCKY_I_M_FULL_THANKS_FOR_THE_YUMMY_ADENA_OH_I_M_SO_HEAVY);return;}
        int luck=getRandom(100);if(luck==99){Think(pig);return;}
        bool good=luck<50;pig.Size+=good?1:-1;
        int step=pig.Size>=BIG?2:pig.Size>=STEP?1:0,skill=step>pig.Step?ENLARGE:step<pig.Step?REDUCE:good?FIREWORK:SOUL_UNLEASH;pig.Step=step;
        bool slow=skill is ENLARGE or REDUCE;
        npc.broadcastPacket(new MagicSkillUse(npc,npc,skill,1,slow?CAST_TIME:0,0));npc.broadcastSay(ChatType.NPC_GENERAL,good?NpcStringId.YUMMY_THANKS_LUCKY:NpcStringId.GRRRR_YUCK);
        if(slow)startScriptTimer("LOOK_NOW",CAST_TIME,npc,false);else Think(pig);
    }
    void Pop(Pig pig,NpcStringId words)
    {
        var npc=pig.Npc;npc.broadcastSay(ChatType.NPC_GENERAL,words);
        var at=npc.getLocation();int level=npc.getLevel();Vanish(pig);Prize(at,level,pig.Size);
    }
    static void Prize(Location at,int level,int size)
    {
        if(addSpawn(size>=BIG?PRIZE_HIGH:PRIZE,at.getX(),at.getY(),at.getZ()+20,0,false,LIFE) is not {} prize)return;
        prize.setRandomWalking(false);prize.disableCoreAI(true);prize.getVariables().set("LEVEL",level);prize.getVariables().set("SIZE",size);
        prize.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.OH_MY_WINGS_DISAPPEARED_ARE_YOU_GONNA_HIT_ME_IF_YOU_HIT_ME_I_LL_THROW_UP_EVERYTHING_THAT_I_ATE);
    }
    static void Scatter(Npc from,int item,int count)
    {
        bool pile=ItemData.getInstance().getTemplate(item)?.isStackable()==true;
        for(int i=pile?count:1;i<=count;i++)_=new DroppedItem(from,item,pile?count:1,null,false);
    }
}
