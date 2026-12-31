using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

internal sealed class DoorTemplate
{
    internal readonly int Id,X,Y,Z,Low,High,Level,Child,Emitter,Hall,OpenTime,CloseTime,RandomTime,ReopenTime,Hp,PDef,MDef,MasterOpen,MasterClose;
    internal readonly string Name;
    internal readonly string? Group,Method;
    internal readonly bool Open,Targetable,ShowHp,Wall,Stealth;
    internal DoorTemplate(XElement e)
    {
        int I(string? part,string key,int fallback)=>(int)((double?)(part==null?e:e.Element(part))?.Attribute(key)??fallback);
        Id=(int)e.Attribute("id")!;Name=(string?)e.Attribute("name")??"";Level=I(null,"level",0);Child=I(null,"childId",-1);Emitter=I(null,"emmiterId",0);Hall=I(null,"clanhallId",0);Group=(string?)e.Attribute("group");
        Low=I("nodes","nodeZ",0);X=I("location","x",0);Y=I("location","y",0);Z=Math.Min(I("location","z",0),Low);High=Low+I("location","height",0);
        Hp=I("stats","baseHpMax",1);PDef=I("stats","basePDef",1);MDef=I("stats","baseMDef",1);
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
    public override double BaseStat(string stat)=>stat switch{"maxHp"=>t.Hp*ratio,"pDef"=>t.PDef,"mDef"=>t.MDef,_=>0};
    public override double getCollisionRadius()=>50;
    public override bool isDoor()=>true;
    public override bool isMovementDisabled()=>true;
    public bool isOpen()=>open;
    internal bool OpensByDefault=>t.Open;
    public bool isTargetable()=>targetable;
    public void setTargetable(bool v){targetable=v;broadcastStatusUpdate();}
    public bool isShowHp()=>t.ShowHp;
    public bool isWall()=>t.Wall;
    internal bool Stealthy=>t.Stealth;
    /// <summary>A hidden door shows itself to whoever searches for it.</summary>
    internal void Reveal(){if(!t.Stealth)return;mesh=1;setTargetable(t.Method is not (null or "NONE"));}
    public int getMeshIndex()=>mesh;
    public void setMeshIndex(int v)=>mesh=v;
    public int getEmitter()=>t.Emitter;
    public bool isAttackableDoor()=>attackable;
    public void setIsAttackableDoor(bool v)=>attackable=v;
    public bool isEnemy()=>t.ShowHp&&(Castle?.getSiege()?.isInProgress()==true||Fort?.getSiege()?.isInProgress()==true);
    Castle? Castle=>CastleManager.getInstance().Near(X,Y,Z);
    Fort? Fort=>FortManager.getInstance().Near(X,Y,Z);
    /// <summary>Whether a player may strike this door now.</summary>
    internal bool AttackableBy(Player p)
    {
        if(attackable)return true;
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
        yield return new StaticObjectInfo(this,Castle!=null||Fort!=null).Encode();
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
    public Door? getDoor(int id)
    {
        if(doors.TryGetValue(id,out var d))return d;
        if(!templates.TryGetValue(id,out var t))return null;
        doors[id]=d=new(t,0);d.spawnMe();return d;
    }
    internal IEnumerable<Door> Inside(ZoneType zone)=>templates.Values.Where(t=>zone.isInsideZone(t.X,t.Y,t.Z)).Select(t=>getDoor(t.Id)!).ToArray();
    internal static Door Spawn(DoorTemplate t,int instance){var d=new Door(t,instance);d.spawnMe();return d;}
}
