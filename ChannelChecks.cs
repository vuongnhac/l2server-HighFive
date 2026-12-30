using HighFiveQuests;
using static Wire;
internal static class ChannelChecks
{
    static void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);}
    public static void Run()
    {
        var lobby=new PartyLobby();
        var all=Enumerable.Range(1,4).Select(i=>new Player(new Progress(),0,i){Name="Member"+i}).ToArray();
        foreach(var p in all)
        {
            lobby.Register(p);
            p.P.Stages[10290]=1;
            p.P.Grant(15522,1);
        }
        for(int i=0;i<4;i+=2)
        {
            var party=new Party(all[i],0);
            party.Members.Add(all[i+1]);
            all[i].Group=all[i+1].Group=party;
        }
        void Send(int index,ExClientPackets op,object field,long now=100)
        {
            using var reader=new BinaryReader(new MemoryStream(Packet(0,field)[1..]));
            lobby.ChannelRequest(all[index],op,reader,now);
        }
        const ExClientPackets invite=ExClientPackets.REQUEST_EX_ASK_JOIN_MPCC,accept=ExClientPackets.REQUEST_EX_ACCEPT_JOIN_MPCC;
        Send(1,invite,all[2].Name);Send(2,accept,1);
        Check(!all[0].Group!.isInCommandChannel(),"leader required");
        Send(0,invite,all[2].Name);Send(2,accept,1,30100);
        Check(!all[0].Group!.isInCommandChannel(),"expired invitation");
        Send(0,invite,all[2].Name);Send(2,accept,1);
        Check(all[0].Group!.Channel?.Teams.Count==2,"two parties");
        all[3].P.InstanceId=2;
        all[1].Position=new(8001,0,0);
        var antharas=Quest.All.Single(q=>q.Id==10290);
        for(int i=0;i<2;i++)antharas.onKill(new(29068),all[0],false);
        for(int i=0;i<4;i++)
        {
            Check(all[i].P.Stages[10290]==(i%2==0?2:1),"member eligibility");
            Check(all[i].P.Bag.GetValueOrDefault(15523)==(i%2==0?1:0),"single necklace");
        }
        Send(0,ExClientPackets.REQUEST_EX_OUST_FROM_MPCC,all[2].Name);
        Check(all.All(p=>!p.Group!.isInCommandChannel()),"channel removal");
        var hunter=new Player(new Progress(),0);
        hunter.P.Stages[254]=1;
        var raid=Quest.All.Single(q=>q.Id==254);
        for(int id=25718;id<=25724;id++)
            for(int i=0;i<2;i++)raid.onKill(new(id),hunter,false);
        Check(hunter.P.Stages[254]==2&&hunter.P.Bag[17249]==7,"distinct raid bosses");
        Console.WriteLine("PASS channel invitations, timeout, Q10290 range and instance, removal, Q254 unique raid kills");
        var trainee=new Player(new Progress{Xp=Realm.Data.ExpForLevel(5),Sp=49},0);
        var coach=new PowerStrikeTrainer();
        coach.onEvent("learn",new(30010),trainee);
        Check(!trainee.P.PowerStrike,"Power Strike fee");
        trainee.P.Sp=100;
        coach.onEvent("learn",new(30010),trainee);
        coach.onEvent("learn",new(30010),trainee);
        Check(trainee.P.Sp==50&&trainee.P.PowerStrike,"Power Strike purchase");
        Check(ZoneMap.CastleAt(new(-17000,110000,0))==1&&ZoneMap.CastleAt(new(-17000,110000,15000))==0,"castle limit");
        Check(ZoneMap.Contains(ZoneId.PVP,new(12400,183500,-1000)),"arena polygon");
        var scene=new ScriptScene();
        var commander=scene.Spawn(22694,new(0,0,0),false,0);
        var command=(RagnaOrcCommander)Activator.CreateInstance(typeof(RagnaOrcCommander),true)!;
        command.Scene=scene;
        command.onSpawn(commander);
        Check(commander.getSummonedNpcCount()>0&&scene.Units.Values.Where(n=>n!=commander).All(n=>n.Body!.Home.Leader==commander.getObjectId()),"minion ownership");
        commander.RemoveMinions();
        Check(commander.getSummonedNpcCount()==0,"minion cleanup");
        Check(GameClock.Night(new(2025,1,1,4,59,59))&&!GameClock.Night(new(2025,1,1,5,0,0)),"night transition");
        Console.WriteLine("PASS Power Strike price, castle height, arena, commander escorts, day/night");
        var visitor=new Player(new Progress(),0){Position=new(-16300,-36900,-10725)};
        var pagan=(PaganTeleporters)Activator.CreateInstance(typeof(PaganTeleporters),true)!;
        var door=pagan.Scene.getDoor(19160001)!;
        Check(pagan.onTalk(new(32034),visitor)=="noItem.htm"&&!door.Open,"door access denied");
        visitor.P.Grant(8064,2);
        pagan.onTalk(new(32034),visitor);
        Check(door.Open&&pagan.Scene.Out.Count==2,"door packets");
        var watch=new ZoneWatcher();
        var gates=new[]{Quest.All.Single(q=>q.Id==636)};
        Check(watch.Visit(gates,visitor)&&!watch.Visit(gates,visitor)&&visitor.P.Bag[8065]==1,"one mark per entry");
        visitor.Position=new(0,0,0);
        watch.Visit(gates,visitor);
        visitor.Position=new(-16300,-36900,-10725);
        Check(watch.Visit(gates,visitor)&&visitor.P.Bag[8065]==2,"second entry");
        pagan.Scene.TickDoors(pagan.Scene.Now+9999);
        Check(door.Open,"door remains open");
        pagan.Scene.TickDoors(pagan.Scene.Now+10000);
        Check(!door.Open,"door closes");
        Console.WriteLine("PASS Pagan Temple permission, timed door, Q636 entry and re-entry");
    }
}
