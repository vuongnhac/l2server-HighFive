using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

internal sealed class DoorTemplate
{
    internal readonly int Id,X,Y,Z,Low,High,Level,Child,Emitter,Hall,OpenTime,CloseTime,RandomTime,ReopenTime,Hp,PDef,MDef,MasterOpen,MasterClose;
    internal readonly string Name;
    internal readonly string? Group,Method;
    internal readonly bool Open,Targetable,ShowHp,Wall,Stealth;
    /// <summary>The four corners of the outline, empty for a door that blocks nothing.</summary>
    internal readonly int[] NodeX,NodeY;
    internal DoorTemplate(XElement e)
    {
        int I(string? part,string key,int fallback)=>(int)((double?)(part==null?e:e.Element(part))?.Attribute(key)??fallback);
        Id=(int)e.Attribute("id")!;Name=(string?)e.Attribute("name")??"";Level=I(null,"level",0);Child=I(null,"childId",-1);Emitter=I(null,"emmiterId",0);Hall=I(null,"clanhallId",0);Group=(string?)e.Attribute("group");
        Low=I("nodes","nodeZ",0);X=I("location","x",0);Y=I("location","y",0);Z=Math.Min(I("location","z",0),Low);High=Low+I("location","height",0);
        Hp=I("stats","baseHpMax",1);PDef=I("stats","basePDef",1);MDef=I("stats","baseMDef",1);
        var corners=e.Element("nodes")?.Elements("node").Select(n=>((int)n.Attribute("x")!,(int)n.Attribute("y")!)).ToArray()??[];
        bool solid=corners.Length==4&&corners[0].Item1!=0;NodeX=solid?[..corners.Select(c=>c.Item1)]:[];NodeY=solid?[..corners.Select(c=>c.Item2)]:[];
        var status=e.Element("status");
        Targetable=(bool?)status?.Attribute("targetable")??true;ShowHp=(bool?)status?.Attribute("showHp")??true;Wall=(bool?)status?.Attribute("isWall")==true;Stealth=(bool?)status?.Attribute("isStealth")==true;
        var open=e.Element("openStatus");
        Open=(string?)open?.Attribute("default")=="open";Method=(string?)open?.Attribute("openMethod");
        OpenTime=I("openStatus","openTime",0);CloseTime=I("openStatus","closeTime",-1);RandomTime=I("openStatus","randomTime",-1);ReopenTime=I("openStatus","reopenTime",0);
        static int Act(string? s)=>s=="act_open"?1:s=="act_close"?-1:0;
        MasterOpen=Act((string?)e.Element("event")?.Attribute("masterOpen"));MasterClose=Act((string?)e.Element("event")?.Attribute("masterClose"));
    }
}
internal sealed class Door:Creature
{
    readonly DoorTemplate t;
    bool open,attackable,targetable;
    int mesh=1;
    ScheduledFuture? autoClose;
    internal Door(DoorTemplate template,int instance)
    {
        Bounds=template.NodeX.Length==4?(template.NodeX.Min(),template.NodeY.Min(),template.NodeX.Max(),template.NodeY.Max()):(1,1,0,0);
        t=template;ObjectId=GameWorld.Current.NextId();InstanceId=instance;X=t.X;Y=t.Y;Z=t.Z;
        open=t.Open;targetable=t.Targetable;base.setCurrentHp(getMaxHp());
        if(t.Method=="BY_TIME")Cycle();
    }
    void Cycle()
    {
        int delay=(open?t.CloseTime:t.OpenTime)+(t.RandomTime>0?Rnd.get(t.RandomTime):0);
        ThreadPool.schedule(()=>{if(!Present)return;if(open)closeMe();else openMe();Cycle();},Math.Max(1,delay)*1000L);
    }
    int ratio=1;
    /// <summary>Gates reinforced by the castle lord have a multiple of their hit points.</summary>
    internal sealed class DoorStat(Door d)
    {
        public int getUpgradeHpRatio()=>d.ratio;
        public void setUpgradeHpRatio(int v)=>d.ratio=Math.Max(1,v);
    }
    public DoorStat getStat()=>new(this);
    public override int getId()=>t.Id;
    public override int getLevel()=>t.Level;
    public override string getName()=>t.Name;
    public override double BaseStat(string stat)=>stat switch{"maxHp"=>t.Hp*ratio,"pDef"=>t.PDef*SignsKeeper.Gates(false),"mDef"=>t.MDef*SignsKeeper.Gates(true),_=>0};
    public override double getCollisionRadius()=>50;
    public override bool isDoor()=>true;
    /// <summary>The band in which it stands in the way. It reaches down to the ground, which may lie below the door's own foot.</summary>
    internal int LowEnd=>Math.Min(t.Low,GeoEngine.getInstance().getHeight(X,Y,t.Low))-1;
    internal int Tall=>t.High-t.Low;
    internal (int X,int Y) Middle=>t.NodeX.Length==4?(t.NodeX.Sum()/4,t.NodeY.Sum()/4):(X,Y);
    internal Barrier? Barrier=>open||isDead()||!Present||t.NodeX.Length!=4?null:new(t.NodeX,t.NodeY,LowEnd,t.High);
    internal (int[] X,int[] Y,int Low,int High) Corners=>(t.NodeX,t.NodeY,t.Low,t.High);
    internal readonly (int MinX,int MinY,int MaxX,int MaxY) Bounds;
    public override bool isMovementDisabled()=>true;
    public bool isOpen()=>open;
    internal bool OpensByDefault=>t.Open;
    public bool isTargetable()=>targetable;
    public void setTargetable(bool v){targetable=v;broadcastStatusUpdate();}
    public bool isShowHp()=>t.ShowHp;
    public bool isWall()=>t.Wall;
    internal bool Stealthy=>t.Stealth;
    internal int Hall=>t.Hall;
    internal bool BySkill=>t.Method=="BY_SKILL";
    /// <summary>A hidden door shows itself to whoever searches for it.</summary>
    internal void Reveal(){if(!t.Stealth)return;mesh=1;setTargetable(t.Method is not (null or "NONE"));}
    public int getMeshIndex()=>mesh;
    public void setMeshIndex(int v)=>mesh=v;
    public int getEmitter()=>t.Emitter;
    public bool isAttackableDoor()=>attackable;
    public void setIsAttackableDoor(bool v)=>attackable=v;
    public bool isEnemy()=>t.ShowHp&&(Castle?.getSiege()?.isInProgress()==true||Fort?.getSiege()?.isInProgress()==true||War?.Battling==true);
    HallWar? War=>t.Hall>0?HallWar.Of(t.Hall):null;
    Castle? Castle=>CastleManager.getInstance().Near(X,Y,Z);
    Fort? Fort=>FortManager.getInstance().Near(X,Y,Z);
    /// <summary>Whether a player may strike this door now.</summary>
    internal bool AttackableBy(Player p)
    {
        if(attackable)return true;
        if(War is {} war)return war.isInProgress()&&war.Breakable&&war.checkIsAttacker(p.getClan());
        if(!t.ShowHp)return false;
        if(Castle is {} c&&c.getSiege()?.isInProgress()==true)return !c.getSiege()!.checkIsDefender(p.getClan())&&(p.getClan()==null||p.getClan()!.Id!=c.getOwnerId());
        if(Fort is {} f&&f.getSiege()?.isInProgress()==true)return p.getClan()==null||p.getClan()!=f.getOwnerClan();
        return false;
    }
    public int getDamage()=>Math.Clamp(6-(int)Math.Ceiling(getCurrentHp()/getMaxHp()*6),0,6);
    Door? Sibling(int id)=>InstanceId!=0?getWorldInstance()?.getDoor(id):DoorData.getInstance().getDoor(id);
    void SetOpen(bool v)
    {
        open=v;
        if(t.Child<=0||Sibling(t.Child) is not {} child)return;
        int act=v?child.t.MasterOpen:child.t.MasterClose;
        if(act==1)child.openMe();else if(act==-1)child.closeMe();
    }
    public void openMe()
    {
        if(t.Group!=null){SetGroup(true);return;}
        if(open)return;
        SetOpen(true);broadcastStatusUpdate();CloseLater();
    }
    public void closeMe()
    {
        autoClose?.cancel(false);autoClose=null;
        if(t.Group!=null){SetGroup(false);return;}
        if(!open)return;
        SetOpen(false);broadcastStatusUpdate();
    }
    void SetGroup(bool v)
    {
        Door? first=null;
        foreach(int id in DoorData.Members(t.Group!))
        {
            if(Sibling(id) is not {} d)continue;
            first??=d;
            if(d.open!=v){d.SetOpen(v);d.broadcastStatusUpdate();}
        }
        if(v)first?.CloseLater();
    }
    void CloseLater()
    {
        if(t.CloseTime<0||t.Method=="BY_TIME"||t.Hall>0)return;
        autoClose?.cancel(false);autoClose=ThreadPool.schedule(()=>{if(open&&Present)closeMe();},t.CloseTime*1000L);
    }
    public override void broadcastStatusUpdate()
    {
        if(!Present)return;
        foreach(var packet in Appearance(null!))broadcastPacket(new RawPacket(packet));
    }
    internal override void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime)
    {
        if(overTime||t.Wall&&InstanceId==0)return;
        if(attacker?.asPlayer() is {} p&&!AttackableBy(p))return;
        base.ReduceHp(amount,attacker,skill,false);
    }
    public override bool doDie(Creature? killer)
    {
        if(!base.doDie(killer))return false;
        open=true;broadcastStatusUpdate();
        if(isEnemy())broadcastPacket(new SystemMessage(SystemMessageId.THE_CASTLE_GATE_HAS_BEEN_DESTROYED));
        return true;
    }
    public override void doRevive(){if(!isDead())return;setDead(false);setCurrentHp(getMaxHp());open=t.Open;broadcastStatusUpdate();}
    internal override IEnumerable<byte[]> Appearance(Player viewer)
    {
        yield return new StaticObjectInfo(this,Castle!=null||Fort!=null||War!=null).Encode();
        yield return new DoorStatusUpdate(this).Encode();
        if(t.Emitter>0)yield return new OnEventTrigger(t.Emitter,!open).Encode();
    }
}
/// <summary>Doors enter the shared world when a shared script first refers to them.</summary>
internal sealed class DoorData
{
    public static DoorData getInstance()=>GameWorld.Current.Service<DoorData>();
    static readonly Dictionary<int,DoorTemplate> templates=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","DoorData.xml")).Elements("door")
        .GroupBy(d=>(int)d.Attribute("id")!).ToDictionary(g=>g.Key,g=>new DoorTemplate(g.First()));
    static readonly Dictionary<string,int[]> groups=templates.Values.Where(t=>t.Group!=null).GroupBy(t=>t.Group!).ToDictionary(g=>g.Key,g=>g.Select(t=>t.Id).ToArray());
    internal static int[] Members(string group)=>groups[group];
    internal static DoorTemplate? Template(int id)=>templates.GetValueOrDefault(id);
    readonly Dictionary<int,Door> doors=[];
    /// <summary>Doors of the open world by the squares their outline touches.</summary>
    static readonly ILookup<(int,int),DoorTemplate> places=templates.Values.Where(t=>t.NodeX.Length==4)
        .SelectMany(t=>from x in Range(t.NodeX) from y in Range(t.NodeY) select (Place:(x,y),t)).ToLookup(p=>p.Place,p=>p.t);
    static readonly (int Left,int Top,int Right,int Bottom) reach=(places.Min(p=>p.Key.Item1),places.Min(p=>p.Key.Item2),places.Max(p=>p.Key.Item1),places.Max(p=>p.Key.Item2));
    static IEnumerable<int> Range(int[] at){int low=at.Min()>>11,high=at.Max()>>11;return Enumerable.Range(low,high-low+1);}
    /// <summary>All doors stand in the world from the start.</summary>
    internal void OpenAll(){foreach(int id in templates.Keys.ToArray())getDoor(id);}
    IEnumerable<Door> Within(int x0,int y0,int x1,int y1,int instance)
    {
        if(instance!=0)
        {
            foreach(var d in InstanceManager.getInstance().getInstance(instance)?.getDoors()??[])if(Meets(d))yield return d;
            yield break;
        }
        bool Meets(Door d){var b=d.Bounds;return b.MinX<=x1&&b.MaxX>=x0&&b.MinY<=y1&&b.MaxY>=y0;}
        // However far the points are apart, only where doors stand is there anything to find.
        var (left,top,right,bottom)=reach;
        for(int x=Math.Max(x0>>11,left);x<=Math.Min(x1>>11,right);x++)for(int y=Math.Max(y0>>11,top);y<=Math.Min(y1>>11,bottom);y++)
            foreach(var t in places[(x,y)])if(doors.TryGetValue(t.Id,out var d)&&Meets(d))yield return d;
    }
    /// <summary>The closed doors in a rectangle.</summary>
    internal List<Barrier> Shut(int x0,int y0,int x1,int y1,int instance)=>[..Within(x0,y0,x1,y1,instance).Distinct().Select(d=>d.Barrier).OfType<Barrier>()];
    /// <summary>Whether a closed door stands between two points (checkIfDoorsBetween).</summary>
    internal bool Between(int x,int y,int z,int tx,int ty,int tz,int instance,bool twice)
    {
        foreach(var d in Within(Math.Min(x,tx),Math.Min(y,ty),Math.Max(x,tx),Math.Max(y,ty),instance))if(d.Barrier?.Cut(x,y,z,tx,ty,tz,twice)==true)return true;
        return false;
    }
    public Door? getDoor(int id)
    {
        if(doors.TryGetValue(id,out var d))return d;
        if(!templates.TryGetValue(id,out var t))return null;
        doors[id]=d=new(t,0);d.spawnMe();return d;
    }
    /// <summary>The doors of a clan hall.</summary>
    internal IEnumerable<Door> Of(int hall)=>templates.Values.Where(t=>t.Hall==hall).Select(t=>getDoor(t.Id)!).ToArray();
    internal IEnumerable<Door> Inside(ZoneType zone)=>templates.Values.Where(t=>zone.isInsideZone(t.X,t.Y,t.Z)).Select(t=>getDoor(t.Id)!).ToArray();
    internal static Door Spawn(DoorTemplate t,int instance){var d=new Door(t,instance);d.spawnMe();return d;}
}
