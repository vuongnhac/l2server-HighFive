using System.Xml.Linq;
/// <summary>Template data the shared world needs beyond what the per-session field uses.</summary>
internal sealed partial class Species
{
    public double MagicPower,HpRegen,MpRegen,Critical;
    double BareHp;
    /// <summary>Attack speed against the one the template has before attributes (Java getAttackSpeedMultiplier).</summary>
    internal double AttackHaste(double speed)=>1.1*speed*HighFiveQuests.GearData.Bonus("DEX",Dex)/Math.Max(1,Speed);
    public int CastSpeed,CorpseTime,MinSkillChance,MaxSkillChance;
    public string AiType="BALANCED",Title="",Race="";
    public bool Attackable,Targetable,CanMove,CanBeSown,Undying,Talkable,RandomWalk,ShowName,Flying;
    public (int Id,int Level)[] SkillRows=[];
    internal int[] SuicideOrPrimary=[];
    internal XElement? RawParameters;
    public int Str,Int,Dex,Wit,Con,Men;
    internal int Attribute(string name)=>name switch{"STR"=>Str,"DEX"=>Dex,"CON"=>Con,"INT"=>Int,"WIT"=>Wit,"MEN"=>Men,_=>0};
    /// <summary>Beast shots one blow or spell takes.</summary>
    public int Soulshots=1,Spiritshots=1;
    /// <summary>Resistance to fire, water, wind, earth, holy and dark, and the attribute of the creature's own blows, -1 for none.</summary>
    internal readonly int[] Resistances=new int[6];
    internal int Element=-1,ElementPower;
    static readonly string[] elements=["fire","water","wind","earth","holy","dark"];
    HighFiveQuests.WeaponType attackType;
    public HighFiveQuests.WeaponType getBaseAttackType()=>attackType;
    static readonly HighFiveWorld.Table<Dictionary<int,HashSet<int>>> lessons=new(()=>XElement.Load(HighFiveWorld.DataFile.At("SkillLearn.xml")).Elements("npc")
        .ToDictionary(n=>(int)n.Attribute("id")!,n=>n.Elements("classId").Select(c=>int.Parse(c.Value)).ToHashSet()));
    /// <summary>Whether this trainer serves the class. Third professions learn from their second.</summary>
    public bool canTeach(HighFiveQuests.PlayerClass job)
    {
        if(!lessons.Value.TryGetValue(Id,out var classes))return false;
        return classes.Contains(HighFiveWorld.PlayerClasses.level(job)==3?(int)HighFiveWorld.PlayerClasses.getParent(job)!:(int)job);
    }
    internal IEnumerable<int> Pupils=>lessons.Value.GetValueOrDefault(Id)??[];
    HighFiveWorld.StatSet? parameterSet;
    /// <summary>Shared template parameters. Spawns copy them before changing anything.</summary>
    public HighFiveWorld.StatSet getParameters()=>parameterSet??=HighFiveWorld.StatSet.Parse(RawParameters);
    public int getId()=>Id;
    public int getLevel()=>Level;
    public string getName()=>Name;
    public double getCollisionRadius()=>Radius;
    public double getCollisionHeight()=>Height;
    /// <summary>What makes it pass for a player, null for every other creature.</summary>
    internal HighFiveWorld.Guise? Look;
    void Extend(XElement x)
    {
        if(x.Element("fakePlayer") is {} guise)Look=new(x,guise);
        static double V(XElement? row,string key,double def)=>(double?)row?.Attribute(key)??def;
        var stats=x.Element("stats");var vitals=stats?.Element("vitals");
        Str=(int)V(stats,"str",40);Int=(int)V(stats,"int",21);Dex=(int)V(stats,"dex",30);
        Wit=(int)V(stats,"wit",20);Con=(int)V(stats,"con",43);Men=(int)V(stats,"men",20);
        BareHp=V(vitals,"hp",40);HpRegen=V(vitals,"hpRegen",1.5);MpRegen=V(vitals,"mpRegen",.9);
        attackType=Enum.TryParse((string?)stats?.Element("attack")?.Attribute("type"),out HighFiveQuests.WeaponType w)?w:HighFiveQuests.WeaponType.FIST;
        Soulshots=(int)V(x.Element("shots"),"soul",1);Spiritshots=(int)V(x.Element("shots"),"spirit",1);
        MagicPower=V(stats?.Element("attack"),"magical",5);CastSpeed=333;
        var attribute=stats?.Element("attribute");
        for(int e=0;e<6;e++)Resistances[e]=(int)V(attribute?.Element("defence"),elements[e],0);
        Element=Array.IndexOf(elements,((string?)attribute?.Element("attack")?.Attribute("type"))?.ToLowerInvariant());ElementPower=Element<0?0:(int)V(attribute?.Element("attack"),"value",0);
        var status=x.Element("status");
        bool Flag(string key,bool def)=>(bool?)status?.Attribute(key)??def;
        Undying=Flag("undying",!Hostile);Attackable=Flag("attackable",true);Targetable=Flag("targetable",true);
        CanMove=Flag("canMove",true);CanBeSown=Flag("canBeSown",false);Talkable=Flag("talkable",true);RandomWalk=Flag("randomWalk",true);ShowName=Flag("showName",true);Flying=Flag("flying",false);
        Title=(string?)x.Attribute("title")??"";Race=(string?)x.Element("race")??"";
        CorpseTime=(int?)x.Element("corpseTime")??HighFiveWorld.NpcConfig.DEFAULT_CORPSE_TIME;
        SkillRows=x.Element("skillList")?.Elements("skill").Select(s=>((int)s.Attribute("id")!,(int?)s.Attribute("level")??1)).ToArray()??[];
        var ai=x.Element("ai");
        AiType=(string?)ai?.Attribute("type")??"BALANCED";
        var chance=ai?.Element("skill");
        MinSkillChance=(int)V(chance,"minChance",7);MaxSkillChance=(int)V(chance,"maxChance",15);
        Critical=V(stats?.Element("attack"),"critical",4);
        // The written values are bare ones: attributes and level multiply them, as the Java stat finalizers do for every creature.
        double grown=(Level+89)/100.0,wits=HighFiveQuests.GearData.Bonus("INT",Int)*grown;
        Hp=Math.Max(1,(int)(BareHp*HighFiveQuests.GearData.Bonus("CON",Con)));MaxMp=(int)(V(vitals,"mp",0)*HighFiveQuests.GearData.Bonus("MEN",Men));
        Power*=HighFiveQuests.GearData.Bonus("STR",Str)*grown;MagicPower*=wits*wits;
        Defense*=grown;MagicDefense*=HighFiveQuests.GearData.Bonus("MEN",Men)*grown;
        Speed=(int)(Speed*HighFiveQuests.GearData.Bonus("DEX",Dex));
        // Copied so the source document can be collected.
        if(x.Element("parameters") is {HasElements:true} p)RawParameters=new XElement(p);
    }
}
