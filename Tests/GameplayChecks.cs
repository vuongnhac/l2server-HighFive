using HighFiveQuests;
using static Wire;

internal static class GameplayChecks
{
    static void Check(bool condition,string name)
    {
        if(!condition)throw new InvalidDataException(name);
    }
    public static async Task Run()
    {
        var rng=new Random(42);
        Check(Zone.Types[22694].Pack(rng).Count()==2,"commander minion count");
        Check(Zone.Types[21652].Pack(rng).Count()==0&&Zone.Types[21652].DeathRate==30,"death summon rules");
        Check(Zone.Types[18342].Aggro==0,"non aggressive gremlins");
        var alternatives=Enumerable.Range(0,80).Select(_=>Zone.Types[22693].Pack(rng).Single().Id).ToHashSet();
        Check(alternatives.SetEquals([22695,22692]),"orc hero minion variations");
        Check(Zone.Skipped==0,"missing active spawns");
        Console.WriteLine("PASS spawn quotas, randomized escorts, death triggers and neutral NPCs");
        int starts=0;
        Check(AiRules.Morph.Count==37&&AiRules.Angel.Count==5,"AI tables");
        Check(Adventure.MorphId(21258,99,99)==21259&&Adventure.MorphId(21261,60,29)==21262&&Adventure.MorphId(21261,50,0)==0&&Adventure.MorphId(21261,60,30)==0,"morph thresholds");
        Check(Zone.MinionCount>0&&Zone.GroupCount>0,"groups");
        Console.WriteLine($"PASS {AiRules.Morph.Count} morph rules, {AiRules.Angel.Count} angel forms, {AiRules.Rage.Count} berserkers");
        foreach(var q in Quest.All.Concat(NpcScript.Dialogs))
        foreach(int id in q.Starts)
        foreach(int job in Realm.Jobs.Keys)
        foreach(long xp in new[]{0L,Realm.Data.ExpForLevel(80)})
        {
            var p=new Player(new Progress{Xp=xp},job);
            try {q.onTalk(new(id),p);starts++;}
            catch(Exception error){throw new InvalidDataException(q.Name+" NPC "+id,error);}
        }
        Console.WriteLine($"PASS {Quest.All.Length} quests + {NpcScript.Dialogs.Length} NPC scripts loaded, {starts} start NPC calls across 11 classes");
        SagaChecks.Run();
        RegionChecks.Run();
        GuildChecks.Run();
        ChannelChecks.Run();
        RouteChecks.Run();
        BehaviorChecks.Run();
        EscortChecks.Run();
        TroopChecks.Run();
        EncounterTimerChecks.Run();
        BufferChecks.Run();
        CastleChecks.Run();
        FlightChecks.Run();
        QuestArenaChecks.Run();
        DungeonChecks.Run();
        FieldChecks.Run();
        BossChecks.Run();
        ConversionChecks.Run();
        SignChecks.Run();
        var groupLeader=new Player(new Progress(),0,77);
        var friend=new Player(new Progress(),0,78);
        var party=new Party(groupLeader,0);
        party.Members.Add(friend);
        friend.Group=groupLeader.Group=party;
        var quest3=Quest.All.Single(q=>q.Id==3);
        quest3.getQuestState(groupLeader,true)!.startQuest();
        quest3.getQuestState(friend,true)!.startQuest();
        groupLeader.P.Grant(1081,1);
        friend.Position=new(1501,0,0);
        quest3.onKill(new(20031),groupLeader,false);
        Check(friend.P.Bag.Count==0,"distant party member");
        friend.Position=new(1499,0,0);
        friend.P.InstanceId=12;
        quest3.onKill(new(20031),groupLeader,false);
        Check(friend.P.Bag.Count==0,"different instance");
        friend.P.InstanceId=0;
        quest3.onKill(new(20031),groupLeader,false);
        quest3.onKill(new(20031),groupLeader,false);
        Check(friend.P.Bag[1081]==1&&groupLeader.P.Bag[1081]==1,"nearby party member without item");
        Console.WriteLine("PASS Q3 party item eligibility, distance, instance and duplicate protection");
        int probes=0;
        foreach(var script in Quest.All)
        foreach(var monster in script.Kills)
        foreach(int stage in new[]{1,2,3})
        {
            var probe=new Player(new Progress{Xp=Realm.Data.ExpForLevel(80)},0);
            probe.P.Stages[script.Id]=stage;
            try{script.onKill(new(monster),probe,false);probes++;}
            catch(Exception e){throw new InvalidDataException($"{script.Name} kill {monster} stage {stage}",e);}
        }
        Console.WriteLine($"PASS {probes} kill callback smoke tests at synthetic stages 1-3");
        var dwarf=new Player(new Progress{Xp=Realm.Data.ExpForLevel(19)},53);
        var smith=NpcScript.Dialogs.Single(s=>s.Name=="DwarfBlacksmithChange1");
        void Promote()=>smith.onEvent("56",new(30499),dwarf);
        dwarf.P.Grant(1635,1);
        Promote();
        Check(dwarf.getClassId()==53&&dwarf.P.Bag[1635]==1,"level 19");
        dwarf.P.Xp=Realm.Data.ExpForLevel(20);
        dwarf.P.Bag.Clear();Promote();
        Check(dwarf.getClassId()==53&&dwarf.P.Bag.Count==0,"missing certificate");
        dwarf.P.Grant(1635,1);Promote();Promote();
        Check(dwarf.getClassId()==56&&dwarf.P.Bag.Count==1&&dwarf.P.Bag[8869]==15,"Artisan once");
        var loaded=System.Text.Json.JsonSerializer.Deserialize<Progress>(System.Text.Json.JsonSerializer.Serialize(dwarf.P))!;
        Check(new Player(loaded,53).classTier()==1&&loaded.Profession==56,"saved profession");
        var gate=NpcScript.Dialogs.Single(s=>s.Name=="TeleportWithCharm");
        gate.onTalk(new(30540),dwarf);
        Check(dwarf.Destination==null,"token missing");
        dwarf.P.Grant(1659,2);gate.onTalk(new(30540),dwarf);
        Check(dwarf.Destination==new Location(-80826,149775,-3043)&&dwarf.P.Bag[1659]==1,"token consumed");
        dwarf.Destination=null;
        var deltuva=NpcScript.Dialogs.Single(s=>s.Name=="Deltuva");
        deltuva.onEvent("teleport",new(32313),dwarf);
        Check(dwarf.Destination==null,"quest locked");
        dwarf.P.Stages[132]=-1;
        deltuva.onEvent("teleport",new(32313),dwarf);
        Check(dwarf.Destination==new Location(17934,283189,-9701),"quest unlocked");
        Check(QuestState.NextReset(new(2026,12,31,7,0,0))==new DateTime(2027,1,1,6,30,0),"daily rollover");
        Console.WriteLine("PASS Artisan gates, single payout, JSON reload, gatekeeper token, Deltuva Q132 and daily rollover");
        var tutorial=Quest.All.Single(q=>q.Id==255);
        var student=new Player(new(),0);
        tutorial.onTalk(new(30009),student);
        tutorial.onKill(new(18342),student,false);
        tutorial.onKill(new(18342),student,false);
        Check(student.P.Bag[6353]==1,"unique gem");
        tutorial.onTalk(new(30009),student);
        Check(student.P.Bag[1067]==1&&student.P.Bag[5789]==200,"first handoff");
        tutorial.onTalk(new(30008),student);tutorial.onTalk(new(30008),student);
        Check(student.P.Bag[5789]==400&&student.P.Stages[255]==-1,"Roien reward once");
        var orc=Quest.All.Single(q=>q.Id==260);
        var elf=new Player(new Progress{Xp=Realm.Data.ExpForLevel(6)},18);
        orc.onTalk(new(30221),elf);orc.onEvent("30221-04.htm",new(30221),elf);
        elf.P.Grant(1114,6);elf.P.Grant(1115,4);
        orc.onTalk(new(30221),elf);
        Check(elf.P.Bag[57]==1192&&elf.P.Bag[5789]==6000&&!elf.P.Bag.ContainsKey(1114),"orc hunt payout");
        elf.P.Grant(1114,1);orc.onTalk(new(30221),elf);
        Check(elf.P.Bag[57]==1204&&elf.P.Bag[5789]==6000,"orc hunt one-time bonus");
        Console.WriteLine("PASS tutorial gemstone, recommendation, 400 shots, Orc Hunting payout and bonus");
        var hunt=Quest.All.Single(q=>q.Id==258);
        var lector=new Npc(30001);
        var player=new Player(new(),0);
        hunt.onTalk(lector,player);hunt.onEvent("30001-03.html",lector,player);
        Check(player.P.Stages[258]==0,"level requirement");
        player.P.Xp=363;hunt.onEvent("30001-03.html",lector,player);
        for(int i=0;i<39;i++)hunt.onKill(new(20120),player,false);
        Check(player.P.Stages[258]==1&&player.P.Bag[702]==39,"pelt count");
        hunt.onKill(new(20442),player,false);
        Check(player.P.Stages[258]==2,"40 pelts");
        hunt.onTalk(lector,player);
        Check(player.P.Stages[258]==0&&!player.P.Bag.ContainsKey(702)&&player.P.Bag.Count==1,"repeatable");
        Check(new[]{390,29,22,1119,426}.Contains(player.P.Bag.Single().Key),"reward");
        hunt.onTalk(lector,player);
        Check(player.P.Bag.Count==1,"no duplicate reward");
        Console.WriteLine("PASS Q00258 Bring Wolf Pelts: level gate, 39/40, 40/40, turn-in and repeat");
        Hero h=new(1,"Hero0",0,0,0,0,0,-71338,258271,-3104);
        List<byte[]> packets=[];
        var a=new Adventure(h,b=>{packets.Add(b);return Task.CompletedTask;},()=>{});
        await a.Refresh(h);
        var mob=Zone.Near(h).First(m=>m.Type.Id==18342);
        long now=Environment.TickCount64;
        h=h with {X=mob.X+40,Y=mob.Y,Z=mob.Z};
        async Task Act(int id,ClientPackets op=ClientPackets.ATTACK)
        {
            using var reader=new BinaryReader(new MemoryStream(BitConverter.GetBytes(id)));
            await a.Handle(h,op,reader,now);
        }
        await Act(mob.Id);
        if(!packets.Any(b=>b[0]==0))
        {
            a.Stop();
            h=h with {X=h.X+220};
            await a.Tick(h,now+=1000);
            Check(packets.Any(b=>b[0]==47),"NPC pursuit");
            h=h with {X=mob.X+40};
            await Act(mob.Id);
            // Constitution counts for monsters as well, so the gremlin takes a few more blows than its bare hit points suggest.
            for(int n=0;n<12&&!packets.Any(b=>b[0]==0);n++)await a.Tick(h,now+=2000);
        }
        Check(packets.Any(b=>b[0]==0)&&h.Progress.Xp==29,"kill reward");
        packets.Clear();
        await a.Tick(h,now+14000);
        Check(!packets.Any(b=>b[0]==12),"no early spawn");
        await a.Tick(h,now+16000);
        Check(packets.Any(b=>b[0]==12&&BitConverter.ToInt32(b,1)==mob.Id),"respawn");
        Console.WriteLine("PASS Gremlin combat, XP award and 15s respawn with simulated clock");
    }
}
