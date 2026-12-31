using HighFiveQuests;
internal static class SagaChecks
{
    public static void Run()
    {
        static void Assert(bool ok,string what){if(!ok)throw new InvalidDataException(what);}
        int count=0;
        foreach(var prototype in Quest.All.OfType<AbstractSagaQuest>())
        {
            var q=(AbstractSagaQuest)Activator.CreateInstance(prototype.GetType(),true)!;
            var npc=new Npc(q.Starts.Single());
            var player=new Player(new Progress{Profession=q.Previous,Xp=Realm.Data.ExpForLevel(76)},0,1234);
            string tag=q.Name;
            Assert(q.onTalk(npc,player)=="0-01.htm",tag+" first talk");
            q.onEvent("accept",npc,player);
            var state=q.getQuestState(player,false)!;
            Assert(state.isCond(1),tag+" accept");
            state.setCond(8);
            q.onEvent("7-1",npc,player);
            var unit=q.Scene.Units.Values.Single();
            Assert(unit.Owner==player&&prototype.Scene.Units.Count==0,tag+" ownership");
            Assert(!q.Scene.Run(499)&&q.Scene.Run(500)&&q.Scene.Out.Count==1,tag+" speech");
            Assert(q.Scene.Run(300000)&&unit.Removed&&state.getInt("spawned")==0,tag+" timeout");
            q.Scene.Forget(unit.getObjectId());
            q.onEvent("7-1",npc,player);
            unit=q.Scene.Units.Values.Single();
            q.onKill(unit,player,false);
            Assert(state.isCond(9)&&unit.Removed,tag+" kill");
            Assert(!q.Scene.Run(600000),tag+" cancelled");
            var stranger=new Player(new Progress(),0,9000);
            stranger.Group=new Party(stranger,0);stranger.Group.Members.Add(player);
            player.Group=stranger.Group;
            state.setCond(15);
            player.Position=new(1501,0,0);
            q.onKill(new Npc(21646),stranger,false);
            Assert(player.P.Bag.GetValueOrDefault(q.Mark)==0,tag+" distant");
            player.Position=new(1500,0,0);
            q.onKill(new Npc(21646),stranger,false);
            Assert(player.P.Bag.GetValueOrDefault(q.Mark) is >=1 and <=4,tag+" party credit");
            player.P.Grant(q.Mark,700);
            q.onKill(new Npc(21646),stranger,false);
            var archon=q.Scene.Units.Values.Single(n=>!n.Removed);
            Assert(q.SkillSeen.Contains(archon.Id)&&archon.Owner==player,tag+" party Archon");
            q.onSkillSee(archon,player,new(1,1),[archon],false);
            Assert(!archon.Removed,tag+" owner");
            q.onSkillSee(archon,stranger,new(1,1),[player],false);
            Assert(archon.Removed&&state.getInt("spawned")==0,tag+" external skill");
            player.Group=null;
            state.setCond(19);
            q.onEvent("0-2",npc,player);
            Assert(state.isCompleted()&&player.getClassId()==q.NextJob&&player.getAdena()==5000000,tag+" promotion");
            q.onEvent("0-2",npc,player);
            Assert(player.getAdena()==5000000,tag+" duplicate");
            count++;
        }
        Assert(count==34,"saga count");
        Console.WriteLine("PASS all 34 Saga party ranges, ownership and skill interference");
        var ghost=NpcScript.Dialogs.Single(x=>x.Name=="TurkaCommanderGhost");
        var n=ghost.Scene.Spawn(22707,new(0,0,0),false,0);
        ghost.onSpawn(n);
        Assert(ghost.Scene.Out.Count==1&&!ghost.Scene.Run(4999)&&ghost.Scene.Run(5000)&&ghost.Scene.Out.Count==2,"Turka");
        ghost.onKill(n,new Player(new(),0),false);
        Assert(ghost.Scene.Out.Count==3,"Turka death");
        Console.WriteLine($"PASS {count} Saga scripts at selected stages, timers, ownership, promotion, duplicate rewards and Turka shouts");
    }
}
