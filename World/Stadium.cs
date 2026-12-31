using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>One of the halls where nobles fight, with the match going on inside.</summary>
internal sealed class Stadium(int id)
{
    internal const int TEAM=3;
    enum Stage {IDLE,CALLED,ENTER,WARM_UP,DOORS,START,BATTLE,CANCELLED,STOPPED,LEAVING,CLEAN_UP}
    static readonly int[] called=[120,60,30,15,10,5,4,3,2,1,0],warmUp=[60,55,50,40,30,20,10,0],doors=[10,5,4,3,2,1,0],home=[40,30,20,10,5,4,3,2,1,0];
    internal readonly int Id=id;
    internal readonly Arena Arena=Arena.All[id%Arena.All.Length];
    internal Match? Match {get;private set;}
    WorldInstance? hall;
    Stage stage;
    int count;
    long fought;
    bool news;
    internal bool Busy=>stage!=Stage.IDLE;
    /// <summary>From the moment the fighters are brought in until the hall is empty again.</summary>
    internal bool Started=>stage>=Stage.ENTER;
    internal bool Fighting=>stage==Stage.BATTLE;
    internal bool Watchable=>Started&&stage!=Stage.LEAVING&&Match!=null;
    internal bool TakeNews(){bool was=news;news=false;return was;}
    /// <summary>The hall is built the first time somebody needs it.</summary>
    internal WorldInstance Hall
    {
        get
        {
            if(hall is {Destroyed:false})return hall;
            hall=InstanceManager.getInstance().createInstance(Arena.Instance,null)!;hosts.Clear();
            // The hosts only stand here while the fighters get ready.
            foreach(var n in hall.getNpcs()){n.getSpawn()?.stopRespawn();hosts.Add((n.getId(),n.getLocation()));n.deleteMe();}
            Doors(false);return hall;
        }
    }
    readonly List<(int Id,Location At)> hosts=[];
    readonly List<Npc> present=[];
    void Doors(bool open){foreach(var d in Hall.getDoors())if(d.isOpen()!=open){if(open)d.openMe();else d.closeMe();}}
    void Hosts(bool on)
    {
        if(on)
        {
            foreach(var (npc,at) in hosts){var n=new Npc(Zone.Types[npc]){InstanceId=Hall.getId()};n.Heading=at.getHeading();n.spawnMe(at.getX(),at.getY(),at.getZ());present.Add(n);}
            return;
        }
        foreach(var n in present)if(!n.Removed)n.deleteMe();
        present.Clear();
    }
    internal void Say(SystemMessage m){foreach(var p in Hall.getPlayers())p.sendPacket(m);}
    internal void Post(byte[] packet){foreach(var p in Hall.getPlayers())p.Post(packet);}
    internal void Attach(Match match)
    {
        if(Busy)return;
        Match=match;stage=Stage.CALLED;count=OlympiadConfig.OLYMPIAD_WAIT_TIME;news=false;ThreadPool.schedule(Step,1000);
    }
    /// <summary>Moves the countdown to its next mark. Returns the seconds until then.</summary>
    int Next(int[] marks)
    {
        for(int i=0;i<marks.Length-1;i++)
            if(marks[i]<count){int wait=count-marks[i];count=marks[i];return wait;}
        count=-1;return 1;
    }
    void Step()
    {
        int wait=1;
        switch(stage)
        {
            case Stage.CALLED:
                if(count>0)Match!.Say(new SystemMessage(M.YOU_WILL_BE_MOVED_TO_THE_OLYMPIAD_STADIUM_IN_S1_SECOND_S).addInt(count));
                wait=Next(called);if(count<=0)stage=Stage.ENTER;
                break;
            case Stage.ENTER:
                if(!Enter()){stage=Stage.CANCELLED;break;}
                stage=Stage.WARM_UP;count=warmUp[0];wait=5;break;
            case Stage.WARM_UP:
                if(count==55)Match!.Heal();else if(count>0)Say(new SystemMessage(M.THE_MATCH_WILL_START_IN_S1_SECOND_S).addInt(count));
                wait=Next(warmUp);
                if(count<=0){Match!.Shield(true);Match.ResetDamage();Doors(true);stage=Stage.DOORS;count=doors[0];wait=Next(doors);}
                break;
            case Stage.DOORS:
                if(count>0)Say(new SystemMessage(M.THE_MATCH_WILL_START_IN_S1_SECOND_S).addInt(count));
                wait=Next(doors);if(count<=0){stage=Stage.START;Match!.Shield(false);}
                break;
            case Stage.START:
                fought=0;stage=Stage.BATTLE;
                if(!Fight())stage=Stage.STOPPED;
                break;
            case Stage.BATTLE:
                fought+=1000;Match!.Refresh();
                if(Match.Decided||fought>OlympiadConfig.OLYMPIAD_BATTLE)stage=Stage.STOPPED;
                break;
            case Stage.CANCELLED:Stop();stage=Stage.CLEAN_UP;break;
            case Stage.STOPPED:stage=Stage.LEAVING;count=home[0];Stop();wait=Next(home);break;
            case Stage.LEAVING:
                if(count>0)Match!.Say(new SystemMessage(M.YOU_WILL_BE_MOVED_BACK_TO_TOWN_IN_S1_SECOND_S).addInt(count));
                wait=Next(home);if(count<=0)stage=Stage.CLEAN_UP;
                break;
            case Stage.CLEAN_UP:
                Match!.Shield(false);Match.SendHome();Hosts(false);Doors(false);Match=null;stage=Stage.IDLE;return;
        }
        ThreadPool.schedule(Step,wait*1000L);
    }
    bool Enter()
    {
        if(Match!.Defaulted())return false;
        Doors(false);
        if(Match.Type!=CompetitionType.TEAMS)Hosts(true);
        Match.Bring();news=true;return true;
    }
    bool Fight()
    {
        Hosts(false);
        if(!Match!.Complete)return false;
        Match.Begin();Match.Introduce(null);Say(new(M.THE_MATCH_HAS_STARTED_FIGHT));Mark(true);return true;
    }
    void Stop(){Match!.Judge();Match.Calm();Match.Shield(true);if(hall!=null)Mark(false);}
    /// <summary>The floor only counts as a battlefield while the fight lasts.</summary>
    void Mark(bool on)
    {
        foreach(var p in Hall.getPlayers())
        {
            p.sendPacket(on?M.YOU_HAVE_ENTERED_A_COMBAT_ZONE:M.YOU_HAVE_LEFT_A_COMBAT_ZONE);
            if(!on)p.Post(Packets.ExOlympiadMatchEnd());
            GameWorld.Current.Refresh(p);
        }
    }
}
/// <summary>A noble on one side of a match. The record stays when the character leaves the game.</summary>
internal sealed class Contender(Player p,int side,Stadium hall)
{
    internal readonly int Id=p.ObjectId,Side=side,Job=p.getBaseClass(),ClanId=p.getClanId();
    internal readonly string Name=p.getName(),Clan=p.getClan()?.Name??"";
    internal readonly NobleRecord Book=Olympiad.Of(p.ObjectId)!;
    internal readonly HighFiveQuests.Player Character=p.Q;
    internal bool Gone,Defaulted;
    internal int ShownHp=-1;
    internal string ShownEffects="";
    internal Player? Here=>World.getPlayer(Id) is {Leaving:false} p?p:null;
    /// <summary>The character, as long as it still belongs to this match.</summary>
    internal Player? Active=>!Defaulted&&!Gone&&Here is {} p&&p.OlympiadGame==hall.Id?p:null;
    internal bool Down=>Active is not {} p||p.isDead();
}
internal sealed class Match
{
    internal readonly CompetitionType Type;
    readonly Stadium stadium;
    readonly Contender[] one,two;
    int damageOne,damageTwo;
    long began;
    internal Match(Stadium stadium,CompetitionType type,Player[] one,Player[] two)
    {
        this.stadium=stadium;Type=type;this.one=[..one.Select(p=>new Contender(p,1,stadium))];this.two=[..two.Select(p=>new Contender(p,2,stadium))];
        foreach(var p in one.Concat(two))p.OlympiadGame=stadium.Id;
    }
    bool Teams=>Type==CompetitionType.TEAMS;
    IEnumerable<Contender> Everyone=>one.Concat(two);
    IEnumerable<Player> Active=>Everyone.Select(c=>c.Active).OfType<Player>();
    internal bool Holds(int id)=>Everyone.Any(c=>c.Id==id);
    internal (string One,string Two) Names=>(one[0].Name,two[0].Name);
    internal void Say(SystemMessage m){foreach(var c in Everyone)c.Here?.sendPacket(m);}
    internal void Lost(Player p){foreach(var c in Everyone)if(c.Id==p.ObjectId)c.Gone=true;}
    static bool Fled(Contender[] side)=>side.All(c=>c.Gone||c.Here==null);
    internal bool Complete=>!Fled(one)&&!Fled(two);
    internal bool Decided=>!Complete||one.All(c=>c.Down)||two.All(c=>c.Down);
    internal void ResetDamage()=>damageOne=damageTwo=0;
    internal void Hurt(Player by,int amount)
    {
        if(one.Any(c=>c.Id==by.ObjectId&&!c.Gone))damageOne+=amount;else if(two.Any(c=>c.Id==by.ObjectId&&!c.Gone))damageTwo+=amount;
    }

    // Before the fight
    /// <summary>Why someone cannot enter the hall. The reason is for the opponent.</summary>
    static M? Hindrance(Player? p)
    {
        if(p==null)return M.YOUR_OPPONENT_MADE_HASTE_WITH_THEIR_TAIL_BETWEEN_THEIR_LEGS_THE_MATCH_HAS_BEEN_CANCELLED;
        M? why=p.isDead()?M.C1_IS_CURRENTLY_DEAD_AND_CANNOT_PARTICIPATE_IN_THE_OLYMPIAD:
            p.isSubClassActive()?M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_YOU_CANNOT_PARTICIPATE_IN_THE_OLYMPIAD_BECAUSE_YOU_HAVE_CHANGED_TO_YOUR_SUB_CLASS:
            p.isCursedWeaponEquipped()?M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_THE_OWNER_OF_S2_CANNOT_PARTICIPATE_IN_THE_OLYMPIAD:
            !p.isInventoryUnder90(true)||p.getWeightPenalty()>=3?M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_YOU_CANNOT_PARTICIPATE_IN_THE_OLYMPIAD_BECAUSE_YOUR_INVENTORY_SLOT_EXCEEDS_80:null;
        if(why is {} known)p.sendPacket(new SystemMessage(known).addPcName(p));
        return why!=null||p.Watching!=null||p.isRegisteredOnEvent()?M.YOUR_OPPONENT_DOES_NOT_MEET_THE_REQUIREMENTS_TO_DO_BATTLE_THE_MATCH_HAS_BEEN_CANCELLED:null;
    }
    internal bool Defaulted()
    {
        foreach(var (side,foes) in new[]{(one,two),(two,one)})
        {
            bool told=false;
            foreach(var c in side)
                if(Hindrance(c.Here) is {} reason){c.Defaulted=true;if(!told)foreach(var f in foes)f.Here?.sendPacket(reason);told=true;}
        }
        return Everyone.Any(c=>c.Defaulted);
    }
    internal void Bring()
    {
        foreach(var side in new[]{one,two})
            for(int i=0;i<side.Length;i++)
            {
                var p=side[i].Active!;var spots=stadium.Arena.Spawns;var at=spots[(side==two?spots.Length/2:0)+i];
                Audience.Remember(p);p.StandUp();p.Target=null;Barter.Cancel(p);Stores.Close(p);
                p.InOlympiad=true;p.OlympiadOn=false;p.OlympiadSide=side[i].Side;p.OlympiadBuffs=OlympiadConfig.OLYMPIAD_MAX_BUFFS;
                p.teleToLocation(at,0,stadium.Hall);p.Post(WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_MODE,(byte)2));
                Rest(p);Strip(p);
            }
    }
    /// <summary>Everyone enters with nothing but what they wear.</summary>
    void Strip(Player p)
    {
        if(p.Beast is {} s&&s.isPet())s.Unsummon();
        if(!Teams&&p.Q.Group is {} party)party.Leave(p.Q);
        foreach(var i in p.P.Bag.Wearing.Where(OlympiadRules.Banned).ToArray())ItemDesk.TakeOff(p,i.Slot);
        foreach(int shot in p.Desk.AutoShots.ToArray())Shots.Auto(p,shot,0);
        if(p.P.Bag.Worn(Doll.RHAND) is {} weapon)ItemDesk.Discharge(weapon);
        foreach(var skill in p.getAllSkills())if(skill.getReuseDelay()<=900000)p.enableSkill(skill);
        p.sendSkillList();p.Post(Packet((int)ServerPackets.SKILL_COOL_TIME,0));
    }
    static void Rest(Player p)
    {
        p.OlympiadOn=false;p.Target=null;p.abortAttack();p.abortCast();p.Session.Halt();p.stopAllEffectsExceptThoseThatLastThroughDeath();
        if(p.Beast is {} s&&!s.isDead()){s.setTarget(null);s.abortAttack();s.abortCast();s.AI.setIntentionActive();s.stopAllEffectsExceptThoseThatLastThroughDeath();}
        Full(p);
    }
    static void Full(Player p){p.setCurrentHp(p.getMaxHp());p.setCurrentMp(p.getMaxMp());}
    internal void Heal(){foreach(var p in Active)Full(p);}
    internal void Shield(bool on){foreach(var p in Active)p.setInvul(on);}

    // The fight
    internal void Begin(){began=GameWorld.Millis;foreach(var p in Active)p.OlympiadOn=true;}
    static byte[] State(Contender c)=>c.Here is {} p?WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_USER_INFO,(byte)c.Side,c.Id,c.Name,p.getClassId(),(int)p.getCurrentHp(),p.getMaxHp(),0,p.getMaxCp())
        :WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_USER_INFO,(byte)c.Side,c.Id,c.Name,c.Job,0,100,0,100);
    internal void Introduce(Player? to){foreach(var c in Everyone)if(to==null)stadium.Post(State(c));else to.Post(State(c));}
    /// <summary>Keeps opponents and audience informed of everyone's health and the audience of what works on them.</summary>
    internal void Refresh()
    {
        foreach(var c in Everyone)
        {
            if(c.Active is not {} p)continue;
            int hp=(int)p.getCurrentHp();
            if(hp!=c.ShownHp)
            {
                c.ShownHp=hp;var packet=State(c);
                foreach(var o in stadium.Hall.getPlayers())if(o.Watching!=null||o.OlympiadSide!=c.Side)o.Post(packet);
            }
            var on=p.Effects.getEffects();string key=string.Join(',',on.Select(b=>b.getSkill().getId()));
            if(key==c.ShownEffects)continue;
            c.ShownEffects=key;
            var icons=WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_SPELLED_INFO,[c.Id,on.Count,..on.SelectMany(b=>new object[]{b.getSkill().getId(),(short)b.getSkill().getLevel(),b.getTime()})]);
            foreach(var o in stadium.Hall.getPlayers())if(o.Watching!=null)o.Post(icons);
        }
    }

    // Afterwards
    sealed record Line(Contender Who,int Damage,int Change);
    Line Settle(Contender c,int change)
    {
        c.Book.Points=Math.Max(0,c.Book.Points+change);
        if(change!=0)Say(new SystemMessage(change>0?M.C1_HAS_EARNED_S2_POINTS_IN_THE_GRAND_OLYMPIAD_GAMES:M.C1_HAS_LOST_S2_POINTS_IN_THE_GRAND_OLYMPIAD_GAMES).addString(c.Name).addInt(Math.Abs(change)));
        return new(c,c.Side==1?damageOne:damageTwo,change);
    }
    int Divider=>Type==CompetitionType.CLASSED?OlympiadConfig.OLYMPIAD_DIVIDER_CLASSED:OlympiadConfig.OLYMPIAD_DIVIDER_NON_CLASSED;
    int Stake(Contender c)=>Math.Clamp(c.Book.Points/Divider,1,OlympiadConfig.OLYMPIAD_MAX_POINTS);
    /// <summary>What each member of a team may lose, evened out so that both sides risk the same.</summary>
    int[] Split(Contender[] side,int total)
    {
        var most=side.Select(Stake).ToArray();double divider=(double)most.Sum()/total;
        var part=most.Select(m=>Math.Max(1,(int)(m/divider))).ToArray();int left=total-part.Sum();
        for(int i=0;i<part.Length&&left>0;i++)if(part[i]<most[i]){part[i]++;left--;}
        return part;
    }
    internal void Judge()
    {
        GameWorld.Current.SaveRequested=true;
        if(Everyone.Any(c=>c.Defaulted)){Forfeit();return;}
        bool oneFled=Fled(one),twoFled=Fled(two);
        double hpOne=one.Sum(c=>c.Down?0:c.Active!.getCurrentHp()),hpTwo=two.Sum(c=>c.Down?0:c.Active!.getCurrentHp());
        int winner=oneFled&&twoFled?0:twoFled?1:oneFled?2:
            hpTwo<.5&&hpOne>=.5||damageOne>damageTwo&&hpOne>=.5&&hpTwo>=.5?1:hpOne<.5&&hpTwo>=.5||damageTwo>damageOne&&hpOne>=.5&&hpTwo>=.5?2:0;
        List<Line> lines=[];
        if(winner==0)
        {
            stadium.Say(new(M.THERE_IS_NO_VICTOR_THE_MATCH_ENDS_IN_A_TIE));
            foreach(var c in Everyone){if(oneFled)c.Book.Lost++;else c.Book.Drawn++;lines.Add(Settle(c,-(oneFled?Stake(c):Math.Min(c.Book.Points/Divider,OlympiadConfig.OLYMPIAD_MAX_POINTS))));}
        }
        else
        {
            var (won,lost)=winner==1?(one,two):(two,one);
            stadium.Say(new SystemMessage(M.CONGRATULATIONS_C1_YOU_WIN_THE_MATCH).addString(won[0].Name));
            int size=Teams?Stadium.TEAM:1,total=Math.Max(size,Math.Min(one.Sum(Stake),two.Sum(Stake))/size*size);var losses=Split(lost,total);
            foreach(var c in won){c.Book.Won++;lines.Add(Settle(c,total/size));}
            for(int i=0;i<lost.Length;i++){lost[i].Book.Lost++;lines.Add(Settle(lost[i],-losses[i]));}
            foreach(var c in won)foreach(var (prize,amount) in OlympiadConfig.Reward(Type))c.Here?.addItem(ItemProcessType.REWARD,prize,amount,null,true);
            if(!Teams)OlympiadMatch.Report(won[0].Character,lost[0].Character,Type);
        }
        foreach(var c in Everyone)
        {
            var b=c.Book;b.Done++;b.Week++;
            switch(Type){case CompetitionType.CLASSED:b.WeekClassed++;break;case CompetitionType.TEAMS:b.WeekTeams++;break;default:b.WeekFree++;break;}
        }
        if(!Teams&&!oneFled&&!twoFled)Olympiad.Book.Fights.Add(new(one[0].Id,two[0].Id,one[0].Job,two[0].Job,winner,began,GameWorld.Millis-began,Type==CompetitionType.CLASSED));
        Show(winner,winner==0,lines);
    }
    /// <summary>Nobody fought: whoever could not come pays for it.</summary>
    void Forfeit()
    {
        bool first=one.Any(c=>c.Defaulted),second=two.Any(c=>c.Defaulted);
        var lines=Everyone.Select(c=>Settle(c,(c.Side==1?first:second)&&(c.Defaulted||Teams)?-Math.Min(c.Book.Points/3,OlympiadConfig.OLYMPIAD_MAX_POINTS):0)).ToList();
        Show(first&&second?0:first?2:1,first&&second,lines);
    }
    void Show(int winner,bool tie,List<Line> lines)
    {
        // Without a winner the client is told of the second side first.
        int front=winner==1?1:2;
        object[] Side(int side)
        {
            var rows=lines.Where(l=>l.Who.Side==side).ToArray();
            return [rows.Length,..rows.SelectMany(l=>new object[]{l.Who.Name,l.Who.Clan,l.Who.ClanId,l.Who.Job,l.Damage,l.Who.Book.Points,l.Change})];
        }
        stadium.Post(WorldPackets.Extended(ServerPackets.EX_RECEIVE_OLYMPIAD,[1,tie?1:0,lines.First(l=>l.Who.Side==front).Who.Name,winner==2?2:1,..Side(front),winner==2?1:2,..Side(3-front)]));
    }
    internal void Calm(){foreach(var p in Active)Rest(p);}
    internal void SendHome()
    {
        foreach(var c in Everyone)
        {
            if(c.Here is not {} p||p.OlympiadGame!=stadium.Id)continue;
            bool inside=p.InOlympiad;
            if(p.isTransformed()&&inside)p.untransform();
            p.InOlympiad=p.OlympiadOn=false;p.OlympiadSide=0;p.OlympiadGame=-1;
            if(!inside)continue;
            p.Post(WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_MODE,(byte)0));p.sendSkillList();Full(p);Audience.Return(p);
        }
    }
}
/// <summary>What the stadium forbids.</summary>
internal static class OlympiadRules
{
    static readonly HashSet<int> trophies=[6842,..Enumerable.Range(6611,11),9388,9389,9390];
    internal static IReadOnlySet<int> Trophies=>trophies;
    internal static bool Banned(ItemStack i)=>trophies.Contains(i.Id)||i.T?.Text("is_oly_restricted")=="true";
    /// <summary>Refuses an item in the stadium.</summary>
    internal static bool Allows(Player p,ItemStack i)
    {
        if(!p.InOlympiad||!Banned(i))return true;
        p.sendPacket(i.T?.getBodyPart()>0?M.YOU_CANNOT_EQUIP_THAT_ITEM_IN_A_GRAND_OLYMPIAD_MATCH:M.YOU_CANNOT_USE_THAT_ITEM_IN_A_GRAND_OLYMPIAD_MATCH);return false;
    }
    internal static bool Allows(Player p,Skill skill)
    {
        if(p.Watching!=null)return false;
        if(!p.InOlympiad)return true;
        if(skill.Barred){p.sendPacket(M.YOU_CANNOT_USE_THAT_SKILL_IN_A_GRAND_OLYMPIAD_MATCH);return false;}
        return p.OlympiadOn||!skill.isBad();
    }
    /// <summary>Someone in a match deals with nobody but the own side.</summary>
    internal static bool Apart(Player a,Player b)=>(a.InOlympiad||b.InOlympiad)&&(a.OlympiadGame!=b.OlympiadGame||a.OlympiadSide!=b.OlympiadSide);
    /// <summary>Whether a blow between characters counts. Outsiders cannot interfere with a match.</summary>
    internal static bool Struck(Player p,Creature? by,double amount,bool overTime)
    {
        if(by?.asPlayer() is not {} foe||foe==p)return true;
        if(!p.InOlympiad)return true;
        if(!OlympiadManager.Rivals(p,foe)||!p.OlympiadOn)return false;
        if(!overTime)Olympiad.Current.Hall(p.OlympiadGame)?.Match?.Hurt(foe,(int)amount);
        return true;
    }
}
/// <summary>Watching a match from the stands or a battlefield from a broadcasting tower.</summary>
internal static class Audience
{
    const string WAY_BACK="WATCH_EXIT";
    const int TOWER_TIME=3600000,NEAR=300,SPECTATOR=3;
    static readonly (int X,int Y,int Z)[] views=
    [
        (-18347,114000,-2360),(-18347,113255,-2447),(22321,155785,-2604),(22321,156492,-2627),(112000,144864,-2445),(112657,144864,-2525),(116260,244600,-775),(116260,245264,-721),(78100,36950,-2242),(78744,36950,-2244),
        (147457,9601,-233),(147457,8720,-252),(147542,-43543,-1328),(147465,-45259,-1328),(20598,-49113,-300),(18702,-49150,-600),(77541,-147447,353),(77541,-149245,353),(148416,46724,-3000),(149500,46724,-3000),(150511,46724,-3000),
        (-77200,88500,-4800),(-75320,87135,-4800),(-76840,85770,-4800),(-76840,85770,-4800),(-79950,85165,-4800),(-79185,112725,-4300),(-76175,113330,-4300),(-74305,111965,-4300),(-75915,110600,-4300),(-78930,110005,-4300)
    ];
    /// <summary>Keeps the place someone came from, also through a restart.</summary>
    internal static void Remember(Player p)=>p.getVariables().set(WAY_BACK,p.X+";"+p.Y+";"+p.Z);
    static Location? Back(Player p)
    {
        var at=p.getVariables().getString(WAY_BACK,"")!.Split(';');p.getVariables().remove(WAY_BACK);
        return at.Length==3?new(int.Parse(at[0]),int.Parse(at[1]),int.Parse(at[2])):null;
    }
    internal static void Return(Player p){if(Back(p) is {} at)p.teleToLocation(at,null);else p.teleToLocation(TeleportWhereType.TOWN,null);}
    /// <summary>Someone who left the game in a stadium or on a tower comes back to where it all began.</summary>
    internal static void Entered(Player p){if(p.getVariables().hasVariable(WAY_BACK))Return(p);}
    internal static bool List(Player p)
    {
        var all=Olympiad.Current;
        if(!all.InSession){p.sendPacket(M.THE_GRAND_OLYMPIAD_GAMES_ARE_NOT_CURRENTLY_IN_PROGRESS);return false;}
        return Refresh(p);
    }
    internal static bool Refresh(Player p)
    {
        var on=Olympiad.Current.Stadiums.Where(s=>s.Watchable).ToArray();
        p.Post(WorldPackets.Extended(ServerPackets.EX_RECEIVE_OLYMPIAD,[0,on.Length,0,..on.SelectMany(s=>new object[]{s.Id,s.Match!.Type switch{CompetitionType.NON_CLASSED=>1,CompetitionType.CLASSED=>2,_=>-1},2,s.Match.Names.One,s.Match.Names.Two})]));return true;
    }
    /// <summary>Takes a seat in a hall, or moves on to another one.</summary>
    internal static bool Watch(Player p,int id)
    {
        if(p.Folk is not {T.Kind:"OlympiadManager"} desk)return false;
        if(p.Watching==null&&(p.InstanceId!=desk.InstanceId||!p.isInsideRadius2D(desk,NEAR)))return false;
        if(OlympiadManager.getInstance().isRegisteredInComp(p)){p.sendPacket(M.YOU_MAY_NOT_OBSERVE_A_GRAND_OLYMPIAD_GAMES_MATCH_WHILE_YOU_ARE_ON_THE_WAITING_LIST);return false;}
        if(!Olympiad.Current.InSession){p.sendPacket(M.THE_GRAND_OLYMPIAD_GAMES_ARE_NOT_CURRENTLY_IN_PROGRESS);return false;}
        if(p.isRegisteredOnEvent()){p.sendMessage("You can not observe games while registered on an event.");return false;}
        if(p.isDead()||p.isInDuel()||p.Watching is {Id:<0}||Olympiad.Current.Hall(id) is not {} hall)return false;
        p.Beast?.Unsummon();p.Q.Group?.Leave(p.Q);p.StandUp();
        if(p.Watching==null)Remember(p);
        Barter.Cancel(p);Stores.Close(p);p.Session.Halt();p.Target=null;
        p.Watching=new(id);p.setInvul(true);p.setInvisible(true);
        p.teleToLocation(hall.Arena.Gallery,0,hall.Hall);p.Post(WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_MODE,(byte)SPECTATOR));
        if(hall.Fighting)hall.Match!.Introduce(p);
        return true;
    }
    internal static bool Tower(Player p,Npc tower,string verb,string rest)
    {
        if(tower.T.Kind!="BroadcastingTower"||p.Watching!=null)return false;
        if(p.hasSummon()){p.sendPacket(M.YOU_MAY_NOT_OBSERVE_A_SIEGE_WITH_A_PET_OR_SERVITOR_SUMMONED);return false;}
        if(p.isRegisteredOnEvent()){p.sendMessage("Cannot use while registered on an event");return false;}
        if(!int.TryParse(rest.Split(' ')[0],out int which)||which<0||which>=views.Length)return false;
        var at=new Location(views[which].X,views[which].Y,views[which].Z);
        if(verb=="observesiege"&&!Embattled(at)){p.sendPacket(M.OBSERVATION_IS_ONLY_POSSIBLE_DURING_A_SIEGE);return true;}
        Remember(p);p.StandUp();Barter.Cancel(p);Stores.Close(p);p.Session.Halt();p.Target=null;
        var visit=p.Watching=new(-1);p.setParalyzed(true);p.setInvul(true);p.setInvisible(true);
        p.Post(Packet((int)ServerPackets.OBSERVER_START,at.getX(),at.getY(),at.getZ(),(byte)0,(byte)0xc0,(byte)0));p.teleToLocation(at,0);
        ThreadPool.schedule(()=>{if(p.Watching==visit)Leave(p);},TOWER_TIME);return true;
    }
    static bool Embattled(Location at)=>CastleManager.getInstance().getCastles().Any(c=>c.getSiege().isInProgress()&&ZoneManager.getInstance().Residence("SiegeZone",c.getResidenceId()).isInsideZone(at));
    internal static string TowerPage(Npc n,int value)
        =>"data/html/observation/"+n.getId()+(new[]{(-79884,86529),(-78858,111358),(-76973,87136),(-75850,111968)}.Any(o=>n.isInsideRadius2D(o.Item1,o.Item2,0,50))?"-Oracle":"")+(value==0?"":"-"+value)+".htm";
    /// <summary>Back to where the character stood before.</summary>
    internal static bool Leave(Player p)
    {
        if(p.Watching is not {} visit)return false;
        p.Watching=null;p.Target=null;p.setParalyzed(false);
        if(visit.Id>=0){p.Post(WorldPackets.Extended(ServerPackets.EX_OLYMPIAD_MODE,(byte)0));Return(p);}
        else {Return(p);p.Post(Packet((int)ServerPackets.OBSERVER_END,p.X,p.Y,p.Z));}
        p.setInvisible(false);p.setInvul(false);p.Changed();return true;
    }
}
/// <summary>A place in the audience: the number of a stadium, or -1 on a tower.</summary>
internal sealed record Spectacle(int Id);
/// <summary>The heroes of the last round and what became of them.</summary>
internal static class Heroes
{
    const int GLORY=20016,DIARY_PAGE=10,FIGHT_PAGE=20,CLAN_LEVEL=5;
    static Dictionary<int,HeroRecord> All=>Olympiad.Book.Heroes;
    internal static bool IsNamed(int id)=>All.GetValueOrDefault(id)?.Reigning==true;
    /// <summary>The old heroes lose their rank and their weapons, the new ones may come for theirs.</summary>
    internal static void Crown(List<(int Id,NobleRecord Noble)> champions)
    {
        foreach(int id in All.Where(h=>h.Value.Reigning).Select(h=>h.Key).ToArray()){All[id].Reigning=false;People.Playing(id)?.setHero(false);}
        var world=GameWorld.Current;
        foreach(var p in world.Everyone.Select(p=>p.P).Concat(world.Realm?.Everyone.Select(h=>h.Progress)??[]).Distinct().ToArray())
        {
            p.HeroStatus=false;
            foreach(var bag in new[]{p.Bag,p.Warehouse})foreach(var i in bag.Items.Where(i=>OlympiadRules.Trophies.Contains(i.Id)).ToArray())bag.Take(i,i.Count);
        }
        foreach(var p in world.Everyone.ToArray())p.Changed();
        foreach(var (id,noble) in champions)
        {
            if(!All.TryGetValue(id,out var hero))All[id]=hero=new();
            hero.Name=noble.Name;hero.ClassId=noble.ClassId;hero.Count++;hero.Reigning=true;hero.Claimed=false;hero.Words="";
        }
    }
    internal static bool Claim(Player p)
    {
        if(!IsNamed(p.ObjectId)||All[p.ObjectId].Claimed||p.isSubClassActive()||p.getLevel()<=75)return false;
        All[p.ObjectId].Claimed=true;
        if(p.getClan() is {Level:>=CLAN_LEVEL} clan)
        {
            clan.Reputation+=OlympiadConfig.CLAN_HERO_POINTS;
            foreach(var m in GameWorld.Current.Everyone)if(m.getClan()==clan)m.sendPacket(new SystemMessage(M.CLAN_MEMBER_C1_WAS_NAMED_A_HERO_S2_POINTS_HAVE_BEEN_ADDED_TO_YOUR_CLAN_S_REPUTATION_SCORE).addString(p.getName()).addInt(OlympiadConfig.CLAN_HERO_POINTS));
            clan.broadcastToOnlineMembers(new(clan));
        }
        p.setHero(true);p.broadcastPacket(new SocialAction(p.ObjectId,GLORY));Note(p,2,0);p.store();return true;
    }
    /// <summary>Writes a deed into the diary heroes show to everybody.</summary>
    internal static void Note(Player p,int action,int what)
    {
        if(!p.isNoble())return;
        var deeds=Olympiad.Book.Deeds;if(!deeds.TryGetValue(p.ObjectId,out var own))deeds[p.ObjectId]=own=[];
        own.Add(new(GameWorld.Millis,action,what));GameWorld.Current.SaveRequested=true;
    }
    internal static void List(Player p)
    {
        var rows=All.Where(h=>h.Value.Reigning).ToArray();
        p.Post(WorldPackets.Extended(ServerPackets.EX_HERO_LIST,[rows.Length,..rows.SelectMany(h=>
        {
            int id=People.ProgressOf(h.Key)?.ClanId??0;var clan=id==0?null:ClanTable.getInstance().getClan(id);
            return new object[]{h.Value.Name,h.Value.ClassId,clan?.Name??"",clan?.CrestId??0,clan?.AllianceName??"",clan?.AllyCrestId??0,h.Value.Count};
        })]));
    }
    internal static bool Speak(Player p,string words)
    {
        if(!p.isHero()||words.Length>300||!All.TryGetValue(p.ObjectId,out var hero))return false;
        hero.Words=words;GameWorld.Current.SaveRequested=true;return true;
    }
    static int Of(int job)=>All.FirstOrDefault(h=>h.Value.Reigning&&h.Value.ClassId==job).Key;
    static string Stamp(long time,string format)=>DateTimeOffset.FromUnixTimeMilliseconds(time).LocalDateTime.ToString(format,System.Globalization.CultureInfo.InvariantCulture);
    /// <summary>The links of the hero window: _diary?class=N&amp;page=N and _match?class=N&amp;page=N.</summary>
    internal static bool Follow(Player p,string command)
    {
        var f=command[(command.IndexOf('?')+1)..].Split('&').Select(x=>x.Split('=')).Where(x=>x.Length==2).ToDictionary(x=>x[0],x=>x[1]);
        if(!int.TryParse(f.GetValueOrDefault("class"),out int job)||!int.TryParse(f.GetValueOrDefault("page"),out int page)||page<1||Of(job) is not (>0 and var id))return false;
        if(command.StartsWith("_diary",StringComparison.Ordinal))
        {
            string words=System.Text.RegularExpressions.Regex.Replace(All[id].Words,"<.*?>","").Replace("<","&lt;").Replace(">","&gt;");
            var deeds=(Olympiad.Book.Deeds.GetValueOrDefault(id)??[]).AsEnumerable().Reverse().Select(d=>
                $"<tr><td width=270><font color=\"LEVEL\">{Stamp(d.Time,"yyyy-MM-dd HH")}:xx</font></td></tr><tr><td width=270>{Told(d)}</td></tr><tr><td>&nbsp;</td></tr>").ToArray();
            Pages(p,"herodiary",deeds,page,DIARY_PAGE,"_diary",job,("%heroname%",All[id].Name),("%message%",words));return true;
        }
        var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;long month=new DateTimeOffset(new DateTime(now.Year,now.Month,1)).ToUnixTimeMilliseconds();
        var fights=Olympiad.Book.Fights.Where(x=>(x.One==id||x.Two==id)&&x.Start<month).ToArray();int Result(FightRecord x)=>x.Winner==0?0:x.Winner==1==(x.One==id)?1:2;
        string[] results=["<font color=\"ffff00\">draw</font>","<font color=\"00ff00\">victory</font>","<font color=\"ff0000\">loss</font>"];
        var rows=fights.Select(x=>
        {
            var (foe,trade)=x.One==id?(x.Two,x.TwoClass):(x.One,x.OneClass);
            return $"<tr><td width=220><font color=\"LEVEL\">{Stamp(x.Start,"yyyy-MM-dd HH:mm")}</font>&nbsp;&nbsp;{results[Result(x)]}</td><td width=50 align=right>{(x.Classed?"<font color=\"FFFF99\">cls</font>":"<font color=\"999999\">non-cls<font>")}</td></tr>"
                +$"<tr><td width=220>vs {People.NameOf(foe)??""} ({PlayerClasses.NameOf(trade)})</td><td width=50 align=right>({x.Time/1000%3600/60:00}:{x.Time/1000%60:00})</td></tr><tr><td colspan=2>&nbsp;</td></tr>";
        }).ToArray();
        Pages(p,"herohistory",rows,page,FIGHT_PAGE,"_match",job,("%heroname%",All[id].Name),("%win%",fights.Count(x=>Result(x)==1)),("%draw%",fights.Count(x=>Result(x)==0)),("%loos%",fights.Count(x=>Result(x)==2)));return true;
    }
    static string Told(DeedRecord d)=>d.Action switch
    {
        1=>(NpcData.getInstance().getTemplate(d.What)?.Name??"A raid boss")+" was defeated",2=>"Gained Hero status",3=>(CastleManager.getInstance().getCastleById(d.What)?.getName()??"A")+" Castle was successfuly taken",_=>""
    };
    static void Pages(Player p,string file,string[] rows,int page,int size,string link,int job,params (string Key,object Value)[] fill)
    {
        var html=new NpcHtmlMessage(0);html.setFile(p,"data/html/olympiad/"+file+".htm");
        string Button(string text,int to)=>$"<button value=\"{text}\" action=\"bypass {link}?class={job}&page={to}\" width=60 height=25 back=\"L2UI_ct1.button_df\" fore=\"L2UI_ct1.button_df\">";
        html.replace("%list%",string.Concat(rows.Skip((page-1)*size).Take(size).Select((r,i)=>$"<tr><td><table width=270{(i%2==0?" bgcolor=\"131210\"":"")}>{r}</table></td></tr>")));
        html.replace("%buttprev%",rows.Length>page*size?Button("Prev",page+1):"");html.replace("%buttnext%",page>1?Button("Next",page-1):"");
        foreach(var (key,value) in fill)html.replace(key,value);
        p.sendPacket(html);
    }
}
