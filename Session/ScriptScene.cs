namespace HighFiveQuests;

internal sealed partial class Npc(int id,Mob? body=null)
{
    public Mob? Body=body;
    internal HashSet<Player> Contributors {get;init;}=[];
    public int Id=>id;
    public int getId()=>id;
    public int getObjectId()=>Body?.Id??id;
    public int InstanceId;
    public int getInstanceId()=>InstanceId;
    public Instance? getInstanceWorld()=>Context?.World is {} w&&w.Id==InstanceId?w:Instance.Shared(InstanceId,Context?.Viewer);
    public void stopMove(Location? at){Goal=null;if(at!=null)teleToLocation(at);}
    public bool isInsideRadius3D(Npc n,int radius)=>calculateDistance3D(n)<=radius;
    public void setCurrentHpMp(int hp,int mp)
    {
        if(Body==null||isDead())return;
        Body.Hp=Math.Clamp(hp,1,getMaxHp());setCurrentMp(mp);
        Context?.Out.Add(Wire.Packet(24,Body.Id,2,9,Body.Hp,10,getMaxHp()));
    }
    internal bool Drain(int damage,Player killer)
    {
        if(Body==null||Body.Invulnerable||isDead())return false;
        if(Body.Hp<=damage)return doDie(killer);
        setCurrentHpMp(Body.Hp-damage,Body.Mp);return false;
    }
    public void setImmobilized(bool value){if(Body!=null)Body.Rooted=value;}
    public void setCanReturnToSpawnPoint(bool value){if(Body!=null)Body.CanReturn=value;}
    public void setRunning(){if(Body!=null)Body.Running=true;}
    public void addDamageHate(Player actor,int damage,int threat)
    {
        if(Body!=null&&threat>0){Body.Aggro=true;Body.Next=(Context?.Now??0)+600;}
    }
    public bool isInsideRadius2D(Player p,int radius)=>p.calculateDistance2D(this)<=radius;
    public bool isBehind(Player p)=>(getX()-p.getX())*p.FacingX+(getY()-p.getY())*p.FacingY<0;
    public bool isInMyClan(Npc n)=>Body!=null&&n.Body!=null&&Body.T.Clans.Intersect(n.Body.T.Clans).Any();
    public void clearAggroList(){if(Body!=null)Body.Aggro=false;target=null;}
    public Player? SummonTarget;
    public void attack(Player p)=>addDamageHate(p,0,1);
    public int getNpcId()=>Id;
    public bool isAttackable()=>Body?.T.Hostile==true;
    public bool isMonster()=>isAttackable();
    public int getX()=>Body?.X??0;
    public int getY()=>Body?.Y??0;
    public int getZ()=>Body?.Z??0;
    public int getHeading()=>Body?.Home.Heading??0;
    public Location getLocation()=>new(getX(),getY(),getZ(),getHeading());
    public ScriptScene? Context;
    object? target;
    public object? getTarget()=>target??(object?)Rival??getMostHated();
    internal void RestoreTarget(object? previous)=>target=previous;
    public bool isMinion()=>Body?.Home.Leader>0;
    public Npc? getLeader()
    {
        if(!isMinion()||Context==null)return null;
        var leader=Context.Visible().FirstOrDefault(m=>m.Id==Body!.Home.Leader);
        return leader==null?null:Context.Wrap(leader);
    }
    public Npc getMinionList()=>this;
    public bool hasMinions()=>getSpawnedMinions().Count!=0;
    public List<Npc> getSpawnedMinions()=>Context?.Visible()
        .Where(m=>m.Home.Leader==getObjectId()&&m.Hp>0).Select(m=>Context.Wrap(m)).ToList()??[];
    public void setTarget(Npc n)=>target=n;
    public void setTarget(Player p)=>target=p;
    public void disableCoreAI(bool value){if(Body is {} m){m.CoreDisabled=value;if(value)m.Aggro=false;}}
    internal long RaceUntil;
    public bool isAffectedBySkill(int id)=>id==6823?Body!=null&&Body.ReflectUntil>(Context?.Now??0):id==5239?RaceUntil>(Context?.Now??0):id==4318&&Body!=null&&Body.UltimateUntil>(Context?.Now??0);
    public bool isSkillDisabled(Skill skill)=>isCastingNow()||getSkillRemainingReuseTime(skill.Id)>0;
    public Player? getMostHated()=>Body?.Aggro==true?Context?.Viewer:null;
    public bool isCastingNow()=>Context!=null&&Context.Casts.Any(c=>c.Source==this&&c.Due>Context.Now);
    public int getKillingBlowWeapon()=>Body?.KillingWeapon??0;
    public bool isSpoiled()=>Body is {Spoiler:>0};
    public bool isSweepActive()=>isSpoiled()&&isDead();
    public void doCast(Skill skill)
    {
        if(Context==null||Body==null)return;
        int duration=skill.Id switch{6708=>1500,6735=>0,4063=>3600,6869=>3000,6872=>5000,6823=>4000,6824 or 6825 or 6834=>3000,6833=>1500,4065=>2000,4317=>1800,4161 or 6752=>2000,6755=>2500,6832 or 6842=>3000,6757=>1500,6915=>1000,_=>830};
        if(Body.AcumenUntil>Context.Now&&skill.isMagic())duration=duration*100/130;
        if(Body.Mp<skill.getMpConsume())return;
        if(skill.Id==6142){if(getSkillRemainingReuseTime(skill.Id)>0)return;reuse[skill.Id]=Context.Now+30000;duration=1000;}
        if(skill.Id==4072){if(getSkillRemainingReuseTime(skill.Id)>0)return;reuse[skill.Id]=Context.Now+6000;duration=1000;}
        Body.Mp-=skill.getMpConsume();
        Context.Casts.Add((this,skill,Context.Now+duration,target));
        if(skill.Id==4317){Body.Roars=skill.Level;Body.RageUntil=Context.Now+300000;}
        if(skill.Id==4318){Body.UltimateUntil=Context.Now+15000;Body.Mp=Math.Max(0,Body.Mp-50);target=this;}
        var p=target as Player;
        int aim=p?.getObjectId()??(target as Npc)?.getObjectId()??Body.Id;
        var loc=p?.Position??getLocation();
        Context.Out.Add(Wire.Packet(72,Body.Id,aim,skill.Id,skill.Level,duration,0,getX(),getY(),getZ(),0,loc.X,loc.Y,loc.Z));
        Context.Out.Add(Wire.Packet(84,Body.Id,skill.Id,skill.Level,1,aim));
        if(p!=null)skill.applyEffects(this,p);
        switch(skill.Id)
        {
            case 4065 when p!=null&&skill.Level==8:p.Healing+=789;break;
            case 6201 when p!=null:p.Transform(111,520);break;
            case 6202 when p!=null:p.Transform(112,460);break;
            case 6203 when p!=null:p.Transform(124,215);break;
            case 6204 when p!=null:p.Transform(113,-1);break;
            case 6200 when p!=null:p.stopAllEffects();break;
            case 4547 when p!=null:p.P.GazeUntil=DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();break;
            case 4548 when p!=null:p.P.GazeUntil=0;break;
            case 4175:Body.HasteUntil=Context.Now+300000;break;
            case 4737:Context.Slashes.Add((Body,Context.Now+830));break;
        }
    }
    public Npc? Summoner;
    public int getSummonedNpcCount()=>Context?.Units.Values.Count(n=>n.Summoner==this&&!n.isDead())??0;
    public bool isScriptValue(int v)=>value==v;
    public void broadcastPacket(NpcSay message)=>Context?.Out.Add(message.Encode());
    public void broadcastSay(ChatType channel,object message)=>broadcastPacket(new NpcSay(this,channel,message));
    public bool Removed;
    public void deleteMe()=>Removed=true;
    public void decayMe()=>deleteMe();
    readonly Dictionary<int,long> reuse=[];
    public long getSkillRemainingReuseTime(int id)=>Math.Max(0,reuse.GetValueOrDefault(id)-(Context?.Now??0));
    /// <summary>The level of a companion that has grown past its kind.</summary>
    internal int Grown;
    public int getLevel()=>Grown>0?Grown:Body?.T.Level??Zone.Types.GetValueOrDefault(Id)?.Level??1;
    public bool isInsideRadius3D(Player p,int range)=>p.isInsideRadius3D(this,range);
    public double calculateDistance3D(Npc other)=>LocationUtil.Distance(getLocation(),other.getLocation(),true);
    public double calculateDistance3D(Player player)=>LocationUtil.Distance(getLocation(),player.Position,true);
    public double calculateDistance3D(Location loc)=>LocationUtil.Distance(getLocation(),loc,true);
    public void scheduleDespawn(long delay)=>Context?.Schedule(null,"expire",delay,this,null,false);
    public void dropItem(Player p,int item,long amount)
    {
        if(amount>0&&HighFiveWorld.GameWorld.Current?.Of(p) is {} on&&HighFiveWorld.ItemData.getInstance().getTemplate(item)!=null){var at=getLocation();_=new HighFiveWorld.DroppedItem(on,getObjectId(),new(at.X,at.Y,at.Z),item,amount);}
        else p.P.Grant(item,amount);
    }
    public const int INTERACTION_DISTANCE=150;
    public void broadcastPacket(MagicSkillUse msg)=>Context?.Out.Add(msg.Encode());
    public void dropItem(Player p,ItemHolder item)=>dropItem(p,item.Id,item.Count);
    public void broadcastSay(ChatType channel,NpcStringId message,params string[] args)
    {
        var packet=new NpcSay(this,channel,message);
        foreach(var arg in args)packet.addStringParameter(arg);
        broadcastPacket(packet);
    }
    bool busy;
    public void setBusy(bool state)=>busy=state;
    public bool isBusy()=>busy;
    public void addDamageHate(Npc other,int damage,int threat){if(threat>0)attack(other);}
    public void attack(Npc other){Rival=other;if(Body!=null){Body.Aggro=false;Body.Next=Context?.Now??0;}}
    public int getMaxMp()=>Body?.T.MaxMp??0;
    public int getCurrentMp()=>Body?.Mp??0;
    public void setCurrentMp(double mp){if(Body!=null)Body.Mp=Math.Clamp((int)mp,0,getMaxMp());}
    public bool isOverhit()=>getOverhitDamage()>0;
    public double getOverhitDamage()=>Body?.Overhit??0;
    public int getMaxHp()=>Body?.T.Hp??1;
    public double getCurrentHp()=>Body?.Hp??1;
    public double getCurrentHpPercent()=>100*getCurrentHp()/getMaxHp();
    public bool isDead()=>Removed||Body?.Hp<=0;
    public bool isSpawned()=>!Removed;
    int value;
    public void setScriptValue(int n)=>value=n;
    public int getScriptValue()=>value;
    public Npc? Rival;
    public Player? Owner;
    public Dictionary<string,object> Vars {get;init;}=[];
    public Npc getVariables()=>this;
    public T? ObjectValue<T>(string key) where T:class=>Vars.GetValueOrDefault(key) as T;
    public void set(string key,object v)=>Vars[key]=v;
    public int getInt(string key,int fallback=0)=>Vars.TryGetValue(key,out var v)?Convert.ToInt32(v):fallback;
    public bool getBoolean(string key,bool fallback=false)=>Vars.TryGetValue(key,out var v)?Convert.ToBoolean(v):fallback;
    public void remove(string key)=>Vars.Remove(key);
}
internal sealed partial class ScriptScene
{
    public Quest[] Handlers=[];
    public SevenSigns Signs=new();
    public Instance? World;
    public SeedOfInfinity Seed=new();
    public ScriptGlobals Globals=new();
    /// <summary>Calls a unit into the dungeon of the shared world the character is in.</summary>
    internal Func<int,Location,bool,long,Npc?>? Abroad;
    public ClanRegistry Estates=new();
    public HellboundEngine Hellbound=new();
    public readonly List<(Npc Source,Skill Spell,long Due,object? Target)> Casts=[];
    public void Cancel(Quest q,string evt)=>alarms.RemoveAll(a=>a.Script==q&&a.Event==evt);
    public int InstanceId;
    public long Now;
    public readonly List<(Mob Unit,long Due)> Slashes=[];
    public int NextId=0x40000000;
    public readonly Dictionary<int,Npc> Units=[];
    public readonly List<byte[]> Out=[];
    public Npc Wrap(Mob m)
    {
        if(!Units.TryGetValue(m.Id,out var n)||n.Id!=m.T.Id)Units[m.Id]=n=new(m.T.Id,m){Context=this,InstanceId=InstanceId};
        return n;
    }
    public Npc Spawn(int id,Location loc,bool scatter,long duration)
    {
        if(!Zone.Types.TryGetValue(id,out var type)||Units.Count>=512)return new(id){Removed=true};
        int Offset()=>scatter?Random.Shared.Next(-40,41):0;
        var n=Wrap(new Mob(new Spawn(NextId++,type,loc.X+Offset(),loc.Y+Offset(),loc.Z,loc.Heading,0)));
        if(duration>0)Schedule(null,"expire",duration,n,null,false);
        return n;
    }
    record Alarm(Instance? Dungeon,Quest? Script,string Event,Npc? Unit,Player? Actor,long Due,long Interval);
    readonly List<Alarm> alarms=[];
    public void Schedule(Quest? q,string evt,long delay,Npc? npc,Player? player,bool repeat)
    {
        if(alarms.Count>=1024)return;
        alarms.Add(new(q?.Id is 511 or 726 or 727?World:null,q,evt,npc,player,Now+Math.Max(1,delay),repeat?Math.Max(1,delay):0));
    }
    public bool Match(Quest q,string evt,Npc? npc,Player? player,bool cancel)
    {
        bool Test(Alarm a)=>a.Script==q&&a.Event==evt&&a.Unit==npc&&a.Actor==player;
        return cancel?alarms.RemoveAll(Test)>0:alarms.Any(Test);
    }
    internal void Silence(HashSet<Quest> scripts)=>alarms.RemoveAll(a=>a.Script!=null&&scripts.Contains(a.Script));
    public void Forget(int id)
    {
        if(Units.Remove(id,out var n)){n.Removed=true;alarms.RemoveAll(a=>a.Unit==n);}
    }
    public bool Run(long now)
    {
        Now=now;
        bool fired=false;
        foreach(var a in alarms.Where(a=>a.Due<=now).OrderBy(a=>a.Due).ToArray())
        {
            if(!alarms.Remove(a)||a.Unit?.Removed==true||a.Dungeon!=null&&a.Dungeon!=World)continue;
            if(a.Interval>0)alarms.Add(a with{Due=now+a.Interval});
            if(a.Script==null)a.Unit!.deleteMe();
            else {a.Script.onTimerEvent(a.Event,a.Unit!,a.Actor!);fired=true;}
        }
        return fired;
    }
}
internal abstract partial class Quest
{
    internal ScriptScene Scene=new();
    public virtual void Initialize(){}
    public HashSet<int> Attacks=[],Spawns=[],First=[];
    protected void addAttackId(HashSet<int> ids)=>Attacks.UnionWith(ids);
    protected void addAttackId(params int[] ids)=>Attacks.UnionWith(ids);
    protected void addSpawnId(params int[] ids)=>Spawns.UnionWith(ids);
    protected void addFirstTalkId(params int[] ids)=>First.UnionWith(ids);
    public virtual void onAttack(Npc npc,Player player,int damage,bool summon,Skill? skill)=>onAttack(npc,player,damage,summon);
    public virtual void onAttack(Npc npc,Player player,int damage,bool summon){}
    public virtual void onSpawn(Npc npc){}
    public virtual void onTimerEvent(string evt,Npc npc,Player player){}
    public virtual string? onFirstTalk(Npc npc,Player player)=>onTalk(npc,player);
    protected int getId()=>Id;
    protected string getName()=>Name;
    protected Npc addSpawn(int id,Location loc,bool random=false,long delay=0,bool summon=false)=>Scene.Spawn(id,loc,random,delay);
    protected Npc addSpawn(int id,Player p)=>addSpawn(id,p.Position);
    protected void startScriptTimer(string evt,long delay,Player p)=>Scene.Schedule(this,evt,delay,null,p,false);
    protected void startScriptTimer(string evt,long delay)=>Scene.Schedule(this,evt,delay,null,null,false);
    protected void startScriptTimer(string evt,long delay,bool repeat)=>Scene.Schedule(this,evt,delay,null,null,repeat);
    protected void addSkillCastDesire(Npc n,Player target,SkillHolder holder,int priority)
    {
        if(n.isDead()||target.isDead()||n.isSkillDisabled(holder.getSkill()))return;
        n.setTarget(target);n.doCast(holder.getSkill());
    }
    protected void addSkillCastDesire(Npc n,Npc target,SkillHolder holder,int priority){n.setTarget(target);n.doCast(holder.getSkill());}
    protected void castSkill(Npc n,Player p,Skill skill){n.setTarget(p);n.doCast(skill);}
    protected Npc addSpawn(int id,Npc n,bool random=false,long delay=0,bool summon=false)=>addSpawn(id,n.getLocation(),random,delay);
    protected Npc addSpawn(int id,int x,int y,int z,int heading=0,bool random=false,long delay=0,bool summon=false)=>addSpawn(id,new Location(x,y,z,heading),random,delay);
    protected Npc addSpawn(int id,int x,int y,int z,int heading,bool random,long delay,bool summon,int instanceId)
    {
        if(instanceId!=Scene.InstanceId)return new(id){Removed=true};
        // Everyone in a dungeon of the shared world meets what the quest calls there.
        if(instanceId>=HighFiveWorld.InstanceManager.FIRST&&Scene.Abroad?.Invoke(id,new(x,y,z,heading),random,delay) is {} common)return common;
        if(Scene.World is {} dungeon&&Id is 511 or 726 or 727)return dungeon.SpawnTroop(id,new(x,y,z,heading));
        return addSpawn(id,x,y,z,heading,random,delay,summon);
    }
    protected Npc addSpawn(Npc owner,int id,Location l,bool random,long delay)
    {
        var n=addSpawn(id,l,random,delay);
        n.Summoner=owner;
        return n;
    }
    protected Npc addSpawn(Npc owner,int id,Npc loc,bool random,long delay)=>addSpawn(owner,id,loc.getLocation(),random,delay);
    protected void addAttackDesire(Npc npc,Player p,int hate)=>npc.addDamageHate(p,0,hate);
    protected void addAttackDesire(Npc npc,Player p)
    {
        if(npc.Body is {} m){m.Aggro=true;m.Next=Scene.Now+600;}
    }
    protected void startScriptTimer(string evt,long delay,Npc? npc,bool repeat)=>Scene.Schedule(this,evt,delay,npc,null,repeat);
    protected void startScriptTimer(string evt,long delay,Npc? npc,Player? player=null,bool repeat=false)=>Scene.Schedule(this,evt,delay,npc,player,repeat);
    protected void cancelScriptTimer(string evt,Npc? npc,Player? player=null)=>Scene.Match(this,evt,npc,player,true);
    protected bool hasScriptTimer(string evt,Npc? npc=null,Player? player=null)=>Scene.Match(this,evt,npc,player,false);
}

internal enum ChatType { GENERAL=0, SHOUT=1, WHISPER=2, NPC_GENERAL=22, NPC_SHOUT=23 }
internal sealed class NpcSay(int oid,ChatType channel,int type,object text)
{
    readonly List<string> parameters=[];
    public NpcSay(Npc npc,ChatType channel,object text):this(npc.getObjectId(),channel,npc.Id,text){}
    public NpcSay addStringParameter(string value){parameters.Add(value);return this;}
    public byte[] Encode()
    {
        var data=new List<object>{oid,(int)channel,type+1000000,text is NpcStringId n?(int)n:-1};
        if(text is string line)data.Add(line);
        data.AddRange(parameters);
        return Wire.Packet(48,data.ToArray());
    }
}

internal record SkillHolder(int Id,int Level)
{
    public int getSkillId()=>Id;
    public int getSkillLevel()=>Level;
    public Skill getSkill()=>new(Id,Level);
}
internal record Skill(int Id,int Level)
{
    public void applyEffects(Npc caster,Npc pet)
    {
        if(Id==5239)pet.RaceUntil=(pet.Context?.Now??0)+300000L*Level;
    }
    public void applyEffects(object caster,Player p)
    {
        switch(Id)
        {
            case 5982 or 5983:p.Transform(Id==5982?8:9,-1);break;
            case 5774:p.P.Vitality=Math.Min(20000,p.P.Vitality+(Level==2?20000:10000));break;
            case 4082:long now=Environment.TickCount64;p.Effects[Id]=now+4200000;p.PoisonTick=now+5000;break;
            case 4083:p.DeathStrike=Environment.TickCount64+1000;break;
            case 5239:p.Effects[Id]=Environment.TickCount64+300000L*Level;break;
            case 2635 or 2636:p.Effects[Id]=Environment.TickCount64+600000;break;
            case 6235:p.Effects[Id]=Environment.TickCount64+60000;break;
            case 1086 or 1204 or 1059 or 1085 or 1068 or 1240 or 1077 or 1242 or 1062 or 1268 or 1045:
            case >=6714 and <=6730:p.Effects[Id]=Environment.TickCount64+1200000;break;
        }
    }
    public int getHitTime()=>Id switch{6872=>5000,4065=>2000,_=>830};
    public int getHpConsume()=>0;
    public int getReuseHashCode()=>Id;
    public int getMpConsume()=>Id switch{6326=>123,6142=>57,4065=>Level switch{7=>91,8=>97,9=>101,_=>0},4317=>50,6752=>158,6755=>78,4072=>38,4614=>Level switch{8=>114,9=>119,10=>124,_=>0},_=>0};
    public bool isMagic()=>Id is 1177 or 1216 or 6757 or 6842 or 6915;
    public int getId()=>Id;
    public int getLevel()=>Level;
}

internal record MagicSkillUse(Npc Source,Player Target,int Id,int Level,int Duration,int Reuse)
{
    public byte[] Encode()=>Wire.Packet(72,Source.getObjectId(),Target.getObjectId(),Id,Level,Duration,Reuse,
        Source.getX(),Source.getY(),Source.getZ(),0,Target.getX(),Target.getY(),Target.getZ());
}

internal sealed class PlasmaEffects
{
    readonly Dictionary<int,(int Level,long Expiry)> active=[];
    public void Apply(Skill skill)=>active[skill.Id]=(skill.Level,Environment.TickCount64+10800000);
    public int Read(int id)=>active.TryGetValue(id,out var effect)&&effect.Expiry>Environment.TickCount64?effect.Level:0;
    public void Remove(int id)=>active.Remove(id);
}
