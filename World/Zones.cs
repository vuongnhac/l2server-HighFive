using System.Globalization;
using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

internal enum ZoneId {PVP,PEACE,SIEGE,MOTHER_TREE,CLAN_HALL,LANDING,NO_LANDING,WATER,JAIL,MONSTER_TRACK,CASTLE,SWAMP,NO_SUMMON_FRIEND,FORT,NO_STORE,NO_PVP,TOWN,SCRIPT,HQ,DANGER_AREA,ALTERED,NO_BOOKMARK,NO_ITEM_DROP,NO_RESTART,ONLY_PVE,NO_ESCAPE}
/// <summary>Cuboid, polygon or cylinder with a height range.</summary>
internal sealed class Shape
{
    readonly int[] xs,ys;
    readonly int radius;
    readonly bool round;
    public readonly int MinX,MinY,MaxX,MaxY,Low,High;
    internal Shape(string kind,(int X,int Y)[] nodes,int low,int high,int radius)
    {
        round=kind=="Cylinder";this.radius=radius;
        if(kind=="Cuboid"&&nodes.Length==2)nodes=[nodes[0],(nodes[1].X,nodes[0].Y),nodes[1],(nodes[0].X,nodes[1].Y)];
        xs=nodes.Select(n=>n.X).ToArray();ys=nodes.Select(n=>n.Y).ToArray();
        (Low,High)=low<=high?(low,high):(high,low);
        MinX=xs.Min()-radius;MaxX=xs.Max()+radius;MinY=ys.Min()-radius;MaxY=ys.Max()+radius;
    }
    internal static Shape Parse(XElement e)
    {
        var nodes=e.Elements("node").Select(n=>((int?)n.Attribute("X")??(int)n.Attribute("x")!,(int?)n.Attribute("Y")??(int)n.Attribute("y")!)).ToArray();
        return new((string?)e.Attribute("shape")??"NPoly",nodes,(int?)e.Attribute("minZ")??-99999,(int?)e.Attribute("maxZ")??99999,(int?)e.Attribute("rad")??0);
    }
    public bool Contains(int x,int y)
    {
        if(x<MinX||x>MaxX||y<MinY||y>MaxY)return false;
        if(round)return double.Hypot((double)x-xs[0],(double)y-ys[0])<=radius;
        bool inside=false;
        for(int i=0,j=xs.Length-1;i<xs.Length;j=i++)
            if((ys[i]>y)!=(ys[j]>y)&&x<(double)(xs[j]-xs[i])*(y-ys[i])/(ys[j]-ys[i])+xs[i])inside=!inside;
        return inside;
    }
    (int X,int Y,int Z)[]? ground;
    /// <summary>Points known to lie on the ground, for spawn areas.</summary>
    internal (int X,int Y,int Z)[] Known=>ground??=round?[]:Ground.Of(Ground.Key(Low,High,xs.Zip(ys)));
    public bool Contains(int x,int y,int z)=>z>=Low&&z<=High&&Contains(x,y);
    /// <summary>Zero inside, otherwise the way to the nearest corner (or rim of a circle).</summary>
    internal double Distance(int x,int y)
    {
        if(Contains(x,y))return 0;
        if(round)return double.Hypot((double)x-xs[0],(double)y-ys[0])-radius;
        double best=double.MaxValue;
        for(int i=0;i<xs.Length;i++)best=Math.Min(best,double.Hypot((double)x-xs[i],(double)y-ys[i]));
        return best;
    }
    /// <summary>Points along the border, some way apart (ZoneForm.visualizeZone).</summary>
    internal IEnumerable<(int X,int Y)> Rim(int step)
    {
        if(round)
        {
            int count=(int)(2*Math.PI*radius/step);
            for(int i=0;i<count;i++)yield return (xs[0]+(int)(Math.Cos(2*Math.PI/count*i)*radius),ys[0]+(int)(Math.Sin(2*Math.PI/count*i)*radius));
            yield break;
        }
        for(int i=0;i<xs.Length;i++)
        {
            int j=(i+1)%xs.Length,dx=xs[j]-xs[i],dy=ys[j]-ys[i];double count=double.Hypot(dx,dy)/step;
            for(int k=0;k<count;k++)yield return ((int)(xs[i]+k/count*dx),(int)(ys[i]+k/count*dy));
        }
    }
    public Location RandomPoint()
    {
        for(int i=0;i<200;i++)
        {
            int x=Rnd.get(MinX,MaxX),y=Rnd.get(MinY,MaxY);
            if(Contains(x,y))return new(x,y,(Low+High)/2,Rnd.get(65536));
        }
        return new(xs[0],ys[0],(Low+High)/2);
    }
}
/// <summary>Ground given by its corners, for scripts that place or watch units there.</summary>
internal sealed class Polygon(int[] xs,int[] ys,int count)
{
    readonly Shape shape=new("NPoly",[..Enumerable.Range(0,count).Select(i=>(xs[i],ys[i]))],-99999,99999,0);
    public bool contains(double x,double y)=>shape.Contains((int)x,(int)y);
}
internal sealed class PolygonTerritory(int id)
{
    readonly List<(int X,int Y)> corners=[];
    int low=int.MaxValue,high=int.MinValue;
    Shape? shape;
    public int getId()=>id;
    public void add(int x,int y,int minZ,int maxZ,int chance){corners.Add((x,y));low=Math.Min(low,minZ);high=Math.Max(high,maxZ);shape=null;}
    Shape Shape=>shape??=new("NPoly",[..corners],low,high,0);
    public bool isInside(int x,int y)=>Shape.Contains(x,y);
    /// <summary>Somewhere inside, on the ground where it is known.</summary>
    public Location getRandomPoint(){var at=Shape.RandomPoint();at.setZ(GeoEngine.getInstance().getHeight(at));return at;}
    internal static PolygonTerritory Parse(XElement e)
    {
        var made=new PolygonTerritory(0);
        foreach(var p in e.Elements("point"))made.add((int)p.Attribute("x")!,(int)p.Attribute("y")!,(int)e.Attribute("minZ")!,(int)e.Attribute("maxZ")!,0);
        return made;
    }
}
internal class ZoneType(int id,string name,Shape shape)
{
    internal readonly HashSet<Creature> Inside=[];
    internal readonly Shape Shape=shape;
    readonly List<Race> races=[];
    readonly List<int> classes=[];
    int minLevel;
    protected bool Enabled=true;
    internal virtual ZoneId[] Marks=>[];
    public int getId()=>id;
    public string getName()=>name;
    public bool isEnabled()=>Enabled;
    public virtual void setEnabled(bool state)
    {
        if(Enabled==state)return;
        Enabled=state;
        if(!state)foreach(var c in Inside.ToArray())Exit(c);
        else foreach(var o in GameWorld.Current.Objects.Values.OfType<Creature>().Where(c=>c.Present&&isInsideZone(c)).ToArray())ZoneManager.getInstance().Revalidate(o);
    }
    public virtual void setParameter(string key,string value)
    {
        switch(key)
        {
            case "default_enabled":Enabled=bool.Parse(value);break;
            case "affectedLvlMin":minLevel=int.Parse(value);break;
            case "affectedRace":races.Add((Race)int.Parse(value));break;
            case "affectedClassId":classes.Add(int.Parse(value));break;
            case "targetClass":TargetClass=value;break;
        }
    }
    internal string TargetClass="Creature";
    bool Affects(Creature c)
    {
        bool ok=TargetClass switch{"Player"=>c.isPlayer(),"Playable"=>c.isPlayable(),"Attackable"=>c.isAttackable(),"Npc"=>c.isNpc(),_=>true};
        if(!ok)return false;
        if(c is Player p)
        {
            if(p.getLevel()<minLevel)return false;
            if(races.Count>0&&!races.Contains(p.getRace())||classes.Count>0&&!classes.Contains(p.getClassId()))return false;
        }
        return true;
    }
    /// <summary>Named points declared with the area: "" normal, "chaotic", "other", "banish" or a type of its own.</summary>
    internal readonly List<(string Type,Location At)> Points=[];
    public virtual void parseLoc(int x,int y,int z,string? type)=>Points.Add((type??"",new(x,y,z)));
    protected Location? AnyPoint(string type)=>Points.Where(p=>p.Type==type).Select(p=>p.At).ToList() is {Count:>0} some?some[Rnd.get(some.Count)].clone():null;
    public Location? getSpawnLoc()=>AnyPoint("");
    public Location? getOtherSpawnLoc()=>AnyPoint("other");
    public Location? getBanishSpawnLoc()=>AnyPoint("banish");
    public Location? getChaoticSpawnLoc()=>AnyPoint("chaotic")??getSpawnLoc();
    public bool isInsideZone(IPositionable o)=>Shape.Contains(o.getX(),o.getY(),o.getZ());
    public bool isInsideZone(int x,int y)=>Shape.Contains(x,y);
    public bool isInsideZone(int x,int y,int z)=>Shape.Contains(x,y,z);
    public bool isCharacterInZone(Creature? c)=>c!=null&&Inside.Contains(c);
    internal void Revalidate(Creature c)
    {
        if(Enabled&&isInsideZone(c)&&Affects(c)){if(Inside.Add(c)){Entered(c);GameWorld.Current.Events.ZoneEntered(c,this);}}
        else if(Inside.Contains(c))Exit(c);
    }
    internal void Exit(Creature c)
    {
        if(!Inside.Remove(c))return;
        Left(c);GameWorld.Current.Events.ZoneLeft(c,this);
    }
    protected virtual void Entered(Creature c){}
    protected virtual void Left(Creature c){}
    public ICollection<Creature> getCharactersInside()=>Inside.ToArray();
    public List<Player> getPlayersInside()=>Inside.OfType<Player>().ToList();
    public virtual void oustAllPlayers(){foreach(var p in getPlayersInside())if(p.isOnline())p.teleToLocation(TeleportWhereType.TOWN);}
    public void broadcastPacket(ServerPacket packet){foreach(var p in getPlayersInside())p.sendPacket(packet);}
    public void visualizeZone(int z){}
    public Location getRandomPoint()=>Shape.RandomPoint();
}
internal class MarkZone(int id,string name,Shape shape,ZoneId[] marks):ZoneType(id,name,shape)
{
    internal override ZoneId[] Marks=>marks;
    protected override void Entered(Creature c){if(c is Player p){if(marks.Contains(ZoneId.PEACE))Nevit.Pause(p);if(Cell)p.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_A_COMBAT_ZONE);}Wet(c);}
    bool Cell=>marks.Contains(ZoneId.JAIL)&&marks.Contains(ZoneId.PVP);
    protected override void Left(Creature c){if(c is Player p&&Cell)p.sendPacket(SystemMessageId.YOU_HAVE_LEFT_A_COMBAT_ZONE);Wet(c);}
    /// <summary>The client shows who passes for a player swimming or not by what it is told of it.</summary>
    void Wet(Creature c){if(c is Npc{T.Look:not null} n&&marks.Contains(ZoneId.WATER))ThreadPool.schedule(()=>{if(n.Present)n.broadcastInfo();},100);}
}
/// <summary>Ground around the tree of the elves, where wounds close faster.</summary>
internal sealed class MotherTreeZone(int id,string name,Shape shape):MarkZone(id,name,shape,[ZoneId.MOTHER_TREE])
{
    int greeting,farewell;
    internal int Hp,Mp;
    public override void setParameter(string key,string value)
    {
        switch(key)
        {
            case "enterMsgId":greeting=int.Parse(value);break;case "leaveMsgId":farewell=int.Parse(value);break;
            case "HpRegenBonus":Hp=int.Parse(value);break;case "MpRegenBonus":Mp=int.Parse(value);break;default:base.setParameter(key,value);break;
        }
    }
    static void Tell(Creature c,int message){if(message!=0&&c is Player p)p.sendPacket(new SystemMessage((SystemMessageId)message));}
    protected override void Entered(Creature c)=>Tell(c,greeting);
    protected override void Left(Creature c)=>Tell(c,farewell);
}
/// <summary>The floor of an arena. Nobody is let in from the open world.</summary>
internal sealed class StadiumZone(int id,string name,Shape shape):ZoneType(id,name,shape)
{
    protected override void Entered(Creature c)
    {
        if(c is Player {InstanceId:0,Watching:null,InOlympiad:false} p)ThreadPool.schedule(()=>{if(p.isOnline()&&p.InstanceId==0&&isInsideZone(p))p.teleToLocation(TeleportWhereType.TOWN,null);},2000);
    }
}
/// <summary>Zone whose Java class reacts through onEnter and onExit.</summary>
internal class ZoneRespawn(int id,string name,Shape shape):ZoneType(id,name,shape)
{
    public virtual void onEnter(Creature creature){}
    public virtual void onExit(Creature creature){}
    protected override void Entered(Creature c)=>onEnter(c);
    protected override void Left(Creature c)=>onExit(c);
}
/// <summary>Sends each race to a named town region when it leaves from here.</summary>
internal sealed class RespawnZone(int id,string name,Shape shape):ZoneType(id,name,shape)
{
    internal readonly Dictionary<Race,string> Regions=[];
    internal string? PointFor(Race race)=>Regions.GetValueOrDefault(race);
}
internal class ScriptZone(int id,string name,Shape shape):MarkZone(id,name,shape,[ZoneId.SCRIPT]);
internal sealed class ResidenceZone(int id,string name,Shape shape,ZoneId mark):ZoneType(id,name,shape)
{
    internal ZoneId Kind=>mark;
    internal int Residence;
    /// <summary>A battlefield only counts as one while its siege runs.</summary>
    bool active;
    internal override ZoneId[] Marks=>mark!=ZoneId.SIEGE?[mark]:active?[ZoneId.SIEGE,ZoneId.PVP,ZoneId.NO_SUMMON_FRIEND]:[];
    public bool isActive()=>active;
    internal void setActive(bool v)
    {
        if(active==v)return;
        active=v;
        if(mark==ZoneId.SIEGE)foreach(var p in getPlayersInside()){if(v)Join(p);else p.sendPacket(SystemMessageId.YOU_HAVE_LEFT_A_COMBAT_ZONE);p.Compass();}
    }
    /// <summary>On a battlefield nobody rides, except the staff and a castle lord on a strider.</summary>
    void Join(Player p)
    {
        p.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_A_COMBAT_ZONE);
        if(FeatureConfig.ALLOW_MOUNTS_DURING_SIEGE||p.isGM())return;
        bool lord=p.isClanLeader()&&CastleManager.getInstance().getCastleById(Residence)?.getOwner()==p.getClan();
        if(p.isMounted()&&p.getMountType()!=MountType.WYVERN&&!(lord&&p.getMountType()==MountType.STRIDER))p.dismount();
        if(p.getTransformation()?.isRiding()==true)p.untransform();
    }
    protected override void Entered(Creature c)
    {
        if(mark==ZoneId.CLAN_HALL&&c is Player p&&ClanHallTable.getInstance().Get(Residence) is {Contested:false} hall)p.Post(hall.Furniture());
        if(mark==ZoneId.SIEGE&&active&&c is Player fighter)Join(fighter);
    }
    protected override void Left(Creature c){if(mark!=ZoneId.SIEGE||c is not Player p)return;if(active)p.sendPacket(SystemMessageId.YOU_HAVE_LEFT_A_COMBAT_ZONE);FortFlags.Lost(p);}
    public void banishForeigners(int owner)
    {
        foreach(var p in getPlayersInside())if(owner<=0||p.getClanId()!=owner)p.teleToLocation(TeleportWhereType.TOWN);
    }
    public override void setParameter(string key,string value)
    {
        if(key is "castleId" or "fortId" or "residenceId" or "clanHallId")Residence=int.Parse(value);else base.setParameter(key,value);
    }
    public int getResidenceId()=>Residence;
}
/// <summary>A room of a clan hall from which its gatekeeper sends everyone inside to the battlefield.</summary>
internal sealed class HallWaitingZone(int id,string name,Shape shape):MarkZone(id,name,shape,[ZoneId.NO_SUMMON_FRIEND])
{
    const long DELAY=30000;
    internal int Residence,Index;
    ScheduledFuture? task;
    public override void setParameter(string key,string value){if(key=="residenceId")Residence=int.Parse(value);else if(key=="residenceZoneId")Index=int.Parse(value);else base.setParameter(key,value);}
    internal void Call()
    {
        if(task!=null)return;
        task=ThreadPool.schedule(()=>{task=null;if(getSpawnLoc() is {} at)foreach(var p in getPlayersInside())p.teleToLocation(at,false);},DELAY);
    }
}
internal sealed class TownZone(int id,string name,Shape shape):MarkZone(id,name,shape,[ZoneId.TOWN])
{
    internal int TaxedBy;
    public override void setParameter(string key,string value){if(key=="taxById")TaxedBy=int.Parse(value);else base.setParameter(key,value);}
}
internal sealed class NoRestartZone(int id,string name,Shape shape):ZoneType(id,name,shape)
{
    bool locked;
    internal override ZoneId[] Marks=>locked?[ZoneId.NO_RESTART,ZoneId.NO_ESCAPE]:[ZoneId.NO_RESTART];
    public void setEscapeLocked(bool v)=>locked=v;
    public bool isEscapeLocked()=>locked;
}
internal sealed class SwampZone(int id,string name,Shape shape):MarkZone(id,name,shape,[ZoneId.SWAMP]);
internal sealed class DamageZone(int id,string name,Shape shape):ZoneType(id,name,shape)
{
    int hp,mp,castle,initial=10,reuse=5000;
    ScheduledFuture? task;
    public override void setParameter(string key,string value)
    {
        switch(key)
        {
            case "dmgHPSec":hp=int.Parse(value);break;case "dmgMPSec":mp=int.Parse(value);break;case "castleId":castle=int.Parse(value);break;
            case "initialDelay":initial=int.Parse(value);break;case "reuse":reuse=int.Parse(value);break;default:base.setParameter(key,value);break;
        }
    }
    bool Applies(Creature c)
    {
        if(castle==0)return true;
        var siege=CastleManager.getInstance().getCastleById(castle)?.getSiege();
        return siege?.isInProgress()==true&&c.asPlayer() is {} p&&!siege.checkIsDefender(p.getClan());
    }
    protected override void Entered(Creature c)
    {
        if(task==null&&(hp!=0||mp!=0)&&Applies(c))task=ThreadPool.scheduleAtFixedRate(Hurt,initial,reuse);
    }
    void Hurt()
    {
        if(!Enabled)return;
        foreach(var c in Inside.ToArray())
        {
            if(c.isDead()||!Applies(c))continue;
            double scale=1+c.Stat("damageZoneVuln")/100;
            if(hp!=0)c.reduceCurrentHp(hp*scale,null,null);
            if(mp!=0)c.setCurrentMp(c.getCurrentMp()-mp*scale);
        }
    }
    protected override void Left(Creature c){if(Inside.Count==0){task?.cancel(false);task=null;}}
}
internal sealed class EffectZone(int id,string name,Shape shape):ZoneType(id,name,shape)
{
    int chance=100,initial,reuse=30000;
    bool danger,ignoreConditions,removeOnExit;
    readonly Dictionary<int,int> skills=[];
    ScheduledFuture? task;
    internal override ZoneId[] Marks=>danger?[ZoneId.ALTERED,ZoneId.DANGER_AREA]:[ZoneId.ALTERED];
    public override void setParameter(string key,string value)
    {
        switch(key)
        {
            case "chance":chance=int.Parse(value);break;case "initialDelay":initial=int.Parse(value);break;case "reuse":reuse=int.Parse(value);break;
            case "showDangerIcon":danger=bool.Parse(value);break;case "bypassSkillConditions":ignoreConditions=bool.Parse(value);break;
            case "removeEffectsOnExit":removeOnExit=bool.Parse(value);break;
            case "maxDynamicSkillCount":break;
            case "skillIdLvl":
                foreach(string row in value.Split(';',StringSplitOptions.RemoveEmptyEntries))
                    if(row.Split('-') is [var a,var b])skills[int.Parse(a.Trim())]=int.Parse(b.Trim());
                break;
            default:base.setParameter(key,value);break;
        }
    }
    protected override void Entered(Creature c){if(skills.Count>0)Begin();}
    void Begin()=>task??=ThreadPool.scheduleAtFixedRate(Apply,initial,reuse);
    void Apply()
    {
        if(!Enabled)return;
        foreach(var c in Inside.ToArray())
        {
            if(c.isDead()||Rnd.get(100)>=chance)continue;
            foreach(var (skillId,level) in skills.ToArray())
                if((ignoreConditions||!c.isInvul())&&!c.isAffectedBySkill(skillId)&&SkillData.getInstance().getSkill(skillId,level) is {} s)s.applyEffects(c,c);
        }
    }
    protected override void Left(Creature c)
    {
        if(removeOnExit)foreach(int s in skills.Keys)c.Effects.stopSkillEffects(s);
        if(Inside.Count==0){task?.cancel(false);task=null;}
    }
    public int getChance()=>chance;
    public int getSkillLevel(int skill)=>skills.GetValueOrDefault(skill);
    public void addSkill(int skill,int level)
    {
        if(level<1){removeSkill(skill);return;}
        skills[skill]=level;if(Inside.Count>0)Begin();
    }
    public void removeSkill(int skill)=>skills.Remove(skill);
    public void clearSkills()=>skills.Clear();
}
/// <summary>Raid lair: only admitted players may stay, others are moved out.</summary>
internal sealed class BossZone(int id,string name,Shape shape):ZoneType(id,name,shape)
{
    long invade;
    int oustX,oustY,oustZ;
    readonly HashSet<int> allowed=[];
    readonly Dictionary<int,long> reentry=[];
    public override void setParameter(string key,string value)
    {
        switch(key)
        {
            case "InvadeTime":invade=long.Parse(value);break;case "oustX":oustX=int.Parse(value);break;
            case "oustY":oustY=int.Parse(value);break;case "oustZ":oustZ=int.Parse(value);break;default:base.setParameter(key,value);break;
        }
    }
    void Oust(Player p){if(oustX!=0&&oustY!=0&&oustZ!=0)p.teleToLocation(oustX,oustY,oustZ);else p.teleToLocation(TeleportWhereType.TOWN);}
    protected override void Entered(Creature c)
    {
        // The staff comes and goes as it likes.
        if(c is not Player p||p.isGM())return;
        if(allowed.Contains(p.ObjectId))
        {
            // Without a recorded exit the player logged out before a restart: honour it for the invade time.
            if(!reentry.Remove(p.ObjectId,out long until)){if(GameWorld.Now-GameWorld.Current.Started<invade||GameWorld.Now<admittedUntil.GetValueOrDefault(p.ObjectId))return;}
            else if(until>GameWorld.Millis)return;
            allowed.Remove(p.ObjectId);
        }
        Oust(p);
    }
    readonly Dictionary<int,long> admittedUntil=[];
    protected override void Left(Creature c)
    {
        if(c is Player p)
        {
            if(p.Leaving&&allowed.Contains(p.ObjectId))reentry[p.ObjectId]=GameWorld.Millis+invade;
            else {allowed.Remove(p.ObjectId);reentry.Remove(p.ObjectId);}
        }
        if(c.isPlayable()&&!Inside.Any(o=>o.isPlayable()))
            foreach(var raid in Inside.OfType<Npc>().Where(n=>n.isRaid()&&!n.isDead()&&n.Point!=null).ToArray())
                if(!raid.isInsideRadius2D(raid.Point!.getLocation(),150))raid.returnHome();
        if(c is Npc boss&&boss.isRaid()&&!boss.isDead()&&boss.Present)boss.returnHome();
    }
    public override void setEnabled(bool state)
    {
        if(Enabled&&!state)oustAllPlayers();
        base.setEnabled(state);
    }
    /// <summary>Admits a player and allows re-entry for the given seconds after a disconnect.</summary>
    public void allowPlayerEntry(Player p,int seconds)
    {
        allowed.Add(p.ObjectId);admittedUntil[p.ObjectId]=GameWorld.Now+seconds*1000L;reentry[p.ObjectId]=GameWorld.Millis+seconds*1000L;
    }
    /// <summary>Players admitted before a restart keep their right to return for the invade time.</summary>
    internal void Restore(IEnumerable<int> ids)=>allowed.UnionWith(ids);
    public void removePlayer(Player p){allowed.Remove(p.ObjectId);reentry.Remove(p.ObjectId);}
    public bool isPlayerAllowed(Player p)=>p.isGM()||allowed.Contains(p.ObjectId);
    public ICollection<int> getPlayersAllowed()=>allowed;
    public override void oustAllPlayers()
    {
        foreach(var p in getPlayersInside())if(p.isOnline())Oust(p);
        reentry.Clear();allowed.Clear();
    }
    public List<Location> movePlayersTo(Location to){foreach(var p in getPlayersInside())p.teleToLocation(to);return [];}
}
internal sealed class ZoneManager
{
    public static ZoneManager getInstance()=>GameWorld.Current.Service<ZoneManager>();
    readonly Dictionary<int,ZoneType> byId=[];
    readonly List<ZoneType> all=[];
    readonly Dictionary<(int,int),List<ZoneType>> cells=[];
    readonly Dictionary<Creature,List<ZoneType>> inside=[];
    readonly Dictionary<Creature,HashSet<ZoneId>> marks=[];
    static readonly Lazy<(XElement Row,string File)[]> source=new(()=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data","zones"),"*.xml").OrderBy(f=>f,StringComparer.Ordinal)
        .Select(f=>(XElement.Load(f),Path.GetFileNameWithoutExtension(f))).Where(d=>(bool?)d.Item1.Attribute("enabled")!=false)
        .SelectMany(d=>d.Item1.Elements("zone").Select(z=>(z,d.Item2))).ToArray());
    static IEnumerable<ZoneId> Conditions(XElement z)
    {
        bool On(string name)=>z.Elements("stat").Any(s=>((string)s.Attribute("name")!).Equals(name,StringComparison.OrdinalIgnoreCase)&&((string)s.Attribute("val")!).Equals("true",StringComparison.OrdinalIgnoreCase));
        if(On("NoBookmark"))yield return ZoneId.NO_BOOKMARK;
        if(On("NoItemDrop"))yield return ZoneId.NO_ITEM_DROP;
    }
    public ZoneManager()
    {
        int next=300000;
        foreach(var (z,file) in source.Value)
        {
            int id=(int?)z.Attribute("id")??next++;
            string name=(string?)z.Attribute("name")??"";
            var shape=Shape.Parse(z);
            ZoneType zone=(string)z.Attribute("type")! switch
            {
                "BossZone"=>new BossZone(id,name,shape),"NoRestartZone"=>new NoRestartZone(id,name,shape),"EffectZone"=>new EffectZone(id,name,shape),
                "DamageZone"=>new DamageZone(id,name,shape),"SwampZone"=>new SwampZone(id,name,shape),"ScriptZone"=>new ScriptZone(id,name,shape),
                "PeaceZone"=>new MarkZone(id,name,shape,[ZoneId.PEACE]),"ArenaZone"=>new MarkZone(id,name,shape,[ZoneId.PVP]),"NoPvPZone"=>new MarkZone(id,name,shape,[ZoneId.NO_PVP]),
                "CastleZone"=>new ResidenceZone(id,name,shape,ZoneId.CASTLE),"FortZone"=>new ResidenceZone(id,name,shape,ZoneId.FORT),"SiegeZone"=>new ResidenceZone(id,name,shape,ZoneId.SIEGE),
                "ResidenceTeleportZone"=>new ResidenceZone(id,name,shape,ZoneId.NO_SUMMON_FRIEND),"ClanHallZone" or "SiegableHallZone"=>new ResidenceZone(id,name,shape,ZoneId.CLAN_HALL),
                "ResidenceHallTeleportZone"=>new HallWaitingZone(id,name,shape),"HqZone"=>new MarkZone(id,name,shape,[ZoneId.HQ]),"TownZone"=>new TownZone(id,name,shape),"WaterZone"=>new MarkZone(id,name,shape,[ZoneId.WATER]),
                "NoLandingZone"=>new MarkZone(id,name,shape,[ZoneId.NO_LANDING]),"LandingZone"=>new MarkZone(id,name,shape,[ZoneId.LANDING]),"JailZone"=>new MarkZone(id,name,shape,GeneralConfig.JAIL_IS_PVP?[ZoneId.JAIL,ZoneId.PVP]:[ZoneId.JAIL]),
                "NoSummonFriendZone"=>new MarkZone(id,name,shape,[ZoneId.NO_SUMMON_FRIEND]),"NoStoreZone"=>new MarkZone(id,name,shape,[ZoneId.NO_STORE]),
                "ConditionZone"=>new MarkZone(id,name,shape,[..Conditions(z)]),
                "DerbyTrackZone"=>new MarkZone(id,name,shape,[ZoneId.PEACE,ZoneId.MONSTER_TRACK]),"MotherTreeZone"=>new MotherTreeZone(id,name,shape),
                "OlympiadStadiumZone"=>new StadiumZone(id,name,shape),"CleftZone"=>new CleftZone(id,name,shape),"RespawnZone"=>new RespawnZone(id,name,shape),_=>new ZoneType(id,name,shape)
            };
            foreach(var s in z.Elements("stat"))zone.setParameter((string)s.Attribute("name")!,(string)s.Attribute("val")!);
            foreach(var s in z.Elements("spawn"))zone.parseLoc((int)s.Attribute("X")!,(int)s.Attribute("Y")!,(int)s.Attribute("Z")!,(string?)s.Attribute("type"));
            if(zone is RespawnZone back)foreach(var r in z.Elements("race"))back.Regions[Enum.Parse<Race>((string)r.Attribute("name")!)]=(string)r.Attribute("point")!;
            all.Add(zone);byId.TryAdd(id,zone);
            for(int x=shape.MinX>>12;x<=shape.MaxX>>12;x++)for(int y=shape.MinY>>12;y<=shape.MaxY>>12;y++)
            {
                if(!cells.TryGetValue((x,y),out var list))cells[(x,y)]=list=[];
                list.Add(zone);
            }
        }
    }
    internal void Revalidate(Creature c)
    {
        if(!c.Present)return;
        if(inside.TryGetValue(c,out var held))foreach(var z in held.ToArray())z.Revalidate(c);
        var at=(c.X>>12,c.Y>>12);
        if(cells.TryGetValue(at,out var near))
            foreach(var z in near.ToArray())
            {
                if(!c.Present||(c.X>>12,c.Y>>12)!=at)break;
                if(z.Shape.Contains(c.X,c.Y,c.Z))z.Revalidate(c);
            }
        var now=cells.TryGetValue((c.X>>12,c.Y>>12),out var final)?final.Where(z=>z.Inside.Contains(c)).ToList():[];
        if(now.Count>0)inside[c]=now;else inside.Remove(c);
        (c as Player)?.Compass();
    }
    /// <summary>The zones a character stands in.</summary>
    internal IReadOnlyList<ZoneType> Around(Creature c)=>inside.TryGetValue(c,out var held)?held:[];
    internal void Clear(Creature c)
    {
        if(inside.Remove(c,out var held))foreach(var z in held)z.Exit(c);
        marks.Remove(c);
    }
    internal void Mark(Creature c,ZoneId id,bool set)
    {
        if(!marks.TryGetValue(c,out var m))marks[c]=m=[];
        if(set)m.Add(id);else m.Remove(id);
    }
    internal bool Inside(WorldObject o,ZoneId id)
    {
        if(o is Creature c&&marks.TryGetValue(c,out var m)&&m.Contains(id))return true;
        return getZones(o).Any(z=>z.isEnabled()&&z.Marks.Contains(id));
    }
    internal ResidenceZone Residence(string kind,int id)
    {
        var mark=kind switch{"SiegeZone"=>ZoneId.SIEGE,"CastleZone"=>ZoneId.CASTLE,"FortZone"=>ZoneId.FORT,_=>throw new ArgumentException(kind)};
        return all.OfType<ResidenceZone>().First(z=>z.Residence==id&&z.Kind==mark);
    }
    internal HallWaitingZone? Waiting(int hall,int index)=>all.OfType<HallWaitingZone>().FirstOrDefault(z=>z.Residence==hall&&z.Index==index);
    internal ResidenceZone? Hall(int id)=>all.OfType<ResidenceZone>().FirstOrDefault(z=>z.Residence==id&&z.Kind==ZoneId.CLAN_HALL);
    /// <summary>A named area that only marks where something may appear.</summary>
    public ZoneType? getSpawnTerritory(string name)=>getZoneByName(name);
    public ZoneType? getZoneById(int id)=>byId.GetValueOrDefault(id);
    public T? getZoneById<T>(int id) where T:ZoneType=>byId.GetValueOrDefault(id) as T;
    public ZoneType? getZoneByName(string name)=>all.Find(z=>z.getName()==name);
    public T? getZoneByName<T>(string name) where T:ZoneType=>all.OfType<T>().FirstOrDefault(z=>z.getName()==name);
    public List<ZoneType> getZones(IPositionable o)=>getZones(o.getX(),o.getY(),o.getZ());
    public List<ZoneType> getZones(int x,int y,int z)=>cells.TryGetValue((x>>12,y>>12),out var near)?near.Where(a=>a.isInsideZone(x,y,z)).ToList():[];
    public T? getZone<T>(IPositionable o) where T:ZoneType=>getZones(o).OfType<T>().FirstOrDefault();
    internal bool InWater(int x,int y,int z)=>getZones(x,y,z).Any(a=>a.Marks.Contains(ZoneId.WATER));
    static readonly Lazy<Shape[]> waters=new(()=>[..source.Value.Where(z=>(string?)z.Row.Attribute("type")=="WaterZone").Select(z=>Shape.Parse(z.Row))]);
    /// <summary>Water by the data alone, for places read before there is a world.</summary>
    internal static bool Wet(int x,int y,int z)=>waters.Value.Any(w=>w.Contains(x,y,z));
    static readonly Lazy<(int Place,Shape Area)[]> fishing=new(()=>[..source.Value.Where(z=>(string?)z.Row.Attribute("type")=="FishingZone").Select((z,i)=>
        (((string?)z.Row.Attribute("name")??"") is var name&&name.StartsWith("fishing_place_",StringComparison.Ordinal)&&int.TryParse(name[14..],out int n)?n:-1-i,Shape.Parse(z.Row)))]);
    /// <summary>The number of the fishing place at a point, 0 where there is none. Those without a number count as negative.</summary>
    internal static int FishingPlace(int x,int y)=>fishing.Value.FirstOrDefault(f=>f.Area.Contains(x,y)).Place;
    /// <summary>How high the water stands at a point, of several waters the one nearest to a height.</summary>
    internal static int? WaterLevel(int x,int y,int z)=>waters.Value.Where(w=>w.Contains(x,y)).OrderBy(w=>Math.Abs((long)w.High-z)).FirstOrDefault()?.High;
    internal IEnumerable<ZoneType> All=>all;
}
