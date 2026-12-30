using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What the Grand Olympiad keeps about one noble in the current round.</summary>
internal sealed class NobleRecord
{
    public int ClassId {get;set;}
    public string Name {get;set;}="";
    public int Points {get;set;}
    public int Done {get;set;}
    public int Won {get;set;}
    public int Lost {get;set;}
    public int Drawn {get;set;}
    public int Week {get;set;}
    public int WeekClassed {get;set;}
    public int WeekFree {get;set;}
    public int WeekTeams {get;set;}
    internal NobleRecord Copy()=>(NobleRecord)MemberwiseClone();
}
internal sealed class HeroRecord
{
    public string Name {get;set;}="";
    public int ClassId {get;set;}
    public int Count {get;set;}
    public bool Reigning {get;set;}
    public bool Claimed {get;set;}
    public string Words {get;set;}="";
}
internal sealed record FightRecord(int One,int Two,int OneClass,int TwoClass,int Winner,long Start,long Time,bool Classed);
/// <summary>1 a raid boss fell, 2 became a hero, 3 took a castle.</summary>
internal sealed record DeedRecord(long Time,int Action,int What);
internal sealed class OlympiadRecord
{
    public int Cycle {get;set;}=1;
    /// <summary>0 while matches are fought, 1 while the results are being settled.</summary>
    public int Period {get;set;}
    public long End {get;set;}
    public long SettledAt {get;set;}
    public long NextWeek {get;set;}
    public Dictionary<int,NobleRecord> Nobles {get;set;}=[];
    public Dictionary<int,NobleRecord> LastRound {get;set;}=[];
    /// <summary>Reward points nobody has fetched yet.</summary>
    public Dictionary<int,int> Unclaimed {get;set;}=[];
    public Dictionary<int,HeroRecord> Heroes {get;set;}=[];
    public List<FightRecord> Fights {get;set;}=[];
    public Dictionary<int,List<DeedRecord>> Deeds {get;set;}=[];
}
internal static class OlympiadConfig
{
    internal const int START_HOUR=18,START_MINUTE=0,BUFFS=5,START_POINTS=10,WEEKLY_POINTS=10,CLASSED=5,FREE=9,TEAMS=6,DISPLAY=100,TOKEN=13722,MIN_MATCHES=15,TOKENS_PER_POINT=1000,HERO_POINTS=200,
        MAX_POINTS=10,WAIT=120,WEEK_ALL=70,WEEK_FREE=60,WEEK_CLASSED=30,WEEK_TEAMS=10,DIVIDER=5,CLAN_HERO_POINTS=1000;
    internal const long COMPETITION=21600000,BATTLE=300000,WEEK=604800000,VALIDATION=86400000,CLOSING=600000;
    internal static readonly int[] RANK_POINTS=[0,100,75,55,40,30];
    internal static int Reward(CompetitionType type)=>type switch{CompetitionType.CLASSED=>50,CompetitionType.NON_CLASSED=>40,_=>85};
}
/// <summary>The calendar, the standings and the waiting lists of the Grand Olympiad.</summary>
internal sealed class Olympiad
{
    const int MALE_SOUL=132,FEMALE_SOUL=133,MANAGER=31688,STADIUMS=160;
    static readonly int[] titles=[..Enumerable.Range(88,31),131,132,133,134];
    internal static Olympiad Current=>GameWorld.Current.Service<Olympiad>();
    internal static OlympiadRecord Book=>GameWorld.Current.Save.Olympiad;
    internal readonly Stadium[] Stadiums=Enumerable.Range(0,STADIUMS).Select(i=>new Stadium(i)).ToArray();
    internal readonly List<int> Free=[];
    internal readonly Dictionary<int,List<int>> Classed=[];
    internal readonly List<List<int>> Teams=[];
    internal bool InSession {get;private set;}
    long opens,closes;
    int idle,announced;
    ScheduledFuture? ending,weekly,opening,closing,matchmaker,announcer;
    static long Now=>GameWorld.Millis;
    static void Keep()=>GameWorld.Current.SaveRequested=true;
    internal static NobleRecord? Of(int id)=>Book.Nobles.GetValueOrDefault(id);
    internal long Left=>closes-Now;

    // The calendar
    /// <summary>Picks up where the last run left off.</summary>
    internal void Open()
    {
        if(Book.Period==1)
        {
            if(Book.SettledAt>Now){Rank();ThreadPool.schedule(Settle,Book.SettledAt-Now);return;}
            Book.Cycle++;Book.Period=0;Book.Nobles.Clear();NewRound();
        }
        else if(Book.End<Now)NewRound();
        else WatchWeeks();
        Plan();
    }
    void NewRound()
    {
        World.broadcastToAllOnlinePlayers(new SystemMessage(M.ROUND_S1_OF_THE_GRAND_OLYMPIAD_GAMES_HAS_STARTED).addInt(Book.Cycle));
        var now=DateTimeOffset.FromUnixTimeMilliseconds(Now).LocalDateTime;
        Book.End=new DateTimeOffset(new DateTime(now.Year,now.Month,1,12,0,0).AddMonths(1)).ToUnixTimeMilliseconds();
        Book.NextWeek=Now+OlympiadConfig.WEEK;WatchWeeks();Keep();
    }
    void WatchWeeks()
    {
        weekly?.cancel(false);
        weekly=ThreadPool.scheduleAtFixedRate(()=>
        {
            if(Book.Period==1)return;
            foreach(var n in Book.Nobles.Values)
            {
                n.Points=Math.Clamp(n.Points+OlympiadConfig.WEEKLY_POINTS,0,n.Done*OlympiadConfig.MAX_POINTS+OlympiadConfig.WEEKLY_POINTS*4);
                n.Week=n.WeekClassed=n.WeekFree=n.WeekTeams=0;
            }
            Book.NextWeek=Now+OlympiadConfig.WEEK;Keep();
        },Math.Max(10,Book.NextWeek-Now),OlympiadConfig.WEEK);
    }
    /// <summary>Sets the end of the round and the next evening of matches.</summary>
    void Plan()
    {
        if(Book.Period==1)return;
        ending?.cancel(false);ending=ThreadPool.schedule(EndRound,Book.End-Now);
        var today=DateTimeOffset.FromUnixTimeMilliseconds(Now).LocalDateTime.Date.AddHours(OlympiadConfig.START_HOUR).AddMinutes(OlympiadConfig.START_MINUTE);
        opens=new DateTimeOffset(today).ToUnixTimeMilliseconds();
        if(opens+OlympiadConfig.COMPETITION<=Now)opens=new DateTimeOffset(today.AddDays(1)).ToUnixTimeMilliseconds();
        closes=opens+OlympiadConfig.COMPETITION;
        opening?.cancel(false);opening=ThreadPool.schedule(Begin,Math.Max(10,opens-Now));
    }
    void Begin()
    {
        if(Book.Period!=0)return;
        InSession=true;
        World.broadcastToAllOnlinePlayers(new SystemMessage(M.SHARPEN_YOUR_SWORDS_TIGHTEN_THE_STITCHING_IN_YOUR_ARMOR_AND_MAKE_HASTE_TO_A_GRAND_OLYMPIAD_MANAGER_BATTLES_IN_THE_GRAND_OLYMPIAD_GAMES_ARE_NOW_TAKING_PLACE));
        matchmaker=ThreadPool.scheduleAtFixedRate(Pair,30000,30000);announcer=ThreadPool.scheduleAtFixedRate(Announce,30000,500);
        if(Left>OlympiadConfig.CLOSING)ThreadPool.schedule(()=>World.broadcastToAllOnlinePlayers(new SystemMessage(M.THE_GRAND_OLYMPIAD_REGISTRATION_PERIOD_HAS_ENDED)),Left-OlympiadConfig.CLOSING);
        closing=ThreadPool.schedule(Finish,Left);
    }
    void Finish()
    {
        if(Book.Period!=0)return;
        InSession=false;
        World.broadcastToAllOnlinePlayers(new SystemMessage(M.MUCH_CARNAGE_HAS_BEEN_LEFT_FOR_THE_CLEANUP_CREW_OF_THE_OLYMPIAD_STADIUM_BATTLES_IN_THE_GRAND_OLYMPIAD_GAMES_ARE_NOW_OVER));
        CleanUp();
    }
    /// <summary>The evening is over once the last match has been fought.</summary>
    void CleanUp()
    {
        if(Stadiums.Any(s=>s.Busy)){ThreadPool.schedule(CleanUp,60000);return;}
        matchmaker?.cancel(false);announcer?.cancel(false);
        Free.Clear();Classed.Clear();Teams.Clear();Keep();Plan();
    }
    internal void EndRound()
    {
        World.broadcastToAllOnlinePlayers(new SystemMessage(M.ROUND_S1_OF_THE_GRAND_OLYMPIAD_GAMES_HAS_NOW_ENDED).addInt(Book.Cycle));
        weekly?.cancel(false);opening?.cancel(false);ending?.cancel(false);
        Book.Period=1;Heroes.Crown(Champions());
        Book.LastRound=Book.Nobles.ToDictionary(n=>n.Key,n=>n.Value.Copy());
        Book.SettledAt=Now+OlympiadConfig.VALIDATION;Rank();
        ThreadPool.schedule(Settle,OlympiadConfig.VALIDATION);Keep();
    }
    void Settle()
    {
        World.broadcastToAllOnlinePlayers("Olympiad Validation Period has ended");
        Book.Period=0;Book.Cycle++;Book.Nobles.Clear();NewRound();
        // Matches of the last evening may still have been waiting for their clean-up.
        InSession=false;closing?.cancel(false);matchmaker?.cancel(false);announcer?.cancel(false);Plan();
    }

    // Standings
    /// <summary>The best of each profession. Both soul hounds share one title.</summary>
    static List<(int Id,NobleRecord Noble)> Champions()
    {
        (int Id,NobleRecord Noble)? Best(int job)=>Book.Nobles.Where(n=>n.Value.ClassId==job&&n.Value.Done>=OlympiadConfig.MIN_MATCHES&&n.Value.Won>0)
            .OrderByDescending(n=>n.Value.Points).ThenByDescending(n=>n.Value.Won).ThenByDescending(n=>(double)n.Value.Won/n.Value.Done).Select(n=>((int,NobleRecord)?)(n.Key,n.Value)).FirstOrDefault();
        var all=titles.Where(j=>j is not (MALE_SOUL or FEMALE_SOUL)).Select(Best).OfType<(int Id,NobleRecord Noble)>().ToList();
        if(new[]{Best(MALE_SOUL),Best(FEMALE_SOUL)}.OfType<(int Id,NobleRecord Noble)>().OrderByDescending(n=>n.Noble.Points).ThenByDescending(n=>n.Noble.Done).ThenByDescending(n=>n.Noble.Won).Take(1).ToArray() is [var soul])all.Add(soul);
        return all;
    }
    /// <summary>Works out what everybody may fetch for the round that has just ended.</summary>
    static void Rank()
    {
        var order=Book.LastRound.Where(n=>n.Value.Done>=OlympiadConfig.MIN_MATCHES).OrderByDescending(n=>n.Value.Points).ThenByDescending(n=>n.Value.Done).ThenByDescending(n=>n.Value.Won).Select(n=>n.Key).ToArray();
        int Share(double part)=>(int)Math.Floor(order.Length*part+.5);
        int[] limits=[Share(.01),Share(.10),Share(.25),Share(.50)];
        if(limits[0]==0)for(int i=0;i<4;i++)limits[i]++;
        for(int i=0;i<order.Length;i++)
        {
            if(Book.Nobles.GetValueOrDefault(order[i]) is not {Points:>0} noble)continue;
            int rank=Array.FindIndex(limits,l=>i+1<=l)+1;
            int points=(Heroes.IsNamed(order[i])?OlympiadConfig.HERO_POINTS:0)+OlympiadConfig.RANK_POINTS[rank==0?5:rank]+(noble.Won>0?10:5);
            noble.Points=0;Book.Unclaimed[order[i]]=points;
        }
        Keep();
    }
    internal static List<string> Leaders(int job)=>Book.LastRound.Values.Where(n=>(n.ClassId==job||job==MALE_SOUL&&n.ClassId==FEMALE_SOUL)&&n.Done>=OlympiadConfig.MIN_MATCHES)
        .OrderByDescending(n=>n.Points).ThenByDescending(n=>n.Done).ThenByDescending(n=>n.Won).Take(10).Select(n=>n.Name).Order(StringComparer.OrdinalIgnoreCase).ToList();
    internal static bool Ranked(int job)=>titles.Contains(job);
    internal static int LeftThisWeek(int id,CompetitionType? type)
    {
        var n=Of(id);
        return Math.Max(0,type switch
        {
            CompetitionType.CLASSED=>OlympiadConfig.WEEK_CLASSED-(n?.WeekClassed??0),CompetitionType.NON_CLASSED=>OlympiadConfig.WEEK_FREE-(n?.WeekFree??0),
            CompetitionType.TEAMS=>OlympiadConfig.WEEK_TEAMS-(n?.WeekTeams??0),_=>OlympiadConfig.WEEK_ALL-(n?.Week??0)
        });
    }
    /// <summary>The /olympiadstat command.</summary>
    internal static bool Report(Player p)
    {
        var who=p.Target==null?p:p.Target as Player;
        if(who?.isNoble()!=true){p.sendPacket(M.THIS_COMMAND_CAN_ONLY_BE_USED_BY_A_NOBLESSE);return false;}
        var n=Of(who.ObjectId);
        p.sendPacket(new SystemMessage(M.FOR_THE_CURRENT_GRAND_OLYMPIAD_YOU_HAVE_PARTICIPATED_IN_S1_MATCH_ES_S2_WIN_S_AND_S3_DEFEAT_S_YOU_CURRENTLY_HAVE_S4_OLYMPIAD_POINT_S).addInt(n?.Done??0).addInt(n?.Won??0).addInt(n?.Lost??0).addInt(n?.Points??0));
        p.sendPacket(new SystemMessage(M.YOU_HAVE_S1_MATCH_ES_REMAINING_THAT_YOU_CAN_PARTICIPATE_IN_THIS_WEEK_S2_1_VS_1_CLASS_MATCHES_S3_1_VS_1_MATCHES_S4_3_VS_3_TEAM_MATCHES)
            .addInt(LeftThisWeek(who.ObjectId,null)).addInt(LeftThisWeek(who.ObjectId,CompetitionType.CLASSED)).addInt(LeftThisWeek(who.ObjectId,CompetitionType.NON_CLASSED)).addInt(LeftThisWeek(who.ObjectId,CompetitionType.TEAMS)));
        return true;
    }

    // Matches
    void Pair()
    {
        if(Book.Period!=0||!InSession)return;
        var ready=Classed.Values.Where(l=>l.Count>=OlympiadConfig.CLASSED).ToList();
        bool classed=ready.Count>0,free=Free.Count>=OlympiadConfig.FREE,teams=Teams.Count>=OlympiadConfig.TEAMS;
        if(!classed&&!free&&!teams)
        {
            if(++idle<10)return;
            idle=0;
            foreach(int id in Free.Concat(Classed.Values.SelectMany(l=>l)))World.getPlayer(id)?.sendPacket(M.THE_GAMES_MAY_BE_DELAYED_DUE_TO_AN_INSUFFICIENT_NUMBER_OF_PLAYERS_WAITING);
            return;
        }
        idle=0;
        foreach(var s in Stadiums)
        {
            if(!classed&&!free&&!teams)return;
            if(s.Busy)continue;
            if(s.Id%4==0&&teams)
            {
                if(DrawTeams() is {} sides){s.Attach(new(s,CompetitionType.TEAMS,sides.One,sides.Two));continue;}
                teams=false;
            }
            if(s.Id%2==0&&classed)
            {
                (Player One,Player Two)? pair=null;
                while(ready.Count>0&&pair==null){var list=ready[Rnd.get(ready.Count)];pair=Draw(list);if(pair==null)ready.Remove(list);}
                if(pair is {} rivals){s.Attach(new(s,CompetitionType.CLASSED,[rivals.One],[rivals.Two]));continue;}
                classed=false;
            }
            if(free)
            {
                if(Draw(Free) is {} any){s.Attach(new(s,CompetitionType.NON_CLASSED,[any.One],[any.Two]));continue;}
                free=false;
            }
        }
    }
    static T Pull<T>(List<T> list){int at=Rnd.get(list.Count);var x=list[at];list.RemoveAt(at);return x;}
    static Player? Here(int id)=>World.getPlayer(id) is {Leaving:false} p?p:null;
    static (Player One,Player Two)? Draw(List<int> list)
    {
        while(list.Count>1)
        {
            int id=Pull(list);
            if(Here(id) is not {} one)continue;
            if(Here(Pull(list)) is {} two)return (one,two);
            list.Add(id);
        }
        return null;
    }
    (Player[] One,Player[] Two)? DrawTeams()
    {
        static Player[]? All(List<int> ids){var all=ids.Select(Here).OfType<Player>().ToArray();return all.Length==ids.Count&&all.Length>0?all:null;}
        while(Teams.Count>1)
        {
            var first=Pull(Teams);
            if(All(first) is not {} one)continue;
            if(All(Pull(Teams)) is {} two)return (one,two);
            Teams.Add(first);
        }
        return null;
    }
    /// <summary>The managers in town call out one match at a time.</summary>
    void Announce()
    {
        for(int i=0;i<Stadiums.Length;i++)
        {
            var s=Stadiums[announced++%Stadiums.Length];
            if(!s.TakeNews()||s.Match is not {} match)continue;
            var line=match.Type switch
            {
                CompetitionType.CLASSED=>NpcStringId.OLYMPIAD_CLASS_INDIVIDUAL_MATCH_IS_GOING_TO_BEGIN_IN_ARENA_S1_IN_A_MOMENT,CompetitionType.TEAMS=>NpcStringId.OLYMPIAD_CLASS_FREE_TEAM_MATCH_IS_GOING_TO_BEGIN_IN_ARENA_S1_IN_A_MOMENT,
                _=>NpcStringId.OLYMPIAD_CLASS_FREE_INDIVIDUAL_MATCH_IS_GOING_TO_BEGIN_IN_ARENA_S1_IN_A_MOMENT
            };
            foreach(var n in GameWorld.Current.Objects.Values.OfType<Npc>().Where(n=>n.Present&&n.getId()==MANAGER).ToArray())
                n.broadcastPacket(new NpcSay(n,ChatType.NPC_SHOUT,line).addStringParameter((s.Id+1).ToString()));
            return;
        }
    }
    internal Stadium? Hall(int id)=>id>=0&&id<Stadiums.Length?Stadiums[id]:null;
    internal void ForceOpen(){opening?.cancel(false);opens=Now;closes=Now+OlympiadConfig.COMPETITION;Begin();}
}
/// <summary>Enters nobles into the waiting lists and takes them off again.</summary>
internal sealed class OlympiadManager
{
    static readonly OlympiadManager instance=new();
    public static OlympiadManager getInstance()=>instance;
    static Olympiad All=>Olympiad.Current;
    static SystemMessage About(M id,Player who)=>new SystemMessage(id).addPcName(who);
    static bool Tell(Player p,M id){p.sendPacket(id);return false;}
    static CompetitionType? Waiting(Player p)
    {
        if(All.Teams.Any(t=>t.Contains(p.ObjectId)))return CompetitionType.TEAMS;
        if(All.Free.Contains(p.ObjectId))return CompetitionType.NON_CLASSED;
        return All.Classed.GetValueOrDefault(p.getBaseClass())?.Contains(p.ObjectId)==true?CompetitionType.CLASSED:null;
    }
    static CompetitionType? Fighting(Player p)=>All.Stadiums.Select(s=>s.Match).FirstOrDefault(m=>m?.Holds(p.ObjectId)==true)?.Type;
    public bool isRegistered(Player p)=>Waiting(p)!=null;
    public bool isRegisteredInComp(Player p)=>Waiting(p)!=null||Fighting(p)!=null;
    /// <summary>How many wait, as the page of the manager counts them.</summary>
    internal static int Opponents=>All.Free.Count+All.Classed.Count+All.Teams.Count;
    internal static bool Register(Player p,CompetitionType type,Npc desk)
    {
        if(!All.InSession)return Tell(p,M.THE_GRAND_OLYMPIAD_GAMES_ARE_NOT_CURRENTLY_IN_PROGRESS);
        if(All.Left<OlympiadConfig.CLOSING)return Tell(p,M.PARTICIPATION_REQUESTS_ARE_NO_LONGER_BEING_ACCEPTED);
        if(Olympiad.LeftThisWeek(p.ObjectId,null)<1)return Tell(p,M.THE_MAXIMUM_MATCHES_YOU_CAN_PARTICIPATE_IN_1_WEEK_IS_70);
        const M full=M.THE_TOTAL_NUMBER_OF_MATCHES_THAT_CAN_BE_ENTERED_IN_1_WEEK_IS_60_CLASS_IRRELEVANT_INDIVIDUAL_MATCHES_30_SPECIFIC_MATCHES_AND_10_TEAM_MATCHES;
        if(type!=CompetitionType.TEAMS)
        {
            if(!Fit(p,p,desk))return false;
            if(Olympiad.LeftThisWeek(p.ObjectId,type)<1)return Tell(p,full);
            if(type==CompetitionType.NON_CLASSED){All.Free.Add(p.ObjectId);p.sendPacket(M.YOU_ARE_CURRENTLY_REGISTERED_FOR_A_1V1_CLASS_IRRELEVANT_MATCH);return true;}
            if(!All.Classed.TryGetValue(p.getBaseClass(),out var own))All.Classed[p.getBaseClass()]=own=[];
            own.Add(p.ObjectId);p.sendPacket(M.YOU_HAVE_BEEN_REGISTERED_FOR_THE_GRAND_OLYMPIAD_WAITING_LIST_FOR_A_CLASS_SPECIFIC_MATCH);return true;
        }
        if(p.getParty() is not {} party||party.getMemberCount()!=Stadium.TEAM)return Tell(p,M.THE_REQUEST_CANNOT_BE_MADE_BECAUSE_THE_REQUIREMENTS_HAVE_NOT_BEEN_MET_TO_PARTICIPATE_IN_A_TEAM_MATCH_YOU_MUST_FIRST_FORM_A_3_MEMBER_PARTY);
        if(!party.isLeader(p))return Tell(p,M.ONLY_A_PARTY_LEADER_CAN_REQUEST_A_TEAM_MATCH);
        var team=party.getMembers();
        foreach(var m in team)
        {
            if(!Fit(m,p,desk))return false;
            if(Olympiad.LeftThisWeek(m.ObjectId,type)<1)return Tell(p,full);
        }
        if(team.Sum(m=>Olympiad.Of(m.ObjectId)!.Points)<10){p.sendMessage("Your team must have at least 10 points in total.");return false;}
        foreach(var m in team)m.sendPacket(M.YOU_ARE_CURRENTLY_REGISTERED_FOR_A_3_VS_3_CLASS_IRRELEVANT_TEAM_MATCH);
        All.Teams.Add(team.Select(m=>m.ObjectId).ToList());return true;
    }
    /// <summary>Whether a noble may enter; the one who asked is told why not.</summary>
    static bool Fit(Player noble,Player p,Npc desk)
    {
        bool No(M id){p.sendPacket(About(id,noble));return false;}
        if(!noble.isNoble())return No(M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_ONLY_NOBLESSE_CHARACTERS_CAN_PARTICIPATE_IN_THE_OLYMPIAD);
        if(noble.isSubClassActive())return No(M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_A_SUBCLASS_CHARACTER_CANNOT_PARTICIPATE_IN_THE_OLYMPIAD);
        if(noble.isCursedWeaponEquipped())return No(M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_THE_OWNER_OF_S2_CANNOT_PARTICIPATE_IN_THE_OLYMPIAD);
        if(!noble.isInventoryUnder90(true))return No(M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_YOU_CANNOT_PARTICIPATE_IN_THE_OLYMPIAD_BECAUSE_YOUR_INVENTORY_SLOT_EXCEEDS_80);
        if(noble.isRegisteredOnEvent()){p.sendMessage("You can't join olympiad while participating on an event.");return false;}
        if((Waiting(noble)??Fighting(noble)) is {} on)
            return No(on switch
            {
                CompetitionType.TEAMS=>M.C1_IS_ALREADY_REGISTERED_ON_THE_WAITING_LIST_FOR_THE_3_VS_3_CLASS_IRRELEVANT_TEAM_MATCH,CompetitionType.CLASSED=>M.C1_IS_ALREADY_REGISTERED_ON_THE_CLASS_MATCH_WAITING_LIST,
                _=>M.C1_IS_ALREADY_REGISTERED_ON_THE_WAITING_LIST_FOR_THE_CLASS_IRRELEVANT_INDIVIDUAL_MATCH
            });
        var book=Olympiad.Book.Nobles;
        if(!book.TryGetValue(noble.ObjectId,out var row))
        {
            book[noble.ObjectId]=row=new(){ClassId=noble.getBaseClass(),Name=noble.getName(),Points=OlympiadConfig.START_POINTS};GameWorld.Current.SaveRequested=true;
        }
        if(row.Points>0)return true;
        desk.showChatWindow(p,"data/html/olympiad/noble_nopoints1.htm");return false;
    }
    public bool unRegisterNoble(Player p)
    {
        if(!All.InSession)return Tell(p,M.THE_GRAND_OLYMPIAD_GAMES_ARE_NOT_CURRENTLY_IN_PROGRESS);
        if(!p.isNoble()){p.sendPacket(new SystemMessage(M.C1_DOES_NOT_MEET_THE_PARTICIPATION_REQUIREMENTS_ONLY_NOBLESSE_CHARACTERS_CAN_PARTICIPATE_IN_THE_OLYMPIAD).addString(p.getName()));return false;}
        if(Waiting(p)==null)return Tell(p,M.YOU_ARE_NOT_CURRENTLY_REGISTERED_FOR_THE_GRAND_OLYMPIAD);
        if(Fighting(p)!=null)return false;
        return Strike(p,true);
    }
    static bool Strike(Player p,bool tell)
    {
        if(All.Free.Remove(p.ObjectId)||All.Classed.GetValueOrDefault(p.getBaseClass())?.Remove(p.ObjectId)==true){if(tell)p.sendPacket(M.YOU_HAVE_BEEN_REMOVED_FROM_THE_GRAND_OLYMPIAD_WAITING_LIST);return true;}
        if(All.Teams.Find(t=>t.Contains(p.ObjectId)) is not {} team)return false;
        All.Teams.Remove(team);
        foreach(int id in team)World.getPlayer(id)?.sendPacket(M.YOU_HAVE_BEEN_REMOVED_FROM_THE_GRAND_OLYMPIAD_WAITING_LIST);
        return true;
    }
    /// <summary>The character leaves the game: off the lists, and lost to a match already begun.</summary>
    internal static void Gone(Player p)
    {
        if(All.Hall(p.OlympiadGame) is {Started:true,Match:{} match})match.Lost(p);
        Strike(p,false);p.OlympiadGame=-1;p.InOlympiad=p.OlympiadOn=false;
    }
    /// <summary>Where a pet, an item or a blow meets the rules of the stadium: true when two characters fight in the same match.</summary>
    internal static bool Rivals(Player a,Player b)=>a.InOlympiad&&b.InOlympiad&&a.OlympiadGame==b.OlympiadGame;

    // The pages of the managers and the monuments
    const string PAGES="data/html/olympiad/";
    static readonly (int Id,int Level)[] blessings=[(4357,2),(4342,2),(4356,3),(4355,3),(4351,6),(4345,3),(4358,3),(4359,3),(4360,3),(4352,2)];
    static void Page(Player p,Npc npc,string file,params (string Key,object Value)[] fill)
    {
        var html=new NpcHtmlMessage(npc.ObjectId);html.setFile(p,PAGES+file+".htm");html.replace("%objectId%",npc.ObjectId);
        foreach(var (key,value) in fill)html.replace(key,value);
        p.sendPacket(html);
    }
    internal static string Greeting(Player p,Npc npc,string usual)=>npc.getId() switch
    {
        31688 when p.isNoble()=>PAGES+"noble_main.htm",31690 or >=31769 and <=31772 when p.isHero()||p.isNoble()=>PAGES+"hero_main.htm",
        36402=>PAGES+(p.OlympiadBuffs<=0?"olympiad_nobuffs":p.OlympiadBuffs==OlympiadConfig.BUFFS?"olympiad_buffs":"olympiad_5buffs")+".htm",_=>usual
    };
    internal static bool Link(Player p,Npc npc,string verb,string rest)
    {
        if(npc.T.Kind!="OlympiadManager")return false;
        switch(verb)
        {
            case "olympiaddesc" when rest.Length>0&&char.IsAsciiDigit(rest[0])&&rest.All(char.IsAsciiLetterOrDigit):
                npc.showChatWindow(p,PAGES+(rest=="0"?"noble_main":"noble_desc"+rest)+".htm");return true;
            case "olympiadnoble" when int.TryParse(rest,out int what):Noble(p,npc,what);return true;
            case "olybuff" when int.TryParse(rest,out int which)&&which>=0&&which<blessings.Length:return Bless(p,npc,which);
            case "olympiad":return Monument(p,npc,rest);
            case "watchmatch":return Audience.List(p);
        }
        return false;
    }
    static void Noble(Player p,Npc npc,int what)
    {
        if(p.isCursedWeaponEquipped()){Page(p,npc,"noble_cursed_weapon");return;}
        if(p.getClassIndex()!=0){Page(p,npc,"noble_sub");return;}
        if(!p.isNoble()||p.getPlayerClass().level()<3){Page(p,npc,"noble_thirdclass");return;}
        var book=Olympiad.Book;
        switch(what)
        {
            case 0:
                if(Waiting(p)!=null)Page(p,npc,"noble_unregister");else Page(p,npc,"noble_desc2a",("%olympiad_period%",book.Period),("%olympiad_cycle%",book.Cycle),("%olympiad_opponent%",Opponents));
                break;
            case 1:instance.unRegisterNoble(p);break;
            case 2:
                static string Few(int n)=>(n<OlympiadConfig.DISPLAY?"Fewer than ":"More than ")+OlympiadConfig.DISPLAY;
                Page(p,npc,"noble_registered",("%listClassed%",Few(All.Classed.Values.Sum(l=>l.Count))),("%listNonClassedTeam%",Few(All.Teams.Count)),("%listNonClassed%",Few(All.Free.Count)));break;
            case 3:Page(p,npc,"noble_points1",("%points%",Olympiad.Of(p.ObjectId)?.Points??0));break;
            case 4:Register(p,CompetitionType.NON_CLASSED,npc);break;
            case 5:Register(p,CompetitionType.CLASSED,npc);break;
            case 6:Page(p,npc,book.Unclaimed.GetValueOrDefault(p.ObjectId)>0?"noble_settle":"noble_nopoints2");break;
            case 7:MultisellData.getInstance().separateAndSend(102,p,npc,false);break;
            case 8:MultisellData.getInstance().separateAndSend(103,p,npc,false);break;
            case 9:Page(p,npc,"noble_points2",("%points%",book.LastRound.GetValueOrDefault(p.ObjectId)?.Points??0));break;
            case 10:
                if(book.Unclaimed.Remove(p.ObjectId,out int points)){p.addItem(ItemProcessType.REWARD,OlympiadConfig.TOKEN,(long)points*OlympiadConfig.TOKENS_PER_POINT,p,true);p.store();}
                break;
            case 11:Register(p,CompetitionType.TEAMS,npc);break;
        }
    }
    static bool Bless(Player p,Npc npc,int which)
    {
        if(p.OlympiadBuffs<=0||!p.InOlympiad)return false;
        p.OlympiadBuffs--;npc.setTarget(p);
        var skill=SkillData.getInstance().getSkill(blessings[which].Id,blessings[which].Level)!;
        foreach(var on in p.Beast is {} beast?new Creature[]{p,beast}:[p]){npc.broadcastPacket(new MagicSkillUse(npc,on,skill.getId(),skill.getLevel(),0,0));skill.applyEffects(on,on);}
        npc.showChatWindow(p,Greeting(p,npc,""));
        if(p.OlympiadBuffs==0)npc.decayMe();
        return true;
    }
    static bool Monument(Player p,Npc npc,string rest)
    {
        var f=rest.Split(' ');
        switch(f[0])
        {
            case "2" when f.Length>1&&int.TryParse(f[1],out int job)&&Olympiad.Ranked(job):
                var names=Olympiad.Leaders(job);
                Page(p,npc,"olympiad_ranking",[..Enumerable.Range(1,10).Reverse().SelectMany(i=>new (string,object)[]{($"%place{i}%",i<=names.Count?i.ToString():""),($"%rank{i}%",i<=names.Count?names[i-1]:"")})]);return true;
            case "4":Heroes.List(p);return true;
            case "5":Page(p,npc,Heroes.Claim(p)?"hero_receive":"hero_notreceive");return true;
        }
        return false;
    }
}
