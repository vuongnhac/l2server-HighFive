using HighFiveWorld;
using M=SystemMessageId;

/// <summary>The rift between the worlds.</summary>
internal static partial class WorldPortChecks
{
    const int FRAGMENT=7079;
    static readonly HighFiveWorld.Location RiftHall=new(-114790,-180576,-6752);
    static bool Within(Seat s,RiftRoom r)=>s.World.calculateDistance2D(r.Entrance)<50;
    static void Rifts()
    {
        Add("Rift","the guardian lets in a party that waits in the hall and pays, nobody else",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,RiftHall,"Anna","Bert","Cleo");var (a,b,c)=(all[0],all[1],all[2]);var g=Put(t,31488,RiftHall,60);var room=(int n)=>Rift.Of(n);
            foreach(int area in new[]{1,2,3,4,5,6})Same(9,room(area).Length,"rooms of area "+area);Same(6,Rift.Of(1).Concat(Rift.Of(2)).Concat(Rift.Of(3)).Concat(Rift.Of(4)).Concat(Rift.Of(5)).Concat(Rift.Of(6)).Count(r=>r.Boss),"one of a leader in each");
            string Enter(Seat s)=>Priest(t,s,g,"EnterRift 1");
            Check(Visit(t,a,g).Contains("EnterRift 1"),"offered");Check(Enter(a).Length>30,"alone");Same(null,Rift.Journey(a.World),"not alone");Band(0,all);Enter(b);Same(null,Rift.Journey(a.World),"the leader asks");
            Check(Enter(a).Contains("18"),"price");foreach(var s in all)Give(s,FRAGMENT,20);c.Walk(At(-112000,-181500,-6752));Enter(a);Same(null,Rift.Journey(a.World),"all must wait in the hall");
            c.Walk(RiftHall);t.W.Activate();Enter(a);var way=Rift.Journey(a.World)!;Check(way!=null&&way.Room is {Area:1,Taken:true},"off they go");Pass(t,500,all);foreach(var s in all){Same(2L,Has(s,FRAGMENT),"paid");Check(Within(s,way!.Room),"in the room");Check(s.World.getQuestState("Q00635_IntoTheDimensionalRift")!.isStarted(),"quest");}
        });
        Add("Rift","monsters come after a while; the rooms change by the clock and by the chance card until the journey ends",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,RiftHall,"Anna","Bert","Cleo");var a=all[0];var g=Put(t,31488,RiftHall,60);Band(0,all);foreach(var s in all){s.World.setInvul(true);Give(s,FRAGMENT,21);}
            Priest(t,a,g,"EnterRift 2");var way=Rift.Journey(a.World)!;Pass(t,5000,all);var room=way.Room;Same(0,room.Foes.Count(),"quiet");Pass(t,6000,all);var foes=room.Foes.ToArray();Check(foes.Length>0&&foes.All(n=>n.T.Kind is "RiftInvader" or "Chest" or "Monster"or"RaidBoss"&&n.isMonster()),"monsters");
            foreach(var n in foes)Check(room.Holds(n),"in the room "+n);
            var seen=new HashSet<int>{room.Number};var guard=Put(t,31865,a.World,40);Check(Visit(t,a,guard).Contains("ChangeRiftRoom"),"card");Priest(t,all[1],guard,"ChangeRiftRoom");Same(room,way.Room,"the leader has it");
            Priest(t,a,guard,"ChangeRiftRoom");Check(seen.Add(way.Room.Number),"another");Check(!room.Taken&&!foes.Any(n=>n.Present),"left behind empty");Pass(t,500,all);foreach(var s in all)Check(Within(s,way.Room),"all of them");
            for(int i=0;i<2;i++){var here=way.Room;for(int m=0;m<17&&way.Room==here;m++){Pass(t,60000,all);foreach(var s in all)Fit(s);}Check(seen.Add(way.Room.Number),"by the clock");}
            Same(4,way.Jumps,"four rooms");t.W.Activate();Check(Priest(t,a,guard,"ChangeRiftRoom").Length>30&&way.Jumps==4,"no more cards");
            for(int m=0;m<17&&Rift.Journey(a.World)!=null;m++)Pass(t,60000,all);Same(null,Rift.Journey(a.World),"over");Pass(t,500,all);foreach(var s in all){Check(s.World.calculateDistance2D(RiftHall)<50,"back in the hall");Check(s.World.getQuestState("Q00635_IntoTheDimensionalRift")?.isStarted()!=true,"quest over");}
            Same(0,Rift.Of(2).Count(r=>r.Taken),"all free");
        });
        Add("Rift","leaving the game ends it for all, nobody joins, and cheats are shown out",()=>
        {
            var t=TestWorld.With();var all=Crowd(t,40,RiftHall,"Anna","Bert","Cleo");var a=all[0];var g=Put(t,31488,RiftHall,60);Band(0,all);foreach(var s in all)Give(s,FRAGMENT,18);Priest(t,a,g,"EnterRift 1");Pass(t,500,all);var room=Rift.Journey(a.World)!.Room;
            var lobby=new HighFiveQuests.PartyLobby();foreach(var s in all)lobby.Register(s.World.Q);bool Asks(Seat s,ClientPackets op,string name=""){using var r=new BinaryReader(new MemoryStream(System.Text.Encoding.Unicode.GetBytes(name+"\0")));return lobby.Handle(s.World.Q,op,r,GameWorld.Now);}
            t.W.Activate();Asks(all[1],ClientPackets.REQUEST_WITH_DRAWAL_PARTY);Asks(a,ClientPackets.REQUEST_OUST_PARTY_MEMBER,"Bert");Same(3,a.World.Q.Group!.Members.Count,"nobody goes");
            a.World.getParty()!.Inner.Leave(all[2].World.Q);Pass(t,500,all);Same(null,a.World.Q.Group!.Rift,"broken off");Check(!room.Taken,"free");foreach(var s in all)Check(s.World.calculateDistance2D(RiftHall)<50,"in the hall "+s.World.getName());
            var known=a.Hero with{X=room.Entrance.getX(),Y=room.Entrance.getY(),Z=room.Entrance.getZ()};a.Quit();a=new Seat(t,"Anna",40,Steppe,known:known);Pass(t,500,a);Check(a.World.calculateDistance2D(RiftHall)<50,"whoever comes back stands before the rift");
            t.W.Activate();Check(Priest(t,a,g,"ExitRift").Length>20&&!a.World.Kicked,"cheater");Pass(t,6000,a);Check(a.World.Kicked,"shown out");
        });
    }
}
