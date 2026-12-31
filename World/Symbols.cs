using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>The likeness of a player that draws the enemies near it to itself (Decoy).</summary>
internal sealed class DecoyNpc(Species species,Player owner):Npc(species)
{
    const int FIRST=2000,EVERY=5000;
    ScheduledFuture? taunts;
    internal static void Make(Player p,Species of,int stay)
    {
        var d=new DecoyNpc(of,p){InstanceId=p.InstanceId,Heading=p.Heading};
        d.setCurrentHp(d.getMaxHp());d.setCurrentMp(d.getMaxMp());d.setSummoner(p);p.Decoy=d;d.spawnMe(p.X,p.Y,p.Z);d.scheduleDespawn(stay);
        if(of.getParameters().getSkillHolder("decoy_skill")?.getSkill() is {} taunt)d.taunts=ThreadPool.scheduleAtFixedRate(()=>{if(d.Present&&!d.isDead()){d.setTarget(d);d.doCast(taunt);}},FIRST,EVERY);
    }
    public override Player? asPlayer()=>owner;
    public override Player? getOwner()=>owner;
    public override bool isAttackable()=>false;
    public override bool isMonster()=>false;
    public override bool isAutoAttackable(Creature? by)=>by?.asPlayer()!=owner&&owner.isAutoAttackable(by);
    internal override IEnumerable<byte[]> Appearance(Player viewer){if(owner.Session.Portrait(this) is {} look)yield return look;}
    public override bool doDie(Creature? killer){if(!base.doDie(killer))return false;End();return true;}
    public override bool deleteMe(){End();return base.deleteMe();}
    void End(){taunts?.cancel(false);taunts=null;if(owner.Decoy==this)owner.Decoy=null;}
}
/// <summary>
/// A symbol laid on the ground (EffectPoint). The original server only shows it: its source has "Implement proper signet skills" as a thing to do.
/// Here it works by its own data: every few seconds the skill it is made for reaches those around it.
/// </summary>
internal sealed class SymbolNpc(Species species,Player owner):Npc(species)
{
    ScheduledFuture? beats;
    internal static void Lay(Player p,Species of,Location at)
    {
        var data=of.getParameters();int stay=data.getInt("despawn_time",20),beat=Math.Max(1,data.getInt("skill_delay",2));
        var s=new SymbolNpc(of,p){InstanceId=p.InstanceId,Heading=p.Heading};s.setInvul(true);s.setSummoner(p);s.spawnMe(at.getX(),at.getY(),at.getZ());s.scheduleDespawn(stay*1000L);
        if(data.getSkillHolder("union_skill")?.getSkill() is {} skill)s.beats=ThreadPool.scheduleAtFixedRate(()=>s.Work(skill),beat*1000,beat*1000);
    }
    public override Player? asPlayer()=>owner;
    public override Player? getOwner()=>owner;
    public override bool isAttackable()=>false;
    public override bool isAutoAttackable(Creature? by)=>false;
    /// <summary>What strengthens is for the friends of whoever laid it, everything else for the foes.</summary>
    internal static bool Kind(Skill s)=>s.isContinuous()&&!s.isDebuff();
    void Work(Skill skill)
    {
        if(!Present)return;
        if(owner.Leaving||!owner.Present){deleteMe();return;}
        int range=skill.getAffectRange();bool kind=Kind(skill);
        var hits=World.getVisibleObjectsInRange<Creature>(this,range).Concat(owner.Session.Field(this,range)).Where(c=>!c.isDead()&&c.InstanceId==InstanceId&&c is not (SymbolNpc or Door)
            &&(kind?c.isPlayable()&&Outlaws.Friend(owner,c):Outlaws.Foe(owner,c)&&!(c is Npc n&&!n.IsEnemy&&!n.isAttackable()))&&GeoEngine.getInstance().canSeeTarget(X,Y,Z,c.X,c.Y,c.Z,InstanceId)).Distinct().ToList();
        if(hits.Count==0)return;
        broadcastPacket(new MagicSkillLaunched(this,skill.getId(),skill.getLevel(),hits));
        foreach(var c in hits)
        {
            skill.applyEffects(owner,c);
            if(kind)continue;
            if(c is Npc n&&!n.isPlayable()&&!n.isDead())n.addDamageHate(owner,0,1);
            if(c.isPlayable())owner.updatePvPStatus(c);
        }
    }
    public override bool deleteMe(){beats?.cancel(false);beats=null;return base.deleteMe();}
}
