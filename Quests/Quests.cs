namespace HighFiveQuests;
internal enum WeaponType {FIST,DUALFIST,BLUNT,SWORD,BOW,POLE,DAGGER,NONE,DUAL,ETC,FISHINGROD,RAPIER,ANCIENTSWORD,CROSSBOW,FLAG,OWNTHING,DUALDAGGER}
internal record Item(int Id){public int getId()=>Id;public WeaponType getItemType()=>Id switch{2368=>WeaponType.DUALFIST,6 or 748 or 2370=>WeaponType.BLUNT,10 or 1182 or 3471 or 4665=>WeaponType.DAGGER,3026=>WeaponType.POLE,1181 or 3028=>WeaponType.BOW,_=>HighFiveWorld.ItemData.getInstance().getTemplate(Id) is {} t&&t.isWeapon()&&Enum.TryParse<WeaponType>(t.GearType,out var type)?type:WeaponType.SWORD};}
internal record Location(int X,int Y,int Z,int Heading=0);
internal abstract class NpcScript:Quest
{
    internal static readonly NpcScript[] Dialogs=typeof(NpcScript).Assembly.GetTypes()
        .Where(t=>t.IsSubclassOf(typeof(NpcScript))&&!t.IsAbstract)
        .Where(t=>!t.Name.StartsWith("Legacy") || t.Assembly.GetType(t.Namespace+"."+t.Name[6..])==null)
        .Select(t=>(NpcScript)Activator.CreateInstance(t,true)!).ToArray();
}
internal record ItemChanceHolder(int ItemId,double Chance,long Amount=1):ItemHolder(ItemId,Amount)
{
    public double getChance()=>Chance;
}
internal static class StringUtil
{
    public static bool isNumeric(string text)=>!string.IsNullOrEmpty(text)&&text.All(char.IsAsciiDigit);
}
internal static class Arrays
{
    public static List<T> asList<T>(params T[] values)=>values.ToList();
}
internal enum QuestFinishType { DAILY }
internal record ItemHolder(int Id,long Count)
{
    public int getId()=>Id;
    public long getCount()=>Count;
}
internal static class Phase {public const int CREATED=0,STARTED=1,COMPLETED=2;}
internal sealed partial class Progress
{
    public Dictionary<int,List<int>> Symbols {get;set;}=[];
    public Dictionary<int,long> InstanceLocks {get;set;}=[];
    /// <summary>When the character was made, in Unix milliseconds.</summary>
    public long BornAt {get;set;}
    public int PenitentLevel {get;set;}
    public long PenitentXp {get;set;}
    public int DeathPenaltyLevel {get;set;}
    public int Fame {get;set;}
    public int PkKills {get;set;}
    public int PvpKills {get;set;}
    public int Karma {get;set;}
    /// <summary>Experience before the last death, 0 once a resurrection has used it.</summary>
    public long XpBeforeDeath {get;set;}
    public bool HeroStatus {get;set;}
    public bool InSevenSignsDungeon {get;set;}
    public Location? ReturnPoint {get;set;}
    public int Vitality {get;set;}
    /// <summary>When the character last left the world, 0 while it is there.</summary>
    public long LeftAt {get;set;}
    /// <summary>Looks changed by an elixir, over those chosen at birth.</summary>
    public int? HairStyle {get;set;}
    public int? HairColor {get;set;}
    public int? FaceStyle {get;set;}
    public bool PowerStrike {get;set;}
    public bool AcademyMember {get;set;}
    public int Sponsor {get;set;}
    public int Apprentice {get;set;}
    int wielded;
    /// <summary>The weapon in hand. Older saves name only the weapon, so the choice is applied once the bag is known.</summary>
    public int Wielded
    {
        get=>Bag.Worn(Doll.RHAND)?.Id??0;
        set{wielded=value;Arm();}
    }
    void Arm()
    {
        if(wielded==0){Bag.Strip(Doll.RHAND);return;}
        if(Wielded!=wielded&&Bag.Any(wielded) is {} weapon)Bag.Wear(weapon);
    }
    public int QuestWeapon=>Wielded is 13845 or 13881 or 3471 or 4665 or 1181 or 1182 or 748 or 1142 or 3026 or 3027 or 3028 or 3029 && Bag.GetValueOrDefault(Wielded)>0?Wielded:0;
    public int Form {get;set;}
    public long FormExpiry {get;set;}
    /// <summary>The cursed sword this character holds, and the level of the skill it lends.</summary>
    public int Cursed {get;set;}
    public int CurseSkill {get;set;}
    /// <summary>The collar whose animal was out, and the servitor, when the character last left.</summary>
    public int CalledPet {get;set;}
    public HighFiveWorld.ServitorRecord? Servant {get;set;}
    /// <summary>Speed of the animal under the saddle.</summary>
    internal (double Walk,double Run)? Mounted;
    public int ClanUnitId {get;set;}
    public int CurrentForm=>Form!=0&&FormExpiry>DateTimeOffset.UtcNow.ToUnixTimeSeconds()?Form:0;
    /// <summary>What the form at work looks like and can do.</summary>
    internal HighFiveWorld.Transform? Shape=>HighFiveWorld.TransformData.Of(CurrentForm);
    public long GazeUntil {get;set;}
    /// <summary>Recommendations received, those left to give, milliseconds left of their bonus, and the morning they were last counted.</summary>
    public int Esteem {get;set;}
    public int EsteemLeft {get;set;}=20;
    public long EsteemTime {get;set;}=3600000;
    /// <summary>Grades of equipment a skill lets the character wear beyond its own.</summary>
    internal int GradeBonus;
    public long EsteemDay {get;set;}
    /// <summary>Nevit's hunting bonus: points, seconds hunted today, seconds left of the blessing, and the morning they were last counted.</summary>
    public int NevitPoints {get;set;}
    public int NevitTime {get;set;}
    public int NevitLeft {get;set;}
    public long NevitDay {get;set;}
    /// <summary>Items waiting at a dimensional merchant, by their place in the list.</summary>
    public SortedDictionary<int,HighFiveWorld.DimensionalItem> Dimensional {get;set;}=[];
    public bool Noble {get;set;}
    public int InstanceId {get;set;}
    public int SignCycle {get;set;}=-1;
    public int Cabal {get;set;}
    public int Seal {get;set;}
    public int SignScore {get;set;}
    public int SignStones {get;set;}
    /// <summary>Ancient adena for the stones, to be fetched when the own side has won.</summary>
    public int SignAdena {get;set;}
    /// <summary>The skill the holders of the Seal of Strife, or those they defeated, bear while the seals are valid.</summary>
    public int StrifeMark {get;set;}
    public Clan? Founded {get;set;}
    public int ClanId {get;set;}
    public TerritoryProgress War {get;set;}=new();
    public HellboundEngine Hellbound {get;set;}=new();
    public int? Profession {get;set;}
    public long Xp {get;set;}
    public int Sp {get;set;}
    Bag bag=new();
    public Bag Bag {get=>bag;set{bag=value;if(wielded!=0)Arm();}}
    Template? born;
    /// <summary>Template of the class at work, once the first equipment is handed out.</summary>
    internal Template? Body=>born==null?null:Realm.Root(Profession??born.Job);
    internal int BaseClass(int job)=>ClassIndex!=0&&MainClass is {} main?main.ClassId:Profession??job;
    /// <summary>Whether the starting equipment has been handed out as real items.</summary>
    public bool Outfitted {get;set;}
    /// <summary>Gives a new character its first equipment, once.</summary>
    internal void Outfit(int job)
    {
        born??=Realm.Jobs[job];
        if(Outfitted)return;
        Outfitted=true;
        var armed=Bag.Worn(Doll.RHAND);
        var first=new List<ItemStack>();
        foreach(var item in Realm.Data.Gear(job))
        {
            var made=Bag.Add(item.Id,item.Count);
            if(item.Equipped&&!(armed!=null&&made.T?.isWeapon()==true))Bag.Wear(made);
            first.Add(made);
        }
        Bag.Arrange(first.Select(i=>i.Oid).ToArray());
    }
    public Dictionary<int,int> Stages {get;set;}=new();
    public string Title {get;set;}="";
    public int TitleColor {get;set;}=0xFFFF77;
    public int NameColor {get;set;}=0xFFFFFF;
    public int CafePoints {get;set;}
    /// <summary>The settings of the automatic hunt, once they were opened.</summary>
    public HighFiveWorld.AutoSettings? Auto {get;set;}
    /// <summary>The key bar. Null until the character has its first items.</summary>
    public List<Shortcut>? Bar {get;set;}
    /// <summary>Items kept with the private warehouse keeper.</summary>
    public Bag Warehouse {get;set;}=new();
    /// <summary>Parcels waiting for this character at any freight office.</summary>
    public Bag Freight {get;set;}=new();
    /// <summary>Recipes in the crafting book, by recipe list id.</summary>
    public SortedSet<int> Recipes {get;set;}=[];
    public List<Macro> Macros {get;set;}=[];
    /// <summary>Places marked for "My Teleports" and how many there is room for.</summary>
    public List<Bookmark> Bookmarks {get;set;}=[];
    public int BookmarkSlots {get;set;}
    public int MacroRevision {get;set;}
    /// <summary>Object ids of friends and of people whose messages are refused.</summary>
    public HashSet<int> Friends {get;set;}=[];
    public HashSet<int> Blocked {get;set;}=[];
    public bool BlockAll {get;set;}
    /// <summary>Names in the mail address book.</summary>
    public List<string> Contacts {get;set;}=[];
    internal List<Shortcut> Keys(int job)
    {
        if(Bar==null)
        {
            Bar=[];
            foreach(var k in Realm.Data.ShortcutDefinitions(job))
            {
                int slot=k.Slot+12*k.Page;
                if(k.Type=="ACTION")Bar.Add(new(slot,ShortcutKind.ACTION,k.Id));
                if(k.Type=="SKILL")Bar.Add(new(slot,ShortcutKind.SKILL,k.Id,k.Level));
                if(k.Type=="ITEM"&&Bag.Any(k.Id) is {} item)Bar.Add(new(slot,ShortcutKind.ITEM,item.Oid));
            }
        }
        Bar.RemoveAll(k=>k.Kind==ShortcutKind.ITEM&&Bag.Find(k.Id)==null);
        return Bar;
    }
    public Dictionary<string,string> Vars {get;set;}=new();
    public int Level=>Realm.Data.LevelForExp(Xp);
    public void Grant(int id,long count)
    {
        long total=checked(Bag.GetValueOrDefault(id)+count);
        if(total<=0)Bag.Remove(id);else if(count>0)Bag.Add(id,count);else if(count<0)Bag.Take(id,-count);
    }
}
internal sealed record Bookmark(int Id,int X,int Y,int Z,int Icon,string Tag,string Name);
internal sealed record MacroStep(int Entry,int Type,int First,int Second,string Text);
internal sealed record Macro(int Id,string Name,string Description,string Acronym,int Icon,List<MacroStep> Steps);
internal enum ShortcutKind {NONE,ITEM,SKILL,ACTION,MACRO,RECIPE,BOOKMARK}
internal sealed record Shortcut(int Slot,ShortcutKind Kind,int Id,int Level=0,int Character=1,int Group=-1);
internal static class Extensions
{
    public static int getId(this PlayerClass job)=>(int)job;
    public static bool equalsIgnoreCase(this string a,string b)=>string.Equals(a,b,StringComparison.OrdinalIgnoreCase);
}
internal record SocialAction(int ObjectId,int ActionId);
internal sealed class Player(Progress progress,int job,int objectId=0)
{
    internal readonly Progress P=progress;
    internal double FacingX=1,FacingY;
    public int getCurrentHp()=>Hp;
    public int getMaxHp()=>MaxHp;
    public Player asPlayable()=>this;
    public bool isCursedWeaponEquipped()=>P.Cursed!=0;
    internal Instance? World;
    internal ScriptScene? Session;
    internal KrateiArena? Arena;
    public KrateiArena? getKrateiArena()=>Arena;
    public Instance? getInstanceWorld()=>World??Instance.Shared(P.InstanceId,this);
    public void setInstanceById(int id)
    {
        if(id==0&&World?.getTemplateId()==117)World.ejectPlayer(this);
        else P.InstanceId=id;
    }
    public void setIn7sDungeon(bool value)=>P.InSevenSignsDungeon=value;
    public int getExpertiseLevel()=>getLevel() switch
    {
        <20=>0, <40=>1, <52=>2, <61=>3, <76=>4, _=>5
    };
    public void ReduceDeathPenalty()
    {
        if(P.DeathPenaltyLevel<=0)return;
        P.DeathPenaltyLevel--;
        Pending.Add(Wire.Packet(249,0,0,0,0,0,0,0,P.DeathPenaltyLevel,0));
        Dirty=true;
    }
    public int getFame()=>P.Fame;
    public int getPkKills()=>P.PkKills;
    public void setFame(int value)=>P.Fame=Math.Clamp(value,0,HighFiveWorld.PlayerConfig.MAX_PERSONAL_FAME_POINTS);
    public void setPkKills(int value)=>P.PkKills=Math.Max(0,value);
    public bool isHero()=>P.HeroStatus;
    public void updateUserInfo()=>Dirty=true;
    public bool isNoble()=>P.Noble;
    public void setNoble(bool value)=>P.Noble=value;
    public void broadcastSocialAction(int action)=>Actions.Add(new(getObjectId(),action));
    public readonly List<byte[]> Pending=[];
    public Player getRadar()=>this;
    public void addMarker(int x,int y,int z)
    {
        Pending.Add(Packets.RadarControl(2,2,x,y,z));
        Pending.Add(Packets.RadarControl(0,1,x,y,z));
    }
    public void removeMarker(int x,int y,int z)=>Pending.Add(Packets.RadarControl(1,1,x,y,z));
    public void sendPacket(SystemMessageId id)=>Pending.Add(Wire.Packet(98,(int)id,0));
    public void remove(string key)=>P.Vars.Remove("var/"+key);
    public int Healing;
    public bool isDead()=>MaxHp>0&&Hp<=0;
    public bool isGM()=>HighFiveWorld.Access.Staff(P.AccessLevel);
    public bool isPlayable()=>true;
    public int getTransformationId()=>isTransformed()?P.CurrentForm:0;
    public bool isTransformed()=>P.CurrentForm!=0&&P.Shape?.isStance()!=true;
    public void Transform(int id,int seconds)
    {
        P.Form=id;
        P.FormExpiry=seconds<0?long.MaxValue:DateTimeOffset.UtcNow.ToUnixTimeSeconds()+seconds;
    }
    internal bool TestingMaguen;
    internal readonly AuraList Auras=new();
    internal int Tar;
    internal int TarLevel(long now)=>Effects.GetValueOrDefault(6142)>now?Tar:0;
    internal readonly PlasmaEffects Plasma=new();
    internal readonly Dictionary<int,long> Effects=[];
    internal long PoisonTick,DeathStrike;
    readonly Dictionary<int,(long Next,int Interval,int Power)> wounds=[];
    internal void ApplyWound(int id,long now,int duration,int interval,int power)
    {
        Effects[id]=now+duration;
        wounds[id]=(now+interval,interval,power);
    }
    internal int WoundDamage(long now)
    {
        int damage=0;
        foreach(var (id,wound) in wounds.ToArray())
        {
            long until=Effects.GetValueOrDefault(id);
            long elapsed=Math.Min(now,until)-wound.Next;
            if(elapsed>=0)
            {
                int ticks=(int)(elapsed/wound.Interval)+1;
                damage+=ticks*wound.Power;
                wounds[id]=(wound.Next+ticks*wound.Interval,wound.Interval,wound.Power);
            }
            if(now>=until){wounds.Remove(id);Effects.Remove(id);}
        }
        return damage;
    }
    internal int QuestDamage(long now)
    {
        int damage=0;
        if(Effects.TryGetValue(5256,out long expiry)&&now>=expiry){Effects.Remove(5256);damage=90000;}
        if(DeathStrike!=0&&now>=DeathStrike){DeathStrike=0;damage=90000;}
        if(PoisonTick>0&&Effects.TryGetValue(4082,out long until))
        {
            long elapsed=Math.Min(now,until)-PoisonTick;
            if(elapsed>=0)
            {
                int ticks=(int)(elapsed/5000)+1;
                damage+=20*ticks;
                PoisonTick+=5000L*ticks;
            }
            if(now>=until){Effects.Remove(4082);PoisonTick=0;}
        }
        return damage;
    }
    internal int TrialPower(int enemy)=> (P.QuestWeapon,enemy) switch{(13845,27380)=>10+(isAffectedBySkill(2635)?20:0),(13881,27381)=>10+(isAffectedBySkill(2636)?20:0),_=>0};
    public bool isAffectedBySkill(int id)=>Effects.GetValueOrDefault(id)>Environment.TickCount64;
    internal Npc? Summon {get;set;}
    public bool hasSummon()=>Summon is {Removed:false}&&!Summon.isDead();
    public void stopAllEffects(){Effects.Clear();P.Form=0;P.FormExpiry=P.GazeUntil=0;}
    public bool Fighting;
    public bool isInCombat()=>Fighting;
    public ItemHolder? getItemByItemId(int id)=>P.Bag.TryGetValue(id,out var count)?new(id,count):null;
    public int getInstanceId()=>P.InstanceId;
    public double calculateDistance3D(Npc n)=>LocationUtil.Distance(Position,n.getLocation(),true);
    public double calculateDistance2D(Npc n)=>LocationUtil.Distance(Position,n.getLocation(),false);
    public bool isInsideRadius3D(Player p,int range)=>LocationUtil.checkIfInRange(range,this,p,true);
    public bool isInsideRadius3D(Npc n,int range)=>LocationUtil.checkIfInRange(range,n,this,true);
    public Player getInventory()=>this;
    public long getInventoryItemCount(int id,int enchant,bool equipped)=>P.Bag.GetValueOrDefault(id);
    public bool exchangeItemsById(ItemProcessType process,Npc npc,int cost,long amount,int reward,long count,bool announce)
    {
        if(amount<=0||count<=0||P.Bag.GetValueOrDefault(cost)<amount)return false;
        P.Grant(cost,-amount);P.Grant(reward,count);return true;
    }
    public bool destroyItemByItemId(ItemProcessType process,int id,long count,Player owner,bool announce)
    {
        if(count<=0||P.Bag.GetValueOrDefault(id)<count)return false;
        P.Grant(id,-count);return true;
    }
    public void addItem(ItemProcessType process,int id,long count,object? npc,bool announce)=>P.Grant(id,count);
    public Location Position=new(0,0,0); public int getX()=>Position.X; public int getY()=>Position.Y; public int getZ()=>Position.Z;
    public ClanRegistry? Clans;
    public void sendPacket(ExQuestNpcLogList list)=>Pending.Add(list.Encode());
    public void sendPacket(NpcSay message)=>Pending.Add(message.Encode());
    public void sendPacket(RadarControl r)=>Pending.Add(Packets.RadarControl(r.Show,r.Type,r.X,r.Y,r.Z));
    public void sendPacket(SystemMessage message)=>Pending.Add(message.Encode());
    public Clan? Guild;
    public Clan? getClan()=>Guild;
    public bool isClanLeader()=>Guild!=null&&Guild.Founder==getObjectId();
    public bool hasAccess(ClanAccess access)=>Guild?.Allows(getObjectId(),P,access)==true;
    public bool isInsideZone(ZoneId zone)=>ZoneMap.Contains(zone,Position);
    public bool isPlayer()=>true;
    public bool isFlying()=>P.Shape?.isFlying()==true;
    public bool isOnEvent()=>P.War.Side!=0;
    bool minimap;
    public bool isMinimapAllowed()=>minimap;
    public void setMinimapAllowed(bool value)=>minimap=value;
    public int getPledgeType()=>P.AcademyMember?-1:P.ClanUnitId;
    public int getSponsor()=>P.Sponsor;
    public int getApprentice()=>P.Apprentice;
    public int getClanId()=>P.ClanId;
    public Party? Group;
    public Party? getParty()=>Group;
    public bool isInParty()=>Group!=null;
    public int Hp,MaxHp,Mp,MaxMp;
    public readonly Queue<byte[]> Outbox=new();
    public void Post(byte[] packet){if(Outbox.Count<256)Outbox.Enqueue(packet);}
    public bool Dirty;
     public int getBaseClass()=>getClassId();
    public Dictionary<int,QuestState> States=new();
    internal readonly List<string> Sounds=[]; public List<int> Messages=[];
    public QuestState? getQuestState(string name)=>Quest.All.FirstOrDefault(q=>q.Name==name)?.getQuestState(this,false);
    public Player getVariables()=>this;
    public int getInt(string key,int fallback)=>int.TryParse(P.Vars.GetValueOrDefault("var/"+key),out var v)?v:fallback;
    public void set(string key,int value)=>P.Vars["var/"+key]=value.ToString();
    public List<SocialAction> Actions=[];
    public void sendPacket(SocialAction act)=>Actions.Add(act);
    public long getAdena()=>P.Bag.GetValueOrDefault(57);
    public void teleToLocation(Npc n)=>Destination=n.getLocation();
    public void teleToLocation(Location l,bool randomOffset)=>Destination=l;
    public void teleToLocation(Location l,int offset)=>Destination=l;
    public string Name="";
    public string getName()=>Name;
    public bool isSubClassActive()=>false;
    public Location? Destination;
    public void teleToLocation(Location l)=>Destination=l;
    public void teleToLocation(int x,int y,int z)=>Destination=new(x,y,z);
    public int getObjectId()=>objectId;
    static readonly Dictionary<string,HashSet<int>> Categories=System.Xml.Linq.XElement.Load(
        Path.Combine(AppContext.BaseDirectory,"Data","CategoryData.xml")).Elements("category")
        .ToDictionary(x=>(string)x.Attribute("name")!,x=>x.Elements("id").Select(i=>(int)i).ToHashSet());
    public bool isInCategory(string name)=>Categories.TryGetValue(name,out var ids)&&ids.Contains(getClassId());
    public static bool InCategory(string name,int id)=>Categories.TryGetValue(name,out var ids)&&ids.Contains(id);
    public bool Near {get;set;}=true;
    public Race getRace()=>(Race)Realm.Root(P.BaseClass(job)).Race;
    public PlayerClass getPlayerClass()=>(PlayerClass)getClassId();
    static readonly Dictionary<int,int> Parents=System.Xml.Linq.XElement.Load(
        Path.Combine(PlayerData.Folder,"classList.xml")).Elements("class")
        .Where(c=>c.Attribute("parentClassId")!=null)
        .ToDictionary(c=>(int)c.Attribute("classId")!,c=>(int)c.Attribute("parentClassId")!);
    public int classTier()=>Tier(getClassId());
    internal static int Tier(int id)
    {
        int n=0;
        while(Parents.TryGetValue(id,out var parent)){n++;id=parent;}
        return n;
    }
    public void setPlayerClass(int id)
    {
        if(!Parents.TryGetValue(id,out int parent)||parent!=getClassId())
            throw new InvalidOperationException("Invalid class transition");
        P.Profession=id;
    }
    public void setBaseClass(int id)
    {
        if(id!=getClassId())throw new InvalidOperationException("Subclass not supported");
    }
    public int getLevel()=>P.Level;
    public Item? getActiveWeaponInstance()
    {
        if(P.Bag.Worn(Doll.RHAND) is {} held&&held.T?.isWeapon()!=false)return new(held.Id);
        if(P.Outfitted)return null;
        var starter=Realm.Data.Gear(job).FirstOrDefault(x=>x.Equipped&&x.Id is 6 or 10 or 2368 or 2369 or 2370);
        return starter==null?null:new(starter.Id);
    }
    public int InitialJob=>job;
    internal int Film;
    public int PowerStrikeCost=>Realm.Jobs[job].PowerStrikeCost;
    public int getClassId()=>P.Profession??job;
    public bool isMageClass()=>job is 10 or 25 or 38 or 49;
}
internal sealed class QuestState(Quest quest,Player player)
{
    Progress P=>player.P;
    public Player getPlayer()=>player;
    public void setMemoState(int n)=>set("memo",n);
    public int getMemoState()=>getInt("memo");
    public bool isMemoState(int n)=>getMemoState()==n;
    public int getMemoStateEx(int slot)=>getInt("ex"+slot);
    public void setMemoStateEx(int slot,int value)=>set("ex"+slot,value);
    public bool isMemoStateEx(int slot,int value)=>getMemoStateEx(slot)==value;
    public void showQuestionMark(int n)=>player.Pending.Add(Packets.TutorialShowQuestionMark(n));
    public int getCond()=>P.Stages.GetValueOrDefault(quest.Id);
    public void setState(int phase)=>setCond(phase==Phase.COMPLETED?-1:phase==Phase.CREATED?0:Math.Max(1,getCond()));
    public bool isCreated()=>getCond()==0;
    public bool isCompleted()=>getCond()==-1;
    public bool isStarted()=>getCond()>0;
    public int getState()=>isStarted()?1:isCompleted()?2:0;
    public bool isCond(int n)=>getCond()==n;
    public void setCond(int n,bool notify=false)=>P.Stages[quest.Id]=n;
    public void startQuest()=>setCond(1);
    internal static DateTime NextReset(DateTime now)=>now.Date.AddDays(now.Hour>=6?1:0).AddHours(6).AddMinutes(30);
    public bool isNowAvailable()=>long.TryParse(get("restart"),out long t)&&DateTimeOffset.Now.ToUnixTimeMilliseconds()>=t;
    public void exitQuest(QuestFinishType type,bool notify)
    {
        exitQuest(false,notify);
        set("restart",new DateTimeOffset(NextReset(DateTime.Now)).ToUnixTimeMilliseconds());
    }
    public void exitQuest(bool repeat,bool notify=false)
    {
        foreach(var id in quest.Items)P.Bag.Remove(id);
        foreach(var k in P.Vars.Keys.Where(k=>k.StartsWith(quest.Id+"/")).ToArray())P.Vars.Remove(k);
        setCond(repeat?0:-1);
    }
    string Key(string key)=>quest.Id+"/"+key;
    public void set(string key,object value)=>P.Vars[Key(key)]=value.ToString()!;
    public string get(string key)=>P.Vars.GetValueOrDefault(Key(key),"");
    public int getInt(string key)=>int.TryParse(get(key),out int n)?n:0;
    public bool isSet(string key)=>P.Vars.ContainsKey(Key(key));
    public void unset(string key)=>P.Vars.Remove(Key(key));
}
internal abstract partial class Quest
{
    public int Id;
    internal bool Custom;
    protected void setCustom(bool custom)=>Custom=custom;
    public readonly HashSet<int> Starts=[],Talk=[],Kills=[],Items=[];
    public string Name=>GetType().Name;
    /// <summary>The name for a player's eyes: without the number, in separate words.</summary>
    internal string Title=>System.Text.RegularExpressions.Regex.Replace(System.Text.RegularExpressions.Regex.Replace(Name,"^Q[0-9]+_",""),"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])"," ").Replace('_',' ');
    public static readonly Quest[] All=QuestMasterHandler.Load();
    protected void clearRadar(Player p)=>p.Pending.Add(Packets.RadarControl(2,2,0,0,0));
    internal static readonly Quest Guide=new GuideQuest();
    sealed class GuideQuest:Quest { public GuideQuest(){Id=-100;} }
    internal static bool haveNRMemo(QuestState q,int id)=>q.getInt("flag"+id)>0;
    internal static void setNRMemo(QuestState q,int id)=>q.set("flag"+id,1);
    internal static void setNRMemoState(QuestState q,int id,int v)=>q.set("state"+id,v);
    internal static int getNRMemoState(QuestState q,int id)=>q.getInt("state"+id);
    protected static void showOnScreenMsg(Player p,NpcStringId msg,int pos,int time)=>p.Messages.Add((int)msg);
    protected Player? getRandomPartyMemberState(Player p,int state)
    {
        var candidates=(p.Group?.getMembers()??[p]).Where(m=>m.getInstanceId()==p.getInstanceId()&&
            m.isInsideRadius3D(p,1500)&&getQuestState(m,false)?.getState()==state).ToList();
        return candidates.Count>0?getRandomEntry(candidates):null;
    }
    protected virtual QuestState? getRandomPartyMemberState(Player p,int cond,int mode,Npc npc)
    {
        if(mode<1)return null;
        var candidates=new List<QuestState>();
        foreach(var member in p.Group?.getMembers()??[p])
        {
            var q=getQuestState(member,false);
            if(member.getInstanceId()==p.getInstanceId()&&q!=null&&checkPartyMember(q,npc)&&(cond<0?q.isStarted():q.isCond(cond)))
                for(int i=0;i<(member==p?mode:1);i++)candidates.Add(q);
        }
        if(candidates.Count==0)return null;
        var choice=candidates[getRandom(candidates.Count)];
        var chosen=choice.getPlayer();
        return chosen.Near&&(npc.Body==null?LocationUtil.checkIfInRange(1500,p,chosen,true):LocationUtil.checkIfInRange(1500,npc,chosen,true))?choice:null;
    }
    protected int[] getRegisteredItemIds()=>Items.ToArray();
    protected static int getOneTimeQuestFlag(Player p,int id)=>p.P.Stages.GetValueOrDefault(id)==-1?1:0;
    protected static void setOneTimeQuestFlag(Player p,int id,int value)=>p.P.Stages[id]=value==1?-1:1;
    protected static bool haveMemo(Player p,int id)=>p.P.Stages.GetValueOrDefault(id)>0;
    protected static void takeItems(Player p,int count,int[] ids){foreach(int id in ids)takeItems(p,id,count);}
    protected static T getRandomEntry<T>(IList<T> entries)=>entries.Count==0?default!:entries[getRandom(entries.Count)];
    protected static bool hasAllItems(Player p,params int[] ids)=>hasQuestItems(p,ids);
    protected static long getQuestItemsCount(Player p,params int[] ids)=>ids.Sum(id=>getQuestItemsCount(p,id));
    protected static bool hasItem(Player p,ItemHolder item,bool checkCount=true)=>
        getQuestItemsCount(p,item.Id)>=(checkCount?item.Count:1);
    protected static bool hasAllItems(Player p,bool checkCount,params ItemHolder[] items)=>
        items.Length>0&&items.All(i=>hasItem(p,i,checkCount));
    protected static bool takeItem(Player p,ItemHolder item)=>takeAllItems(p,item);
    protected static bool takeAllItems(Player p,params ItemHolder[] items)
    {
        var totals=items.GroupBy(i=>i.Id).Select(g=>new ItemHolder(g.Key,g.Sum(i=>i.Count))).ToArray();
        if(!hasAllItems(p,true,totals))return false;
        foreach(var i in totals)takeItems(p,i.Id,i.Count);
        return true;
    }
    protected string getHtm(Player p,string page)
    {
        if(!System.Text.RegularExpressions.Regex.IsMatch(page,@"^[a-zA-Z0-9_.-]+\.html?$"))return "";
        var path=Path.Combine(AppContext.BaseDirectory,"Data","dialog",Name,page);
        return File.Exists(path)?File.ReadAllText(path):"";
    }
    protected static void takeItems(Player p,int count,int first,int second,params int[] rest)
    {
        takeItems(p,first,count);takeItems(p,second,count);takeItems(p,count,rest);
    }
    protected const int ADENA_ID=57;
    protected void addStartNpc(params int[] ids)=>Starts.UnionWith(ids);
    /// <summary>NPCs this dialog answers for as soon as they are clicked, instead of their own page.</summary>
    protected void addGreetingId(params int[] ids){Starts.UnionWith(ids);Greets.UnionWith(ids);}
    internal readonly HashSet<int> Greets=[];
    protected void addTalkId(List<int> ids)=>Talk.UnionWith(ids);
    protected void addTalkId(params int[] ids)=>Talk.UnionWith(ids);
    protected void addKillId(params int[] ids)=>Kills.UnionWith(ids);
    protected void registerQuestItems(params int[] ids)=>Items.UnionWith(ids);
    public QuestState? getQuestState(Player p,bool create)
    {
        if(create)p.P.Stages.TryAdd(Id,0);
        if(!p.P.Stages.ContainsKey(Id))return null;
        if(!p.States.TryGetValue(Id,out var state))p.States[Id]=state=new(this,p);
        return state;
    }
    protected Player? getRandomPartyMember(Player p,int condition)=>getRandomPartyMemberState(p,condition,1,new(0))?.getPlayer();
    protected Player? getRandomPartyMember(Player p,string key,string value)
    {
        var q=getQuestState(p,false);
        return q!=null && q.isSet(key) && q.get(key).equalsIgnoreCase(value)?p:null;
    }
    protected static void rewardItems(Player p,ItemHolder item)=>rewardItems(p,item.Id,item.Count);
    protected static bool giveItemRandomly(Player p,int id,long count,long limit,double chance,bool sound)=>giveItemRandomly(p,new(0),id,count,limit,chance,sound);
    protected static void giveItems(Player p,int id,long count)=>p.P.Grant(id,HighFiveWorld.QuestRates.Given(id,count));
    protected static void giveItems(Player p,ItemHolder item)=>giveItems(p,item.Id,item.Count);
    protected static void rewardItems(Player p,int id,long count)=>p.P.Grant(id,HighFiveWorld.QuestRates.Reward(id,count));
    protected static void giveAdena(Player p,long count,bool rates){if(rates)rewardItems(p,57,count);else giveItems(p,57,count);}
    protected static void takeItems(Player p,int id,long count)=>p.P.Grant(id,count<0?-getQuestItemsCount(p,id):-count);
    protected static long getQuestItemsCount(Player p,int id)=>p.P.Bag.GetValueOrDefault(id);
    protected static bool hasItem(Player p,int id)=>getQuestItemsCount(p,id)>0;
    protected static bool hasQuestItems(Player p,params int[] ids)=>ids.All(x=>getQuestItemsCount(p,x)>0);
    protected static bool hasAtLeastOneQuestItem(Player p,params int[] ids)=>ids.Any(x=>getQuestItemsCount(p,x)>0);
    protected static void addExpAndSp(Player p,long xp,int sp)
    {
        var seen=HighFiveWorld.GameWorld.Current?.Of(p);
        if(seen!=null)(xp,sp)=HighFiveWorld.QuestRates.Privileged(seen,xp,sp);
        xp=(long)(xp*HighFiveWorld.RatesConfig.RATE_QUEST_REWARD_XP);sp=(int)(sp*HighFiveWorld.RatesConfig.RATE_QUEST_REWARD_SP);
        if(seen!=null){seen.Learn(xp,sp);HighFiveWorld.CafePoints.Hunted(seen,xp);}
        else {p.P.Xp+=xp;p.P.Sp+=sp;}
    }
    protected static int getRandom(int n)=>Random.Shared.Next(n);
    protected static int getRandom(int min,int max)=>Random.Shared.Next(min,max+1);
    protected static bool getRandomBoolean()=>getRandom(2)==0;
    protected static bool giveItemRandomly(Player p,Npc npc,int id,long count,long limit,double chance,bool sound=true)
    {
        long had=getQuestItemsCount(p,id);
        if(limit>0&&had>=limit)return true;
        count=(long)(count*HighFiveWorld.RatesConfig.QUEST_ITEM_DROP_AMOUNT_MULTIPLIER);
        if(npc.Body?.Champion==true){var more=HighFiveWorld.Champions.Quest(id);chance*=more.Chance;count=(long)(count*more.Amount);}
        if(count<=0||Random.Shared.NextDouble()>chance)return false;
        if(limit>0)count=Math.Min(count,limit-had);
        p.P.Grant(id,count);
        bool full=limit>0&&had+count==limit;
        if(sound)p.Sounds.Add(full?"ITEMSOUND_QUEST_MIDDLE":"ITEMSOUND_QUEST_ITEMGET");
        // Without a limit every piece counts as success.
        return full||limit<=0;
    }
    protected static string getNoQuestMsg(Player p)=> "Not available.";
    protected static string getAlreadyCompletedMsg(Player p)=> "Already completed.";
    public virtual string? onTalk(Npc npc,Player player)=>null;
    public virtual string? onEvent(string evt,Npc npc,Player player)=>null;
    public virtual void onKill(Npc npc,Player killer,bool isSummon){}
}

internal enum Race {HUMAN,ELF,DARK_ELF,ORC,DWARF,KAMAEL}
internal enum PlayerClass {
FIGHTER=0,
WARRIOR=1,
GLADIATOR=2,
WARLORD=3,
KNIGHT=4,
PALADIN=5,
DARK_AVENGER=6,
ROGUE=7,
TREASURE_HUNTER=8,
HAWKEYE=9,
MAGE=10,
WIZARD=11,
SORCERER=12,
NECROMANCER=13,
WARLOCK=14,
CLERIC=15,
BISHOP=16,
PROPHET=17,
ELVEN_FIGHTER=18,
ELVEN_KNIGHT=19,
TEMPLE_KNIGHT=20,
SWORDSINGER=21,
ELVEN_SCOUT=22,
PLAINS_WALKER=23,
SILVER_RANGER=24,
ELVEN_MAGE=25,
ELVEN_WIZARD=26,
SPELLSINGER=27,
ELEMENTAL_SUMMONER=28,
ORACLE=29,
ELDER=30,
DARK_FIGHTER=31,
PALUS_KNIGHT=32,
SHILLIEN_KNIGHT=33,
BLADEDANCER=34,
ASSASSIN=35,
ABYSS_WALKER=36,
PHANTOM_RANGER=37,
DARK_MAGE=38,
DARK_WIZARD=39,
SPELLHOWLER=40,
PHANTOM_SUMMONER=41,
SHILLIEN_ORACLE=42,
SHILLIEN_ELDER=43,
ORC_FIGHTER=44,
ORC_RAIDER=45,
DESTROYER=46,
ORC_MONK=47,
TYRANT=48,
ORC_MAGE=49,
ORC_SHAMAN=50,
OVERLORD=51,
WARCRYER=52,
DWARVEN_FIGHTER=53,
SCAVENGER=54,
BOUNTY_HUNTER=55,
ARTISAN=56,
WARSMITH=57,
DUELIST=88,
DREADNOUGHT=89,
PHOENIX_KNIGHT=90,
HELL_KNIGHT=91,
SAGITTARIUS=92,
ADVENTURER=93,
ARCHMAGE=94,
SOULTAKER=95,
ARCANA_LORD=96,
CARDINAL=97,
HIEROPHANT=98,
EVA_TEMPLAR=99,
SWORD_MUSE=100,
WIND_RIDER=101,
MOONLIGHT_SENTINEL=102,
MYSTIC_MUSE=103,
ELEMENTAL_MASTER=104,
EVA_SAINT=105,
SHILLIEN_TEMPLAR=106,
SPECTRAL_DANCER=107,
GHOST_HUNTER=108,
GHOST_SENTINEL=109,
STORM_SCREAMER=110,
SPECTRAL_MASTER=111,
SHILLIEN_SAINT=112,
TITAN=113,
GRAND_KHAVATARI=114,
DOMINATOR=115,
DOOMCRYER=116,
FORTUNE_SEEKER=117,
MAESTRO=118,
MALE_SOLDIER=123,
FEMALE_SOLDIER=124,
TROOPER=125,
WARDER=126,
BERSERKER=127,
MALE_SOULBREAKER=128,
FEMALE_SOULBREAKER=129,
ARBALESTER=130,
DOOMBRINGER=131,
MALE_SOUL_HOUND=132,
FEMALE_SOUL_HOUND=133,
TRICKSTER=134,
INSPECTOR=135,
JUDICATOR=136
}

internal enum ItemProcessType { QUEST, REWARD, FEE, DESTROY, BUY, SELL, PICKUP, REFUND, LOOT, TRANSFER, COMPENSATE }

internal static class Inventory
{
    public const int ADENA_ID=57, ANCIENT_ADENA_ID=5575;
}
internal static class LocationUtil
{
    public static double calculateDistance(Npc n,SpawnPoint h,bool z,bool squared){double d=Distance(n.getLocation(),h.getLocation(),z);return squared?d*d:d;}
    internal static double Distance(Location a,Location b,bool z)
        =>double.Hypot(double.Hypot((double)a.X-b.X,(double)a.Y-b.Y),z?(double)a.Z-b.Z:0);
    public static bool checkIfInRange(int range,Npc n,Player p,bool z)=>Distance(n.getLocation(),p.Position,z)<=range;
    public static bool checkIfInRange(int range,Player p,Npc n,bool z)=>checkIfInRange(range,n,p,z);
    public static bool checkIfInRange(int range,Player a,Player b,bool z)=>Distance(a.Position,b.Position,z)<=range;
}
