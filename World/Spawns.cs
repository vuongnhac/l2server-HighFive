using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>One spawn slot. Coordinates are the home point of the unit it produces.</summary>
internal sealed class SpawnPoint:IPositionable
{
    readonly Species type;
    readonly List<Npc> spawned=[];
    int x,y,z=-10000,heading,instance,amount,current,scheduled,minDelay,maxDelay;
    bool respawn=true,randomWalk;
    internal NpcSpawnTemplate? Entry;
    public SpawnPoint(int npcId)=>type=Zone.Types.GetValueOrDefault(npcId)??throw new ArgumentException("No NPC template "+npcId);
    public SpawnPoint(Species species)=>type=species;
    public int getId()=>type.Id;
    public string? getName()=>Entry?.getSpawnTemplate().getName();
    public Species getTemplate()=>type;
    public int getX()=>x;
    public int getY()=>y;
    public int getZ()=>z;
    public int getHeading()=>heading;
    public Location getLocation()=>new(x,y,z,heading,instance);
    public void setXYZ(int a,int b,int c){x=a;y=b;z=c;}
    public void setXYZ(IPositionable at)=>setXYZ(at.getX(),at.getY(),at.getZ());
    public void setLocation(IPositionable at){setXYZ(at);heading=at.getHeading();}
    public void setHeading(int v)=>heading=v;
    public int getInstanceId()=>instance;
    public void setInstanceId(int v)=>instance=v;
    public int getAmount()=>amount;
    public void setAmount(int v)=>amount=v;
    public void setRandomWalking(bool v)=>randomWalk=v;
    public void stopRespawn()=>respawn=false;
    public void startRespawn()=>respawn=true;
    public bool isRespawnEnabled()=>respawn;
    public void setRespawnDelay(int seconds)=>setRespawnDelay(seconds,0);
    public void setRespawnDelay(int seconds,int random)
    {
        if(seconds==0){minDelay=maxDelay=0;return;}
        minDelay=Math.Max(1,seconds-random)*1000;maxDelay=Math.Max(1,seconds+random)*1000;
    }
    public int getRespawnDelay()=>(minDelay+maxDelay)/2;
    public int getRespawnMinDelay()=>minDelay;
    public int getRespawnMaxDelay()=>maxDelay;
    public Npc? getLastSpawn()=>spawned.LastOrDefault();
    public List<Npc> getSpawnedNpcs()=>[..spawned];
    public void setSpawnTemplate(NpcSpawnTemplate? entry)=>Entry=entry;
    public NpcSpawnTemplate? getNpcSpawnTemplate()=>Entry;
    internal SpawnGroup? Group=>Entry?.getGroup();
    /// <summary>The measured ground of the area it spawned in, if there is any.</summary>
    internal NpcSpawnTemplate? Measured=>Entry is {} e&&e.hasTerritory()&&e.Measured?e:null;
    internal bool HasTerritory=>Entry?.hasTerritory()==true;
    public bool isInsideSpawnTerritory(int a,int b)=>Entry?.isInsideTerritory(a,b)==true;
    /// <summary>Whether wandering may take the unit to this point.</summary>
    internal bool Allows(int a,int b)=>!HasTerritory||isInsideSpawnTerritory(a,b);
    /// <summary>Whether the unit counts as being home.</summary>
    internal bool Holds(Npc n)=>HasTerritory&&isInsideSpawnTerritory(n.X,n.Y)||n.isInsideRadius2D(x,y,z,NpcConfig.MAX_DRIFT_RANGE);
    public int init()
    {
        while(current<amount)if(doSpawn(false)==null)break;
        respawn=minDelay>0;return current;
    }
    public Npc? doSpawn()=>respawn?doSpawn(false):null;
    public Npc? doSpawn(bool animate)
    {
        if(type.Kind is "Pet" or "Decoy" or "Trap"){current++;return null;}
        var npc=type.Kind=="Door"?null:new Npc(type);
        if(npc==null)return null;
        npc.InstanceId=instance;if(animate)npc.setShowSummonAnimation(true);
        return Initialize(npc);
    }
    /// <summary>Puts a monster of the spawn tables somewhere near its place, where it can walk to from there.</summary>
    void Scatter(Npc npc)
    {
        int reach=RandomSpawnsConfig.MOB_MAX_SPAWN_RANGE;
        if(!RandomSpawnsConfig.ENABLE_RANDOM_MONSTER_SPAWNS||reach<=0||instance!=0||type.Kind!="Monster"||type.Flying||!npc.isMonster()||RandomSpawnsConfig.MOBS_LIST_NOT_RANDOM.Contains(type.Id)
            ||WalkingManager.getInstance().isTargeted(npc)||npc.Params.getBoolean("disableRandomWalk",false)||npc.isInsideZone(ZoneId.WATER))return;
        var geo=GeoEngine.getInstance();
        if(!geo.hasGeo(x,y))
        {
            // Without geodata only points known to be on the ground will do.
            if(Entry!.Measured&&Entry.Stroll(npc,reach) is {} spot){setXYZ(spot.getX(),spot.getY(),spot.getZ());(npc.X,npc.Y,npc.Z)=(x,y,z);}
            return;
        }
        int tx=x+Rnd.get(-reach,reach),ty=y+Rnd.get(-reach,reach);
        if(!geo.canMoveToTarget(x,y,z,tx,ty,z,instance)||!geo.canSeeTarget(x,y,z,tx,ty,z,instance))return;
        setXYZ(tx,ty,geo.getHeight(tx,ty,z));(npc.X,npc.Y,npc.Z)=(x,y,npc.Settle(x,y,z,24));
    }
    Npc? Initialize(Npc npc)
    {
        if(Entry!=null)
        {
            if(Entry.getSpawnLocation() is not {} at)return null;
            setLocation(at);
        }
        else if(x==0&&y==0){Java.LOGGER.warning("Spawn "+type.Id+" has no location");return null;}
        npc.Params=Entry?.Merge(type)??new(type.getParameters());
        npc.Prepare(this,heading==-1?Rnd.get(61794):heading);
        if(Entry!=null&&heading!=-1)Scatter(npc);
        npc.setRandomWalking(randomWalk&&!npc.Params.getBoolean("disableRandomWalk",false));
        spawned.Add(npc);current++;
        npc.Appear();
        if(npc.isMonster()&&npc.Escorted&&!npc.Removed)
        {
            npc.getMinionList().spawnMinions(npc.getParameters().getMinionList("Privates"));
            if(Entry!=null)npc.getMinionList().spawnMinions(Entry.getMinions());
        }
        return npc;
    }
    public void decreaseCount(Npc npc)
    {
        if(!spawned.Remove(npc))return;
        current--;
        if(respawn&&scheduled+current<amount)
        {
            scheduled++;
            bool raid=type.Kind=="RaidBoss"&&Entry?.hasDBSave()==true;
            int low=raid?(int)(minDelay*NpcConfig.RAID_MIN_RESPAWN_MULTIPLIER):minDelay,high=raid?Math.Max(low,(int)(maxDelay*NpcConfig.RAID_MAX_RESPAWN_MULTIPLIER)):maxDelay;
            long delay=low!=high?Rnd.get(low,high):low;
            ThreadPool.schedule(()=>{scheduled--;respawnNpc(npc);},delay);
            if(Entry?.hasDBSave()==true)DatabaseSpawnManager.getInstance().Died(type.Id,GameWorld.Millis+delay);
        }
        Entry?.Released(npc);
    }
    public void respawnNpc(Npc old)
    {
        if(!respawn||old.Present||amount>0&&current>=amount)return;
        if(instance==0&&GameWorld.Current.Exile.Closed){GameWorld.Current.Exile.Later(this,old);return;}
        if(Entry?.hasDBSave()==true)DatabaseSpawnManager.getInstance().Returned(type.Id);
        Initialize(old);
    }
    public bool deleteLastNpc()=>getLastSpawn()?.deleteMe()==true;
}
internal enum SpawnSelection {ALL,RANDOM,RANDOM_FILL}
internal sealed class NpcSpawnTemplate
{
    readonly SpawnTemplate area;
    readonly SpawnGroup group;
    readonly XElement source;
    readonly int id,count,delay,random;
    readonly bool animate,save;
    readonly (Location At,double Chance)[] places;
    readonly StatSet? parameters;
    readonly List<MinionHolder> minions;
    readonly HashSet<Npc> spawned=[];
    internal int Reserved;
    internal NpcSpawnTemplate(SpawnTemplate area,SpawnGroup group,XElement e)
    {
        this.area=area;this.group=group;source=e;
        id=(int)e.Attribute("id")!;count=(int?)e.Attribute("count")??1;
        delay=(int)(StatSet.Duration((string?)e.Attribute("respawnTime"))/1000);random=(int)(StatSet.Duration((string?)e.Attribute("respawnRandom"))/1000);
        animate=(bool?)e.Attribute("spawnAnimation")==true;save=(bool?)e.Attribute("dbSave")==true;
        if(e.Attribute("x")!=null)places=[(new((int)e.Attribute("x")!,(int)e.Attribute("y")!,(int)e.Attribute("z")!,(int?)e.Attribute("heading")??0),100)];
        else places=e.Element("locations")?.Elements("location").Select(l=>(new Location((int)l.Attribute("x")!,(int)l.Attribute("y")!,(int)l.Attribute("z")!,(int?)l.Attribute("heading")??0),(double)l.Attribute("chance")!)).ToArray()??[];
        var own=e.Element("parameters");
        if(own!=null||area.Parameters!=null)
        {
            parameters=new();
            if(area.Parameters!=null)parameters.merge(area.Parameters);
            if(own!=null)parameters.merge(StatSet.Parse(own));
        }
        minions=e.Element("minions")?.Elements("minion").Select(MinionHolder.Parse).ToList()??[];
    }
    internal NpcSpawnTemplate Clone(SpawnGroup to)=>new(area,to,source);
    public int getId()=>id;
    public int getCount()=>count;
    public SpawnGroup getGroup()=>group;
    public SpawnTemplate getSpawnTemplate()=>area;
    public StatSet? getParameters()=>parameters;
    public List<MinionHolder> getMinions()=>minions;
    public bool hasDBSave()=>save;
    public List<Npc> getSpawnedNpcs()=>[..spawned];
    /// <summary>Spawn parameters override those of the template.</summary>
    internal StatSet Merge(Species type)
    {
        var set=new StatSet(type.getParameters());
        if(parameters!=null)set.merge(parameters);
        return set;
    }
    List<Shape> Areas=>group.Territories.Count>0?group.Territories:area.Territories;
    List<Shape> Banned=>group.Territories.Count>0?group.Banned:area.Banned;
    public bool hasTerritory()=>Areas.Count>0;
    public bool isInsideTerritory(int x,int y)=>Areas.Any(a=>a.Contains(x,y))&&!Banned.Any(b=>b.Contains(x,y));
    (int X,int Y,int Z)[] Dry(Shape area)=>Banned is {Count:>0} closed?[..area.Known.Where(p=>!closed.Any(b=>b.Contains(p.X,p.Y)))]:area.Known;
    /// <summary>A point on the ground within reach of a wandering unit, null if none is known.</summary>
    internal Location? Stroll(Npc n,int reach)
    {
        var near=Areas.SelectMany(Dry).Where(p=>double.Hypot((double)p.X-n.X,(double)p.Y-n.Y) is var way&&way>=20&&way<=reach&&Math.Abs(p.Z+n.getCollisionHeight()-n.Z)<=Math.Max(40,way*.6)).ToArray();
        if(near.Length==0)return null;
        var (x,y,z)=near[Rnd.get(near.Length)];return new(x,y,Ground.On(z,n.getCollisionHeight()));
    }
    internal bool Measured=>Areas.Any(a=>a.Known.Length>0);
    public Location? getSpawnLocation()
    {
        if(places.Length>0)
        {
            double roll=100*Rnd.nextDouble(),sum=0;
            foreach(var (at,chance) in places)if(roll<=(sum+=chance))
            {
                var place=at.clone();place.setZ(Ground.Height(NpcData.getInstance().getTemplate(id),place.getX(),place.getY(),place.getZ()));return place;
            }
            return null;
        }
        if(Areas.Count==0)return null;
        var ground=Areas[Rnd.get(Areas.Count)];
        var banned=Banned;
        // Without geodata the measured points tell where the ground is.
        if(GeoEngine.getInstance() is var map&&!map.hasGeo(ground.MinX,ground.MinY)&&!map.hasGeo(ground.MaxX,ground.MaxY)&&Dry(ground) is {Length:>0} known)
        {
            var (x,y,z)=known[Rnd.get(known.Length)];return new(x,y,Ground.On(z,NpcData.getInstance().getTemplate(id)?.Height??0),-1);
        }
        Location point=ground.RandomPoint();
        for(int i=0;i<100&&banned.Any(b=>b.Contains(point.getX(),point.getY()));i++)point=ground.RandomPoint();
        // Where the ground height is unknown, units stand at the bottom of their territory.
        var geo=GeoEngine.getInstance();
        if(!geo.hasGeo(point.getX(),point.getY()))point.setZ(ground.Low+Math.Min(20,Math.Max(0,ground.High-ground.Low)/2));
        else
        {
            // Another floor of the same building is not part of the territory.
            for(int i=0;i<100&&geo.getHeight(point) is var h&&(h<ground.Low||h>ground.High||banned.Any(b=>b.Contains(point.getX(),point.getY())));i++)point=ground.RandomPoint();
            point.setZ(Math.Clamp(geo.getHeight(point),ground.Low,ground.High)+(NpcData.getInstance().getTemplate(id) is {} one?GeoEngine.Taller(one.Height):0));
        }
        point.setHeading(-1);return point;
    }
    public void spawn(WorldInstance? instance){for(int i=0;i<count;i++)spawnOne(instance);}
    public bool spawnOne(WorldInstance? instance)
    {
        if(!Zone.Types.TryGetValue(id,out var type)||type.Kind=="Defender")return false;
        var point=new SpawnPoint(type);
        point.setInstanceId(instance?.getId()??0);point.setAmount(1);
        bool returns=group.getSelection()==SpawnSelection.ALL&&delay>0;
        point.setRespawnDelay(delay,random);
        if(returns)point.startRespawn();else point.stopRespawn();
        point.setSpawnTemplate(this);
        SpawnTable.getInstance().addSpawn(point);
        if(save&&DatabaseSpawnManager.getInstance().Waiting(id) is {} until)
        {
            var absent=new Npc(type);
            ThreadPool.schedule(()=>{if(point.isRespawnEnabled()){point.respawnNpc(absent);spawned.Add(absent);}},until-GameWorld.Millis);
            return true;
        }
        if(point.doSpawn(animate) is not {} npc){SpawnTable.getInstance().removeSpawn(point);return false;}
        spawned.Add(npc);return true;
    }
    internal void Released(Npc npc)
    {
        if(group.getSelection()==SpawnSelection.ALL)return;
        if(spawned.Remove(npc)&&npc.getSpawn() is {} s)SpawnTable.getInstance().removeSpawn(s);
        group.UnitGone(this,npc.getWorldInstance());
    }
    public void despawn()
    {
        Reserved=0;
        var all=spawned.ToArray();spawned.Clear();
        foreach(var npc in all)
        {
            if(npc.getSpawn() is {} s){s.stopRespawn();s.setSpawnTemplate(null);SpawnTable.getInstance().removeSpawn(s);}
            npc.deleteMe();
        }
    }
    internal (int Min,int Max) Delay=>(Math.Max(1,delay-random)*1000,Math.Max(1,delay+random)*1000);
}
internal sealed class SpawnGroup
{
    readonly SpawnTemplate area;
    readonly XElement source;
    readonly List<NpcSpawnTemplate> entries=[];
    readonly SpawnSelection selection;
    readonly int maximum;
    int reserved;
    bool active=true;
    internal readonly List<Shape> Territories,Banned;
    internal SpawnGroup(SpawnTemplate area,XElement e,IEnumerable<XElement> rows)
    {
        this.area=area;source=e;
        bool named=e.Name=="group";
        selection=!named?SpawnSelection.ALL:((string?)e.Attribute("selection"))?.ToLowerInvariant() switch{"random"=>SpawnSelection.RANDOM,"randomfill"=>SpawnSelection.RANDOM_FILL,_=>SpawnSelection.ALL};
        maximum=named?(int?)e.Attribute("maximumNpc")??0:0;
        Territories=named?SpawnTemplate.Shapes(e,"territory"):[];Banned=named?SpawnTemplate.Shapes(e,"banned_territory"):[];
        foreach(var row in rows)if(Zone.Types.ContainsKey((int)row.Attribute("id")!))entries.Add(new(area,this,row));
    }
    public string? getName()=>source.Name=="group"?(string?)source.Attribute("name"):null;
    /// <summary>True for those that only come out at night, false for those of the day.</summary>
    internal bool? Phase=>DayNightSpawns.Phase(getName());
    public bool isSpawningByDefault()=>source.Name!="group"||(bool?)source.Attribute("spawnByDefault")!=false;
    public SpawnSelection getSelection()=>selection;
    public int getMaximumNpc()=>maximum;
    public int getAliveOrReserved()=>reserved;
    public bool isActive()=>active;
    public void setActive(bool v)=>active=v;
    public List<NpcSpawnTemplate> getSpawns()=>entries;
    public List<NpcSpawnTemplate> getSpawnsById(int id)=>entries.Where(e=>e.getId()==id).ToList();
    bool Reserve(NpcSpawnTemplate e,int n)
    {
        if(selection!=SpawnSelection.RANDOM&&maximum>0&&reserved+n>maximum||e.Reserved+n>e.getCount())return false;
        e.Reserved+=n;reserved+=n;return true;
    }
    void Release(NpcSpawnTemplate e,int n){e.Reserved-=n;reserved-=n;}
    void Fill(NpcSpawnTemplate e,int n,WorldInstance? instance)
    {
        if(!active){Release(e,n);return;}
        for(int i=0;i<n;i++)if(!e.spawnOne(instance))Release(e,1);
    }
    internal void UnitGone(NpcSpawnTemplate dead,WorldInstance? instance)
    {
        dead.Reserved--;reserved--;
        if(!active)return;
        var next=entries[Rnd.get(entries.Count)];
        if(!Reserve(next,1))return;
        var (min,max)=next.Delay;
        ThreadPool.schedule(()=>{if(instance==null||InstanceManager.getInstance().getInstance(instance.getId())!=null)Fill(next,1,instance);},min==max?min:Rnd.get(min,max));
    }
    public void spawnAll()=>spawnAll(null);
    public void spawnAll(WorldInstance? instance)
    {
        if(selection==SpawnSelection.ALL){foreach(var e in entries)e.spawn(instance);return;}
        if(entries.Count==0)return;
        if(selection==SpawnSelection.RANDOM)
        {
            var e=entries[Rnd.get(entries.Count)];
            if(Reserve(e,e.getCount()))Fill(e,e.getCount(),instance);
            return;
        }
        for(int i=0;i<maximum;i++)
        {
            var e=entries[Rnd.get(entries.Count)];
            if(Reserve(e,1))Fill(e,1,instance);
        }
    }
    public void despawnAll(){reserved=0;foreach(var e in entries)e.despawn();}
    internal SpawnGroup Clone(SpawnTemplate to)=>new(to,source,entries.Count==0?[]:source.Elements("npc"));
}
internal sealed class SpawnTemplate
{
    readonly XElement source;
    readonly List<SpawnGroup> groups=[];
    internal readonly StatSet? Parameters;
    internal readonly List<Shape> Territories,Banned;
    internal SpawnTemplate(XElement e)
    {
        source=e;Territories=Shapes(e,"territory");Banned=Shapes(e,"banned_territory");
        if(e.Element("parameters") is {} p)Parameters=StatSet.Parse(p);
        foreach(var g in e.Elements("group"))groups.Add(new(this,g,g.Elements("npc")));
        if(e.Element("npc")!=null)groups.Add(new(this,e,e.Elements("npc")));
    }
    internal static List<Shape> Shapes(XElement e,string kind)=>e.Element("territories")?.Elements(kind).Select(Shape.Parse).ToList()??[];
    internal SpawnTemplate Clone()=>new(source);
    public string? getName()=>(string?)source.Attribute("name");
    public bool isSpawningByDefault()=>(bool?)source.Attribute("spawnByDefault")!=false;
    public List<SpawnGroup> getGroups()=>groups;
    public List<SpawnGroup> getGroupsByName(string name)=>groups.Where(g=>name.Equals(g.getName(),StringComparison.OrdinalIgnoreCase)).ToList();
    public void spawnAll(WorldInstance? instance){foreach(var g in groups)if(g.isSpawningByDefault())g.spawnAll(instance);}
    public void spawnAllIncludingNotDefault(WorldInstance? instance){foreach(var g in groups)g.spawnAll(instance);}
    public void despawnAll(){foreach(var g in groups)g.despawnAll();}
}
/// <summary>The night, and the units that come or go with it (DayNightSpawns).</summary>
internal sealed class DayAndNight
{
    bool night;
    internal void Open()
    {
        night=GameTimeTaskManager.getInstance().isNight();
        foreach(var g in Groups(night))g.spawnAll();
        if(night)Tell();
        ThreadPool.scheduleAtFixedRate(Watch,1000,1000);
    }
    static List<SpawnGroup> Groups(bool phase)=>SpawnData.getInstance().getSpawns().SelectMany(t=>t.getGroups()).Where(g=>g.Phase==phase).ToList();
    void Tell()=>GameWorld.Current.Global.Raise(EventType.ON_DAY_NIGHT_CHANGE,null,new OnDayNightChange(night));
    void Watch()
    {
        if(GameTimeTaskManager.getInstance().isNight()==night)return;
        night=!night;
        foreach(var g in Groups(!night)){g.setActive(false);g.despawnAll();}
        foreach(var g in Groups(night)){g.setActive(true);g.spawnAll();}
        Tell();
    }
}
/// <summary>World spawns whose species belong to a shared script. All other field units stay per session.</summary>
internal sealed class SpawnData
{
    public static SpawnData getInstance()=>GameWorld.Current.Service<SpawnData>();
    static readonly Table<XElement[]> source=new(()=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","spawns"),"*.xml",SearchOption.AllDirectories)
        .Where(f=>!f.Contains("/custom/")&&!f.Contains("\\custom\\")).OrderBy(f=>f,StringComparer.Ordinal)
        .SelectMany(f=>XElement.Load(f).Elements("spawn")).ToArray());
    /// <summary>Rows of those who pass for players count only when the settings let them in.</summary>
    static IEnumerable<XElement> Rows=>source.Value.Where(e=>FakePlayersConfig.FAKE_PLAYERS_ENABLED||(string?)e.Attribute("name")!="FakePlayers");
    readonly Dictionary<string,SpawnGroup> named=new(StringComparer.OrdinalIgnoreCase);
    readonly List<SpawnTemplate> areas=[];
    /// <summary>Units the shared world owns for this set of script registrations.</summary>
    internal void Populate()
    {
        var ids=GameWorld.Current.Events.Claimed;
        foreach(var area in Rows)
        {
            var copy=new XElement(area);
            foreach(var row in copy.Descendants("npc").Where(n=>n.Parent!.Name.LocalName is "spawn" or "group"&&!ids.Contains((int)n.Attribute("id")!)).ToArray())
            {
                // Rolls and territories of a group stay together with its claimed members.
                if(row.Parent!.Name=="group"&&row.Parent.Elements("npc").Any(n=>ids.Contains((int)n.Attribute("id")!)))continue;
                row.Remove();
            }
            // A group left empty here may still be called by name, and must then come whole from the source.
            foreach(var g in copy.Elements("group").Where(g=>!g.Elements("npc").Any()).ToArray())g.Remove();
            if(!copy.Descendants("npc").Any())continue;
            var template=new SpawnTemplate(copy);
            areas.Add(template);
            foreach(var g in template.getGroups())if(g.getName() is {} name)named.TryAdd(name,g);
        }
        foreach(var t in areas)
        {
            if(!t.isSpawningByDefault())continue;
            foreach(var g in t.getGroups())if(g.Phase==null&&g.isSpawningByDefault()&&g.getAliveOrReserved()==0&&g.getSpawns().All(e=>e.getSpawnedNpcs().Count==0))g.spawnAll(null);
        }
        Populated=true;
    }
    internal bool Populated;
    public SpawnGroup? getSpawnGroupByName(string name)
    {
        if(named.TryGetValue(name,out var known))return known;
        foreach(var area in Rows)
            if(area.Elements("group").FirstOrDefault(g=>name.Equals((string?)g.Attribute("name"),StringComparison.OrdinalIgnoreCase)) is {} hit)
            {
                var copy=new XElement(area.Name,area.Attributes(),area.Element("territories"),area.Element("parameters"),hit);
                return named[name]=new SpawnTemplate(copy).getGroups()[0];
            }
        return null;
    }
    public List<SpawnTemplate> getSpawns()=>areas;
    /// <summary>Whether a static spawn row belongs to the shared world, so sessions must not create it too.</summary>
    internal static bool Owns(IReadOnlySet<int> ids,XElement row)
    {
        int id=(int)row.Attribute("id")!;
        if(ids.Contains(id))return true;
        return row.Parent?.Name=="group"&&row.Parent.Elements("npc").Any(n=>ids.Contains((int)n.Attribute("id")!));
    }
}
internal sealed class SpawnTable
{
    public static SpawnTable getInstance()=>GameWorld.Current.Service<SpawnTable>();
    readonly Dictionary<int,List<SpawnPoint>> points=[];
    public void addSpawn(SpawnPoint? p)
    {
        if(p==null)return;
        if(!points.TryGetValue(p.getId(),out var list))points[p.getId()]=list=[];
        if(!list.Contains(p))list.Add(p);
    }
    public void removeSpawn(SpawnPoint? p){if(p!=null&&points.TryGetValue(p.getId(),out var list))list.Remove(p);}
    public List<SpawnPoint> getSpawns(int id)=>points.TryGetValue(id,out var list)?[..list]:[];
    public SpawnPoint? getAnySpawn(int id)=>getSpawns(id).FirstOrDefault();
}
internal enum RaidBossStatus {ALIVE,DEAD,UNDEFINED}
/// <summary>Field raids keep their respawn time across restarts.</summary>
internal sealed class DatabaseSpawnManager
{
    public static DatabaseSpawnManager getInstance()=>GameWorld.Current.Service<DatabaseSpawnManager>();
    static Dictionary<int,long> Saved=>GameWorld.Current.Save.RaidRespawn;
    internal void Died(int id,long until){Saved[id]=until;GameWorld.Current.SaveRequested=true;}
    internal void Returned(int id){if(Saved.Remove(id))GameWorld.Current.SaveRequested=true;}
    internal long? Waiting(int id)=>Saved.TryGetValue(id,out long until)&&until>GameWorld.Millis?until:null;
    public RaidBossStatus getStatus(int id)
    {
        if(SpawnTable.getInstance().getSpawns(id).SelectMany(p=>p.getSpawnedNpcs()).Any(n=>n.Present&&!n.isDead()))return RaidBossStatus.ALIVE;
        return Waiting(id)!=null||SpawnTable.getInstance().getSpawns(id).Count>0?RaidBossStatus.DEAD:RaidBossStatus.UNDEFINED;
    }
}
internal sealed class MinionList(Npc master)
{
    readonly List<Npc> minions=[];
    readonly List<ScheduledFuture> tasks=[];
    public ICollection<Npc> getSpawnedMinions()=>minions.ToArray();
    public int getSpawnedMinionCount()=>minions.Count;
    public int countSpawnedMinions()=>minions.Count;
    public void spawnMinions(List<MinionHolder>? rows)
    {
        if(rows==null||master.isDead())return;
        foreach(var row in rows)
            for(int missing=row.getCount()-minions.Count(m=>m.getId()==row.Id);missing>0;missing--)
                if(row.Id!=0)spawnMinion(master,row.Id);
    }
    internal void onMinionSpawn(Npc m){if(!minions.Contains(m))minions.Add(m);}
    public void onMasterDie(bool force)
    {
        if(!master.isRaid()&&!force&&!NpcConfig.FORCE_DELETE_MINIONS)return;
        foreach(var m in minions.ToArray()){m.setLeader(null);m.deleteMe();}
        minions.Clear();
        foreach(var t in tasks)t.cancel(false);
        tasks.Clear();
    }
    public void onMinionDie(Npc m,int respawnTime)
    {
        if(respawnTime==0)m.setLeader(null);
        if(!minions.Remove(m))return;
        int wait=respawnTime<0?master.isRaid()?NpcConfig.RAID_MINION_RESPAWN_TIMER:0:respawnTime;
        if(wait>0&&!master.isDead())
            tasks.Add(ThreadPool.schedule(()=>
            {
                if(master.isDead()||!master.Present||m.Present)return;
                Place(master,m);
                if(master.Hate.Count==0)return;
                foreach(var (who,info) in master.Hate)m.Hate[who]=new(who){Hate=info.Hate,Damage=info.Damage};
                m.getAI().setIntentionAttack(m.Hate.Keys.First());
            },wait));
    }
    public void onAssist(Creature caller,Creature? attacker)
    {
        if(attacker==null)return;
        if(!master.isDead()&&!master.isInCombat())master.addDamageHate(attacker,0,1);
        bool boss=caller==master;
        int hate=(boss?10:1)*(master.isRaid()?10:1);
        foreach(var m in minions.ToArray())if(!m.isDead()&&(boss||!m.isInCombat()))m.addDamageHate(attacker,0,hate);
    }
    internal void onMasterTeleported()
    {
        foreach(var m in minions.ToArray())
        {
            if(m.isDead()||m.isMovementDisabled())continue;
            var (x,y)=Around(master);m.teleToLocation(x,y,m.Beside(master));
        }
    }
    static (int X,int Y) Around(Npc master)
    {
        const int radius=200;
        int min=(int)master.getCollisionRadius()+30;
        int x=Rnd.get(min*2,radius*2),y=Rnd.get(x,radius*2);
        y=(int)Math.Sqrt((double)y*y-(double)x*x);
        x=x>radius+min?master.X+x-radius:master.X-x+min;
        y=y>radius+min?master.Y+y-radius:master.Y-y+min;
        return (x,y);
    }
    public static Npc? spawnMinion(Npc master,int id)=>Zone.Types.TryGetValue(id,out var type)?Place(master,new Npc(type)):null;
    static Npc Place(Npc master,Npc m)
    {
        m.Effects.stopAllEffects();m.setLeader(master);m.InstanceId=master.InstanceId;
        var (x,y)=Around(master);var at=master.T.Flying?new Location(x,y,master.Z):GeoEngine.getInstance().getValidLocation(master.X,master.Y,master.Z,x,y,master.Z,master.InstanceId);
        m.ResetState();
        m.X=at.getX();m.Y=at.getY();m.Z=m.Settle(m.X,m.Y,at.getZ()+m.Beside(master)-master.Z);m.Heading=master.Heading;
        m.setRandomWalking(false);m.setIsRaidMinion(master.isRaid());
        master.getMinionList().onMinionSpawn(m);
        m.Appear();
        return m;
    }
}

internal enum FollowPosition {FRONT=0,FRONT_RIGHT=45,RIGHT=90,BACK_RIGHT=135,BACK=180,BACK_LEFT=225,LEFT=270,FRONT_LEFT=315}
internal sealed record WalkNode(int X,int Y,int Z,int Delay,bool Run,NpcStringId? Line,string Text,int Talker):IPositionable
{
    public int getX()=>X;
    public int getY()=>Y;
    public int getZ()=>Z;
    public int getHeading()=>0;
    public Location getLocation()=>new(X,Y,Z);
}
internal sealed class WalkRoute(string name,List<WalkNode> nodes,bool repeat,string style,int right,int left)
{
    internal readonly List<WalkRoute> Followers=[];
    internal int FollowerId,LeaderId,Distance;
    internal FollowPosition Position=FollowPosition.BACK;
    internal string Name=>name;
    internal List<WalkNode> Nodes=>nodes;
    internal bool Repeat=>repeat;
    internal string Style=>style;
    internal int Right=>right;
    internal int Left=>left;
    internal bool Follows=>FollowerId>0;
}
/// <summary>Patrol routes: waiting at points, followers, and pausing for combat.</summary>
internal sealed class WalkingManager
{
    public static WalkingManager getInstance()=>GameWorld.Current.Service<WalkingManager>();
    sealed class Walk(Npc npc,WalkRoute route)
    {
        internal readonly Npc Npc=npc;
        internal readonly WalkRoute Route=route;
        internal int Cursor,Step=1,Attempts,Ticks,LastX,LastY;
        internal long WaitUntil;
        internal bool ForFollowers,Suspended;
        internal Npc? Target;
        internal readonly List<Npc> Followers=[];
        internal WalkNode Node=>Route.Nodes[Math.Clamp(Cursor,0,Route.Nodes.Count-1)];
        internal WalkNode Previous=>Route.Nodes[Math.Clamp(Cursor-Step,0,Route.Nodes.Count-1)];
        /// <returns>True when the end of the route was reached.</returns>
        internal bool Advance()
        {
            int n=Route.Nodes.Count;
            if(Route.Style=="random")
            {
                if(n>1){int next=Cursor;while(next==Cursor)next=Rnd.get(n);Cursor=next;}
                return false;
            }
            Cursor+=Step;
            if(Cursor>=n)
            {
                if(Route.Style=="back"){Step=-1;Cursor=Math.Max(0,n-2);}
                else if(Route.Style=="cycle"){Step=1;Cursor=0;}
                else if(Route.Style=="conveyor"){if(Npc.getSpawn() is {} s)Npc.teleToLocation(s.getLocation());Step=1;Cursor=0;}
                return true;
            }
            if(Cursor<0){Cursor=Math.Min(1,n-1);Step=1;}
            return false;
        }
    }
    static readonly Table<(Dictionary<string,WalkRoute> Routes,Dictionary<(int,int,int,int),string> Attached,HashSet<int> Targets)> data=new(Load);
    readonly Dictionary<Npc,Walk> walks=[];
    ScheduledFuture? pulse;
    static (Dictionary<string,WalkRoute>,Dictionary<(int,int,int,int),string>,HashSet<int>) Load()
    {
        string folder=Path.Combine(AppContext.BaseDirectory,"Data","routes");
        return Read(Directory.GetFiles(folder,"*.xml").OrderBy(f=>f,StringComparer.Ordinal).SelectMany(f=>XElement.Load(f).Elements("route")));
    }
    /// <summary>Routes a script brings along, for this world only.</summary>
    readonly Dictionary<string,WalkRoute> learned=[];
    internal ICollection<WalkRoute> Learn(IEnumerable<XElement> rows){var routes=Read(rows).Item1;foreach(var (name,route) in routes)learned[name]=route;return routes.Values;}
    static (Dictionary<string,WalkRoute>,Dictionary<(int,int,int,int),string>,HashSet<int>) Read(IEnumerable<XElement> rows)
    {
        var routes=new Dictionary<string,WalkRoute>();var attached=new Dictionary<(int,int,int,int),string>();var targets=new HashSet<int>();
        foreach(var r in rows)
        {
            string name=(string)r.Attribute("name")!;
            var nodes=r.Elements("point").Select(p=>new WalkNode((int)p.Attribute("X")!,(int)p.Attribute("Y")!,(int)p.Attribute("Z")!,(int?)p.Attribute("delay")??0,(bool?)p.Attribute("run")==true,
                p.Attribute("string")==null&&(int?)p.Attribute("npcStringId") is {} line?(NpcStringId)line:null,(string?)p.Attribute("string")??"",(int?)p.Attribute("talkerNpcId")??0)).ToList();
            if(nodes.Count==0)continue;
            var first=r.Element("target");
            var route=new WalkRoute(name,nodes,(bool?)r.Attribute("repeat")==true,((string?)r.Attribute("repeatStyle")??"").ToLowerInvariant(),(int?)first?.Attribute("rhand")??0,(int?)first?.Attribute("lhand")??0);
            foreach(var t in r.Elements("target")){int id=(int)t.Attribute("id")!;attached[(id,(int)t.Attribute("spawnX")!,(int)t.Attribute("spawnY")!,(int)t.Attribute("spawnZ")!)]=name;targets.Add(id);}
            if(first!=null)foreach(var f in r.Elements("follower"))
            {
                int id=(int)f.Attribute("id")!;
                route.Followers.Add(new(name+"_follower_"+id,nodes,true,"",(int?)f.Attribute("rhand")??0,(int?)f.Attribute("lhand")??0)
                {
                    FollowerId=id,LeaderId=(int)first.Attribute("id")!,Distance=(int?)f.Attribute("distance")??50,
                    Position=Enum.Parse<FollowPosition>((string?)f.Attribute("position")??"BACK",true)
                });
                targets.Add(id);
            }
            routes[name]=route;
        }
        return (routes,attached,targets);
    }
    public bool IsWalker(Npc n)=>walks.ContainsKey(n);
    public bool isTargeted(Npc n)=>data.Value.Targets.Contains(n.getId());
    public bool isOnWalk(Npc n)=>walks.TryGetValue(n,out var w)&&!w.Suspended;
    public string getRouteName(Npc n)=>walks.TryGetValue(n,out var w)?w.Route.Name:"";
    internal void onSpawn(Npc n)
    {
        if(n.getSpawn() is {} s&&data.Value.Attached.TryGetValue((n.getId(),s.getX(),s.getY(),s.getZ()),out var name))startMoving(n,name);
    }
    public void startMoving(Npc? n,string? routeName)
    {
        if(n==null||n.isDead()||routeName==null||!learned.TryGetValue(routeName,out var route)&&!data.Value.Routes.TryGetValue(routeName,out route))return;
        if(walks.TryGetValue(n,out var known))
        {
            if(known.Route==route){known.Suspended=false;if(known.WaitUntil==0&&Free(n))Go(known);return;}
            cancelMoving(n);
        }
        var walk=new Walk(n,route);
        if(n.X==walk.Node.X&&n.Y==walk.Node.Y)walk.Advance();
        if(!n.isInsideRadius3D(walk.Node,3000))n.teleToLocation(walk.Node);
        Hold(n,route);walks[n]=walk;
        foreach(var f in route.Followers)Follower(walk,f);
        pulse??=ThreadPool.scheduleAtFixedRate(Pulse,1000,1000);
        if(Free(n))Go(walk);
    }
    static bool Free(Npc n)=>n.getAI().getIntention() is Intention.ACTIVE or Intention.IDLE;
    static void Hold(Npc n,WalkRoute r){if(r.Right>0)n.setRHandId(r.Right);if(r.Left>0)n.setLHandId(r.Left);}
    public void cancelMoving(Npc n)
    {
        if(!walks.Remove(n,out var walk))return;
        foreach(var f in walk.Followers.ToArray()){walks.Remove(f);f.deleteMe();}
    }
    public void resumeMoving(Npc n){if(walks.TryGetValue(n,out var w))startMoving(n,w.Route.Name);}
    public void stopMoving(Npc n,bool suspend,bool byAttack)
    {
        if(!walks.TryGetValue(n,out var w))return;
        w.Suspended=suspend;n.stopMove(null);n.getAI().setIntentionActive();
    }
    internal void Forget(Npc n)=>cancelMoving(n);
    internal void onArrived(Npc n)
    {
        if(!walks.TryGetValue(n,out var walk)||walk.Route.Follows)return;
        GameWorld.Current.Events.NodeArrived(n);
        if(!walks.TryGetValue(n,out walk)||walk.Suspended||walk.WaitUntil>0||!n.isInsideRadius2D(walk.Node,10))return;
        walk.Attempts=0;
        Speak(walk,walk.Node);
        n.broadcastInfo();
        var node=walk.Node;
        if(walk.Advance()&&!Finish(walk))return;
        if(walk.Followers.Count>0){walk.ForFollowers=true;return;}
        if(node.Delay>0)walk.WaitUntil=GameWorld.Now+node.Delay*1000L;else Go(walk);
    }
    /// <returns>Whether the walk continues.</returns>
    bool Finish(Walk walk)
    {
        GameWorld.Current.Events.RouteFinished(walk.Npc);
        if(!walk.Route.Repeat){cancelMoving(walk.Npc);return false;}
        return walks.GetValueOrDefault(walk.Npc)==walk;
    }
    void Speak(Walk walk,WalkNode node)
    {
        if(node.Line==null&&node.Text.Length==0)return;
        var speaker=node.Talker==0?walk.Npc:walk.Followers.Find(f=>f.getId()==node.Talker&&!f.isDead()&&f.Present);
        if(speaker==null)return;
        if(node.Line is {} line)speaker.broadcastSay(ChatType.NPC_GENERAL,line);else speaker.broadcastSay(ChatType.NPC_GENERAL,node.Text);
    }
    static void Go(Walk walk)
    {
        if(walk.Node.Run)walk.Npc.setRunning();else walk.Npc.setWalking();
        walk.Npc.getAI().setIntentionMoveTo(walk.Node);GameWorld.Current.Wake(walk.Npc);
    }
    void Follower(Walk leader,WalkRoute route)
    {
        if(!Zone.Types.ContainsKey(route.FollowerId))return;
        var point=new SpawnPoint(route.FollowerId);
        point.setXYZ(leader.Npc.X+10,leader.Npc.Y+10,leader.Npc.Z);point.setHeading(leader.Npc.Heading);point.setInstanceId(leader.Npc.InstanceId);point.setAmount(1);point.stopRespawn();
        if(point.doSpawn(false) is not {} n)return;
        Hold(n,route);walks[n]=new(n,route){Target=leader.Npc};leader.Followers.Add(n);
    }
    static bool Lost(Npc n)=>n.isDead()||!n.Present;
    static (int X,int Y) Beside(double leg,WalkRoute route,int x,int y)
    {
        double angle=leg+(int)route.Position*Math.PI/180;
        return (x+(int)(Math.Cos(angle)*route.Distance),y+(int)(Math.Sin(angle)*route.Distance));
    }
    void Pulse()
    {
        foreach(var walk in walks.Values.ToArray())
        {
            if(walks.GetValueOrDefault(walk.Npc)!=walk)continue;
            if(Lost(walk.Npc)){cancelMoving(walk.Npc);continue;}
            if(walk.Suspended)continue;
            if(walk.Route.Follows)Follow(walk);else Lead(walk);
        }
    }
    void Lead(Walk walk)
    {
        var n=walk.Npc;
        foreach(var route in walk.Route.Followers)
        {
            var f=walk.Followers.Find(o=>o.getId()==route.FollowerId);
            if(f==null)Follower(walk,route);
            else if(Lost(f)){walks.Remove(f);walk.Followers.Remove(f);Follower(walk,route);}
        }
        if(n.hasMinions())foreach(var m in n.getMinionList().getSpawnedMinions())
        {
            if(m.isDead()||m.isMoving()||m.isInCombat()||m.isMovementDisabled()||m.calculateDistance2D(n)<=200)continue;
            if(n.isRunning())m.setRunning();else m.setWalking();
            double angle=Rnd.nextDouble()*2*Math.PI;int distance=Rnd.get(50,100);
            m.MoveTo(n.X+(int)(Math.Cos(angle)*distance),n.Y+(int)(Math.Sin(angle)*distance),m.Beside(n));GameWorld.Current.Wake(m);
        }
        if(walk.ForFollowers)
        {
            if(!Formed(walk)&&++walk.Ticks<=30)return;
            walk.Ticks=0;walk.ForFollowers=false;
            if(walk.Previous.Delay>0)walk.WaitUntil=GameWorld.Now+walk.Previous.Delay*1000L;else Go(walk);
            return;
        }
        if(walk.WaitUntil>0)
        {
            if(GameWorld.Now>=walk.WaitUntil){walk.WaitUntil=0;Go(walk);}
            return;
        }
        bool near=walk.Followers.All(f=>Lost(f)||f.calculateDistance2D(n)<=150);
        if(Free(n))
        {
            if(!near&&++walk.Ticks<=30)return;
            walk.Ticks=0;
            if(++walk.Attempts>5){walk.Attempts=0;if(walk.Advance()&&!Finish(walk))return;}
            Go(walk);
        }
        else if(n.getAI().getIntention()==Intention.MOVE_TO&&walk.Followers.Any(f=>!Lost(f)&&f.calculateDistance2D(n)>300)){n.stopMove(null);n.getAI().setIntentionActive();}
    }
    bool Formed(Walk walk)
    {
        double leg=Math.Atan2((double)walk.Node.Y-walk.Npc.Y,(double)walk.Node.X-walk.Npc.X);
        foreach(var f in walk.Followers)
        {
            if(Lost(f)||!walks.TryGetValue(f,out var own))continue;
            var (x,y)=Beside(leg,own.Route,walk.Npc.X,walk.Npc.Y);
            if(f.calculateDistance2D(x,y,f.Z)>50)return false;
        }
        return true;
    }
    void Follow(Walk walk)
    {
        var n=walk.Npc;
        if(walk.Target is not {} leader||Lost(leader)||!walks.TryGetValue(leader,out var lead))return;
        double leg=Math.Atan2((double)lead.Node.Y-leader.Y,(double)lead.Node.X-leader.X);
        if(lead.ForFollowers)
        {
            var (tx,ty)=Beside(leg,walk.Route,leader.X,leader.Y);
            if(n.calculateDistance2D(tx,ty,n.Z)>50){walk.LastX=tx;walk.LastY=ty;n.MoveTo(tx,ty,leader.Z);GameWorld.Current.Wake(n);}
            else if(n.isMoving())n.stopMove(null);
            return;
        }
        var node=lead.Node;var (x,y)=Beside(leg,walk.Route,node.X,node.Y);
        if(n.calculateDistance2D(node)+walk.Route.Distance<leader.calculateDistance2D(node)){if(n.isMoving())n.stopMove(null);return;}
        double gap=n.calculateDistance2D(leader);
        if(gap>walk.Route.Distance*1.5||node.Run)n.setRunning();else n.setWalking();
        if(node.X==walk.LastX&&node.Y==walk.LastY&&(n.isMoving()||n.calculateDistance2D(x,y,node.Z)<50&&gap<walk.Route.Distance*2))return;
        walk.LastX=node.X;walk.LastY=node.Y;n.MoveTo(x,y,node.Z);GameWorld.Current.Wake(n);
    }
}

/// <summary>Hellbound's inhabitants that shared scripts drive. They come and go with the level of the island.</summary>
internal sealed class IslandPopulation
{
    readonly List<(HighFiveQuests.HellboundSpawns.Entry Row,SpawnPoint Point)> rows=[];
    int level=-1;
    internal void Open()
    {
        var ids=GameWorld.Current.Events.Claimed;
        foreach(var row in HighFiveQuests.HellboundSpawns.Entries.Where(e=>ids.Contains(e.Home.Type.Id)))
        {
            var point=new SpawnPoint(row.Home.Type);
            point.setXYZ(row.Home.X,row.Home.Y,row.Home.Z);point.setHeading(row.Home.Heading);point.setAmount(1);
            point.setRespawnDelay(row.Home.Delay/1000,row.Spread/1000);rows.Add((row,point));
        }
        if(rows.Count==0)return;
        Watch();ThreadPool.scheduleAtFixedRate(Watch,5000,5000);
    }
    void Watch()
    {
        int now=HellboundEngine.getInstance().getLevel();
        if(now==level)return;
        level=now;
        foreach(var (row,point) in rows)
        {
            bool wanted=now>0&&now>=row.Min&&now<=row.Max,here=point.getSpawnedNpcs().Count>0;
            if(wanted&&!here)point.init();
            else if(!wanted){point.stopRespawn();foreach(var n in point.getSpawnedNpcs())n.deleteMe();}
        }
    }
}
