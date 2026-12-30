using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

/// <summary>A tamed animal that follows its owner, eats their food and shares its blessings.</summary>
internal sealed class TamedBeast:Npc
{
    const int MAX_DURATION=1200000,DURATION_CHECK_INTERVAL=60000,DURATION_INCREASE_INTERVAL=20000,BUFF_INTERVAL=5000,MAX_DISTANCE_FROM_OWNER=2000;
    readonly bool freya;
    readonly List<Skill> gifts=[];
    readonly ScheduledFuture durationTask;
    ScheduledFuture? buffTask;
    Player? owner;
    string? ownName;
    int remaining=MAX_DURATION,food;
    public TamedBeast(int id,Player owner,int food,int x,int y,int z,bool freya):base(NpcData.getInstance().getTemplate(id)!)
    {
        this.freya=freya;this.food=food;InstanceId=owner.InstanceId;
        durationTask=ThreadPool.scheduleAtFixedRate(CheckDuration,DURATION_CHECK_INTERVAL,DURATION_CHECK_INTERVAL);
        Summoned=true;
        spawnMe(x,y,z);
        setOwner(owner);
        if(freya)getAI().setIntentionFollow(owner);
    }
    public override string getName()=>ownName??base.getName();
    protected override string ShownName=>ownName??"";
    public void setName(string value){ownName=value;if(Present)broadcastInfo();}
    public override bool isAttackable()=>!freya;
    public override Player? getOwner()=>owner;
    public bool isFreyaBeast()=>freya;
    public int getFoodType()=>food;
    public int getRemainingTime()=>remaining;
    public void setRemainingTime(int ms)=>remaining=ms;
    public void onReceiveFood()=>remaining=Math.Min(MAX_DURATION,remaining+DURATION_INCREASE_INTERVAL);
    public void setOwner(Player? p)
    {
        if(p==null){deleteMe();return;}
        owner=p;setTitle(p.getName());
        p.TrainedBeasts.Add(this);
        getAI().setIntentionFollow(p);
        if(freya)return;
        buffTask?.cancel(false);
        buffTask=ThreadPool.scheduleAtFixedRate(CheckOwnerBuffs,BUFF_INTERVAL,BUFF_INTERVAL);
    }
    public void addBeastSkill(Skill s)=>gifts.Add(s);
    public void castBeastSkills()
    {
        if(owner==null)return;
        int delay=100;
        foreach(var s in gifts){ThreadPool.schedule(()=>CastAndFollow(s,owner),delay);delay+=100+s.getHitTime();}
        ThreadPool.schedule(()=>{if(owner!=null&&!Removed)getAI().setIntentionFollow(owner);},delay);
    }
    void CastAndFollow(Skill? s,Creature? target)
    {
        if(s==null||target==null||Removed||isDead())return;
        stopMove(null);getAI().setIntentionIdle();setTarget(target);doCast(s);
        getAI().setIntentionFollow(owner);
    }
    void CheckDuration()
    {
        if(owner==null){deleteMe();return;}
        if(freya)
        {
            if(owner.destroyItemByItemId(ItemProcessType.DESTROY,food,1,this,false))broadcastPacket(new SocialAction(ObjectId,3));
            else deleteMe();
            return;
        }
        remaining-=DURATION_CHECK_INTERVAL;
        int item=food switch{2188=>6643,2189=>6644,_=>0};
        if(item>0&&owner.getInventory().getItemByItemId(item)!=null)
        {
            var before=owner.getTarget();
            owner.setTarget(this);SkillCaster.triggerCast(owner,this,SkillData.getInstance().getSkill(food,1));
            GameWorld.Current.Events.SkillSeen(owner,SkillData.getInstance().getSkill(food,1)!,[this]);
            owner.setTarget(before);
        }
        // Without food only a freshly spawned beast lingers, for up to five minutes.
        else if(remaining<MAX_DURATION-300000)remaining=-1;
        if(remaining<=0)deleteMe();
    }
    void CheckOwnerBuffs()
    {
        if(owner==null||!owner.isOnline()){deleteMe();return;}
        if(!isInsideRadius3D(owner,MAX_DISTANCE_FROM_OWNER)){getAI().setIntentionFollow(owner);return;}
        if(owner.isDead()||isCastingNow())return;
        var buffs=getAllSkills().Where(s=>s.isContinuous()&&!s.isDebuff()).ToArray();
        if(buffs.Length>0&&buffs.Length*2/3>buffs.Count(s=>owner.isAffectedBySkill(s.getId())))CastAndFollow(buffs[Rnd.get(buffs.Length)],owner);
        getAI().setIntentionFollow(owner);
    }
    internal void onOwnerGotAttacked(Creature? attacker)
    {
        if(owner==null||!owner.isOnline()){deleteMe();return;}
        if(!owner.isInsideRadius3D(this,MAX_DISTANCE_FROM_OWNER)){getAI().setIntentionFollow(owner);return;}
        if(owner.isDead()||freya||isCastingNow())return;
        double ratio=owner.getCurrentHp()/owner.getMaxHp();
        if(ratio>=.8)
        {
            foreach(var s in getAllSkills().ToArray())
                if(s.isDebuff()&&Rnd.get(3)<1&&attacker?.isAffectedBySkill(s.getId())==true)CastAndFollow(s,attacker);
        }
        else if(ratio<.5)
        {
            int chance=ratio<.25?2:1;
            foreach(var s in getAllSkills().ToArray())
                if(Rnd.get(5)<chance&&s.hasEffectType(EffectType.CPHEAL,EffectType.HEAL,EffectType.MANAHEAL_BY_LEVEL,EffectType.MANAHEAL_PERCENT))CastAndFollow(s,owner);
        }
    }
    void Release()
    {
        buffTask?.cancel(false);buffTask=null;durationTask.cancel(false);
        owner?.TrainedBeasts.Remove(this);owner=null;food=0;remaining=0;
    }
    public override bool doDie(Creature? killer){if(!base.doDie(killer))return false;Release();return true;}
    public override bool deleteMe(){Release();return base.deleteMe();}
}
/// <summary>Hidden trap: invisible until someone notices it or steps within reach.</summary>
internal sealed class TrapNpc:Npc
{
    const int TICK=1000,REACH=150;
    readonly HashSet<Player> noticed=[];
    readonly SkillHolder? skill;
    ScheduledFuture? watch;
    bool triggered;
    public TrapNpc(Species species):base(species)
    {
        skill=species.getParameters().getSkillHolder("trap_skill");
        if(skill!=null)watch=ThreadPool.scheduleAtFixedRate(Look,TICK,TICK);
    }
    public override bool isTrap()=>true;
    public override bool isAttackable()=>false;
    public bool isTriggered()=>triggered;
    public Skill? getSkill()=>skill?.getSkill();
    internal override bool ShownTo(Player p)=>triggered||noticed.Contains(p);
    public void setDetected(Player by){if(noticed.Add(by)&&Present)broadcastInfo();}
    void Look()
    {
        if(triggered||!Present)return;
        var victim=World.getVisibleObjectsInRange<Creature>(this,REACH+100).FirstOrDefault(c=>c.isPlayable()&&!c.isDead()&&c.isInsideRadius2D(this,REACH));
        if(victim!=null)triggerTrap(victim);
    }
    public void triggerTrap(Creature target)
    {
        watch?.cancel(false);watch=null;triggered=true;broadcastInfo();setTarget(target);
        ThreadPool.schedule(()=>
        {
            if(!Present)return;
            var s=getSkill()!;doCast(s);ThreadPool.schedule(()=>deleteMe(),s.getHitTime()+300);
        },500);
    }
    public override bool deleteMe(){watch?.cancel(false);watch=null;return base.deleteMe();}
}
