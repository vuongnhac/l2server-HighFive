using System.Xml.Linq;
using static Wire;

internal record Loot(int Id,int Min,int Max,double Probability);
internal record DropGroup(double Chance,Loot[] Options,bool Loose=false);
internal sealed partial class Species
{
    public HighFiveQuests.StatSet Parameters;
    public int Id,Display,Level,Hp,Run,Walk,Range,Aggro,AggroRange,Xp,Sp,Speed;
    public string Name,Kind;
    public string[] Clans;
    internal HighFiveWorld.Set<string> getClans()=>[..Clans];
    internal bool isClan(IEnumerable<string> any)=>any.Any(c=>Clans.Contains(c));
    public int Help,MaxMp;
    public int DeathRate;
    public Dictionary<string,(int Id,int Count)[]> Packs;
    public IEnumerable<(int Id,int Count)> Pack(Random rng)
    {
        string[] keys=Id switch {
            22693=>[rng.Next(100)<70?"Privates1":"Privates2"],
            22694=>["Privates1",rng.Next(2)==0?"Privates2":"Privates3"],
            22697 or 22678 or 22679=>[rng.Next(2)==0?"Privates1":"Privates2"],
            >=21652 and <=21657=>[],
            _=>["Privates"]
        };
        return keys.SelectMany(k=>Packs.GetValueOrDefault(k)??[]);
    }
    public double Power,Defense,Radius,Height,MagicDefense;
    public DropGroup[] Drops;
    /// <summary>What a spoiled corpse may hold, each with a chance of its own.</summary>
    public Loot[] Spoils;
    /// <summary>Size once a skill has made it grow, 0 when it cannot.</summary>
    public double GrownRadius,GrownHeight;
    public bool Hostile=>Kind is "Monster" or "RaidBoss" or "GrandBoss" or "RiftInvader" or "FestivalMonster" or "Chest" or "Minion" or "DungeonMonster" or "EventMonster";
    /// <summary>The same creature playing another part.</summary>
    internal Species As(string kind){var other=(Species)MemberwiseClone();other.Kind=kind;return other;}
    public Species(XElement x)
    {
        static double V(XElement? row,string key,double def)=>(double?)row?.Attribute(key)??def;
        Id=(int)x.Attribute("id")!;
        Parameters=new(x.Element("parameters"));
        Display=(int?)x.Attribute("displayId")??Id;
        Name=(string?)x.Attribute("name")??$"NPC {Id}";
        Kind=(string?)x.Attribute("type")??"Folk";
        Level=(int)V(x,"level",1);
        var stats=x.Element("stats");
        var attack=stats?.Element("attack");
        var speed=stats?.Element("speed");
        var ai=x.Element("ai");
        Clans=ai?.Element("clanList")?.Elements("clan").Select(c=>c.Value).ToArray()??[];
        Help=(int)V(ai,"clanHelpRange",0);
        MaxMp=(int)V(stats?.Element("vitals"),"mp",0);
        var parameters=x.Element("parameters");
        DeathRate=(int)V(parameters?.Elements("param").FirstOrDefault(p=>(string?)p.Attribute("name")=="SummonPrivateRate"),"value",0);
        Packs=parameters?.Elements("minions").GroupBy(e=>(string)e.Attribute("name")!)
            .ToDictionary(g=>g.Key,g=>g.SelectMany(e=>e.Elements("npc")).Select(e=>((int)e.Attribute("id")!,(int?)e.Attribute("count")??1)).ToArray())??new();
        Hp=Math.Max(1,(int)Math.Round(V(stats?.Element("vitals"),"hp",40)));
        Run=(int)V(speed?.Element("run"),"ground",100);
        Walk=(int)V(speed?.Element("walk"),"ground",30);
        Speed=(int)V(attack,"attackSpeed",300);
        Power=V(attack,"physical",8);
        Range=(int)V(attack,"range",40);
        Defense=V(stats?.Element("defence"),"physical",44);
        MagicDefense=V(stats?.Element("defence"),"magical",30);
        AggroRange=(int)V(ai,"aggroRange",0);
        Aggro=(string?)ai?.Attribute("isAggressive")=="false"?0:AggroRange;
        Xp=(int)V(x.Element("acquire"),"exp",0);
        Sp=(int)V(x.Element("acquire"),"sp",0);
        Radius=V(x.Element("collision")?.Element("radius"),"normal",10);
        Height=V(x.Element("collision")?.Element("height"),"normal",20);
        Loot Read(XElement e)=>new((int)e.Attribute("id")!,(int)V(e,"min",1),(int)V(e,"max",1),V(e,"chance",100));
        Drops=x.Element("dropLists")?.Element("drop")?.Elements().Where(e=>e.Name=="group"||e.Name=="item")
            .Select(e=>e.Name=="group"?new DropGroup(V(e,"chance",100),e.Elements("item").Select(Read).ToArray()):
                new DropGroup(100,[Read(e)],true)).ToArray()??[];
        Spoils=x.Element("dropLists")?.Element("spoil")?.Descendants("item").Select(Read).ToArray()??[];
        GrownRadius=V(x.Element("collision")?.Element("radius"),"grown",0);GrownHeight=V(x.Element("collision")?.Element("height"),"grown",0);
        Extend(x);
    }
}
internal record Spawn(int Id,Species Type,int X,int Y,int Z,int Heading,int Delay,int Leader=0,HighFiveQuests.StatSet? Parameters=null,bool? Night=null);
internal static class Zone
{
    public static Dictionary<int,Species> Types {get;private set;}=new();
    /// <summary>One more kind while the server runs. Whoever goes through the kinds meanwhile keeps the old list.</summary>
    internal static void Add(Species made)=>Types=new(Types){[made.Id]=made};
    internal static readonly Dictionary<(int,int),List<Spawn>> Cells=new();
    public static int Count,Skipped,GroupCount,MinionCount;
    static readonly Dictionary<int,int> totals=[];
    internal static Spawn? FindSpawn(int id)=>Cells.Values.SelectMany(c=>c).FirstOrDefault(s=>s.Type.Id==id);
    public static int SpawnCount(int id)
    {
        lock(totals)
        {
            if(totals.Count==0)foreach(var unit in Cells.Values.SelectMany(x=>x))totals[unit.Type.Id]=totals.GetValueOrDefault(unit.Type.Id)+1;
            return totals.GetValueOrDefault(id);
        }
    }
    /// <summary>The datapack row behind each static spawn; minions share the row of their leader.</summary>
    static readonly Dictionary<int,XElement> Rows=[];
    /// <summary>Static spawns that belong to the shared world when it runs scripts for these species.</summary>
    internal static HashSet<int> Shared(IReadOnlySet<int> species)=>Rows.Where(r=>HighFiveWorld.SpawnData.Owns(species,r.Value)).Select(r=>r.Key).ToHashSet();
    static IEnumerable<(XElement Area,XElement Entry,XElement Source)> Active(XElement[] areas,Random rng)
    {
        foreach(var area in areas)
            foreach(var n in area.Elements("npc"))yield return (area,n,n);
        foreach(var area in areas)
        foreach(var group in area.Elements("group").Where(e=>(bool?)e.Attribute("spawnByDefault")!=false||HighFiveQuests.DayNightSpawns.Phase((string?)e.Attribute("name"))!=null))
        {
            var entries=group.Elements("npc").ToArray();
            if(entries.Length==0)continue;
            GroupCount++;
            if((string?)group.Attribute("selection")=="random")
            {
                var chosen=entries[rng.Next(entries.Length)];
                yield return (area,chosen,chosen);
                continue;
            }
            int limit=(int?)group.Attribute("maximumNpc")??0;
            if(limit<1)limit=int.MaxValue;
            foreach(var e in entries)
            {
                int n=Math.Min(limit,(int?)e.Attribute("count")??1);
                if(n<1)break;
                var copy=new XElement(e);
                copy.SetAttributeValue("count",n);
                yield return (area,copy,e);
                limit-=n;
            }
        }
    }
    static Zone()
    {
        var random=new Random(273);
        IEnumerable<XElement> Load(string folder,string tag,bool custom=false)=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data",folder),"*.xml",SearchOption.AllDirectories)
            .Where(f=>(f.Contains("/custom/")||f.Contains("\\custom\\"))==custom).OrderBy(f=>f,StringComparer.Ordinal)
            .SelectMany(f=>XElement.Load(f).Elements(tag));
        foreach(var e in Load("npcs","npc"))
        {
            var species=new Species(e);Types[species.Id]=species;
        }
        // The kinds of the custom folder (the wedding manager among them) stand nowhere by themselves.
        foreach(var e in Load("npcs","npc",true)){var species=new Species(e);Types.TryAdd(species.Id,species);}
        var areas=Load("spawns","spawn").Where(e=>(string?)e.Attribute("name")!="FakePlayers"&&(bool?)e.Attribute("spawnByDefault")!=false).ToArray();
        var aux=new Random(2106);
        foreach(var (area,n,source) in Active(areas,aux))
        {
            if(!Types.TryGetValue((int)n.Attribute("id")!,out var type)){Skipped++;Console.Error.WriteLine($"Skipped {area.Attribute("name")} {n}");continue;}
            var param=n.Element("parameters")??area.Element("parameters");
            var phase=HighFiveQuests.DayNightSpawns.Phase((string?)n.Parent?.Attribute("name"));
            var spawnData=param==null?null:new HighFiveQuests.StatSet(param);
            var polygons=area.Descendants("territory").ToArray();
            var points=n.Elements("location").ToArray();
            int count=(int?)n.Attribute("count")??1;
            string delay=(string?)n.Attribute("respawnTime")??"60sec";
            int seconds=int.TryParse(new string(delay.TakeWhile(char.IsDigit).ToArray()),out int sec)?sec:60;
            if(delay.EndsWith("min"))seconds*=60;
            if(delay.EndsWith("hour"))seconds*=3600;
            for(int i=0;i<count;i++)
            {
                var loc=points.Length>0?points[i%points.Length]:n;
                int x,y,z;
                if(loc.Attribute("x")!=null)
                {
                    x=(int)loc.Attribute("x")!;y=(int)loc.Attribute("y")!;z=HighFiveWorld.Ground.Height(type,x,y,(int)loc.Attribute("z")!);
                }
                else if(polygons.Length>0)
                {
                    var poly=polygons[i%polygons.Length];
                    var a=poly.Elements("node").Select(p=>(X:(int)p.Attribute("x")!,Y:(int)p.Attribute("y")!)).ToArray();
                    if(a.Length<3){Skipped++;Console.Error.WriteLine($"Skipped {area.Attribute("name")} {n}");continue;}
                    z=((int)poly.Attribute("minZ")!+(int)poly.Attribute("maxZ")!)/2;
                    bool inside=false;
                    x=y=0;
                    for(int tries=0;tries<100&&!inside;tries++)
                    {
                        x=random.Next(a.Min(p=>p.X),a.Max(p=>p.X)+1);
                        y=random.Next(a.Min(p=>p.Y),a.Max(p=>p.Y)+1);
                        for(int u=0,v=a.Length-1;u<a.Length;v=u++)
                            if((a[u].Y>y)!=(a[v].Y>y)&&x<(double)(a[v].X-a[u].X)*(y-a[u].Y)/(a[v].Y-a[u].Y)+a[u].X)inside=!inside;
                    }
                    if(!inside){Skipped++;Console.Error.WriteLine($"Skipped {area.Attribute("name")} {n}");continue;}
                    var ground=HighFiveWorld.Ground.Of(HighFiveWorld.Ground.Key((int)poly.Attribute("minZ")!,(int)poly.Attribute("maxZ")!,a));
                    if(ground.Length>0){(x,y,z)=ground[(int)((Count+1)*7919L%ground.Length)];z=HighFiveWorld.Ground.On(z,type.Height);}
                }
                else {Skipped++;Console.Error.WriteLine($"Skipped {area.Attribute("name")} {n}");continue;}
                if(AiRules.Points.TryGetValue(type.Id,out var options)&&options.Length>0)
                {
                    var q=options[aux.Next(options.Length)];
                    if(double.Hypot(q.X-x,q.Y-y)>200)(x,y,z)=q;
                }
                var key=(x>>11,y>>11);
                if(!Cells.TryGetValue(key,out var cell))Cells[key]=cell=[];
                cell.Add(new(0x20000000+(++Count),type,x,y,z,(int?)loc.Attribute("heading")??0,Math.Max(1,seconds)*1000,0,spawnData,phase));
                int leader=cell[^1].Id;Rows[leader]=source;
                foreach(var (id,quota) in type.Pack(aux))
                {
                    if(!Types.TryGetValue(id,out var subordinate))continue;
                    for(int k=0;k<quota;k++)
                    {
                        int mx=x+aux.Next(-55,56),my=y+aux.Next(-55,56);
                        var block=(mx>>11,my>>11);
                        if(!Cells.TryGetValue(block,out var other))Cells[block]=other=[];
                        other.Add(new(0x20000000+(++Count),subordinate,mx,my,z+(int)Math.Round(subordinate.Height-type.Height),0,Math.Max(1,seconds)*1000,leader,spawnData,phase));
                        Rows[0x20000000+Count]=source;MinionCount++;
                    }
                }
            }
        }
    }
    public static IEnumerable<Spawn> Near(Hero h,bool? isNight=null)
    {
        bool night=isNight??HighFiveQuests.GameClock.Night(DateTime.Now);
        for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)
            if(Cells.TryGetValue(((h.X>>11)+i,(h.Y>>11)+j),out var cell))
                foreach(var m in cell)
                    if(HighFiveQuests.DayNightSpawns.Visible(m.Night,night)&&Math.Abs((long)m.Z-h.Z)<600&&double.Hypot((double)m.X-h.X,(double)m.Y-h.Y)<1800)yield return m;
    }
}
internal sealed class Mob(Spawn home)
{
    public Spawn Home=home; public bool NoRespawn;
    public Species T=home.Type;
    public int Roars=0,Mp=home.Type.MaxMp;
    public bool Running,Champion;
    internal readonly HighFiveQuests.AuraList Auras=new();
    public bool Invulnerable;
    public int PainLevel;
    public bool Undying,ShowSummon;
    public bool Lethalable=true,RandomWalking=true,RandomAnimation=true,DetectSilent;
    public double Overhit {get;set;}
    /// <summary>What the character and its companion have done to it, which decides whom it fights.</summary>
    public long OwnHarm,CompanionHarm;
    /// <summary>What others have done to it.</summary>
    internal readonly Dictionary<HighFiveWorld.Creature,long> Strangers=[];
    public int KillDelay {get;set;}
    public bool CoreDisabled,Rooted,CanReturn=true;
    public long ReflectUntil;
    public bool EscortTarget;public int RightHand;
    public int KillingWeapon,Spoiler,EnhanceLevel;
    /// <summary>What the spoiled corpse still holds, and whether a chest was opened rather than broken.</summary>
    internal (int Id,long Count)[]? Sweep;
    internal bool Unlocked;
    public long EnhanceUntil,AcumenUntil,HasteUntil;
    public int SwingDelay(long now)=>Math.Clamp((now<HasteUntil?333333:500000)/Math.Max(1,T.Speed)*100/(100+(now<EnhanceUntil?(EnhanceLevel==2?40:15):0)),400,3000);
    public long RageUntil=0,UltimateUntil=0;
    public double AttackPower(long now)=>T.Power*(now<EnhanceUntil&&EnhanceLevel==1?1.12:1)*(now<UltimateUntil?1.83:1)*(now<RageUntil?1.1+.05*Roars:1);
    public void Transform(Species species)
    {
        ReflectUntil=0;Rooted=CoreDisabled=false;CanReturn=true;Overhit=0;Sweep=null;Unlocked=false;KillingWeapon=Spoiler=EnhanceLevel=0;AcumenUntil=EnhanceUntil=HasteUntil=0;T=species;Hp=T.Hp;Mp=T.MaxMp;Roars=0;RageUntil=0;UltimateUntil=0;
        Next=0;Move=0;
    }
    public int Id=>Home.Id;
    public bool Temporary=>Id>=0x30000000;
    public int X=home.X,Y=home.Y,Z=home.Z,Hp=home.Type.Id==18119?0:home.Type.Hp;
    public bool Aggro;
    public long Next,Respawn,Move;
    public double Distance(Hero h)=>double.Hypot((double)X-h.X,(double)Y-h.Y);
    public string Title="";
    public byte[] Info()=>Packet(12,Id,T.Display+1000000,T.Hostile||EscortTarget?1:0,X,Y,Z,Home.Heading,0,333,T.Speed,T.Run,T.Walk,
        new int[6],1d,T.AttackHaste(T.Speed),T.Radius,T.Height,RightHand,0,0,true,Running||Aggro,Aggro,Hp<=0,ShowSummon,-1,"",-1,Title,new int[8],
        false,false,T.Radius,T.Height,new int[4],true,true,0,0);
}
