using HighFiveQuests;
internal static class BehaviorChecks
{
    static void Check(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
    public static void Run()
    {
        var tutorial=new Q00255_Tutorial();
        foreach(var lesson in Q00255_Tutorial.Lessons)
        foreach(int job in lesson.Jobs)
        {
            var student=new Player(new(),job);
            void Page(int id)
            {
                string name=tutorial.onTalk(new(id),student);
                Check(File.Exists(Path.Combine(AppContext.BaseDirectory,"Data","dialog",tutorial.Name,name)), $"tutorial {job} page {name}");
            }
            Page(lesson.Helper);Page(lesson.Helper);
            tutorial.onKill(new(18342),student,false);
            Page(lesson.Helper);Page(lesson.Helper);
            Check(student.P.Bag.GetValueOrDefault(lesson.Letter)==1,"tutorial recommendation");
            Page(lesson.Mentor);Page(lesson.Mentor);
            int expected=student.isMageClass()?300:400;
            Check(student.P.Bag.GetValueOrDefault(5789)+student.P.Bag.GetValueOrDefault(5790)==expected&&
                !student.P.Bag.ContainsKey(lesson.Letter),"tutorial payout");
        }
        Console.WriteLine("PASS Q255 first lesson, dialogue files and single payout for 11 classes");
        {
            var q=new Q00255_Tutorial();
            var pc=new Player(new Progress(),0,621);
            q.Scene.Viewer=pc;pc.Session=q.Scene;
            q.onEnterWorld(pc);
            Check(q.Scene.Run(5000)&&pc.Pending.Any(b=>b[0]==166&&b.Length>20),"tutorial enter HTML");
            var helper=new Npc(30009);var mentor=new Npc(30008);
            q.onFirstTalk(helper,pc);
            Check(q.Page=="30009-001.html","original helper");
            q.onKill(new(18342),pc,false);
            q.onFirstTalk(helper,pc);
            Check(pc.P.Bag.GetValueOrDefault(1067)==1,"original recommendation");
            q.onFirstTalk(mentor,pc);
            q.onEvent("31",mentor,pc);q.onEvent("31",mentor,pc);
            Check(pc.P.Bag.GetValueOrDefault(5789)==400&&!pc.P.Bag.ContainsKey(1067),"tutorial event 31");
            q.onEvent("TL:tutorial_close_0",mentor,pc);
            Check(pc.Pending.Any(b=>b[0]==169),"tutorial close");
            Console.WriteLine("PASS Q255 enter, timed HTML, helper, event 31 and close");
        }
        var scene=new ScriptScene();
        var p=new Player(new(),0,900);
        scene.Viewer=p;
        NpcScript Script(string name)
        {
            var type=NpcScript.Dialogs.Single(q=>q.Name==name).GetType();
            var script=(NpcScript)Activator.CreateInstance(type,true)!;
            script.Scene=scene;
            return script;
        }
        var shadow=Script("ShadowSummoner");
        var summoner=scene.Spawn(25722,new(0,0,0),false,0);
        summoner.Body!.Hp=summoner.Body.T.Hp/2;
        shadow.onAttack(summoner,p,1,false);
        shadow.onAttack(summoner,p,1,false);
        scene.Run(4999);
        Check(scene.Units.Count==1,"premature summoning");
        scene.Run(5000);
        var adds=scene.Units.Values.Where(n=>n.Id==25731).ToArray();
        Check(adds.Length is >=4 and <=6&&adds.All(n=>n.Body!.Aggro),"summon count and hate");
        var runner=scene.Spawn(20002,new(-50,0,0),false,0);
        Check(runner.isBehind(p),"rear angle");
        p.FacingX=-1;
        Check(!runner.isBehind(p),"front angle");
        Script("FleeMonsters").onAttack(runner,p,1,false);
        runner.Advance(25000);
        Check(runner.getX()==-550&&runner.Body!.CoreDisabled,"flee distance");
        var rage=Script("BerserkerMonsters");
        var species=AiRules.Rage.Keys.First(id=>Zone.Types[id].Clans.Length>0);
        var ally=scene.Spawn(species,new(200,0,0),false,0);
        var fallen=scene.Spawn(species,new(0,0,0),false,0);
        scene.Visible=()=>new[]{ally.Body!};
        ally.Body!.Mp=51;
        rage.onKill(fallen,p,false);
        Check(ally.Body.Roars==1&&ally.Body.Mp==1,"rage skill cost");
        for(int i=0;i<10;i++)rage.onKill(fallen,p,false);
        Check(ally.getScriptValue()==AiRules.Rage[species]&&ally.Body.Mp==1,"roar limit");
        var morph=scene.Spawn(21258,new(1,2,3),false,0);
        Script("PolymorphingOnAttack").onAttack(morph,p,1,false);
        Check(morph.Removed&&scene.Units.Values.Any(n=>n.Id==21259&&n.getZ()==23&&n.Body!.Aggro),"morph target");
        var leader=scene.Spawn(21432,new(0,0,0),false,0);
        var minion=scene.Spawn(21433,new(90,0,0),false,0);
        minion.Body!.Home=minion.Body.Home with{Leader=leader.getObjectId()};
        scene.Visible=()=>new[]{leader.Body!,minion.Body!};
        leader.Body!.Mp=200;
        leader.setTarget(p);
        Script("CoupleMonsters").onKill(minion,p,false);
        Check(scene.Casts.Any(c=>c.Source==leader&&c.Spell.Id==4065&&c.Spell.Level==9)
              &&leader.Body.Mp==99&&leader.Body.Aggro,"beetle heal and retaliation");
        var hunter=new Player(new Progress{Xp=Realm.Data.ExpForLevel(81)},0,901);
        var zero=new Q00146_TheZeroHour();
        var kahman=new Npc(31554);
        Check(zero.onTalk(kahman,hunter)=="31554-04.html","Q109 prerequisite");
        hunter.P.Stages[109]=-1;
        Check(zero.onTalk(kahman,hunter)=="31554-01a.htm","Q146 unlock");
        zero.onEvent("31554-03.htm",kahman,hunter);
        zero.onKill(new(25671),hunter,false);
        Check(hunter.P.Bag.GetValueOrDefault(14859)==1,"queen fang");
        zero.onTalk(kahman,hunter);
        zero.onTalk(kahman,hunter);
        Check(hunter.P.Bag.GetValueOrDefault(14849)==1&&!hunter.P.Bag.ContainsKey(14859),"Q146 single payout");
        new Skill(4082,1).applyEffects(kahman,hunter);
        long tick=hunter.PoisonTick;
        Check(hunter.QuestDamage(tick-1)==0&&hunter.QuestDamage(tick+5000)==40&&hunter.QuestDamage(tick+5000)==0,"poison ticks");
        Console.WriteLine("PASS Q146 prerequisite through turn-in, poison timer, beetle heal cast and morph target");
        hunter.ApplyWound(6825,0,8000,4000,120);
        Check(hunter.WoundDamage(3999)==0&&hunter.WoundDamage(8000)==240&&hunter.WoundDamage(9000)==0,"bleed expiration");
        var ketra=Script("KetraOrcSupport");
        var kurfa=new Npc(31376);
        var traveler=new Player(new(),0,903);
        traveler.P.Bag[7211]=1;
        traveler.P.Bag[57]=2399;
        Check(ketra.onEvent("TELEPORT",kurfa,traveler)?.Contains("travel_1_0")==true,"Ketra menu");
        ketra.onEvent("travel_1_0",kurfa,traveler);
        Check(traveler.Destination==null&&traveler.getAdena()==2399,"insufficient Adena");
        traveler.P.Bag[57]=2400;
        ketra.onEvent("travel_2_0",kurfa,traveler);
        Check(traveler.Destination==null&&traveler.getAdena()==2400,"wrong mark");
        ketra.onEvent("travel_1_0",kurfa,traveler);
        Check(traveler.Destination?.X==148024&&traveler.getAdena()==0,"Ketra fare");
        var ranku=Script("Ranku");
        var master=scene.Spawn(25542,new(0,0,0),false,0);
        var servant=scene.Spawn(32305,new(5,0,0),false,0);
        servant.Body!.Home=servant.Body.Home with{Leader=master.getObjectId()};
        scene.Visible=()=>new[]{master.Body!,servant.Body!};
        ranku.onKill(servant,p,false);
        Check(scene.Units.Values.Any(n=>n.Id==25543&&n.Body!.Home.Leader==master.getObjectId()),"Ranku replacement");
        Console.WriteLine("PASS Ketra travel menu, marks and fares, Ranku minion replacement");
        var oracle=Script("OracleTeleport");
        oracle.onTalk(new(31078),p);
        Check(p.P.InSevenSignsDungeon&&p.Destination?.X==-80157,"oracle entrance");
        oracle.onEvent("Return",new(31127),p);
        Check(!p.P.InSevenSignsDungeon&&p.Destination?.X==-80555,"oracle return");
        var track=Script("TeleportToRaceTrack");
        track.onEvent("TELEPORT",new(30256),p);
        track.onEvent("TELEPORT",new(30995),p);
        Check(p.Destination?.X==-12672,"track return");
        Console.WriteLine("PASS Shadow Summoner, facing, flee, rage cap, Oracle and race track return");
    }
}
