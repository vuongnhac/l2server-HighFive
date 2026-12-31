using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>One skill of a cubic: on whom, how often, and whether it comes before all others.</summary>
internal sealed record CubicSkill(int Id,int Level,string Target,bool NeedsDebuff,bool First,int Rate)
{
    internal Skill? Skill=>SkillData.getInstance().getSkill(Id,Level);
}
internal sealed record CubicTemplate(int Id,int Level,int Duration,int Delay,int MostUses,bool UsedUp,int Power,string Choice,string Target,double? HpAbove,int? Range,CubicSkill[] Skills)
{
    static readonly Table<Dictionary<(int,int),CubicTemplate>> all=new(()=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","cubics"),"*.xml").SelectMany(f=>XElement.Load(f).Elements("cubic")).Select(Read).ToDictionary(t=>(t.Id,t.Level)));
    internal static CubicTemplate? Of(int id,int level)=>all.Value.GetValueOrDefault((id,level));
    internal static IEnumerable<CubicTemplate> All=>all.Value.Values;
    static CubicTemplate Read(XElement e)
    {
        int I(string key,int fallback=0)=>(int)double.Parse((string?)e.Attribute(key)??fallback.ToString(CultureInfo.InvariantCulture),CultureInfo.InvariantCulture);
        return new(I("id"),I("level"),I("duration"),I("delay"),I("maxCount"),I("useUp")>0,I("power"),(string?)e.Attribute("selectionMode")??"RANDOM",(string?)e.Attribute("targetType")??"TARGET",
            (double?)e.Element("conditions")?.Element("hp")?.Attribute("percent"),(int?)e.Element("conditions")?.Element("range")?.Attribute("value"),
            e.Element("skills")?.Elements("skill").Select(s=>new CubicSkill((int)s.Attribute("id")!,(int)s.Attribute("level")!,(string?)s.Attribute("target")??"TARGET",(bool?)s.Attribute("targetDebuff")??false,(bool?)s.Attribute("priority")??false,(int?)s.Attribute("triggerRate")??100)).ToArray()??[]);
    }
}
/// <summary>A cubic floating around a player (Cubic, CubicAction, CubicHeal).</summary>
internal sealed class Cubic
{
    const int REACH=900,TIRED=5,LOOK=1000;
    readonly Player owner;
    readonly CubicTemplate t;
    readonly int power,chance,most;
    readonly long delay;
    readonly ScheduledFuture end,work;
    int used;
    bool tired;
    long next;
    internal bool FromOther {get;}
    public int Id=>t.Id;
    internal Cubic(Player owner,CubicTemplate t,int power,int delay,int chance,int most,int duration,bool fromOther)
    {
        this.owner=owner;this.t=t;this.power=power>0?power:t.Power;this.delay=(delay>0?delay:t.Delay)*1000L;this.chance=chance;this.most=most>-1?most:t.MostUses;FromOther=fromOther;
        end=ThreadPool.schedule(Leave,(duration>0?duration:t.Duration)*1000L);
        work=ThreadPool.scheduleAtFixedRate(Work,1,LOOK);
    }
    internal void Stop(){end.cancel(false);work.cancel(false);}
    void Leave(){owner.getCubicList().remove(Id);owner.Changed();}
    void Work()
    {
        if(owner.isDead()||owner.Leaving||!owner.isOnline()){Leave();return;}
        if(GameWorld.Now<next)return;
        bool heals=t.Target=="HEAL";
        // It rests with its owner; the healing one never does.
        if(!heals&&!owner.isInCombat()&&owner.Beast?.isInCombat()!=true)return;
        next=GameWorld.Now+delay*(tired?TIRED:1);
        if(!tired&&most>-1&&used>=most)
        {
            if(t.UsedUp){Leave();return;}
            tired=true;next=GameWorld.Now+delay*TIRED;
            // Java goes on with the beat in which it grew tired.
        }
        if(heals){Heal();return;}
        if(t.Skills.Any(s=>s.First&&Use(s))){used++;return;}
        if(Rnd.get(100)<chance&&Pick() is {} one&&Use(one))used++;
    }
    CubicSkill? Pick()
    {
        var all=t.Skills.Where(s=>!s.First).ToArray();if(all.Length==0)return null;
        if(t.Choice=="ORDERED")return all.FirstOrDefault(s=>s.Rate>=100||Rnd.get(100)<s.Rate);
        if(t.Choice=="WEIGHTED"&&all.Sum(s=>Math.Max(0,s.Rate)) is >0 and var sum)
        {
            int roll=Rnd.get(sum);
            foreach(var s in all)if(s.Rate>0&&(roll-=s.Rate)<0)return s;
        }
        return all[Rnd.get(all.Length)];
    }
    static double Off(Creature a,Creature b)=>a.calculateDistance3D(b);
    bool Fits(Creature on,CubicSkill s)=>(t.HpAbove is not {} hp||on.getCurrentHpPercent()>hp)&&(t.Range is not {} far||Off(owner,on)<=far)&&(!s.NeedsDebuff||on.Effects.getDebuffs().Any(b=>b.getSkill().Dispellable));
    void Heal()
    {
        if(Weakest() is not {} on||t.Skills.FirstOrDefault(s=>s.Id==4051&&Fits(on,s))?.Skill is not {} skill||on.getMaxHp()-on.getCurrentHp()<=skill.getPower())return;
        SkillEffects.Apply(skill,owner,on,0);owner.broadcastPacket(new MagicSkillUse(owner,on,skill.getId(),skill.getLevel(),0,0));used++;
    }
    /// <summary>Whoever in the party, companions included, has the smallest share of life left.</summary>
    Creature? Weakest()
    {
        var all=!owner.InOlympiad&&owner.getParty() is {} party&&!Duels.Alone(owner)?party.getMembers():[owner];
        return all.SelectMany(m=>m.Beast is {} pet?new Creature[]{m,pet}:[m]).Where(c=>!c.isDead()&&c.InstanceId==owner.InstanceId&&c.getCurrentHp()<c.getMaxHp()&&Off(owner,c)<=REACH).MinBy(c=>c.getCurrentHp()/c.getMaxHp());
    }
    /// <summary>What its owner fights: a monster that is after one of them, or somebody who may be fought here.</summary>
    Creature? Foe()
    {
        if(owner.Aim() is not {} on||on==owner||on==owner.Beast||on.isDead()||on.InstanceId!=owner.InstanceId||Off(owner,on)>REACH)return null;
        if(on is Npc n&&!n.isPlayable())return n.isAttackable()&&(n is FieldPrey?n.isInCombat():n.getAggroList().ContainsKey(owner)||owner.Beast is {} pet&&n.getAggroList().ContainsKey(pet))?n:null;
        if(on.asPlayer() is not {} foe||foe==owner)return null;
        if(owner.DuelId!=0)return foe.DuelId==owner.DuelId&&foe.isAutoAttackable(owner)?on:null;
        if(owner.InOlympiad)return foe.isAutoAttackable(owner)?on:null;
        // Fights between players leave no flag here, so whoever its owner may strike without holding a key is an enemy.
        return on is Player&&!owner.isInsideZone(ZoneId.PEACE)&&foe.isAutoAttackable(owner)?on:null;
    }
    bool Use(CubicSkill s)
    {
        if(s.Skill is not {} skill||(t.Target=="BY_SKILL"?s.Target:t.Target) switch{"HEAL"=>Weakest(),"MASTER"=>owner,_=>Foe()} is not {} on||on.isDead()||!Fits(on,s))return false;
        owner.broadcastPacket(new MagicSkillUse(owner,on,skill.getId(),skill.getLevel(),0,0));
        if(skill.isContinuous()||skill.hasEffectType(EffectType.DMG_OVER_TIME,EffectType.DMG_OVER_TIME_PERCENT))
        {
            if(skill.isBad()&&!Lands(on,skill))owner.sendPacket(M.YOUR_ATTACK_HAS_FAILED);else SkillEffects.Apply(skill,owner,on,0,true);
        }
        else if(skill.hasEffectType(EffectType.MAGICAL_ATTACK,EffectType.HP_DRAIN))
        {
            bool critical=Combat.MagicCritical(owner);double damage=Combat.Cubed(owner,on,skill,power,critical);
            if(skill.hasEffectType(EffectType.HP_DRAIN))owner.setCurrentHp(Math.Min(owner.getMaxHp(),owner.getCurrentHp()+.4*damage));
            else if(on.Effects.Modify("vengeanceMdam",0)>Rnd.get(100))return true;
            Combat.Break(on,damage);on.reduceCurrentHp(Java.Int(damage),owner,skill);
        }
        else if(skill.hasEffectType(EffectType.STUN,EffectType.ROOT,EffectType.PARALYZE)){if(Lands(on,skill))SkillEffects.Apply(skill,owner,on,0,true);}
        else if(skill.hasEffectType(EffectType.AGGRESSION))
        {
            if(!Lands(on,skill))return true;
            if(on is Npc hater&&hater.isAttackable())hater.addDamageHate(owner,0,(long)(150*skill.getPower()/(on.getLevel()+7)));
            SkillEffects.Apply(skill,owner,on,0,true);
        }
        else SkillEffects.Apply(skill,owner,on,0);
        return true;
    }
    /// <summary>calcCubicSkillSuccess.</summary>
    bool Lands(Creature on,Skill skill)
    {
        if(on.isInvul()&&skill.isBad())return false;
        if(skill.isDebuff()&&(skill.getPower()==-1||on.Stat("debuffImmunity")>0))return skill.getPower()==-1;
        if(SkillEffects.Mirrored(skill,on))return false;
        if(skill.ActivateRate is -1 or >99||skill.Basic=="NONE")return true;
        int stat=(int)(on is Npc n?n.T.Attribute(skill.Basic):on.BaseStat(skill.Basic));
        double rate=(skill.ActivateRate>0?skill.ActivateRate:skill.getPower())/Math.Max(.01,GearData.Bonus(skill.Basic,stat))*Traits.General(owner,on,skill.Trait,false)
            *(1+skill.LevelBonus/100)*(1+((skill.getMagicLevel()>0?skill.getMagicLevel():owner.getLevel())-on.getLevel())/100.0)*Combat.Attribute(owner,on,skill);
        return Rnd.get(100)<Math.Clamp(rate,skill.LeastChance,skill.MostChance);
    }
}
/// <summary>The cubics of one player, the oldest first.</summary>
internal sealed class CubicList(Player owner):IEnumerable<Cubic>
{
    readonly List<Cubic> all=[];
    public int size()=>all.Count;
    public bool isEmpty()=>all.Count==0;
    public Cubic? getById(int id)=>all.Find(c=>c.Id==id);
    public void remove(int id){if(getById(id) is {} c){c.Stop();all.Remove(c);}}
    internal void Add(Func<Cubic> make,int id)
    {
        if(getById(id)!=null)remove(id);
        else for(int most=Math.Max(1,Most());all.Count>=most;)remove(all[0].Id);
        all.Add(make());owner.Changed();
    }
    int Most()=>owner.Effects.Working("CubicMastery").Select(e=>e.Int("cubicCount",1)).DefaultIfEmpty(1).Max();
    void Stop(Func<Cubic,bool> which){var gone=all.Where(which).ToArray();foreach(var c in gone)remove(c.Id);if(gone.Length>0)owner.Changed();}
    public void stopAll()=>Stop(_=>true);
    public void stopByOthers()=>Stop(c=>c.FromOther);
    public IEnumerator<Cubic> GetEnumerator()=>all.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()=>GetEnumerator();
}
internal static class Cubics
{
    /// <summary>Levels above a hundred are enchantment steps; each seven of them share a row of the cubic's own table.</summary>
    internal static CubicTemplate? Template(EffectDef e,Skill skill)=>
        CubicTemplate.Of(e.Int("cubicId",-1),e.Int("cubicLvl",e.Int("cubicSkillLevel")) is >0 and var given?given:skill.Rank>100?(skill.Rank%100)/7+8:skill.getLevel());
    internal static void Call(Player from,Player on,Skill skill,EffectDef e)
    {
        if(on.isAlikeDead()||on.Watching!=null||on.isMounted()||Template(e,skill) is not {} t)return;
        on.getCubicList().Add(()=>new(on,t,e.Int("cubicPower"),e.Int("cubicDelay"),e.Int("cubicSkillChance"),e.Int("cubicMaxCount",-1),e.Int("cubicDuration"),on!=from),t.Id);
    }
}
