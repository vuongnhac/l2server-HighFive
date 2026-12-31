using HighFiveQuests;
using System.Globalization;
using System.Text.Json.Serialization;
using System.Xml.Linq;
namespace HighFiveWorld;

/// <summary>What a pet of one level is made of.</summary>
internal sealed record PetLevel(int Level,long Xp,double OwnerShare,int MaxFed,int FightCost,int RestCost,int RideFightCost,int RideRestCost,double PAtk,double PDef,double MAtk,double MDef,double Hp,double Mp,double HpRegen,double MpRegen,
    int Soulshots,int Spiritshots,int RideWalk,int RideRun);
/// <summary>One kind of pet: the collar that calls it, what it eats and how it grows.</summary>
internal sealed class PetKind
{
    internal readonly int Npc,Collar,HungryLimit,Load;
    internal readonly bool FollowsOwnerLevel;
    internal readonly int[] Food;
    internal readonly SortedDictionary<int,PetLevel> Levels=[];
    internal readonly (int MinLevel,int Id,int Level)[] Skills;
    internal int MinLevel=>Levels.Keys.First();
    internal int MaxLevel=>Levels.Keys.Last();
    internal PetKind(XElement e)
    {
        Npc=(int)e.Attribute("id")!;Collar=(int)e.Attribute("itemId")!;
        string? Set(XElement of,string name)=>(string?)of.Elements("set").FirstOrDefault(s=>(string?)s.Attribute("name")==name)?.Attribute("val");
        Food=(Set(e,"food")??"").Split(';',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        HungryLimit=int.Parse(Set(e,"hungry_limit")??"1");Load=int.Parse(Set(e,"load")??"20000");FollowsOwnerLevel=Set(e,"sync_level")=="1";
        Skills=e.Element("skills")?.Elements("skill").Select(s=>((int)s.Attribute("minLevel")!,(int)s.Attribute("skillId")!,(int)s.Attribute("skillLevel")!)).ToArray()??[];
        foreach(var row in e.Element("stats")!.Elements("stat"))
        {
            var v=row.Elements("set").ToDictionary(s=>(string)s.Attribute("name")!);
            double N(string name)=>v.TryGetValue(name,out var s)?double.Parse((string)s.Attribute("val")!,CultureInfo.InvariantCulture):0;
            int I(string name)=>(int)N(name);
            var ride=v.GetValueOrDefault("speed_on_ride");int level=(int)row.Attribute("level")!;
            Levels[level]=new(level,(long)N("exp"),Math.Min(1,N("get_exp_type")/100),I("max_meal"),I("consume_meal_in_battle"),I("consume_meal_in_normal"),I("consume_meal_in_battle_on_ride"),I("consume_meal_in_normal_on_ride"),
                N("org_pattack"),N("org_pdefend"),N("org_mattack"),N("org_mdefend"),N("org_hp"),N("org_mp"),N("org_hp_regen"),N("org_mp_regen"),Math.Max(1,I("soulshot_count")),Math.Max(1,I("spiritshot_count")),
                (int?)ride?.Attribute("walk")??0,(int?)ride?.Attribute("run")??0);
        }
    }
    internal PetLevel At(int level)=>Levels.GetValueOrDefault(Math.Clamp(level,MinLevel,MaxLevel))??Levels.Last(l=>l.Key<=level).Value;
    /// <summary>Experience at which a level begins; past the last one it stays out of reach.</summary>
    internal long XpFor(int level)=>level>MaxLevel?Levels[MaxLevel].Xp:At(level).Xp;
    internal int LevelFor(long xp)=>Levels.Values.LastOrDefault(l=>l.Xp<=xp)?.Level??MinLevel;
    /// <summary>The level of a skill a pet of this kind has reached, 0 when it does not know it.</summary>
    internal int SkillLevel(int skill,int level)
    {
        int best=0;bool known=false;
        foreach(var s in Skills)
        {
            if(s.Id!=skill)continue;
            known=true;
            if(s.Level==0){best=PetBook.Grown(skill,level);break;}
            if(s.MinLevel<=level&&s.Level>best)best=s.Level;
        }
        return known&&best==0?1:best;
    }
}
internal static class PetBook
{
    static readonly Table<Dictionary<int,PetKind>> kinds=new(()=>Directory.GetFiles(DataFile.At("pets"),"*.xml").SelectMany(f=>XElement.Load(f).Elements("pet")).Select(e=>new PetKind(e)).ToDictionary(k=>k.Npc));
    static readonly Table<Dictionary<int,PetKind>> collars=new(()=>kinds.Value.Values.Where(k=>k.Collar>0).ToDictionary(k=>k.Collar));
    static readonly Table<ILookup<int,(int Id,int Level)>> servitors=new(()=>XElement.Load(DataFile.At("PetSkillData.xml")).Elements("skill").ToLookup(s=>(int)s.Attribute("npcId")!,s=>((int)s.Attribute("skillId")!,(int)s.Attribute("skillLevel")!)));
    internal static PetKind? Of(int npc)=>kinds.Value.GetValueOrDefault(npc);
    internal static PetKind? By(int collar)=>collars.Value.GetValueOrDefault(collar);
    internal static IEnumerable<PetKind> All=>kinds.Value.Values;
    static string Memory(int collar)=>"dragon/xp/"+collar;
    /// <summary>The first life of a pet. Pets raised before they had a record of their own keep what they learned.</summary>
    internal static PetRecord Born(Player owner,ItemStack collar,PetKind kind)
    {
        int level=Math.Clamp(Math.Max(Zone.Types[kind.Npc].Level,collar.Enchant),kind.MinLevel,kind.MaxLevel);long xp=kind.XpFor(level);
        if(kind.Npc==HighFiveQuests.Penitent.Pet)
        {
            level=Math.Clamp(owner.P.PenitentLevel>0?owner.P.PenitentLevel:owner.getLevel(),kind.MinLevel,kind.MaxLevel);xp=kind.XpFor(level)+owner.P.PenitentXp;level=kind.LevelFor(xp);
        }
        else if(long.TryParse(owner.P.Vars.GetValueOrDefault(Memory(collar.Id)),out long known)&&known>xp){xp=known;level=kind.LevelFor(xp);}
        return new(){Level=level,Xp=xp};
    }
    /// <summary>Quests about hatchlings and penitents ask how far the animal has come.</summary>
    internal static void Note(Player owner,ItemStack collar,PetRecord record)
    {
        if(HighFiveQuests.DragonPet.Supports(collar.Id))owner.P.Vars[Memory(collar.Id)]=record.Xp.ToString(CultureInfo.InvariantCulture);
        else if(collar.Id==HighFiveQuests.Penitent.Manacles){owner.P.PenitentLevel=record.Level;owner.P.PenitentXp=Math.Max(0,record.Xp-By(collar.Id)!.XpFor(record.Level));}
    }
    /// <summary>Skills without a level of their own grow with the creature that uses them.</summary>
    internal static int Grown(int skill,int level)
    {
        int at=level<70?Math.Max(1,level/10):7+(level-70)/5;
        return Math.Min(at,SkillData.getInstance().getMaxLevel(skill));
    }
    internal static int ServitorSkill(int npc,int level,int skill)
    {
        int best=0;
        foreach(var s in servitors.Value[npc])if(s.Id==skill){if(s.Level==0)return Grown(skill,level);best=Math.Max(best,s.Level);}
        return best;
    }
}
/// <summary>A buff that outlasts the creature it was on.</summary>
internal sealed record KeptBuff(int Id,int Rank,int Seconds);
/// <summary>The life of a pet. It stays with the collar, whoever carries that.</summary>
internal sealed class PetRecord
{
    public string? Name {get;set;}
    public int Level {get;set;}
    public long Xp {get;set;}
    public long Sp {get;set;}
    public double Hp {get;set;}
    public double Mp {get;set;}
    public int Fed {get;set;}
    /// <summary>Experience before the last death, which a resurrection gives back in part.</summary>
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long XpBeforeDeath {get;set;}
    public Bag Items {get;set;}=[];
    public List<KeptBuff> Buffs {get;set;}=[];
}
/// <summary>A servitor that was out when its master left the world.</summary>
internal sealed class ServitorRecord
{
    public int Skill {get;set;}
    public int Rank {get;set;}
    public double Hp {get;set;}
    public double Mp {get;set;}
    public int Left {get;set;}
    public List<KeptBuff> Buffs {get;set;}=[];
}
