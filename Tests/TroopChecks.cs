using HighFiveQuests;
internal static class TroopChecks
{
    static void Check(bool ok,string reason){if(!ok)throw new InvalidDataException(reason);}
    static Player Member(int id)
    {
        var actor=new Player(new Progress{Xp=Realm.Data.ExpForLevel(78)},0,id);
        actor.Session=new ScriptScene{Viewer=actor};
        return actor;
    }
    public static void Run()
    {
        var edric=new Npc(32527);
        foreach(var floor in new SealedFloor[]{new RankuFloor(),new DemonPrinceFloor()})
        {
            var a=Member(3);var b=Member(4);floor.Scene=a.Session!;var gate=new Npc(floor.gate);
            Check(floor.onTalk(gate,a)=="gk-noparty.htm","floor solo");
            a.Group=b.Group=new Party(a,0);a.Group.Members.Add(b);a.P.Grant(floor.seal,1);
            floor.onTalk(gate,a);Check(a.World==null&&a.P.Bag[floor.seal]==1,"seal preflight");
            b.P.Grant(floor.seal,1);floor.onTalk(gate,a);
            Check(a.World!=null&&a.World==b.World&&a.P.Bag.GetValueOrDefault(floor.seal)==0,"floor join");
            var world=a.World!;var boss=world.getNpcs().Single(n=>n.Id==floor.boss);
            floor.onKill(boss,a,false);floor.onKill(boss,a,false);
            var portal=world.getNpcs().Single(n=>n.Id==floor.cube);floor.onTalk(portal,a);
            Check(a.World==null&&b.World==world&&b.P.InstanceLocks.ContainsKey(floor.template),"floor exit and lock");
            b.Session!.Now+=300000;Check(world.Tick()&&b.World==null,"floor timeout");
        }
        Console.WriteLine("PASS Demon Prince and Ranku party gates, seal costs, cooldown, portal and timeout");
        {
            var p=Member(3);
            var s=p.Session!;
            s.Visible=()=>s.Units.Values.Select(n=>n.Body!);
            NpcScript Script(string name)
            {
                var ai=(NpcScript)Activator.CreateInstance(NpcScript.Dialogs.Single(a=>a.Name==name).GetType(),true)!;
                ai.Scene=s;
                return ai;
            }
            var ai=Script("DrakeLeader");
            var boss=s.Spawn(22848,p.Position,false,0);
            ai.onSpawn(boss);
            ai.onSpawn(boss);
            s.Run(499);
            Check(!boss.hasMinions(),"drake delay");
            s.Run(500);
            var group=boss.getSpawnedMinions();
            Check(group.Count==4&&group.All(n=>n.Id is >=22849 and <=22851),"drake group");
            ai.onKill(boss,p,false);
            s.Run(10499);
            Check(!boss.hasMinions()&&group.All(n=>!n.Removed),"drake detach");
            s.Run(10500);
            Check(group.All(n=>n.Removed),"drake cleanup");
            var turret=s.Spawn(35685,p.Position,false,0);
            var ballista=Script("Ballista");
            ballista.onSpawn(turret);
            Check(turret.Body!.CoreDisabled,"ballista spawn");
            ballista.onSkillSee(turret,p,new(2342,1),[boss],false);
            Check(!turret.isDead(),"bomb target");
            Console.WriteLine("PASS Drake patrol delay, minions and cleanup, Ballista spawn and target");
            var nemo=Script("Nemo");
            var maguen=Script("Maguen");
            s.Handlers=[nemo,maguen];
            var dealer=s.Spawn(32735,p.Position,false,0);
            Check(nemo.onEvent("giveCollector",dealer,p)=="32735-02.html"&&nemo.onEvent("giveCollector",dealer,p)=="32735-03.html","collector duplicate");
            Check(nemo.onEvent("summonMaguen",dealer,p)=="32735-05.html"&&nemo.onEvent("summonMaguen",dealer,p)=="32735-06.html","maguen duplicate");
            var pet=s.Units.Values.Single(n=>n.Id==18839);
            pet.set("NPC_EFFECT",1);
            p.Plasma.Apply(new(6367,1));
            maguen.onSkillSee(pet,p,new(9060,1),[p],false);
            Check(s.Casts.Any(c=>c.Source==pet&&c.Spell==new Skill(6367,2)),"maguen plasma increase");
            s.Run(70500);
            Check(!p.TestingMaguen&&pet.Removed&&dealer.getScriptValue()==0,"maguen timeout");
            Console.WriteLine("PASS Nemo collector, Maguen duplicate prevention, plasma level and timeout");
        }
        int count=0;
        foreach(var variant in NpcScript.Dialogs.OfType<MountedTroop>())
        {
            var leader=Member(1);var other=Member(2);
            var scene=leader.Session!;
            var troop=(MountedTroop)Activator.CreateInstance(variant.GetType(),true)!;
            troop.Scene=scene;
            var q=new Q00693_DefeatingDragonkinRemnants{Scene=scene};
            var party=new Party(leader,0);party.Members.Add(other);leader.Group=other.Group=party;
            long now=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            for(int i=0;i<9;i++)scene.Globals.TiatDefeated(now);
            Check(q.onFirstTalk(edric,leader)=="32527-00a.html","locked seed");
            scene.Globals.TiatDefeated(now);
            Check(q.onFirstTalk(edric,leader)=="32527-00.html","open seed");
            foreach(var p in party.Members)
            {
                q.onTalk(edric,p);
                q.onEvent("32527-05.htm",edric,p);
            }
            other.Position=new Location(1200,0,0);
            Check(troop.onEvent("enter",edric,leader)==null&&leader.World==null,"party range");
            other.Position=leader.Position;
            Check(troop.onEvent("enter",edric,leader)=="32527-entrance.html","party entry");
            var world=leader.World!;
            Check(world==other.World&&world.Doorman!=null&&scene.Units.Count==other.Session!.Units.Count,"shared encounter");
            int template=world.getTemplateId();
            troop.onKill(scene.Wrap(world.Doorman!),leader,false);
            scene.Now=1999;world.Tick();
            Check(scene.getDoor(12240001)?.Open==false,"door delay");
            scene.Now=2000;world.Tick();
            Check(other.Session!.getDoor(12240002)?.Open==true,"door opens for party");
            troop.onKill(scene.Units.Values.Single(n=>n.Id==18703),leader,false);
            scene.Now+=300001;world.Tick();
            foreach(var p in party.Members)
            {
                Check(p.World==null&&p.P.InstanceId==0,"party exit");
                Check(q.onTalk(edric,p)=="32527-reward.html","quest turn in");
                q.onTalk(edric,p);
                Check(p.P.Bag.GetValueOrDefault(14635+template-123)==1,"unique payout");
                Check(q.onEvent("32527-05.htm",edric,p)=="32527-12.html","entry lock");
            }
            Check(scene.Globals.DestructionStage(now+720*60000L)==1,"seed expiry");
            count++;
        }
        Check(count==4,"missing difficulty");
        foreach(int template in new[]{115,116})
        {
            var p=Member(3);var m=Member(4);var party=new Party(p,0);
            party.Members.Add(m);p.Group=m.Group=party;
            var world=new Instance(p,p.Session!,template,new(0,0,0),20);
            world.Join(m,m.Session!);
            Quest quest=template==115?new Q00694_BreakThroughTheHallOfSuffering():new Q00695_DefendTheHallOfSuffering();
            quest.Scene=p.Session!;quest.Scene.Seed.Stage=template==115?1:4;
            foreach(var member in party.Members)
            {
                quest.onTalk(new(32603),member);
                quest.onEvent("32603-02.html",new(32603),member);
            }
            world.Tags["tag"]=13777;
            Check(quest.onTalk(new(32530),m)=="32530-10.html","leader only");
            Check(quest.onTalk(new(32530),p)=="32530-00.html","hall reward");
            quest.onTalk(new(32530),p);
            Check(p.P.Bag[13777]==1&&m.P.Bag[13777]==1&&m.P.InstanceLocks.ContainsKey(template),"hall payout and lock");
        }
        Console.WriteLine("PASS Q693 all four troop variants, shared doors, rewards, reentry, Q694/Q695 tagged rewards");
    }
}
