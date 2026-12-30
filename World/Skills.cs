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
    public IEnumerable<KeyValuePair<string,string>> All=>values;
}
/// <summary>One level of a skill as described in stats/skills.</summary>
internal sealed class Skill
{
    readonly int id,level,sub;
    readonly Dictionary<string,string> fields;
    public readonly EffectDef[] Effects;
    internal readonly string Operate,Target,Scope,AffectObject,AttributeType,Basic;
    internal readonly int AttributeValue,VisualMask,SpecialMask,EventMask;
    /// <summary>Names of what has to be true before the skill can be used.</summary>
    internal string[] Conditions {get;init;}=[];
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
    public int getReuseDelay()=>Int("reuseDelay");
    public int getMpConsume()=>Int("mpConsume")+Int("mpInitialConsume");
    public int getHpConsume()=>Int("hpConsume");
    public int getItemConsumeId()=>Int("itemConsumeId");
    public int getItemConsumeCount()=>Int("itemConsumeCount");
    public int getCastRange()=>Int("castRange",-1);
    public int getEffectRange()=>Int("effectRange",-1);
    public int getAffectRange()=>Int("affectRange");
    public int getEffectPoint()=>Int("effectPoint");
    public int getAbnormalTime()=>Int("abnormalTime");
    public int getAbnormalLevel()=>Int("abnormalLevel");
    public AbnormalType getAbnormalType()=>abnormal;
    internal bool HasAbnormalType=>fields.ContainsKey("abnormalType");
    public int getMagicLevel()=>Int("magicLevel");
    internal double LevelBonus=>Number("lvlBonusRate");
    internal int Charges=>Int("chargeConsume");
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
    internal bool Cancellable=>Text("canBeDispelled","true").Equals("true",StringComparison.OrdinalIgnoreCase)&&Int("isMagic")!=3&&!isStayAfterDeath()&&!isDebuff()&&getAbnormalType().ToString()!="TRANSFORM";
    public bool isPassive()=>Operate=="P";
    public bool isToggle()=>Operate=="T";
    public bool isContinuous()=>Operate is "A2" or "A4" or "DA2" or "T" or "CA5";
    public bool isSelfContinuous()=>Operate=="A3";
    public bool isSuicideAttack()=>Flag("isSuicideAttack");
    public bool isStayAfterDeath()=>Flag("stayAfterDeath")||Flag("irreplaceableBuff");
    public bool isBad()=>getEffectPoint()<0&&Target!="SELF"||getEffectPoint()<0;
    internal bool TargetsSelf=>Target is "SELF" or "NONE";
    internal bool Has(params string[] names)=>Effects.Any(e=>names.Contains(e.Name));
    /// <summary>True when an effect reports one of the given Java effect types.</summary>
    public bool hasEffectType(params EffectType[] types)=>types.Any(t=>Effects.Any(e=>EffectNames.TypeOf(e.Name)==t));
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
        "PhysicalDamage" or "FatalBlow"=>EffectType.PHYSICAL_ATTACK,"MagicalDamage"=>EffectType.MAGICAL_ATTACK,
        "HpDrain"=>EffectType.HP_DRAIN,"DispelByCategory" or "TargetCancel"=>EffectType.DISPEL,"DispelBySlot"=>EffectType.DISPEL_BY_SLOT,
        "Stun"=>EffectType.STUN,"Root"=>EffectType.ROOT,"Sleep"=>EffectType.SLEEP,"Paralyze"=>EffectType.PARALYZE,"Fear"=>EffectType.FEAR,"Mute"=>EffectType.MUTE,
        "DamOverTime"=>EffectType.DMG_OVER_TIME,_=>EffectType.NONE
    };
}
internal sealed class SkillData
{
    static readonly SkillData instance=new();
    public static SkillData getInstance()=>instance;
    readonly Dictionary<int,Dictionary<int,XElement>> files=[];
    readonly Dictionary<(int,int),Skill?> levels=[];
    XElement? Source(int id)
    {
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
            var hit=(sub>0?values.LastOrDefault(v=>Within(v,level,sub)):null)??values.LastOrDefault(v=>Within(v,level,-1))??same.LastOrDefault(e=>!e.Elements("value").Any()&&(!e.HasElements||e.Elements("item").Any()));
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
            EffectDef[] Read(Func<string,bool> which)=>e.Elements().Where(x=>which(x.Name.LocalName))
                .SelectMany(scope=>{var all=scope.Elements("effect").ToArray();return all.Where(x=>Applies(x,plain,sub)&&!Replaced(x,all,plain,sub));})
                .Select(x=>new EffectDef((string)x.Attribute("name")!,Fields(x.Elements(),plain,sub))).ToArray();
            var effects=Read(n=>n is "effects" or "selfEffects" or "passiveEffects" or "startEffects" or "endEffects" or "pveEffects" or "generalEffects");
            made=new(id,plain,sub,(string?)e.Attribute("name")??"",Fields(e.Elements().Where(x=>!x.Name.LocalName.EndsWith("ffects")&&!x.Name.LocalName.EndsWith("onditions")),plain,sub),effects){Conditions=e.Elements("conditions").Elements("condition").Select(c=>(string?)c.Attribute("name")??"").ToArray()};
        }
        if(made?.Channelled==true&&e!.Element("channelingEffects")!=null)
            made.Pulse=new(id,plain,sub,made.Name,Fields(e.Elements().Where(x=>!x.Name.LocalName.EndsWith("ffects")&&!x.Name.LocalName.EndsWith("onditions")),plain,sub),Pulsed(e,plain,sub));
        return levels[(id,level)]=made;
    }
    static EffectDef[] Pulsed(XElement e,int level,int sub)=>e.Elements("channelingEffects").Elements("effect").Where(x=>Applies(x,level,sub)).Select(x=>new EffectDef((string)x.Attribute("name")!,Fields(x.Elements(),level,sub))).ToArray();
    /// <summary>The enchantment group of every route, by route number.</summary>
    internal SortedDictionary<int,int> Routes(int id)
    {
        var map=new SortedDictionary<int,int>();
        for(int route=1;route<=8;route++)if((int?)Source(id)?.Attribute("enchantGroup"+route) is int group&&group>0)map[route]=group;
        return map;
    }
    public int getMaxLevel(int id)=>(int?)Source(id)?.Attribute("toLevel")??0;
}

[Flags] internal enum EffectFlag {NONE=0,STUNNED=1,ROOTED=2,FEAR=4,MUTED=8,PSYCHICAL_MUTED=16,PARALYZED=32,INVUL=64,DISARMED=128,SLEEP=256,CONFUSED=512,BLOCK_RESURRECTION=1024,BETRAYED=2048}
/// <summary>A running effect set on one creature.</summary>
internal sealed class BuffInfo(Creature from,Creature on,Skill skill,long until)
{
    internal long Until=until;
    internal EffectFlag Flags;
    internal readonly Dictionary<EffectDef,long> Ticks=[];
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
        void One(EffectDef e)
        {
            if(!EffectNames.Touches(e,stat)||!Fits(e))return;
            if(e.Text("mode","DIFF")=="PER")multiply*=1+e.Number("amount")/100;else add+=e.Number("amount");
        }
        Passives??=owner.getAllSkills().Where(s=>s.isPassive()).ToArray();
        foreach(var s in Passives)foreach(var e in s.Effects)One(e);
        foreach(var b in active)foreach(var e in b.getSkill().Effects)One(e);
        if(owner is Player p)foreach(var e in GearSheet.Effects(p.P))One(e);
        return (value*multiply+add)*(Haste!=1&&stat is "runSpd" or "walkSpd"?Haste:1);
    }
    internal void Add(BuffInfo info)
    {
        var skill=info.getSkill();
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
        info.Flags=SkillEffects.FlagsOf(skill);
        foreach(var e in skill.Effects)if(SkillEffects.IsPeriodic(e.Name))info.Ticks[e]=GameWorld.Now+SkillEffects.Period(e);
        active.Add(info);
        if((info.Flags&(EffectFlag.STUNNED|EffectFlag.PARALYZED|EffectFlag.SLEEP|EffectFlag.ROOTED))!=0)owner.Halt();
        if((info.Flags&(EffectFlag.STUNNED|EffectFlag.PARALYZED|EffectFlag.SLEEP|EffectFlag.MUTED|EffectFlag.FEAR))!=0)owner.abortCast();
        Publish();
    }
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
        Remove(b=>(b.Flags&EffectFlag.SLEEP)!=0||b.getSkill().Has("Sleep"));
        if(attacker==null)return;
        foreach(var skill in Sources())
            foreach(var e in skill.Effects.Where(e=>e.Name=="TriggerSkillByDamageReceived"))SkillEffects.Trigger(e,owner,attacker,amount);
    }
    internal void OnDamageDealt(Creature target,double amount)
    {
        foreach(var skill in Sources())
            foreach(var e in skill.Effects.Where(e=>e.Name=="TriggerSkillByDamageDealt"))SkillEffects.Trigger(e,owner,target,amount);
    }
    Skill[] Sources()=>[..owner.getAllSkills().Where(s=>s.isPassive()),..active.Select(b=>b.getSkill())];
    internal void Tick(long now)
    {
        if(active.Count==0)return;
        foreach(var b in active.ToArray())
        {
            foreach(var (e,due) in b.Ticks.ToArray())
            {
                if(now<due||owner.isDead())continue;
                b.Ticks[e]=due+SkillEffects.Period(e);
                SkillEffects.Pulse(b,e);
            }
        }
        Remove(b=>b.Until<=now);
    }
}
/// <summary>What each effect name does. Damage and heal use the formulas in Combat.</summary>
internal static class SkillEffects
{
    internal static EffectFlag FlagsOf(Skill s)
    {
        var f=EffectFlag.NONE;
        foreach(var e in s.Effects)
            f|=e.Name switch
            {
                "Stun"=>EffectFlag.STUNNED,"Root"=>EffectFlag.ROOTED,"Fear"=>EffectFlag.FEAR,"Mute"=>EffectFlag.MUTED,"PhysicalMute"=>EffectFlag.PSYCHICAL_MUTED,
                "Paralyze"=>EffectFlag.PARALYZED,"Petrification"=>EffectFlag.PARALYZED|EffectFlag.INVUL,"Invincible"=>EffectFlag.INVUL,"ImmobileBuff" or "ImmobilePetBuff"=>EffectFlag.ROOTED,
                "Disarm"=>EffectFlag.DISARMED,"Sleep"=>EffectFlag.SLEEP,"Confuse"=>EffectFlag.CONFUSED,"BlockResurrection"=>EffectFlag.BLOCK_RESURRECTION,"Betray"=>EffectFlag.BETRAYED,_=>EffectFlag.NONE
            };
        return f;
    }
    internal static bool IsPeriodic(string name)=>name is "DamOverTime" or "DamOverTimePercent" or "HealOverTime" or "ManaDamOverTime" or "ManaHealOverTime" or "Fear";
    /// <summary>Java effect ticks are 666 ms each.</summary>
    internal static long Period(EffectDef e)=>e.Name=="Fear"?3000:Math.Max(1,e.Int("ticks",5))*666L;
    internal static void Pulse(BuffInfo b,EffectDef e)
    {
        var on=b.getEffected();var from=b.getEffector();
        double perTick=e.Number("power")*e.Int("ticks",5)*.666;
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
    }
    static void Flee(Creature from,Creature on)
    {
        double angle=Math.Atan2(on.Y-from.Y,on.X-from.X);
        int x=on.X+(int)(500*Math.Cos(angle)),y=on.Y+(int)(500*Math.Sin(angle));
        if(on is Npc){on.setRunning();on.MoveTo(x,y,on.Z);}
        else if(on is Player p)
        {
            p.broadcastPacket(new RawPacket(Packets.MoveToLocation(p.ObjectId,x,y,p.Z,p.X,p.Y,p.Z)));
            p.Session.Shift(new(x,y,p.Z,p.Heading));
        }
    }
    internal static void Ended(BuffInfo b)
    {
        var on=b.getEffected();
        foreach(var e in b.getSkill().Effects)
            if(e.Name=="MaxHp"&&on.getCurrentHp()>on.getMaxHp())on.setCurrentHp(on.getMaxHp());
    }
    static bool Lands(Skill skill,Creature from,Creature to)
    {
        if(to.isDead()&&!skill.Has("Resurrection"))return false;
        if(!skill.isDebuff())return true;
        if(to.isInvul()&&skill.isBad())return false;
        if(to.Stat("debuffImmunity")>0)return false;
        int resist=0;
        foreach(var s in to.getAllSkills())foreach(var e in s.Effects)
            if(e.Name=="DefenceTrait")resist=Math.Max(resist,e.Int(skill.Trait));
        if(resist>=100)return false;
        if(skill.ActivateRate is -1 or >99||skill.Basic=="NONE")return true;
        int magic=skill.getMagicLevel();
        int stat=(to as Npc)?.T is {} t?skill.Basic switch{"STR"=>t.Str,"DEX"=>t.Dex,"CON"=>t.Con,"INT"=>t.Int,"WIT"=>t.Wit,"MEN"=>t.Men,_=>0}:(int)to.BaseStat(skill.Basic);
        double rate=(magic-to.getLevel()+3)*skill.LevelBonus+skill.ActivateRate+30-stat;
        rate*=1-resist/100.0;
        if(skill.isMagic())rate*=Math.Sqrt(Math.Max(1,from.getMAtk()))/to.getMDef()*11;
        return Math.Clamp(rate,10,90)>Rnd.get(100);
    }
    /// <summary>Applies instant effects and, when the skill lasts, starts its continuous part.</summary>
    internal static bool Apply(Skill skill,Creature from,Creature to,int seconds)
    {
        foreach(var e in skill.Effects)Instant(skill,e,from,to);
        if(to.isDead()||!to.Present)return true;
        int time=seconds>0?seconds:skill.getAbnormalTime();
        if(!(skill.isContinuous()||skill.isSelfContinuous())&&!(time>0&&skill.HasAbnormalType)||skill.isPassive())return true;
        if(!Lands(skill,from,to))
        {
            from.sendPacket(new SystemMessage(SystemMessageId.C1_HAS_RESISTED_YOUR_S2).addString(to.getName()).addSkillName(skill));
            return false;
        }
        if(to is Player {DuelId:not 0} fighter&&skill.isDebuff())Duels.Curse(fighter,skill.getId());
        to.Effects.Add(new(from,to,skill,time<=0?long.MaxValue:GameWorld.Now+time*1000L));
        foreach(var e in skill.Effects)if(e.Name=="Fear")Flee(from,to);
        if(to is Player p&&skill.Effects.FirstOrDefault(e=>e.Name=="Transformation") is {} form)p.Q.Transform(form.Int("id"),time<=0?-1:time);
        return true;
    }
    static bool Chance(EffectDef e,string key="chance")=>Rnd.get(100)<e.Int(key,100);
    static void Instant(Skill skill,EffectDef e,Creature from,Creature to)
    {
        if(to.isDead()&&e.Name is not ("Resurrection" or "Harvesting"))return;
        if(PetCalls.Effect(skill,e,from,to))return;
        double power=e.Number("power");
        void Damage(double amount)
        {
            if(to.isInvul())amount=0;
            if(amount>0){from.Effects.OnDamageDealt(to,amount);to.reduceCurrentHp(amount,from,skill);}
            (from as Summon)?.Report(to,amount,false);
        }
        switch(e.Name)
        {
            case "EnergyDamage":Damage(Combat.Energy(from,to,skill,power)*(Rnd.get(100)<e.Int("criticalChance")?2:1));break;
            case "PhysicalDamage":case "PhysicalSoulDamage":Damage(Combat.Physical(from,to,skill,Rnd.get(100)<e.Int("criticalChance",0)));break;
            case "PhysicalDamageHpLink":Damage(Combat.Physical(from,to,skill,false)*(-(from.getCurrentHpPercent()/100)+2)/2);break;
            case "FatalBlow":case "Backstab":Damage(77*(e.Name=="Backstab"?(from.getPAtk()+skill.getPower())*(from.Boost.Soul?1.458:1):from.getPAtk()*(from.Boost.Soul?1.458:1)+skill.getPower())/to.getPDef());break;
            case "MagicalDamage":case "MagicalSoulDamage":Damage(Combat.Magical(from,to,skill,Rnd.get(100)<2));break;
            case "DeathLink":Damage(Combat.Magical(from,to,skill,false)*(2-from.getCurrentHpPercent()/50));break;
            case "HpDrain":
                double taken=Combat.Magical(from,to,skill,false);
                double before=to.getCurrentHp();Damage(taken);
                from.setCurrentHp(from.getCurrentHp()+Math.Min(before,taken)*power);break;
            case "MagicalDamageMp":to.setCurrentMp(to.getCurrentMp()-Math.Sqrt(from.getMAtk()*from.Boost.Spirit)*skill.getPower()*(to.getMaxMp()/97.0)/to.getMDef());break;
            case "CpDamPercent":break;
            case "Lethal":
                if(to is Npc n&&!n.isRaid()&&!n.isRaidMinion()&&!n.isInvul())
                {
                    if(Rnd.get(100)<e.Number("fullLethal"))to.setCurrentHp(1);
                    else if(Rnd.get(100)<e.Number("halfLethal"))to.setCurrentHp(to.getCurrentHp()*.5);
                }
                break;
            case "Heal":to.setCurrentHp(to.getCurrentHp()+power+(skill.isStatic()?0:from is Player healer?Shots.Healing(healer,skill):Math.Sqrt(from.getMAtk())));break;
            case "HealPercent":to.setCurrentHp(to.getCurrentHp()+to.getMaxHp()*power/100);break;
            case "MaxHp" when e.Text("heal")=="true":ThreadPool.schedule(()=>{if(!to.isDead())to.setCurrentHp(to.getCurrentHp()+to.getMaxHp()*e.Number("amount")/100/(1+e.Number("amount")/100));},1);break;
            case "ManaHeal":to.setCurrentMp(to.getCurrentMp()+power);break;
            case "ManaHealPercent":to.setCurrentMp(to.getCurrentMp()+to.getMaxMp()*power/100);break;
            case "TargetCancel" when Chance(e):to.setTarget(null);to.abortAttack();to.abortCast();if(to is Player who)who.Post(Packet(36,who.ObjectId,who.X,who.Y,who.Z,0));break;
            case "DispelByCategory":
                bool debuffs=e.Text("slot")=="DEBUFF";
                foreach(var b in to.Effects.Active.Where(b=>b.getSkill().isDebuff()==debuffs&&!b.getSkill().isPassive()).Take(e.Int("max")).ToArray())
                    if(Rnd.get(100)<e.Int("rate"))to.Effects.stopSkillEffects(b.getSkill().getId());
                break;
            case "DispelBySlot":
                foreach(string row in e.Text("dispel").Split(';',StringSplitOptions.RemoveEmptyEntries))
                {
                    var f=row.Split(',');int limit=f.Length>1&&int.TryParse(f[1],out int q)?q:99;
                    to.Effects.Remove(b=>b.getSkill().HasAbnormalType&&b.getSkill().getAbnormalType().ToString()==f[0]&&(limit<0||b.getSkill().getAbnormalLevel()<=limit));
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
                to.broadcastPacket(new FlyToLocation(to,x,y,to.Z,0));
                if(to is Player flown)flown.Session.Shift(new(x,y,to.Z,to.Heading));else to.setXYZ(x,y,to.Z);
                break;
            case "Teleport":to.teleToLocation(e.Int("x"),e.Int("y"),e.Int("z"));break;
            case "Escape":to.teleToLocation(TeleportWhereType.TOWN);break;
            case "CallSkill":if(SkillData.getInstance().getSkill(e.Int("skillId"),e.Int("skillLevel",1)) is {} next)Apply(next,from,to,0);break;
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
            case "Sow":if(from is Player farmer&&to is Npc field)ItemUses.Sowing(farmer,field);break;
            case "Harvesting":if(from is Player reaper&&to is Npc ripe)ItemUses.Harvesting(reaper,ripe);break;
            case "BookmarkTeleport":if(to is Player traveller)Bookmarks.Go(traveller);break;
            case "ConsumeBody":if(to is Npc body)body.endDecayTask();break;
            case "Resurrection":if(to is Player fallen&&Siege.NoReturn(fallen) is {} why)(from as Player)?.sendPacket(why);else if(from is Player healer2&&to.isDead()&&to is Player or Pet)Revival.Offer(healer2,to,power);else to.doRevive();break;
            case "TakeCastle":if(from is Player victor&&victor.getClan() is {} house)CastleManager.getInstance().getCastle(victor)?.getSiege().Engrave(house,to);break;
            case "HeadquarterCreate":if(from is Player settler)CastleManager.getInstance().getCastle(settler)?.getSiege().Pitch(settler,e.Text("isAdvanced")=="true");break;
            case "GiveRecommendation":if(to is Player praised)Esteem.Grant(from as Player,praised,e.Int("amount"));break;
            case "FakeDeath":break;
            case "FlipBlock":
                if(from is Player flipper&&to is Npc{T.Kind:"Block"} cube&&flipper.getBlockCheckerArena() is not -1 and var arena)
                {
                    var holder=HandysBlockCheckerManager.getInstance().getHolder(arena);int team=holder.getPlayerTeam(flipper),shade=cube.getColorEffect();
                    if(team==0&&shade==0||team==1&&shade!=0)cube.changeColor(flipper,holder,team);
                }
                break;
        }
    }
    static void Rebalance(Creature from,Skill skill)
    {
        if(from.asPlayer()?.getParty() is not {} party)return;
        var members=party.getMembers().Where(m=>!m.isDead()&&LocationUtil.checkIfInRange(skill.getAffectRange(),from,m,true)).ToList();
        double share=members.Sum(m=>m.getCurrentHp())/Math.Max(1,members.Sum(m=>m.getMaxHp()));
        foreach(var m in members)m.setCurrentHp(m.getMaxHp()*share);
    }
    [ThreadStatic] static int depth;
    internal static void Trigger(EffectDef e,Creature owner,Creature other,double damage)
    {
        if(depth>0||damage<e.Int("minDamage",1)||!Chance(e))return;
        if(other.getLevel()<e.Int("minAttackerLevel",1)||other.getLevel()>e.Int("maxAttackerLevel",100))return;
        if(e.Text("attackerType","Creature")=="Playable"&&!other.isPlayable())return;
        if(e.Text("isCritical")=="true")return;
        if(SkillData.getInstance().getSkill(e.Int("skillId"),e.Int("skillLevel",1)) is not {} skill)return;
        var on=e.Text("targetType","SELF") is "SELF" or "MY_PARTY"?owner:other;
        depth++;
        try{foreach(var t in SkillCaster.Targets(owner,on,skill))Apply(skill,owner,t,0);}finally{depth--;}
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
        if(who.isCastingNow())return "already casting";
        if(who.isAllSkillsDisabled())return "all skills disabled";
        if(who.isSkillDisabled(skill))return "reuse, "+who.getSkillRemainingReuseTime(skill.getId())+" ms left";
        if(who.getCurrentMp()<skill.getMpConsume())return "not enough MP";
        if(skill.getHpConsume()>0&&who.getCurrentHp()<=skill.getHpConsume())return "not enough HP";
        if(skill.isMagic()?who.isMuted():who.isPhysicalMuted())return "muted";
        return who.isAfraid()?"afraid":null;
    }
    static bool No(Creature who,string why){SkillLog.Note(who.ObjectId,"REFUSED "+why);return false;}
    /// <summary>Whether a player may aim this skill at the current target. Force is the held Ctrl key.</summary>
    internal static bool CanReach(Player who,Skill skill,bool force)
    {
        if(skill.TargetsSelf||skill.Target=="GROUND")return true;
        if(Resolve(who,skill) is not {} on||on.InstanceId!=who.InstanceId)return false;
        if(skill.Target is "SUMMON" or "OWNER_PET")return true;
        if(!skill.isBad())return on is not Npc n||!n.IsEnemy||force||skill.Target=="ONE";
        if(on==who||who.isInsideZone(ZoneId.PEACE)&&on is Player)return false;
        return on switch{Npc n=>n.isAutoAttackable(who)||force&&n.T.Attackable,Player p=>p.isAutoAttackable(who),Door d=>d.isEnemy(),_=>false};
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
        who.broadcastPacket(new MagicSkillUse(who,on,skill.getId(),skill.getLevel(),0,0));
        var hits=Targets(who,on,skill);
        foreach(var t in hits)SkillEffects.Apply(skill,who,t,0);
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
        if(!Vessels.Permits(who,skill)||who.asPlayer() is {} noble&&!OlympiadRules.Allows(noble,skill))return No(who,"not allowed on a vessel or in the Olympiad");
        var target=Resolve(who,skill);
        if(target==null)return No(who,"no target");
        if(target.InstanceId!=who.InstanceId||target.isDead()&&!skill.Has("Resurrection","ConsumeBody","Harvesting"))return No(who,"target dead or in another instance");
        // Attack skills and heals are both launched by scripts at any distance the Java cast range permits; approach first.
        int range=skill.getCastRange();
        if(target!=who&&range>0&&who.calculateDistance2D(target)>range+who.getCollisionRadius()+target.getCollisionRadius()&&who is Npc hunter)
        {
            hunter.setRunning();
            if(!hunter.isMovementDisabled())hunter.MoveTo(target.X,target.Y,target.Z,Math.Max(10,range-20));
            if(hunter.isMoving())
            {
                var later=skill;long give=GameWorld.Now+5000;
                void Retry()
                {
                    if(hunter.isDead()||!hunter.Present||GameWorld.Now>give||hunter.isCastingNow()||hunter.Target!=target)return;
                    if(hunter.calculateDistance2D(target)<=range+hunter.getCollisionRadius()+target.getCollisionRadius())Cast(hunter,later);
                    else {hunter.MoveTo(target.X,target.Y,target.Z,Math.Max(10,range-20));ThreadPool.schedule(Retry,500);}
                }
                ThreadPool.schedule(Retry,500);
            }
            return true;
        }
        if(who is Player leader&&(!Siege.Allows(leader,skill,target)||!PetCalls.Allowed(leader,skill)))return No(who,"siege or pet rule");
        if(who is Player payer&&skill.getItemConsumeId()>0&&skill.getItemConsumeCount()>0
            &&!payer.destroyItemByItemId(ItemProcessType.FEE,skill.getItemConsumeId(),skill.getItemConsumeCount(),payer,false))
        {
            payer.sendPacket(SystemMessageId.THERE_ARE_NOT_ENOUGH_NECESSARY_ITEMS_TO_USE_THE_SKILL);return No(who,"missing item "+skill.getItemConsumeId());
        }
        var (launch,hit)=Timing(skill,who.getPAtkSpd(),who.getMAtkSpd());int cool=Duration(who,skill,skill.getCoolTime());
        who.Halt();
        if(target!=who)who.Heading=who.calculateHeadingTo(target);
        who.Casting=skill;who.Launched=false;who.CastEnds=GameWorld.Now+Math.Max(1,hit+cool);
        if(skill.getReuseDelay()>10)who.disableSkill(skill,skill.getReuseDelay());
        who.setCurrentMp(who.getCurrentMp()-skill.getMpConsume());
        if(skill.getHpConsume()>0)who.setCurrentHp(who.getCurrentHp()-skill.getHpConsume());
        GameWorld.Current.Creatures.Raise(EventType.ON_CREATURE_SKILL_USE,who,new OnCreatureSkillUse(who,skill,target));
        if(who.Casting!=skill)return No(who,"stopped by a script");
        who.broadcastPacket(new MagicSkillUse(who,target,skill.getId(),skill.getLevel(),hit,skill.getReuseDelay(),skill.Target=="GROUND"?(who as Player)?.Spot:null));
        if(hit>0)(who as Player)?.sendPacket(new RawPacket(Packets.SetupGauge(who.ObjectId,0,hit,hit)));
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
    /// <summary>The skill leaves the caster's hands: who will be hit is settled and shown, the effects follow.</summary>
    static void Launch(Creature who,Creature target,Skill skill,int rest,int cool)
    {
        if(who.Casting!=skill||who.isDead()||!who.Present)return;
        who.Launched=true;
        var hits=Targets(who,target,skill);
        int reach=skill.getEffectRange();
        if(target!=who&&reach>0&&(target.InstanceId!=who.InstanceId||who.calculateDistance2D(target)>reach+100+who.getCollisionRadius()+target.getCollisionRadius()))hits.Clear();
        who.broadcastPacket(new MagicSkillLaunched(who,skill.getId(),skill.getLevel(),hits));
        if(rest>0)who.CastTask=ThreadPool.schedule(()=>Finish(who,target,skill,hits,cool),rest);else Finish(who,target,skill,hits,cool);
    }
    static void Finish(Creature who,Creature target,Skill skill,List<Creature> hits,int cool)
    {
        if(who.Casting!=skill||who.isDead()||!who.Present)return;
        who.Unchannel?.Invoke();who.Unchannel=null;
        hits.RemoveAll(t=>!t.Present||t.InstanceId!=who.InstanceId);
        Shots.Empowered(who,skill,()=>{foreach(var t in hits)
        {
            SkillEffects.Apply(skill,who,t,0);
            if(who.isPlayable()&&t is Npc n&&skill.isBad()&&!n.isDead())n.addDamageHate(who,0,Math.Max(1,-skill.getEffectPoint()));
        }});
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
        if(a==b)return true;
        if(a.isPlayable()&&b.isPlayable())return a.asPlayer()==b.asPlayer()||a.asPlayer()!.Q.Group is {} g&&g==b.asPlayer()!.Q.Group;
        return !a.isPlayable()&&!b.isPlayable()&&(a is not Npc n||b is not Npc m||n.isMonster()==m.isMonster());
    }
    static bool Admits(Skill s,Creature from,Creature to)=>s.AffectObject switch
    {
        "NOT_FRIEND"=>!Friend(from,to)&&!(to is Npc n&&!n.IsEnemy&&!n.isAttackable()),
        "FRIEND" or "FRIEND_PC"=>Friend(from,to),"CLAN"=>from is Npc a&&to is Npc b&&(a==b||a.isInMyClan(b)),
        "UNDEAD_REAL_ENEMY"=>!Friend(from,to)&&to is Npc {T.Race:"UNDEAD"},"HIDDEN_PLACE"=>false,_=>true
    };
    internal static List<Creature> Targets(Creature from,Creature target,Skill s)
    {
        // A player also reaches the monsters of its own field.
        IEnumerable<Creature> Near(WorldObject at,int reach)=>World.getVisibleObjectsInRange<Creature>(at,reach).Concat(from.asPlayer()?.Session.Field(at,reach)??[]);
        int range=s.getAffectRange();
        int limit=int.MaxValue;
        if(s.AffectLimit.Split('-') is [var low,var extra,..]&&int.TryParse(low,out int l)&&int.TryParse(extra,out int x)&&l+x>0)limit=l+(x>0?Rnd.get(x):0);
        var centre=s.Scope is "POINT_BLANK" or "FAN" or "SQUARE_PB" or "PARTY" or "PLEDGE"?from:target;
        IEnumerable<Creature> all;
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
        return all.Where(c=>!c.isDead()&&c.InstanceId==from.InstanceId&&(centre==from||c==target||true)&&Admits(s,from,c)).Distinct().Take(limit).ToList();
    }
}
