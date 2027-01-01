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
    public void startFollow(Creature who)=>setIntentionFollow(who);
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
        npc.setRunning();npc.Dismount();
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
        foreach(var near in World.getVisibleObjectsInRange<Npc>(npc,(int)(npc.T.Help*NpcStatMultipliersConfig.Of(npc.T.Kind,"help"))+(int)npc.getCollisionRadius()))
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
        if(npc.calculateDistance2D(who)>60+npc.getCollisionRadius())npc.MoveTo(who,60);
    }
    void Wander()
    {
        if(npc.Point==null||!npc.isRandomWalkingEnabled()||npc.isWalker()||npc.T.Kind is not ("Folk" or "Citizen")||npc.isMoving())return;
        // Friendly residents do not drift in the Java server unless a walking route is attached.
    }
    bool Hostile(Creature c)
    {
        if(c.isDead()||c.isInvul()&&c is Npc||c.isInvisible()||c==npc||c.asPlayer() is {} just&&(just.isSpawnProtected()||just.isTeleportProtected())||c is Player{Feigning:true} or Player{JustRisen:true}||npc.Effects.Has(EffectFlag.PASSIVE))return false;
        if(Math.Abs(npc.Z-c.Z)>400||!GeoEngine.getInstance().canSeeTarget(npc,c))return false;
        if(npc.Allied?.Contains(c.asPlayer()?.ObjectId??0)==true)return false;
        if(c is Player p)
        {
            if(!npc.isSeeThroughSilentMove()&&!npc.isRaid()&&(p.isAffectedBySkill(221)||p.Effects.Has(EffectFlag.SILENT_MOVE)))return false;
            if(npc.T.Kind is "Guard" or "FriendlyMob" or "Defender" or "FortCommander")return npc.T.Kind=="Defender"&&p.IsBesieger(npc)||p.getKarma()>0||Factions.Hunts(npc,p);
            return npc.isAggressive()&&!Meek&&!Sheltered(c);
        }
        return c.isSummon()&&npc.isAggressive()&&!Meek&&!Sheltered(c);
    }
    /// <summary>Whether the configuration keeps monsters from looking for prey in peaceful places.</summary>
    static bool Sheltered(Creature c)=>!NpcConfig.ALT_MOB_AGRO_IN_PEACEZONE&&c.isInsideZone(ZoneId.PEACE)&&c.isInsideZone(ZoneId.NO_PVP);
    bool Meek=>npc.Champion&&ChampionMonstersConfig.CHAMPION_PASSIVE;
    void Active()
    {
        if(GlobalAggro!=0)GlobalAggro+=GlobalAggro<0?1:-1;
        if(GlobalAggro>=0)
        {
            if(npc.T.Look is {Bold:true}&&npc.isAttackable())
            {
                Fakes.Forage(npc);
                if(npc.isDead()||!npc.Present||State!=Intention.ACTIVE)return;
            }
            else if(npc.isAggressive()||npc.T.Kind is "Guard" or "Defender")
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
                // Guards who keep the roads clean turn on monsters that attack by themselves.
                if(NpcConfig.GUARD_ATTACK_AGGRO_MOB&&npc.T.Kind=="Guard")foreach(var beast in World.getVisibleObjectsInRange<Npc>(npc,range))
                    if(beast.isMonster()&&beast.isAggressive()&&!beast.isDead()&&!beast.isInvul()&&npc.getHating(beast)==0&&Math.Abs(npc.Z-beast.Z)<=400&&GeoEngine.getInstance().canSeeTarget(npc,beast))npc.addDamageHate(beast,0,1);
                // Those who pass for players are prey like them.
                if(!Meek&&!npc.Effects.Has(EffectFlag.PASSIVE)&&GameWorld.Current.Guised.Count>0)foreach(var f in GameWorld.Current.Guised.ToArray())
                    if(f!=npc&&f.InstanceId==npc.InstanceId&&npc.calculateDistance3D(f)<=range&&!f.isDead()&&!f.isInvul()&&!f.isInvisible()&&f.isAutoAttackable(npc)&&npc.getHating(f)==0&&Math.Abs(npc.Z-f.Z)<=400&&GeoEngine.getInstance().canSeeTarget(npc,f))npc.addDamageHate(f,0,0);
            }
            if(npc.getMostHated() is {} hated&&!npc.isCoreAIDisabled())
            {
                if(npc.getHating(hated)+GlobalAggro>0){npc.setRunning();setIntentionAttack(hated);}
                return;
            }
        }
        if(!npc.canReturnToSpawnPoint()||npc.isMoving())return;
        // Some stay with those they killed.
        if(NpcConfig.ATTACKABLES_CAMP_PLAYER_CORPSES&&npc.Target is Player{Present:true} fallen&&fallen.isDead()&&npc.isInsideRadius2D(fallen.X,fallen.Y,0,1000))return;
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
                npc.MoveTo(x,y,npc.Beside(leader));
            }
            else if(Rnd.get(30)==0)Support();
        }
        else if(home!=null&&Rnd.get(30)==0&&npc.isRandomWalkingEnabled())
        {
            if(Support())return;
            int drift=NpcConfig.MAX_DRIFT_RANGE;
            // Without geodata it walks between points on the ground, or it would sink into every slope.
            if(home.Measured is {} known&&!npc.T.Flying&&!GeoEngine.getInstance().hasGeo(npc.X,npc.Y))
            {
                if(known.Stroll(npc,(int)(drift*1.42)) is {} spot)npc.MoveTo(spot.getX(),spot.getY(),spot.getZ());
                return;
            }
            for(int attempt=0;attempt<5;attempt++)
            {
                bool area=home.HasTerritory;
                int bx=area||npc.isInsideRadius2D(home.getX(),home.getY(),0,drift)?area?npc.X:home.getX():home.getX();
                int by=area?npc.Y:home.getY();
                int dx=Rnd.get(drift*2),dy=Rnd.get(dx,drift*2);
                dy=(int)Math.Sqrt((double)dy*dy-(double)dx*dx);
                int x=bx+dx-drift,y=by+dy-drift;
                if(!home.Allows(x,y))continue;
                var at=npc.T.Flying?new Location(x,y,npc.Z):Route.End(npc,x,y,npc.Z);
                if(area?home.Allows(at.getX(),at.getY()):double.Hypot((double)at.getX()-home.getX(),(double)at.getY()-home.getY())<=drift)npc.MoveTo(at.getX(),at.getY(),at.getZ());
                break;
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
    /// <summary>Whether the chase has led it too far from home (the AggroDistanceCheck keys).</summary>
    bool Strayed()
    {
        bool raid=npc.isRaid();
        if(!(raid?NpcConfig.AGGRO_DISTANCE_CHECK_RAIDS:NpcConfig.AGGRO_DISTANCE_CHECK_ENABLED)||npc.Point is not {} home||!npc.isMonster()||npc.isWalker()||npc.isGrandBoss()||npc.InstanceId!=0&&!NpcConfig.AGGRO_DISTANCE_CHECK_INSTANCES)return false;
        return !npc.isInsideRadius2D(home.getX(),home.getY(),0,raid?NpcConfig.AGGRO_DISTANCE_CHECK_RAID_RANGE:NpcConfig.AGGRO_DISTANCE_CHECK_RANGE)&&!(home.HasTerritory&&home.Allows(npc.X,npc.Y));
    }
    void BreakOff(Npc who)
    {
        if(NpcConfig.AGGRO_DISTANCE_CHECK_RESTORE_LIFE){who.setCurrentHp(who.getMaxHp());who.setCurrentMp(who.getMaxMp());}
        who.abortAttack();who.clearAggroList();who.setTarget(null);who.getAI().setIntentionActive();
        if(npc.Point is {} home)who.MoveTo(home.getX(),home.getY(),home.getZ());
    }
    void GiveUp()
    {
        bool fought=npc.isInCombat();
        npc.clearAggroList();setIntentionActive();if(npc.T.Look==null)npc.setWalking();else npc.Remount();
        if(npc.isMonster()&&npc.Point!=null&&npc.InstanceId==0&&fought)npc.teleToLocation(npc.Point.getLocation(),false);
    }
    void Attack(long now)
    {
        if(npc.isCoreAIDisabled())return;
        var target=npc.getMostHated();
        if(target==null){setIntentionActive();return;}
        if(Goal!=target){Goal=target;npc.setTarget(target);}
        if(now>attackDeadline){GiveUp();return;}
        if(Strayed()){BreakOff(npc);foreach(var m in npc.getMinionList().getSpawnedMinions().ToArray())BreakOff(m);return;}
        // Prey behind a wall must be reached first.
        if(!GeoEngine.getInstance().canSeeTarget(npc,target))
        {
            if(!npc.isMovementDisabled()&&npc.calculateDistance3D(target)<6000)npc.MoveTo(target);
            return;
        }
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
            npc.MoveTo(target,Math.Max(10,range-10));
            return;
        }
        if(npc.isMoving())npc.Halt();
        if(!npc.isAttackingNow()&&!npc.isAttackingDisabled())Combat.AutoAttack(npc,target);
        NextThink=Math.Min(NextThink,Math.Max(now+250,npc.AttackEnds));
    }
    bool SkillChance()=>Rnd.get(100)<Rnd.get(npc.T.MinSkillChance,npc.T.MaxSkillChance);
}

