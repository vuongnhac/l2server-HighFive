using HighFiveQuests;
internal static class FlightChecks
{
    static void Check(bool result,string message){if(!result)throw new InvalidDataException(message);}
    internal static void Run()
    {
        var scene=new ScriptScene();
        var ports=NpcScript.Dialogs.OfType<AirShipController>().Select(t=>(AirShipController)Activator.CreateInstance(t.GetType(),true)!).ToArray();
        scene.Handlers=ports;foreach(var c in ports)c.Scene=scene;
        Check(ports.Length==4&&ports.Sum(x=>x.Port.Routes.Length)==10,"Gracia routes");
        var north=ports.Single(c=>c.Port.Zone==50602);
        var player=new Player(new Progress{ClanId=11},0,9){Guild=new Clan{Id=11,Founder=9,Level=5}};
        var npc=scene.Spawn(north.Port.NpcId,north.Port.Exit,false,0);
        player.P.Grant(13559,2);player.P.Grant(13277,9);
        string? Act(string evt)=>north.onEvent(evt,npc,player);
        Act("register");Act("register");Act("summon");Act("summon");
        Check(player.P.Bag[13559]==1&&player.P.Bag[13277]==4,"airship charges");
        var flight=scene.Estates.Flights[50602];
        Act("board");Check(!scene.Estates.Aboard(player),"arrival delay");
        scene.Now=flight.Arrive;player.Fighting=true;Act("board");
        Check(!scene.Estates.Aboard(player),"combat boarding");
        player.Fighting=false;Check(Act("board")!.Contains("depart 50600"),"flight menu");
        Act("depart 50600");Check(!flight.Travelling,"fuel requirement");
        scene.Estates.Refuel(player,13277);scene.Estates.Refuel(player,13277);
        Act("depart 50600");Check(flight.Travelling&&player.Guild.AirshipFuel==0,"departure");
        scene.Estates.TickFlights(flight.Arrive);
        Check(!player.Guild.AirshipActive&&player.Destination==flight.Port.Exit&&!scene.Estates.Aboard(player),"landing");
        var shuttle=new AirShipGludioGracia{Scene=scene};
        scene.Now=AirShipGludioGracia.FirstDock;
        var ship=scene.Spawn(32609,AirShipGludioGracia.Stops[0].Dock,false,0);
        Check(shuttle.onEvent("board",ship,player)=="Boarded.","scheduled ferry");
        scene.Estates.TickFlights(scene.Estates.Shuttle[player].Due);
        Check(player.Destination==AirShipGludioGracia.Stops[1].Exit,"scheduled landing");
        Console.WriteLine("PASS four Gracia docks, 10 routes, license, fuel, flight, public ferry and landing");
    }
}
