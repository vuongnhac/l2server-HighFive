using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>"minute hour day month weekday" with lists, ranges and steps; "|" separates alternatives (Java SchedulingPattern).</summary>
internal static class Cron
{
    static bool Fits(string field,int value,int low)
    {
        foreach(string part in field.Split(','))
        {
            string[] step=part.Split('/');int every=step.Length>1?int.Parse(step[1]):1,from=low,to=int.MaxValue;
            if(step[0]!="*"){string[] ends=step[0].Split('-');from=int.Parse(ends[0]);to=ends.Length>1?int.Parse(ends[1]):step.Length>1?int.MaxValue:from;}
            if(value>=from&&value<=to&&(value-from)%every==0)return true;
        }
        return false;
    }
    internal static bool Matches(string pattern,DateTime at)=>pattern.Split('|').Any(p=>p.Split(' ',StringSplitOptions.RemoveEmptyEntries) is {Length:5} f
        &&Fits(f[0],at.Minute,0)&&Fits(f[1],at.Hour,0)&&Fits(f[2],at.Day,1)&&Fits(f[3],at.Month,1)&&(Fits(f[4],(int)at.DayOfWeek,0)||at.DayOfWeek==DayOfWeek.Sunday&&Fits(f[4],7,0)));
    /// <summary>The first full minute after a moment that fits, in unix milliseconds.</summary>
    internal static long Next(string pattern,long after)
    {
        var at=DateTimeOffset.FromUnixTimeMilliseconds(after).LocalDateTime;at=new DateTime(at.Year,at.Month,at.Day,at.Hour,at.Minute,0).AddMinutes(1);
        for(var end=at.AddYears(4);at<end;at=at.AddMinutes(1))
            if(Matches(pattern,at))return new DateTimeOffset(at).ToUnixTimeMilliseconds();
        throw new FormatException("The schedule never comes: "+pattern);
    }
}
/// <summary>What both arenas have in common.</summary>
internal static class Arenas
{
    internal static void Reward(Player p,int id,long amount)
    {
        if(amount<=0)return;
        switch(id)
        {
            case CafePoints.ITEM:CafePoints.Change(p,amount,1);break;
            case -200:p.getClan()?.addReputationScore((int)amount);break;
            case -300:p.setFame((int)(p.getFame()+amount));p.sendPacket(new SystemMessage(M.YOU_HAVE_ACQUIRED_S1_REPUTATION).addInt((int)amount));break;
            case >0:p.addItem(ItemProcessType.REWARD,id,amount,p,true);break;
        }
    }
    internal static bool Busy(Player p)
    {
        if(!OlympiadManager.getInstance().isRegistered(p)&&!p.InOlympiad&&!p.isRegisteredOnEvent())return false;
        p.sendPacket(M.YOU_CANNOT_BE_SIMULTANEOUSLY_REGISTERED_FOR_PVP_MATCHES_SUCH_AS_THE_OLYMPIAD_UNDERGROUND_COLISEUM_AERIAL_CLEFT_KRATEI_S_CUBE_AND_HANDY_S_BLOCK_CHECKERS);return true;
    }
    internal static bool Cursed(Player p){if(!p.isCursedWeaponEquipped())return false;p.sendPacket(M.YOU_CANNOT_REGISTER_WHILE_IN_POSSESSION_OF_A_CURSED_WEAPON);return true;}
    internal static void Fell(Player p,Creature? killer){CubeHall.Own.Fell(p,killer);Coliseum.Own.Fell(p,killer);}
    internal static void Left(Player p){CubeHall.Own.Quit(p);Coliseum.Own.Left(p);}
    /// <summary>Whether a skill may carry somebody off. It costs the place in the cube and never works in the coliseum.</summary>
    internal static bool Releases(Player p){if(p.PitState!=0)return false;CubeHall.Own.Quit(p);return true;}
    internal static void Heal(Creature c){c.setCurrentHp(c.getMaxHp());c.setCurrentMp(c.getMaxMp());if(c is Player p)p.setCurrentCp(p.getMaxCp());}
    internal static void Rise(Player p){p.restoreExp(100);p.doRevive();Heal(p);}
}

/// <summary>One of the three cubes: up to 25 fighters of similar level against monsters and each other.</summary>
internal sealed class CubeMatch
{
    const int LIFE=1200000,WATCHER=18601,OTHER_WATCHER=18602;
    static readonly Location Outside=new(-70381,-70937,-1428);
    readonly int[] doorsA,doorsB;readonly Location[] rooms,cells,posts;
    readonly Skill[] buffs;readonly (int Id,long Amount,bool Counts)[] rewards;readonly Dictionary<string,int> rules;
    internal readonly int Id,Manager,Min,Max,Least,Most;
    /// <summary>Those who signed up for the next match, and those in the present one.</summary>
    internal readonly List<Player> Next=[],Inside=[];
    internal KrateiArena Board;
    readonly List<Npc> watchers=[];readonly List<ScheduledFuture> clocks=[];
    bool turned,watched;
    internal bool Playing {get;private set;}
    internal CubeMatch(XElement x)
    {
        int I(string n)=>(int)x.Attribute(n)!;
        Id=I("id");Manager=I("manager");Min=I("minLevel");Max=I("maxLevel");Least=I("minPlayers");Most=I("maxPlayers");Board=new(Id);
        int[] Doors(string n)=>[..((string)x.Element(n)!.Attribute("list")!).Split(',').Select(int.Parse)];
        Location[] Points(string n)=>[..x.Element(n)!.Elements("point").Select(p=>new Location((int)p.Attribute("x")!,(int)p.Attribute("y")!,(int)p.Attribute("z")!))];
        doorsA=Doors("doorA");doorsB=Doors("doorB");rooms=Points("waitLocations");cells=Points("battleLocations");posts=Points("watcherLocations");
        buffs=[..x.Element("buffs")!.Elements("skill").Select(s=>SkillData.getInstance().getSkill((int)s.Attribute("id")!,(int)s.Attribute("level")!)).OfType<Skill>()];
        rewards=[..x.Element("rewards")!.Elements("item").Select(i=>((int)i.Attribute("id")!,(long)i.Attribute("amount")!,(bool?)i.Attribute("useModifers")==true))];
        rules=x.Element("add_parameters")!.Elements("set").ToDictionary(s=>(string)s.Attribute("name")!,s=>(int)s.Attribute("value")!);
    }
    static T One<T>(T[] all)=>all[Rnd.get(all.Length)];
    static void Turn(int[] doors,bool open){foreach(int id in doors)if(DoorData.getInstance().getDoor(id) is {} d){if(open)d.openMe();else d.closeMe();}}
    void Count(M text,int seconds)
    {
        for(int i=0;i<seconds;i++){int left=seconds-i;clocks.Add(ThreadPool.schedule(()=>{foreach(var p in Inside)p.sendPacket(new SystemMessage(text).addInt(left));},i*1000));}
    }
    /// <summary>Takes everybody who waits beside the manager to the room before the cube.</summary>
    internal bool Gather(Npc manager)
    {
        if(Playing||Next.Count<Least)return false;
        foreach(var p in Next.Where(p=>!p.isInsideRadius3D(manager,PlayerConfig.ALT_PARTY_RANGE)).ToArray())Drop(p);
        if(Next.Count<2)return false;
        Board=new(Id);Inside.AddRange(Next.Take(Most));Next.RemoveRange(0,Inside.Count);
        foreach(var p in Inside){Board.Join(p.Q);p.teleToLocation(One(rooms),true);}
        Count(M.THE_MATCH_WILL_START_IN_S1_SECOND_S,10);return true;
    }
    internal void Begin()
    {
        Playing=true;turned=false;watched=false;Doors();Watchers();
        foreach(var p in Inside.ToArray()){p.setCanRevive(false);Enter(p);}
        Board.Publish();
        clocks.Add(ThreadPool.schedule(()=>Count(M.THE_GAME_WILL_END_IN_S1_SECOND_S_2,10),LIFE-11000));clocks.Add(ThreadPool.schedule(End,LIFE));
        clocks.Add(ThreadPool.scheduleAtFixedRate(Doors,rules["doorRotationTime"]*1000,rules["doorRotationTime"]*1000));
        clocks.Add(ThreadPool.scheduleAtFixedRate(Watchers,rules["watcherRotationTime"]*1000,rules["watcherRotationTime"]*1000));
    }
    void Doors(){turned=!turned;Turn(turned?doorsB:doorsA,true);Turn(turned?doorsA:doorsB,false);}
    void Watchers()
    {
        foreach(var n in watchers)n.deleteMe();watchers.Clear();
        foreach(var at in posts)if(WorldScript.addSpawn(watched?OTHER_WATCHER:WATCHER,at,false,0) is {} n){n.disableCoreAI(true);n.setImmobilized(true);watchers.Add(n);}
        watched=!watched;
    }
    internal void Enter(Player p)
    {
        p.teleToLocation(One(cells),true);Arenas.Heal(p);if(p.Beast is {} pet)Arenas.Heal(pet);
        foreach(var s in buffs){s.applyEffects(p,p);if(p.Beast is {} beast)s.applyEffects(beast,beast);}
    }
    internal void Fell(Player p)
    {
        int wait=rules["respawnTime"];
        for(int i=0;i<wait;i++){int left=wait-i;clocks.Add(ThreadPool.schedule(()=>{if(Inside.Contains(p)&&p.isDead())p.sendPacket(new SystemMessage(M.RESURRECTION_WILL_TAKE_PLACE_IN_THE_WAITING_ROOM_AFTER_S1_SECONDS).addInt(left));},i*1000));}
        clocks.Add(ThreadPool.schedule(()=>{if(Inside.Contains(p)&&p.isDead()){Strip(p);Arenas.Rise(p);p.teleToLocation(One(rooms),true);}},wait*1000));
    }
    static void Strip(Player p){p.stopAllEffects();p.Beast?.stopAllEffects();}
    /// <summary>Takes a player off the lists, wherever they are.</summary>
    internal bool Drop(Player p)
    {
        if(!Next.Remove(p)&&!Inside.Remove(p))return false;
        Board.Leave(p.Q);p.setRegisteredOnEvent(false);p.setCanRevive(true);return true;
    }
    internal void Forfeit(Player p)
    {
        if(Drop(p)){Strip(p);if(p.isDead())Arenas.Rise(p);p.Post(WorldPackets.Extended(ServerPackets.EX_PVP_MATCH_CC_RETIRE));}
        p.teleToLocation(Outside,true);
    }
    internal static void Expel(Player p)=>p.teleToLocation(Outside,true);
    internal void End()
    {
        if(!Playing)return;
        foreach(var c in clocks)c.cancel(false);clocks.Clear();Playing=false;Turn(doorsA,false);Turn(doorsB,false);foreach(var n in watchers)n.deleteMe();watchers.Clear();
        Board.Publish(0);var order=Inside.Select(p=>(Player:p,Points:Board.Score(p.Q))).OrderByDescending(x=>x.Points).ToArray();
        foreach(var p in Inside.ToArray())Forfeit(p);
        double share=.05;
        for(int i=0;i<order.Length;i++)
        {
            var (p,points)=order[i];if(points<rules["minPoints"])continue;
            int count=(int)(points*share*(1+order.Length/(i+1)*.04));share-=.0016;if(count<=0)continue;
            p.addExpAndSp(count*rules["expModifier"],count*rules["spModifier"]);foreach(var (id,amount,counts) in rewards)Arenas.Reward(p,id,counts?count:amount);
        }
    }
}
/// <summary>Kratei's Cube: a match on every hour and half hour (Java KrateisCubeManager).</summary>
internal sealed class CubeHall
{
    const int HOST=32503;const long MINUTE=60000;
    internal static CubeHall Own=>GameWorld.Current.Service<CubeHall>();
    static readonly Lazy<XElement[]> rows=new(()=>[..XElement.Load(DataFile.At("KrateisCube.xml")).Elements("arena")]);
    CubeMatch[] matches=[];
    ScheduledFuture? clock;readonly List<ScheduledFuture> calls=[];
    internal bool Registering {get;private set;}
    internal long Closes {get;private set;}
    internal CubeMatch? Match(int id)=>matches.FirstOrDefault(m=>m.Id==id);
    static Npc? Host=>World.getNpc(HOST);
    internal void Open(){if(Host==null)return;matches=[..rows.Value.Select(x=>new CubeMatch(x))];Register();}
    static void Shout(NpcStringId text,params string[] values){if(Host is {} h)h.broadcastPacket(new NpcSay(h.ObjectId,ChatType.NPC_SHOUT,h.getId(),text).addStringParameters(values));}
    void Register()
    {
        Registering=true;var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;var hour=new DateTime(now.Year,now.Month,now.Day,now.Hour,0,0);
        var at=new[]{27,57,87}.Select(m=>hour.AddMinutes(m)).First(t=>t>now);Closes=new DateTimeOffset(at).ToUnixTimeMilliseconds();long left=Closes-GameWorld.Millis;
        Shout(NpcStringId.YOU_HAVE_S1_MINUTE_S_TO_REGISTER_FOR_THE_MATCH,Math.Max(1,(left+MINUTE/2)/MINUTE).ToString());
        foreach(var (minutes,text) in new[]{(5,NpcStringId.THERE_ARE_5_MINUTES_REMAINING_TO_REGISTER_FOR_KRATEI_S_CUBE_MATCH),(3,NpcStringId.THERE_ARE_3_MINUTES_REMAINING_TO_REGISTER_FOR_KRATEI_S_CUBE_MATCH),(1,NpcStringId.THERE_ARE_1_MINUTES_REMAINING_TO_REGISTER_FOR_KRATEI_S_CUBE_MATCH)})
            if(left>=minutes*MINUTE)calls.Add(ThreadPool.schedule(()=>Shout(text),left-minutes*MINUTE));
        clock=ThreadPool.schedule(()=>
        {
            Registering=false;calls.Clear();Shout(NpcStringId.THE_MATCH_WILL_BEGIN_IN_S1_MINUTE_S,"3");clock=ThreadPool.schedule(Prepare,3*MINUTE);
        },left);
    }
    void Prepare()
    {
        var ready=Host is {} host?matches.Where(m=>m.Gather(host)).ToArray():[];
        if(ready.Length==0){Register();return;}
        Shout(NpcStringId.THE_MATCH_WILL_BEGIN_SHORTLY);clock=ThreadPool.schedule(()=>{foreach(var m in ready)m.Begin();clock=ThreadPool.schedule(Register,3*MINUTE);},11000);
    }
    internal void Quit(Player p){foreach(var m in matches)if(m.Drop(p))return;}
    internal void Fell(Player p,Creature? killer)
    {
        if(matches.FirstOrDefault(m=>m.Playing&&m.Inside.Contains(p)) is not {} match)return;
        match.Fell(p);if(killer?.asPlayer() is {} by&&by!=p&&match.Inside.Contains(by))match.Board.addPoints(by.Q,true);
    }
    internal bool Link(Player p,Npc npc,string verb,string rest)
    {
        void Page(string n)=>npc.showChatWindow(p,$"data/html/krateisCube/{npc.getId()}-{n}.htm");
        if(npc.T.Kind=="KrateisMatchManager")
        {
            var here=matches.FirstOrDefault(m=>m.Manager==npc.getId());bool member=here?.Inside.Contains(p)==true;
            switch(verb)
            {
                case "teletoarena":
                    if(!member){p.sendPacket(M.YOU_CANNOT_ENTER_BECAUSE_YOU_DO_NOT_MEET_THE_REQUIREMENTS);CubeMatch.Expel(p);}
                    else if(here!.Playing)here.Enter(p);else Page("01");
                    return true;
                case "telefromarena":if(member)here!.Forfeit(p);else CubeMatch.Expel(p);return true;
            }
            return false;
        }
        switch(verb)
        {
            case "register":
                if(p.P.Bag.Used()>=p.getInventoryLimit()*.8){p.sendPacket(M.YOU_CAN_PROCEED_ONLY_WHEN_THE_INVENTORY_WEIGHT_IS_BELOW_80_PERCENT_AND_THE_QUANTITY_IS_BELOW_90_PERCENT);Page("08");return true;}
                bool known=matches.Any(m=>m.Next.Contains(p)||m.Inside.Contains(p));
                if(!known&&Arenas.Busy(p)||p.Q.Group?.Squad!=null&&Arenas.Busy(p)||Arenas.Cursed(p))return true;
                if(!int.TryParse(rest,out int id)||Match(id) is not {} match)Page("09");
                else if(p.getLevel()<match.Min||p.getLevel()>match.Max)Page("06");
                else if(!Registering)Page("07");
                else if(known)Page("04");
                else {match.Next.Add(p);p.setRegisteredOnEvent(true);Page("03");}
                return true;
            case "seelist":Page(p.getLevel()<70?"09":"02");return true;
            case "cancel":foreach(var m in matches)if(m.Next.Contains(p)&&m.Drop(p)){Page("05");break;}return true;
            case "teleporttofi":p.teleToLocation(new Location(-59193,-56893,-2034),true);return true;
        }
        return false;
    }
}

internal sealed class PitFame{public string Leader {get;set;}="";public int Wins {get;set;}}
internal sealed class PitRecord
{
    public long Begins {get;set;}
    public long Ends {get;set;}
    public Dictionary<int,PitFame> Best {get;set;}=[];
}
/// <summary>A party that signed up for the coliseum. Side is its team once it is called.</summary>
internal sealed class Squad(HighFiveQuests.Party party,Pit pit)
{
    internal HighFiveQuests.Party Party=>party;
    internal Pit Pit=>pit;
    internal readonly long At=GameWorld.Now;
    internal PitTeam? Side;
    internal Player[] Members=>[..party.Members.Select(q=>GameWorld.Current.Of(q)).OfType<Player>()];
}
internal sealed class PitTeam(int index,int tower,Location at)
{
    internal enum Result {OPEN,WON,LOST}
    internal int Index=>index;
    internal Team Colour=>index==1?Team.BLUE:Team.RED;
    internal Location At=>at;
    internal Squad? Squad;
    /// <summary>Everybody who was taken into the arena, also when the party broke up since.</summary>
    internal Player[] Fighters=[];
    internal HighFiveQuests.Party? LastFoe;
    internal int Kills,Wins;
    internal Result Fate;
    internal Npc? Tower;
    internal void Raise()
    {
        var s=new SpawnPoint(tower);s.setXYZ(at);s.setAmount(1);s.stopRespawn();Tower=s.doSpawn(false);
        if(Tower is {} t){t.Prey=p=>p.PitState!=0&&p.getTeam()!=Colour;t.Side=Colour;t.Fallen=()=>Tower=null;t.broadcastInfo();}
    }
    internal void Raze(){if(Tower is {} t){t.Fallen=null;t.deleteMe();Tower=null;}}
    internal void Clean(){if(Squad is {} s)s.Party.Squad=null;Squad=null;LastFoe=null;Wins=0;Kills=0;Fate=Result.OPEN;Fighters=[];Raze();}
}
/// <summary>One arena of the coliseum: two parties, a tower each that brings the fallen back.</summary>
internal sealed class Pit
{
    internal const int WAITING=5;
    const long ROUND=600000,LULL=540000;
    static readonly double[] rise=[1,1,1.06,1.12,1.18,1.25,1.27,1.3,1.32,1.35,1.37];
    readonly (int[] Doors,Location At,List<Player> Players)[] rooms;
    readonly (int Id,long Amount,bool Rises)[] rewards;
    readonly int curator;
    internal readonly int Id,Min,Max;
    internal readonly PitTeam[] Teams;
    internal readonly List<Squad> Queue=[];
    internal bool Busy {get;private set;}
    ScheduledFuture? clock;
    internal Pit(XElement x)
    {
        static int I(XElement e,string n)=>(int)e.Attribute(n)!;static Location At(XElement e)=>new(I(e,"x"),I(e,"y"),I(e,"z"));
        Id=I(x,"id");Min=I(x,"minLvl");Max=I(x,"maxLvl");curator=I(x,"curator");Teams=[..x.Elements("tower").Select((t,i)=>new PitTeam(i,I(t,"id"),At(t)))];
        rooms=[..x.Elements("spawn").Select(s=>(((string)s.Attribute("doors")!).Split(',').Select(int.Parse).ToArray(),At(s),new List<Player>()))];
        rewards=[..x.Element("rewards")!.Elements("item").Select(i=>(I(i,"id"),(long)i.Attribute("amount")!,(bool?)i.Attribute("useModifers")==true))];
    }
    internal PitTeam Foe(PitTeam t)=>Teams[1-t.Index];
    void Tell(ServerPacket packet){foreach(var t in Teams)foreach(var p in t.Squad?.Members??[])p.sendPacket(packet);}
    void After(long delay,Action run){clock?.cancel(false);clock=ThreadPool.schedule(run,delay);}
    internal void Start(){if(clock==null)After(LULL,Round);}
    internal void Stop()
    {
        clock?.cancel(false);clock=null;Decide();Release();foreach(var t in Teams)t.Clean();Shut();foreach(var s in Queue)s.Party.Squad=null;Queue.Clear();Busy=false;
    }
    internal void Now()=>After(0,Round);
    void Shut(){foreach(var r in rooms){Swing(r.Doors,false);r.Players.Clear();}}
    static void Swing(int[] doors,bool open){foreach(int id in doors)if(DoorData.getInstance().getDoor(id) is {} d){if(open)d.openMe();else d.closeMe();}}
    /// <summary>The hour of a match is over, or one was won: the winner stays for the next party in the queue.</summary>
    void Round()
    {
        clock=null;Decide();Release();var best=Teams.FirstOrDefault(t=>t.Fate==PitTeam.Result.WON&&t.Squad!=null);foreach(var t in Teams)if(t!=best)t.Clean();Shut();
        Queue.RemoveAll(s=>{if(s.Party.Members.Count>1&&s.Party.Squad==s)return false;if(s.Party.Squad==s)s.Party.Squad=null;return true;});
        void Call(PitTeam t){var s=Queue[0];Queue.RemoveAt(0);t.Squad=s;s.Side=t;}
        if(best!=null&&Queue.Count>0)Call(Foe(best));
        else {best?.Clean();if(Queue.Count<2){Busy=false;After(LULL,Round);return;}Call(Teams[0]);Call(Teams[1]);}
        foreach(var t in Teams){t.Kills=0;t.Fate=PitTeam.Result.OPEN;}
        Busy=true;Countdown(60);
    }
    void Countdown(int left)
    {
        if(left==60)Tell(new ExShowScreenMessage(NpcStringId.MATCH_BEGINS_IN_S1_MINUTE_S_PLEASE_GATHER_AROUND_THE_ADMINISTRATOR,2,5000,"1"));
        else if(left>0)Tell(new ExShowScreenMessage(NpcStringId.S1_SECOND_S_REMAINING,2,left==30?5000:left==10?3000:1000,left.ToString()));
        else {Fight();return;}
        int next=left switch{60=>30,30=>10,10=>5,_=>left-1};After((left-next)*1000,()=>Countdown(next));
    }
    void Fight()
    {
        var host=World.getNpc(curator);
        if(host==null||Teams.Any(t=>t.Squad!.Members is var m&&(m.Length<UndergroundColiseumConfig.UC_PARTY_SIZE||m.Any(p=>!p.isInsideRadius3D(host,PlayerConfig.ALT_PARTY_RANGE)))))
        {
            Tell(new ExShowScreenMessage(NpcStringId.THE_MATCH_IS_AUTOMATICALLY_CANCELED_BECAUSE_YOU_ARE_TOO_FAR_FROM_THE_ADMISSION_MANAGER,2,5000));
            foreach(var t in Teams)t.Clean();Busy=false;After(LULL,Round);return;
        }
        After(ROUND,Round);Show(0,0);
        foreach(var t in Teams)
        {
            t.Fighters=t.Squad!.Members;
            for(int i=0;i<t.Fighters.Length;i++)
            {
                var p=t.Fighters[i];var room=rooms[i%3];p.PitState=1;p.setRegisteredOnEvent(true);p.PitKills=p.PitDeaths=0;p.PitReturn=p.getLocation();
                if(p.isDead())Arenas.Rise(p);p.teleToLocation(room.At,true);room.Players.Add(p);
            }
        }
        Show(1,0);foreach(var t in Teams){t.Raise();foreach(var p in t.Fighters)p.setTeam(t.Colour);}
    }
    object[] Side(PitTeam t)=>[t.Squad?.Members.Length??0,..(t.Squad?.Members??[]).SelectMany(p=>(object[])[p.getName(),p.PitKills,p.PitDeaths])];
    RawPacket Score=>new(WorldPackets.Extended(ServerPackets.EX_PVP_MATCH_USER_DIE,Teams[0].Kills,Teams[1].Kills));
    void Show(int kind,int winner)
    {
        Tell(new RawPacket(WorldPackets.Extended(ServerPackets.EX_PVP_MATCH_RECORD,[kind,winner,winner==0?0:3-winner,Teams[0].Kills,Teams[1].Kills,..Side(Teams[0]),..Side(Teams[1])])));
        if(kind==1)Tell(Score);
    }
    void Mark(PitTeam t,PitTeam.Result fate)
    {
        t.Fate=fate;
        if(fate==PitTeam.Result.WON)
        {
            Tell(new SystemMessage(t.Index==0?M.THE_BLUE_TEAM_IS_VICTORIOUS:M.THE_RED_TEAM_IS_VICTORIOUS));
            if(++t.Wins>1&&t.Squad is {} s&&s.Party.Members.Count>0)Coliseum.Own.Praise(Id,s.Party.Members[0].Name,t.Wins);
            // Nobody is paid twice in a row for beating the same party.
            if(t.LastFoe==null||t.LastFoe!=Foe(t).Squad?.Party)
                foreach(var p in t.Squad?.Members??[])foreach(var (id,amount,rises) in rewards)Arenas.Reward(p,id,rises?(long)(amount*(t.Wins>10?1.4:rise[t.Wins])):amount);
        }
        t.Raze();
    }
    /// <summary>Ends a match without a victory by the count of kills, then by who signed up first.</summary>
    void Decide()
    {
        var (a,b)=(Teams[0],Teams[1]);var won=Teams.FirstOrDefault(t=>t.Fate==PitTeam.Result.WON);
        if(won==null&&(a.Squad!=null||b.Squad!=null)&&Teams.Any(t=>t.Fighters.Length>0))
        {
            bool first=b.Squad==null||a.Squad!=null&&(a.Kills>b.Kills||a.Kills==b.Kills&&a.Squad.At<=b.Squad.At);
            won=first?a:b;if(Foe(won).Squad!=null)Mark(Foe(won),PitTeam.Result.LOST);Mark(won,PitTeam.Result.WON);
        }
        if(Teams.Any(t=>t.Fighters.Length>0))Show(2,won==null?0:won.Index+1);
        a.LastFoe=b.Squad?.Party;b.LastFoe=a.Squad?.Party;
    }
    void Release()
    {
        foreach(var t in Teams)
        {
            foreach(var p in t.Fighters.Where(p=>p.isOnline()&&p.PitState!=0))
            {
                Free(p);if(p.isDead())Arenas.Rise(p);
                if(p.PitReturn is {} at)p.teleToLocation(at,true);else p.teleToLocation(TeleportWhereType.TOWN);
            }
            t.Fighters=[];t.Raze();
        }
    }
    static void Free(Player p){p.setTeam(Team.NONE);p.PitState=0;p.setRegisteredOnEvent(false);}
    internal void Gone(Player p,PitTeam t)
    {
        t.Fighters=[..t.Fighters.Where(f=>f!=p)];Free(p);
        if(t.Fighters.Length==0){Mark(t,PitTeam.Result.LOST);Mark(Foe(t),PitTeam.Result.WON);Now();}
    }
    internal void Fell(Player p,PitTeam team,Player killer)
    {
        if(team.Fighters.Contains(killer)||!Foe(team).Fighters.Contains(killer))return;
        Foe(team).Kills++;p.PitDeaths++;killer.PitKills++;Tell(Score);
        // The first blood in a room opens its doors.
        if(p.PitState==1&&rooms.FirstOrDefault(r=>r.Players.Contains(p)) is {Players:not null} room){Swing(room.Doors,true);foreach(var q in room.Players)if(q.PitState==1)q.PitState=2;}
        if(team.Tower==null)
        {
            if(team.Fighters.All(f=>f.isDead())){Mark(team,PitTeam.Result.LOST);Mark(Foe(team),PitTeam.Result.WON);Now();}
            return;
        }
        ThreadPool.schedule(()=>
        {
            if(team.Tower==null||p.PitState==0||!p.isDead()||!p.isOnline())return;
            Location Near()=>new(team.At.getX()+Rnd.get(2,50),team.At.getY()+Rnd.get(10,100),team.At.getZ());
            Arenas.Rise(p);p.teleToLocation(Near(),true);if(p.Beast is {} pet&&!pet.isDead()){Arenas.Heal(pet);pet.teleToLocation(Near());}
        },UndergroundColiseumConfig.UC_RESS_TIME*1000L);
    }
}
/// <summary>The Underground Coliseum on weekend evenings (Java UndergroundColiseumManager and UCManager).</summary>
internal sealed class Coliseum
{
    internal static Coliseum Own=>GameWorld.Current.Service<Coliseum>();
    static readonly Lazy<XElement[]> rows=new(()=>[..XElement.Load(DataFile.At("UndergroundColiseum.xml")).Elements("arena")]);
    static readonly Location[][] doorsteps=
    [
        [new(-84451,-45452,-10728),new(-84580,-45587,-10728)],[new(-86154,-50429,-10728),new(-86118,-50624,-10728)],[new(-82009,-53652,-10728),new(-81802,-53665,-10728)],
        [new(-77603,-50673,-10728),new(-77586,-50503,-10728)],[new(-79186,-45644,-10728),new(-79309,-45561,-10728)]
    ];
    static PitRecord Book=>GameWorld.Current.Save.Coliseum;
    internal Pit[] Pits {get;private set;}=[];
    internal bool Started {get;private set;}
    internal void Open(){Pits=[..rows.Value.Select(x=>new Pit(x))];Plan();}
    void Plan()
    {
        if(Book.Ends<=GameWorld.Millis)
        {
            Book.Begins=Cron.Next(UndergroundColiseumConfig.UC_START_TIME,GameWorld.Millis);Book.Ends=Book.Begins+UndergroundColiseumConfig.UC_TIME_PERIOD*3600000L;GameWorld.Current.SaveRequested=true;
        }
        if(Book.Begins>GameWorld.Millis)ThreadPool.schedule(()=>Switch(true),Book.Begins-GameWorld.Millis);else Switch(true);
    }
    internal void Switch(bool on)
    {
        Started=on;foreach(var p in Pits)if(on)p.Start();else p.Stop();
        if(UndergroundColiseumConfig.UC_ALLOW_ANNOUNCE)World.broadcastToAllOnlinePlayers("Underground Coliseum has "+(on?"started!":"stopped!"));
        if(on)ThreadPool.schedule(()=>Switch(false),Math.Max(1000,Book.Ends-GameWorld.Millis));else Plan();
    }
    internal void Praise(int pit,string leader,int wins){Book.Best[pit]=new(){Leader=leader,Wins=wins};GameWorld.Current.SaveRequested=true;}
    (Pit Pit,PitTeam Team)? Of(Player p)
    {
        if(p.PitState!=0)foreach(var pit in Pits)foreach(var t in pit.Teams)if(t.Fighters.Contains(p))return (pit,t);
        return null;
    }
    internal void Fell(Player p,Creature? killer){if(killer?.asPlayer() is {} by&&by!=p&&Of(p) is var (pit,team))pit.Fell(p,team,by);}
    internal void Left(Player p){if(Of(p) is var (pit,team))pit.Gone(p,team);}
    internal bool Link(Player p,Npc npc,string verb,string rest)
    {
        void Page(string name,params (string,object)[] says)
        {
            var html=new NpcHtmlMessage(npc.ObjectId);html.setFile(p,$"data/html/undergroundColiseum/{name}.htm");foreach(var (k,v) in says)html.replace(k,v);
            html.replace("%objectId%",npc.ObjectId);p.sendPacket(html);p.sendPacket(ActionFailed.STATIC_PACKET);
        }
        _=int.TryParse(rest,out int id);var pit=Pits.FirstOrDefault(x=>x.Id==id);
        if(npc.T.Kind=="UCHelper")
        {
            if(verb!="coliseum"||id<0||id>=doorsteps.Length)return false;
            p.teleToLocation(doorsteps[id][Rnd.get(2)],true);return true;
        }
        var party=p.Q.Group;
        switch(verb)
        {
            case "register":
                if(party==null){Page("noTeam");return true;}
                if(Arenas.Busy(p)||Arenas.Cursed(p))return true;
                if(!Started){Page("notStarted");return true;}
                if(party.Members[0]!=p.Q){Page("notPartyLeader");return true;}
                if(party.Squad!=null){Page("alreadyRegistered");return true;}
                if(pit==null){p.sendMessage("This arena is temporarly unavailable.");return true;}
                var squad=new Squad(party,pit);
                if(squad.Members.FirstOrDefault(m=>m.getPlayerClass().level()<2||m.getLevel()<pit.Min||m.getLevel()>pit.Max) is {} odd){Page("wrongLevel",("%name%",odd.getName()));return true;}
                if(squad.Members.Length<UndergroundColiseumConfig.UC_PARTY_SIZE){Page("notEnoughMembers");return true;}
                if(pit.Queue.Count>=Pit.WAITING){Page("arenaFull");return true;}
                pit.Queue.Add(squad);party.Squad=squad;Page("registered");if(pit.Queue.Count>=2&&!pit.Busy)pit.Now();
                return true;
            case "cancel":
                if(party?.Members[0]==p.Q&&party.Squad is {Side:null} mine){mine.Pit.Queue.Remove(mine);party.Squad=null;Page("registrantionCanceled");}
                return true;
            case "bestteam":
                if(Book.Best.GetValueOrDefault(id) is {} best)Page("bestTeam",("%name%",best.Leader),("%best%",best.Wins));else Page("view-most-wins");
                return true;
            case "listteams":
                if(pit==null){p.sendMessage("This arena is temporarly unavailable.");return true;}
                Page("view-participating-teams",("%list%",string.Concat(Enumerable.Range(0,Pit.WAITING).Select(i=>$"{i+1}. (Participating Team: "
                    +(pit.Queue.ElementAtOrDefault(i) is {} s?$"<font color=00ffff>{string.Concat(s.Members.Select(m=>m.getName()+";"))}</font>":"Team")+")<br>"))));
                return true;
        }
        return false;
    }
}
