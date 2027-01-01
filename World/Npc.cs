using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

internal enum Kind {Monster,Attackable}
internal sealed class AggroInfo(Creature attacker)
{
    public long Hate,Damage;
    public Creature getAttacker()=>attacker;
    public long getHate()=>Hate;
    public long getDamage()=>Damage;
}
internal class Npc:Creature
{
    internal Species T;
    internal SpawnPoint? Point;
    internal StatSet Params;
    internal readonly Dictionary<Creature,AggroInfo> Hate=[];
    internal readonly HashSet<Creature> Seen=[];
    internal long LastDamaged,SpawnTime;
    internal int KillDelay=2500;
    internal int Spoiler;
    /// <summary>What the spoiled corpse still holds.</summary>
    internal virtual (int Id,long Count)[]? Sweep {get;set;}
    /// <summary>A chest opened with a key gives its treasure and no experience.</summary>
    internal virtual bool Unlocked {get;set;}
    long rots;
    /// <summary>Milliseconds until the corpse vanishes.</summary>
    internal virtual long CorpseLeft=>rots-GameWorld.Now;
    /// <summary>The seed someone tries to sow here, who does, whether it took root and the fruit it bears.</summary>
    internal Seed? Seed;
    internal int Seeder;
    internal bool Sown;
    internal (int Id,long Count)? Crop;
    internal double Overhit;
    internal bool Summoned,Removed;
    /// <summary>For those who pass for players: murders weigh on them, they fall off their mount, collect what their prey leaves and load shots.</summary>
    internal int Karma;
    public int getKarma()=>Karma;
    bool thrown;
    internal bool Rides=>T.Look is {MountType:>0}&&!thrown;
    internal readonly List<DroppedItem> Spoils=[];
    internal bool SoulLit,SpiritLit;
    internal void Dismount(){if(Rides)Saddle(true);}
    internal void Remount(){if(thrown)Saddle(false);}
    void Saddle(bool off){thrown=off;broadcastPacket(Fakes.Saddle(this));broadcastInfo();}
    /// <summary>Harmful skills cannot be aimed at it (EventMonster).</summary>
    internal bool SkillProof;
    /// <summary>What players' quests noted on this unit, the same for everyone who meets it.</summary>
    internal readonly Dictionary<string,object> QuestVars=[];
    internal readonly HashSet<HighFiveQuests.Player> QuestHelpers=[];
    string? title;
    bool coreDisabled,canReturn=true,randomWalk,decayed,busy,seesSilent,autoAttackable=true,raidMinion,noReward;
    /// <summary>How strongly its weapon shines.</summary>
    int glow;
    int displayEffect,scriptValue,leftHand,rightHand;
    double? radius,height;
    Npc? leader;
    WorldObject? summoner;
    MinionList? minions;
    readonly List<Npc> summoned=[];
    readonly NpcVariables variables=new();
    ScheduledFuture? despawnTask;
    internal ScheduledFuture? DecayTask;
    /// <summary>Whether a killing blow may take all its health at once, and whether its followers come with it.</summary>
    internal bool Lethalable=true,Escorted=true;
    public void setLethalable(bool v)=>Lethalable=v;
    public void enableMinions(bool v)=>Escorted=v;

    public Npc(Species species)
    {
        T=species;ObjectId=GameWorld.Current.NextId();
        Params=new(species.getParameters());
        randomWalk=species.RandomWalk&&species.CanMove;
        setUndying(species.Undying);
        foreach(var (id,level) in species.SkillRows)
            if(SkillData.getInstance().getSkill(id,level) is {} s)addSkill(s);
        base.setCurrentHp(getMaxHp());setCurrentMp(getMaxMp());
        Brain=new NpcAI(this);
    }
    public override int getId()=>T.Id;
    public int getNpcId()=>T.Id;
    public int getDisplayId()=>T.Display;
    public Species getTemplate()=>T;
    public StatSet getParameters()=>Params;
    public override string getName()=>T.Name;
    protected virtual string ShownName=>"";
    /// <summary>Whether a player notices this unit at all.</summary>
    internal virtual bool ShownTo(Player p)=>true;
    /// <summary>Whether it decides for itself what to do.</summary>
    internal virtual bool Thinks=>true;
    public Creature? getMostDamager()=>Hate.Values.MaxBy(i=>i.Damage)?.getAttacker().asPlayer();
    public string getTitle()=>title??T.Title;
    public void setTitle(string value){title=value;if(Present)broadcastInfo();}
    public override int getLevel()=>T.Level;
    /// <summary>A people players belong to, or a value equal to none of them for other creatures.</summary>
    public Race getRace()=>Enum.TryParse(T.Race,out Race race)?race:(Race)(-1);
    public bool staysInSpawnLoc()=>Point is {} s&&s.getX()==X&&s.getY()==Y;
    public Location getPointInRange(int least,int most)
    {
        if(most==0||most<least)return new(X,Y,Z);
        int radius=Rnd.get(least,most);double angle=Rnd.nextDouble()*2*Math.PI;
        return new((int)(X+radius*Math.Cos(angle)),(int)(Y+radius*Math.Sin(angle)),Z);
    }
    public bool canBeAttacked()=>NpcConfig.ALT_ATTACKABLE_NPCS;
    public virtual void unSummon(Player? owner)=>deleteMe();
    public virtual Player? getOwner()=>null;
    public bool showBuyWindow(Player p,int list)=>BuyList.Show(this,p,list);
    // Cubes of the block checker game. Red cubes glow; whoever hits one of the other colour turns it.
    const int RED=0x53;
    int color;
    public void setRed(bool red)=>color=red?RED:0;
    public int getColorEffect()=>color;
    public void changeColor(Player by,ArenaParticipantsHolder holder,int team)
    {
        var game=holder.getEvent();
        color=color==RED?0:RED;broadcastInfo();
        game.increasePlayerPoints(by,team);
        int left=(int)((game.getStarterTime()-GameWorld.Millis)/1000);
        bool red=game.getHolder().getRedPlayers().Contains(by);
        game.getHolder().broadCastPacketToTeam(new ExCubeGameChangePoints(left,game.getBluePoints(),game.getRedPoints()));
        game.getHolder().broadCastPacketToTeam(new ExCubeGameExtendedChangePoints(left,game.getBluePoints(),game.getRedPoints(),red,by,game.getPlayerPoints(by,red)));
        int roll=Rnd.get(100);
        if(roll>69)game.addNewDrop(new DroppedItem(this,roll<=84?13787:13788,1,null,false));
    }
    public override double getCollisionRadius()=>radius??T.Radius;
    public override double getCollisionHeight()=>height??T.Height;
    public void setCollisionRadius(double v)=>radius=v;
    public void setCollisionHeight(double v)=>height=v;
    public void setLHandId(int id){leftHand=id;if(Present)broadcastInfo();}
    public void setRHandId(int id){rightHand=id;if(Present)broadcastInfo();}
    public int getRightHandItem()=>rightHand;
    // The level is the creature's own: a pet outgrows its species.
    double Accuracy=>Math.Sqrt(T.Dex)*6+getLevel()+(getLevel()>77?getLevel()-76:0)+Math.Max(0,getLevel()-69);
    double Evasion=>Math.Sqrt(T.Dex)*6+getLevel()+(getLevel()>69?getLevel()-67:0);
    /// <summary>One of the stronger monsters the settings allow.</summary>
    internal bool Champion;
    public override double BaseStat(string stat)=>Champion?Plain(stat)*Champions.Stat(stat):Plain(stat);
    double Plain(string stat)=>stat switch
    {
        "maxHp"=>T.Hp*Times(stat),"maxMp"=>T.MaxMp*Times(stat),"pAtk"=>T.Power*Times(stat)*(isRaid()?NpcConfig.RAID_PATTACK_MULTIPLIER:1),"mAtk"=>T.MagicPower*Times(stat)*(isRaid()?NpcConfig.RAID_MATTACK_MULTIPLIER:1),
        "pDef"=>T.Defense*Times(stat)*(isRaid()?NpcConfig.RAID_PDEFENCE_MULTIPLIER:1),"mDef"=>T.MagicDefense*Times(stat)*(isRaid()?NpcConfig.RAID_MDEFENCE_MULTIPLIER:1),
        "pAtkSpd"=>T.Speed,"mAtkSpd"=>NpcConfig.NPC_SPEEDS_WITHOUT_STAT_BONUS?T.CastSpeed:T.CastSpeed*GearData.Bonus("WIT",T.Wit),"runSpd"=>T.Run*Nimble,"walkSpd"=>T.Walk*Nimble,"regHp"=>T.HpRegen,"regMp"=>T.MpRegen,
        "accCombat"=>Accuracy,"rEvas"=>Evasion,
        "critRate"=>T.Critical*10*GearData.Bonus("DEX",T.Dex),"mCritRate"=>10*GearData.Bonus("WIT",T.Wit),
        "fireRes"=>T.Resistances[0],"waterRes"=>T.Resistances[1],"windRes"=>T.Resistances[2],"earthRes"=>T.Resistances[3],"holyRes"=>T.Resistances[4],"darkRes"=>T.Resistances[5],_=>0
    };
    double Times(string stat)=>NpcStatMultipliersConfig.Of(T.Kind,stat);
    /// <summary>Dexterity makes nobody here faster, unless the settings want it.</summary>
    double Nimble=>NpcConfig.NPC_SPEEDS_WITHOUT_STAT_BONUS?1:GearData.Bonus("DEX",T.Dex);
    public override bool isNpc()=>true;
    public override bool isAttackable()=>T.Hostile||T.Kind is "FriendlyMob" or "Guard" or "Defender" or "FortCommander" or "FeedableBeast" or "TamedBeast" or "L2Monster" or "Block";
    public override bool isMonster()=>T.Hostile||T.Kind is "FeedableBeast" or "L2Monster";
    public override bool isRaid()=>T.Kind is "RaidBoss" or "GrandBoss";
    public bool isGrandBoss()=>T.Kind=="GrandBoss";
    public override bool isRaidMinion()=>raidMinion||leader?.isRaid()==true;
    public void setIsRaidMinion(bool v)=>raidMinion=v;
    public bool isTargetable()=>T.Targetable;
    /// <summary>Whether players may strike this unit.</summary>
    public bool IsEnemy=>(isMonster()||autoForced)&&T.Attackable;
    bool autoForced;
    public void setAutoAttackable(bool v){autoAttackable=v;autoForced=v;if(Present)broadcastInfo();}
    /// <summary>Things that are fought over rather than fighting: who may strike, and what follows.</summary>
    internal Func<Player,bool>? Prey;
    internal Action? Fallen,Wounded;
    /// <summary>Characters this defender never turns on, and the clan whose crest it wears.</summary>
    internal HashSet<int>? Allied;
    internal int CrestClan;
    /// <summary>The team whose glow it wears.</summary>
    internal Team Side;
    internal int Toughness=1;
    public virtual bool isAutoAttackable(Creature? by)=>T.Look!=null&&isMonster()?Fakes.Fair(this,by):Prey!=null?by?.asPlayer() is {} foe&&Prey(foe):T.Kind=="Defender"?by?.isPlayable()==true&&by.asPlayer() is {} raider&&raider.IsBesieger(this):T.Kind=="Guard"&&Factions.On&&by?.asPlayer() is {} side&&Factions.Hunts(this,side)||(T.Kind=="Block"?by is not Player p||p.getBlockCheckerArena()>-1:T.Kind=="FriendlyNpc"?autoAttackable&&by?.isPlayable()!=true&&by is not Npc{T.Kind:"FriendlyNpc"}:IsEnemy&&autoAttackable);
    public bool isAggressive()=>(T.Aggro>0||T.Kind=="FestivalMonster")&&isAttackable();
    public int getAggroRange()=>Math.Min((int)(T.AggroRange*NpcStatMultipliersConfig.Of(T.Kind,"aggro")),T.Kind=="Monster"?NpcConfig.MAX_AGGRO_RANGE:int.MaxValue);
    public string getAiType()=>T.AiType;
    public bool isBusy()=>busy;
    public void setBusy(bool v)=>busy=v;

    public SpawnPoint? getSpawn()=>Point;
    public void setSpawn(SpawnPoint? p)=>Point=p;
     
    public bool isDecayed()=>decayed;
    public void setDecayed(bool v)=>decayed=v;
    public NpcVariables getVariables()=>variables;
    public bool isScriptValue(int v)=>scriptValue==v;
    public int getScriptValue()=>scriptValue;
    public void setScriptValue(int v)=>scriptValue=v;
    public bool isCoreAIDisabled()=>coreDisabled;
    public void disableCoreAI(bool v)=>coreDisabled=v;
    public bool isRandomWalkingEnabled()=>randomWalk;
    public void setRandomWalking(bool v)=>randomWalk=v;
    bool gestures=true;
    public void setRandomAnimation(bool v)=>gestures=v;
    long nextGesture;
    /// <summary>Somebody with nothing to do stretches or looks about from time to time.</summary>
    internal void Fidget(long now)
    {
        int low=isAttackable()?GeneralConfig.MIN_MONSTER_ANIMATION:GeneralConfig.MIN_NPC_ANIMATION,high=isAttackable()?GeneralConfig.MAX_MONSTER_ANIMATION:GeneralConfig.MAX_NPC_ANIMATION;
        if(high<=0||!gestures||isGrandBoss()||T.AiType=="CORPSE"||T.Look!=null||this is Summon)return;
        if(nextGesture==0){nextGesture=now+Rnd.get(low,high)*1000L;return;}
        if(now<=nextGesture)return;
        nextGesture=now+Rnd.get(low,high)*1000L;
        if(!isDead()&&!isInCombat()&&!isMoving()&&!Effects.Has(EffectFlag.STUNNED|EffectFlag.SLEEP|EffectFlag.PARALYZED))broadcastPacket(new SocialAction(ObjectId,Rnd.get(2,3)));
    }
    /// <summary>The first command channel large enough at a raid boss, which has the right to the loot as long as it fights on.</summary>
    HighFiveQuests.CommandChannel? finders;
    long foughtAt;
    internal HighFiveQuests.CommandChannel? Finders=>finders!=null&&GameWorld.Now-foughtAt<=PlayerConfig.LOOT_RAIDS_PRIVILEGE_INTERVAL+10000?finders:null;
    void Found(Creature who)
    {
        if(!isRaid()||leader!=null||who.asPlayer()?.Q.Group?.Channel is not {} channel||channel.getMemberCount()<PlayerConfig.LOOT_RAIDS_PRIVILEGE_CC_SIZE)return;
        if(Finders is not {} first)
        {
            finders=channel;
            foreach(var m in channel.Teams.SelectMany(t=>t.Members))GameWorld.Current.Of(m)?.Post(Wired.Plain(ServerPackets.SAY2,0,16,"",-1,"You have looting rights!"));
        }
        else if(first!=channel)return;
        foughtAt=GameWorld.Now;
    }
    public bool canReturnToSpawnPoint()=>canReturn;
    public void setCanReturnToSpawnPoint(bool v)=>canReturn=v;
    public bool isSeeThroughSilentMove()=>seesSilent;
    public void setSeeThroughSilentMove(bool v)=>seesSilent=v;
    public void setOnKillDelay(int ms)=>KillDelay=ms;
    public void setMustRewardExpSp(bool v)=>noReward=!v;
    public bool isShowSummonAnimation()=>Summoned;
    public void setShowSummonAnimation(bool v)=>Summoned=v;
    public int getDisplayEffect()=>displayEffect;
    public void setDisplayEffect(int v)
    {
        displayEffect=v;
        if(Present)broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_CHANGE_NPC_STATE,ObjectId,v)));
    }
    public override bool isMovementDisabled()=>base.isMovementDisabled()||!T.CanMove;
    public bool isWalker()=>WalkingManager.getInstance().IsWalker(this);
    public Npc? getLeader()=>leader;
    public void setLeader(Npc? n)=>leader=n;
    public bool isMinion()=>leader!=null;
    public MinionList getMinionList()=>minions??=new(this);
    public bool hasMinions()=>minions is {}&&minions.countSpawnedMinions()>0;
    public WorldObject? getSummoner()=>summoner;
    public void setSummoner(WorldObject? o){summoner=o;if(o is Npc n)n.summoned.Add(this);}
    public List<Npc> getSummonedNpcs(){summoned.RemoveAll(n=>n.Removed);return [..summoned];}
    public int getSummonedNpcCount()=>getSummonedNpcs().Count;
    public Npc? getSummonedNpc(int objectId)=>getSummonedNpcs().Find(n=>n.ObjectId==objectId);
    public bool isInMySpawnGroup(Npc other)=>Point?.Group!=null&&other.Point?.Group==Point.Group;
    public bool isInMyClan(Npc other)=>T.Clans.Contains("ALL")||other.T.Clans.Contains("ALL")||T.Clans.Intersect(other.T.Clans).Any();

    // Hate
    public ICollection<Creature> getAttackByList()=>Hate.Keys;
    public Dictionary<Creature,AggroInfo> getAggroList()=>Hate;
    public override bool isInCombat()=>Hate.Count>0&&(getAI().getIntention() is Intention.ATTACK or Intention.CAST||GameWorld.Now-LastDamaged<15000);
    public virtual void addDamageHate(Creature? who,long damage,long threat)
    {
        // Allies of the players never turn on them or on each other.
        if(who!=null&&Fakes.Truce(who,this))return;
        if(T.Kind=="FriendlyNpc"&&(who?.isPlayable()==true||who is Npc{T.Kind:"FriendlyNpc"}))return;
        if(who==null||who==this||Allied?.Contains(who.asPlayer()?.ObjectId??0)==true)return;
        if(!Hate.TryGetValue(who,out var info))Hate[who]=info=new(who);
        info.Damage+=damage;info.Hate+=threat;
        if(threat==0)
        {
            info.Hate++;
            if(who.asPlayer() is {} p)
            {
                if(getAI().getIntention()==Intention.IDLE)getAI().setIntentionActive();
                GameWorld.Current.Events.AggroRangeEnter(this,p,who.isSummon());
            }
        }
        if(getAI().getIntention()==Intention.IDLE)getAI().setIntentionActive();
    }
    public virtual long getHating(Creature? who)=>who==null?0:Hate.GetValueOrDefault(who)?.Hate??0;
    /// <summary>Java forgets a target outside the 2048-wide map regions around the unit; without it a boss would chase someone across the world.</summary>
    bool InSurroundingRegion(Creature c)=>Math.Abs((X>>11)-(c.X>>11))<=1&&Math.Abs((Y>>11)-(c.Y>>11))<=1;
    public Creature? getMostHated()
    {
        foreach(var gone in Hate.Keys.Where(c=>c.isDead()||!c.Present||c.InstanceId!=InstanceId||!InSurroundingRegion(c)).ToArray())Hate[gone].Hate=0;
        return Hate.Values.Where(i=>i.Hate>0).MaxBy(i=>i.Hate)?.getAttacker();
    }
    public virtual void stopHating(Creature? who){if(who!=null&&Hate.TryGetValue(who,out var info))info.Hate=0;}
    public void reduceHate(Creature? who,long amount)
    {
        if(who==null){foreach(var i in Hate.Values)i.Hate+=amount;}
        else if(Hate.TryGetValue(who,out var info))info.Hate+=amount;
        if(getMostHated()==null)
        {
            if(getAI() is NpcAI calm)calm.GlobalAggro=-25;clearAggroList();getAI().setIntentionActive();if(T.Look==null)setWalking();
        }
    }
    public virtual void clearAggroList(){Hate.Clear();Overhit=0;}

    internal override void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime)
    {
        if(isDead()||attacker!=null&&Fakes.Truce(attacker,this))return;
        if(attacker!=null)Found(attacker);
        if(attacker!=null&&amount>0&&!isInvul())
        {
            LastDamaged=GameWorld.Now;
            double counted=Math.Min(amount,getCurrentHp());
            if(isAttackable())
            {
                // Java: hate per hit is (damage*100)/(level+7).
                addDamageHate(attacker,(long)counted,Math.Max(1,(long)(amount*100/(getLevel()+7))));
                Overhit=skill!=null&&!overTime&&amount>getCurrentHp()?amount-getCurrentHp():0;
            }
        }
        if(attacker!=null&&attacker.asPlayer() is {} p)
            GameWorld.Current.Events.Attacked(this,p,(int)amount,attacker.isSummon(),skill);
        if(isDead()||Removed)return;
        if(isInvul()||Prey!=null&&attacker?.asPlayer() is {} by&&!Prey(by))return;
        Wounded?.Invoke();
        // Defenders come to the aid of each other.
        if(T.Kind=="Defender"&&attacker is not (null or Npc{T.Kind:"Defender"}))foreach(var mate in World.getVisibleObjectsInRange<Npc>(this,500))if(mate.T.Kind=="Defender"&&!mate.isDead())mate.addDamageHate(attacker,0,10);
        base.ReduceHp(amount/Toughness/(Champion&&ChampionMonstersConfig.CHAMPION_HP!=0?ChampionMonstersConfig.CHAMPION_HP:1),attacker,skill,overTime);
        if(!isDead()&&!Removed&&getAI() is NpcAI mind)mind.Attacked(attacker,(int)amount);
    }
    public override bool doDie(Creature? killer)
    {
        if(isDead()||T.Kind=="Block")return false;
        var player=killer?.asPlayer();
        if(Spoiler!=0)Sweep=Leavings.Spoil(T,Rewards.Of(this,player));
        base.doDie(killer);
        getAI().Dead();Fallen?.Invoke();
        if(T.Look!=null)Fakes.Slain(this,killer);
        cancelDespawn();
        if(killer is Player hunter)Captcha.Killed(hunter,this);
        if(isRaid()&&!isRaidMinion()&&killer?.asPlayer() is {} slayer)RaidFame.Won(slayer,this);
        if(Unlocked)Rewards.Roll(this,player);else if(isAttackable()&&killer!=null&&!noReward)Rewards.Distribute(this,killer);
        if(player!=null&&Prey!=null&&!isAttackable())GameWorld.Current.Events.Killed(this,player,killer!.isSummon());
        if(player!=null&&isAttackable())
        {
            bool summon=killer!.isSummon();
            // Quests hear of it at the next beat, so that their items fall with the rest of the loot. Java lets them wait as long as the scripts.
            ThreadPool.schedule(()=>GameWorld.Current.Events.Credited(this,player,summon),1);
            if(KillDelay<=0)GameWorld.Current.Events.Killed(this,player,summon);
            else ThreadPool.schedule(()=>GameWorld.Current.Events.Killed(this,player,summon),KillDelay);
        }
        else if(player==null&&killer is Npc by&&by!=this)GameWorld.Current.Events.KilledByMob(this,by);
        if(T.Kind=="FortCommander")getFort().getSiege().CommanderKilled(this);
        leader?.getMinionList().onMinionDie(this,NpcConfig.MINIONS_RESPAWN_TIME.TryGetValue(getId(),out int back)?back*1000:-1);
        BossAnnouncementsConfig.Tell(this,true);
        minions?.onMasterDie(false);
        long corpse=(T.CorpseTime+(Spoiler!=0?NpcConfig.SPOILED_CORPSE_EXTEND_TIME:0))*1000L;
        rots=GameWorld.Now+corpse;DecayTask=ThreadPool.schedule(()=>onDecay(),Math.Max(1,corpse));
        return true;
    }
    public virtual void onDecay()
    {
        if(decayed)return;
        decayed=true;DecayTask?.cancel(false);
        var point=Point;
        GameWorld.Current.Remove(this);
        point?.decreaseCount(this);
    }
    public void endDecayTask()=>onDecay();
    public override void doRevive(){DecayTask?.cancel(false);decayed=false;base.doRevive();getAI().setIntentionActive();}
    public override bool deleteMe()
    {
        if(Removed)return true;
        Removed=true;decayed=true;
        cancelDespawn();DecayTask?.cancel(false);
        getAI().Dead();
        Effects.stopAllEffects();
        minions?.onMasterDie(true);
        leader?.getMinionList().onMinionDie(this,0);
        WalkingManager.getInstance().Forget(this);
        foreach(var script in GameWorld.Current.Scripts.Values)script.CancelTimersOf(this);
        var point=Point;
        GameWorld.Current.Remove(this);
        GameWorld.Current.Forget(this);
        Hate.Clear();
        point?.decreaseCount(this);
        return true;
    }
    public override bool decayMe(){onDecay();return true;}
    void cancelDespawn(){despawnTask?.cancel(false);despawnTask=null;}
    public void scheduleDespawn(long delay)
    {
        cancelDespawn();despawnTask=ThreadPool.schedule(()=>deleteMe(),delay);
    }
    /// <summary>Puts a prepared unit in the world and tells scripts it appeared.</summary>
    internal void Appear()
    {
        Removed=decayed=false;setDead(false);glow=NpcConfig.ENABLE_RANDOM_ENCHANT_EFFECT&&rightHand>0?Rnd.get(4,21):0;finders=null;gestures=Params?.getInt("disableRandomAnimation",0)!=1;
        bool before=Champion;Champion=Champions.Chosen(this);
        if(before!=Champion&&ChampionMonstersConfig.SHOW_CHAMPION_AURA)Side=Champion?Team.RED:Team.NONE;
        base.setCurrentHp(getMaxHp());setCurrentMp(getMaxMp());
        GameWorld.Current.Add(this);
        if(getAI() is NpcAI mind)mind.GlobalAggro=-10;SpawnTime=GameWorld.Now;
        getAI().setIntentionActive();
        if(Summoned)ThreadPool.schedule(()=>Summoned=false,2000);
        Escorted=Lethalable=true;SpawnRules.Apply(this);
        GameWorld.Current.Events.Spawned(this);
        if(Present)BossAnnouncementsConfig.Tell(this,false);
        if(Present)WalkingManager.getInstance().onSpawn(this);
        if(Present&&T.Look!=null)FakePlayerChatManager.getInstance().Appeared(this);
    }
    public override bool spawnMe(){Appear();return true;}
    /// <summary>Everything a unit forgets when it comes back.</summary>
    internal void ResetState()
    {
        Effects.stopAllEffects();Hate.Clear();Seen.Clear();Overhit=0;Spoiler=0;Sweep=null;Unlocked=false;Seed=null;Seeder=0;Sown=false;Crop=null;KillDelay=2500;Target=null;
        variables.Clear();QuestVars.Clear();QuestHelpers.Clear();coreDisabled=false;canReturn=true;seesSilent=false;setInvul(false);setInvisible(false);base.setImmobilized(false);
        randomWalk=T.RandomWalk&&T.CanMove;setUndying(T.Undying);scriptValue=0;displayEffect=0;radius=height=null;Running=T.Look!=null;Karma=0;thrown=false;Spoils.Clear();SoulLit=SpiritLit=false;
        enableAllSkills();ParalyzedUntil=0;summoner=null;summoned.Clear();
    }
    internal void Prepare(SpawnPoint at,int heading)
    {
        ResetState();Point=at;
        X=at.getX();Y=at.getY();Z=at.getZ();Heading=heading;InstanceId=at.getInstanceId();
        // Monsters stand on the ground, unless it lies far from where they were put.
        if(isMonster())Z=Settle(X,Y,Z,24);// the data places most of them well enough
    }
    public void returnHome()
    {
        if(Point!=null)getAI().setIntentionMoveTo(Point.getLocation());
    }
    public override void teleToLocation(int x,int y,int z,int heading,int offset)
    {
        base.teleToLocation(x,y,z,heading,offset);
        minions?.onMasterTeleported();
        GameWorld.Current.Events.Teleported(this);
    }
    public void broadcastInfo()=>GameWorld.Current.Refresh(this);
    public void broadcastSay(ChatType channel,object text)=>broadcastPacket(new NpcSay(this,channel,text));
    public void broadcastSay(ChatType channel,object text,int radius)=>broadcastPacket(new NpcSay(this,channel,text),radius);
    public void broadcastSay(ChatType channel,NpcStringId text,params string[] values)
    {
        var say=new NpcSay(this,channel,text);
        foreach(string v in values)say.addStringParameter(v);
        broadcastPacket(say);
    }
    public void broadcastSay(ChatType channel,NpcStringId text,string value,int radius)
        =>broadcastPacket(new NpcSay(this,channel,text).addStringParameter(value),radius);
    public void broadcastEvent(string name,int radius,WorldObject? reference)
    {
        foreach(var other in World.getVisibleObjectsInRange<Npc>(this,radius))
            GameWorld.Current.Events.Received(name,this,other,reference);
    }
    public void sendScriptEvent(string name,WorldObject receiver,WorldObject? reference)
    {
        if(receiver is Npc other)GameWorld.Current.Events.Received(name,this,other,reference);
    }
    public void showChatWindow(Player p)=>showChatWindow(p,0);
    public void showChatWindow(Player p,int value){if(T.Kind==SchemeBuffer.KIND)SchemeBuffer.Greet(p,this);else if(value!=0||!Stewards.Greet(p,this))ShowPage(p,value);}
    void ShowPage(Player p,int value)
    {
        if(value==0&&Priests.Greet(p,this)){p.sendPacket(ActionFailed.STATIC_PACKET);return;}
        showChatWindow(p,NpcDialogs.Outcast(p,this)??(value==0?OlympiadManager.Greeting(p,this,NpcDialogs.PathFor(this,0)):NpcDialogs.PathFor(this,value)));
    }
    /// <summary>Blood offerings a monster of the Festival of Darkness is worth.</summary>
    internal int Offering=1;
    public void showChatWindow(Player p,string file)
    {
        var html=new NpcHtmlMessage(ObjectId);html.setFile(p,file);if(T.Kind=="PetManager"&&PetStable.Keeps(this))html.replace("</body>",$"<br><a action=\"bypass -h npc_{ObjectId}_RentPet\">Rent Pet</a></body>");html.replace("%objectId%",ObjectId);if(T.Kind=="FestivalGuide")html.replace("%festivalMins%",Festival.Own.Outlook);p.sendPacket(html);p.sendPacket(ActionFailed.STATIC_PACKET);
    }
    public void showNoTeachHtml(Player p)=>NpcDialogs.ShowNoTeach(this,p);
    public DroppedItem? dropItem(Creature to,int item,long amount)=>Rewards.Drop(this,to.asPlayer(),item,amount);
    public DroppedItem? dropItem(Creature to,ItemHolder item)=>dropItem(to,item.Id,item.Count);
    public void doItemDrop(Creature to)=>Rewards.Roll(this,to.asPlayer());
    public void doItemDrop(Species template,Creature to)=>Rewards.Roll(this,template,to.asPlayer());
    public Castle getCastle()=>CastleManager.getInstance().Of(this);
    public Fort getFort()=>FortManager.getInstance().Of(this);
    public ClanHall? getConquerableHall()=>ClanHallTable.getInstance().Contested(X,Y,10000);
    public bool isMyLord(Player p)=>p.isClanLeader()&&(p.getClan()!.getCastleId()>0&&p.getClan()!.getCastleId()==getCastle().getResidenceId()||p.getClan()!.getFortId()>0&&p.getClan()!.getFortId()==getFort().getResidenceId());
    /// <summary>How far one can talk to somebody.</summary>
    internal const int TALK=250;
    public bool canInteract(Player p)=>!p.isDead()&&isInsideRadius3D(p,TALK)&&p.InstanceId==InstanceId;
    /// <summary>How many times faster than its template it moves and strikes; the client speeds its animations up by them.</summary>
    internal double MoveHaste=>T.Run>0?getRunSpeed()/T.Run:1;
    internal double AttackHaste=>T.AttackHaste(getPAtkSpd());
    int[] Crest=>(CrestClan>0?GameWorld.Current.Clans.Get(CrestClan):Ruler) is {} c?[c.Id,c.CrestId,c.AllyId,c.AllyCrestId]:new int[4];
    /// <summary>People in the towns of a castle may wear the crest of its lord.</summary>
    Clan? Ruler=>NpcConfig.SHOW_CREST_WITHOUT_QUEST&&T.Targetable&&T.ShowName&&!isMonster()&&ZoneManager.getInstance().getZone<TownZone>(this) is {TaxedBy:>0} town?CastleManager.getInstance().getCastleById(town.TaxedBy)?.getOwner():null;
    /// <summary>The line over the name. Monsters may show their level there, and whether they attack ([A]) or help each other ([G]).</summary>
    string Headline
    {
        get
        {
            string own=title??T.Title;
            if(!isMonster()||!NpcConfig.SHOW_NPC_LEVEL&&!NpcConfig.SHOW_NPC_AGGRESSION)return Champion?ChampionMonstersConfig.CHAMP_TITLE:own;
            string marks=NpcConfig.SHOW_NPC_AGGRESSION?(isAggressive()?"[A]":"")+(T.Clans.Length>0&&T.Help>0?"[G]":""):"";
            return string.Join(' ',new[]{Champion?ChampionMonstersConfig.CHAMP_TITLE:"",NpcConfig.SHOW_NPC_LEVEL?"Lv "+getLevel():"",marks,own}.Where(s=>s.Length>0));
        }
    }
    internal override IEnumerable<byte[]> Appearance(Player viewer)
    {
        if(T.Look!=null)
        {
            foreach(var packet in Fakes.Shown(this))yield return packet;
            if(Destination is {} way)yield return Packets.MoveToLocation(ObjectId,way.getX(),way.getY(),way.getZ(),X,Y,Z);
            yield break;
        }
        yield return Packet(12,ObjectId,T.Display+1000000,isAutoAttackable(viewer)?1:0,X,Y,Z,Heading,0,T.CastSpeed,getPAtkSpd(),T.Run,T.Walk,
            new int[6],MoveHaste,AttackHaste,getCollisionRadius(),getCollisionHeight(),rightHand,0,leftHand,true,Running,isInCombat(),isDead(),(byte)(Summoned?2:0),-1,ShownName,-1,Headline,new int[3],
            isInvisible()?Effects.VisualMask|AbnormalVisualEffect.STEALTH:Effects.VisualMask,Crest,(byte)(T.Flying?2:0),(byte)Side,getCollisionRadius(),getCollisionHeight(),glow,T.Flying?1:0,0,color,T.Targetable,T.ShowName,0,displayEffect);
        if(Destination is {} go)yield return Packets.MoveToLocation(ObjectId,go.getX(),go.getY(),go.getZ(),X,Y,Z);
    }
}

/// <summary>Spawn rules of field scripts that also cover units of the shared world.</summary>
internal static class SpawnRules
{
    static readonly HashSet<int> watchful=Find<HighFiveQuests.SeeThroughSilentMove>(),ballistas=Find<HighFiveQuests.Ballista>();
    static HashSet<int> Find<T>() where T:NpcScript=>NpcScript.Dialogs.OfType<T>().Single().Spawns;
    internal static void Apply(Npc n)
    {
        if(watchful.Contains(n.getId())&&n.isAttackable())n.setSeeThroughSilentMove(true);
        if(ballistas.Contains(n.getId())){n.disableCoreAI(true);n.setUndying(true);}
    }
}
