using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>One leg of a course. Without speed the vessel jumps there and turns to <paramref name="Rotation"/>.</summary>
internal sealed record Waypoint(int X,int Y,int Z,int Speed,int Rotation)
{
    internal static Waypoint[] Of(IEnumerable<FlightPoint> points)=>points.Select(p=>new Waypoint(p.X,p.Y,p.Z,p.Speed,p.Rotation)).ToArray();
}
/// <summary>A ship on the water or in the air that carries characters along.</summary>
internal abstract class Vessel:Creature
{
    internal readonly HashSet<Player> Passengers=[];
    /// <summary>What happens at the end of a course.</summary>
    internal Action? Engine;
    /// <summary>The dock it lies in, 0 while away.</summary>
    internal int Dock;
    internal Location? Exit;
    internal bool Jumping {get;private set;}
    internal double Speed;
    internal int Rotation;
    Waypoint[]? course;
    int leg;
    double x,y,z;
    long sailedAt;
    protected Vessel(){ObjectId=GameWorld.Current.NextId();}
    public override string getName()=>"";
    public override int getId()=>0;
    public override int getLevel()=>0;
    public override double BaseStat(string stat)=>stat is "maxHp"?50000:0;
    public override double getCollisionRadius()=>0;
    public override double getCollisionHeight()=>0;
    public override double getMoveSpeed()=>Speed;
    internal override void ReduceHp(double amount,Creature? attacker,Skill? skill,bool overTime){}
    internal void Start(int delay)=>ThreadPool.schedule(()=>Engine?.Invoke(),delay);
    internal Location Shore=>Exit??MapRegionData.getInstance().getTeleToLocation(this,TeleportWhereType.TOWN);

    // Sailing
    protected abstract void Departed();
    protected abstract void Stopped();
    internal void Sail(Waypoint[] path)
    {
        course=path;leg=0;if(path.Length>0)Head(path[0]);
    }
    void Head(Waypoint p)
    {
        if(p.Speed>0)Speed=p.Speed;
        if(p.Rotation>0)Rotation=p.Rotation;
        Steer(p.X,p.Y,p.Z);
    }
    internal void Steer(int tx,int ty,int tz)
    {
        double dx=(double)tx-X,dy=(double)ty-Y;
        if(double.Hypot(dx,dy)>1)Heading=LocationUtil.calculateHeadingFrom(dx,dy);
        Destination=new(tx,ty,tz,Heading);(x,y,z)=(X,Y,Z);sailedAt=GameWorld.Now;Departed();
    }
    internal void Stay(){if(Destination==null)return;Destination=null;Stopped();}
    internal void Advance(long now)
    {
        if(Destination is not {} goal)return;
        double step=getMoveSpeed()*Math.Max(0,now-sailedAt)/1000;sailedAt=now;
        double dx=goal.getX()-x,dy=goal.getY()-y,dz=goal.getZ()-z,left=Math.Sqrt(dx*dx+dy*dy+dz*dz);
        if(left>step+.5){x+=dx*step/left;y+=dy*step/left;z+=dz*step/left;Move((int)x,(int)y,(int)z);return;}
        Destination=null;Move(goal.getX(),goal.getY(),goal.getZ());
        // Reaching a dock may already have sent the vessel somewhere else.
        if(!Present||Destination!=null)return;
        if(course!=null)
        {
            if(++leg<course.Length)
            {
                var next=course[leg];
                if(next.Speed!=0){Head(next);return;}
                course=null;Jump(next);
            }
            else course=null;
        }
        Stopped();Start(10);
    }
    void Move(int nx,int ny,int nz)
    {
        if((X,Y,Z)==(nx,ny,nz))return;
        setXYZ(nx,ny,nz);Carry();
    }
    void Carry(){foreach(var p in Passengers)p.Session.Shift(new(X,Y,Z,p.Heading));}
    void Jump(Waypoint to)
    {
        Jumping=true;
        try
        {
            foreach(var p in Passengers)p.teleToLocation(to.X,to.Y,to.Z,p.Heading,0);
            GameWorld.Current.Hide(this);
            if(to.Rotation!=0)Heading=to.Rotation;
            setXYZ(to.X,to.Y,to.Z);
            if(Present)GameWorld.Current.Show(this);
        }
        finally{Jumping=false;}
    }

    // Passengers
    internal virtual bool Board(Player p){if(p.Vessel!=null&&p.Vessel!=this)return false;return Passengers.Add(p);}
    /// <summary>Forgets a character who is no longer aboard, wherever it went.</summary>
    internal virtual void Drop(Player p){Passengers.Remove(p);if(p.Vessel==this){p.Vessel=null;p.Deck=null;p.setInsideZone(ZoneId.PEACE,false);}}
    internal virtual void Oust(Player p){Drop(p);var at=Shore;p.teleToLocation(at.getX(),at.getY(),at.getZ(),p.Heading,0);}
    internal void OustAll(){foreach(var p in Passengers.ToArray())Oust(p);}
    internal void Tell(ServerPacket packet){foreach(var p in Passengers)p.sendPacket(packet);}
    public override bool deleteMe()
    {
        Engine=null;course=null;Destination=null;OustAll();GameWorld.Current.Remove(this);return true;
    }
}
internal sealed class Boat:Vessel
{
    byte[] Info=>Packets.VehicleInfo(ObjectId,X,Y,Z,Heading);
    byte[] Course=>Packets.VehicleDeparture(ObjectId,(int)Speed,Rotation,getXdestination(),getYdestination(),getZdestination());
    internal override IEnumerable<byte[]> Appearance(Player viewer){yield return Info;if(isMoving())yield return Course;}
    bool under;
    protected override void Departed(){if(!under){under=true;broadcastPacket(new RawPacket(Packets.VehicleStarted(ObjectId,1)));}broadcastPacket(new RawPacket(Course));}
    protected override void Stopped(){under=false;broadcastPacket(new RawPacket(Packets.VehicleStarted(ObjectId,0)));broadcastPacket(new RawPacket(Info));}

    // Requests of the client
    static Boat? Of(Player p)=>p.Vessel as Boat;
    static byte[] Rest(Player p,int boat)=>Wired.Plain(ServerPackets.STOP_MOVE_IN_VEHICLE,p.ObjectId,boat,p.Deck!.getX(),p.Deck.getY(),p.Deck.getZ(),p.Heading);
    internal static bool Enter(Player p,int id,Location at)
    {
        var boat=Of(p);
        if(boat!=null?boat.ObjectId!=id:p.Vessel!=null)return false;
        if(boat==null)
        {
            boat=Vessels.All.Find(id) as Boat;
            if(boat==null||boat.isMoving()||p.InstanceId!=boat.InstanceId||p.calculateDistance3D(boat)>1000)return false;
        }
        p.Deck=at;p.Vessel=boat;
        p.broadcastPacket(new RawPacket(Wired.Plain(ServerPackets.GET_ON_VEHICLE,p.ObjectId,boat.ObjectId,at.getX(),at.getY(),at.getZ())));
        p.setInsideZone(ZoneId.PEACE,true);p.Session.Shift(new(boat.X,boat.Y,boat.Z,p.Heading));return true;
    }
    internal static bool Leave(Player p,int id,Location to)
    {
        if(Of(p) is not {} boat||boat.ObjectId!=id||boat.isMoving()||p.calculateDistance3D(to)>1000)return false;
        p.broadcastPacket(new RawPacket(Rest(p,id)));boat.Drop(p);
        p.Post([31]);p.broadcastPacket(new RawPacket(Packets.GetOffVehicle(p.ObjectId,id,to.getX(),to.getY(),to.getZ())));
        p.Session.Shift(new(to.getX(),to.getY(),to.getZ(),p.Heading));return true;
    }
    internal static bool Walk(Player p,int id,Location to,Location from)
    {
        if(Of(p) is not {} boat||boat.ObjectId!=id)return false;
        if((to.getX(),to.getY(),to.getZ())==(from.getX(),from.getY(),from.getZ())){p.Post(Rest(p,id));return true;}
        if(p.Sitting||p.isMovementDisabled()||p.isAttackingNow()&&p.Q.getActiveWeaponInstance()?.getItemType()==HighFiveQuests.WeaponType.BOW)return false;
        if(p.hasSummon()){p.sendPacket(M.YOU_SHOULD_RELEASE_YOUR_PET_OR_SERVITOR_SO_THAT_IT_DOES_NOT_FALL_OFF_OF_THE_BOAT_AND_DROWN);return false;}
        if(p.isTransformed()){p.sendPacket(M.YOU_CANNOT_POLYMORPH_WHILE_RIDING_A_BOAT);return false;}
        p.Deck=to;p.broadcastPacket(new RawPacket(Wired.Plain(ServerPackets.MOVE_TO_LOCATION_IN_VEHICLE,p.ObjectId,id,to.getX(),to.getY(),to.getZ(),from.getX(),from.getY(),from.getZ())));return true;
    }
    internal static bool Halt(Player p,int id,Location at,int heading)
    {
        if(Of(p) is not {} boat||boat.ObjectId!=id)return false;
        p.Deck=at;p.Heading=heading&65535;p.broadcastPacket(new RawPacket(Rest(p,id)));return true;
    }
}
internal class AirShip:Vessel
{
    internal const int HELM=13556;
    internal virtual int Captain=>0;
    protected virtual int Wheel=>0;
    internal int Fuel;
    internal virtual int MaxFuel=>0;
    internal virtual bool Steerable=>false;
    internal AirShip(){Speed=280;Rotation=2000;}
    byte[] Info=>WorldPackets.Extended(ServerPackets.EX_AIRSHIP_INFO,[ObjectId,X,Y,Z,Heading,Captain,(int)getMoveSpeed(),Rotation,Wheel,..Wheel!=0?new object[]{0x16e,0,0x6b,0x15c,0,0x69}:[0,0,0,0,0,0],Fuel,MaxFuel]);
    byte[] Course=>Packets.ExMoveToLocationAirShip(ObjectId,getXdestination(),getYdestination(),getZdestination(),X,Y,Z);
    internal override IEnumerable<byte[]> Appearance(Player viewer){yield return Info;if(isMoving())yield return Course;}
    protected override void Departed()=>broadcastPacket(new RawPacket(Course));
    protected override void Stopped()=>broadcastPacket(new RawPacket(Packets.ExStopMoveAirShip(ObjectId,X,Y,Z,Heading)));
    internal void Update()=>broadcastPacket(new RawPacket(Info));
    internal override bool Board(Player p)
    {
        if(!base.Board(p))return false;
        p.Vessel=this;p.Deck=new(0,0,0);
        p.broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_GET_ON_AIRSHIP,p.ObjectId,ObjectId,0,0,0)));
        p.Session.Shift(new(X,Y,Z,p.Heading));return true;
    }
    internal override void Oust(Player p)
    {
        Drop(p);var at=Shore;
        p.broadcastPacket(new RawPacket(Packets.ExGetOffAirShip(p.ObjectId,ObjectId,at.getX(),at.getY(),at.getZ())));
        p.teleToLocation(at.getX(),at.getY(),at.getZ(),p.Heading,0);
    }
    /// <summary>Why someone may not come aboard now.</summary>
    internal static M? Refusal(Player p)=>
        p.isTransformed()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_TRANSFORMED:p.isParalyzed()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_PETRIFIED:p.isDead()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_DEAD:
        p.isInCombat()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_IN_BATTLE:p.isInDuel()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_IN_A_DUEL:p.Sitting?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_SITTING:
        p.isFishing()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_FISHING:p.isCastingNow()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_CASTING:p.isCursedWeaponEquipped()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHEN_A_CURSED_WEAPON_IS_EQUIPPED:
        p.P.Bag.Worn(Doll.RHAND)?.Id==ItemDesk.COMBAT_FLAG?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_HOLDING_A_FLAG:p.hasSummon()||p.isMounted()?M.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_A_PET_OR_A_SERVITOR_IS_SUMMONED:
        p.isFlyingMounted()?M.YOU_CANNOT_BOARD_BECAUSE_YOU_DO_NOT_MEET_THE_REQUIREMENTS:null;
    internal static bool Walk(Player p,int id,Location to,Location from)
    {
        if(p.Vessel is not AirShip ship||ship.ObjectId!=id)return false;
        if((to.getX(),to.getY(),to.getZ())==(from.getX(),from.getY(),from.getZ()))
        {
            p.Post(WorldPackets.Extended(ServerPackets.EX_STOP_MOVE_IN_AIRSHIP,p.ObjectId,id,p.Deck!.getX(),p.Deck.getY(),p.Deck.getZ(),p.Heading));return true;
        }
        if(p.Sitting||p.isMovementDisabled()||p.isAttackingNow()&&p.Q.getActiveWeaponInstance()?.getItemType()==HighFiveQuests.WeaponType.BOW)return false;
        p.Deck=to;p.broadcastPacket(new RawPacket(WorldPackets.Extended(ServerPackets.EX_MOVE_TO_LOCATION_IN_AIRSHIP,p.ObjectId,id,to.getX(),to.getY(),to.getZ(),p.Heading)));return true;
    }
}
/// <summary>The airship of a clan, steered by whoever stands at the helm.</summary>
internal sealed class ClanAirShip:AirShip
{
    const int LOW=40,NEAR=50,MAX_X=-166168,MAX_Z=6105,MIN_Z=-895,STEP=300,FULL=600,BURN=10;
    internal readonly HighFiveQuests.Clan Owner;
    readonly int wheel=GameWorld.Current.NextId();
    readonly ScheduledFuture watch,burn;
    Player? captain;
    internal ClanAirShip(HighFiveQuests.Clan owner)
    {
        Owner=owner;Fuel=owner.AirshipFuel;
        watch=ThreadPool.scheduleAtFixedRate(()=>{if(Present&&Passengers.Count==0&&Dock==0)deleteMe();},60000,10000);
        burn=ThreadPool.scheduleAtFixedRate(()=>{if(Fuel>0){Refuel(-BURN);Update();}},60000,60000);
    }
    internal override int MaxFuel=>FULL;
    internal override int Captain=>captain?.ObjectId??0;
    protected override int Wheel=>wheel;
    internal override bool Steerable=>Dock==0;
    public override double getMoveSpeed()=>Dock!=0||Fuel>0?Speed:Speed*.05;
    internal void Refuel(int by)
    {
        int old=Fuel;Fuel=Math.Clamp(Fuel+by,0,FULL);
        if(Fuel==0&&old>0)Tell(new SystemMessage(M.THE_AIRSHIP_S_FUEL_EP_HAS_RUN_OUT_THE_AIRSHIP_S_SPEED_WILL_BE_GREATLY_DECREASED_IN_THIS_CONDITION));
        else if(Fuel<LOW)Tell(new SystemMessage(M.THE_AIRSHIP_S_FUEL_EP_WILL_SOON_RUN_OUT));
    }
    internal bool IsCaptain(Player p)=>captain==p;
    internal bool Take(Player p)
    {
        if(captain!=null||p.Vessel!=this){p.sendPacket(M.YOU_CANNOT_CONTROL_THE_HELM_BECAUSE_YOU_DO_NOT_MEET_THE_REQUIREMENTS);return false;}
        long dx=p.Deck!.getX()-0x16eL,dy=p.Deck.getY(),dz=p.Deck.getZ()-0x6bL;
        M? why=dx*dx+dy*dy+dz*dz>NEAR*NEAR?M.YOU_CANNOT_CONTROL_BECAUSE_YOU_ARE_TOO_FAR:p.isInCombat()?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_IN_A_BATTLE:p.Sitting?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_IN_A_SITTING_POSITION:
            p.isParalyzed()?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_YOU_ARE_PETRIFIED:p.isCursedWeaponEquipped()?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_A_CURSED_WEAPON_IS_EQUIPPED:p.isDead()?M.YOU_CANNOT_CONTROL_THE_HELM_WHEN_YOU_ARE_DEAD:
            p.isCastingNow()?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_USING_A_SKILL:p.isTransformed()?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_TRANSFORMED:
            p.P.Bag.Worn(Doll.RHAND)?.Id==ItemDesk.COMBAT_FLAG?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_HOLDING_A_FLAG:p.isInDuel()?M.YOU_CANNOT_CONTROL_THE_HELM_WHILE_IN_A_DUEL:null;
        if(why is {} no){p.sendPacket(no);return false;}
        captain=p;Update();Seen(p);return true;
    }
    internal bool Release(Player p){if(captain!=p)return false;captain=null;Update();Seen(p);return true;}
    static void Seen(Player p){p.Changed();GameWorld.Current.Refresh(p);}
    internal override void Drop(Player p){if(captain==p){captain=null;if(Present)Update();}base.Drop(p);}
    /// <summary>Orders from the helm: a course, a stop, climbing, sinking or a jump from the dock.</summary>
    internal static bool Command(Player p,int order,int a,int b)
    {
        if(p.Vessel is not ClanAirShip ship||ship.captain!=p)return false;
        if(order==4)return ship.Travel(a);
        if(!ship.Steerable)return false;
        switch(order)
        {
            case 0:if(a>=MAX_X||Math.Abs((long)b)>300000||a<-330000)return false;ship.Steer(a,b,ship.Z);return true;
            case 1:ship.Stay();return true;
            case 2:if(ship.Z<MAX_Z)ship.Steer(ship.X,ship.Y,Math.Min(ship.Z+STEP,MAX_Z));return true;
            case 3:if(ship.Z>MIN_Z)ship.Steer(ship.X,ship.Y,Math.Max(ship.Z-STEP,MIN_Z));return true;
            default:return false;
        }
    }
    HighFiveQuests.Dock? Port=>Harbour.Docks.FirstOrDefault(d=>d.Zone==Dock);
    /// <summary>Choice -1 is the first course of the dock: simply leaving it.</summary>
    bool Travel(int choice)
    {
        if(Port is not {} port||isMoving()||choice<-1||choice>=port.Routes.Length-1)return false;
        var route=port.Routes[choice+1];
        if(route.Fuel>Fuel){captain!.sendPacket(M.YOUR_SHIP_CANNOT_TELEPORT_BECAUSE_IT_DOES_NOT_HAVE_ENOUGH_FUEL_FOR_THE_TRIP);return false;}
        if(route.Fuel>0)Refuel(-route.Fuel);
        Sail(Waypoint.Of(route.Points));return true;
    }
    internal static bool Destinations(Player p)
    {
        if(p.Vessel is not ClanAirShip ship||ship.captain!=p||ship.isMoving()||ship.Port is not {} port)return false;
        p.Post(WorldPackets.Extended(ServerPackets.EX_AIRSHIP_TELEPORT_LIST,[port.Area,port.Routes.Length,..port.Routes.SelectMany((r,i)=>new object[]{i-1,r.Fuel,r.Points[^1].X,r.Points[^1].Y,r.Points[^1].Z})]));return true;
    }
    public override bool deleteMe()
    {
        if(!Present)return false;
        watch.cancel(false);burn.cancel(false);Owner.AirshipFuel=Fuel;GameWorld.Current.SaveRequested=true;
        broadcastPacket(new RawPacket(Wire.Packet((int)ServerPackets.DELETE_OBJECT,wheel,0)));return base.deleteMe();
    }
}
/// <summary>Every ship of the realm: ferries on their schedule, the airship to Gracia and those of the clans.</summary>
internal sealed class Vessels
{
    const int TALKER=801,BUSY_RETRY=5000,SHOUT_EVERY=35,JUMP_WAIT=5000,ANNOUNCED=600;
    readonly Dictionary<int,Vessel> fleet=[];
    readonly Dictionary<int,Boat> docks=[];
    internal AirShip? Gracia {get;private set;}
    internal static Vessels All=>GameWorld.Current.Service<Vessels>();
    internal Vessel? Find(int id)=>fleet.GetValueOrDefault(id);
    internal IEnumerable<Boat> Boats=>fleet.Values.OfType<Boat>();
    internal ClanAirShip? Of(HighFiveQuests.Clan clan)=>fleet.Values.OfType<ClanAirShip>().FirstOrDefault(s=>s.Owner==clan&&s.Present);
    internal void Tick(long now)
    {
        foreach(var v in fleet.Values.ToArray())if(v.Present&&v.isMoving())GameWorld.Guard(()=>v.Advance(now));
        foreach(var v in fleet.Values.Where(v=>!v.Present).ToArray())fleet.Remove(v.ObjectId);
    }
    /// <summary>A realm that stops keeps the fuel of the airships still flying.</summary>
    internal void Store(){foreach(var s in fleet.Values.OfType<ClanAirShip>())if(s.Present)s.Owner.AirshipFuel=s.Fuel;}
    T Launch<T>(T vessel,int x,int y,int z,int heading) where T:Vessel
    {
        vessel.X=x;vessel.Y=y;vessel.Z=z;vessel.Heading=heading;fleet[vessel.ObjectId]=vessel;GameWorld.Current.Add(vessel);return vessel;
    }
    internal ClanAirShip Summon(HighFiveQuests.Clan clan,HighFiveQuests.Location at)=>Launch(new ClanAirShip(clan),at.X,at.Y,at.Z,at.Heading);
    static int I(XElement e,string name)=>(int?)e.Attribute(name)??0;
    static Location At(XElement e)=>new(I(e,"x"),I(e,"y"),I(e,"z"));
    static Location? Maybe(XElement? e)=>e==null?null:At(e);

    // Ferries
    sealed record Call(string? Sound,M First,int Second,int Wait);
    sealed record Station(Location At,int Dock,int Speed,int Rotation,int Delay,int Busy,Location? Kick,int Ticket,Location? TicketExit,Call[] Calls);
    sealed class Ferry{internal required Boat Boat;internal required Station[] Stations;internal required Location[] Heard;internal int At,Said,Shouts;internal bool Waited;}
    internal void OpenFerries()
    {
        foreach(var e in XElement.Load(DataFile.At("BoatData.xml")).Elements("boat"))
        {
            var stations=e.Elements("station").Select(s=>new Station(At(s),I(s,"dockId"),I(s,"moveSpeed"),I(s,"rotationSpeed"),I(s,"departDelay"),I(s,"busyMessageId"),Maybe(s.Element("kick")),
                s.Element("ticket") is {} t?I(t,"itemId"):0,Maybe(s.Element("ticket")),s.Elements("action").Select(a=>new Call((string?)a.Attribute("sound"),(M)I(a,"messageId"),I(a,"messageId2"),I(a,"wait"))).ToArray())).ToArray();
            var at=stations[0].At;var boat=Launch(new Boat(),at.getX(),at.getY(),at.getZ(),I(e,"heading"));
            if(stations[0].Dock>0)docks[stations[0].Dock]=boat;
            if(stations[0].Kick!=null)boat.Exit=stations[0].Kick;
            var ferry=new Ferry{Boat=boat,Stations=stations,Heard=e.Elements("broadcastPoint").Select(At).ToArray()};
            boat.Engine=()=>Run(ferry);boat.Start(I(e,"initialDelay"));
        }
    }
    static void Shout(Ferry f,params byte[][] packets)
    {
        foreach(var p in GameWorld.Current.Everyone)
            if(f.Heard.Any(h=>double.Hypot((double)p.X-h.getX(),(double)p.Y-h.getY())<GeneralConfig.BOAT_BROADCAST_RADIUS))foreach(var packet in packets)p.Post(packet);
    }
    static byte[] Say(M text)=>Wired.Plain(ServerPackets.SAY2,0,11,TALKER,(int)text);
    void Run(Ferry f)
    {
        var here=f.Stations[f.At];
        if(here.Kick!=null)f.Boat.Exit=here.Kick;
        while(f.Said<here.Calls.Length)
        {
            var c=here.Calls[f.Said++];List<byte[]> packets=[];
            if(c.Sound!=null)packets.Add(new PlaySound(0,c.Sound,1,f.Boat.ObjectId,here.At.getX(),here.At.getY(),here.At.getZ()).Encode());
            packets.Add(Say(c.First));if(c.Second>0)packets.Add(Say((M)c.Second));
            Shout(f,[..packets]);
            if(c.Wait>0){f.Boat.Start(c.Wait);return;}
        }
        if(!f.Waited&&here.Delay>0){f.Waited=true;f.Boat.Start(here.Delay);return;}
        int to=(f.At+1)%f.Stations.Length;var next=f.Stations[to];
        if(next.Dock>0&&docks.TryGetValue(next.Dock,out var other)&&other!=f.Boat)
        {
            if(++f.Shouts>SHOUT_EVERY)f.Shouts=1;
            if(f.Shouts==1&&here.Busy>0)Shout(f,Say((M)here.Busy));
            f.Boat.Start(BUSY_RETRY);return;
        }
        f.Shouts=0;
        if(here.Dock>0&&docks.GetValueOrDefault(here.Dock)==f.Boat)docks.Remove(here.Dock);
        if(next.Dock>0)docks[next.Dock]=f.Boat;
        if(here.Ticket>0)Collect(f.Boat,here.Ticket,here.TicketExit!);else if(here.Kick!=null)Collect(f.Boat,0,here.Kick);
        f.At=to;f.Said=0;f.Waited=false;
        f.Boat.Sail([new(next.At.getX(),next.At.getY(),next.At.getZ(),here.Speed,here.Rotation)]);
    }
    /// <summary>Takes the fare. Whoever has no ticket stays on the pier.</summary>
    static void Collect(Boat boat,int ticket,Location pier)
    {
        foreach(var p in GameWorld.Current.Everyone.Where(p=>p.Vessel==boat).ToArray())
        {
            if(ticket>0&&!p.destroyItemByItemId(ItemProcessType.FEE,ticket,1,boat,false))
            {
                p.sendPacket(M.YOU_DO_NOT_POSSESS_THE_CORRECT_TICKET_TO_BOARD_THE_BOAT);
                p.broadcastPacket(new RawPacket(Packets.GetOffVehicle(p.ObjectId,boat.ObjectId,pier.getX(),pier.getY(),pier.getZ())));
                boat.Drop(p);p.teleToLocation(pier,true);continue;
            }
            boat.Board(p);
        }
    }

    // The public airship
    sealed record Port(int Dock,int Stay,int Speaker,int Arrives,int Leaves,Location Exit);
    sealed record Leg(Waypoint[] Path,Port? Port,Location? Exit);
    static List<Leg> Legs(XElement ship)
    {
        int speed=I(ship,"moveSpeed"),rotation=I(ship,"rotationSpeed");
        var steps=ship.Elements().Where(e=>e.Name.LocalName is "point" or "port" or "teleport").ToArray();
        List<Leg> legs=[];List<Waypoint> path=[];
        for(int i=0;i<steps.Length;i++)
        {
            var s=steps[i];bool jump=s.Name=="teleport";
            path.Add(new(I(s,"x"),I(s,"y"),I(s,"z"),jump?0:speed,jump?I(s,"heading"):rotation));
            if(jump)
            {
                var after=Enumerable.Range(1,steps.Length).Select(n=>steps[(i+n)%steps.Length]).First(e=>e.Name=="port");
                legs.Add(new([..path],null,At(after.Element("oust")!)));path=[];
            }
            else if(s.Name=="port"){legs.Add(new([..path],new(I(s,"dockId"),I(s,"stopover"),I(s,"announcerNpcId"),I(s,"arriveNpcStringId"),I(s,"departNpcStringId"),At(s.Element("oust")!)),null));path=[];}
        }
        if(path.Count>0)legs[0]=legs[0] with{Path=[..path,..legs[0].Path]};
        return legs;
    }
    internal void OpenAirLine()
    {
        if(Gracia!=null)return;
        var data=XElement.Load(DataFile.At("AirShipData.xml")).Elements("airship").First(a=>I(a,"id")==0);
        var legs=Legs(data);var start=data.Element("start")!;
        var ship=Gracia=Launch(new AirShip(),I(start,"x"),I(start,"y"),I(start,"z"),I(start,"heading"));
        ship.Exit=legs.First(l=>l.Port!=null).Port!.Exit;
        int at=legs.Count-1;bool arrived=false;
        void Announce(Port port,int text)
        {
            if(World.getVisibleObjectsInRange<Npc>(ship,ANNOUNCED).FirstOrDefault(n=>n.getId()==port.Speaker) is {} n)n.broadcastPacket(new NpcSay(n,ChatType.NPC_SHOUT,(NpcStringId)text));
        }
        ship.Engine=()=>
        {
            var leg=legs[at];
            if(arrived)
            {
                arrived=false;
                if(leg.Port is {} port){Announce(port,port.Arrives);ship.Dock=port.Dock;ship.Exit=port.Exit;ship.OustAll();ship.Start(port.Stay);}
                else{ship.Exit=leg.Exit;ship.Start(JUMP_WAIT);}
                return;
            }
            if(leg.Port is {} from){Announce(from,from.Leaves);ship.Dock=0;}
            at=(at+1)%legs.Count;arrived=true;ship.Sail(legs[at].Path);
        };
        ship.Start(I(data,"initialDelay"));
    }
    /// <summary>Conditions of skills that have to do with airships.</summary>
    internal static bool Permits(Creature who,Skill skill)=>skill.Conditions.All(c=>c.Name switch
    {
        "CanRefuelAirship"=>who is Player{Vessel:ClanAirShip s}&&s.Fuel+c.Int("amount",1)<=s.MaxFuel,
        "OpCanNotUseAirship"=>who is Player&&(who as Player)!.Vessel is not AirShip,
        _=>true
    });
}

// The four docks of clan airships in Gracia
internal abstract class Harbour:WorldScript
{
    const int LICENSE=13559,STARSTONE=13277,COST=5,FULL=600,WAIT=300000;
    internal static readonly HighFiveQuests.Dock[] Docks=[new HighFiveQuests.KeucereusNorthController().Port,new HighFiveQuests.KeucereusSouthController().Port,new HighFiveQuests.SoDController().Port,new HighFiveQuests.SoIController().Port];
    readonly HighFiveQuests.Dock dock;
    bool busy;
    internal ClanAirShip? Docked {get;private set;}
    protected Harbour(HighFiveQuests.Dock dock)
    {
        this.dock=dock;addStartNpc(dock.NpcId);addFirstTalkId(dock.NpcId);addTalkId(dock.NpcId);addEnterZoneId(dock.Zone);addExitZoneId(dock.Zone);
    }
    public override string? onFirstTalk(Npc npc,Player player)=>npc.getId()+".htm";
    public override string? onEvent(string e,Npc? npc,Player? player)
    {
        M? said=e.ToLowerInvariant() switch{"summon"=>Summon(npc!,player!),"board"=>Enter(player!),"register"=>Register(player!),_=>null};
        if(said is {} text)player!.sendPacket(text==M.AN_AIRSHIP_CANNOT_BE_SUMMONED_BECAUSE_YOU_DON_T_HAVE_ENOUGH_S1?new SystemMessage(text).addItemName(STARSTONE):new SystemMessage(text));
        return null;
    }
    M? Summon(Npc npc,Player p)
    {
        var clan=p.Q.Guild;
        if(Docked!=null&&Docked.Owner==clan)return M.THE_CLAN_OWNED_AIRSHIP_ALREADY_EXISTS;
        if(Docked!=null||busy)return M.ANOTHER_AIRSHIP_HAS_ALREADY_BEEN_SUMMONED_PLEASE_TRY_AGAIN_LATER;
        if(clan==null||!p.hasAccess(ClanAccess.ACCESS_AIRSHIP))return M.AIRSHIP_SUMMON_LICENSE_REGISTRATION_CAN_ONLY_BE_DONE_BY_THE_CLAN_LEADER;
        if(!clan.AirshipLicensed)return M.AN_AIRSHIP_CANNOT_BE_SUMMONED_BECAUSE_EITHER_YOU_HAVE_NOT_REGISTERED_YOUR_AIRSHIP_LICENSE_OR_THE_AIRSHIP_HAS_NOT_YET_BEEN_SUMMONED;
        if(Vessels.All.Of(clan)!=null)return M.YOUR_CLAN_S_AIRSHIP_IS_ALREADY_BEING_USED_BY_ANOTHER_CLAN_MEMBER;
        if(!p.destroyItemByItemId(ItemProcessType.FEE,STARSTONE,COST,npc,false))return M.AN_AIRSHIP_CANNOT_BE_SUMMONED_BECAUSE_YOU_DON_T_HAVE_ENOUGH_S1;
        busy=true;Vessels.All.Summon(clan,dock.Start).Sail(Waypoint.Of(dock.Arrival));
        npc.broadcastPacket(new NpcSay(npc,ChatType.NPC_SHOUT,NpcStringId.THE_AIRSHIP_HAS_BEEN_SUMMONED_IT_WILL_AUTOMATICALLY_DEPART_IN_5_MINUTES));return null;
    }
    M? Enter(Player p){if(AirShip.Refusal(p) is {} why)return why;Docked?.Board(p);return null;}
    static M? Register(Player p)
    {
        var clan=p.Q.Guild;
        if(clan==null||clan.Level<5)return M.IN_ORDER_TO_ACQUIRE_AN_AIRSHIP_THE_CLAN_S_LEVEL_MUST_BE_LEVEL_5_OR_HIGHER;
        if(!p.isClanLeader())return M.AIRSHIP_SUMMON_LICENSE_REGISTRATION_CAN_ONLY_BE_DONE_BY_THE_CLAN_LEADER;
        if(clan.AirshipLicensed)return M.THE_AIRSHIP_SUMMON_LICENSE_HAS_ALREADY_BEEN_ACQUIRED;
        if(!p.destroyItemByItemId(ItemProcessType.FEE,LICENSE,1,null,false))return M.AN_AIRSHIP_CANNOT_BE_SUMMONED_BECAUSE_YOU_DON_T_HAVE_ENOUGH_S1;
        clan.AirshipLicensed=true;clan.AirshipFuel=FULL;GameWorld.Current.SaveRequested=true;
        return M.THE_AIRSHIP_SUMMON_LICENSE_HAS_BEEN_ENTERED_YOUR_CLAN_CAN_NOW_SUMMON_THE_AIRSHIP;
    }
    public override void onTimerEvent(string e,Npc? npc,Player? player)
    {
        if(Docked is not {} ship)return;
        if(e=="DECAY")ship.deleteMe();
        else if(e=="DEPART"&&!ship.isMoving())ship.Sail(Waypoint.Of(dock.Departure));
    }
    public override void onEnterZone(Creature c,ZoneType zone)
    {
        if(c is not ClanAirShip ship||Docked!=null)return;
        Docked=ship;ship.Dock=dock.Zone;ship.Exit=new(dock.Exit.X,dock.Exit.Y,dock.Exit.Z);
        if(ship.Passengers.Count==0){startScriptTimer("DEPART",WAIT);return;}
        foreach(var p in ship.Passengers)p.playMovie((Movie)dock.Movie);
        startScriptTimer("DECAY",1000);
    }
    public override void onExitZone(Creature c,ZoneType zone)
    {
        if(c!=Docked||c is not ClanAirShip ship)return;
        cancelAllScriptTimers();ship.Dock=0;Docked=null;busy=false;
    }
}
internal sealed class KeucereusNorthController():Harbour(Docks[0]);
internal sealed class KeucereusSouthController():Harbour(Docks[1]);
internal sealed class SoDController():Harbour(Docks[2]);
internal sealed class SoIController():Harbour(Docks[3]);
/// <summary>The controllers of the airship between Gludio and Gracia.</summary>
internal sealed class AirShipGludioGracia:WorldScript
{
    public AirShipGludioGracia(){addStartNpc(32607,32609);addFirstTalkId(32607,32609);addTalkId(32607,32609);Vessels.All.OpenAirLine();}
    public override string? onFirstTalk(Npc npc,Player player)=>npc.getId()+".htm";
    public override string? onEvent(string e,Npc? npc,Player? player)
    {
        if(AirShip.Refusal(player!) is {} why){player!.sendPacket(why);return null;}
        if(Vessels.All.Gracia is {Dock:not 0} ship&&player!.Visible.ContainsKey(ship))ship.Board(player);
        return null;
    }
}
