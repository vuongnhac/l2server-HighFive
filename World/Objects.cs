using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

internal interface IPositionable
{
    int getX();int getY();int getZ();int getHeading();
    Location getLocation();
}
internal sealed class Location:IPositionable
{
    int x,y,z,heading,instance;
    public Location(int x,int y,int z,int heading=0,int instance=0){this.x=x;this.y=y;this.z=z;this.heading=heading;this.instance=instance;}
    public Location(IPositionable at):this(at.getX(),at.getY(),at.getZ(),at.getHeading()){}
    public int getX()=>x;
    public int getY()=>y;
    public int getZ()=>z;
    public int getHeading()=>heading;
    public int getInstanceId()=>instance;
    public void setXYZ(int a,int b,int c){x=a;y=b;z=c;}
    public void setX(int v)=>x=v;
    public void setY(int v)=>y=v;
    public void setZ(int v)=>z=v;
    public void setHeading(int v)=>heading=v;
    public void setInstanceId(int v)=>instance=v;
    public Location getLocation()=>this;
    public Location clone()=>new(x,y,z,heading,instance);
    public double calculateDistance2D(IPositionable o)=>LocationUtil.Distance(this,o,false);
    public double calculateDistance3D(IPositionable o)=>LocationUtil.Distance(this,o,true);
    public static implicit operator HighFiveQuests.Location(Location l)=>new(l.x,l.y,l.z,l.heading);
    public static implicit operator Location(HighFiveQuests.Location l)=>new(l.X,l.Y,l.Z,l.Heading);
    public override bool Equals(object? o)=>o is Location l&&(l.x,l.y,l.z,l.heading,l.instance)==(x,y,z,heading,instance);
    public override int GetHashCode()=>HashCode.Combine(x,y,z,heading,instance);
    public override string ToString()=>$"[{x}, {y}, {z}, {heading}, {instance}]";
}
internal static class LocationUtil
{
    public static double Distance(IPositionable a,IPositionable b,bool z)=>Distance(a,b.getX(),b.getY(),b.getZ(),z);
    public static double Distance(IPositionable a,int x,int y,int z,bool useZ)
        =>double.Hypot(double.Hypot((double)a.getX()-x,(double)a.getY()-y),useZ?(double)a.getZ()-z:0);
    public static double calculateDistance(IPositionable a,IPositionable b,bool z,bool squared){double d=Distance(a,b,z);return squared?d*d:d;}
    public static bool checkIfInRange(int range,WorldObject? a,WorldObject? b,bool includeZ)
    {
        if(a==null||b==null||a.getInstanceId()!=b.getInstanceId())return false;
        if(range==-1)return true;
        double radius=(a as Creature)?.getCollisionRadius()??0;
        radius+=(b as Creature)?.getCollisionRadius()??0;
        return Distance(a,b,includeZ)<=range+radius;
    }
    public static int calculateHeadingFrom(IPositionable from,IPositionable to)=>calculateHeadingFrom(from.getX(),from.getY(),to.getX(),to.getY());
    public static int calculateHeadingFrom(int x,int y,int tx,int ty)=>calculateHeadingFrom(tx-x,ty-y);
    public static int calculateHeadingFrom(double dx,double dy)
    {
        double angle=Math.Atan2(dy,dx)*180/Math.PI;
        if(angle<0)angle+=360;
        return (int)(angle*182.044444444);
    }
    public static double calculateAngleFrom(IPositionable a,IPositionable b)
    {
        double angle=Math.Atan2((double)b.getY()-a.getY(),(double)b.getX()-a.getX())*180/Math.PI;
        return angle<0?angle+360:angle;
    }
    public static double convertHeadingToDegree(int heading)=>heading/182.044444444;
}

internal abstract class WorldObject:IPositionable
{
    internal int ObjectId,X,Y,Z,Heading,InstanceId;
    /// <summary>True while the object is registered in the world and visible to others.</summary>
    internal bool Present;
    bool invisible;
    public int getObjectId()=>ObjectId;
    public virtual int getId()=>0;
    public virtual string getName()=>"";
    public int getX()=>X;
    public int getY()=>Y;
    public int getZ()=>Z;
    public int getHeading()=>Heading;
    public void setHeading(int v)=>Heading=v;
    public Location getLocation()=>new(X,Y,Z,Heading,InstanceId);
    public virtual void setLocation(Location l){setXYZ(l.getX(),l.getY(),l.getZ());Heading=l.getHeading();}
    public virtual void setXYZ(int x,int y,int z){X=x;Y=y;Z=z;GameWorld.Current.Moved(this);}
    public int getInstanceId()=>InstanceId;
    public bool isInInstance()=>InstanceId>0;
    public virtual void setInstanceId(int id)=>InstanceId=id;
    public void setInstanceById(int id)=>setInstanceId(id);
    public WorldInstance? getWorldInstance()=>InstanceManager.getInstance().getInstance(InstanceId);
    public virtual bool isInvisible()=>invisible;
    public virtual void setInvisible(bool v)
    {
        if(invisible==v)return;
        invisible=v;
        if(Present)GameWorld.Current.Refresh(this);
    }
    public bool isVisibleFor(Player p)=>!isInvisible()||p==this;
    public bool isSpawned()=>Present;
    public virtual bool isCreature()=>false;
    public virtual bool isPlayer()=>false;
    public virtual bool isPlayable()=>false;
    public virtual bool isNpc()=>false;
    public virtual bool isMonster()=>false;
    public virtual bool isAttackable()=>false;
    public virtual bool isSummon()=>false;
    public virtual bool isPet()=>false;
    public virtual bool isServitor()=>false;
    public virtual bool isTrap()=>false;
    public virtual bool isDoor()=>false;
    public Creature? asCreature()=>this as Creature;
    public virtual Player? asPlayer()=>this as Player;
    public Npc? asNpc()=>this as Npc;
    public Npc? asSummon()=>isSummon()?this as Npc:null;
    public Npc? asAttackable()=>this as Npc;
    public Npc? asMonster()=>isMonster()?this as Npc:null;
    public Creature? asPlayable()=>isPlayable()?this as Creature:null;
    public Door? asDoor()=>this as Door;
    public double calculateDistance2D(IPositionable o)=>LocationUtil.Distance(this,o,false);
    public double calculateDistance3D(IPositionable o)=>LocationUtil.Distance(this,o,true);
    public double calculateDistance2D(int x,int y,int z)=>LocationUtil.Distance(this,x,y,z,false);
    public double calculateDistance3D(int x,int y,int z)=>LocationUtil.Distance(this,x,y,z,true);
    public bool isInsideRadius2D(IPositionable o,int radius)=>calculateDistance2D(o)<radius;
    public bool isInsideRadius3D(IPositionable o,int radius)=>calculateDistance3D(o)<radius;
    public bool isInsideRadius2D(int x,int y,int z,int radius)=>calculateDistance2D(x,y,z)<radius;
    public bool isInsideRadius3D(int x,int y,int z,int radius)=>calculateDistance3D(x,y,z)<radius;
    public double calculateDirectionTo(IPositionable o)=>LocationUtil.calculateAngleFrom(this,o);
    public int calculateHeadingTo(IPositionable o)=>LocationUtil.calculateHeadingFrom(this,o);
    /// <summary>Java compares the 3x3 block of 2048-unit world regions around each object.</summary>
    public bool isInSurroundingRegion(WorldObject? o)=>o!=null&&Math.Abs((X>>11)-(o.X>>11))<=1&&Math.Abs((Y>>11)-(o.Y>>11))<=1;
    public bool isInsideZone(ZoneId zone)=>ZoneManager.getInstance().Inside(this,zone);
    public virtual bool decayMe(){GameWorld.Current.Remove(this);return true;}
    public virtual bool deleteMe(){decayMe();return true;}
    public virtual bool spawnMe(){GameWorld.Current.Add(this);return true;}
    public virtual bool spawnMe(int x,int y,int z){X=x;Y=y;Z=z;return spawnMe();}
    /// <summary>Packets that show this object to an approaching player.</summary>
    internal abstract IEnumerable<byte[]> Appearance(Player viewer);
    public override string ToString()=>$"{GetType().Name}:{getName()}[{ObjectId}]";
}

internal abstract class Creature:WorldObject
{
    double hp,mp;
    bool dead;
    internal readonly EffectList Effects;
    internal readonly Dictionary<int,Skill> Skills=[];
    readonly Dictionary<int,long> disabled=[];
    bool allDisabled,invulnerable,immobile,overloaded;
    bool undying;
    internal WorldObject? Target;
    internal long CastEnds,AttackEnds,ParalyzedUntil;
    /// <summary>When the blow is over that used up a soulshot and the next one is loaded, 0 for never.</summary>
    internal long ReloadAt;
    /// <summary>When the last hit of the present swing lands.</summary>
    internal long StrikesUntil;
    internal Skill? Casting;
    internal ScheduledFuture? CastTask;
    /// <summary>Whether the skill being cast has left the caster's hands.</summary>
    internal bool Launched;
    /// <summary>Lets go of everything a channelled skill holds.</summary>
    internal Action? Unchannel;
    /// <summary>Who channels which force into this creature.</summary>
    internal readonly Dictionary<int,HashSet<Creature>> Channellers=[];
    internal bool Running;
    internal Location? Destination;
    internal double StepX,StepY;
    internal long MovedAt;
    internal CreatureAI? Brain;
    protected Creature(){Effects=new(this);}

    public abstract int getLevel();
    public abstract double BaseStat(string stat);
    public abstract double getCollisionRadius();
    public virtual double getCollisionHeight()=>20;
    /// <summary>Base value after passive skills, buffs and debuffs.</summary>
    public virtual double Stat(string stat)=>Effects.Modify(stat,BaseStat(stat));
    public int getMaxHp()=>Math.Max(1,Java.Int(Stat("maxHp")));
    public int getMaxMp()=>Math.Max(0,Java.Int(Stat("maxMp")));
    /// <summary>What charged shots do to the blow or spell being worked out: soulshots double, spiritshots multiply magic power by 2 or 4.</summary>
    internal (bool Soul,int Spirit) Boost=(false,1);
    /// <summary>The harm of blows that are struck but have not landed yet.</summary>
    internal long Coming;
    public int getPAtk()=>Java.Int(Math.Min(Stat("pAtk"),PlayerConfig.MAX_PATK));
    public int getMAtk()=>Java.Int(Math.Min(Stat("mAtk"),PlayerConfig.MAX_MATK));
    public int getPDef()=>Math.Max(1,Java.Int(Stat("pDef")));
    public int getMDef()=>Math.Max(1,Java.Int(Stat("mDef")));
    public int getPAtkSpd()=>Math.Max(1,Java.Int(StatCaps.Of("pAtkSpd",Stat("pAtkSpd"),isPlayer(),isGM())));
    public int getMAtkSpd()=>Math.Max(1,Java.Int(StatCaps.Of("mAtkSpd",Stat("mAtkSpd"),isPlayer(),isGM())));
    public double getRunSpeed()=>StatCaps.Of("runSpd",Stat("runSpd")+Boosted,isPlayer(),isGM());
    /// <summary>Whatever changes the speed changes it for running and walking alike (Java MOVE_SPEED).</summary>
    public double getWalkSpeed()=>StatCaps.Of("runSpd",Effects.Modify("runSpd",BaseStat("walkSpd"))+Boosted,isPlayer(),isGM());
    /// <summary>What the configuration gives every player in speed.</summary>
    int Boosted=>isPlayer()?PlayerConfig.RUN_SPD_BOOST:0;
    public virtual double getMoveSpeed()=>Running?getRunSpeed():getWalkSpeed();
    public virtual double getCurrentHp()=>hp;
    public virtual double getCurrentMp()=>mp;
    public double getCurrentHpPercent()=>100*getCurrentHp()/getMaxHp();
    public virtual void setCurrentHp(double value){hp=Math.Clamp(value,0,getMaxHp());broadcastStatusUpdate();}
    public virtual void setCurrentMp(double value)=>mp=Math.Clamp(value,0,getMaxMp());
    public void setCurrentHpMp(double newHp,double newMp){setCurrentMp(newMp);setCurrentHp(newHp);}
    public Creature getStatus()=>this;
    public virtual void broadcastStatusUpdate()
    {
        if(Present)broadcastPacket(new RawPacket(Packet(24,ObjectId,2,9,(int)getCurrentHp(),10,getMaxHp())));
    }
    public virtual bool isDead()=>dead;
    public void setDead(bool v)=>dead=v;
    public override bool isCreature()=>true;
    public virtual bool isInvul()=>invulnerable||Effects.Has(EffectFlag.INVUL);
    public void setInvul(bool v)=>invulnerable=v;
    public bool isUndying()=>undying;
    public void setUndying(bool v)=>undying=v;
    public bool isImmobilized()=>immobile;
    public virtual void setImmobilized(bool v){immobile=v;if(v)Halt();}
    public void setOverloaded(bool v)=>overloaded=v;
    public bool isParalyzed()=>ParalyzedUntil>GameWorld.Now||Effects.Has(EffectFlag.PARALYZED);
    public void setParalyzed(bool v)=>ParalyzedUntil=v?long.MaxValue:0;
    public bool isStunned()=>Effects.Has(EffectFlag.STUNNED);
    public bool isRooted()=>Effects.Has(EffectFlag.ROOTED);
    public bool isAfraid()=>Effects.Has(EffectFlag.FEAR);
    public bool isMuted()=>Effects.Has(EffectFlag.MUTED);
    public bool isPhysicalMuted()=>Effects.Has(EffectFlag.PSYCHICAL_MUTED);
    public bool isControlBlocked()=>isStunned()||isParalyzed()||Effects.Has(EffectFlag.SLEEP);
    public virtual bool isMovementDisabled()=>isControlBlocked()||isRooted()||immobile||overloaded||isDead()||getRunSpeed()<=0;
    public bool isAttackingNow()=>AttackEnds>GameWorld.Now;
    public bool isAttackingDisabled()=>isControlBlocked()||Effects.Has(EffectFlag.FEAR)||Effects.Has(EffectFlag.DISARMED);
    public bool isCastingNow()=>CastEnds>GameWorld.Now;
    public bool isMoving()=>Destination!=null;
    public bool isRunning()=>Running;
    public virtual void setRunning()
    {
        if(Running)return;
        Running=true;if(Present)broadcastPacket(new RawPacket(Packet((int)ServerPackets.CHANGE_MOVE_TYPE,ObjectId,1,0)));
    }
    public virtual void setWalking()
    {
        if(!Running)return;
        Running=false;if(Present)broadcastPacket(new RawPacket(Packet((int)ServerPackets.CHANGE_MOVE_TYPE,ObjectId,0,0)));
    }
    public virtual bool isInCombat()=>false;
    public virtual bool isGM()=>false;
    public virtual bool isInCategory(CategoryType type)=>false;
    /// <summary>Recovery stays off until the unit is hurt again, which is when Java restarts its task.</summary>
    internal bool RegenStopped;
    public void stopHpMpRegeneration()=>RegenStopped=true;
    public virtual bool isRaid()=>false;
    public virtual bool isRaidMinion()=>false;
    public WorldObject? getTarget()=>Target;
    public virtual void setTarget(WorldObject? o)=>Target=o;
    public bool isTeleporting()=>false;

    public CreatureAI getAI()=>Brain??=new(this);
    public EffectList getEffectList()=>Effects;
    public bool isAffectedBySkill(int id)=>Effects.isAffectedBySkill(id);
    public virtual void stopSkillEffects(SkillFinishType type,int id)=>Effects.stopSkillEffects(id);
    public void stopEffects(EffectType type)=>Effects.stopEffects(type);
    public void stopAllEffects()=>Effects.stopAllEffects();
    public void stopAllEffectsExceptThoseThatLastThroughDeath()=>Effects.stopAllEffects();
    public virtual Skill? getKnownSkill(int id)=>Skills.GetValueOrDefault(id);
    public int getSkillLevel(int id)=>Skills.GetValueOrDefault(id)?.getLevel()??0;
    public virtual ICollection<Skill> getAllSkills()=>Skills.Values;
    public virtual Skill? removeSkill(int id){Skills.Remove(id,out var old);Effects.Passives=null;return old;}
    public virtual void addSkill(Skill s){Skills[s.getId()]=s;Effects.Passives=null;}
    public bool isAllSkillsDisabled()=>allDisabled||isControlBlocked();
    public void disableAllSkills()=>allDisabled=true;
    public void enableAllSkills()=>allDisabled=false;
    public void disableSkill(Skill s,long ms){if(ms>10)disabled[s.getId()]=GameWorld.Now+ms;}
    public void enableSkill(Skill s)=>disabled.Remove(s.getId());
    /// <summary>Skills that are still cooling down.</summary>
    internal IEnumerable<(Skill Skill,long Left)> Resting()=>disabled.Where(d=>d.Value>GameWorld.Now).Select(d=>(Skill:getKnownSkill(d.Key),Left:d.Value-GameWorld.Now)).Where(s=>s.Skill!=null).Select(s=>(s.Skill!,s.Left));
    /// <summary>Every wait, also of skills that came with an item: skill and the tick it is over.</summary>
    internal IEnumerable<(int Id,long Until)> Waits()=>disabled.Where(d=>d.Value>GameWorld.Now).Select(d=>(d.Key,d.Value));
    internal void Wait(int id,long until)=>disabled[id]=until;
    /// <summary>Makes every skill ready again.</summary>
    internal void Rested(){disabled.Clear();allDisabled=false;}
    public long getSkillRemainingReuseTime(int id)=>Math.Max(0,disabled.GetValueOrDefault(id)-GameWorld.Now);
    public bool isSkillDisabled(Skill s)=>allDisabled||isSkillReusing(s);
    bool isSkillReusing(Skill s)=>getSkillRemainingReuseTime(s.getId())>0;
    public void doCast(Skill? s)=>SkillCaster.Cast(this,s);
    public void abortCast(){SkillCaster.Abort(this);}
    public void abortAttack()=>AttackEnds=0;

    public bool isBehind(WorldObject o)
    {
        // Within 60 degrees of the point directly behind the target's heading.
        double difference=calculateDirectionTo(o)-LocationUtil.convertHeadingToDegree(o.Heading);
        if(difference<=-300)difference+=360;
        if(difference>=300)difference-=360;
        return Math.Abs(difference)<=60;
    }
    /// <summary>The side of the target this creature stands at: 0 in front, 1 beside, 2 behind.</summary>
    internal int Facing(WorldObject o)
    {
        if(isBehind(o))return 2;
        double difference=Math.Abs(Math.IEEERemainder(o.calculateDirectionTo(this)-LocationUtil.convertHeadingToDegree(o.Heading),360));
        return difference<=60?0:1;
    }
    /// <summary>How the creature moves right now, as effects bound to it ask.</summary>
    internal virtual string Gait=>isMoving()?Running?"RUNNING":"WALKING":"STANDING";
    public virtual void reduceCurrentHp(double amount,Creature? attacker,Skill? skill)=>ReduceHp(amount,attacker,skill,false);
    public void reduceCurrentHp(double amount,Creature? attacker,bool awake,bool overTime,Skill? skill)=>ReduceHp(amount,attacker,skill,overTime);
    internal virtual void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime)
    {
        if(isDead()||isInvul()||amount<=0)return;
        RegenStopped=false;
        if(!overTime)Effects.OnDamaged(attacker,amount);
        double left=getCurrentHp()-amount;
        if(left<.5&&isUndying())left=1;
        setCurrentHp(Math.Max(0,left));
        if(getCurrentHp()<.5)doDie(attacker);
    }
    public virtual bool doDie(Creature? killer)
    {
        if(isDead())return false;
        setCurrentHp(0);dead=true;
        Target=null;Halt();abortCast();
        Effects.OnDeath();
        broadcastPacket(new RawPacket(Packet(0,ObjectId,0,0,0,0,this is Npc{Sweep:not null}?1:0,0,0)));
        GameWorld.Current.Creatures.Raise(EventType.ON_CREATURE_DEATH,this,new OnCreatureDeath(killer,this));
        return true;
    }
    public virtual void doRevive()
    {
        if(!isDead())return;
        dead=false;setCurrentHp(Math.Max(1,getMaxHp()*.65));
        broadcastPacket(new RawPacket(Packet(1,ObjectId)));
    }
    public virtual void broadcastPacket(ServerPacket packet)=>GameWorld.Current.Broadcast(this,packet.Encode());
    public virtual void broadcastPacket(ServerPacket packet,int radius)=>GameWorld.Current.Broadcast(this,packet.Encode(),radius);
    public virtual void sendPacket(ServerPacket packet){}
    public virtual void sendPacket(SystemMessageId id){}
    public virtual void sendMessage(string text){}
    public void broadcastSocialAction(int id)=>broadcastPacket(new SocialAction(ObjectId,id));
    /// <summary>Marks the area this creature stands in as escape-locked, siege, and similar.</summary>
    public virtual void updateAbnormalEffect(){}
    public virtual int getClanId()=>0;

    // Movement. Without geodata the server follows straight lines, as Java does when geodata is absent.
    /// <summary>The points still to go through on the way round something, and the goal that way leads to.</summary>
    readonly Queue<Location> trail=[];
    (int X,int Y) trailEnd;
    /// <summary>The height at which this creature is on the same floor as another one. A place is the middle of the body.</summary>
    internal int Beside(WorldObject other)=>other is not Creature near||GeoEngine.getInstance().hasGeo(other.X,other.Y)?other.Z:other.Z+(int)Math.Round(getCollisionHeight()-near.getCollisionHeight());
    /// <summary>
    /// The height on the floor at a place, by geodata. Without geodata, and far from any floor, the height stays. Geodata gives where
    /// the middle of a human body is, in steps of eight; whoever is larger or smaller stands that much higher or lower. A height
    /// within one step is left alone, for it is known better than geodata tells.
    /// </summary>
    const int STEP=8;
    internal int Settle(int x,int y,int z,int near=STEP)
    {
        var geo=GeoEngine.getInstance();
        if(!geo.hasGeo(x,y)||this is Npc{T.Flying:true} or Vessel or Player{Flies:true}||isInsideZone(ZoneId.WATER)&&!isInsideZone(ZoneId.CASTLE)||ZoneManager.getInstance().InWater(x,y,z))return z;
        int taller=GeoEngine.Taller(getCollisionHeight()),stands=geo.getHeight(x,y,z-taller)+taller;
        return Math.Abs((long)stands-z) is var gap&&gap>near&&gap<300?stands:z;
    }
    internal void MoveTo(WorldObject to,int offset=0)=>MoveTo(to.X,to.Y,Beside(to),offset);
    internal void MoveTo(int x,int y,int z,int offset=0)
    {
        if(isMovementDisabled()){trail.Clear();Destination=null;return;}
        double dx=(double)x-X,dy=(double)y-Y,distance=double.Hypot(dx,dy);
        if(offset>0)
        {
            if(distance<=offset){Destination=null;getAI().Arrived();return;}
            double keep=(distance-offset)/distance;
            x=X+(int)(dx*keep);y=Y+(int)(dy*keep);distance-=offset;
        }
        if(distance<1&&Math.Abs(z-Z)<2){trail.Clear();Destination=null;setXYZ(x,y,z);getAI().Arrived();return;}
        if(GeoEngine.getInstance().Finding&&distance>=1&&this is not (Npc{T.Flying:true} or Vessel)&&!isInsideZone(ZoneId.WATER))
        {
            var goal=(GeoEngine.GeoX(x),GeoEngine.GeoY(y));
            if(Destination!=null&&trail.Count>0&&goal==trailEnd)return;
            trail.Clear();
            bool ledge=isMonster()&&Math.Abs(z-Z)>100&&GeoEngine.getInstance().canSeeTarget(this,Target);
            if(Route.Plan(X,Y,Z,x,y,z,InstanceId,isPlayer(),isPlayable(),ledge) is not {} path)
            {
                // Nowhere to go: it has arrived where it stands, with the next step of the world.
                Destination=new(X,Y,Z,Heading);StepX=X;StepY=Y;MovedAt=GameWorld.Now;return;
            }
            foreach(var point in path.Skip(1))trail.Enqueue(point);
            trailEnd=goal;(x,y,z)=(path[0].getX(),path[0].getY(),path[0].getZ());dx=(double)x-X;dy=(double)y-Y;
        }
        Start(x,y,z);
    }
    void Start(int x,int y,int z)
    {
        z=Settle(x,y,z);
        Heading=LocationUtil.calculateHeadingFrom((double)x-X,(double)y-Y);
        Destination=new(x,y,z,Heading);StepX=X;StepY=Y;MovedAt=GameWorld.Now;if(this is Npc walker)GameWorld.Current.Wake(walker);
        broadcastPacket(new RawPacket(Packets.MoveToLocation(ObjectId,x,y,z,X,Y,Z)));
    }
    internal void Halt()
    {
        trail.Clear();if(Destination==null)return;
        Destination=null;broadcastPacket(new RawPacket(Packets.StopMove(ObjectId,X,Y,Z,Heading)));
    }
    public void stopMove(Location? at){Halt();if(at!=null){setXYZ(at.getX(),at.getY(),at.getZ());Heading=at.getHeading();}}
    public int getXdestination()=>Destination?.getX()??X;
    public int getYdestination()=>Destination?.getY()??Y;
    public int getZdestination()=>Destination?.getZ()??Z;
    internal void Walk(long now)
    {
        if(Destination is not {} goal)return;
        if(isMovementDisabled()){Halt();return;}
        double step=getMoveSpeed()*Math.Max(0,now-MovedAt)/1000;
        double dx=goal.getX()-StepX,dy=goal.getY()-StepY,left=double.Hypot(dx,dy);
        MovedAt=now;
        if(left<=step+.5)
        {
            Destination=null;setXYZ(goal.getX(),goal.getY(),goal.getZ());
            if(trail.TryDequeue(out var turn))Start(turn.getX(),turn.getY(),turn.getZ());else getAI().Arrived();
            return;
        }
        StepX+=dx*step/left;StepY+=dy*step/left;
        double from=StepX-dx*step/left,back=StepY-dy*step/left;int z=Z+(int)((goal.getZ()-Z)*step/left);
        if(this is not (Vessel or Npc{T.Flying:true} or Player{Flies:true})&&!isInsideZone(ZoneId.WATER))z=(int)Land.Along(from,back,Z,StepX,StepY,z,goal,getCollisionHeight());z=Settle((int)StepX,(int)StepY,z);
        setXYZ((int)StepX,(int)StepY,z);
    }
    public virtual void teleToLocation(IPositionable at)=>teleToLocation(at.getX(),at.getY(),at.getZ(),at.getHeading());
    public void teleToLocation(int x,int y,int z)=>teleToLocation(x,y,z,Heading);
    public void teleToLocation(int x,int y,int z,int heading)=>teleToLocation(x,y,z,heading,0);
    public virtual void teleToLocation(int x,int y,int z,int heading,int offset)
    {
        (x,y,z)=Landing(x,y,z,offset);
        Halt();abortCast();Target=null;
        bool shown=Present;
        if(shown)GameWorld.Current.Hide(this);
        X=x;Y=y;Z=z;if(heading!=0)Heading=heading;
        if(shown)GameWorld.Current.Show(this);
        getAI().Teleported();
    }
    /// <summary>Where somebody sent to a place comes out: on the ground there, or a little beside it but on the same side of the walls.</summary>
    protected (int X,int Y,int Z) Landing(int x,int y,int z,int offset)
    {
        var geo=GeoEngine.getInstance();bool flies=this is Npc{T.Flying:true} or Player{Flies:true};
        if(!flies)z=geo.getHeight(x,y,z);
        if(offset<=0)return (x,y,Settle(x,y,z));
        static int Aside(int at,int offset)=>(int)Math.Clamp((long)at+Rnd.get(-offset,offset),int.MinValue,int.MaxValue);
        int tx=Aside(x,offset),ty=Aside(y,offset);
        if(flies)return (tx,ty,z);
        var at=geo.getValidLocation(x,y,z,tx,ty,z,InstanceId);return (at.getX(),at.getY(),Settle(at.getX(),at.getY(),at.getZ()));
    }
    public void teleToLocation(IPositionable at,int offset)=>teleToLocation(at.getX(),at.getY(),at.getZ(),at.getHeading(),offset);
    public void teleToLocation(IPositionable at,bool randomOffset)=>teleToLocation(at,randomOffset&&PlayerConfig.OFFSET_ON_TELEPORT_ENABLED?PlayerConfig.MAX_OFFSET_ON_TELEPORT:0);
    public void teleToLocation(int x,int y,int z,bool randomOffset)=>teleToLocation(x,y,z,Heading,randomOffset&&PlayerConfig.OFFSET_ON_TELEPORT_ENABLED?PlayerConfig.MAX_OFFSET_ON_TELEPORT:0);
    public void teleToLocation(int x,int y,int z,int heading,bool randomOffset)=>teleToLocation(x,y,z,heading,randomOffset&&PlayerConfig.OFFSET_ON_TELEPORT_ENABLED?PlayerConfig.MAX_OFFSET_ON_TELEPORT:0);
    /// <summary>Moves into the given instance, or into the open world when it is null.</summary>
    public void teleToLocation(int x,int y,int z,WorldInstance? instance){setInstanceId(instance?.getId()??0);teleToLocation(x,y,z);}
    public void teleToLocation(TeleportWhereType where)=>teleToLocation(MapRegionData.getInstance().getTeleToLocation(this,where));
}
internal enum TeleportWhereType {CASTLE,CLANHALL,SIEGEFLAG,TOWN,FORTRESS,TERRITORY,TERRITORY_HQ}
internal enum SkillFinishType {NORMAL,REMOVED,TIME,SILENT}
