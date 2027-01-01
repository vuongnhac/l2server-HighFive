using System.Xml.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using static Wire;

internal record Hero(int Id,string Name,int Sex,int Job,int Hair,int Color,int Face,int X,int Y,int Z,byte[]? Mapping=null)
{
    [System.Text.Json.Serialization.JsonIgnore] public int Profession=>Progress.Profession??Job;
    public HighFiveQuests.Progress Progress {get;init;}=new();
    /// <summary>The main class, whichever subclass is at work.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal int BaseClass=>Progress.BaseClass(Job);
    /// <summary>Template of the main class: race and body.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal Template Body=>Realm.Root(BaseClass);
    /// <summary>Template of the class at work: attributes, life and speeds.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal Template Frame=>Realm.Root(Profession);
    [System.Text.Json.Serialization.JsonIgnore] public int Level=>Progress.Level;
    /// <summary>Unix seconds at which a deleted character is gone for good, 0 otherwise.</summary>
    public long DeleteAt {get;init;}
    /// <summary>Seconds left until then.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal int Doomed=>DeleteAt==0?0:(int)Math.Max(1,DeleteAt-DateTimeOffset.UtcNow.ToUnixTimeSeconds());
    [System.Text.Json.Serialization.JsonIgnore] public double Ratio
    {
        get
        {
            long start=Realm.Data.ExpForLevel(Level);
            return Math.Clamp((Progress.Xp-start)/(double)(Realm.Data.ExpForLevel(Level+1)-start),0,1);
        }
    }
}
internal record Account(byte[] Salt,byte[] Hash,List<Hero> Heroes);
internal record Ticket(int Login1,int Login2,int Play1,int Play2,DateTime Expires);

internal sealed class Realm
{
    internal readonly HighFiveQuests.SevenSigns Signs=new();
    internal readonly HighFiveQuests.SeedOfInfinity Seed;
    internal readonly HighFiveQuests.ScriptGlobals Globals;
    internal readonly HighFiveQuests.ClanRegistry Clans=new();
    /// <summary>The world every connected character shares. The server opens it once it starts listening.</summary>
    internal HighFiveWorld.GameWorld? World {get;private set;}
    readonly string file;
    readonly Dictionary<string,Account> users;
    readonly Dictionary<string,Ticket> tickets=new();
    readonly HashSet<string> playing=new();
    internal readonly object gate=new();
    internal static readonly PlayerData Data=new(PlayerData.Folder);
    public static readonly Dictionary<int,Template> Jobs=Directory.GetFiles(
        Path.Combine(PlayerData.Folder,"StartingClass"),"*.xml")
        .Select(x=>new Template(XElement.Load(x),Path.GetFileName(x))).OrderBy(x=>x.Job).ToDictionary(x=>x.Job);

    /// <summary>
    /// The starting template a class descends from. Attributes and speeds follow the class at work, race and body the main
    /// class (Java setClassTemplate and getBaseTemplate), whatever the character was created as.
    /// </summary>
    internal static Template Root(int job)
    {
        for(HighFiveQuests.PlayerClass? c=(HighFiveQuests.PlayerClass)job;c is {} at;c=HighFiveWorld.PlayerClasses.getParent(at))if(Jobs.TryGetValue((int)at,out var t))return t;
        return Jobs[0];
    }

    public Realm(string path)
    {
        Directory.CreateDirectory(path);
        file=Path.Combine(path,"accounts.json");
        Seed=File.Exists(file+".seed")?JsonSerializer.Deserialize<HighFiveQuests.SeedOfInfinity>(File.ReadAllBytes(file+".seed"))!:new();
        Globals=File.Exists(file+".globals")?JsonSerializer.Deserialize<HighFiveQuests.ScriptGlobals>(File.ReadAllBytes(file+".globals"))!:new();
        users=File.Exists(file) ? JsonSerializer.Deserialize<Dictionary<string,Account>>(File.ReadAllBytes(file))! : new();
        var island=Globals.Island(users.Values.SelectMany(a=>a.Heroes).Select(h=>h.Progress.Hellbound));
        foreach(var h in users.Values.SelectMany(a=>a.Heroes))h.Progress.Hellbound=island;
        foreach(var h in users.Values.SelectMany(a=>a.Heroes))Signs.Register(h.Id,h.Progress);
        // Characters made before the day was kept count from the first start that keeps it.
        foreach(var h in users.Values.SelectMany(a=>a.Heroes)){h.Progress.Outfit(h.Job);if(h.Progress.BornAt==0)h.Progress.BornAt=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();if(h.Progress is {LeftAt:0,Vitality:0})h.Progress.Vitality=FirstVitality;}
        Clans.Load(users.Values.SelectMany(a=>a.Heroes));
        Clans.ScheduleBattle(Globals,DateTime.Now);
    }
    /// <summary>Restores what the last run left behind and brings the shared scripts and NPCs to life.</summary>
    internal HighFiveWorld.GameWorld OpenWorld(Func<Type,bool>? only=null)
    {
        lock(gate)
        {
            if(World!=null)return World;
            string path=file+".world";
            var saved=File.Exists(path)?JsonSerializer.Deserialize<HighFiveWorld.WorldSave>(File.ReadAllBytes(path)):null;
            World=new(Environment.TickCount64,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),saved,this);
            World.Start(only);
            return World;
        }
    }
    /// <summary>Writes characters together with bosses, castles, manor and the other shared state.</summary>
    internal void SaveWorld()
    {
        lock(gate)
        {
            if(World==null)return;
            string path=file+".world";
            File.WriteAllBytes(path+".tmp",JsonSerializer.SerializeToUtf8Bytes(World.Save));
            File.Move(path+".tmp",path,true);
            Save();
        }
    }
    static byte[] Hash(string pw,byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(pw,salt,600000,HashAlgorithmName.SHA256,32);
    /// <summary>Writes characters down after one of them changed while nobody played it.</summary>
    internal void Keep(){lock(gate)Save();}
    void Save()
    {
        string temp=file+".tmp";
        File.WriteAllBytes(temp,JsonSerializer.SerializeToUtf8Bytes(users));
        File.Move(temp,file,true);
        File.WriteAllBytes(temp+".seed",JsonSerializer.SerializeToUtf8Bytes(Seed));
        File.Move(temp+".seed",file+".seed",true);
        File.WriteAllBytes(temp+".globals",JsonSerializer.SerializeToUtf8Bytes(Globals));
        File.Move(temp+".globals",file+".globals",true);
    }
    public bool Add(string name,string password)
    {
        name=name.ToLowerInvariant();
        if(!Regex.IsMatch(name,@"\A[a-z0-9_]{3,14}\z") || !Regex.IsMatch(password,@"\A[!-~]{8,16}\z")) return false;
        var salt=RandomNumberGenerator.GetBytes(16);
        var account=new Account(salt,Hash(password,salt),[]);
        lock(gate)
        {
            if(!users.TryAdd(name,account)) return false;
            Save();
            return true;
        }
    }
    /// <summary>Gives an account a new password and keeps its characters. Returns the copy made of the old file, or null when nothing changed.</summary>
    internal string? ChangePassword(string name,string password)
    {
        name=name.ToLowerInvariant();
        if(!Regex.IsMatch(password,@"\A[!-~]{8,16}\z"))return null;
        var salt=RandomNumberGenerator.GetBytes(16);
        var hash=Hash(password,salt);
        lock(gate)
        {
            if(!users.TryGetValue(name,out var account))return null;
            string backup=$"{file}.{DateTime.Now:yyyyMMdd-HHmmss-fff}.bak";
            File.Copy(file,backup);
            users[name]=account with{Salt=salt,Hash=hash};
            Save();
            return backup;
        }
    }
    public bool Verify(string user,string pw)
    {
        Account? account;
        lock(gate) account=users.GetValueOrDefault(user);
        var hash=Hash(pw,account?.Salt??new byte[16]);
        return account!=null && CryptographicOperations.FixedTimeEquals(hash,account.Hash);
    }
    /// <summary>Every character of every account.</summary>
    internal IEnumerable<Hero> Everyone=>users.Values.SelectMany(a=>a.Heroes);
    internal IEnumerable<Hero> AccountOf(int id)=>users.Values.FirstOrDefault(a=>a.Heroes.Exists(h=>h.Id==id))?.Heroes??[];
    internal string? NameOfAccount(int id)=>users.FirstOrDefault(a=>a.Value.Heroes.Exists(h=>h.Id==id)).Key;
    internal bool HasAccount(string name)=>users.ContainsKey(name.ToLowerInvariant());
    /// <summary>Gives a character a rank among the staff while nobody plays it.</summary>
    internal bool Promote(string hero,int level)
    {
        lock(gate)
        {
            if(HighFiveWorld.Access.Known(level)==null||Everyone.FirstOrDefault(h=>h.Name.Equals(hero,StringComparison.OrdinalIgnoreCase)) is not {} one)return false;
            one.Progress.AccessLevel=level;Save();return true;
        }
    }
    /// <summary>Moves a character that is out of the world. False when there is none of that name.</summary>
    internal bool Move(string hero,int x,int y,int z)=>Change(hero,h=>h with{X=x,Y=y,Z=z});
    /// <summary>Brings a character that cannot enter the world any more to safety: a known place, nothing worn, an empty key bar.</summary>
    internal bool Repair(string hero)=>Change(hero,h=>
    {
        foreach(var i in h.Progress.Bag.Wearing.ToArray())h.Progress.Bag.Strip(i.Slot);
        h.Progress.Bar=[];return h with{X=-84318,Y=244579,Z=-3730};
    });
    bool Change(string hero,Func<Hero,Hero> change)
    {
        lock(gate)
        {
            foreach(var account in users.Values)
            {
                int at=account.Heroes.FindIndex(h=>h.Name.Equals(hero,StringComparison.OrdinalIgnoreCase));
                if(at<0)continue;
                account.Heroes[at]=change(account.Heroes[at]);Save();return true;
            }
            return false;
        }
    }
    public Hero[] Heroes(string name) {lock(gate) return users[name].Heroes.ToArray();}
    static int DELETE_DAYS=>HighFiveWorld.PlayerConfig.DELETE_DAYS;
    /// <summary>Asks for a character to be deleted. Returns -1 when that is allowed, otherwise the reason against it.</summary>
    internal int Doom(string user,int slot)
    {
        lock(gate)
        {
            var list=users[user].Heroes;
            if((uint)slot>=list.Count)return 1;
            var h=list[slot];
            if(h.Progress.ClanId!=0)return h.Progress.Founded!=null?3:2;
            list[slot]=h with {DeleteAt=DateTimeOffset.UtcNow.AddDays(DELETE_DAYS).ToUnixTimeSeconds()};
            Save();return -1;
        }
    }
    internal bool Spare(string user,int slot)
    {
        lock(gate)
        {
            var list=users[user].Heroes;
            if((uint)slot>=list.Count||list[slot].DeleteAt==0)return false;
            list[slot]=list[slot] with {DeleteAt=0};Save();return true;
        }
    }
    /// <summary>Removes the characters whose time has run out.</summary>
    internal void Bury(string user)
    {
        lock(gate)
        {
            long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if(users[user].Heroes.RemoveAll(h=>h.DeleteAt!=0&&h.DeleteAt<=now)>0)Save();
        }
    }
    public bool Issue(string user,Ticket ticket)
    {
        lock(gate)
        {
            if(playing.Contains(user)) return false;
            tickets[user]=ticket;
            return true;
        }
    }
    public bool Claim(string user,int p2,int p1,int l1,int l2)
    {
        lock(gate)
        {
            if(!tickets.TryGetValue(user,out var t) || DateTime.UtcNow>=t.Expires ||
                (t.Play2,t.Play1,t.Login1,t.Login2)!=(p2,p1,l1,l2) || !playing.Add(user)) return false;
            tickets.Remove(user);
            return true;
        }
    }
    public void Release(string name){lock(gate) playing.Remove(name);}
    public int Create(string user,BinaryReader r)
    {
        var name=r.Text(16);
        int race=r.ReadInt32(),sex=r.ReadInt32(),job=r.ReadInt32();
        for(int i=0;i<6;i++)r.ReadInt32();
        int hair=r.ReadInt32(),color=r.ReadInt32(),face=r.ReadInt32();
        if(!Nameable(name)||Forbidden(name))return 4;
        if(!Jobs.TryGetValue(job,out var t)||race!=t.Race||sex is <0 or >1||
            (job>=123 && job-123!=sex)||hair<0||hair>(sex==0?4:6)||color is <0 or >3||face is <0 or >2)return 0;
        if(!HighFiveWorld.AllowedPlayerRacesConfig.Allows(race))return 0;
        lock(gate)
        {
            var list=users[user].Heroes;
            if(HighFiveWorld.ServerConfig.MAX_CHARACTERS_NUMBER_PER_ACCOUNT is not 0 and var most&&list.Count>=most)return 1;
            var all=users.Values.SelectMany(x=>x.Heroes).ToArray();
            if(all.Any(x=>x.Name.Equals(name,StringComparison.OrdinalIgnoreCase))||HighFiveWorld.Fakes.Named(name)!=null)return 2;
            var id=checked(all.Select(x=>x.Id).DefaultIfEmpty(0x10000000).Max()+100);
            var spawn=t.Static.Element("creationPoints")!.Elements().First();
            var made=new Hero(id,name,sex,job,hair,color,face,(int)spawn.Attribute("x")!,
                (int)spawn.Attribute("y")!,(int)spawn.Attribute("z")!);
            if(HighFiveWorld.StartingLocationConfig.CUSTOM_STARTING_LOC)made=made with{X=HighFiveWorld.StartingLocationConfig.CUSTOM_STARTING_LOC_X,Y=HighFiveWorld.StartingLocationConfig.CUSTOM_STARTING_LOC_Y,Z=HighFiveWorld.StartingLocationConfig.CUSTOM_STARTING_LOC_Z};
            else if(HighFiveWorld.Factions.On&&HighFiveWorld.FactionSystemConfig.FACTION_STARTING_LOCATION is {} square)made=made with{X=square.getX(),Y=square.getY(),Z=square.getZ()};
            if(HighFiveWorld.StartingTitleConfig.ENABLE_CUSTOM_STARTING_TITLE)made.Progress.Title=HighFiveWorld.StartingTitleConfig.CUSTOM_STARTING_TITLE;
            made.Progress.Vitality=FirstVitality;
            made.Progress.BornAt=made.Progress.LeftAt=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();made.Progress.Outfit(job);list.Add(made);
            if(HighFiveWorld.PlayerConfig.STARTING_ADENA>0)made.Progress.Grant(57,HighFiveWorld.PlayerConfig.STARTING_ADENA);
            if(HighFiveWorld.PlayerConfig.STARTING_LEVEL>1)made.Progress.Xp=Data.ExpForLevel(HighFiveWorld.PlayerConfig.STARTING_LEVEL);
            if(HighFiveWorld.PlayerConfig.STARTING_SP>0)made.Progress.Sp=HighFiveWorld.PlayerConfig.STARTING_SP;
            Save();
            return -1;
        }
    }
    /// <summary>New characters start with it, and so do those saved before vitality was counted.</summary>
    static int FirstVitality=>HighFiveWorld.PlayerConfig.ENABLE_VITALITY?Math.Clamp(HighFiveWorld.PlayerConfig.STARTING_VITALITY_POINTS,1,20000):0;
    /// <summary>Whether a name has one of the pieces in it that the configuration forbids.</summary>
    static bool Forbidden(string name)=>HighFiveWorld.PlayerConfig.FORBIDDEN_NAMES.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Any(f=>name.Contains(f,StringComparison.OrdinalIgnoreCase));
    /// <summary>Whether a character may be called so.</summary>
    internal static bool Nameable(string name)=>Regex.IsMatch(name,@"\A[A-Za-z][A-Za-z0-9]{1,15}\z");
    /// <summary>The highest rank among the characters of an account.</summary>
    internal int RankOf(string name){lock(gate)return users[name].Heroes.Select(h=>h.Progress.AccessLevel).DefaultIfEmpty().Max();}
    internal int Playing{get{lock(gate)return playing.Count;}}
    public void SavePosition(string name,Hero hero)
    {
        lock(gate)
        {
            var list=users[name].Heroes;
            list[list.FindIndex(x=>x.Id==hero.Id)]=hero;
            Save();
        }
    }
}

/// <summary>Life, mana, combat points and what recovers of them, by profession and level: a changed profession has a table of its own.</summary>
internal static class Vitals
{
    static readonly string[] names=["hp","mp","cp","hpRegen","mpRegen","cpRegen"];
    static readonly Lazy<Dictionary<int,double[][]>> all=new(()=>File.ReadLines(Path.Combine(PlayerData.Folder,"vitals.tsv")).Select(l=>l.Split('\t'))
        .GroupBy(v=>int.Parse(v[0])).ToDictionary(g=>g.Key,g=>g.OrderBy(v=>int.Parse(v[1])).Select(v=>v[2..].Select(n=>double.Parse(n,System.Globalization.CultureInfo.InvariantCulture)).ToArray()).ToArray()));
    internal static bool Known(int profession)=>all.Value.ContainsKey(profession);
    internal static double Of(int profession,string name,int level)
    {
        var levels=all.Value[profession];
        return levels[Math.Clamp(level-1,0,levels.Length-1)][Array.IndexOf(names,name)];
    }
}
internal sealed class Template(XElement root,string filename)
{
    public readonly int PowerStrikeCost=(int?)XElement.Load(Path.Combine(PlayerData.Folder,"Skills",filename)).Descendants("skill").FirstOrDefault(s=>(int?)s.Attribute("skillId")==3&&(int?)s.Attribute("skillLevel")==1)?.Attribute("levelUpSp")??0;
    public readonly (int Id,int Level)[] Skills = XElement.Load(Path.Combine(PlayerData.Folder,
        "Skills",filename))
        .Descendants("skill").Where(x=>(int)x.Attribute("getLevel")! == 1 && (bool?)x.Attribute("autoGet")==true)
        .Select(x=>((int)x.Attribute("skillId")!,(int)x.Attribute("skillLevel")!)).ToArray();
    public int Job => (int)root.Element("classId")!;
    public int Race => Job switch { <18=>0,<31=>1,<44=>2,<53=>3,53=>4,_=>5 };
    public XElement Static => root.Element("staticData")!;
    public int Stat(string key) => (int)Static.Element("base"+key)!;
    public int[] Stats => [Stat("STR"),Stat("DEX"),Stat("CON"),Stat("INT"),Stat("WIT"),Stat("MEN")];
    /// <summary>A row of the level table with its fractions, such as recovery.</summary>
    public double Rate(string name,int level)
    {
        var levels=root.Element("lvlUpgainData")!.Elements().ToArray();
        return (double?)levels[Math.Clamp(level-1,0,levels.Length-1)].Element(name)??0;
    }
    public int Pool(string name,int level=1)
    {
        var levels=root.Element("lvlUpgainData")!.Elements().ToArray();
        return (int)(double)levels[Math.Clamp(level-1,0,levels.Length-1)].Element(name)!;
    }
}
