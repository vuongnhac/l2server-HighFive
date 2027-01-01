using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

// Small managers the shared scripts call. Each one adapts data or realm state that already exists.
internal static class DataFile
{
    internal static string At(params string[] parts)=>Path.Combine([AppContext.BaseDirectory,"Data",..parts]);
}
internal sealed class NpcData
{
    static readonly NpcData instance=new();
    public static NpcData getInstance()=>instance;
    public Species? getTemplate(int id)=>Zone.Types.GetValueOrDefault(id);
    public List<Species> getTemplates(Func<Species,bool> test)=>Zone.Types.Values.Where(test).ToList();
}
internal sealed class CategoryData
{
    static readonly CategoryData instance=new();
    public static CategoryData getInstance()=>instance;
    static readonly Table<Dictionary<string,Set<int>>> source=new(()=>XElement.Load(DataFile.At("CategoryData.xml")).Elements("category")
        .ToDictionary(c=>(string)c.Attribute("name")!,c=>new Set<int>(c.Elements("id").Select(i=>(int)i))));
    public bool isInCategory(CategoryType type,int id)=>source.Value.TryGetValue(type.ToString(),out var ids)&&ids.Contains(id);
    public Set<int> getCategoryByType(CategoryType type)=>source.Value.GetValueOrDefault(type.ToString())??[];
}
/// <summary>The profession tree. Races follow from the starting class, as in the Java enumeration.</summary>
internal static class PlayerClasses
{
    static readonly Table<Dictionary<int,(string Name,int Parent)>> table=new(()=>XElement.Load(DataFile.At("classList.xml")).Elements("class")
        .ToDictionary(c=>(int)c.Attribute("classId")!,c=>((string)c.Attribute("name")!,(int?)c.Attribute("parentClassId")??-1)));
    static Dictionary<int,(string Name,int Parent)> rows=>table.Value;
    internal static bool IsMage(int id)=>HighFiveQuests.Player.InCategory("MAGE_GROUP",id);
    internal static string NameOf(int id)=>rows.TryGetValue(id,out var r)?r.Name:"Class "+id;
    public static PlayerClass[] values()=>Enum.GetValues<PlayerClass>();
    public static PlayerClass? getPlayerClass(int id)=>Enum.IsDefined((PlayerClass)id)?(PlayerClass)id:null;
    public static int getId(this PlayerClass c)=>(int)c;
    // Looked-up classes may be missing; using one then fails just as it does in Java.
    public static int getId(this PlayerClass? c)=>(int)c!.Value;
    public static int level(this PlayerClass? c)=>c!.Value.level();
    public static PlayerClass? getParent(this PlayerClass? c)=>c!.Value.getParent();
    public static bool equalsOrChildOf(this PlayerClass? c,PlayerClass? other)=>other is {} o&&c!.Value.equalsOrChildOf(o);
    public static Race getRace(this PlayerClass? c)=>c!.Value.getRace();
    public static bool isMage(this PlayerClass? c)=>c!.Value.isMage();
    public static PlayerClass? getParent(this PlayerClass c)=>rows.TryGetValue((int)c,out var r)&&r.Parent>=0?(PlayerClass)r.Parent:null;
    public static int level(this PlayerClass c)=>c.getParent() is {} up?up.level()+1:0;
    public static bool childOf(this PlayerClass c,PlayerClass other)=>c.getParent() is {} up&&(up==other||up.childOf(other));
    public static bool equalsOrChildOf(this PlayerClass c,PlayerClass other)=>c==other||c.childOf(other);
    public static bool isMage(this PlayerClass c)=>IsMage((int)c);
    public static Race getRace(this PlayerClass c)
    {
        while(c.getParent() is {} up)c=up;
        return (int)c switch{0 or 10=>Race.HUMAN,18 or 25=>Race.ELF,31 or 38=>Race.DARK_ELF,44 or 49=>Race.ORC,53=>Race.DWARF,_=>Race.KAMAEL};
    }
}
internal sealed record ClassInfo(int Id){public string getClassName()=>PlayerClasses.NameOf(Id);public PlayerClass getPlayerClass()=>(PlayerClass)Id;}
internal sealed class ClassListData
{
    static readonly ClassListData instance=new();
    public static ClassListData getInstance()=>instance;
    public ClassInfo getClass(int id)=>new(id);
    public ClassInfo getClass(PlayerClass id)=>new((int)id);
}
/// <summary>Day and night follow the same clock as the per-character field.</summary>
internal sealed class GameTimeTaskManager
{
    static readonly GameTimeTaskManager instance=new();
    public static GameTimeTaskManager getInstance()=>instance;
    static DateTime Local=>DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;
    /// <summary>Tenths of a second since midnight; a game day is four hours, so any midnight serves as the start.</summary>
    public int getGameTicks()=>(int)(Local.TimeOfDay.TotalMilliseconds/100);
    /// <summary>Minutes of the four-hour game day.</summary>
    public int getGameTime(){var t=Local;return (int)((t.Hour%4*3600+t.Minute*60+t.Second)/10);}
    public bool isNight()=>GameClock.Night(Local);
}
/// <summary>Finds a quest or shared script by number or name on behalf of a character.</summary>
internal sealed class ScriptManager
{
    static readonly ScriptManager instance=new();
    public static ScriptManager getInstance()=>instance;
    internal sealed class Handle(int id,string name)
    {
        sealed class Record:Quest{internal Record(int id)=>Id=id;}
        readonly Record record=new(id);
        public int getId()=>id;
        public string getName()=>name;
        public QuestState newQuestState(Player p)=>record.getQuestState(p.Q,true)!;
        public QuestState? getQuestState(Player p,bool create)=>record.getQuestState(p.Q,create);
        public string? getHtm(Player p,string file)=>GameWorld.Current.Scripts.GetValueOrDefault(name)?.getHtm(p,file);
        public void notifyEvent(string text,Npc? npc,Player? p)=>GameWorld.Current.Scripts.GetValueOrDefault(name)?.notifyEvent(text,npc,p);
    }
    static readonly Dictionary<int,string> quests=typeof(Quest).Assembly.GetTypes().Where(t=>t.IsSubclassOf(typeof(Quest))&&!t.IsAbstract&&t.Name.Length>6&&t.Name[0]=='Q'&&t.Name[1..6].All(char.IsAsciiDigit))
        .GroupBy(t=>int.Parse(t.Name[1..6])).ToDictionary(g=>g.Key,g=>g.First().Name);
    public Handle? getQuest(int id)=>quests.TryGetValue(id,out var name)?new(id,name):null;
    public WorldScript? getScript(string name)=>GameWorld.Current.Scripts.GetValueOrDefault(name);
}
/// <summary>Named values that survive a restart.</summary>
internal sealed class GlobalVariablesManager
{
    public static GlobalVariablesManager getInstance()=>GameWorld.Current.Service<GlobalVariablesManager>();
    static Dictionary<string,string> Data=>GameWorld.Current.Save.Variables;
    public bool hasVariable(string key)=>Data.ContainsKey(key);
    public void set(string key,object value){Data[key]=JString.valueOf(value);GameWorld.Current.SaveRequested=true;}
    public void remove(string key){if(Data.Remove(key))GameWorld.Current.SaveRequested=true;}
    public string? getString(string key,string? fallback="")=>Data.GetValueOrDefault(key)??fallback;
    public int getInt(string key,int fallback=0)=>int.TryParse(Data.GetValueOrDefault(key),out int v)?v:fallback;
    public long getLong(string key,long fallback=0)=>long.TryParse(Data.GetValueOrDefault(key),out long v)?v:fallback;
    public bool getBoolean(string key,bool fallback=false)=>bool.TryParse(Data.GetValueOrDefault(key),out bool v)?v:fallback;
}
/// <summary>Seed of Destruction progress, shared with the quests that read it.</summary>
internal sealed class SeedOfDestructionManager
{
    public static SeedOfDestructionManager getInstance()=>GameWorld.Current.Service<SeedOfDestructionManager>();
    int known;
    public SeedOfDestructionManager(){known=getSoDState();ThreadPool.scheduleAtFixedRate(Watch,5000,5000);}
    /// <summary>1 while the raid is needed, 2 while the seed lies open for hunting.</summary>
    public int getSoDState()=>GameWorld.Current.Globals.DestructionStage(GameWorld.Millis);
    public void increaseSoDTiatKilled()
    {
        GameWorld.Current.Globals.TiatDefeated(GameWorld.Millis);GameWorld.Current.SaveRequested=true;Watch();
    }
    internal void Watch()
    {
        int now=getSoDState();
        if(now==known)return;
        known=now;
        // The crystals inside the open seed belong to EnergySeeds.
        if(GameWorld.Current.Scripts.GetValueOrDefault("EnergySeeds") is {} crystals)crystals.notifyEvent(now==2?"StartSoDAi":"StopSoDAi",null,null);
    }
}
internal static class SeedOfInfinityManager
{
    static HighFiveQuests.SeedOfInfinity Seed=>GameWorld.Current.Infinity;
    public static int getCurrentStage()=>Seed.getCurrentStage();
    public static bool isSeedOpen()=>Seed.isSeedOpen();
    static void Slain(int id){Seed.Kill(id);GameWorld.Current.SaveRequested=true;}
    public static void notifyCohemenesKill()=>Slain(25634);
    public static void notifyEkimusKill()=>Slain(29150);
}
internal sealed class HellboundEngine
{
    static readonly HellboundEngine instance=new();
    public static HellboundEngine getInstance()=>instance;
    static HighFiveQuests.HellboundEngine Island=>GameWorld.Current.Globals.Island([]);
    public int getLevel()=>Island.Level;
    public void setLevel(int level)=>Island.setLevel(level);
    public int getTrust()=>Island.Trust;
    public int getMinTrust()=>Island.getMinTrust();
    public int getMaxTrust()=>Island.getMaxTrust();
    public void updateTrust(int amount,bool useRates)=>Island.updateTrust(amount,useRates);
}
internal sealed class SevenSigns
{
    public const int CABAL_NULL=0,CABAL_DUSK=1,CABAL_DAWN=2,SEAL_NULL=0,SEAL_AVARICE=1,SEAL_GNOSIS=2,SEAL_STRIFE=3;
    public const int PERIOD_COMP_RECRUITING=0,PERIOD_COMPETITION=1,PERIOD_COMP_RESULTS=2,PERIOD_SEAL_VALIDATION=3;
    static readonly SevenSigns instance=new();
    public static SevenSigns getInstance()=>instance;
    static HighFiveQuests.SevenSigns Signs=>GameWorld.Current.Signs;
    public int getCurrentPeriod()=>Signs.getCurrentPeriod();
    public bool isSealValidationPeriod()=>Signs.isSealValidationPeriod();
    public bool isCompetitionPeriod()=>Signs.isCompetitionPeriod();
    public bool isCompResultsPeriod()=>Signs.isCompResultsPeriod();
    public int getPreviousWinner()=>Signs.getPreviousWinner();
    public int getPlayerCabal(int id)=>Signs.getPlayerCabal(id);
    public int getPlayerSeal(int id)=>Signs.getPlayerSeal(id);
    public int getSealOwner(int seal)=>Signs.getSealOwner(seal);
    public int getCabalHighestScore()=>Signs.getCabalHighestScore();
}
internal static class SummonRequestHolder
{
    /// <summary>Whether a character may be moved to another who is calling; tells the caller why not.</summary>
    public static bool checkSummonTargetStatus(Player target,Player caller)
    {
        bool Refuse(SystemMessage message){caller.sendPacket(message);return false;}
        if(target==caller)return false;
        if(target.isAlikeDead())return Refuse(new SystemMessage(SystemMessageId.C1_IS_DEAD_AT_THE_MOMENT_AND_CANNOT_BE_SUMMONED).addPcName(target));
        if(target.isRooted()||target.isInCombat())return Refuse(new SystemMessage(SystemMessageId.C1_IS_ENGAGED_IN_COMBAT_AND_CANNOT_BE_SUMMONED).addPcName(target));
        if(target.isInOlympiadMode()||OlympiadManager.getInstance().isRegisteredInComp(target))return Refuse(new(SystemMessageId.YOU_CANNOT_SUMMON_PLAYERS_WHO_ARE_CURRENTLY_PARTICIPATING_IN_THE_GRAND_OLYMPIAD));
        if(target.isFlyingMounted()||target.isOnEvent()||Festival.Takes(target))return Refuse(new(SystemMessageId.YOUR_TARGET_IS_IN_AN_AREA_WHICH_BLOCKS_SUMMONING));
        if(target.isInsideZone(ZoneId.NO_SUMMON_FRIEND)||target.isInsideZone(ZoneId.JAIL))
            return Refuse(new SystemMessage(SystemMessageId.C1_IS_IN_AN_AREA_WHICH_BLOCKS_SUMMONING).addString(target.getName()));
        if(caller.getWorldInstance() is {} place&&(!GeneralConfig.ALLOW_SUMMON_IN_INSTANCE||!place.isPlayerSummonAllowed()))return Refuse(new(SystemMessageId.YOU_MAY_NOT_SUMMON_FROM_YOUR_CURRENT_LOCATION));
        if(caller.P.InSevenSignsDungeon)
        {
            var signs=SevenSigns.getInstance();int side=signs.getPlayerCabal(target.ObjectId);
            if(signs.isSealValidationPeriod()?side!=signs.getCabalHighestScore():side==0)return Refuse(new(SystemMessageId.YOUR_TARGET_IS_IN_AN_AREA_WHICH_BLOCKS_SUMMONING));
        }
        return true;
    }
}
internal sealed class WalkingTaskManager
{
    static readonly WalkingTaskManager instance=new();
    public static WalkingTaskManager getInstance()=>instance;
    public void startMoving(Npc npc,string route)=>WalkingManager.getInstance().startMoving(npc,route);
    public bool isOnWalk(Npc npc)=>npc.isWalker();
}
/// <summary>java.time.format.DateTimeFormatter for the few patterns scripts log with.</summary>
internal sealed class DateTimeFormatter(string pattern)
{
    public static DateTimeFormatter ofPattern(string pattern)=>new(pattern);
    public string format(DateTime at)=>at.ToString(pattern,System.Globalization.CultureInfo.InvariantCulture);
}
/// <summary>Town regions and where a character appears when it leaves a place.</summary>
internal sealed class MapRegionData
{
    static readonly MapRegionData instance=new();
    public static MapRegionData getInstance()=>instance;
    /// <summary>The town whose region the object stands in.</summary>
    internal string getClosestTownName(WorldObject at)=>getMapRegion(at.X,at.Y)?.Town??"Aden Castle Town";
    internal sealed record Region(string Name,string Town,int Castle,int LocId,List<Location> Points,List<Location> Chaotic,Dictionary<Race,string> Banned,int Board);
    static readonly Dictionary<string,Region> regions=[];
    static readonly Dictionary<(int,int),Region> tiles=[];
    static MapRegionData()
    {
        foreach(string file in Directory.GetFiles(DataFile.At("mapregion"),"*.xml").OrderBy(f=>f,StringComparer.Ordinal))
            foreach(var e in XElement.Load(file).Elements("region"))
            {
                static Location At(XElement p)=>new((int)p.Attribute("X")!,(int)p.Attribute("Y")!,(int)p.Attribute("Z")!);
                bool Is(XElement p,string key)=>(bool?)p.Attribute(key)==true;
                var points=e.Elements("respawnPoint").ToArray();
                var banned=new Dictionary<Race,string>();
                foreach(var b in e.Elements("banned"))if(Enum.TryParse<Race>((string?)b.Attribute("race"),out var race))banned[race]=(string)b.Attribute("point")!;
                var region=new Region((string)e.Attribute("name")!,(string)e.Attribute("town")!,(int?)e.Attribute("castle")??0,(int?)e.Attribute("locId")??0,
                    points.Where(p=>!Is(p,"isOther")&&!Is(p,"isChaotic")&&!Is(p,"isBanish")).Select(At).ToList(),points.Where(p=>Is(p,"isChaotic")).Select(At).ToList(),banned,(int?)e.Attribute("bbs")??0);
                regions[region.Name]=region;
                foreach(var m in e.Elements("map"))tiles.TryAdd(((int)m.Attribute("X")!,(int)m.Attribute("Y")!),region);
            }
    }
    /// <summary>Each region tile covers 32768 units; tile 20,18 starts at the map origin.</summary>
    internal Region? getMapRegion(int x,int y)=>tiles.GetValueOrDefault(((x>>15)+20,(y>>15)+18));
    internal Region Nearest(Player? p,int x,int y)
    {
        var region=getMapRegion(x,y)??regions["talking_island_town"];
        for(int i=0;i<4&&p!=null&&region.Banned.TryGetValue(p.getRace(),out var other)&&regions.TryGetValue(other,out var next);i++)region=next;
        return region;
    }
    public Location getSpawnLocByRegionName(string name)=>Any(regions[name].Points);
    static Location Any(List<Location> points)=>points[PlayerConfig.RANDOM_RESPAWN_IN_TOWN_ENABLED?Rnd.get(points.Count):0].clone();
    public Location getTeleToLocation(Creature who,TeleportWhereType where)
    {
        if(who is Player p)
        {
            if(p.getClan() is {} clan&&!p.isFlying())
                switch(where)
                {
                    case TeleportWhereType.CLANHALL:
                        if(clan.Hideout>0&&ZoneManager.getInstance().Hall(clan.Hideout)?.getSpawnLoc() is {} hall)return hall;
                        break;
                    case TeleportWhereType.CASTLE:
                        var castle=CastleManager.getInstance().getCastles().Find(c=>c.getOwner()==clan);
                        if(castle==null&&Siege.At(p) is {} held&&held.checkIsDefender(clan))castle=held.getCastle();
                        if(castle?.getResidenceZone().getSpawnLoc() is {} hold)return hold;
                        break;
                    case TeleportWhereType.SIEGEFLAG:
                        if(Siege.Refuge(p) is {} tent)return tent;
                        break;
                    case TeleportWhereType.FORTRESS:
                        var fort=FortManager.getInstance().getForts().Find(f=>f.getOwnerClan()==clan);
                        if(fort?.getResidenceZone().getSpawnLoc() is {} keep)return keep;
                        break;
                }
            if(CastleManager.getInstance().getCastle(p) is {} near&&near.getSiege().isInProgress()&&(near.getSiege().checkIsDefender(p.getClan())||near.getSiege().checkIsAttacker(p.getClan()))
                &&SevenSigns.getInstance().getSealOwner(SevenSigns.SEAL_STRIFE)==SevenSigns.CABAL_DAWN&&near.getResidenceZone().getOtherSpawnLoc() is {} camp)return camp;
            if(p.getWorldInstance()?.getExitLocation(p) is {} exit)return exit;
        }
        if(who is Player{P.Karma:>0} outlaw&&Nearest(outlaw,who.X,who.Y).Chaotic is {Count:>0} den)return Any(den);
        if(who is Player soldier&&Factions.Refuge(soldier) is {} home)return home;
        if(who is Player runner&&ZoneManager.getInstance().getZone<RespawnZone>(who)?.PointFor(runner.getRace()) is {} named&&regions.TryGetValue(named,out var fixedRegion))return Any(fixedRegion.Points);
        return Any(Nearest(who as Player,who.X,who.Y).Points);
    }
}
/// <summary>
/// Checks certification skills when a character enters: none may be active on a subclass, and each needs the
/// certificate record made when it was taught. Unproven skills are removed, as the shipped configuration asks.
/// </summary>
internal sealed class SubClassSkills:WorldScript
{
    static readonly int[] certified=[631,632,633,634,637,638,639,640,641,642,643,644,645,646,647,648,650,651,652,653,654,655,656,657,658,659,660,661,662,799,800,801,802,803,804,1489,1490,1491];
    static readonly string[] variables=["EmergentAbility65-","EmergentAbility70-","ClassAbility75-","ClassAbility80-"];
    SubClassSkills(){}
    [RegisterEvent(EventType.ON_PLAYER_LOGIN)]
    [RegisterType(ListenerRegisterType.GLOBAL_PLAYERS)]
    public void onEnterWorld(OnPlayerLogin e)
    {
        var p=e.getPlayer();
        if(!GeneralConfig.SKILL_CHECK_ENABLE||p.isGM()&&!GeneralConfig.SKILL_CHECK_GM)return;
        var owned=p.getAllSkills().Where(s=>certified.Contains(s.getId())).ToArray();
        if(owned.Length==0)return;
        void Drop(Skill s,string why)
        {
            LOGGER.warning($"{p} has an invalid certificate skill {s}: {why}");
            if(GeneralConfig.SKILL_CHECK_REMOVE)p.removeSkill(s);
        }
        if(p.isSubClassActive()){foreach(var s in owned)Drop(s,"subclass active");return;}
        if(getQuestState(p,false)==null)newQuestState(p);
        var proven=new Dictionary<int,int>();
        foreach(string name in variables)
            for(int i=1;i<=PlayerConfig.MAX_SUBCLASS;i++)
                if(p.getVariables().getString(name+i,"")! is {} v&&v.EndsWith(';')&&int.TryParse(v[..^1],out int id))proven[id]=proven.GetValueOrDefault(id)+1;
        foreach(var s in owned)if(s.getLevel()>proven.GetValueOrDefault(s.getId()))Drop(s,"no certificate for this level");
    }
}
