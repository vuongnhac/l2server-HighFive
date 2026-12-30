using HighFiveWorld;

internal static partial class WorldPortChecks
{
    static readonly Location Pier=At(-96622,261500,-3610);
    static bool Enter(Seat s,Vessel v,int x=0)=>s.Send(ClientPackets.REQUEST_GET_ON_VEHICLE,v.ObjectId,x,0,0);
    static void Script(TestWorld t,WorldScript script,string e,Npc n,Seat s){t.W.Activate();script.notifyEvent(e,n,s.World);s.Turn();}
    static void Ships()
    {
        Add("Boats","the ferry announces itself, checks tickets, carries people over and lets them off",()=>
        {
            var t=TestWorld.With();t.W.Activate();Vessels.All.OpenFerries();Same(5,Vessels.All.Boats.Count(),"ferries");
            var a=new Seat(t,"Anna",20,Pier);var b=new Seat(t,"Bert",20,Pier);Pass(t,1000,a,b);var boat=Vessels.All.Boats.First();
            Check(a.World.Visible.ContainsKey(boat),"seen");Alike([boat.ObjectId,-96622,261660,-3610,32768],Ints(Last(a,ServerPackets.VEHICLE_INFO),1),"where it lies");
            Enter(a,boat,30);Enter(b,boat);Check(a.World.Vessel==boat&&a.World.isInVehicle()&&b.Got(ServerPackets.GET_ON_VEHICLE),"aboard");Check(a.World.isInsideZone(ZoneId.PEACE)&&a.Game.Bound,"safe, and only the deck to walk on");
            Same((boat.X,boat.Y),(a.Hero.X,a.Hero.Y),"with the ship");b.Packets.Clear();a.Send(ClientPackets.REQUEST_MOVE_TO_LOCATION_IN_VEHICLE,boat.ObjectId,60,5,0,30,0,0);b.Turn();
            Alike([a.World.ObjectId,boat.ObjectId,60,5,0,30,0,0],Ints(Last(b,ServerPackets.MOVE_TO_LOCATION_IN_VEHICLE),1),"walks about");a.Send(ClientPackets.CANNOT_MOVE_ANYMORE_IN_VEHICLE,boat.ObjectId,50,5,0,1000);Same(50,a.World.Deck!.getX(),"stopped");
            a.Send(ClientPackets.REQUEST_GET_OFF_VEHICLE,boat.ObjectId,Pier.getX(),Pier.getY(),Pier.getZ());Check(a.World.Vessel==null&&a.Got(ServerPackets.GET_OFF_VEHICLE)&&!a.World.isInsideZone(ZoneId.PEACE)&&a.Hero.Y==Pier.getY(),"back on the pier");Enter(a,boat);
            Give(a,1074);a.Packets.Clear();Pass(t,181000,a,b);Check(a.Packets.Any(p=>p[0]==(byte)ServerPackets.SAY2&&Ints(p,1) is [0,11,801,979]),"arrival is called out");
            Pass(t,609000,a,b);Pass(t,3000,a,b);Check(boat.isMoving()&&a.Got(ServerPackets.VEHICLE_DEPARTURE),"under way");Check(a.World.Vessel==boat&&Has(a,1074)==0,"one ticket");Check(b.World.Vessel==null&&Said(b,SystemMessageId.YOU_DO_NOT_POSSESS_THE_CORRECT_TICKET_TO_BOARD_THE_BOAT)&&Near(b.World,-96970,258945),"no ticket, no trip");
            a.Send(ClientPackets.REQUEST_GET_OFF_VEHICLE,boat.ObjectId,a.Hero.X,a.Hero.Y,a.Hero.Z);Check(a.World.Vessel==boat,"not at sea");Pass(t,20000,a);Same((boat.X,boat.Y),(a.Hero.X,a.Hero.Y),"still along");Check(boat.X<-98000,"leaving the bay");
            Check(t.Until(()=>{a.Turn();return !boat.isMoving()&&Near(boat,-95686,150514,5);},3_000_000,1000),"at Gludin");a.Send(ClientPackets.REQUEST_GET_OFF_VEHICLE,boat.ObjectId,-95686,150700,-3600);Check(a.World.Vessel==null&&Near(a.World,-95686,150700,5),"over the sea");
        });
        Add("Boats","strangers cannot use a ship from afar and nobody falls into the sea when leaving the game",()=>
        {
            var t=TestWorld.With();t.W.Activate();Vessels.All.OpenFerries();var boat=Vessels.All.Boats.First();var a=new Seat(t,"Anna",20,Giran);var b=new Seat(t,"Bert",20,Pier);Pass(t,1000,a,b);
            Enter(a,boat);a.Send(ClientPackets.REQUEST_MOVE_TO_LOCATION_IN_VEHICLE,boat.ObjectId,1,1,1,0,0,0);a.Send(ClientPackets.REQUEST_GET_OFF_VEHICLE,boat.ObjectId,0,0,0);a.Send(ClientPackets.CANNOT_MOVE_ANYMORE_IN_VEHICLE,boat.ObjectId,0,0,0,0);
            Check(a.World.Vessel==null&&Near(a.World,Giran.getX(),Giran.getY(),5),"unmoved");Enter(b,boat);b.World.teleToLocation(Giran,0,null);b.Turn();Check(b.World.Vessel==null&&Near(b.World,Giran.getX(),Giran.getY(),5),"teleports leave the ship");
            var c=new Seat(t,"Cara",20,Pier);Pass(t,1000,c);Enter(c,boat);Give(c,1074);t.Run(800000);c.Turn();Check(boat.isMoving()&&c.World.Vessel==boat,"at sea");c.Quit();Check(boat.Passengers.Count==0&&Math.Abs(c.Hero.X+96970)<200,"on land");
        });
        Add("AirLine","the airship to Gracia docks, takes people over the warp gate and sets them down",()=>
        {
            var t=TestWorld.With(typeof(HighFiveWorld.AirShipGludioGracia));t.W.Activate();var ship=Vessels.All.Gracia!;var a=new Seat(t,"Anna",80,At(-149379,254246,-80));Pass(t,1000,a);
            var n=t.W.Objects.Values.OfType<Npc>().First(x=>x.getId()==32607);var script=Sole(t);Script(t,script,"board",n,a);Check(a.World.Vessel==null,"away");
            Check(t.Until(()=>ship.Dock==10,600_000),"at Gludio");a.Turn();a.Walk(At(-149379,253000,190));Pass(t,1000,a);a.World.SitDown();Script(t,script,"board",n,a);Check(Said(a,SystemMessageId.YOU_CANNOT_BOARD_AN_AIRSHIP_WHILE_SITTING),"stand up");a.World.StandUp();
            Script(t,script,"board",n,a);Check(a.World.isInAirShip()&&a.GotEx(ServerPackets.EX_GET_ON_AIRSHIP),"aboard");Act(a,70);Check(a.World.Vessel==null&&Near(a.World,-149379,255246),"off again");a.Walk(At(-149379,253000,190));Pass(t,1000,a);Script(t,script,"board",n,a);
            a.SendEx(ExClientPackets.MOVE_TO_LOCATION_IN_AIR_SHIP,ship.ObjectId,20,20,0,0,0,0);Check(a.World.Deck!.getX()==20&&a.GotEx(ServerPackets.EX_MOVE_TO_LOCATION_IN_AIRSHIP),"walks the deck");a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,0,1,1);
            Check(t.Until(()=>ship.Dock==0,70_000),"leaves");Act(a,70);Check(a.World.Vessel==ship,"nobody jumps");Check(t.Until(()=>{a.Turn();return ship.X<-166168;},900_000),"through the gate");Check(a.World.Vessel==ship&&Near(a.World,ship.X,ship.Y,5),"together");
            Check(t.Until(()=>{a.Turn();return a.World.Vessel==null;},900_000),"arrives");a.Turn();Check(Near(a.World,-186563,243590)&&ship.Dock==11,"Gracia");Check(t.Until(()=>ship.Dock==10,1_800_000,1000),"and back");
        });
        Add("AirShips","a clan calls its airship, steers it, burns fuel and jumps between docks",()=>
        {
            Type[] all=[typeof(HighFiveWorld.KeucereusNorthController),typeof(HighFiveWorld.KeucereusSouthController),typeof(HighFiveWorld.SoDController),typeof(HighFiveWorld.SoIController)];
            var t=TestWorld.With(all);var (a,clan)=House(t,"Anna","Sky",4);var n=t.W.Objects.Values.OfType<Npc>().First(x=>x.getId()==32606);var north=t.Script<HighFiveWorld.KeucereusNorthController>();var ground=At(-183900,239384,1320);a.Walk(ground);Pass(t,1000,a);
            void Do(string e){a.Packets.Clear();Script(t,north,e,n,a);}
            Do("register");Check(Said(a,SystemMessageId.IN_ORDER_TO_ACQUIRE_AN_AIRSHIP_THE_CLAN_S_LEVEL_MUST_BE_LEVEL_5_OR_HIGHER),"level");clan.Level=5;Do("register");Check(!clan.AirshipLicensed,"no licence paper");Do("summon");Check(Said(a,SystemMessageId.AN_AIRSHIP_CANNOT_BE_SUMMONED_BECAUSE_EITHER_YOU_HAVE_NOT_REGISTERED_YOUR_AIRSHIP_LICENSE_OR_THE_AIRSHIP_HAS_NOT_YET_BEEN_SUMMONED),"unlicensed");
            Give(a,13559);Do("register");Check(clan is{AirshipLicensed:true,AirshipFuel:600}&&Has(a,13559)==0,"registered");Do("summon");Check(Said(a,SystemMessageId.AN_AIRSHIP_CANNOT_BE_SUMMONED_BECAUSE_YOU_DON_T_HAVE_ENOUGH_S1),"costs stones");
            Give(a,13277,8);Do("summon");Same(3L,a.World.P.Bag.GetValueOrDefault(13277),"five stones");var ship=Vessels.All.Of(clan)!;Check(ship.isMoving(),"on its way");
            Check(t.Until(()=>ship.Dock==50602&&!ship.isMoving(),60000),"docked");Same(ship,north.Docked,"known to the dock");Do("board");Check(a.World.Vessel==ship,"aboard");Act(a,67);Check(Said(a,SystemMessageId.YOU_CANNOT_CONTROL_BECAUSE_YOU_ARE_TOO_FAR),"walk to the helm");
            a.SendEx(ExClientPackets.MOVE_TO_LOCATION_IN_AIR_SHIP,ship.ObjectId,0x16e,0,0x6b,0,0,0);Act(a,67);Check(ship.IsCaptain(a.World),"captain");var info=Ints(LastEx(a,ServerPackets.EX_AIRSHIP_INFO),0);Same(a.World.ObjectId,info[5],"named");Same((ship.Fuel,600),(info[^2],info[^1]),"fuel shown");
            Act(a,69);var list=Ints(LastEx(a,ServerPackets.EX_AIRSHIP_TELEPORT_LIST),0);Alike([100,3,-1,0,-186373,234000,2500,0,50,-206692,220997,3000,1,100,-235693,248843,5100],list,"destinations");
            a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,0,-184000,239000);Check(!ship.isMoving(),"not steered in the dock");int fuel=ship.Fuel;a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,4,0);Check(ship.isMoving()&&ship.Fuel==fuel-50,"paid");
            Check(t.Until(()=>{a.Turn();return ship.X<-200000;},120000),"jumped");a.Turn();Check(Near(a.World,ship.X,ship.Y,5)&&a.World.Vessel==ship&&ship.Dock==0&&north.Docked==null,"with its captain");Pass(t,1000,a);
            int z=ship.Z;a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,3,0);Pass(t,2000,a);Same(z-300,ship.Z,"sinks");a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,2,0);Pass(t,2000,a);Same(z,ship.Z,"climbs");
            a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,0,ship.X-5000,ship.Y);Pass(t,5000,a);Check(ship.isMoving()&&a.Hero.X==ship.X,"under way");a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,1,0);Check(!ship.isMoving()&&a.GotEx(ServerPackets.EX_STOP_MOVE_AIRSHIP),"stops");a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,0,-100000,240000);Check(!ship.isMoving(),"stays over Gracia");
            ship.Fuel=5;double full=ship.getMoveSpeed();t.Run(61000);Same(0,ship.Fuel,"burnt");Same(full*.05,ship.getMoveSpeed(),"crawls");a.Turn();Check(Said(a,SystemMessageId.THE_AIRSHIP_S_FUEL_EP_HAS_RUN_OUT_THE_AIRSHIP_S_SPEED_WILL_BE_GREATLY_DECREASED_IN_THIS_CONDITION),"warned");
            Act(a,68);Check(!ship.IsCaptain(a.World),"helm free");a.World.setCurrentMp(500);a.Send(ClientPackets.USE_ITEM,Pack(a).Any(13277)!.Oid,0);Pass(t,6000,a);Check(ship.Fuel>0&&a.World.P.Bag.GetValueOrDefault(13277)==2,"refuelled "+ship.Fuel);
            a.Quit();t.Run(80000);Check(!ship.Present&&Vessels.All.Of(clan)==null&&clan.AirshipFuel==ship.Fuel,"an empty ship goes home");
        });
        Add("AirShips","an empty airship leaves its dock after five minutes and passengers land at the next one",()=>
        {
            Type[] all=[typeof(HighFiveWorld.KeucereusNorthController),typeof(HighFiveWorld.KeucereusSouthController)];
            var t=TestWorld.With(all);var (a,clan)=House(t,"Anna","Sky",5);var n=t.W.Objects.Values.OfType<Npc>().First(x=>x.getId()==32517);var south=t.Script<HighFiveWorld.KeucereusSouthController>();a.Walk(At(-186148,246296,1360));Pass(t,1000,a);
            clan.AirshipLicensed=true;clan.AirshipFuel=600;Give(a,13277,20);Script(t,south,"summon",n,a);Check(t.Until(()=>south.Docked!=null,60000),"docked");var ship=south.Docked!;a.Packets.Clear();Script(t,south,"summon",n,a);Check(Said(a,SystemMessageId.THE_CLAN_OWNED_AIRSHIP_ALREADY_EXISTS),"one is enough");
            t.Run(290000);Check(!ship.isMoving(),"waits");t.Run(20000);Check(south.Docked==null||ship.isMoving(),"departs");Check(t.Until(()=>!ship.Present,200000),"gone");Script(t,south,"summon",n,a);Check(t.Until(()=>south.Docked!=null&&!south.Docked.isMoving(),60000),"again");ship=south.Docked!;
            Script(t,south,"board",n,a);ship.Dock=50603;a.World.Deck=At(0x16e,0,0x6b);Act(a,67);a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,4,-1);Check(t.Until(()=>{a.Turn();return ship.Dock==0&&!ship.isMoving();},120000),"out");
            a.Packets.Clear();a.SendEx(ExClientPackets.MOVE_TO_LOCATION_AIR_SHIP,0,-183218,239494);Check(t.Until(()=>{a.Turn();return !ship.Present;},200000),"landed");a.Turn();Check(a.World.Vessel==null&&Near(a.World,-183900,239384)&&a.GotEx(ServerPackets.EX_START_SCENE_PLAYER),"set down with a film");
        });
    }
}
