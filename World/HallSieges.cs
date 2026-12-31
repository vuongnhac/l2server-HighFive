using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A field clans fight over and on which attackers may raise a headquarters.</summary>
internal interface IBattlefield
{
    bool isInProgress();
    bool checkIsAttacker(Clan? clan);
    Camps Camps {get;}
}
/// <summary>The headquarters of the attacking clans on one battlefield.</summary>
internal sealed class Camps
{
    internal const int HEADQUARTERS=35062;
    readonly Dictionary<int,List<Npc>> all=[];
    internal int Count(Clan clan)=>all.GetValueOrDefault(clan.Id)?.Count??0;
    internal Location? Of(Clan? clan)=>clan!=null&&all.GetValueOrDefault(clan.Id)?.FirstOrDefault(n=>!n.isDead()) is {} n?new(n.X,n.Y,n.Z):null;
    internal void Strike(int clan){if(all.Remove(clan,out var own))foreach(var n in own){n.Fallen=null;n.deleteMe();}}
    internal void StrikeAll(){foreach(int c in all.Keys.ToArray())Strike(c);}
    internal void Pitch(Clan clan,Player p,bool strong)
    {
        var s=new SpawnPoint(HEADQUARTERS);s.setXYZ(p.X,p.Y,p.Z+50);s.setHeading(p.Heading);s.setAmount(1);s.stopRespawn();
        if(s.doSpawn(false) is not {} flag)return;
        flag.setTitle(clan.Name);flag.Prey=_=>true;flag.Toughness=strong?2:1;
        if(!all.TryGetValue(clan.Id,out var mine))all[clan.Id]=mine=[];
        mine.Add(flag);flag.Fallen=()=>{mine.Remove(flag);if(mine.Count==0)all.Remove(clan.Id);};
        long quiet=0;
        flag.Wounded=()=>{if(GameWorld.Now<quiet)return;quiet=GameWorld.Now+20000;foreach(var m in GameWorld.Current.Everyone.Where(m=>m.getClan()==clan).ToArray())m.sendPacket(M.YOUR_BASE_IS_BEING_ATTACKED);};
    }
    /// <summary>The battle fought around a character: for a castle, a fortress or a clan hall, in this order.</summary>
    internal static IBattlefield? Around(Creature c)
    {
        IBattlefield? field=CastleManager.getInstance().getCastle(c)?.getSiege();
        field??=FortManager.getInstance().Near(c.X,c.Y,c.Z)?.getSiege();field??=HallWar.Near(c);
        return field?.isInProgress()==true?field:null;
    }
    /// <summary>The headquarters the character's clan holds on the battlefield it stands on.</summary>
    internal static Location? For(Player p)=>Around(p) is {} f&&f.checkIsAttacker(p.getClan())?f.Camps.Of(p.getClan()):null;
}
/// <summary>What must outlast a restart about the battles for a clan hall.</summary>
internal sealed class HallWarRecord
{
    public long Next {get;set;}
    public List<int> Attackers {get;set;}=[];
    /// <summary>The colours, chosen warrior and fighters of the clans that fight with a champion.</summary>
    public Dictionary<int,HallContender> Contenders {get;set;}=[];
    /// <summary>War decrees handed in by the clans that want to play in Rainbow Springs, and by those that withdrew.</summary>
    public Dictionary<int,long> Decrees {get;set;}=[];
    public Dictionary<int,long> Withdrawn {get;set;}=[];
}
internal sealed class HallContender
{
    public int Flag {get;set;}
    public int Champion {get;set;}
    public List<int> Fighters {get;set;}=[];
    internal Npc? Banner,Warrior;
}
/// <summary>The battle for a clan hall that is won by force (Java ClanHallSiegeEngine, SiegableHall and CHSiegeManager).</summary>
internal abstract class HallWar:WorldScript,IBattlefield
{
    internal enum Phase {REGISTERING,WAITING,RUNNING}
    protected const int RESISTANCE=21,DEVASTATED=34,BANDITS=35,SPRINGS=62,BEASTS=63,THE_DEAD=64;
    protected const long HOUR=3600000,PAUSE=300000;
    const int CHAMPION_RANGE=10000;
    static readonly Lazy<Dictionary<int,(long Length,int[] Gap)>> plans=new(()=>ResidenceData.Rows("hall_sieges.tsv").Where(r=>r.Length>2).ToDictionary(r=>ResidenceData.I(r[0]),r=>(ResidenceData.I(r[1])*1000L,r[2].Split(';').Select(int.Parse).ToArray())));
    static readonly Lazy<ILookup<int,string[]>> posts=new(()=>ResidenceData.Rows("hall_guards.tsv").Where(r=>r.Length>6).ToLookup(r=>ResidenceData.I(r[0])));
    protected readonly ClanHall Home;
    readonly HighFiveQuests.Siege inner;
    readonly List<SpawnPoint> guards=[];
    ScheduledFuture? next,fame;
    /// <summary>Whether somebody has earned the hall in this battle.</summary>
    protected bool Accomplished;
    public Camps Camps {get;}=new();
    internal Phase Stage {get;private set;}
    protected HallWar(int hall)
    {
        Home=ClanHallTable.getInstance().Get(hall)??throw new InvalidOperationException("No clan hall "+hall);
        inner=GameWorld.Current.Clans.Hall(hall).getSiege();inner.Waiting=()=>Stage==Phase.WAITING;
        inner.Attackers.UnionWith(Record.Attackers);
        if(Record.Next==0&&inner.NextUnix>0)Record.Next=inner.NextUnix*1000L;
        // A date that passed, or that is too close to get ready for, is replaced by the next one.
        if(Record.Next-GameWorld.Millis-HOUR<0)Postpone();
        Await();
    }
    protected HallWarRecord Record=>Home.War;
    static IEnumerable<HallWar> All=>GameWorld.Current.Scripts.Values.OfType<HallWar>();
    internal static HallWar? Of(int hall)=>All.FirstOrDefault(w=>w.Home.getId()==hall);
    internal static HallWar? Near(WorldObject o)=>All.Where(w=>w.Home.getZone().Shape.Distance(o.X,o.Y)<CHAMPION_RANGE).MinBy(w=>w.Home.getZone().Shape.Distance(o.X,o.Y));
    /// <summary>The hall a character fights for right now, 0 for none.</summary>
    internal static int FoughtBy(Player p)=>p.getClan() is {} c?All.FirstOrDefault(w=>w.isInProgress()&&w.Enlists(p,c))?.Home.getId()??0:0;
    protected virtual bool Enlists(Player p,Clan c)=>checkIsAttacker(c);
    protected ResidenceZone Field=>ZoneManager.getInstance().Residence("SiegeZone",Home.getId());
    protected static ClanRegistry Clans=>GameWorld.Current.Clans;
    protected internal HashSet<int> Attackers=>inner.Attackers;
    public bool isInProgress()=>Stage==Phase.RUNNING;
    public bool checkIsAttacker(Clan? clan)=>clan!=null&&Attackers.Contains(clan.Id);
    internal long NextAt=>Record.Next;
    internal ClanHall getHall()=>Home;
    /// <summary>Whether the battlefield is open right now; it rests between two rounds.</summary>
    internal bool Battling=>isInProgress()&&Field.isActive();

    // The calendar
    /// <summary>How long before the battle the registration ends.</summary>
    protected virtual long Lead=>HOUR;
    protected virtual long Length=>plans.Value[Home.getId()].Length;
    protected static void Changed()=>GameWorld.Current.SaveRequested=true;
    /// <summary>Saves the date and who has registered.</summary>
    internal void Keep()
    {
        Record.Attackers=[..Attackers];inner.NextUnix=(int)(Record.Next/1000);
        if(Home.getId()==BEASTS)Clans.BeastSiegeAt=Stage==Phase.REGISTERING?Record.Next:0;
        Changed();
    }
    void Postpone()
    {
        var gap=plans.Value[Home.getId()].Gap;var at=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime.AddDays(gap[0]).AddMonths(gap[1]).AddYears(gap[2]);
        Record.Next=new DateTimeOffset(at.Date.AddHours(gap[3]).AddMinutes(gap[4])).ToUnixTimeMilliseconds();
    }
    protected void After(long delay,Action run){next?.cancel(false);next=ThreadPool.schedule(run,Math.Max(0,delay));}
    void Await(){Stage=Phase.REGISTERING;Keep();After(Record.Next-GameWorld.Millis-Lead,Prepare);}
    /// <summary>The staff choose another date.</summary>
    internal void Appoint(long at){Record.Next=at;Await();}
    protected static void Everyone(SystemMessage sm)=>World.broadcastToAllOnlinePlayers(sm);
    protected SystemMessage Named(M id)=>new SystemMessage(id).addString(Home.getName());
    /// <summary>The registration is over. Whoever holds the hall gives it up and has to win it again.</summary>
    internal void Prepare(){Summon();Home.banishForeigners();Everyone(Named(M.THE_REGISTRATION_TERM_FOR_S1_HAS_ENDED));Stage=Phase.WAITING;Keep();After(Muster,Open);}
    protected virtual long Muster=>Lead;
    protected virtual void Summon(){if(Home.getOwner() is {} owner){Attackers.Add(owner.Id);Home.Free();}}
    /// <summary>The hour has come: the battle starts or is called off.</summary>
    internal virtual void Open(){if(Attackers.Count==0&&Home.getId()!=RESISTANCE)CallOff();else Begin();}
    protected void CallOff()
    {
        Ended();Attackers.Clear();Postpone();Await();
        Everyone(Named(M.THE_SIEGE_OF_S1_HAS_BEEN_CANCELED_DUE_TO_LACK_OF_INTEREST));
    }

    // The battle
    protected void Begin()
    {
        RestoreDoors();
        foreach(var r in posts.Value[Home.getId()])
        {
            var s=ResidenceData.Point(r[1],r[2],r[3],r[4],r[5],ResidenceData.I(r[6]));guards.Add(s);s.init();
        }
        Stage=Phase.RUNNING;inner.EndsAt=GameWorld.Now+Length;Field.setActive(true);Marks(Fighters());
        Started();
        if(ConquerableHallSiegeConfig.CHS_ENABLE_FAME&&ConquerableHallSiegeConfig.CHS_FAME_FREQUENCY>0)fame=ThreadPool.scheduleAtFixedRate(Praise,ConquerableHallSiegeConfig.CHS_FAME_FREQUENCY*1000L,ConquerableHallSiegeConfig.CHS_FAME_FREQUENCY*1000L);
        After(Length,Finish);
    }
    protected Player[] Fighters()=>[..GameWorld.Current.Everyone.Where(p=>checkIsAttacker(p.getClan()))];
    /// <summary>Shows who now fights whom.</summary>
    static void Marks(Player[] all){foreach(var p in all){p.Changed();GameWorld.Current.Reshow(p);}}
    void Praise()
    {
        foreach(var p in Field.getPlayersInside().Where(p=>FoughtBy(p)==Home.getId()))
        {
            p.setFame(p.getFame()+ConquerableHallSiegeConfig.CHS_FAME_AMOUNT);p.sendPacket(new SystemMessage(M.YOU_HAVE_ACQUIRED_S1_REPUTATION).addInt(ConquerableHallSiegeConfig.CHS_FAME_AMOUNT));
        }
    }
    protected void RestoreDoors(){foreach(var d in Home.Doors){if(d.isDead())d.doRevive();d.setCurrentHp(d.getMaxHp());if(d.isOpen())d.closeMe();}}
    protected void Win(){Accomplished=true;Finish();}
    /// <summary>The battle is over, by victory, by the clock or by order of the staff.</summary>
    internal virtual void Finish()
    {
        Everyone(Named(M.THE_S1_SIEGE_HAS_FINISHED));
        if(Accomplished&&Winner() is {} winner)
        {
            Home.Give(winner);Everyone(new SystemMessage(M.CLAN_S1_IS_VICTORIOUS_OVER_S2_S_CASTLE_SIEGE).addString(winner.Name).addString(Home.getName()));
        }
        else Everyone(Named(M.THE_SIEGE_OF_S1_HAS_ENDED_IN_A_DRAW));
        Accomplished=false;var all=Fighters();
        inner.EndsAt=0;Field.setActive(false);Stage=Phase.REGISTERING;
        Postpone();RestoreDoors();Home.banishForeigners();
        fame?.cancel(false);fame=null;Camps.StrikeAll();ResidenceData.Remove(guards);
        Attackers.Clear();Ended();Marks(all);Await();
    }
    protected virtual void Started(){}
    /// <summary>Clears what belonged to this battle, also when it was called off.</summary>
    protected virtual void Ended(){}
    protected abstract Clan? Winner();
    /// <summary>Whether the gates may be struck.</summary>
    internal virtual bool Breakable=>true;
    /// <summary>Where the fallen of a clan without a headquarters may come back.</summary>
    internal virtual Location? Inside(Player p)=>null;
    /// <summary>Brings the next stage forward (//chsiege_forwardSiege).</summary>
    internal void Forward(){next?.cancel(false);if(Stage==Phase.REGISTERING)Prepare();else if(Stage==Phase.WAITING)Open();else Finish();}
    internal void StartNow(){next?.cancel(false);if(Stage==Phase.REGISTERING)Summon();Open();}

    // Registration through the siege window
    static DayOfWeek Day(long at)=>DateTimeOffset.FromUnixTimeMilliseconds(at).LocalDateTime.DayOfWeek;
    /// <summary>Whether a clan is bound to another hall, or to a castle on the same day of the week.</summary>
    internal bool Bound(Clan clan)=>All.Any(w=>w!=this&&w.checkIsAttacker(clan))||CastleManager.getInstance().getCastles().Any(c=>c.Inner.getSiege() is {NextUnix:>0} s&&Day(s.NextUnix*1000L)==Day(Record.Next)&&(s.Attackers.Contains(clan.Id)||s.Defenders.Contains(clan.Id)||s.Volunteers.Contains(clan.Id)));
    /// <summary>Whether a clan that wants to fight for a castle is already bound to a hall on that day of the week.</summary>
    internal static bool Binds(Clan clan,long at)=>All.Any(w=>Day(w.Record.Next)==Day(at)&&w.checkIsAttacker(clan));
    internal static void Forget(int clan){if(GameWorld.Current!=null)foreach(var w in All)if(w.Attackers.Remove(clan))w.Keep();}
    internal void Register(Player p,Clan clan)
    {
        if(clan.DissolveAt>GameWorld.Millis)p.sendPacket(M.YOUR_CLAN_MAY_NOT_REGISTER_TO_PARTICIPATE_IN_A_SIEGE_WHILE_UNDER_A_GRACE_PERIOD_OF_THE_CLAN_S_DISSOLUTION);
        else if(clan.Level<ConquerableHallSiegeConfig.CHS_CLAN_MINLEVEL)p.sendMessage($"Only clans of level {ConquerableHallSiegeConfig.CHS_CLAN_MINLEVEL} or higher may register for a castle siege");
        else if(Stage==Phase.WAITING)p.sendPacket(Named(M.THE_DEADLINE_TO_REGISTER_FOR_THE_SIEGE_OF_S1_HAS_PASSED));
        else if(Stage==Phase.RUNNING)p.sendPacket(M.THIS_IS_NOT_THE_TIME_FOR_SIEGE_REGISTRATION_AND_SO_REGISTRATION_AND_CANCELLATION_CANNOT_BE_DONE);
        else if(Home.getOwner()==clan)p.sendPacket(M.CASTLE_OWNING_CLANS_ARE_AUTOMATICALLY_REGISTERED_ON_THE_DEFENDING_SIDE);
        else if(clan.Castle!=0||clan.Hideout!=0)p.sendPacket(M.A_CLAN_THAT_OWNS_A_CASTLE_CANNOT_PARTICIPATE_IN_ANOTHER_SIEGE);
        else if(checkIsAttacker(clan))p.sendPacket(M.YOU_HAVE_ALREADY_REQUESTED_A_CASTLE_SIEGE);
        else if(Bound(clan))p.sendPacket(M.YOUR_APPLICATION_HAS_BEEN_DENIED_BECAUSE_YOU_HAVE_ALREADY_SUBMITTED_A_REQUEST_FOR_ANOTHER_CASTLE_SIEGE);
        else if(Attackers.Count>=ConquerableHallSiegeConfig.CHS_MAX_ATTACKERS)p.sendPacket(M.NO_MORE_REGISTRATIONS_MAY_BE_ACCEPTED_FOR_THE_ATTACKER_SIDE);
        else {Attackers.Add(clan.Id);Keep();}
    }
    internal void Withdraw(Clan clan){if(Stage==Phase.REGISTERING&&Attackers.Remove(clan.Id))Keep();}
    internal void Show(Player p)=>Clans.Hall(Home.getId()).showSiegeInfo(p.Q);
    protected string When=>DateTimeOffset.FromUnixTimeMilliseconds(Record.Next).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss",System.Globalization.CultureInfo.InvariantCulture);
}
/// <summary>Halls that fall to the clan that wounded their lord the most.</summary>
internal abstract class LordWar:HallWar
{
    readonly int lord;
    readonly Dictionary<int,long> wounds=[];
    protected LordWar(int hall,int lord):base(hall){this.lord=lord;addKillId(lord);addAttackId(lord);}
    protected virtual bool Counts(Clan clan)=>checkIsAttacker(clan);
    public override void onAttack(Npc npc,Player attacker,int damage,bool isSummon)
    {
        if(isInProgress()&&npc.getId()==lord&&attacker.getClan() is {} clan&&Counts(clan))wounds[clan.Id]=wounds.GetValueOrDefault(clan.Id)+damage;
    }
    public override void onKill(Npc npc,Player killer,bool isSummon){if(isInProgress()&&npc.getId()==lord)Win();}
    protected override void Started()=>wounds.Clear();
    protected override Clan? Winner()=>wounds.Count==0?null:Clans.Get(wounds.MaxBy(w=>w.Value).Key);
}
internal sealed class DevastatedCastle:LordWar
{
    const int GUSTAV=35410,MIKHAIL=35409,DIETRICH=35408,FAREWELL=4235;
    DevastatedCastle():base(DEVASTATED,GUSTAV)=>addSpawnId(MIKHAIL,DIETRICH);
    protected override long Lead=>2*HOUR;
    protected override void Started(){base.Started();Home.banishForeigners();}
    public override void onSpawn(Npc npc)
        =>npc.broadcastSay(ChatType.NPC_SHOUT,npc.getId()==MIKHAIL?NpcStringId.GLORY_TO_ADEN_THE_KINGDOM_OF_THE_LION_GLORY_TO_SIR_GUSTAV_OUR_IMMORTAL_LORD:NpcStringId.SOLDIERS_OF_GUSTAV_GO_FORTH_AND_DESTROY_THE_INVADERS);
    public override void onAttack(Npc npc,Player attacker,int damage,bool isSummon)
    {
        base.onAttack(npc,attacker,damage,isSummon);
        if(!isInProgress()||npc.isCastingNow()||npc.getCurrentHp()>=npc.getMaxHp()/12)return;
        npc.broadcastSay(ChatType.NPC_GENERAL,NpcStringId.THIS_IS_UNBELIEVABLE_HAVE_I_REALLY_BEEN_DEFEATED_I_SHALL_RETURN_AND_TAKE_YOUR_HEAD);
        if(SkillData.getInstance().getSkill(FAREWELL,1) is {} away)npc.getAI().setIntentionCast(away,npc);
    }
}
internal sealed class FortressOfResistance:LordWar
{
    const int BRAKEL=35382,NURKA=35375,RETURN=10800;
    readonly SpawnPoint nurka=new(NURKA);
    FortressOfResistance():base(RESISTANCE,NURKA)
    {
        addFirstTalkId(BRAKEL);nurka.setAmount(1);nurka.setRespawnDelay(RETURN);nurka.setXYZ(45109,112124,-1900);
    }
    /// <summary>Nobody signs up for this hall: whoever fights Nurka fights for it.</summary>
    protected override bool Counts(Clan clan)=>true;
    protected override void Started(){base.Started();nurka.init();}
    public override void onKill(Npc npc,Player killer,bool isSummon)
    {
        if(!isInProgress())return;
        nurka.stopRespawn();npc.deleteMe();nurka.getLastSpawn()?.deleteMe();base.onKill(npc,killer,isSummon);
    }
    public override string? onFirstTalk(Npc npc,Player player)=>getHtm(player,"partisan_ordery_brakel001.htm").Replace("%nextSiege%",When);
}
internal sealed class FortressOfTheDead:LordWar
{
    const int LIDIA=35629,ALFRED=35630,GISELLE=35631;
    FortressOfTheDead():base(THE_DEAD,LIDIA){addKillId(ALFRED,GISELLE);addSpawnId(LIDIA,ALFRED,GISELLE);}
    protected override long Lead=>2*HOUR;
    public override void onSpawn(Npc npc)=>npc.broadcastSay(ChatType.NPC_SHOUT,npc.getId() switch
    {
        LIDIA=>NpcStringId.HMM_THOSE_WHO_ARE_NOT_OF_THE_BLOODLINE_ARE_COMING_THIS_WAY_TO_TAKE_OVER_THE_CASTLE_HUMPH_THE_BITTER_GRUDGES_OF_THE_DEAD_YOU_MUST_NOT_MAKE_LIGHT_OF_THEIR_POWER,
        ALFRED=>NpcStringId.HEH_HEH_I_SEE_THAT_THE_FEAST_HAS_BEGUN_BE_WARY_THE_CURSE_OF_THE_HELLMANN_FAMILY_HAS_POISONED_THIS_LAND,
        _=>NpcStringId.ARISE_MY_FAITHFUL_SERVANTS_YOU_MY_PEOPLE_WHO_HAVE_INHERITED_THE_BLOOD_IT_IS_THE_CALLING_OF_MY_DAUGHTER_THE_FEAST_OF_BLOOD_WILL_NOW_BEGIN
    });
    public override void onKill(Npc npc,Player killer,bool isSummon)
    {
        if(!isInProgress())return;
        npc.broadcastSay(ChatType.NPC_SHOUT,npc.getId()==LIDIA?NpcStringId.GRARR_FOR_THE_NEXT_2_MINUTES_OR_SO_THE_GAME_ARENA_ARE_WILL_BE_CLEANED_THROW_ANY_ITEMS_YOU_DON_T_NEED_TO_THE_FLOOR_NOW
            :NpcStringId.AARGH_IF_I_DIE_THEN_THE_MAGIC_FORCE_FIELD_OF_BLOOD_WILL);
        base.onKill(npc,killer,isSummon);
    }
    /// <summary>The dead only fight at night.</summary>
    internal override void Open()
    {
        int hour=GameTimeTaskManager.getInstance().getGameTime()/60%24;
        if(hour>6)After((24-hour)*10*60000L,Open);else base.Open();
    }
}
/// <summary>
/// Up to five clans with a hired champion each. Whose champion falls is out; the last clan meets the owner of the hall,
/// or takes the hall at once if it has none (Java BanditStronghold and WildBeastReserve).
/// </summary>
internal abstract class ChampionWar:HallWar
{
    const int MOST=5,CREW=18,CLAN_LEVEL=4,FEE=200000,RESPAWN=10000;
    readonly int messenger,royal,red,gate,champion,proof,trophy,need;
    readonly int[] outer,inner;
    readonly Location[] banners;readonly Location centre;
    readonly string[] pages;
    Clan? winner;
    /// <summary>The round between the challengers. The owner waits for the clan that remains.</summary>
    bool preliminary;
    protected ChampionWar(int hall,int messenger,int royal,int gate,int champion,int proof,int need,int trophy,int[] outer,int[] inner,Location[] banners,Location centre,string[] pages):base(hall)
    {
        this.messenger=messenger;this.royal=royal;red=royal+1;this.gate=gate;this.champion=champion;this.proof=proof;this.need=need;this.trophy=trophy;
        this.outer=outer;this.inner=inner;this.banners=banners;this.centre=centre;this.pages=pages;
        addStartNpc(messenger);addFirstTalkId(messenger);addTalkId(messenger);addFirstTalkId(Enumerable.Range(gate,6));
        addKillId(Enumerable.Range(champion,MOST));addSpawnId(Enumerable.Range(champion,MOST));
    }
    protected Dictionary<int,HallContender> Data=>Record.Contenders;
    int Challengers=>Data.Keys.Count(c=>c!=Home.getOwnerId());
    protected abstract bool Accepting {get;}
    /// <summary>What a clan has to bring to be let in.</summary>
    protected abstract bool Proves(Player p);
    protected int Trophy=>trophy;
    string Page(string n)=>messenger+"-"+n+".htm";
    protected override bool Enlists(Player p,Clan c)=>Data.GetValueOrDefault(c.Id)?.Fighters.Contains(p.ObjectId)==true;
    internal override bool Breakable=>false;
    protected override long Muster=>HOUR;

    void Enter(Clan clan)
    {
        Attackers.Add(clan.Id);bool owns=clan.Id==Home.getOwnerId();
        int flag=owns?royal:Enumerable.Range(red,MOST).First(f=>Data.Values.All(d=>d.Flag!=f));
        Data[clan.Id]=new(){Flag=flag,Fighters=[clan.Founder]};Keep();
    }
    string? Dated(Player p){return getHtm(p,Page(pages[3])).Replace("%nextSiege%",When);}
    string Colours(int flag)=>flag>=red&&flag<red+MOST?Page((int.Parse(pages[4])+flag-red).ToString()):Page(pages[3]+"a");
    string? Champion(int npc)=>npc>=champion&&npc<champion+MOST?Page(int.Parse(pages[4])+npc-champion+"a"):null;
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(player==null)return null;
        var clan=player.getClan();string[] words=@event.Split(' ');
        // The owner stands on the roster as well, to name its champion and its fighters.
        if(clan!=null&&Accepting&&clan.Id==Home.getOwnerId()&&!Data.ContainsKey(clan.Id)&&words[0] is "RegisterMember" or "Select_NPC")Enter(clan!);
        var mine=clan==null?null:Data.GetValueOrDefault(clan.Id);
        switch(words[0])
        {
            case "Register" when words.Length>1:
                if(!Accepting)return isInProgress()?Page("02"):Dated(player);
                if(clan==null||!player.isClanLeader())return Page("03");
                if(Challengers>=MOST)return Page("04");
                if(Bound(clan)){player.sendPacket(M.YOUR_APPLICATION_HAS_BEEN_DENIED_BECAUSE_YOU_HAVE_ALREADY_SUBMITTED_A_REQUEST_FOR_ANOTHER_CASTLE_SIEGE);return null;}
                if(checkIsAttacker(clan))return Page("05");
                if(Home.getOwner()==clan)return Page("06");
                if(words[1]=="wQuest"){if(!Proves(player))return Page("07");}
                else if(words[1]!="wFee")return null;
                else if(!player.reduceAdena(ItemProcessType.FEE,FEE,player,true))return Page("08");
                Enter(clan);return Colours(Data[clan.Id].Flag);
            case "Select_NPC":
                if(clan==null||!player.isClanLeader())return Page("09");
                if(mine==null)return Page("10");
                if(words.Length<2||!int.TryParse(words[1],out int id)||Champion(id) is not {} chosen)return null;
                mine.Champion=id;Changed();return chosen;
            case "View":return clan==null?Page("10"):mine==null?Page("03"):mine.Champion==0?Page("11"):Champion(mine.Champion);
            case "RegisterMember":
                if(clan==null)return Page("10");
                if(!Accepting)return Page("02");
                if(mine==null)return Page("03");
                if(mine.Fighters.Count>=CREW)return Page("12");
                if(!mine.Fighters.Contains(player.ObjectId)){mine.Fighters.Add(player.ObjectId);Changed();}
                return Page(mine.Champion==0?"11":pages[0]);
            case "Attackers":
                if(Stage==Phase.REGISTERING)return Dated(player);
                string html=getHtm(player,Page(pages[2]));int i=1;
                foreach(var (id2,d) in Data)if(Clans.Get(id2) is {} other){html=html.Replace($"%clan{i}%",other.Name).Replace($"%clanMem{i}%",d.Fighters.Count.ToString());i++;}
                for(;i<=MOST+1;i++)html=html.Replace($"%clan{i}%","Empty pos.").Replace($"%clanMem{i}%","0");
                return html;
            case "CheckQuest":
                int first=int.Parse(pages[5]);
                if(clan==null||clan.Level<CLAN_LEVEL)return Page((first+1).ToString());
                if(!player.isClanLeader())return Page((first+2).ToString());
                if(clan.Hideout>0||clan.Fort>0||clan.Castle>0)return Page((first+3).ToString());
                if(!Quests)return Dated(player);
                if(getQuestItemsCount(player,trophy)>0)return Page((first+4).ToString());
                return Page(first+(getQuestItemsCount(player,proof)>=need?"a":""));
        }
        return @event;
    }
    /// <summary>Whether the quest for the trophy can be taken now.</summary>
    protected abstract bool Quests {get;}
    public override string? onFirstTalk(Npc npc,Player player)
    {
        if(npc.getId()==messenger)return checkIsAttacker(player.getClan())?Page("01"):getHtm(player,Page("00")).Replace("%clanName%",Home.getOwner()?.Name??"no owner");
        int index=npc.getId()-gate;
        if(index==0&&preliminary)return gate+"-00.htm";
        ZoneManager.getInstance().Waiting(Home.getId(),index)?.Call();return gate+"-01.htm";
    }
    public override void onSpawn(Npc npc)=>npc.getAI().setIntentionMoveTo(centre);
    protected override void Summon(){if(Home.getOwner() is {} owner&&!Data.ContainsKey(owner.Id))Enter(owner);}
    void Swing(int[] doors,bool open){foreach(int id in doors)if(DoorData.getInstance().getDoor(id) is {} d){if(open)d.openMe();else d.closeMe();}}
    Location OwnersHall=>Home.getZone().Points.First(p=>p.Type=="").At;
    internal override void Open()
    {
        if(Attackers.Count<2){CallOff();return;}
        Swing(outer,true);
        if(Home.getOwner() is {} owner)foreach(var p in GameWorld.Current.Everyone.Where(p=>p.getClan()==owner).ToArray())p.teleToLocation(OwnersHall,false);
        After(PAUSE,()=>
        {
            Swing(outer,false);Begin();
            foreach(var p in Home.getZone().getPlayersInside())
                if(FoughtBy(p)!=Home.getId()){if(Home.getZone().getBanishSpawnLoc() is {} away)p.teleToLocation(away,true);else p.teleToLocation(TeleportWhereType.TOWN);}
        });
    }
    protected override void Started()
    {
        int owner=Home.getOwnerId();preliminary=owner==0||Challengers>1;
        foreach(var (id,d) in Data)if(id!=owner||!preliminary)Raise(id,d);
    }
    Npc? Place(int id,Location at)
    {
        var s=new SpawnPoint(id);s.setXYZ(at);s.setHeading(at.getHeading());s.setAmount(1);s.setRespawnDelay(RESPAWN);s.init();return s.getLastSpawn();
    }
    void Raise(int clan,HallContender d)
    {
        var at=banners[preliminary?d.Flag-red:clan==Home.getOwnerId()?5:6];
        // A clan that never chose is served by the first champion, or it could not lose.
        if(d.Champion==0)d.Champion=champion;
        d.Banner=Place(d.Flag,at);d.Warrior=Place(d.Champion,at);
        if(d.Warrior is {} w){w.Allied=[..d.Fighters];w.CrestClan=clan;w.broadcastInfo();}
    }
    static void Clear(HallContender d)
    {
        foreach(var n in new[]{d.Banner,d.Warrior})if(n?.getSpawn() is {} s){s.stopRespawn();n.deleteMe();s.getLastSpawn()?.deleteMe();}
        d.Banner=d.Warrior=null;
    }
    void Leave(int clan,bool away)
    {
        if(!Data.Remove(clan,out var d))return;
        Clear(d);
        if(away)foreach(int id in d.Fighters)if(World.getPlayer(id) is {} p)p.teleToLocation(TeleportWhereType.TOWN);
        Changed();
    }
    public override void onKill(Npc npc,Player killer,bool isSummon)
    {
        if(!isInProgress()||Data.FirstOrDefault(d=>d.Value.Warrior==npc) is not {Value:not null} fallen)return;
        Leave(fallen.Key,true);
        if(preliminary&&Data.Count==2&&Home.getOwnerId()>0)
        {
            // The clan that remains gets ready for the owner of the hall.
            preliminary=false;Field.setActive(false);Swing(inner,true);foreach(var d in Data.Values)Clear(d);
            After(PAUSE,()=>
            {
                Swing(inner,false);foreach(var (id,d) in Data)Raise(id,d);
                Field.setActive(true);Extend();
            });
        }
        else if(Data.Count==1){winner=Clans.Get(Data.Keys.First());Leave(Data.Keys.First(),false);Win();}
    }
    void Extend(){Clans.Hall(Home.getId()).getSiege().EndsAt=GameWorld.Now+Length;After(Length,Finish);}
    protected override Clan? Winner()=>winner;
    protected override void Ended(){foreach(int id in Data.Keys.ToArray())Leave(id,id!=Home.getOwnerId());winner=null;preliminary=false;}
    internal override Location? Inside(Player p)
    {
        if(p.getClan() is not {} clan)return null;
        if(clan.Id==Home.getOwnerId())return OwnersHall;
        return Data.GetValueOrDefault(clan.Id) is {} d?Home.getZone().Points.Where(x=>x.Type=="challenger").Select(x=>x.At).ElementAtOrDefault(d.Flag-red):null;
    }
}
internal sealed class BanditStronghold:ChampionWar
{
    const string TRIAL="Q00504_CompetitionForTheBanditStronghold";
    BanditStronghold():base(BANDITS,35437,35422,35560,35428,4332,30,5009,[22170001,22170002],[22170003,22170004],
        [new(83699,-17468,-1774,19048),new(82053,-17060,-1784,5432),new(82142,-15528,-1799,58792),new(83544,-15266,-1770,44976),new(84609,-16041,-1769,35816),new(81981,-15708,-1858,60392),new(84375,-17060,-1860,27712)],
        new(82882,-16280,-1894),["05","","13","14","15","21"]){}
    protected override bool Accepting=>Stage!=Phase.RUNNING;
    protected override bool Quests=>Stage==Phase.WAITING;
    /// <summary>The trophy only counts for the battle its quest was taken for.</summary>
    protected override bool Proves(Player p)
    {
        if(p.getQuestState(TRIAL) is not {} trial||!trial.isStarted()||trial.get("siege")!=Convert.ToString(Clans.Hall(BANDITS).getSiege().getNextSiegeTime())||!p.destroyItemByItemId(ItemProcessType.QUEST,Trophy,1,p,true))return false;
        trial.exitQuest(true);return true;
    }
}
internal sealed class WildBeastReserve:ChampionWar
{
    WildBeastReserve():base(BEASTS,35627,35606,35612,35618,8084,10,8293,[21150003,21150004],[21150001,21150002],
        [new(56963,-92211,-1303,60611),new(58090,-91641,-1303,47274),new(58908,-92556,-1303,34450),new(58336,-93600,-1303,21100),new(57152,-93360,-1303,8400),new(59116,-93251,-1302,31000),new(56432,-92864,-1303,64000)],
        new(57762,-92696,-1359),["13","","14","15","16","22"]){}
    /// <summary>The hour before the registration ends.</summary>
    protected override bool Accepting=>Stage==Phase.REGISTERING&&NextAt-GameWorld.Millis<=Lead+HOUR;
    protected override bool Quests=>Accepting;
    protected override bool Proves(Player p)=>p.destroyItemByItemId(ItemProcessType.QUEST,Trophy,1,p,true);
}
/// <summary>The game of the hot springs: four clans, an arena each, and the first to break its own gourd wins the hall.</summary>
internal sealed class RainbowSpringsChateau:HallWar
{
    const int DECREES=8034,NECTAR=8030,MINERAL=8031,WATER=8032,SULFUR=8033,MESSENGER=35604,CARETAKER=35603,MIMIC=35593,OTHER_MIMIC=35594,BOX=35595,SWEEPER=35600,ENRAGED=35592,GOURD=35588,YETI=35596;
    const int ARENAS=4,BOXES=10,LEAST_LEVEL=3,LEAST_MEMBERS=5,OWNERS_BID=10000,DOSE=1000,SICKNESS=4991;
    const long GAME=3480000,CLEARING=120000;
    /// <summary>One item for each letter, 8035 to 8055.</summary>
    static readonly Dictionary<char,int> letters=new(){['A']=8035,['B']=8036,['C']=8037,['D']=8038,['E']=8039,['F']=8040,['G']=8041,['H']=8042,['I']=8043,['K']=8045,['L']=8046,['N']=8047,['O']=8048,['P']=8049,['R']=8050,['S']=8051,['T']=8052,['U']=8053,['W']=8054,['Y']=8055};
    internal static readonly string[] Words=["BABYDUCK","ALBATROS","PELICAN","KINGFISHER","CYGNUS","TRITON","RAINBOW","SPRING"];
    static readonly Location[] arenas=[new(151562,-127080,-2214),new(153141,-125335,-2214),new(153892,-127530,-2214),new(155657,-125752,-2214)];
    static readonly Location[] sweepers=[new(151556,-127202,-2208,16384),new(153136,-125219,-2208,16384),new(153887,-127654,-2208,16384),new(155658,-125638,-2208,16384)];
    readonly List<int> players=[];
    /// <summary>The clans in the order of their arenas.</summary>
    readonly List<Clan> accepted=[];
    readonly List<Npc?> gourds=[];
    readonly List<Npc> yetis=[],others=[];
    readonly Dictionary<Npc,int> chests=[];
    readonly List<ScheduledFuture> clocks=[];
    Clan? winner;
    int word=-1;
    RainbowSpringsChateau():base(SPRINGS)
    {
        int[] hosts=[YETI,YETI+1,YETI+2,YETI+3];
        addFirstTalkId(MESSENGER,CARETAKER);addFirstTalkId(hosts);addTalkId(MESSENGER,CARETAKER);addTalkId(hosts);addSkillSeeId(hosts);
        addSpawnId(ENRAGED);addKillId(MIMIC,OTHER_MIMIC,BOX);
    }
    internal IReadOnlyList<Clan> Accepted=>accepted;
    internal string? Word=>word<0?null:Words[word];
    internal IReadOnlyList<Npc?> Gourds=>gourds;
    internal static int Letter(char c)=>letters[c];
    protected override long Muster=>HOUR;
    protected override Clan? Winner()=>winner;
    string? Page(Player p,string file,params (string Key,string Value)[] says){string html=getHtm(p,file);foreach(var (k,v) in says)html=html.Replace("%"+k+"%",v);return html;}
    string Date=>DateTimeOffset.FromUnixTimeMilliseconds(NextAt).LocalDateTime.ToString("HH:mm dd.MM.yyyy",System.Globalization.CultureInfo.InvariantCulture);
    public override string? onFirstTalk(Npc npc,Player player)
    {
        switch(npc.getId())
        {
            case MESSENGER:return Home.getOwner() is {} owner?Page(player,"35604-01.htm",("nextSiege",Date),("owner",owner.Name)):Page(player,"35604-00.htm",("nextSiege",Date));
            case CARETAKER:return Stage==Phase.WAITING?"35603-01.htm":"35603-00.htm";
            default:return player.getClan() is {} c&&accepted.IndexOf(c)==npc.getId()-YETI?"35596-01.htm":"35596-06.htm";
        }
    }
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(npc==null||player==null)return null;
        var clan=player.getClan();
        switch(npc.getId(),@event)
        {
            case (MESSENGER,"Register"):
                if(clan==null||!player.isClanLeader())return "35604-07.htm";
                if(clan.Castle>0||clan.Fort>0||clan.Hideout>0)return "35604-09.htm";
                if(Stage!=Phase.REGISTERING)return "35604-11.htm";
                if(Record.Decrees.ContainsKey(clan.Id)||Record.Withdrawn.ContainsKey(clan.Id))return "35604-10.htm";
                if(Attackers.Count>=ARENAS)return "35604-18.htm";
                if(clan.Level<LEAST_LEVEL||Clans.CountMembers(clan.Id)<LEAST_MEMBERS)return "35604-08.htm";
                long count=getQuestItemsCount(player,DECREES);
                if(count==0||!player.destroyItemByItemId(ItemProcessType.DESTROY,DECREES,count,npc,true))return "35604-05.htm";
                Record.Decrees[clan.Id]=count;Attackers.Add(clan.Id);Keep();return "35604-06.htm";
            case (MESSENGER,"Cancel"):
                if(clan==null||!player.isClanLeader())return "35604-08.htm";
                if(!Record.Decrees.ContainsKey(clan.Id))return "35604-12.htm";
                if(Stage!=Phase.REGISTERING)return "35604-13.htm";
                Record.Decrees.Remove(clan.Id,out long given);Record.Withdrawn[clan.Id]=given;Attackers.Remove(clan.Id);Keep();return "35604-17.htm";
            case (MESSENGER,"Unregister"):
                if(clan==null||!player.isClanLeader())return "35604-07.htm";
                if(Stage==Phase.WAITING){accepted.Remove(clan);return "35604-16.htm";}
                if(Stage!=Phase.REGISTERING)return @event;
                if(!Record.Withdrawn.Remove(clan.Id,out long back)&&!Record.Decrees.Remove(clan.Id,out back))return "35604-16.htm";
                Attackers.Remove(clan.Id);Keep();if(back>1)player.addItem(ItemProcessType.REFUND,DECREES,back/2,npc,true);return "35604-14.htm";
            case (CARETAKER,"GoToArena"):
                var party=player.getParty();
                if(clan==null)return "35603-07.htm";
                if(!player.isClanLeader())return "35603-02.htm";
                if(party==null)return "35603-03.htm";
                if(party.getLeader()!=player)return "35603-04.htm";
                if(party.getMembers().Any(m=>m.getClan()!=clan))return "35603-05.htm";
                if(party.getMemberCount()<LEAST_MEMBERS)return "35603-06.htm";
                if(clan.Castle>0||clan.Fort>0||clan.Hideout>0&&clan.Hideout!=SPRINGS)return "35603-08.htm";
                if(clan.Level<ConquerableHallSiegeConfig.CHS_CLAN_MINLEVEL)return "35603-09.htm";
                if(!accepted.Contains(clan))return "35603-10.htm";
                foreach(var m in party.getMembers())
                {
                    m.stopAllEffects();m.Beast?.unSummon(m);if(!players.Contains(m.ObjectId))players.Add(m.ObjectId);
                    m.teleToLocation(arenas[accepted.IndexOf(clan)],true);
                }
                return null;
        }
        if(@event=="getItem")return Brew(player)?"35596-04.htm":"35596-02.htm";
        if(@event=="seeItem")return Page(player,"35596-05.htm",("word",Word??$"<fstring>{(int)NpcStringId.UNDECIDED}</fstring>"));
        return @event;
    }
    /// <summary>The letters of the word become one of the four waters of the spring.</summary>
    bool Brew(Player p)
    {
        if(word<0)return false;
        var need=Words[word].GroupBy(c=>letters[c]).Select(g=>new ItemHolder(g.Key,g.Count())).ToArray();
        if(need.Any(n=>getQuestItemsCount(p,n.Id)<n.Count))return false;
        foreach(var n in need)p.destroyItemByItemId(ItemProcessType.DESTROY,n.Id,n.Count,p,true);
        int luck=getRandom(100);
        giveItems(p,word<=5?luck<70?NECTAR:luck<80?MINERAL:luck<90?WATER:SULFUR:luck<10?NECTAR:luck<40?MINERAL:luck<70?WATER:SULFUR,1);return true;
    }
    public override void onSkillSee(Npc npc,Player caster,Skill skill,List<WorldObject> targets,bool isSummon)
    {
        if(!targets.Contains(npc)||caster.getClan() is not {} clan||accepted.IndexOf(clan) is not (>=0 and var mine)||mine>=gourds.Count||!npc.isInsideRadius2D(caster,60))return;
        int[] rivals=[..Enumerable.Range(0,gourds.Count).Where(i=>i!=mine)];
        if(rivals.Length==0)return;
        int other=rivals[getRandom(rivals.Length)];
        switch(skill.getId())
        {
            case 2240:
                if(getRandom(100)<10&&addSpawn(ENRAGED,caster.X+10,caster.Y+10,caster.Z,0) is {} angry)others.Add(angry);
                if(gourds[mine] is {} own&&!own.isDead()){own.reduceCurrentHp(DOSE,caster,null);if(own.isDead()){winner=clan;Accomplished=true;Close();}}break;
            case 2241:if(gourds[other] is {} rival&&!rival.isDead())rival.setCurrentHp(rival.getCurrentHp()+DOSE);break;
            // The gourds of the arenas before the chosen one change places, with the wounds they have.
            case 2242:Shuffle(other);break;
            case 2243:
                if(SkillData.getInstance().getSkill(SICKNESS,1) is {} ill)
                    foreach(int id in players)if(World.getPlayer(id) is {} foe&&foe.getClan()==accepted[other])ill.applyEffects(foe,foe);
                break;
        }
    }
    void Shuffle(int before)
    {
        for(int a=0,b=before-1;a<b;a++,b--)
        {
            if(gourds[a] is not {} x||gourds[b] is not {} y||x.isDead()||y.isDead())continue;
            Location at=x.getLocation(),to=y.getLocation();(gourds[a],gourds[b])=(y,x);x.teleToLocation(to);y.teleToLocation(at);
        }
    }
    public override void onSpawn(Npc npc)=>npc.broadcastSay(ChatType.NPC_SHOUT,NpcStringId.OOOH_WHO_POURED_NECTAR_ON_MY_HEAD_WHILE_I_WAS_SLEEPING);
    public override void onKill(Npc npc,Player killer,bool isSummon)
    {
        if(chests.Remove(npc)&&killer.getClan() is {} finder&&accepted.Contains(finder)){int luck=getRandom(100);npc.dropItem(killer,letters.Values.ElementAt(Math.Min(19,Math.Max(0,luck-1)/5)),1);}
    }
    protected override void Summon()
    {
        if(Home.getOwner() is {} owner)Attackers.Add(owner.Id);
        accepted.Clear();if(Home.getOwner() is {} lord)accepted.Add(lord);
        foreach(var (id,_) in Record.Decrees.OrderByDescending(d=>d.Value).ToArray())
        {
            if(accepted.Count>=ARENAS)break;
            if(Clans.Get(id) is not {} clan||clan.DissolveAt>0){Record.Decrees.Remove(id);continue;}
            if(!accepted.Contains(clan))accepted.Add(clan);
        }
        foreach(var clan in accepted)ClanHallTable.Tell(clan,new(M.YOU_HAVE_BEEN_REGISTERED_FOR_A_CLAN_HALL_WAR_PLEASE_MOVE_TO_THE_LEFT_SIDE_OF_THE_CLAN_HALL_S_ARENA_AND_GET_READY));
    }
    internal override void Open()
    {
        // Brought forward by the staff while the game is played, this ends it.
        if(gourds.Count>0){Close();return;}
        if(accepted.Count<2){CallOff();return;}
        for(int i=0;i<accepted.Count;i++)
        {
            var at=arenas[i];int arena=i;
            var gourd=addSpawn(GOURD+i,at.getX()+150,at.getY()+150,at.getZ(),1);gourds.Add(gourd);
            // A gourd takes no blows, only the waters of the spring.
            if(gourd!=null){gourd.disableCoreAI(true);gourd.setImmobilized(true);}
            if(addSpawn(YETI+i,at.getX(),at.getY()+5,at.getZ()-7,1) is not {} yeti)continue;
            yetis.Add(yeti);
        }
        foreach(var at in sweepers)if(addSpawn(SWEEPER,at) is {} s)others.Add(s);
        clocks.Add(ThreadPool.scheduleAtFixedRate(Spell,10000,PAUSE));clocks.Add(ThreadPool.scheduleAtFixedRate(Fill,5000,60000));
        // The game is played for 58 minutes and ends in a draw when no gourd is broken.
        After(GAME,Close);
    }
    /// <summary>A new word for the letters.</summary>
    void Spell()
    {
        word=getRandom(Words.Length);
        foreach(var y in yetis)foreach(var p in World.getVisibleObjectsInRange<Player>(y,750))p.sendPacket(new ExShowScreenMessage(Words[word],5000));
    }
    void Fill()
    {
        for(int arena=0;arena<accepted.Count&&arena<ARENAS;arena++)
        {
            int Here(int npc)=>chests.Count(c=>c.Value==arena&&c.Key.getId()==npc&&c.Key.Present);
            for(int i=Here(BOX);i<BOXES;i++)Hide(BOX,arena);
            foreach(int id in new[]{MIMIC,OTHER_MIMIC})if(Here(id)==0)Hide(id,arena);
        }
    }
    void Hide(int id,int arena)
    {
        var at=arenas[arena];
        if(addSpawn(id,at.getX()+getRandom(-400,400),at.getY()+getRandom(-400,400),at.getZ()-7,0) is not {} chest)return;
        chests[chest]=arena;if(!chest.isAttackable())chest.Prey=_=>true;
    }
    /// <summary>The previous owner loses the hall even if nobody wins. Two minutes later the arenas are cleared.</summary>
    void Close()
    {
        Home.Free();Finish();var guests=players.ToArray();players.Clear();
        ThreadPool.schedule(()=>{foreach(int id in guests)if(World.getPlayer(id) is {} p&&Field.isInsideZone(p))p.teleToLocation(TeleportWhereType.TOWN);},CLEARING);
    }
    protected override void Ended()
    {
        foreach(var c in clocks)c.cancel(false);clocks.Clear();word=-1;
        foreach(var n in gourds.OfType<Npc>().Concat(yetis).Concat(others).Concat(chests.Keys).ToArray())n.deleteMe();
        gourds.Clear();yetis.Clear();others.Clear();chests.Clear();accepted.Clear();Record.Decrees.Clear();winner=null;
    }
}
