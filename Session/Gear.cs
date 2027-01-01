using System.Globalization;
using System.Xml.Linq;
using HighFiveWorld;
namespace HighFiveQuests;

/// <summary>Armor sets, enchant bonuses and attribute bonuses (stats/*.xml).</summary>
internal static class GearData
{
    internal sealed record Set(int Chest,HashSet<int> Legs,HashSet<int> Head,HashSet<int> Gloves,HashSet<int> Feet,HashSet<int> Shield,HighFiveWorld.SkillHolder[] Skills,HighFiveWorld.SkillHolder[] ShieldSkills,HighFiveWorld.SkillHolder[] Enchant6,Dictionary<string,int> Stats)
    {
        internal IEnumerable<(int Slot,HashSet<int> Fits)> Parts=>[(Doll.LEGS,Legs),(Doll.HEAD,Head),(Doll.GLOVES,Gloves),(Doll.FEET,Feet)];
        internal bool Complete(Bag b)=>Parts.All(p=>p.Fits.Count==0||p.Fits.Contains(b.Worn(p.Slot)?.Id??0));
        internal bool AllSix(Bag b)=>b.Worn(Doll.CHEST)?.Enchant>=6&&Parts.All(p=>p.Fits.Count==0||b.Worn(p.Slot)?.Enchant>=6);
    }
    static string At(params string[] path)=>Path.Combine([AppContext.BaseDirectory,"Data",..path]);
    static readonly HighFiveWorld.Table<Dictionary<int,Set>> sets=new(()=>
    {
        var all=new Dictionary<int,Set>();
        foreach(var f in Directory.GetFiles(At("armorsets"),"*.xml").Order())
        foreach(var e in XElement.Load(f).Elements("set"))
        {
            HashSet<int> Ids(string n)=>e.Elements(n).Select(x=>(int)x.Attribute("id")!).ToHashSet();
            HighFiveWorld.SkillHolder[] Skills(string n)=>e.Elements(n).Select(x=>new HighFiveWorld.SkillHolder((int)x.Attribute("id")!,(int?)x.Attribute("level")??1)).ToArray();
            int chest=(int)e.Element("chest")!.Attribute("id")!;
            all[chest]=new(chest,Ids("legs"),Ids("head"),Ids("gloves"),Ids("feet"),Ids("shield"),Skills("skill"),Skills("shield_skill"),Skills("enchant6skill"),
                new[]{"str","dex","con","int","wit","men"}.ToDictionary(n=>n.ToUpperInvariant(),n=>(int?)e.Element(n)?.Attribute("val")??0));
        }
        return all;
    });
    internal static Set? SetWith(int chest)=>sets.Value.GetValueOrDefault(chest);
    internal static Set? SetOf(Bag b)=>b.Worn(Doll.CHEST) is {} chest?sets.Value.GetValueOrDefault(chest.Id):null;
    static readonly HighFiveWorld.Table<Dictionary<string,double[]>> bonus=new(()=>XElement.Load(At("statBonus.xml")).Elements().ToDictionary(e=>e.Name.LocalName,
        e=>e.Elements("stat").OrderBy(s=>(int)s.Attribute("value")!).Select(s=>(double)s.Attribute("bonus")!).ToArray()));
    /// <summary>What a point value of STR, DEX, CON, INT, WIT or MEN multiplies by.</summary>
    internal static double Bonus(string attribute,double points){var row=bonus.Value[attribute];return row[Math.Clamp((int)points,0,row.Length-1)];}
    static readonly HighFiveWorld.Table<Dictionary<string,int[]>> hp=new(()=>XElement.Load(At("enchantHPBonus.xml")).Elements("enchantHP").ToDictionary(e=>(string)e.Attribute("grade")!,e=>e.Elements("bonus").Select(b=>int.Parse(b.Value.Trim())).ToArray()));
    internal static int EnchantHp(ItemStack i)
    {
        if(i.Enchant<=0||i.T is not {} t||!hp.Value.TryGetValue(t.BaseGrade,out var row)||row.Length==0)return 0;
        int b=row[Math.Min(i.Enchant,row.Length)-1];return t.getBodyPart()==Part.FULL_ARMOR?(int)(b*1.5):b;
    }
    /// <summary>Effects and skills an augmentation or an enchanted special item adds.</summary>
    internal sealed record Option(EffectDef[] Effects,HighFiveWorld.SkillHolder[] Skills,(HighFiveWorld.SkillHolder Skill,double Chance,string When)[] Triggers);
    static readonly HighFiveWorld.Table<Dictionary<int,Option>> options=new(()=>
    {
        var all=new Dictionary<int,Option>();
        foreach(var f in Directory.GetFiles(At("augmentation","options"),"*.xml"))
        foreach(var e in XElement.Load(f).Elements("option"))
            all[(int)e.Attribute("id")!]=new(
                e.Elements("effects").Elements("effect").Select(x=>new EffectDef((string)x.Attribute("name")!,x.Elements().ToDictionary(v=>v.Name.LocalName,v=>v.Value.Trim()))).ToArray(),
                e.Elements().Where(x=>x.Name.LocalName is "active_skill" or "passive_skill").Select(x=>new HighFiveWorld.SkillHolder((int)x.Attribute("id")!,(int?)x.Attribute("level")??1)).ToArray(),
                e.Elements().Where(x=>x.Name.LocalName is "attack_skill" or "critical_skill" or "magic_skill").Select(x=>(new HighFiveWorld.SkillHolder((int)x.Attribute("id")!,(int?)x.Attribute("level")??1),(double?)x.Attribute("chance")??0,x.Name.LocalName)).ToArray());
        return all;
    });
    static readonly HighFiveWorld.Table<Dictionary<(int,int),int[]>> enchantOptions=new(()=>XElement.Load(At("EnchantItemOptions.xml")).Elements("item").SelectMany(i=>i.Elements("options").Select(o=>
        (Key:((int)i.Attribute("id")!,(int)o.Attribute("level")!),Ids:new[]{(int?)o.Attribute("option1")??0,(int?)o.Attribute("option2")??0,(int?)o.Attribute("option3")??0}))).ToDictionary(x=>x.Key,x=>x.Ids));
    internal static int[] EnchantOptions(ItemStack i)=>enchantOptions.Value.GetValueOrDefault((i.Id,i.Enchant))??[0,0,0];
    internal static Option? OptionOf(int id)=>options.Value.GetValueOrDefault(id);
    /// <summary>Whether an option brings a skill and not only values.</summary>
    internal static bool HasSkill(int id)=>OptionOf(id) is {} o&&(o.Skills.Length>0||o.Triggers.Length>0);
    internal static IEnumerable<Option> OptionsOf(ItemStack i)
    {
        foreach(int id in i.Augment==0?[]:new[]{i.Augment&0xFFFF,(i.Augment>>16)&0xFFFF})if(OptionOf(id) is {} o)yield return o;
        foreach(int id in EnchantOptions(i))if(id!=0&&OptionOf(id) is {} o)yield return o;
    }
}
/// <summary>What the worn equipment does to a character, as the Java stat finalizers compute it.</summary>
internal sealed class GearSheet(Progress p,Template body,Func<string,double,double>? modify=null)
{
    static readonly string[] attributes=["STR","DEX","CON","INT","WIT","MEN"];
    static readonly string[] Resist=["fireRes","waterRes","windRes","earthRes","holyRes","darkRes"];
    /// <summary>Points gained for wearing accessories and clothes of too high a grade.</summary>
    internal static int Expertise(int level)=>level switch{<20=>0,<40=>1,<52=>2,<61=>3,<76=>4,<80=>5,<84=>6,_=>7};
    Bag Bag=>p.Bag;
    int Level=>p.Level;
    /// <summary>The form at work. Its base values come before those of weapon and class (Java IStatFunction).</summary>
    readonly HighFiveWorld.Transform? shape=p.Shape;
    HighFiveWorld.FormTemplate? Form=>shape?.Of(p.Female);
    double LevelMod=>(shape?.isStance()==false?Form?.LevelMod(Level):null)??(Level+89)/100.0;
    internal double Final(string stat,double value)=>modify==null?value:modify(stat,value);
    internal bool Usable(ItemStack i)=>i.T?.GradeLevel<=Expertise(Level);
    /// <summary>One of the six attributes with symbols and armor set, before skills.</summary>
    internal double Points(string stat)
    {
        int i=Array.IndexOf(attributes,stat);
        double v=Trade.Stats(p,body.Stats)[i];
        if(GearData.SetOf(Bag) is {} set&&set.Complete(Bag))v+=set.Stats[stat];
        return Math.Clamp(v,1,99);
    }
    double Bonus(string stat)=>GearData.Bonus(stat,Final(stat,Points(stat)));
    ItemStack? Weapon=>Bag.Worn(Doll.RHAND) is {T:{} t} w&&t.isWeapon()?w:null;
    double FromWeapon(string stat,double bare)=>Form?.Own(stat,Level) is >0 and var own?own:shape is {UsesWeapon:false}?bare:Weapon?.T!.Stat(stat,bare)??bare;
    double FromAll(string stat)=>Bag.Wearing.Sum(i=>i.T?.Stat(stat,0)??0);
    double Enchanted(string stat)
    {
        double sum=0;
        foreach(var i in Bag.Wearing)
        {
            if(i.Enchant<=0||i.T is not {} t)continue;
            int most=HighFiveWorld.OlympiadConfig.OLYMPIAD_ENCHANT_LIMIT,plus=p.InStadium&&most>=0?Math.Min(most,i.Enchant):i.Enchant;
            int low=Math.Min(3,plus),steps=low+2*(plus-low),high=low+3*(plus-low);
            if(t.isArmor()){if(stat==(t.GearType=="SHIELD"?"sDef":t.getType2()==2?"mDef":"pDef"))sum+=high;continue;}
            if(!t.isWeapon())continue;
            string g=t.BaseGrade;bool two=t.getBodyPart()==Part.LR_HAND&&t.GearType!="POLE";
            if(stat=="mAtk")sum+=steps*(g=="S"?4:g is "A" or "B" or "C"?3:2);
            if(stat=="pAtk")
            {
                // The weakest grades do not tell one-handed from two-handed, but do tell bows apart.
                int each=(g,t.GearType) switch
                {
                    ("S","BOW") when two=>10,("S","CROSSBOW") when two=>7,("S",_)=>two?6:5,("A","BOW") when two=>8,("A","CROSSBOW") when two=>6,("A",_)=>two?5:4,
                    ("B" or "C","BOW") when two=>6,("B" or "C","CROSSBOW") when two=>5,("B" or "C",_)=>two?4:3,(_,"BOW")=>4,(_,"CROSSBOW")=>3,_=>2
                };
                sum+=steps*each;
            }
        }
        return sum;
    }
    double Bare(string group,string slot)=>(double?)body.Static.Element(group)?.Element(slot)??0;
    bool Empty(int slot)=>Bag.Worn(slot)==null;
    double Defence()
    {
        double v=0;bool whole=Bag.Worn(Doll.CHEST)?.T?.getBodyPart()==Part.FULL_ARMOR;
        foreach(var (slot,name) in new[]{(Doll.CHEST,"chest"),(Doll.LEGS,"legs"),(Doll.HEAD,"head"),(Doll.FEET,"feet"),(Doll.GLOVES,"gloves"),(Doll.UNDER,"underwear"),(Doll.CLOAK,"cloak")})
            if(Empty(slot)&&!(slot==Doll.LEGS&&whole))v+=Bare("basePDef",name);
        return (v+FromAll("pDef")+Enchanted("pDef"))*LevelMod;
    }
    double Resistance()
    {
        double v=0;
        foreach(var (slot,name) in new[]{(Doll.LFINGER,"lfinger"),(Doll.RFINGER,"rfinger"),(Doll.LEAR,"lear"),(Doll.REAR,"rear"),(Doll.NECK,"neck")})if(Empty(slot))v+=Bare("baseMDef",name);
        return (v+FromAll("mDef")+Enchanted("mDef"))*Bonus("MEN")*LevelMod;
    }
    double Agility(double extra)=>Math.Sqrt(Final("DEX",Points("DEX")))*6+Level+extra;
    /// <summary>A stat with equipment, before skills and buffs.</summary>
    internal double Value(string stat)
    {
        switch(stat)
        {
            case "STR" or "DEX" or "CON" or "INT" or "WIT" or "MEN":return Points(stat);
            case "maxHp":return Vitals.Of(p.Profession??body.Job,"hp",Level)*Bonus("CON");
            case "maxCp":return HighFiveWorld.PlayerConfig.DISABLE_CP?0:Vitals.Of(p.Profession??body.Job,"cp",Level)*Bonus("CON");
            case "maxMp":return (Vitals.Of(p.Profession??body.Job,"mp",Level)+FromAll("maxMp"))*Bonus("MEN");
            case "pAtk":return (FromWeapon(stat,body.Stat("PAtk"))+Enchanted(stat))*Bonus("STR")*LevelMod;
            case "mAtk":return (FromWeapon(stat,body.Stat("MAtk"))+Enchanted(stat))*Math.Pow(Bonus("INT")*LevelMod,2);
            case "pAtkSpd":return FromWeapon(stat,body.Stat("PAtkSpd"))*Bonus("DEX");
            case "mAtkSpd":return 333*Bonus("WIT");
            case "pDef":return Defence();
            case "mDef":return Resistance();
            case "critRate":return FromWeapon(stat,body.Stat("CritRate"))*Bonus("DEX")*10;
            case "mCritRate":return Weapon==null?1:Bonus("WIT")*10;
            case "accCombat":return FromAll(stat)+Agility((Level>77?Level-76:0)+(Level>69?Level-69:0));
            case "rEvas":return FromAll(stat)+Agility(Level>=70?(Level-69)*(Level>=78?1.2:1):0);
            case "sDef":return FromAll(stat)+Enchanted(stat);
            case "rShld":return FromAll(stat);
            case "pAtkRange":return FromWeapon(stat,40);
            case "runSpd" or "walkSpd":return BarePace(stat)*(p.Mounted==null?Bonus("DEX"):1);
            case "weightLimit":return 69000*Bonus("CON")*HighFiveWorld.PlayerConfig.ALT_WEIGHT_LIMIT;
        }
        int at=Array.IndexOf(Resist,stat);
        if(at>=0)return FromAll(stat)+Bag.Wearing.Where(i=>i.T?.isArmor()==true).Sum(i=>i.Guard?[at]??0);
        return 0;
    }
    internal double MaxHpFlat()=>Bag.Wearing.Where(i=>i.T?.isArmor()==true&&i.T.getBodyPart() is Part.CHEST or Part.FEET or Part.GLOVES or Part.HEAD or Part.LEGS or Part.BACK or Part.FULL_ARMOR or Part.UNDERWEAR or Part.L_HAND or Part.BELT).Sum(GearData.EnchantHp);
    /// <summary>Speed on foot or in the saddle as the template has it, before attributes, skills and buffs.</summary>
    internal double BarePace(string stat)
        =>shape?.isStance()==false&&Form is {} form?form.Number(stat=="runSpd"?"run":"walk"):p.Mounted is {} ride?stat=="runSpd"?ride.Run:ride.Walk:(double)body.Static.Element("baseMoveSpd")!.Element(stat=="runSpd"?"run":"walk")!;
    /// <summary>
    /// How many times faster than its template the character moves and strikes. The client takes the bare speeds and these
    /// two (Java getMovementSpeedMultiplier and getAttackSpeedMultiplier), and plays its animations faster by them.
    /// </summary>
    internal (double Move,double Attack) Haste(double pace,double attackSpeed)
        =>(BarePace("runSpd") is >0 and var bare?pace/bare:1,1.1*attackSpeed/Math.Max(1,body.Stat("PAtkSpd")));
    /// <summary>The stat a player sees and fights with.</summary>
    internal double Total(string stat)
    {
        double v=Final(stat,Value(stat));
        if(stat is "runSpd" or "walkSpd")v+=HighFiveWorld.PlayerConfig.RUN_SPD_BOOST;
        return stat=="maxHp"?Math.Max(1,v+MaxHpFlat()):HighFiveWorld.StatCaps.Of(stat,v,true,HighFiveWorld.Access.Staff(p.AccessLevel));
    }
    /// <summary>Attack attribute of the weapon, -1 for none.</summary>
    internal (int Element,int Power) Attack=>Weapon is {Element:>=0} w?(w.Element,w.Power):(-1,0);

    // Skills that come with what is worn
    /// <summary>Skill ids of the penalties for equipment above one's grade.</summary>
    const int WEAPON_PENALTY=6209,ARMOR_PENALTY=6213,OVERWEIGHT=4270;
    const int DEATH_PENALTY=5076;
    const int ZARICHE=3603,AKAMANAH=3629;
    internal static IEnumerable<HighFiveWorld.SkillHolder> Skills(Progress p)
    {
        foreach(var s in p.Offices)yield return s;
        if(p.Noble)foreach(var s in HighFiveWorld.SkillTreeData.Noble)yield return s;
        if(p.HeroStatus&&p.ClassIndex==0)foreach(var s in HighFiveWorld.SkillTreeData.Hero)yield return s;
        var worn=p.Bag.Wearing.ToArray();int skill=Expertise(p.Level)+p.GradeBonus;
        foreach(var i in worn)
        {
            if(i.T is not {} t)continue;
            foreach(var s in t.Skills)yield return s;
            if(i.Enchant>=4&&t.Enchant4 is {} four)yield return four;
            if(t.GradeLevel<=skill)foreach(var o in GearData.OptionsOf(i))foreach(var s in o.Skills)yield return s;
        }
        if(GearData.SetOf(p.Bag) is {} set&&set.Complete(p.Bag))
        {
            foreach(var s in set.Skills)yield return s;
            if(p.Bag.Worn(Doll.LHAND) is {} shield&&set.Shield.Contains(shield.Id))foreach(var s in set.ShieldSkills)yield return s;
            if(set.AllSix(p.Bag))foreach(var s in set.Enchant6)yield return s;
        }
        int Over(bool weapon)=>!HighFiveWorld.PlayerConfig.EXPERTISE_PENALTY?0:Math.Clamp(worn.Where(i=>i.T is {} t&&(weapon?t.isWeapon():t.isArmor())).Select(i=>i.T!.GradeLevel).DefaultIfEmpty(0).Max()-skill,0,4);
        if(Over(true) is >0 and var w)yield return new(WEAPON_PENALTY,w);
        if(Over(false) is >0 and var a)yield return new(ARMOR_PENALTY,a);
        if(Burden(p) is >0 and var b)yield return new(OVERWEIGHT,b);
        if(p.DeathPenaltyLevel>0)yield return new(DEATH_PENALTY,p.DeathPenaltyLevel);
        if(p.StrifeMark>0)yield return new(p.StrifeMark,1);
        if(p.CurseSkill>0)yield return new(p.Cursed==8190?ZARICHE:AKAMANAH,p.CurseSkill);
    }
    /// <summary>0-4: how much the load slows a character down.</summary>
    internal static int Burden(Progress p)
    {
        if(p.Diet||!p.Outfitted||p.Body is not {} body)return 0;
        long share=p.Bag.Weight*1000/Math.Max(1,(long)new GearSheet(p,body).Value("weightLimit"));
        return share switch{<500=>0,<666=>1,<800=>2,<1000=>3,_=>4};
    }
    /// <summary>Loose effects of augmentations and enchant options.</summary>
    internal static IEnumerable<EffectDef> Effects(Progress p)
    {
        int skill=Expertise(p.Level);
        return p.Bag.Wearing.Where(i=>(i.Augment!=0||i.Enchant>=0)&&i.T?.GradeLevel<=skill).SelectMany(GearData.OptionsOf).SelectMany(o=>o.Effects);
    }
    internal static int Talismans(Progress p)=>Skills(p).Sum(s=>SkillData.getInstance().getSkill(s.Id,s.Level)?.Effects.Where(e=>e.Name=="TalismanSlot").Sum(e=>e.Int("slots"))??0);
    internal static bool Cloak(Progress p)=>Skills(p).Any(s=>SkillData.getInstance().getSkill(s.Id,s.Level)?.Effects.Any(e=>e.Name=="EnableCloak")==true);
}
