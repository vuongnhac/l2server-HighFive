namespace HighFiveQuests;
internal sealed record FlightPoint(int X,int Y,int Z,int Speed=350,int Rotation=4000)
{
    internal Location Position=>new(X,Y,Z);
}
internal sealed record FlightRoute(int Fuel,FlightPoint[] Points);
internal sealed record Dock(int NpcId,int Zone,int Area,Location Start,Location Exit,int Movie,FlightPoint[] Arrival,FlightPoint[] Departure,FlightRoute[] Routes)
{
    internal static long Millis(Location start,IEnumerable<FlightPoint> points)
    {
        double time=0;
        foreach(var pt in points)
        {
            if(pt.Speed>0)time+=LocationUtil.Distance(start,pt.Position,true)*1000/pt.Speed;
            start=pt.Position;
        }
        return Math.Max(1,(long)Math.Ceiling(time));
    }
}
internal sealed class Flight(Clan clan,Dock origin,long now)
{
    internal readonly Clan Owner=clan;
    internal readonly HashSet<Player> Passengers=[];
    internal Dock Port=origin;
    internal long Arrive=now+Dock.Millis(origin.Start,origin.Arrival);
    internal long Depart=now+Dock.Millis(origin.Start,origin.Arrival)+300000;
    internal bool Travelling;
}
internal sealed partial class ClanRegistry
{
    internal readonly Dictionary<int,Flight> Flights=[];
    internal readonly Dictionary<Player,(Location Exit,long Due)> Shuttle=[];
    internal void TickFlights(long now)
    {
        foreach(var trip in Shuttle.Where(x=>x.Value.Due<=now).ToArray())
        {
            Shuttle.Remove(trip.Key);
            if(!trip.Key.isDead())trip.Key.teleToLocation(trip.Value.Exit);
        }
        foreach(var (zone,f) in Flights.ToArray())
        {
            if(f.Travelling)
            {
                if(now<f.Arrive)continue;
                foreach(var passenger in f.Passengers)
                {
                    passenger.Post(WorldPackets.Extended(ServerPackets.EX_START_SCENE_PLAYER,f.Port.Movie));
                    passenger.teleToLocation(f.Port.Exit);
                }
            }
            else if(now<f.Depart+Dock.Millis(f.Port.Arrival[^1].Position,f.Port.Departure))continue;
            Flights.Remove(zone);
            f.Owner.AirshipActive=false;
        }
    }
    internal bool Refuel(Player p,int item)
    {
        if(item is not (13277 or 13278)||p.P.Bag.GetValueOrDefault(item)<1)return false;
        var ship=Flights.Values.FirstOrDefault(f=>f.Passengers.Contains(p));
        if(ship==null||ship.Owner.AirshipFuel>=600)return false;
        ship.Owner.AirshipFuel=Math.Min(600,ship.Owner.AirshipFuel+(item==13277?25:100));
        p.P.Grant(item,-1);return true;
    }
    internal bool Aboard(Player p)=>Shuttle.ContainsKey(p)||Flights.Values.Any(f=>f.Passengers.Contains(p));
    internal void ExitFlight(Player p)
    {
        Shuttle.Remove(p);
        foreach(var f in Flights.Values)f.Passengers.Remove(p);
    }
}
internal abstract class AirShipController:NpcScript
{
    internal readonly Dock Port;
    protected AirShipController(Dock port)
    {
        Port=port;
        addStartNpc(port.NpcId);addFirstTalkId(port.NpcId);addTalkId(port.NpcId);
    }
    public override string onTalk(Npc npc,Player player)=>npc.Id+".htm";
    internal static bool Eligible(Player p)=>!p.isDead()&&!p.isInCombat()&&!p.isTransformed()&&!p.hasSummon()&&p.getInstanceId()==0;
    public override string? onEvent(string evt,Npc npc,Player p)
    {
        var world=Scene.Estates;var now=Scene.Now;
        world.TickFlights(now);
        if(npc.Id!=Port.NpcId||p.isDead()||p.getInstanceId()!=0)return null;
        var clan=p.Guild;
        if(evt.Equals("register",StringComparison.OrdinalIgnoreCase))
        {
            if(clan==null||clan.Level<5){p.sendPacket(SystemMessageId.IN_ORDER_TO_ACQUIRE_AN_AIRSHIP_THE_CLAN_S_LEVEL_MUST_BE_LEVEL_5_OR_HIGHER);return null;}
            if(!p.isClanLeader()){p.sendPacket(SystemMessageId.AIRSHIP_SUMMON_LICENSE_REGISTRATION_CAN_ONLY_BE_DONE_BY_THE_CLAN_LEADER);return null;}
            if(clan.AirshipLicensed){p.sendPacket(SystemMessageId.THE_AIRSHIP_SUMMON_LICENSE_HAS_ALREADY_BEEN_ACQUIRED);return null;}
            if(!hasQuestItems(p,13559))return "Airship license required.";
            takeItems(p,13559,1);clan.AirshipLicensed=true;
            p.sendPacket(SystemMessageId.THE_AIRSHIP_SUMMON_LICENSE_HAS_BEEN_ENTERED_YOUR_CLAN_CAN_NOW_SUMMON_THE_AIRSHIP);
            return null;
        }
        if(evt.Equals("summon",StringComparison.OrdinalIgnoreCase))
        {
            if(clan==null||!clan.AirshipLicensed||!p.hasAccess(ClanAccess.ACCESS_AIRSHIP))return "Airship license and clan permission required.";
            if(world.Flights.ContainsKey(Port.Zone)||world.Flights.Values.Any(f=>f.Owner==clan))return "The dock or airship is in use.";
            if(getQuestItemsCount(p,13277)<5)return "Five Starstones required.";
            takeItems(p,13277,5);
            world.Flights.Add(Port.Zone,new(clan,Port,now));clan.AirshipActive=true;
            npc.broadcastSay(ChatType.NPC_SHOUT,NpcStringId.THE_AIRSHIP_HAS_BEEN_SUMMONED_IT_WILL_AUTOMATICALLY_DEPART_IN_5_MINUTES);
            return null;
        }
        if(!world.Flights.TryGetValue(Port.Zone,out var ship)||ship.Travelling||now<ship.Arrive||now>=ship.Depart)return "No airship is docked.";
        if(!Eligible(p))return "Cannot board in your current state.";
        if(evt.Equals("board",StringComparison.OrdinalIgnoreCase))
        {
            if(!world.Aboard(p))ship.Passengers.Add(p);
            if(!ship.Passengers.Contains(p)||clan!=ship.Owner||!p.isClanLeader())return "Waiting for the captain.";
            var links=Destinations().Select(x=>$"<a action=\"bypass -h Script {Name} depart {x.Item1.Zone}\">{x.Item1.NpcId} ({x.Item2.Fuel} fuel)</a><br>");
            return "<html><body>"+string.Concat(links)+"</body></html>";
        }
        if(evt.StartsWith("depart ")&&int.TryParse(evt.AsSpan(7),out var zone)&&ship.Owner==clan&&p.isClanLeader()&&ship.Passengers.Contains(p))
        {
            var (target,route)=Destinations().FirstOrDefault(x=>x.Item1.Zone==zone);
            if(target==null||world.Flights.ContainsKey(zone)||clan.AirshipFuel<route.Fuel)return "Destination busy or insufficient fuel.";
            clan.AirshipFuel-=route.Fuel;
            world.Flights.Remove(Port.Zone);world.Flights.Add(zone,ship);
            ship.Travelling=true;ship.Port=target;
            ship.Arrive=now+Dock.Millis(Port.Arrival[^1].Position,route.Points)+Dock.Millis(target.Start,target.Arrival);
            return "Departing.";
        }
        return null;
    }
    IEnumerable<(Dock,FlightRoute)> Destinations()
    {
        foreach(var route in Port.Routes)
        {
            int area=route.Points[^1].X switch{-206692=>101,-235693=>102,_=>100};
            foreach(var other in Scene.Handlers.OfType<AirShipController>())
                if(other.Port.Area==area&&other.Port.Zone!=Port.Zone)yield return (other.Port,route);
        }
    }
}
