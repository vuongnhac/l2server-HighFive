using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

internal record SkillHolder(int Id,int Level=1)
{
    public int getSkillId()=>Id;
    public int getSkillLevel()=>Level;
    public Skill getSkill()=>SkillData.getInstance().getSkill(Id,Level)??throw new InvalidDataException($"Missing skill {Id}-{Level}");
}
internal sealed class EffectDef(string name,Dictionary<string,string> values)
{
    public readonly string Name=name;
    public double Number(string key,double fallback=0)=>values.TryGetValue(key,out var v)&&double.TryParse(v,NumberStyles.Float,CultureInfo.InvariantCulture,out double n)?n:fallback;
    public int Int(string key,int fallback=0)=>(int)Number(key,fallback);
    public string Text(string key,string fallback="")=>values.GetValueOrDefault(key,fallback);
    public bool Is(string key,bool fallback=false)=>values.TryGetValue(key,out var v)?v.Equals("true",StringComparison.OrdinalIgnoreCase):fallback;
    /// <summary>A written list of names or numbers.</summary>
    public string[] List(string key)=>Text(key).Split(';',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
    public IEnumerable<KeyValuePair<string,string>> All=>values;
    /// <summary>What a box may hold: each set of items with its chance in percent.</summary>
    internal (double Chance,(int Id,long Count,int Low,int High)[] Items)[] Boxes {get;init;}=[];
}
/// <summary>One level of a skill as described in stats/skills.</summary>
internal sealed class Skill
{
    readonly int id,level,sub;
    readonly Dictionary<string,string> fields;
    /// <summary>What the skill does to whoever it hits.</summary>
    public readonly EffectDef[] Effects;
    /// <summary>What it does to its user once, however many it hits.</summary>
    internal EffectDef[] SelfEffects {get;init;}=[];
    /// <summary>What it does when the cast begins, and what when it wears off.</summary>
    internal EffectDef[] StartEffects {get;init;}=[];
    internal EffectDef[] EndEffects {get;init;}=[];
    /// <summary>Added for players and their companions against monsters, and against each other.</summary>
    internal EffectDef[] PveEffects {get;init;}=[];
    internal EffectDef[] PvpEffects {get;init;}=[];
    IEnumerable<EffectDef> Everything=>Effects.Concat(SelfEffects).Concat(StartEffects).Concat(EndEffects).Concat(PveEffects).Concat(PvpEffects);
    internal readonly string Operate,Target,Scope,AffectObject,AttributeType,Basic;
    internal readonly int AttributeValue,VisualMask,SpecialMask,EventMask;
    /// <summary>What has to be true before the skill can be used.</summary>
    internal EffectDef[] Conditions {get;init;}=[];
    /// <summary>What has to be true for a passive skill to count.</summary>
    internal EffectDef[] PassiveConditions {get;init;}=[];
    readonly AbnormalType abnormal;
    /// <summary>What a channelled skill does to its targets at every beat, as a skill of its own.</summary>
    internal Skill? Pulse;
    internal bool Channelled=>Operate.StartsWith('C');
    internal int ChannelSkill=>Int("channelingSkillId");
    /// <summary>Milliseconds between two beats and before the first. Without an interval there is one beat only.</summary>
    internal long Beat=>(long)Number("channelingTickInterval",2000)*1000;
    internal long FirstBeat=>(long)(Number("channelingStart")*1000);
    internal int BeatCost=>Int("mpPerChanneling",Int("mpConsume"));
    internal Skill(int id,int level,int sub,string name,Dictionary<string,string> fields,EffectDef[] effects)
    {
        this.id=id;this.level=level;this.sub=sub;this.fields=fields;Name=name;Effects=effects;
        Operate=Text("operateType","A1");Target=Text("targetType","SELF");Scope=Text("affectScope","SINGLE");AffectObject=Text("affectObject","ALL");
        AttributeType=Text("attributeType","NONE");AttributeValue=Int("attributeValue");Basic=Text("basicProperty","NONE");
        Enum.TryParse(Text("abnormalType","NONE"),out abnormal);
        foreach(string v in Text("abnormalVisualEffect","").Split(';',StringSplitOptions.RemoveEmptyEntries))
        {
            VisualMask|=AbnormalVisualEffect.Masks.GetValueOrDefault(v);SpecialMask|=AbnormalVisualEffect.Special.GetValueOrDefault(v);EventMask|=AbnormalVisualEffect.Event.GetValueOrDefault(v);
        }
    }
    public readonly string Name;
    /// <summary>The same skill with another time to cast it.</summary>
    internal Skill Lasting(int ms)=>new(id,level,sub,Name,new(fields){["hitTime"]=ms.ToString(CultureInfo.InvariantCulture)},Effects);
    string Text(string key,string fallback)=>fields.GetValueOrDefault(key,fallback);
    double Number(string key,double fallback=0)=>fields.TryGetValue(key,out var v)&&double.TryParse(v,NumberStyles.Float,CultureInfo.InvariantCulture,out double n)?n:fallback;
    int Int(string key,int fallback=0)=>(int)Number(key,fallback);
    bool Flag(string key)=>Text(key,"false").Equals("true",StringComparison.OrdinalIgnoreCase);
    /// <summary>Forbidden in the Grand Olympiad.</summary>
    internal bool Barred=>Flag("blockedInOlympiad");
    public int getId()=>id;
    public int getLevel()=>level;
    /// <summary>The enchantment: route * 100 + step, 0 without one.</summary>
    public int getSubLevel()=>sub;
    /// <summary>What the client and the saved character call the level.</summary>
    internal int Rank=>sub>0?sub:level;
    public string getName()=>Name;
    public double getPower()=>Number("power");
    public int getHitTime()=>Int("hitTime");
    public int getCoolTime()=>Int("coolTime");
    public int getReuseDelay()=>PlayerConfig.ENABLE_MODIFY_SKILL_REUSE&&PlayerConfig.SKILL_REUSE_LIST.TryGetValue(id,out double own)?(int)own:Int("reuseDelay");
    public int getMpConsume()=>Int("mpConsume")+Int("mpInitialConsume");
    public int getHpConsume()=>Int("hpConsume");
    public int getItemConsumeId()=>Int("itemConsumeId");
    public int getItemConsumeCount()=>Int("itemConsumeCount");
    public int getCastRange()=>Int("castRange",-1);
    public int getEffectRange()=>Int("effectRange",-1);
    public int getAffectRange()=>Int("affectRange");
    public int getEffectPoint()=>Int("effectPoint");
    /// <summary>Seconds it lasts. The configuration may say otherwise; enchantments for time then come on top.</summary>
    public int getAbnormalTime()
    {
        int time=Int("abnormalTime");
        if(!PlayerConfig.ENABLE_MODIFY_SKILL_DURATION||isToggle()||!PlayerConfig.SKILL_DURATION_LIST.TryGetValue(id,out double own))return time;
        return Rank is >=100 and <=140?time+(int)own:(int)own;
    }
    public int getAbnormalLevel()=>Int("abnormalLevel");
    public AbnormalType getAbnormalType()=>abnormal;
    internal bool HasAbnormalType=>fields.ContainsKey("abnormalType");
    public int getMagicLevel()=>Int("magicLevel");
    internal double LevelBonus=>Number("lvlBonusRate");
    internal int Charges=>Int("chargeConsume");
    /// <summary>The most souls one use burns.</summary>
    internal int Souls=>Int("soulMaxConsumeCount");
    internal double BlowChance=>Number("blowChance");
    internal double CritRate=>Number("baseCritRate");
    internal int FlyRadius=>Int("flyRadius");
    internal int FlyCourse=>Int("flyCourse");
    internal bool Flies=>FlyRadius>0||fields.ContainsKey("flyType");
    internal bool ShotBoost=>Flag("soulshotPowerBoost");
    internal bool Dance=>Int("isMagic")==3;
    internal bool Triggered=>Flag("isTriggeredSkill");
    internal bool FixedReuse=>Flag("staticReuse")||isStatic();
    internal int LeastChance=>Int("minChance",PlayerConfig.MIN_ABNORMAL_STATE_SUCCESS_RATE);
    internal int MostChance=>Int("maxChance",PlayerConfig.MAX_ABNORMAL_STATE_SUCCESS_RATE);
    /// <summary>Whether it ends when its bearer is hurt, and when it does anything but move.</summary>
    internal bool EndsWhenHurt=>Flag("removedOnDamage");
    internal bool EndsOnAction=>Flag("removedOnAnyActionExceptMove");
    internal bool Dispellable=>Text("canBeDispelled","true").Equals("true",StringComparison.OrdinalIgnoreCase);
    /// <summary>Whether another may take or cancel it.</summary>
    internal bool Stealable=>!isPassive()&&!isToggle()&&!isDebuff()&&!Flag("irreplaceableBuff")&&!SkillTreeData.Hero.Any(s=>s.Id==id)&&!(isStatic()&&id!=CARAVANS_SECRET_MEDICINE)&&Dispellable;
    const int CARAVANS_SECRET_MEDICINE=2341;
    /// <summary>How much food an animal gets out of it.</summary>
    internal int Feed=>Int("feed");
    internal int ActivateRate=>Int("activateRate",-1);
    internal string Trait=>Text("trait","NONE");
    internal string Dispel=>Text("dispelBy","");
    internal int[] Fan=>Text("fanRange","").Split(';',StringSplitOptions.RemoveEmptyEntries).Select(s=>int.Parse(s,CultureInfo.InvariantCulture)).ToArray();
    internal string AffectLimit=>Text("affectLimit","");
    public bool isMagic()=>Int("isMagic")==1;
    public bool isStatic()=>Int("isMagic")==2;
    public bool isDebuff()=>Flag("isDebuff");
    /// <summary>Whether a player may simply cancel it. Songs and dances have to run out.</summary>
    internal bool Cancellable=>Text("canBeDispelled","true").Equals("true",StringComparison.OrdinalIgnoreCase)&&!isStayAfterDeath()&&!isDebuff()&&getAbnormalType().ToString()!="TRANSFORM";
    public bool isPassive()=>Operate=="P";
    public bool isToggle()=>Operate=="T";
    public bool isContinuous()=>Operate is "A2" or "A4" or "DA2" or "T" or "CA5";
    public bool isSelfContinuous()=>Operate=="A3";
    public bool isSuicideAttack()=>Flag("isSuicideAttack");
    public bool isStayAfterDeath()=>Flag("stayAfterDeath")||Flag("irreplaceableBuff");
    public bool isBad()=>getEffectPoint()<0&&Target!="SELF"||getEffectPoint()<0;
    /// <summary>Whether it is meant for the fallen.</summary>
    internal bool ForDead=>Target is "NPC_BODY" or "PC_BODY"||Has("Resurrection","ConsumeBody","Harvesting","Sweeper");
    internal bool TargetsSelf=>Target is "SELF" or "NONE";
    internal bool Has(params string[] names)=>Everything.Any(e=>names.Contains(e.Name));
    /// <summary>True when an effect reports one of the given Java effect types.</summary>
    public bool hasEffectType(params EffectType[] types)=>Everything.Any(e=>EffectNames.TypeOf(e.Name) is var t&&types.Contains(t));
    public void applyEffects(Creature caster,Creature target)=>SkillEffects.Apply(this,caster,target,0);
    public void applyEffects(Creature caster,Creature target,bool self,bool passive,bool instant,int seconds)=>SkillEffects.Apply(this,caster,target,seconds);
    public void applyEffects(Creature caster,Creature target,bool instant,int seconds)=>SkillEffects.Apply(this,caster,target,seconds);
    public void activateSkill(Creature caster,params WorldObject[] targets)
    {
        foreach(var t in targets.OfType<Creature>())SkillEffects.Apply(this,caster,t,0);
    }
    public override string ToString()=>$"{Name}({id},{Rank})";
}
internal static class EffectNames
{
    /// <summary>Stats some effects call by their name in the Java enumeration.</summary>
    static string Plain(string stat)=>stat switch
    {
        "REGENERATE_HP_RATE"=>"regHp","REGENERATE_MP_RATE"=>"regMp","REGENERATE_CP_RATE"=>"regCp","EVASION_RATE"=>"rEvas","ACCURACY_COMBAT"=>"accCombat","CRITICAL_RATE"=>"critRate","MCRITICAL_RATE"=>"mCritRate",
        "POWER_ATTACK"=>"pAtk","MAGIC_ATTACK"=>"mAtk","PHYSICAL_DEFENCE"=>"pDef","MAGICAL_DEFENCE"=>"mDef","POWER_ATTACK_SPEED"=>"pAtkSpd","MAGIC_ATTACK_SPEED"=>"mAtkSpd","MOVE_SPEED"=>"runSpd",_=>stat
    };
    static readonly Dictionary<string,string> handed=new(){["pAtk"]="pAtk",["mAtk"]="mAtk",["pAtkSpd"]="pAtkSpeed",["mAtkSpd"]="mAtkSpeed",["accCombat"]="pAccuracy",["critRate"]="pCritRate",["mCritRate"]="mCritRate",["runSpd"]="speed"};
    /// <summary>What an effect adds to a stat and by how many percent it raises it, before asking whether it applies now.</summary>
    internal static (double Add,double Percent)? Change(EffectDef e,string stat)
    {
        if(e.Name is "TwoHandedSwordBonus" or "TwoHandedBluntBonus")
        {
            string key=stat is "critDmg" or "critDmgAdd"?"pCritDamage":handed.GetValueOrDefault(stat,"");
            if(key.Length==0||e.Number(key+"Amount") is 0)return null;
            bool share=e.Text(key+"Mode","DIFF")=="PER";
            if(stat=="critDmg"&&!share||stat=="critDmgAdd"&&share)return null;
            return share?(0,e.Number(key+"Amount")):(e.Number(key+"Amount"),0);
        }
        if(e.Name=="StatByMoveType")return Plain(e.Text("stat"))==stat?(e.Number("value"),0):null;
        bool percent=e.Text("mode","DIFF")=="PER";
        if(e.Name=="NightStatModify"?Plain(e.Text("stat"))!=stat:e.Name=="CriticalDamage"?stat!=(percent?"critDmg":"critDmgAdd"):!Touches(e,stat))return null;
        return percent?(0,e.Number("amount")):(e.Number("amount"),0);
    }
    static string? StatOf(string effect)=>effect switch
    {
        "MaxHp"=>"maxHp","MaxMp"=>"maxMp","MaxCp"=>"maxCp","HpRegen"=>"regHp","MpRegen"=>"regMp","CpRegen"=>"regCp","PhysicalAttack"=>"pAtk","MagicalAttack"=>"mAtk","PhysicalDefence"=>"pDef","MagicalDefence"=>"mDef",
        "PhysicalEvasion"=>"rEvas","Accuracy"=>"accCombat","CriticalRate"=>"critRate","MagicCriticalRate"=>"mCritRate","CriticalDamage"=>"critDmg","Speed"=>"runSpd","PhysicalAttackSpeed"=>"pAtkSpd","MagicalAttackSpeed"=>"mAtkSpd",
        "MagicMpCost"=>"magicalMpConsumeRate","PhysicalSkillPower"=>"physicalSkillPower",_=>null
    };
    /// <summary>Whether an effect changes a stat.</summary>
    internal static bool Touches(EffectDef e,string stat)=>e.Name switch
    {
        "StatModify"=>e.Text("stat")==stat,"StatUp"=>e.Text("stat","STR").Split(',').Contains(stat),
        "DefenceAttribute"=>e.Text("attribute","FIRE").Split(',').Any(a=>a.Equals(stat.EndsWith("Res",StringComparison.Ordinal)?stat[..^3]:"",StringComparison.OrdinalIgnoreCase)),
        _=>StatOf(e.Name)==stat
    };
    internal static EffectType TypeOf(string effect)=>effect switch
    {
        "Heal" or "HealPercent" or "HealOverTime" or "HealByLevel"=>EffectType.HEAL,
        "RebalanceHP"=>EffectType.REBALANCE_HP,"NevitsHourglass"=>EffectType.NEVITS_HOURGLASS,
        "TargetMe" or "GetAgro" or "AddHate"=>EffectType.AGGRESSION,
        "PhysicalDamage" or "FatalBlow" or "Backstab" or "SoulBlow" or "PhysicalSoulDamage" or "EnergyDamage"=>EffectType.PHYSICAL_ATTACK,"MagicalDamage" or "MagicalSoulDamage" or "MagicalDamageByAbnormal"=>EffectType.MAGICAL_ATTACK,
        "PhysicalDamageHpLink"=>EffectType.PHYSICAL_ATTACK_HP_LINK,"DeathLink"=>EffectType.DEATH_LINK,"ChainHeal"=>EffectType.HEAL,"CpHeal"=>EffectType.CPHEAL,"ManaHealByLevel"=>EffectType.MANAHEAL_BY_LEVEL,"ManaHealPercent"=>EffectType.MANAHEAL_PERCENT,
        "FakeDeath"=>EffectType.FAKE_DEATH,"Relax" or "ChameleonRest"=>EffectType.RELAXING,"BlockChat"=>EffectType.CHAT_BLOCK,"Debuff"=>EffectType.DEBUFF,"Grow" or "HpByLevel" or "MpByLevel" or "ResistSkill"=>EffectType.BUFF,
        "StealAbnormal"=>EffectType.STEAL_ABNORMAL,"TeleportToTarget"=>EffectType.TELEPORT_TO_TARGET,"ResurrectionSpecial"=>EffectType.RESURRECTION_SPECIAL,"Resurrection"=>EffectType.RESURRECTION,"DispelAll" or "DispelBySlotProbability"=>EffectType.DISPEL,
        "Fishing"=>EffectType.FISHING_START,"Pumping" or "Reeling"=>EffectType.FISHING,"DamOverTimePercent"=>EffectType.DMG_OVER_TIME_PERCENT,"RefuelAirship"=>EffectType.REFUEL_AIRSHIP,"NoblesseBless"=>EffectType.NOBLESSE_BLESSING,"Lucky"=>EffectType.CHARM_OF_LUCK,
        "HpDrain"=>EffectType.HP_DRAIN,"DispelByCategory"=>EffectType.DISPEL,"DispelBySlot"=>EffectType.DISPEL_BY_SLOT,
        "Stun"=>EffectType.STUN,"Root"=>EffectType.ROOT,"Sleep"=>EffectType.SLEEP,"Paralyze"=>EffectType.PARALYZE,"Fear"=>EffectType.FEAR,"Mute"=>EffectType.MUTE,
        "DamOverTime"=>EffectType.DMG_OVER_TIME,_=>EffectType.NONE
    };
}
internal sealed class SkillData
{
    /// <summary>Skills of those who lead a siege, with those of nobles and lords.</summary>
    internal static readonly int[] SiegeSkills=[246,247,326,844,845];
    static readonly SkillData instance=new();
    public static SkillData getInstance()=>instance;
    readonly Dictionary<int,Dictionary<int,XElement>> files=[];
    readonly Dictionary<(int,int),Skill?> levels=[];
    /// <summary>Skills are read from the files again when they are next asked for.</summary>
    internal void Forget(){files.Clear();levels.Clear();own=null;}
    /// <summary>Skills of the custom folder. They come on top of the others and replace those of the same number.</summary>
    Dictionary<int,XElement>? own;
    Dictionary<int,XElement> Own()
    {
        var all=new Dictionary<int,XElement>();
        if(GeneralConfig.CUSTOM_SKILLS_LOAD)foreach(var f in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","skills","custom"),"*.xml").Order(StringComparer.Ordinal))foreach(var e in XElement.Load(f).Elements("skill"))all[(int)e.Attribute("id")!]=e;
        return all;
    }
    XElement? Source(int id)
    {
        if((own??=Own()).TryGetValue(id,out var custom))return custom;
        int block=id/100;
        if(!files.TryGetValue(block,out var map))
        {
            string file=Path.Combine(AppContext.BaseDirectory,"Data","skills",$"{block*100:00000}-{block*100+99:00000}.xml");
            files[block]=map=File.Exists(file)?XElement.Load(file).Elements("skill").ToDictionary(e=>(int)e.Attribute("id")!):[];
        }
        return map.GetValueOrDefault(id);
    }
    static bool Within(XElement e,int level,int sub)
    {
        if((int?)e.Attribute("level") is {} one)return one==level&&((int?)e.Attribute("subLevel")??-1)==sub;
        return (int?)e.Attribute("fromLevel")<=level&&(int?)e.Attribute("toLevel")>=level&&((int?)e.Attribute("fromSubLevel")??-1)<=sub&&((int?)e.Attribute("toSubLevel")??-1)>=sub;
    }
    static readonly System.Text.RegularExpressions.Regex Step=new(@"^\{\s*(-?[\d.]+)\s*\+\s*\(\s*subIndex\s*\*\s*(-?[\d.]+)\s*\)\s*\}$",System.Text.RegularExpressions.RegexOptions.Compiled);
    static string Written(XElement e,int sub)
    {
        if(e.Elements("item").Any())return string.Join(';',e.Elements("item").Select(i=>i.Value.Trim()));
        string text=e.Value.Trim();
        if(!text.StartsWith('{')||Step.Match(text) is not {Success:true} m)return text;
        double Part(int i)=>double.Parse(m.Groups[i].Value,CultureInfo.InvariantCulture);
        return (Part(1)+(sub-((int?)e.Attribute("fromSubLevel")??sub)+1)*Part(2)).ToString("0.######",CultureInfo.InvariantCulture);
    }
    static Dictionary<string,string> Fields(IEnumerable<XElement> rows,int level,int sub)
    {
        var map=new Dictionary<string,string>();
        // One field may be written twice: once for the plain levels and once for the enchanted ones.
        foreach(var same in rows.GroupBy(e=>e.Name.LocalName))
        {
            var values=same.Elements("value").ToArray();
            var hit=(sub>0?values.LastOrDefault(v=>Within(v,level,sub)):null)??values.LastOrDefault(v=>Within(v,level,-1))??same.LastOrDefault(e=>!e.Elements("value").Any()&&(!e.HasElements||e.Elements("item").Any())
                &&(e.Attribute("level")==null&&e.Attribute("fromLevel")==null||Within(e,level,sub)||Within(e,level,-1)));
            if(hit!=null)map[same.Key]=Written(hit,sub);
        }
        return map;
    }
    static bool Applies(XElement effect,int level,int sub)
    {
        if((int?)effect.Attribute("fromLevel") is int from&&(level<from||(int?)effect.Attribute("toLevel")<level))return false;
        return (int?)effect.Attribute("fromSubLevel") is not int low||sub>=low&&sub<=(int?)effect.Attribute("toSubLevel");
    }
    /// <summary>An enchanted summon or bonus replaces the plain one instead of adding to it.</summary>
    static bool Replaced(XElement effect,XElement[] all,int level,int sub)
    {
        string name=(string)effect.Attribute("name")!;
        if(sub==0||effect.Attribute("fromSubLevel")!=null||name is not ("Summon" or "SummonCubic" or "StatModify"))return false;
        string? Key(XElement e)=>name=="Summon"?"":Fields(e.Elements(),level,sub).GetValueOrDefault(name=="StatModify"?"stat":"cubicId");
        return all.Any(o=>o!=effect&&o.Attribute("fromSubLevel")!=null&&(string?)o.Attribute("name")==name&&Applies(o,level,sub)&&Key(effect) is {} key&&Key(o)==key);
    }
    /// <summary>Levels above 100 are steps of an enchantment route on top of the last plain level.</summary>
    public Skill? getSkill(int id,int level)
    {
        if(levels.TryGetValue((id,level),out var known))return known;
        var e=Source(id);
        Skill? made=null;
        int top=(int?)e?.Attribute("toLevel")??0,sub=0,plain=level;
        if(level>100&&level>top&&e?.Attribute("enchantGroup"+level/100)!=null&&level%100>0
            &&e.Descendants().Any(v=>(v.Name.LocalName is "value" or "effect")&&((int?)v.Attribute("fromSubLevel")??(int?)v.Attribute("subLevel"))<=level&&((int?)v.Attribute("toSubLevel")??(int?)v.Attribute("subLevel"))>=level)){sub=level;plain=top;}
        if(e!=null&&plain>=1&&plain<=top)
        {
            EffectDef[] Read(params string[] scopes)=>e.Elements().Where(x=>scopes.Contains(x.Name.LocalName))
                .SelectMany(scope=>{var all=scope.Elements("effect").ToArray();return all.Where(x=>Applies(x,plain,sub)&&!Replaced(x,all,plain,sub));}).Select(x=>Define(x,plain,sub)).ToArray();
            EffectDef[] Demands(string group)=>e.Elements(group).Elements("condition").Where(x=>Applies(x,plain,sub)).Select(x=>Define(x,plain,sub)).ToArray();
            var effects=Read("effects","passiveEffects","generalEffects");
            made=new(id,plain,sub,(string?)e.Attribute("name")??"",Fields(e.Elements().Where(x=>!x.Name.LocalName.EndsWith("ffects")&&!x.Name.LocalName.EndsWith("onditions")),plain,sub),effects)
            {
                SelfEffects=Read("selfEffects"),StartEffects=Read("startEffects"),EndEffects=Read("endEffects"),PveEffects=Read("pveEffects"),PvpEffects=Read("pvpEffects"),Conditions=Demands("conditions"),PassiveConditions=Demands("passiveConditions")
            };
        }
        if(made?.Channelled==true&&e!.Element("channelingEffects")!=null)
            made.Pulse=new(id,plain,sub,made.Name,Fields(e.Elements().Where(x=>!x.Name.LocalName.EndsWith("ffects")&&!x.Name.LocalName.EndsWith("onditions")),plain,sub),Pulsed(e,plain,sub));
        return levels[(id,level)]=made;
    }
    static EffectDef[] Pulsed(XElement e,int level,int sub)=>e.Elements("channelingEffects").Elements("effect").Where(x=>Applies(x,level,sub)).Select(x=>Define(x,level,sub)).ToArray();
    static EffectDef Define(XElement x,int level,int sub)
    {
        string name=(string?)x.Attribute("name")??"";
        if(name!="RestorationRandom")return new(name,Fields(x.Elements(),level,sub));
        return new(name,[]){Boxes=x.Elements("items").Elements("item").Where(set=>Applies(set,level,sub)).Select(set=>((double?)set.Attribute("chance")??0,
            set.Elements("item").Select(i=>((int)i.Attribute("id")!,(long?)i.Attribute("count")??1,(int?)i.Attribute("minEnchant")??0,(int?)i.Attribute("maxEnchant")??0)).ToArray())).ToArray()};
    }
    /// <summary>Whether a skill comes with nobility, heroism or leading a clan in a siege.</summary>
    internal static bool Granted(int id)=>SkillTreeData.Noble.Any(s=>s.Id==id)||SkillTreeData.Hero.Any(s=>s.Id==id);
    /// <summary>The enchantment group of every route, by route number.</summary>
    internal SortedDictionary<int,int> Routes(int id)
    {
        var map=new SortedDictionary<int,int>();
        for(int route=1;route<=8;route++)if((int?)Source(id)?.Attribute("enchantGroup"+route) is int group&&group>0)map[route]=group;
        return map;
    }
    public int getMaxLevel(int id)=>(int?)Source(id)?.Attribute("toLevel")??0;
}

[Flags] internal enum EffectFlag {NONE=0,STUNNED=1,ROOTED=2,FEAR=4,MUTED=8,PSYCHICAL_MUTED=16,PARALYZED=32,INVUL=64,DISARMED=128,SLEEP=256,CONFUSED=512,BLOCK_RESURRECTION=1024,BETRAYED=2048,SILENT_MOVE=4096,PASSIVE=8192,ATTACK_MUTED=16384,SINGLE_TARGET=32768,FAKE_DEATH=65536,PROTECTED=131072}
/// <summary>A running effect set on one creature.</summary>
internal sealed class BuffInfo(Creature from,Creature on,Skill skill,long until)
{
    internal long Until=until;
    internal EffectFlag Flags;
    /// <summary>Upkeep not yet taken because it was less than a whole point.</summary>
    internal double Owed;
    internal readonly Dictionary<EffectDef,long> Ticks=[];
    /// <summary>The part of the skill at work here, which differs between its user and its targets.</summary>
    internal EffectDef[] Effects=skill.Effects;
    /// <summary>The part works on the user as one of its targets does not.</summary>
    internal bool OnSelf;
    public Skill getSkill()=>skill;
    public Creature getEffector()=>from;
    public Creature getEffected()=>on;
    public int getTime()=>(int)Math.Max(0,(Until-GameWorld.Now)/1000);
}
internal sealed class EffectList(Creature owner)
{
    readonly List<BuffInfo> active=[];
    internal Skill[]? Passives;
    internal IReadOnlyList<BuffInfo> Active=>active;
    public bool isEmpty()=>active.Count==0;
    public bool isAffectedBySkill(int id)=>active.Any(b=>b.getSkill().getId()==id&&b.Until>GameWorld.Now)||owner is Player p&&p.Q.isAffectedBySkill(id);
    public BuffInfo? getBuffInfoBySkillId(int id)=>active.Find(b=>b.getSkill().getId()==id);
    public BuffInfo? getBuffInfoByAbnormalType(AbnormalType type)=>active.Find(b=>b.getSkill().getAbnormalType()==type);
    public BuffInfo? getFirstEffect(EffectType type)=>active.Find(b=>b.getSkill().hasEffectType(type));
    public ICollection<BuffInfo> getEffects()=>active.ToArray();
    public ICollection<BuffInfo> getDebuffs()=>active.Where(b=>b.getSkill().isDebuff()).ToArray();
    public ICollection<BuffInfo> getBuffs()=>active.Where(b=>!b.getSkill().isDebuff()).ToArray();
    internal bool Has(EffectFlag flag)
    {
        foreach(var b in active)if((b.Flags&flag)!=0)return true;
        return false;
    }
    /// <summary>Marks painted on by the staff, over those of the effects.</summary>
    internal int Painted,PaintedSpecial,PaintedEvent;
    /// <summary>How much faster than usual the staff made this character.</summary>
    internal double Haste=1;
    internal int VisualMask {get{int m=Painted;foreach(var b in active)m|=b.getSkill().VisualMask;return m;}}
    internal int SpecialMask {get{int m=PaintedSpecial;foreach(var b in active)m|=b.getSkill().SpecialMask;return m;}}
    internal int EventMask {get{int m=PaintedEvent;foreach(var b in active)m|=b.getSkill().EventMask;return m;}}
    /// <summary>Whether a bonus tied to weapon or armor types applies to what the owner wears.</summary>
    bool Fits(EffectDef e)
    {
        if(e.Text("hpPercent") is {Length:>0}&&owner.getCurrentHp()>owner.getMaxHp()*e.Number("hpPercent")/100)return false;
        if(e.Name=="NightStatModify"&&!GameTimeTaskManager.getInstance().isNight())return false;
        if(e.Name=="StatByMoveType"&&e.Text("type")!=owner.Gait)return false;
        if(e.Name is "TwoHandedSwordBonus" or "TwoHandedBluntBonus")
            return owner is Player bearer&&bearer.P.Bag.Worn(Doll.RHAND)?.T is {} arm&&arm.getBodyPart()==Part.LR_HAND&&arm.GearType==(e.Name=="TwoHandedSwordBonus"?"SWORD":"BLUNT");
        string weapons=e.Text("weaponType"),armors=e.Text("armorType");
        if(weapons.Length+armors.Length==0||owner is not Player p)return true;
        if(armors.Length>0)
        {
            var chest=p.P.Bag.Worn(Doll.CHEST)?.T;var legs=p.P.Bag.Worn(Doll.LEGS)?.T;
            string worn=chest==null?legs?.GearType??"NONE":legs==null?chest.getBodyPart()==Part.FULL_ARMOR?chest.GearType:"NONE":chest.GearType==legs.GearType?chest.GearType:"NONE";
            return armors.Split(';').Contains(worn.Length==0?"NONE":worn);
        }
        string held=p.Q.getActiveWeaponInstance()?.getItemType().ToString()??"FIST";
        return weapons.Split(';').Any(w=>w==held||w==p.P.Bag.Worn(Doll.LHAND)?.T?.GearType);
    }
    internal double Modify(string stat,double value)
    {
        double add=0,multiply=1;
        void One(EffectDef e,Skill? of=null)
        {
            if(EffectNames.Change(e,stat) is not {} change||!Fits(e)||of?.PassiveConditions.Length>0&&!SkillConditions.Counts(owner,of))return;
            multiply*=1+change.Percent/100;add+=change.Add;
        }
        Passives??=owner.getAllSkills().Where(s=>s.isPassive()).ToArray();
        foreach(var s in Passives)foreach(var e in s.Effects)One(e,s);
        foreach(var b in active)foreach(var e in b.Effects)One(e);
        if(owner is Player p)foreach(var e in GearSheet.Effects(p.P))One(e);
        return (value*multiply+add)*(Haste!=1&&stat is "runSpd" or "walkSpd"?Haste:1);
    }
    internal void Add(BuffInfo info)
    {
        var skill=info.getSkill();
        if(skill.HasAbnormalType&&Working("BlockAbnormalSlot").Any(e=>e.List("slot").Contains(skill.getAbnormalType().ToString())))return;
        if(skill.HasAbnormalType&&skill.getAbnormalType()!=AbnormalType.NONE)
        {
            var same=active.Find(b=>b.getSkill().HasAbnormalType&&b.getSkill().getAbnormalType()==skill.getAbnormalType());
            if(same!=null)
            {
                if(same.getSkill().getAbnormalLevel()>skill.getAbnormalLevel()&&same.getSkill().getId()!=skill.getId())return;
                Drop(same);
            }
        }
        else if(active.Find(b=>b.getSkill().getId()==skill.getId()) is {} repeat)Drop(repeat);
        info.Flags=SkillEffects.FlagsOf(info.Effects);
        foreach(var e in info.Effects)if(SkillEffects.IsPeriodic(e.Name))info.Ticks[e]=GameWorld.Now+SkillEffects.Period(e);
        Crowd(skill);active.Add(info);
        if(owner is Player seen&&(!seen.Waking||PlayerConfig.SHOW_EFFECT_MESSAGES_ON_LOGIN)&&!skill.isPassive())seen.sendPacket(new SystemMessage(SystemMessageId.S1_S_EFFECT_CAN_BE_FELT).addSkillName(skill));
        GameWorld.Current?.Affected(owner);
        if((info.Flags&(EffectFlag.STUNNED|EffectFlag.PARALYZED|EffectFlag.SLEEP|EffectFlag.ROOTED))!=0)owner.Halt();
        if((info.Flags&(EffectFlag.STUNNED|EffectFlag.PARALYZED|EffectFlag.SLEEP|EffectFlag.MUTED|EffectFlag.FEAR))!=0)owner.abortCast();
        MoreEffects.Began(info);
        Publish();
    }
    const int DIVINE_INSPIRATION=1405;
    /// <summary>What a skill counts as among the effects somebody carries (Skill.getBuffType). Toggles and healing potions do not count.</summary>
    internal static string? Shelf(Skill s)=>s.Triggered?"TRIGGER":s.isToggle()?null:s.Dance?"DANCE":s.isDebuff()?"DEBUFF":s.HasAbnormalType&&s.getAbnormalType()==AbnormalType.HP_RECOVER?null:"BUFF";
    internal int BuffLimit=>PlayerConfig.BUFFS_MAX_AMOUNT+(owner is Player p?p.getSkillLevel(DIVINE_INSPIRATION) is >0 and var more?more:0:0);
    /// <summary>Makes room for one more: the oldest of the same kind go once the most allowed is reached.</summary>
    void Crowd(Skill next)
    {
        if(Shelf(next) is not {} kind)return;
        int most=kind switch{"TRIGGER"=>PlayerConfig.TRIGGERED_BUFFS_MAX_AMOUNT,"DANCE"=>PlayerConfig.DANCES_MAX_AMOUNT,"DEBUFF"=>24,_=>BuffLimit};
        var like=active.Where(b=>Shelf(b.getSkill())==kind).ToArray();
        foreach(var old in like.Take(like.Length+1-most))Drop(old);
    }
    /// <summary>Running and passive effects of one kind.</summary>
    internal IEnumerable<EffectDef> Working(string name)
    {
        Passives??=owner.getAllSkills().Where(s=>s.isPassive()).ToArray();
        return Passives.Where(s=>s.PassiveConditions.Length==0||SkillConditions.Counts(owner,s)).SelectMany(s=>s.Effects).Concat(active.SelectMany(b=>b.Effects)).Where(e=>e.Name==name);
    }
    /// <summary>Whether a lasting effect of this name is at work.</summary>
    internal bool Running(string name){foreach(var b in active)foreach(var e in b.Effects)if(e.Name==name)return true;return false;}
    /// <summary>The owner has stood up, which ends what needs rest.</summary>
    internal void OnStood()=>Remove(b=>b.Effects.Any(e=>e.Name is "Relax" or "ChameleonRest"));
    /// <summary>Whether effects of a skill have no hold on the owner.</summary>
    internal bool Ignores(Skill skill)=>Working("ResistSkill").Any(e=>
    {
        for(int i=1;e.Int("skillId"+i) is >0 and int id;i++)if(id==skill.getId()&&e.Int("skillLevel"+i) is var level&&(level==0||level==skill.getLevel()))return true;
        return false;
    });
    void Drop(BuffInfo b){if(active.Remove(b))SkillEffects.Ended(b);}
    void Publish()
    {
        if(owner is Player p)
        {
            List<object> fields=[(short)active.Count];
            foreach(var b in active)fields.AddRange([b.getSkill().getId(),(short)b.getSkill().getLevel(),b.Until==long.MaxValue?-1:b.getTime()]);
            p.Post(Packet((int)ServerPackets.ABNORMAL_STATUS_UPDATE,fields.ToArray()));p.Changed();
        }
        else if(owner.Present){GameWorld.Current.Refresh(owner);(owner as Summon)?.ShowBuffs();}
    }
    public void stopSkillEffects(int id){var hit=active.Where(b=>b.getSkill().getId()==id).ToArray();foreach(var b in hit)Drop(b);if(hit.Length>0)Publish();if(owner is Player p)p.Q.Effects.Remove(id);}
    public void stopSkillEffects(bool removed,int id)=>stopSkillEffects(id);
    public void stopSkillEffects(SkillFinishType type,int id)=>stopSkillEffects(id);
    public void stopSkillEffects(SkillFinishType type,AbnormalType slot)=>Remove(b=>b.getSkill().HasAbnormalType&&b.getSkill().getAbnormalType()==slot);
    public void stopEffects(EffectType type)=>Remove(b=>b.getSkill().hasEffectType(type));
    public void stopEffects(Func<BuffInfo,bool> test,bool update,bool broadcast)=>Remove(test);
    public void stopEffects(AbnormalType slot)=>Remove(b=>b.getSkill().HasAbnormalType&&b.getSkill().getAbnormalType()==slot);
    public void stopAllEffects(){Remove(_=>true);if(owner is Player p)p.Q.stopAllEffects();}
    internal int Remove(Func<BuffInfo,bool> test,int limit=int.MaxValue)
    {
        var hit=active.Where(test).Take(limit).ToArray();
        foreach(var b in hit)Drop(b);
        if(hit.Length>0)Publish();
        return hit.Length;
    }
    internal void OnDeath()=>Remove(b=>!b.getSkill().isStayAfterDeath()&&!b.getSkill().Has("NoblesseBless"));
    internal void OnDamaged(Creature? attacker,double amount)
    {
        if(active.Count==0&&owner is not Npc)return;
        Remove(b=>(b.Flags&EffectFlag.SLEEP)!=0||b.getSkill().EndsWhenHurt);
        if(attacker==null)return;
        foreach(var e in Working("TriggerSkillByDamageReceived").ToArray())SkillEffects.Trigger(e,owner,attacker,amount);
    }
    internal void OnDamageDealt(Creature target,double amount,bool critical,Skill? used=null)
    {
        foreach(var e in Working("TriggerSkillByDamageDealt").Where(e=>SkillEffects.Sets(e,owner,critical,used!=null)).ToArray())SkillEffects.Trigger(e,owner,target,amount);
    }
    /// <summary>Anything but a step ends what hides its bearer.</summary>
    internal void OnAction(){if(active.Count>0)Remove(b=>b.getSkill().EndsOnAction);}
    /// <summary>A blow has missed the owner.</summary>
    internal void OnAvoided(Creature attacker)
    {
        foreach(var e in Working("TriggerSkillByAvoid").ToArray())
        {
            if(SkillData.getInstance().getSkill(e.Int("skillId"),e.Int("skillLevel")) is not {} skill||Rnd.get(100)>=e.Int("chance",100))continue;
            // Java hands the roles over as they come: the one who missed brings the skill about.
            SkillCaster.triggerCast(attacker,e.Text("targetType","TARGET")=="SELF"?owner:attacker,MoreEffects.Scaled(e,skill,attacker));
        }
    }
    /// <summary>The owner has finished casting.</summary>
    internal void OnCast(Skill used,Creature target)
    {
        foreach(var e in Working("TriggerSkillBySkill").ToArray())
        {
            if(e.Int("castSkillId")!=used.getId()||e.Int("castSkillLevel") is >0 and int level&&level!=used.getLevel()||Rnd.get(100)>=e.Int("chance",100))continue;
            if(SkillData.getInstance().getSkill(e.Int("skillId"),e.Int("skillLevel",1)) is not {} skill)continue;
            var on=e.Text("targetType","TARGET")=="SELF"?owner:target;
            skill=MoreEffects.Scaled(e,skill,on);
            if(e.Is("replace",true))on.Effects.stopSkillEffects(skill.getId());
            SkillCaster.triggerCast(owner,on,skill);
        }
    }
    internal void Tick(long now)
    {
        if(active.Count==0)return;
        foreach(var b in active.ToArray())
        {
            foreach(var (e,due) in b.Ticks.ToArray())
            {
                if(now<due||owner.isDead())continue;
                b.Ticks[e]=due+SkillEffects.Period(e);
                if(!SkillEffects.Pulse(b,e)){Drop(b);Publish();break;}
            }
        }
        Remove(b=>b.Until<=now);
    }
}
/// <summary>What each effect name does. Damage and heal use the formulas in Combat.</summary>
internal static class SkillEffects
{
    internal static EffectFlag FlagsOf(EffectDef[] effects)
    {
        var f=EffectFlag.NONE;
        foreach(var e in effects)
            f|=e.Name switch
            {
                "Stun"=>EffectFlag.STUNNED,"Root"=>EffectFlag.ROOTED,"Fear"=>EffectFlag.FEAR,"Mute"=>EffectFlag.MUTED,"PhysicalMute"=>EffectFlag.PSYCHICAL_MUTED,
                "Paralyze"=>EffectFlag.PARALYZED,"Petrification"=>EffectFlag.PARALYZED|EffectFlag.INVUL,"Invincible"=>EffectFlag.INVUL,"ImmobileBuff" or "ImmobilePetBuff"=>EffectFlag.ROOTED,
                "Disarm"=>EffectFlag.DISARMED,"Sleep"=>EffectFlag.SLEEP,"Confuse"=>EffectFlag.CONFUSED,"BlockResurrection"=>EffectFlag.BLOCK_RESURRECTION,"Betray"=>EffectFlag.BETRAYED,
                "SilentMove" or "ChameleonRest"=>EffectFlag.SILENT_MOVE,"Passive"=>EffectFlag.PASSIVE,"PhysicalDamageMute"=>EffectFlag.ATTACK_MUTED,"PolearmSingleTarget"=>EffectFlag.SINGLE_TARGET,"FakeDeath"=>EffectFlag.FAKE_DEATH,"ProtectionBlessing"=>EffectFlag.PROTECTED,_=>EffectFlag.NONE
            };
        return f;
    }
    internal static bool IsPeriodic(string name)=>name is "DamOverTime" or "DamOverTimePercent" or "HealOverTime" or "ManaDamOverTime" or "ManaHealOverTime" or "Fear"||MoreEffects.Drains(name);
    /// <summary>Java effect ticks are 666 ms each.</summary>
    internal static long Period(EffectDef e)=>e.Name=="Fear"?3000:Math.Max(1,e.Int("ticks",5))*PlayerConfig.EFFECT_TICK_RATIO;
    /// <returns>Whether the skill goes on.</returns>
    internal static bool Pulse(BuffInfo b,EffectDef e)
    {
        if(MoreEffects.Drains(e.Name))return MoreEffects.Drain(b,e);
        var on=b.getEffected();var from=b.getEffector();
        double perTick=e.Number("power")*e.Int("ticks",5)*PlayerConfig.EFFECT_TICK_RATIO/1000.0;
        switch(e.Name)
        {
            case "DamOverTime":
                if(e.Text("canKill")!="true")perTick=Math.Min(perTick,on.getCurrentHp()-1);
                on.reduceCurrentHp(perTick,from,false,true,b.getSkill());break;
            case "DamOverTimePercent":on.reduceCurrentHp(on.getCurrentHp()*perTick/100,from,false,true,b.getSkill());break;
            case "HealOverTime":if(on.getCurrentHp()<on.getMaxHp())on.setCurrentHp(on.getCurrentHp()+perTick);break;
            case "ManaDamOverTime":on.setCurrentMp(on.getCurrentMp()-perTick);break;
            case "ManaHealOverTime":on.setCurrentMp(on.getCurrentMp()+perTick);break;
            case "Fear":Flee(from,on);break;
        }
        return true;
    }
    internal static void Flee(Creature from,Creature on)
    {
        double angle=Math.Atan2(on.Y-from.Y,on.X-from.X);
        int x=on.X+(int)(500*Math.Cos(angle)),y=on.Y+(int)(500*Math.Sin(angle));
        var end=Route.End(on,x,y,on.Z);(x,y)=(end.getX(),end.getY());int z=on.Settle(x,y,end.getZ());
        if(on is Npc){on.setRunning();on.MoveTo(x,y,z);}
        else if(on is Player p)
        {
            p.broadcastPacket(new RawPacket(Packets.MoveToLocation(p.ObjectId,x,y,z,p.X,p.Y,p.Z)));
            p.Session.Shift(new(x,y,z,p.Heading));
        }
    }
    internal static void Ended(BuffInfo b)
    {
        var on=b.getEffected();
        foreach(var e in b.Effects)
            if(e.Name=="MaxHp"&&on.getCurrentHp()>on.getMaxHp())on.setCurrentHp(on.getMaxHp());
        MoreEffects.Over(b);
        // What follows the end of a skill follows only now.
        if(!b.OnSelf&&!on.isDead()&&on.Present)foreach(var e in b.getSkill().EndEffects)Instant(b.getSkill(),e,b.getEffector(),on);
    }
    /// <summary>Whether a debuff bounces off its target (calcBuffDebuffReflection).</summary>
    internal static bool Mirrored(Skill skill,Creature to)=>skill.isDebuff()&&skill.ActivateRate!=-1&&to.Effects.Modify(skill.isMagic()?"reflectSkillMagic":"reflectSkillPhysic",0)>Rnd.get(100);
    static bool Lands(Skill skill,Creature from,Creature to)
    {
        if(to.isDead()&&!skill.Has("Resurrection"))return false;
        if(!skill.isDebuff())return true;
        if(to.isInvul()&&skill.isBad())return false;
        if(to.Stat("debuffImmunity")>0)return false;
        double trait=Traits.General(from,to,skill.Trait,false);
        if(trait<=0)return false;
        if(skill.ActivateRate is -1 or >99||skill.Basic=="NONE")return true;
        int magic=skill.getMagicLevel();
        int stat=to is Npc unit?unit.T.Attribute(skill.Basic):(int)to.BaseStat(skill.Basic);
        double rate=(magic-to.getLevel()+3)*skill.LevelBonus+skill.ActivateRate+30-stat;
        rate*=trait*Combat.Attribute(from,to,skill)*(1+to.Effects.Modify("debuffVuln",1)/100);
        if(skill.isMagic())rate*=Math.Sqrt(Math.Max(1.0,from.getMAtk())*(from.Boost.Spirit==4?4:1))/to.getMDef()*11;
        return Math.Clamp(rate,skill.LeastChance,skill.MostChance)>Rnd.get(100);
    }
    /// <summary>Curses last shorter on whoever stands above them.</summary>
    static double LevelShare(Creature to,Skill skill)=>(1+skill.LevelBonus/100)*(1+(skill.getMagicLevel()-to.getLevel())/100.0);
    static double Hardiness(string attribute,int points)=>attribute=="NONE"?1:GearSheetBonus(attribute,points);
    static double GearSheetBonus(string attribute,int points)=>HighFiveQuests.GearData.Bonus(attribute,points);
    /// <summary>Applies instant effects and, when the skill lasts, starts its continuous part.</summary>
    internal static bool Apply(Skill skill,Creature from,Creature to,int seconds,bool sure=false)
    {
        if(to.Effects.Ignores(skill))return false;
        EffectDef[] effects=skill.Effects;
        if(from.isPlayable()&&skill.PveEffects.Length>0&&to is Npc{} beast&&beast.isAttackable()&&!beast.isPlayable())effects=[..effects,..skill.PveEffects];
        if(from.isPlayable()&&to.isPlayable()&&skill.PvpEffects.Length>0)effects=[..effects,..skill.PvpEffects];
        foreach(var e in effects)Instant(skill,e,from,to);
        if(to.isDead()||!to.Present)return true;
        int time=seconds>0?seconds:skill.getAbnormalTime();
        // The skill works on by itself, or names a state it puts its target in for a while. A3 does so for its user alone.
        if(skill.isSelfContinuous()&&skill.SelfEffects.Length>0||!(skill.isContinuous()||skill.isSelfContinuous())&&!(time>0&&skill.HasAbnormalType)||skill.isPassive())return true;
        // A mirror turns the curse on whoever cast it, and it takes hold there for certain.
        if(!sure&&from!=to&&Mirrored(skill,to)){(from,to)=(to,from);sure=true;if(to.isDead()||!to.Present||to.Effects.Ignores(skill))return false;}
        if(!sure&&!Lands(skill,from,to))
        {
            from.sendPacket(new SystemMessage(SystemMessageId.C1_HAS_RESISTED_YOUR_S2).addString(to.getName()).addSkillName(skill));
            return false;
        }
        // Whoever is hard to curse shakes the curse off sooner.
        if(skill.isDebuff()&&time>0&&from!=to&&GeneralConfig.DEBUFF_DURATION_USES_RESISTS)
        {
            int stat=skill.Basic=="NONE"?0:to is Npc unit?unit.T.Attribute(skill.Basic):(int)to.BaseStat(skill.Basic);
            double share=Traits.General(from,to,skill.Trait,false)*LevelShare(to,skill)*Combat.Attribute(from,to,skill)/Hardiness(skill.Basic,stat);
            time=(int)Math.Ceiling(Math.Clamp(time*share,time*.5,time));
        }
        if(to is Player {DuelId:not 0} fighter&&skill.isDebuff())Duels.Curse(fighter,skill.getId());
        to.Effects.Add(new(from,to,skill,time<=0?long.MaxValue:GameWorld.Now+time*1000L){Effects=effects});
        foreach(var e in effects)if(e.Name=="Fear")Flee(from,to);
        if(to is Player p&&effects.FirstOrDefault(e=>e.Name=="Transformation") is {} form)p.transform(form.Int("id"),time<=0?-1:time);
        return true;
    }
    /// <summary>What a skill does to its own user, once and whether or not it hit anyone.</summary>
    internal static void ApplySelf(Skill skill,Creature user)
    {
        if(skill.SelfEffects.Length==0||user.isDead()||user.Effects.Ignores(skill))return;
        foreach(var e in skill.SelfEffects)Instant(skill,e,user,user);
        if(user.isDead()||!user.Present||!skill.isSelfContinuous()&&!skill.isToggle())return;
        if(user.Effects.Active.Any(b=>b.OnSelf&&b.getSkill().getId()==skill.getId()))user.Effects.Remove(b=>b.OnSelf&&b.getSkill().getId()==skill.getId());
        int time=skill.getAbnormalTime();
        user.Effects.Add(new(user,user,skill,time<=0?long.MaxValue:GameWorld.Now+time*1000L){Effects=skill.SelfEffects,OnSelf=true});
    }
    /// <summary>What a skill does as its cast begins.</summary>
    internal static void ApplyStart(Skill skill,Creature user,Creature target){foreach(var e in skill.StartEffects)Instant(skill,e,user,target);}
    internal static bool Chance(EffectDef e,string key="chance")=>Rnd.get(100)<e.Int(key,100);
    static void Instant(Skill skill,EffectDef e,Creature from,Creature to)
    {
        if(to.isDead()&&skill.Target is not("NPC_BODY" or "PC_BODY")&&e.Name is not ("Resurrection" or "Harvesting" or "Sweeper" or "ConsumeBody"))return;
        if(PetCalls.Effect(skill,e,from,to)||MoreEffects.Instant(skill,e,from,to))return;
        double power=e.Number("power");
        void Damage(double amount,bool crit=false)=>Combat.Hurt(from,to,skill,amount,crit);
        // A blow of the body may be dodged; a spell may not.
        bool Dodged()=>Combat.Dodges(from,to,skill);
        double Souls()=>1+Math.Min(skill.Souls,(from as Player)?.Souls??0)*.048;
        bool Critical()=>skill.CritRate>0&&Combat.Critical(from,to,skill);
        switch(e.Name)
        {
            case "EnergyDamage":
                if(Dodged())break;
                bool energetic=e.Int("criticalChance")>0?Rnd.get(100)<e.Int("criticalChance"):Critical();
                Damage(Combat.Energy(from,to,skill,power)*(energetic?2:1),energetic);break;
            case "PhysicalDamage":
                if(Dodged())break;
                bool hard=e.Int("criticalChance")>0?Rnd.get(100)<e.Int("criticalChance"):Critical();
                Damage(Combat.Physical(from,to,skill,hard),hard);break;
            case "PhysicalSoulDamage":
                if(Dodged())break;
                bool fierce=e.Int("criticalChance")>0?Rnd.get(100)<e.Int("criticalChance"):Critical();
                Damage(Combat.Physical(from,to,skill,false)*Souls()*(fierce?2:1),fierce);break;
            case "PhysicalDamageHpLink":if(!Dodged())Damage(Combat.Physical(from,to,skill,false)*(-(from.getCurrentHpPercent()/100)+2)/2);break;
            case "FatalBlow":case "Backstab":case "SoulBlow":
                if(e.Name=="Backstab"&&from.Facing(to)==0||Dodged()||!Combat.BlowLands(from,to,skill))break;
                bool deadly=e.Name!="SoulBlow"&&Critical();
                Damage(Combat.Blow(from,to,skill,e.Name=="Backstab")*(e.Name=="SoulBlow"?Souls():deadly?2:1),true);break;
            case "MagicalDamage":case "MagicalSoulDamage":
                bool wild=Combat.MagicCritical(from);
                Damage(Combat.Magical(from,to,skill,wild)*(e.Name=="MagicalSoulDamage"?Souls():1),wild);break;
            case "DeathLink":Damage(Combat.Magical(from,to,skill,false)*(2-from.getCurrentHpPercent()/50));break;
            case "HpDrain":
                double taken=Combat.Magical(from,to,skill,false);
                double before=to.getCurrentHp();
                // Combat points only take the harm players and their like do, and give nothing back.
                double cushion=to is Player victim&&(from.isPlayable()||from is Npc{T.Look:not null})?(int)victim.getCurrentCp():0;
                Damage(taken);taken=Math.Max(0,taken-cushion);
                from.setCurrentHp(from.getCurrentHp()+Math.Min(before,taken)*power);break;
            case "MagicalDamageMp":to.setCurrentMp(to.getCurrentMp()-Math.Sqrt((double)from.getMAtk()*from.Boost.Spirit)*skill.getPower()*(to.getMaxMp()/97.0)/to.getMDef());break;
            case "Lethal":
                if(to is Npc n&&!n.isRaid()&&!n.isRaidMinion()&&!n.isInvul()&&n.Lethalable)
                {
                    if(Rnd.get(100)<e.Number("fullLethal"))to.setCurrentHp(1);
                    else if(Rnd.get(100)<e.Number("halfLethal"))to.setCurrentHp(to.getCurrentHp()*.5);
                }
                break;
            case "Heal":
                double cure=power;
                if(!skill.isStatic())
                {
                    cure=to.Effects.Modify("healEffect",cure+(from is Player healer?Shots.Healing(healer,skill):Math.Sqrt(from.getMAtk())));
                    if(skill.isMagic()&&Combat.MagicCritical(from))cure*=3;
                }
                MoreEffects.Heal(from,to,cure,skill);break;
            case "HealPercent":MoreEffects.Heal(from,to,to.getMaxHp()*power/100,skill);break;
            case "MaxHp" when e.Text("heal")=="true":ThreadPool.schedule(()=>{if(!to.isDead())to.setCurrentHp(to.getCurrentHp()+to.getMaxHp()*e.Number("amount")/100/(1+e.Number("amount")/100));},1);break;
            case "ManaHeal":MoreEffects.Refresh(from,to,skill.isStatic()?power:to.Effects.Modify("manaCharge",power));break;
            case "ManaHealPercent":MoreEffects.Refresh(from,to,to.getMaxMp()*power/100);break;
            case "TargetCancel" when Chance(e):to.setTarget(null);to.abortAttack();to.abortCast();if(to is Player who)who.Post(Packet(36,who.ObjectId,who.X,who.Y,who.Z,0));break;
            case "DispelByCategory":
                var gone=MoreEffects.Loosened(from,to,skill,e.Text("slot","BUFF"),e.Int("rate"),e.Int("max"));
                foreach(var b in gone)to.Effects.stopSkillEffects(b.getSkill().getId());
                if(e.Text("slot","BUFF")!="DEBUFF")CancelReturn.Plan(from,to,gone);
                break;
            case "DispelBySlot":
                foreach(string row in e.Text("dispel").Split(';',StringSplitOptions.RemoveEmptyEntries))
                {
                    var f=row.Split(',');int limit=f.Length>1&&int.TryParse(f[1],out int q)?q:99;
                    to.Effects.Remove(b=>b.getSkill().HasAbnormalType&&b.getSkill().getAbnormalType().ToString()==f[0]&&(limit<0||b.getSkill().getAbnormalLevel()<=limit));
                    // Forms given by quests have no effect behind them.
                    if(f[0]=="TRANSFORM"&&limit<0&&to is Player{} beast&&beast.getTransformation()!=null)beast.untransform();
                }
                break;
            case "DispelBySlotProbability":
                var slots=e.Text("dispel").Split(';');
                to.Effects.Remove(b=>b.getSkill().HasAbnormalType&&slots.Contains(b.getSkill().getAbnormalType().ToString())&&Rnd.get(100)<e.Int("rate"));break;
            case "TargetMe":case "GetAgro":to.setTarget(from);if(to is Npc a)a.addDamageHate(from,0,Math.Max(1,a.getHating(a.getMostHated())+1));break;
            case "TargetMeProbability" when Chance(e):to.setTarget(from);break;
            case "AddHate":if(to is Npc hater){if(power>0)hater.addDamageHate(from,0,(long)power);else hater.reduceHate(from,(long)power);}break;
            case "DeleteHate" when Chance(e):if(to is Npc calm){calm.clearAggroList();calm.getAI().setIntentionActive();}break;
            case "DeleteHateOfMe" when Chance(e):if(to is Npc forget){forget.stopHating(from);forget.setTarget(null);}break;
            case "RandomizeHate" when Chance(e):
                if(to is Npc odd&&World.getVisibleObjectsInRange<Creature>(odd,1000).Where(c=>c!=from&&!c.isDead()).ToList() is {Count:>0} near)
                {
                    long hate=odd.getHating(from);odd.stopHating(from);odd.addDamageHate(near[Rnd.get(near.Count)],0,Math.Max(1,hate));
                }
                break;
            case "ThrowUp":
                double angle=Math.Atan2(to.Y-from.Y,to.X-from.X);
                int x=to.X+(int)(300*Math.Cos(angle)),y=to.Y+(int)(300*Math.Sin(angle));
                var landing=Route.End(to,x,y,to.Z);(x,y)=(landing.getX(),landing.getY());int height=to.Settle(x,y,landing.getZ());
                to.broadcastPacket(new FlyToLocation(to,x,y,height,0));
                if(to is Player flown)flown.Session.Shift(new(x,y,height,to.Heading));else to.setXYZ(x,y,height);
                break;
            case "Teleport" or "Escape" when to is Player held&&!Arenas.Releases(held):break;
            case "Teleport":to.teleToLocation(e.Int("x"),e.Int("y"),e.Int("z"));break;
            case "Escape":to.teleToLocation(TeleportWhereType.TOWN);break;
            case "CallSkill":if(SkillData.getInstance().getSkill(e.Int("skillId"),e.Int("skillLevel",1)) is {} next)Follow(next,from,to);break;
            case "SummonNpc" when NpcData.getInstance().getTemplate(e.Int("npcId")) is {Kind:"Decoy" or "EffectPoint"} form:
                if(to is not Player maker||maker.isAlikeDead()||maker.Watching!=null||maker.isMounted())break;
                if(form.Kind=="Decoy")DecoyNpc.Make(maker,form,e.Int("despawnDelay",20000));else SymbolNpc.Lay(maker,form,skill.Target=="GROUND"&&maker.Spot is {} mark?mark:maker.getLocation());
                break;
            case "SummonNpc":
                var where=skill.Target=="GROUND"&&(from as Player)?.Spot is {} chosen?chosen:new Location(from.X+Rnd.get(-20,20),from.Y+Rnd.get(-20,20),from.Z,from.Heading);
                for(int i=0;i<e.Int("npcCount",1);i++)
                    if(WorldScript.addSpawn(e.Int("npcId"),where,false,e.Int("despawnDelay",20000),e.Text("isSummonSpawn")=="true",from.InstanceId) is {} made)made.setSummoner(from);
                break;
            case "RebalanceHP":Rebalance(from,skill);break;
            case "OpenDoor":if(to is Door door&&!door.isOpen()&&Rnd.get(100)<int.Parse(e.Text("chance","0").Split(';')[0]))door.openMe();break;
            case "RefuelAirship":if((from as Player)?.Vessel is ClanAirShip ship){ship.Refuel(e.Int("value",0));ship.Update();}break;
            case "Spoil":
                if(to is Npc prey&&prey.isMonster()&&prey.Spoiler==0&&from.asPlayer() is {} dwarf){prey.Spoiler=dwarf.ObjectId;dwarf.sendPacket(SystemMessageId.THE_SPOIL_CONDITION_HAS_BEEN_ACTIVATED);}
                break;
            case "Fishing":if(from is Player angler)Angling.Cast(angler);break;
            case "Pumping" or "Reeling":if(from is Player puller)Angling.Pull(puller,skill,e.Number("power"),e.Name=="Reeling");break;
            case "Sow":if(from is Player farmer&&to is Npc field)ItemUses.Sowing(farmer,field);break;
            case "Harvesting":if(from is Player reaper&&to is Npc ripe)ItemUses.Harvesting(reaper,ripe);break;
            case "BookmarkTeleport":if(to is Player traveller)Bookmarks.Go(traveller);break;
            case "ConsumeBody":if(to is Npc body)body.endDecayTask();break;
            case "Resurrection":if(to is Player fallen&&Siege.NoReturn(fallen) is {} why)(from as Player)?.sendPacket(why);else if(from is Player healer2&&to.isDead()&&to is Player or Pet)Revival.Offer(healer2,to,power);else to.doRevive();break;
            case "TakeCastle":if(from is Player victor&&victor.getClan() is {} house)CastleManager.getInstance().getCastle(victor)?.getSiege().Engrave(house,to);break;
            case "HeadquarterCreate":if(from is Player settler)Siege.Pitch(settler,e.Text("isAdvanced")=="true");break;
            case "GiveRecommendation":if(to is Player praised)Esteem.Grant(from as Player,praised,e.Int("amount"));break;
            case "FlipBlock":
                if(from is Player flipper&&to is Npc{T.Kind:"Block"} cube&&flipper.getBlockCheckerArena() is not -1 and var arena)
                {
                    var holder=HandysBlockCheckerManager.getInstance().getHolder(arena);int team=holder.getPlayerTeam(flipper),shade=cube.getColorEffect();
                    if(team==0&&shade==0||team==1&&shade!=0)cube.changeColor(flipper,holder,team);
                }
                break;
        }
    }
    /// <summary>A skill another one brings about. A toggle already running stays as it is.</summary>
    static void Follow(Skill next,Creature from,Creature to)
    {
        if(next.isToggle()&&to.Effects.getBuffInfoBySkillId(next.getId())!=null)return;
        Apply(next,from,to,0);ApplySelf(next,from);
    }
    static void Rebalance(Creature from,Skill skill)
    {
        if(from.asPlayer()?.getParty() is not {} party)return;
        var members=party.getMembers().Where(m=>!m.isDead()&&LocationUtil.checkIfInRange(skill.getAffectRange(),from,m,true)).ToList();
        double share=members.Sum(m=>m.getCurrentHp())/Math.Max(1,members.Sum(m=>m.getMaxHp()));
        foreach(var m in members)m.setCurrentHp(m.getMaxHp()*share);
    }
    [ThreadStatic] static int depth;
    /// <summary>Whether a blow of this kind, struck with what the owner holds, may bring the skill about at all.</summary>
    internal static bool Sets(EffectDef e,Creature owner,bool critical,bool bySkill)=>(e.Text("isCritical","false")=="true")==critical
        &&(bySkill?e.Text("allowSkillAttack","false")=="true":e.Text("allowNormalAttack","true")=="true")
        &&(e.Text("allowWeapons","ALL") is var arms&&(arms.Equals("ALL",StringComparison.OrdinalIgnoreCase)||arms.Split(',').Contains(Traits.Arm(owner))));
    internal static void Trigger(EffectDef e,Creature owner,Creature other,double damage)
    {
        if(depth>0||damage<e.Int("minDamage",1)||!Chance(e)||e.Int("hpPercent",100) is <100 and var weak&&owner.getCurrentHpPercent()>weak)return;
        var attacker=e.Name=="TriggerSkillByDamageDealt"?owner:other;
        if(attacker.getLevel()<e.Int("minAttackerLevel",1)||attacker.getLevel()>e.Int("maxAttackerLevel",int.MaxValue))return;
        if(e.Text("attackerType","Creature")=="Playable"&&!attacker.isPlayable())return;
        if(SkillData.getInstance().getSkill(e.Int("skillId"),e.Int("skillLevel",1)) is not {} skill)return;
        var on=e.Text("targetType","SELF") switch{"SELF" or "MY_PARTY" or "NONE"=>owner,"SUMMON"=>(owner as Player)?.getSummon(),_=>other};
        if(on==null)return;
        depth++;
        try
        {
            skill=MoreEffects.Scaled(e,skill,on);
            foreach(var t in SkillCaster.Targets(owner,on,skill))Apply(skill,owner,t,0);
            ApplySelf(skill,owner);
        }
        finally{depth--;}
    }
}
internal static class SkillCaster
{
    public static bool checkUseConditions(Creature who,Skill? skill)=>Obstacle(who,skill)==null;
    /// <summary>Why this skill cannot be used right now, null when nothing stands in the way.</summary>
    static string? Obstacle(Creature who,Skill? skill)
    {
        if(skill==null)return "no such skill";
        if(skill.isPassive())return "passive skill";
        if(who.isDead())return "dead";
        if(who is Player{Feigning:true})return "playing dead";
        if(who.isCastingNow())return "already casting";
        if(who.isAllSkillsDisabled())return "all skills disabled";
        if(who.isSkillDisabled(skill))return "reuse, "+who.getSkillRemainingReuseTime(skill.getId())+" ms left";
        if(who.getCurrentMp()<Cost(who,skill))return "not enough MP";
        if(skill.getHpConsume()>0&&who.getCurrentHp()<=skill.getHpConsume())return "not enough HP";
        if(skill.isMagic()?who.isMuted():who.isPhysicalMuted())return "muted";
        return who.isAfraid()?"afraid":null;
    }
    /// <summary>The mana a skill takes from this user.</summary>
    internal static int Cost(Creature who,Skill skill)
    {
        int cost=skill.getMpConsume();
        if(cost<=0)return 0;
        // Every song and dance already heard makes the next one dearer by half its price.
        if(skill.Dance&&PlayerConfig.DANCE_CONSUME_ADDITIONAL_MP)cost+=who.Effects.Active.Count(b=>b.getSkill().Dance&&!b.getSkill().isDebuff()&&b.Until>GameWorld.Now)*((cost+1)/2);
        return (int)who.Effects.Modify(skill.Dance?"danceMpConsumeRate":skill.isMagic()?"magicalMpConsumeRate":"physicalMpConsumeRate",cost);
    }
    internal static int Rest(Creature who,Skill skill)=>skill.FixedReuse||skill.getReuseDelay()<=0?skill.getReuseDelay():(int)(skill.getReuseDelay()*who.Effects.Modify(skill.isMagic()?"mReuse":skill.Dance?"dReuse":"pReuse",1));
    static bool No(Creature who,string why){SkillLog.Note(who.ObjectId,"REFUSED "+why);return false;}
    /// <summary>Whether a player may aim this skill at the current target. Force is the held Ctrl key.</summary>
    internal static bool CanReach(Player who,Skill skill,bool force)
    {
        if(skill.TargetsSelf||skill.Target=="GROUND")return true;
        if(Resolve(who,skill) is not {} on||on.InstanceId!=who.InstanceId)return false;
        switch(skill.Target)
        {
            case "SUMMON" or "OWNER_PET":return true;
            case "NPC_BODY":return on is Npc&&on.isDead();
            case "PC_BODY":return on is Player or Pet&&on.isDead();
            case "DOOR_TREASURE":return on is Door or Npc{T.Kind:"Chest"};
        }
        if(!skill.isBad())return on is not Npc n||!n.IsEnemy||n.T.Look!=null||force||skill.Target=="ONE";
        if(on==who)return false;
        if(on.isPlayable())return Outlaws.MayCurse(who,on,force);
        return on switch{Npc{SkillProof:true}=>false,Npc n=>n.isAutoAttackable(who)||force&&n.T.Attackable,Door d=>d.isEnemy(),_=>false};
    }
    /// <summary>What a skill acts on: the caster, its companion, its master or whatever it has picked.</summary>
    internal static Creature? Resolve(Creature who,Skill skill)=>skill.Target switch
    {
        "SELF" or "NONE"=>who,"SUMMON"=>who is Player p?p.Beast:who as Summon,"OWNER_PET"=>who is Summon s?s.Owner:who,"GROUND"=>who is Player thrower?thrower.Spot==null?null:who:who.Target as Creature??who,_=>who.Target as Creature
    };
    public static bool checkDoCastConditions(Creature who,Skill? skill)=>checkUseConditions(who,skill);
    public static void triggerCast(Creature who,WorldObject? target,Skill? skill)
    {
        if(skill==null)return;
        var on=target as Creature??who;
        if(SkillConditions.Fails(who,skill,on)!=null)return;
        who.broadcastPacket(new MagicSkillUse(who,on,skill.getId(),skill.getLevel(),0,0));
        var hits=Targets(who,on,skill);
        hits.RemoveAll(t=>Curses.Refuses(who,t,skill));
        foreach(var t in hits)SkillEffects.Apply(skill,who,t,0);
        SkillEffects.ApplySelf(skill,who);
        if(skill.isBad())Outlaws.Cast(who,hits,skill);
        GameWorld.Current.Events.SkillSeen(who,skill,[..hits]);
    }
    /// <summary>
    /// When a skill is launched and when it works, in milliseconds from the start (Java calcSkillTiming). Java launches
    /// 400 ms before the cast bar is full "for client animation reasons" and says the client cannot play less than 550 or 500 ms.
    /// </summary>
    internal static (int Launch,int Hit) Timing(Skill skill,double pAtkSpd,double mAtkSpd)
    {
        int hit=skill.getHitTime(),whole=hit+skill.getCoolTime();
        if(!skill.isStatic()&&!skill.Channelled)hit=(int)(skill.isMagic()?hit/Math.Max(1,mAtkSpd)*333:hit/Math.Max(1,pAtkSpd)*300);
        if(skill.isMagic()&&whole>550)hit=Math.Max(hit,550);
        else if(!skill.isStatic()&&whole>=500)hit=Math.Max(hit,500);
        return (Math.Max(0,hit-400),hit);
    }
    static int Duration(Creature who,Skill skill,int ms)
    {
        if(skill.isStatic()||skill.Channelled||ms==0)return ms;
        double speed=skill.isMagic()?who.getMAtkSpd()/333.0:who.getPAtkSpd()/300.0;
        return Math.Max(ms>500?500:ms,(int)(ms/Math.Max(.1,speed)));
    }
    /// <returns>Whether the cast began or the caster is on its way to begin it.</returns>
    internal static bool Cast(Creature who,Skill? skill)
    {
        if(skill==null||Obstacle(who,skill) is not null)return No(who,Obstacle(who,skill)!);
        if(who.asPlayer()?.getKarma()>0&&!PlayerConfig.ALT_GAME_KARMA_PLAYER_CAN_TELEPORT&&skill.Has("Escape","Teleport","TeleportToTarget"))return No(who,"karma");
        if(!Vessels.Permits(who,skill)||who.asPlayer() is {} noble&&!OlympiadRules.Allows(noble,skill))return No(who,"not allowed on a vessel or in the Olympiad");
        if(who.asPlayer() is {} fighter&&fighter.isOnEvent()&&skill.hasEffectType(EffectType.TELEPORT)){fighter.sendMessage($"You cannot use {skill.getName()} while attending an event.");return No(who,"teleport during an event");}
        var target=Resolve(who,skill);
        if(target==null)return No(who,"no target");
        if(target.InstanceId!=who.InstanceId||target.isDead()&&!skill.ForDead)return No(who,"target dead or in another instance");
        // Attack skills and heals are both launched by scripts at any distance the Java cast range permits; approach first.
        int range=skill.getCastRange();
        if(target!=who&&range>0&&who.calculateDistance2D(target)>range+who.getCollisionRadius()+target.getCollisionRadius()&&who is Npc hunter)
        {
            hunter.setRunning();
            if(!hunter.isMovementDisabled())hunter.MoveTo(target,Math.Max(10,range-20));
            if(hunter.isMoving())
            {
                var later=skill;long give=GameWorld.Now+5000;
                void Retry()
                {
                    if(hunter.isDead()||!hunter.Present||GameWorld.Now>give||hunter.isCastingNow()||hunter.Target!=target)return;
                    if(hunter.calculateDistance2D(target)<=range+hunter.getCollisionRadius()+target.getCollisionRadius())Cast(hunter,later);
                    else {hunter.MoveTo(target,Math.Max(10,range-20));ThreadPool.schedule(Retry,500);}
                }
                ThreadPool.schedule(Retry,500);
            }
            return true;
        }
        if(range>0&&!(skill.Target=="GROUND"&&who is Player{Spot:{} spot}?GeoEngine.getInstance().canSeeTarget(who,spot):target==who||GeoEngine.getInstance().canSeeTarget(who,target)))
        {
            (who as Player)?.sendPacket(SystemMessageId.CANNOT_SEE_TARGET);return No(who,"cannot see the target");
        }
        if(skill.Has("EnemyCharge")&&target!=who&&!GeoEngine.getInstance().canMoveToTarget(who,target))
        {
            (who as Player)?.sendPacket(SystemMessageId.THE_TARGET_IS_LOCATED_WHERE_YOU_CANNOT_CHARGE);return No(who,"cannot charge there");
        }
        if(who is Player leader&&(!Siege.Allows(leader,skill,target)||!PetCalls.Allowed(leader,skill)))return No(who,"siege or pet rule");
        if(who is Player&&SkillConditions.Fails(who,skill,target) is {} unmet)return No(who,"condition "+unmet);
        who.Effects.OnAction();
        if(who is Player payer&&skill.getItemConsumeId()>0&&skill.getItemConsumeCount()>0
            &&!payer.destroyItemByItemId(ItemProcessType.FEE,skill.getItemConsumeId(),skill.getItemConsumeCount(),payer,false))
        {
            payer.sendPacket(SystemMessageId.THERE_ARE_NOT_ENOUGH_NECESSARY_ITEMS_TO_USE_THE_SKILL);return No(who,"missing item "+skill.getItemConsumeId());
        }
        var (launch,hit)=Timing(skill,who.getPAtkSpd(),who.getMAtkSpd());int cool=Duration(who,skill,skill.getCoolTime());
        who.Halt();
        if(who.ReloadAt!=0)Shots.Ready(who);
        if(target!=who)who.Heading=who.calculateHeadingTo(target);
        who.Casting=skill;who.Launched=false;who.CastEnds=GameWorld.Now+Math.Max(1,hit+cool);
        int rest=Rest(who,skill);if(rest>10)who.disableSkill(skill,rest);
        who.setCurrentMp(who.getCurrentMp()-Cost(who,skill));
        if(skill.getHpConsume()>0)who.setCurrentHp(who.getCurrentHp()-skill.getHpConsume());
        GameWorld.Current.Creatures.Raise(EventType.ON_CREATURE_SKILL_USE,who,new OnCreatureSkillUse(who,skill,target));
        if(who.Casting!=skill)return No(who,"stopped by a script");
        who.broadcastPacket(new MagicSkillUse(who,target,skill.getId(),skill.getLevel(),hit,rest,skill.Target=="GROUND"?(who as Player)?.Spot:null));
        if(hit>0)(who as Player)?.sendPacket(new RawPacket(Packets.SetupGauge(who.ObjectId,0,hit,hit)));
        SkillEffects.ApplyStart(skill,who,target);
        if(skill.Channelled)Channel(who,target,skill);
        who.CastTask=ThreadPool.schedule(()=>Launch(who,target,skill,hit-launch,cool),Math.Max(1,launch));return true;
    }
    /// <summary>
    /// A channelled skill works in beats for as long as it is cast (SkillChannelizer). A force grows with the number of
    /// casters on the same target. The original server never applies the effects written for the beats, so its Volcano does
    /// no harm at all; here they work as the skill's description says.
    /// </summary>
    static void Channel(Creature who,Creature target,Skill skill)
    {
        var held=new HashSet<Creature>();int force=skill.ChannelSkill;
        ScheduledFuture? beats=null;
        void Release(){beats?.cancel(false);foreach(var c in held)if(c.Channellers.TryGetValue(force,out var set))set.Remove(who);held.Clear();}
        who.Unchannel?.Invoke();who.Unchannel=Release;
        beats=ThreadPool.scheduleAtFixedRate(()=>
        {
            if(who.Casting!=skill||who.isDead()||!who.Present){Release();return;}
            if(skill.BeatCost>0)
            {
                if(who.getCurrentMp()<skill.BeatCost){(who as Player)?.sendPacket(SystemMessageId.YOUR_SKILL_WAS_DEACTIVATED_DUE_TO_LACK_OF_MP);Abort(who);return;}
                who.setCurrentMp(who.getCurrentMp()-skill.BeatCost);
            }
            var hits=Targets(who,target,skill).Where(c=>LocationUtil.checkIfInRange(skill.getEffectRange(),who,c,true)).ToList();
            if(skill.Pulse is {} pulse)
            {
                Shots.Empowered(who,pulse,()=>{foreach(var c in hits)
                {
                    SkillEffects.Apply(pulse,who,c,0);
                    if(who.isPlayable()&&c is Npc n&&skill.isBad()&&!n.isDead())n.addDamageHate(who,0,Math.Max(1,-skill.getEffectPoint()));
                }});
                foreach(var c in hits)who.broadcastPacket(new MagicSkillLaunched(who,skill.getId(),skill.getLevel(),[c]));
                return;
            }
            if(force<=0)return;
            foreach(var c in hits)
            {
                if(!c.Channellers.TryGetValue(force,out var set))c.Channellers[force]=set=[];
                set.Add(who);held.Add(c);
                int power=Math.Min(set.Count,SkillData.getInstance().getMaxLevel(force));
                if((c.Effects.getBuffInfoBySkillId(force)?.getSkill().getLevel()??0)<power&&SkillData.getInstance().getSkill(force,power) is {} grown)grown.applyEffects(who,c);
                who.broadcastPacket(new MagicSkillLaunched(who,skill.getId(),skill.getLevel(),[c]));
            }
        },skill.FirstBeat,skill.Beat);
    }
    /// <summary>Whether the settings keep players from helping raid bosses with this skill.</summary>
    static bool Shielded(Skill s)
    {
        if(!GrandBossConfig.DISABLE_RAIDBOSS_HEAL_FROM_PLAYERS&&!GrandBossConfig.DISABLE_RAIDBOSS_BUFF_FROM_PLAYERS)return false;
        if(s.Effects.Any(e=>e.Name is "Heal" or "HealPercent" or "Cp" or "CpHeal" or "CpHealPercent" or "ManaHealByLevel" or "ManaHealPercent" or "RebalanceHP"))return GrandBossConfig.DISABLE_RAIDBOSS_HEAL_FROM_PLAYERS;
        return GrandBossConfig.DISABLE_RAIDBOSS_BUFF_FROM_PLAYERS&&!s.isBad()&&s.isContinuous()&&!s.isDebuff();
    }
    /// <summary>The skill leaves the caster's hands: who will be hit is settled and shown, the effects follow.</summary>
    static void Launch(Creature who,Creature target,Skill skill,int rest,int cool)
    {
        if(who.Casting!=skill||who.isDead()||!who.Present)return;
        who.Launched=true;
        var hits=Targets(who,target,skill);
        int reach=skill.getEffectRange();
        if(target!=who&&reach>0&&(target.InstanceId!=who.InstanceId||who.calculateDistance2D(target)>reach+100+who.getCollisionRadius()+target.getCollisionRadius()))hits.Clear();
        if(who.asPlayer()!=null&&Shielded(skill))hits.RemoveAll(c=>c is Npc{T.Kind:"RaidBoss"});
        who.broadcastPacket(new MagicSkillLaunched(who,skill.getId(),skill.getLevel(),hits));
        if(rest>0)who.CastTask=ThreadPool.schedule(()=>Finish(who,target,skill,hits,cool),rest);else Finish(who,target,skill,hits,cool);
    }
    static void Finish(Creature who,Creature target,Skill skill,List<Creature> hits,int cool)
    {
        if(who.Casting!=skill||who.isDead()||!who.Present)return;
        who.Unchannel?.Invoke();who.Unchannel=null;
        hits.RemoveAll(t=>!t.Present||t.InstanceId!=who.InstanceId||Curses.Refuses(who,t,skill));
        if(who is Player spender&&!spender.Pay(skill)){Abort(who);return;}
        Shots.Empowered(who,skill,()=>{foreach(var t in hits)
        {
            SkillEffects.Apply(skill,who,t,0);
            if((who.isPlayable()||who is DecoyNpc)&&t is Npc n&&skill.isBad()&&!n.isDead())
            {
                n.addDamageHate(who,0,Math.Max(1,-skill.getEffectPoint()));
                // It notices a harmful spell at once, even one that does not wound.
                if(!skill.hasEffectType(EffectType.HATE)&&n.getAI() is NpcAI mind)mind.Attacked(who,0);
            }
        }
        SkillEffects.ApplySelf(skill,who);});
        (who as Player)?.Paid();
        Outlaws.Cast(who,hits,skill);who.Effects.OnCast(skill,target);
        (who as Player)?.Session.Used(skill,target);
        if(who is Player shooter&&target!=who&&hits.Contains(target))Shots.Spelled(shooter,target,skill);
        GameWorld.Current.Events.SkillSeen(who,skill,[..hits]);
        if(skill.isSuicideAttack())who.doDie(who);
        void End()
        {
            if(who.Casting==skill){who.Casting=null;who.CastEnds=0;}
            if(who is Npc n&&!n.Removed)
            {
                GameWorld.Current.Events.SpellFinished(n,target.asPlayer(),skill);
                if(!n.isDead())n.getAI().CastEnded();
            }
        }
        if(cool>0)who.CastTask=ThreadPool.schedule(End,cool);else End();
    }
    internal static void Abort(Creature who)
    {
        if(who.Casting==null)return;
        who.CastTask?.cancel(false);who.CastTask=null;who.Casting=null;who.CastEnds=0;who.Unchannel?.Invoke();who.Unchannel=null;
        who.broadcastPacket(new MagicSkillCanceled(who.ObjectId));
    }
    static bool Friend(Creature a,Creature b)
    {
        // A trap spares whomever its owner would spare; of all others only the outlaws are fair game.
        if(a is TrapNpc{Owner:not null} trap)return !trap.Preys(b);
        return Outlaws.Friend(a,b);
    }
    static bool Admits(Skill s,Creature from,Creature to)=>s.AffectObject switch
    {
        "NOT_FRIEND"=>(from is TrapNpc{Owner:not null}?!Friend(from,to):Outlaws.Foe(from,to))&&!(to is Npc n&&!n.IsEnemy&&!n.isAttackable()),
        "FRIEND" or "FRIEND_PC"=>Friend(from,to),"CLAN"=>from is Npc a&&to is Npc b&&(a==b||a.isInMyClan(b)),
        "UNDEAD_REAL_ENEMY"=>!Friend(from,to)&&to is Npc {T.Race:"UNDEAD"},"HIDDEN_PLACE"=>to is Door{Stealthy:true},_=>true
    };
    internal static List<Creature> Targets(Creature from,Creature target,Skill s)
    {
        // A player also reaches the monsters of its own field.
        IEnumerable<Creature> Near(WorldObject at,int reach)=>World.getVisibleObjectsInRange<Creature>(at,reach).Concat(from.asPlayer()?.Session.Field(at,reach)??[]);
        int range=s.getAffectRange();
        int limit=int.MaxValue;
        if(s.AffectLimit.Split('-') is [var low,var extra,..]&&int.TryParse(low,out int l)&&int.TryParse(extra,out int x)&&l+x>0)limit=l+(x>0?Rnd.get(x):0);
        IEnumerable<Creature> all;
        // Walls and closed doors shelter from what works on an area.
        var geo=GeoEngine.getInstance();IPositionable eye=s.Scope is "RANGE" or "RANGE_SORT_BY_HP" or "RING_RANGE"?s.Target=="GROUND"&&(from as Player)?.Spot is {} ground?ground:target:from;
        bool sheltered=s.Scope is not ("PARTY" or "PARTY_PLEDGE" or "PLEDGE" or "PARTY_PLEDGE_ALLY" or "SUMMON_EXCEPT_MASTER");
        bool Open(Creature c)=>!sheltered||c==eye||c==target&&eye==target||geo.canSeeTarget(eye.getX(),eye.getY(),eye.getZ(),c.X,c.Y,c.Z,from.InstanceId);
        switch(s.Scope)
        {
            case "POINT_BLANK":
                all=Near(from,range+50).Where(c=>c!=from&&from.calculateDistance3D(c)<=range+c.getCollisionRadius());break;
            case "RANGE" when s.Target=="GROUND"&&(from as Player)?.Spot is {} spot:
                all=Near(from,(int)(range+from.calculateDistance2D(spot))).Where(c=>c!=from&&c.calculateDistance3D(spot)<=range);break;
            case "RANGE":case "RANGE_SORT_BY_HP":case "RING_RANGE":
                all=Near(target,range+50).Prepend(target).Where(c=>c!=from||s.AffectObject!="NOT_FRIEND");break;
            case "FAN":case "SQUARE":case "SQUARE_PB":case "FAN_PB":
                var fan=s.Fan;int reach=fan.Length>2?fan[2]:range;double facing=LocationUtil.convertHeadingToDegree(from.Heading)+(fan.Length>1?fan[1]:0);
                double width=fan.Length>3?fan[3]:360;
                all=Near(from,reach+50).Where(c=>
                {
                    if(s.Scope is "SQUARE" or "SQUARE_PB")
                    {
                        double rad=facing*Math.PI/180,dx=c.X-from.X,dy=c.Y-from.Y;
                        double along=dx*Math.Cos(rad)+dy*Math.Sin(rad),side=-dx*Math.Sin(rad)+dy*Math.Cos(rad);
                        return along>=0&&along<=reach&&Math.Abs(side)<=width/2;
                    }
                    if(width>=360)return true;
                    double diff=Math.Abs(((from.calculateDirectionTo(c)-facing)%360+540)%360-180);
                    return diff<=width/2;
                });break;
            case "PARTY":case "PARTY_PLEDGE":case "PLEDGE":case "PARTY_PLEDGE_ALLY":
                if(from.asPlayer() is {} p)all=(p.getParty()?.getMembers()??[p]).SelectMany(m=>m.Beast is {} pet?new Creature[]{m,pet}:[m]).Where(m=>LocationUtil.checkIfInRange(range,from,m,true));
                else all=from is Npc n?World.getVisibleObjectsInRange<Npc>(from,range).Where(o=>o.getLeader()==(n.getLeader()??n)||n.getLeader()==o).Append<Creature>(from):[from];
                break;
            case "SUMMON_EXCEPT_MASTER":
                all=(from.asPlayer() is {} master?master.getParty()?.getMembers()??[master]:[]).Select(m=>m.Beast).OfType<Creature>().Where(m=>LocationUtil.checkIfInRange(range,from,m,true));break;
            default:return [target];
        }
        bool fallen=s.Has("Sweeper","ConsumeBody")||s.AffectObject=="OBJECT_DEAD_NPC_BODY";
        return all.Where(c=>(fallen?c is Npc&&c.isDead():!c.isDead())&&c.InstanceId==from.InstanceId&&Admits(s,from,c)&&Open(c)).Distinct().Take(limit).ToList();
    }
}
