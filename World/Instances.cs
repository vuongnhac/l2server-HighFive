using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

internal enum InstanceReenterType {NONE,ON_ENTER,ON_FINISH}
internal sealed class InstanceTemplate
{
    readonly int id;
    readonly string name;
    internal readonly int Duration=-1,MaxWorlds,EjectMinutes=GeneralConfig.EJECT_DEAD_PLAYER_TIME/60000;
    internal readonly long EmptyDestroy=-1;
    internal readonly SpawnTemplate[] Spawns;
    internal readonly DoorTemplate[] Doors;
    internal readonly InstanceReenterType Reenter;
    internal readonly StatSet Parameters;
    internal readonly bool AllowSummon,Pvp;
    internal readonly string ExitType;
    readonly string enterType,buffs;
    readonly Location[] enter,exit;
    readonly int[] keep;
    readonly (long Wait,DayOfWeek? Day,int Hour,int Minute)[] resets;
    internal InstanceTemplate(XElement e,string? fallback)
    {
        id=(int)e.Attribute("id")!;name=(string?)e.Attribute("name")??fallback??"UnknownInstance";MaxWorlds=(int?)e.Attribute("maxWorlds")??-1;
        if(e.Element("conditions")!=null)throw new InvalidDataException("Instance "+id+" declares entry conditions, which its script must check");
        var time=e.Element("time");
        if((int?)time?.Attribute("duration") is >0 and var d)Duration=d;
        if((int?)time?.Attribute("empty") is >=0 and var m)EmptyDestroy=m*60000L;
        if((int?)time?.Attribute("eject") is >=0 and var j)EjectMinutes=j;
        AllowSummon=(bool?)e.Element("misc")?.Attribute("allowPlayerSummon")==true;Pvp=(bool?)e.Element("misc")?.Attribute("isPvP")==true;
        static Location[] Points(XElement? at)=>at?.Elements("location").Select(l=>new Location((int)l.Attribute("x")!,(int)l.Attribute("y")!,(int)l.Attribute("z")!,(int?)l.Attribute("heading")??0)).ToArray()??[];
        var doors=e.Element("locations");
        enter=Points(doors?.Element("enter"));enterType=(string?)doors?.Element("enter")?.Attribute("type")??"NONE";
        exit=Points(doors?.Element("exit"));ExitType=(string?)doors?.Element("exit")?.Attribute("type")??"NONE";
        Spawns=e.Elements("spawnlist").Select(s=>new SpawnTemplate(s)).ToArray();
        Doors=e.Elements("doorlist").Elements("door").Select(x=>DoorData.Template((int)x.Attribute("id")!)).OfType<DoorTemplate>().ToArray();
        buffs=(string?)e.Element("removeBuffs")?.Attribute("type")??"NONE";keep=e.Element("removeBuffs")?.Elements("skill").Select(s=>(int)s.Attribute("id")!).ToArray()??[];
        var reset=e.Element("reenter");
        Reenter=Enum.Parse<InstanceReenterType>((string?)reset?.Attribute("apply")??"NONE");
        resets=reset?.Elements("reset").Select(r=>((long?)r.Attribute("time")??-1,r.Attribute("day") is {} day?Enum.Parse<DayOfWeek>(day.Value,true):(DayOfWeek?)null,(int?)r.Attribute("hour")??0,(int?)r.Attribute("minute")??0)).ToArray()??[];
        Parameters=StatSet.Parse(e.Element("parameters"));
    }
    public int getId()=>id;
    public string getName()=>name;
    public StatSet getParameters()=>Parameters;
    public Location? getEnterLocation()=>enter.Length==0?null:enterType=="RANDOM"?enter[Rnd.get(enter.Length)]:enter[0];
    internal Location? Exit(Player p)
    {
        if(ExitType=="ORIGIN")
        {
            var parts=p.getVariables().getString("INSTANCE_ORIGIN","")!.Split(';');
            p.getVariables().remove("INSTANCE_ORIGIN");
            return parts.Length==3?new(int.Parse(parts[0]),int.Parse(parts[1]),int.Parse(parts[2])):null;
        }
        return exit.Length==0?null:ExitType=="RANDOM"?exit[Rnd.get(exit.Length)]:exit[0];
    }
    /// <summary>Which buffs a visitor loses at the door.</summary>
    internal string Strips=>buffs;
    internal void Strip(Player p)
    {
        if(buffs=="NONE")return;
        foreach(Creature c in new Creature?[]{p,p.getSummon()}.OfType<Creature>())
        {
            if(buffs=="ALL"){c.stopAllEffectsExceptThoseThatLastThroughDeath();continue;}
            foreach(var info in c.Effects.getEffects().ToArray())
            {
                var s=info.getSkill();
                if(!s.isDebuff()&&(buffs=="BLACKLIST"?keep.Contains(s.getId()):!keep.Contains(s.getId())))c.Effects.stopSkillEffects(s.getId());
            }
        }
    }
    /// <summary>First moment any configured reset allows entry again, in Unix milliseconds.</summary>
    public long calculateReenterTime()
    {
        long best=-1;
        var now=DateTimeOffset.FromUnixTimeMilliseconds(GameWorld.Millis).LocalDateTime;
        foreach(var (wait,day,hour,minute) in resets)
        {
            if(wait>0)return GameWorld.Millis+wait;
            var at=now.Date.AddHours(hour).AddMinutes(minute);
            if(at<=now)at=at.AddDays(1);
            if(day is {} d)while(at.DayOfWeek!=d)at=at.AddDays(1);
            long t=new DateTimeOffset(at).ToUnixTimeMilliseconds();
            if(best<0||t<best)best=t;
        }
        return best;
    }
}
internal sealed class WorldInstance
{
    readonly int id;
    readonly InstanceTemplate template;
    readonly StatSet parameters=new();
    readonly HashSet<int> allowed=[];
    readonly HashSet<Player> players=[];
    readonly HashSet<Npc> npcs=[];
    readonly Dictionary<int,Door> doors=[];
    readonly Dictionary<int,ScheduledFuture> ejections=[];
    readonly SpawnTemplate[] spawns;
    readonly long started;
    long ends=-1;
    ScheduledFuture? cleanup,empty;
    bool destroyed;
    internal WorldInstance(int id,InstanceTemplate template)
    {
        this.id=id;this.template=template;started=GameWorld.Millis;
        spawns=template.Spawns.Select(s=>s.Clone()).ToArray();
    }
    internal void Open()
    {
        setDuration(template.Duration);setStatus(0);
        foreach(var d in template.Doors)doors[d.Id]=DoorData.Spawn(d,id);
        foreach(var s in spawns)if(s.isSpawningByDefault())s.spawnAll(this);
    }
    public int getId()=>id;
    public int getTemplateId()=>template.getId();
    public InstanceTemplate getTemplate()=>template;
    public string getName()=>template.getName();
    public StatSet getTemplateParameters()=>template.getParameters();
    public StatSet getParameters()=>parameters;
    public void setParameter(string key,object? value){if(value==null)parameters.remove(key);else parameters.set(key,value);}
    public bool isPlayerSummonAllowed()=>template.AllowSummon;
    public int getStatus()=>parameters.getInt("INSTANCE_STATUS",0);
    public bool isStatus(int v)=>getStatus()==v;
    public void setStatus(int v)=>parameters.set("INSTANCE_STATUS",v);
    public int incStatus(){setStatus(getStatus()+1);return getStatus();}
    public void addAllowed(Player p)=>allowed.Add(p.ObjectId);
    public bool isAllowed(Player p)=>allowed.Contains(p.ObjectId);
    public void removeAllowed(Player p)=>allowed.Remove(p.ObjectId);
    public List<Player> getAllowed()=>allowed.Select(World.getPlayer).OfType<Player>().ToList();
    internal IEnumerable<int> AllowedIds=>allowed;
    public Set<Player> getPlayers(){var set=new Set<Player>();foreach(var p in players)set.Add(p);return set;}
    public int getPlayersCount()=>players.Count;
    public bool containsPlayer(Player p)=>players.Contains(p);
    public Player? getFirstPlayer()=>players.FirstOrDefault();
    public Player? getPlayerById(int objectId)=>players.FirstOrDefault(p=>p.ObjectId==objectId);
    public List<Player> getPlayersInsideRadius(IPositionable at,int radius)=>players.Where(p=>p.isInsideRadius3D(at,radius)).ToList();
    public ICollection<Door> getDoors()=>doors.Values;
    public Door? getDoor(int door)=>doors.GetValueOrDefault(door);
    public void openCloseDoor(int door,bool open){if(getDoor(door) is {} d&&d.isOpen()!=open){if(open)d.openMe();else d.closeMe();}}
    public bool isSpawnGroupExist(string name)=>getSpawnGroup(name).Count>0;
    public List<SpawnGroup> getSpawnGroup(string name)=>spawns.SelectMany(s=>s.getGroupsByName(name)).ToList();
    public List<Npc> getNpcsOfGroup(string name)=>getSpawnGroup(name).SelectMany(g=>g.getSpawns()).SelectMany(s=>s.getSpawnedNpcs()).ToList();
    public Npc? getNpcOfGroup(string name,Func<Npc,bool>? test)=>getNpcsOfGroup(name).FirstOrDefault(n=>test==null||test(n));
    public List<Npc> spawnGroup(string name)
    {
        var groups=getSpawnGroup(name);
        if(groups.Count==0)Java.LOGGER.warning("Spawn group "+name+" doesn't exist for instance "+getName());
        foreach(var g in groups)g.spawnAll(this);
        return getNpcsOfGroup(name);
    }
    public void despawnGroup(string name){foreach(var g in getSpawnGroup(name))g.despawnAll();}
    public Set<Npc> getNpcs(){var set=new Set<Npc>();foreach(var n in npcs)set.Add(n);return set;}
    public List<Npc> getNpcs(params int[] ids)=>npcs.Where(n=>ids.Contains(n.getId())).ToList();
    static bool Alive(Npc n)=>n.getCurrentHp()>0;
    public List<Npc> getAliveNpcs()=>npcs.Where(Alive).ToList();
    public List<Npc> getAliveNpcs(params int[] ids)=>npcs.Where(n=>Alive(n)&&ids.Contains(n.getId())).ToList();
    public int getAliveNpcCount()=>npcs.Count(Alive);
    public int getAliveNpcCount(params int[] ids)=>npcs.Count(n=>Alive(n)&&ids.Contains(n.getId()));
    public Npc? getNpc(int npc)=>npcs.FirstOrDefault(n=>n.getId()==npc);
    public void AddNpc(Npc n){if(!destroyed)npcs.Add(n);}
    public void RemoveNpc(Npc n)=>npcs.Remove(n);
    public void removeNpcs()
    {
        foreach(var s in spawns)s.despawnAll();
        foreach(var n in npcs.ToArray()){n.getSpawn()?.stopRespawn();n.deleteMe();}
        npcs.Clear();
    }
    internal void Enter(Player p,Location from)
    {
        players.Add(p);
        empty?.cancel(false);empty=null;
        if(template.ExitType=="ORIGIN"&&!p.getVariables().hasVariable("INSTANCE_ORIGIN"))p.getVariables().set("INSTANCE_ORIGIN",from.getX()+";"+from.getY()+";"+from.getZ());
        template.Strip(p);
    }
    internal void Exit(Player p)
    {
        if(!players.Remove(p)||destroyed||players.Count>0)return;
        if(template.Duration==0||template.EmptyDestroy==0)destroy();
        else if(template.EmptyDestroy>0&&empty==null)empty=ThreadPool.schedule(destroy,template.EmptyDestroy);
    }
    public void setDuration(int minutes)
    {
        if(minutes<0){ends=-1;return;}
        long millis=minutes*60000L;
        cleanup?.cancel(false);cleanup=null;
        if(empty!=null&&millis<empty.getDelay(TimeUnit.MILLISECONDS)){empty.cancel(false);empty=null;}
        ends=GameWorld.Millis+millis;
        if(minutes<1){destroy();return;}
        Warn(minutes);
        cleanup=ThreadPool.schedule(CleanUp,millis-(minutes<=5?60000:300000));
    }
    void CleanUp()
    {
        bool last=getRemainingTime()<=60000;
        Warn(last?1:5);
        cleanup=last?ThreadPool.schedule(destroy,60000):ThreadPool.schedule(CleanUp,Math.Max(0,getRemainingTime()-60000));
    }
    void Warn(int minutes)
    {
        if(minutes<=5)broadcastPacket(new SystemMessage(SystemMessageId.THIS_INSTANCE_ZONE_WILL_BE_TERMINATED_IN_S1_MINUTE_S_YOU_WILL_BE_FORCED_OUT_OF_THE_DUNGEON_WHEN_THE_TIME_EXPIRES).addInt(minutes));
    }
    public void destroy()
    {
        if(destroyed)return;
        cleanup?.cancel(false);empty?.cancel(false);
        foreach(var t in ejections.Values)t.cancel(false);
        ejections.Clear();
        if(template.EmptyDestroy>0&&template.Reenter==InstanceReenterType.ON_FINISH)setReenterTime();
        foreach(var p in players.ToArray())ejectPlayer(p);
        destroyed=true;players.Clear();
        foreach(var d in doors.Values)d.deleteMe();
        doors.Clear();removeNpcs();
        InstanceManager.getInstance().Unregister(this);
    }
    internal bool Destroyed=>destroyed;
    public void ejectPlayer(Player p)
    {
        if(p.getWorldInstance()!=this)return;
        if(template.Exit(p) is {} at)p.teleToLocation(at,null);else p.teleToLocation(TeleportWhereType.TOWN,null);
    }
    public Location? getExitLocation(Player p)=>template.Exit(p);
    public Location? getEnterLocation()=>template.getEnterLocation();
    public InstanceReenterType getReenterType()=>template.Reenter;
    public void broadcastPacket(params ServerPacket[] packets){foreach(var p in players.ToArray())foreach(var packet in packets)p.sendPacket(packet);}
    public long getStartTime()=>started;
    public long getElapsedTime()=>GameWorld.Millis-started;
    public long getRemainingTime()=>ends==-1?-1:ends-GameWorld.Millis;
    public long getEndTime()=>ends;
    public void setReenterTime()=>setReenterTime(template.calculateReenterTime());
    public void setReenterTime(long time)
    {
        var note=new SystemMessage(SystemMessageId.INSTANT_ZONE_S1_S_ENTRY_HAS_BEEN_RESTRICTED_YOU_CAN_CHECK_THE_NEXT_POSSIBLE_ENTRY_TIME_BY_USING_THE_COMMAND_INSTANCEZONE);
        if(InstanceManager.getInstance().getInstanceName(getTemplateId())!=null)note.addInstanceName(getTemplateId());else note.addString(getName());
        foreach(int who in allowed)
        {
            if(InstanceManager.getInstance().Until(who,getTemplateId())<time)InstanceManager.getInstance().setReenterPenalty(who,getTemplateId(),time);
            World.getPlayer(who)?.sendPacket(note);
        }
    }
    // Java multiplies the configured seconds by 1000 and then treats them as minutes. The configured meaning is used here.
    public void finishInstance()=>finishInstance(GeneralConfig.INSTANCE_FINISH_TIME/60000);
    public void finishInstance(int minutes)
    {
        if(template.Reenter==InstanceReenterType.ON_FINISH)setReenterTime();
        setDuration(minutes);
    }
    internal void onDeath(Player p)
    {
        if(p.isOnEvent()||template.EjectMinutes<=0)return;
        p.sendPacket(new SystemMessage(SystemMessageId.IF_YOU_ARE_NOT_RESURRECTED_WITHIN_S1_MINUTES_YOU_WILL_BE_EXPELLED_FROM_THE_INSTANT_ZONE).addInt(template.EjectMinutes));
        if(ejections.Remove(p.ObjectId,out var old))old.cancel(false);
        ejections[p.ObjectId]=ThreadPool.schedule(()=>{if(p.isDead())ejectPlayer(p);},template.EjectMinutes*60000L);
    }
    internal void doRevive(Player p){if(ejections.Remove(p.ObjectId,out var t))t.cancel(false);}
    internal void onPlayerLogout(Player p)
    {
        // Who may not come back finds itself at the exit, as when the instance is gone.
        p.getVariables().set("INSTANCE_RESTORE",GeneralConfig.RESTORE_PLAYER_INSTANCE?id:-1);
        if(template.Exit(p) is {} at)p.getVariables().set("INSTANCE_EXIT",at.getX()+";"+at.getY()+";"+at.getZ());
        doRevive(p);Exit(p);
    }
    public override string ToString()=>getName()+"("+id+")";
}
internal sealed class InstanceManager
{
    public static InstanceManager getInstance()=>GameWorld.Current.Service<InstanceManager>();
    static readonly Table<Dictionary<int,string>> names=new(()=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","InstanceNames.xml")).Elements("instance").ToDictionary(e=>(int)e.Attribute("id")!,e=>(string)e.Attribute("name")!));
    static readonly Table<Dictionary<int,XElement>> sources=new(()=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","instances"),"*.xml",SearchOption.AllDirectories)
        .Select(f=>XElement.Load(f)).Where(e=>e.Name=="instance").GroupBy(e=>(int)e.Attribute("id")!).ToDictionary(g=>g.Key,g=>g.First()));
    readonly Dictionary<int,InstanceTemplate> templates=[];
    readonly Dictionary<int,WorldInstance> worlds=[];
    /// <summary>Ids of shared instances start here; smaller ones name a session's own dungeons.</summary>
    internal const int FIRST=1_000_000;
    int next=FIRST;
    static Dictionary<int,Dictionary<int,long>> Times=>GameWorld.Current.Save.Reenter;
    public string? getInstanceName(int template)=>names.Value.GetValueOrDefault(template);
    internal IReadOnlyList<InstanceTemplate> Templates=>[..sources.Value.Keys.Order().Select(id=>getInstanceTemplate(id)!)];
    public InstanceTemplate? getInstanceTemplate(int id)
    {
        if(templates.TryGetValue(id,out var t))return t;
        return sources.Value.TryGetValue(id,out var e)?templates[id]=new(e,getInstanceName(id)):null;
    }
    public WorldInstance? createInstance(InstanceTemplate? template,Player? player)
    {
        if(template==null)return null;
        var world=new WorldInstance(++next,template);
        worlds[next]=world;world.Open();return world;
    }
    public WorldInstance? createInstance(int id,Player? player)=>createInstance(getInstanceTemplate(id),player);
    public WorldInstance? getInstance(int id)=>worlds.GetValueOrDefault(id);
    public ICollection<WorldInstance> getInstances()=>worlds.Values.ToArray();
    public WorldInstance? getPlayerInstance(Player p,bool inside)=>worlds.Values.FirstOrDefault(w=>inside?w.containsPlayer(p):w.isAllowed(p));
    public long getWorldCount(int template)=>worlds.Values.Count(w=>w.getTemplateId()==template);
    internal void Unregister(WorldInstance w)=>worlds.Remove(w.getId());
    public void setReenterPenalty(int who,int template,long time)
    {
        if(!Times.TryGetValue(who,out var own))Times[who]=own=[];
        own[template]=time;GameWorld.Current.SaveRequested=true;
    }
    internal long Until(int who,int template)=>Times.GetValueOrDefault(who)?.GetValueOrDefault(template)??0;
    /// <returns>Unix milliseconds of the next allowed entry, or -1.</returns>
    public long getInstanceTime(Player p,int template)
    {
        long time=Until(p.ObjectId,template);
        if(time>GameWorld.Millis)return time;
        if(time!=0)deleteInstanceTime(p,template);
        return -1;
    }
    public Map<int,long> getAllInstanceTimes(Player p)=>new(Times.GetValueOrDefault(p.ObjectId)?.Where(t=>t.Value>GameWorld.Millis).ToDictionary(t=>t.Key,t=>t.Value)??[]);
    public void deleteInstanceTime(Player p,int template){if(Times.GetValueOrDefault(p.ObjectId)?.Remove(template)==true)GameWorld.Current.SaveRequested=true;}
    /// <summary>A returning character goes back to its instance, or to the exit if that instance is gone.</summary>
    internal void Returned(Player p)
    {
        var vars=p.getVariables();
        if(!vars.hasVariable("INSTANCE_RESTORE"))
        {
            // Saved inside an instance by a server that never got to log the character out.
            if(p.P.InstanceId>=FIRST){p.P.InstanceId=0;p.teleToLocation(TeleportWhereType.TOWN);}
            return;
        }
        int id=vars.getInt("INSTANCE_RESTORE",0);vars.remove("INSTANCE_RESTORE");
        var exit=vars.getString("INSTANCE_EXIT","")!.Split(';');vars.remove("INSTANCE_EXIT");
        if(getInstance(id) is {} world&&world.isAllowed(p)){p.InstanceId=id;p.P.InstanceId=id;world.Enter(p,p.getLocation());return;}
        p.P.InstanceId=0;
        if(exit.Length==3)p.teleToLocation(int.Parse(exit[0]),int.Parse(exit[1]),int.Parse(exit[2]));else p.teleToLocation(TeleportWhereType.TOWN);
    }
}
