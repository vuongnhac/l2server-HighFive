using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

internal enum Intention {IDLE,ACTIVE,REST,ATTACK,CAST,MOVE_TO,FOLLOW,PICK_UP,INTERACT}
internal class CreatureAI(Creature actor)
{
    protected readonly Creature Actor=actor;
    protected Intention State=Intention.IDLE;
    protected WorldObject? Goal;
    internal long FollowAt;
    public Intention getIntention()=>State;
    public WorldObject? getTarget()=>Goal;
    public virtual void setIntentionIdle(){State=Intention.IDLE;Goal=null;Actor.Halt();}
    public virtual void setIntentionActive(){if(State!=Intention.ACTIVE){State=Intention.ACTIVE;Goal=null;}}
    public virtual void setIntentionAttack(WorldObject? target)
    {
        if(target is not Creature)return;
        State=Intention.ATTACK;Goal=target;Actor.setTarget(target);
    }
    public virtual void setIntentionMoveTo(IPositionable to)
    {
        State=Intention.MOVE_TO;Goal=null;Actor.MoveTo(to.getX(),to.getY(),to.getZ());
    }
    public virtual void setIntentionFollow(WorldObject? who)
    {
        if(who==null)return;
        State=Intention.FOLLOW;Goal=who;FollowAt=0;
    }
    public virtual void setIntentionCast(Skill? skill,WorldObject? target)
    {
        if(skill==null||Actor.isDead())return;
        if(target!=null)Actor.setTarget(target);
        SkillCaster.Cast(Actor,skill);
    }
    public void notifyActionAggression(WorldObject? target,int hate)=>Aggression(target,hate);
    public void notifyActionDeath()=>Dead();
    internal virtual void Aggression(WorldObject? target,long hate){}
    internal virtual void Arrived()
    {
        if(State==Intention.MOVE_TO)State=Intention.ACTIVE;
    }
    internal virtual void Teleported(){}
    internal virtual void CastEnded(){}
    internal virtual void Dead(){State=Intention.IDLE;Goal=null;}
    internal virtual void Think(long now){}
}

/// <summary>Behaviour of attackable and town NPCs: aggro scan, hate, casting, chase, wandering, returning home.</summary>
internal sealed class NpcAI(Npc npc):CreatureAI(npc)
{
    const long AttackTimeout=120000;
    internal int GlobalAggro=-10;
    int chaosTime;
    long nextChaos,attackDeadline;
    internal long NextThink;
    static readonly Dictionary<int,Dictionary<string,List<Skill>>> scopes=[];

    public override void setIntentionActive()
    {
        if(npc.isDead())return;
        State=Intention.ACTIVE;Goal=null;
    }
    public override void setIntentionAttack(WorldObject? target)
    {
        if(target is not Creature||npc.isDead())return;
        attackDeadline=GameWorld.Now+AttackTimeout;
        base.setIntentionAttack(target);
        NextThink=Math.Min(NextThink,GameWorld.Now);
    }
    internal override void Aggression(WorldObject? target,long hate)
    {
        if(target is not Creature c||npc.isDead())return;
        npc.addDamageHate(c,0,hate);
        if(State!=Intention.ATTACK){npc.setRunning();setIntentionAttack(c);}
        Assist(c);
    }
    void Assist(Creature attacker)
    {
        if(npc.hasMinions())npc.getMinionList().onAssist(npc,attacker);
        if(npc.getLeader() is {} master&&master.hasMinions())master.getMinionList().onAssist(npc,attacker);
    }
    internal void Attacked(Creature? attacker,int damage)
    {
        if(attacker==null||npc.isDead()||!npc.isAttackable())return;
        attackDeadline=GameWorld.Now+AttackTimeout;
        if(GlobalAggro<0)GlobalAggro=0;
        npc.setRunning();
        if(!npc.isCoreAIDisabled())
        {
            if(State!=Intention.ATTACK)setIntentionAttack(attacker);
            else if(npc.getMostHated() is {} hated&&hated!=Goal)setIntentionAttack(hated);
        }
        if(npc.isMonster())Assist(attacker);
        CallFaction(attacker,damage);
    }
    void CallFaction(Creature attacker,int damage)
    {
        if(npc.T.Clans.Length==0||npc.T.Help<=0)return;
        long now=GameWorld.Now;
        foreach(var near in World.getVisibleObjectsInRange<Npc>(npc,npc.T.Help+(int)npc.getCollisionRadius()))
        {
            if(near.isDead()||!near.isAttackable()||Math.Abs(attacker.Z-near.Z)>600||now-near.SpawnTime<7000)continue;
            if(near.getAI().getIntention() is not (Intention.IDLE or Intention.ACTIVE)||!npc.isInMyClan(near))continue;
            if(attacker.isPlayable())
            {
                near.getAI().Aggression(attacker,Math.Max(1,(long)damage*30/(near.getLevel()+7)));
                GameWorld.Current.Events.FactionCall(near,npc,attacker.asPlayer(),attacker.isSummon());
            }
            else if(near.getAI().getIntention()!=Intention.ATTACK)
            {
                near.addDamageHate(attacker,0,Math.Max(1,npc.getHating(attacker)));near.getAI().setIntentionAttack(attacker);
            }
        }
    }
    internal override void Arrived()
    {
        bool walked=State==Intention.MOVE_TO;
        if(walked)State=Intention.ACTIVE;
        if(!npc.Present)return;
        WalkingManager.getInstance().onArrived(npc);
        if(walked||npc.isWalker())GameWorld.Current.Events.MoveFinished(npc);
    }
    internal override void CastEnded()
    {
        if(State==Intention.ATTACK||State==Intention.CAST)NextThink=Math.Min(NextThink,GameWorld.Now+300);
    }
    internal override void Think(long now)
    {
        if(now<NextThink||npc.isDead()||!npc.Present)return;
        NextThink=now+(State==Intention.ATTACK?500:1000);
        if(npc.isAfraid()||npc.isControlBlocked())return;
        if(State==Intention.FOLLOW){Follow();return;}
        if(npc.isCastingNow())return;
        if(npc.isAttackable())
        {
            if(State==Intention.ATTACK)Attack(now);
            else if(State==Intention.ACTIVE)Active();
        }
        else if(State==Intention.ACTIVE)Wander();
    }
    void Follow()
    {
        NextThink=GameWorld.Now+500;
        if(Goal is not {Present:true} who||who.InstanceId!=npc.InstanceId){setIntentionActive();return;}
        if(npc.calculateDistance2D(who)>60+npc.getCollisionRadius())npc.MoveTo(who.X,who.Y,who.Z,60);
    }
    void Wander()
    {
        if(npc.Point==null||!npc.isRandomWalkingEnabled()||npc.isWalker()||npc.T.Kind is not ("Folk" or "Citizen")||npc.isMoving())return;
        // Friendly residents do not drift in the Java server unless a walking route is attached.
    }
    bool Hostile(Creature c)
    {
        if(c.isDead()||c.isInvul()&&c is Npc||c.isInvisible()||c==npc)return false;
        if(Math.Abs(npc.Z-c.Z)>400)return false;
        if(c is Player p)
        {
            if(!npc.isSeeThroughSilentMove()&&!npc.isRaid()&&p.isAffectedBySkill(221))return false;
            if(npc.T.Kind is "Guard" or "FriendlyMob" or "Defender" or "FortCommander")return npc.T.Kind=="Defender"&&p.IsBesieger(npc)||p.getKarma()>0;
            return npc.isAggressive();
        }
        return c.isSummon()&&npc.isAggressive();
    }
    void Active()
    {
        if(GlobalAggro!=0)GlobalAggro+=GlobalAggro<0?1:-1;
        if(GlobalAggro>=0)
        {
            if(npc.isAggressive()||npc.T.Kind is "Guard" or "Defender")
            {
                int range=npc.getAggroRange();
                if(range<=0)range=500;
                foreach(var c in GameWorld.Current.PlayablesNear(npc,range))
                {
                    if(!Hostile(c)||npc.getHating(c)!=0)continue;
                    if(!GameWorld.Current.Events.AllowsHate(npc,c.asPlayer(),c.isSummon()))continue;
                    npc.addDamageHate(c,0,0);
                    if(npc.isDead()||!npc.Present||State!=Intention.ACTIVE)return;
                }
            }
            if(npc.getMostHated() is {} hated&&!npc.isCoreAIDisabled())
            {
                if(npc.getHating(hated)+GlobalAggro>0){npc.setRunning();setIntentionAttack(hated);}
                return;
            }
        }
        if(!npc.canReturnToSpawnPoint()||npc.isMoving())return;
        var home=npc.Point;
        if(!npc.isWalker()&&home!=null&&!home.Holds(npc)){npc.setWalking();npc.returnHome();return;}
        if(npc.getLeader() is {} leader&&!leader.isDead())
        {
            int offset=npc.isRaidMinion()?500:200;
            if(leader.isRunning())npc.setRunning();else npc.setWalking();
            if(npc.calculateDistance2D(leader)>offset)
            {
                int dx=Rnd.get(60,offset*2),dy=Rnd.get(dx,offset*2);
                dy=(int)Math.Sqrt((double)dy*dy-(double)dx*dx);
                int x=dx>offset+30?leader.X+dx-offset:leader.X-dx+30,y=dy>offset+30?leader.Y+dy-offset:leader.Y-dy+30;
                npc.MoveTo(x,y,leader.Z);
            }
            else if(Rnd.get(30)==0)Support();
        }
        else if(home!=null&&Rnd.get(30)==0&&npc.isRandomWalkingEnabled())
        {
            if(Support())return;
            const int drift=300;
            for(int attempt=0;attempt<5;attempt++)
            {
                bool area=home.HasTerritory;
                int bx=area||npc.isInsideRadius2D(home.getX(),home.getY(),0,drift)?area?npc.X:home.getX():home.getX();
                int by=area?npc.Y:home.getY();
                int dx=Rnd.get(drift*2),dy=Rnd.get(dx,drift*2);
                dy=(int)Math.Sqrt((double)dy*dy-(double)dx*dx);
                int x=bx+dx-drift,y=by+dy-drift;
                if(!home.Allows(x,y))continue;
                npc.MoveTo(x,y,npc.Z);break;
            }
        }
    }
    bool Support()
    {
        foreach(var skill in Scope("BUFF"))
            if(!npc.isAffectedBySkill(skill.getId())&&SkillCaster.checkUseConditions(npc,skill)){npc.setTarget(npc);npc.doCast(skill);return true;}
        return false;
    }
    /// <summary>Template skills by role, as the Java NPC loader assigns them.</summary>
    internal List<Skill> Scope(string name)
    {
        if(!scopes.TryGetValue(npc.T.Id,out var map))
        {
            scopes[npc.T.Id]=map=[];
            void Put(string key,Skill s){if(!map.TryGetValue(key,out var list))map[key]=list=[];list.Add(s);}
            foreach(var (id,level) in npc.T.SkillRows)
            {
                if(SkillData.getInstance().getSkill(id,level) is not {} s||s.isPassive())continue;
                string reach=s.getCastRange()<=150?"SHORT":"LONG";
                if(s.isSuicideAttack()){Put("SUICIDE",s);continue;}
                Put("GENERAL",s);
                if(s.isContinuous()){if(!s.isDebuff())Put("BUFF",s);else {Put("COT",s);Put(reach,s);}}
                else if(s.Has("DispelByCategory","DispelBySlot"))Put(reach,s);
                else if(s.Has("Heal","HealPercent"))Put("HEAL",s);
                else if(s.Has("PhysicalDamage","PhysicalDamageHpLink","MagicalDamage","DeathLink","HpDrain"))Put(reach,s);
                else if(s.Has("Sleep","Stun","Paralyze","Root")){Put("IMMOBILIZE",s);Put(reach,s);}
                else if(s.Has("Mute","Fear")){Put("COT",s);Put(reach,s);}
                else if(s.Has("DamOverTime","DamOverTimePercent"))Put(reach,s);
            }
        }
        return map.GetValueOrDefault(name)??[];
    }
    bool Fits(Skill skill,Creature target)
    {
        if(!SkillCaster.checkUseConditions(npc,skill))return false;
        if(skill.getAffectRange()>0&&skill.TargetsSelf)return npc.calculateDistance2D(target)<=skill.getAffectRange()+target.getCollisionRadius();
        return npc.calculateDistance2D(target)<=skill.getCastRange()+npc.getCollisionRadius()+target.getCollisionRadius();
    }
    /// <summary>Probability, HP and distance limits a template declares for its numbered skills.</summary>
    bool Permitted(Skill skill,Creature target)
    {
        var p=npc.Params;
        if(p.isEmpty())return true;
        bool declared=false;
        for(int slot=1;slot<=6;slot++)
        {
            string prefix="Skill0"+slot+"_";
            if(p.getObject<SkillHolder>(prefix+"ID")?.getSkillId()!=skill.getId())continue;
            declared=true;
            int chance=p.contains(prefix+"Probability")?p.getInt(prefix+"Probability")*100:10000;
            if(Rnd.get(10000)>=chance)continue;
            double hp=(p.getInt(prefix+"HPTarget",0)==1?target:npc).getCurrentHpPercent();
            if(hp>p.getInt(prefix+"HighHP",100)||hp<p.getInt(prefix+"LowHP",0))continue;
            if(p.getInt(prefix+"Check_Dist",0)==1)
            {
                int distance=(int)npc.calculateDistance2D(target);
                if(distance<p.getInt(prefix+"Dist_Min",0)||distance>=p.getInt(prefix+"Dist_Max",3000))continue;
            }
            return true;
        }
        return !declared;
    }
    bool TryCast(List<Skill> skills,Creature target)
    {
        if(skills.Count==0)return false;
        var skill=skills[Rnd.get(skills.Count)];
        if(!Fits(skill,target)||!Permitted(skill,target))return false;
        npc.Halt();npc.setTarget(target);npc.doCast(skill);
        return npc.isCastingNow();
    }
    Creature? Reconsider(bool random)
    {
        var options=npc.Hate.Values.Where(i=>i.Hate>0).Select(i=>i.getAttacker()).Where(c=>!c.isDead()&&c.Present&&c.InstanceId==npc.InstanceId).ToList();
        if(random&&options.Count>0)
        {
            var pick=options[Rnd.get(options.Count)];
            npc.addDamageHate(pick,0,npc.getHating(npc.getMostHated())+1);
            return pick;
        }
        return npc.getMostHated();
    }
    void GiveUp()
    {
        bool fought=npc.isInCombat();
        npc.clearAggroList();setIntentionActive();npc.setWalking();
        if(npc.isMonster()&&npc.Point!=null&&npc.InstanceId==0&&fought)npc.teleToLocation(npc.Point.getLocation(),false);
    }
    void Attack(long now)
    {
        if(npc.isCoreAIDisabled())return;
        var target=npc.getMostHated();
        if(target==null){setIntentionActive();return;}
        if(Goal!=target){Goal=target;npc.setTarget(target);}
        if(now>attackDeadline){GiveUp();return;}
        if(npc.T.AiType!="CORPSE"&&npc.getCurrentHpPercent()<30&&SkillChance()&&TryCast(Scope("SUICIDE"),target))return;
        if(npc.isRaid()||npc.isRaidMinion())
        {
            chaosTime++;
            bool change=false;
            if(npc.isGrandBoss())
            {
                if(chaosTime>NpcConfig.GRAND_CHAOS_TIME)
                {
                    double rate=100-npc.getCurrentHp()*300/npc.getMaxHp();
                    change=rate<=10?Rnd.get(100)<=10:Rnd.get(100)<=rate;
                }
            }
            else if(now>=nextChaos)
            {
                change=nextChaos>0&&Rnd.get(npc.isRaidMinion()?3:5)==0;
                nextChaos=now+(npc.isRaidMinion()?NpcConfig.MINION_CHAOS_TIME:NpcConfig.RAID_CHAOS_TIME)*1000L;
            }
            if(change&&Reconsider(true) is {} other){Goal=other;npc.setTarget(other);chaosTime=0;return;}
        }
        if(!npc.isMoving()&&SkillChance()||npc.T.AiType is "MAGE" or "HEALER")
        {
            var heals=Scope("HEAL");
            if(heals.Count>0)
            {
                var heal=heals[Rnd.get(heals.Count)];
                Creature patient=npc.getLeader() is {} lead&&!lead.isDead()&&lead.getCurrentHpPercent()<npc.getCurrentHpPercent()&&!heal.TargetsSelf?lead:npc;
                if(Rnd.get(100)<(100-patient.getCurrentHpPercent())*1.5&&SkillCaster.checkUseConditions(npc,heal))
                {
                    npc.Halt();npc.setTarget(patient);npc.doCast(heal);npc.setTarget(target);
                    if(npc.isCastingNow())return;
                }
            }
            if(Support())return;
            if(target.isMoving()&&TryCast(Scope("IMMOBILIZE"),target))return;
            if(target.isCastingNow()&&TryCast(Scope("COT"),target))return;
            if(npc.calculateDistance2D(target)<=150&&TryCast(Scope("SHORT"),target))return;
            if(TryCast(Scope("LONG"),target)||TryCast(Scope("GENERAL"),target))return;
        }
        int collision=(int)(npc.getCollisionRadius()+target.getCollisionRadius());
        int range=(npc.T.AiType=="ARCHER"?850:npc.T.Range)+collision;
        double distance=npc.calculateDistance2D(target);
        if(distance>range*(npc.isMoving()?2:1)||Math.Abs(npc.Z-target.Z)>300+npc.getCollisionHeight())
        {
            if(npc.isMovementDisabled()){if(npc.isRooted()||npc.isImmobilized()||!npc.T.CanMove)Goal=Reconsider(false);return;}
            npc.MoveTo(target.X,target.Y,target.Z,Math.Max(10,range-10));
            return;
        }
        if(npc.isMoving())npc.Halt();
        if(!npc.isAttackingNow()&&!npc.isAttackingDisabled())Combat.AutoAttack(npc,target);
        NextThink=Math.Min(NextThink,Math.Max(now+250,npc.AttackEnds));
    }
    bool SkillChance()=>Rnd.get(100)<Rnd.get(npc.T.MinSkillChance,npc.T.MaxSkillChance);
}

/// <summary>Physical and magical damage, following Formulas.java for template stats.</summary>
internal static class Combat
{
    internal static double Physical(Creature from,Creature to,Skill? skill,bool critical)
    {
        double facing=from.isBehind(to)?1.2:1;
        double power=from.getPAtk()*(from.Boost.Soul?2:1)+(skill?.getPower()??0);
        double damage=critical?2*power*77/to.getPDef():76*power*facing/to.getPDef();
        damage*=Attribute(from,to,skill)*(1+(Rnd.nextDouble()*2-1)*.1);
        return Math.Max(1,damage);
    }
    /// <summary>Blows fed by energy charges carry their own power; the charges they burn add a fifth each after the first.</summary>
    internal static double Energy(Creature from,Creature to,Skill skill,double power)=>
        Math.Max(1,(from.getPAtk()+power)*(from.Boost.Soul?2:1)*(1+Math.Max(0,skill.Charges-1)*.2)*77/to.getPDef()*Attribute(from,to,skill));
    internal static double Magical(Creature from,Creature to,Skill skill,bool critical)
    {
        double damage=91*Math.Sqrt(Math.Max(1,from.getMAtk())*from.Boost.Spirit)/to.getMDef()*skill.getPower();
        if(critical)damage*=from.isPlayer()&&to.isPlayer()?2.5:3;
        return Math.Max(1,damage*Attribute(from,to,skill));
    }
    static double Attribute(Creature from,Creature to,Skill? skill)=>skill==null||skill.AttributeType=="NONE"?1:
        Math.Clamp(1+(skill.AttributeValue-to.Stat(skill.AttributeType.ToLowerInvariant()+"Res"))/500.0,.7,1.7);
    internal static void AutoAttack(Creature from,Creature to)
    {
        var player=from as Player;
        if(player!=null&&!Shots.Draw(player)){player.Session.Halt();return;}
        int interval=(int)Math.Clamp(500000.0/from.getPAtkSpd(),200,5000);
        from.AttackEnds=GameWorld.Now+interval+(player==null?0:Shots.Pause(player));
        from.Heading=from.calculateHeadingTo(to);
        var summon=from as Summon;
        bool critical=player==null&&summon==null?Rnd.get(100)<4:Shots.Critical(from.Stat("critRate"));
        bool soul=player!=null?Shots.Spend(player,Shots.SOUL):summon!=null&&BeastShots.Spend(summon,Shots.SOUL);
        from.Boost=(soul,1);int damage=(int)Physical(from,to,null,critical);from.Boost=(false,1);
        from.broadcastPacket(new RawPacket(Packet(51,from.ObjectId,to.ObjectId,damage,(byte)((critical?32:0)|(player==null?soul?16:0:Shots.Mark(player,soul))),from.X,from.Y,from.Z,(short)0,to.X,to.Y,to.Z)));
        ThreadPool.schedule(()=>
        {
            if(from.isDead()||!from.Present||to.isDead()||!to.Present||from.InstanceId!=to.InstanceId)return;
            from.Effects.OnDamageDealt(to,damage);
            summon?.Report(to,damage,critical);
            to.reduceCurrentHp(damage,from,null);
            if(player!=null)Shots.Struck(player,to,critical);
        },interval/2);
        if(player!=null)Shots.Recharge(player,true,false);else if(summon!=null)BeastShots.Recharge(summon.Owner,true,false);
    }
}
