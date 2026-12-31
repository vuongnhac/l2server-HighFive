using HighFiveQuests;
internal static class RegionChecks
{
    static void Check(bool valid,string what)
    {
        if(!valid)throw new InvalidDataException(what);
    }
    public static void Run()
    {
        var hero=new Player(new Progress{Xp=Realm.Data.ExpForLevel(78)},0);
        var bird=new Q00131_BirdInACage();
        var hot=new Q00133_ThatsBloodyHot();
        var hb=hot.Scene.Hellbound=hero.P.Hellbound;
        var kanis=new Npc(32264);
        Check(hot.onTalk(kanis,hero)=="32264-03.html","Q131 required");
        bird.onTalk(kanis,hero);
        void Kanis(string step)=>bird.onEvent($"priest_kanis_q0131_{step}.html",kanis,hero);
        Kanis("04");Kanis("07");Kanis("12");
        hero.P.InstanceId=11;
        bird.onEvent("parme_131y_q0131_04.html",new(32271),hero);
        Check(hero.P.InstanceId==0&&hero.Destination!=null&&hero.P.Bag.ContainsKey(9784),"Parme");
        Kanis("17");Kanis("19");
        Check(hot.onTalk(kanis,hero)=="32264-01.htm","Q131 completion");
        foreach(string step in new[]{"04","08","12"})hot.onEvent($"32264-{step}.html",kanis,hero);
        hot.onEvent("32292-05.html",new(32292),hero);
        hot.onEvent("32292-06.html",new(32292),hero);
        Check(hb.Level==1&&hero.P.Stages[133]==-1&&hero.getAdena()==254247,"Hellbound unlock");
        hb.Kill(22320);Check(hb.Trust==1,"trust kill");
        hb.Tick(0);hb.Tick(1000);hb.updateTrust(299999,false);hb.Tick(60999);Check(hb.Level==1,"pending island update");hb.Tick(61000);Check(hb.Level==2,"trust threshold");
        hb.setLevel(4);hb.Tick(121000);hb.updateTrust(10000,false);hb.Tick(181000);Check(hb.Level==4,"Derek required");
        hb.Kill(18465);Check(hb.Level==5&&hb.Trust==1010000,"Derek unlock");
        var globals=new ScriptGlobals();var shared=globals.Island([new(),hb]);
        Check(shared==globals.Island([])&&shared.Level==5,"server-wide Hellbound");
        shared.updateTrust(351,false);
        var restored=System.Text.Json.JsonSerializer.Deserialize<ScriptGlobals>(System.Text.Json.JsonSerializer.Serialize(globals))!.Island([]);
        Check(restored.Level==5&&restored.Trust==1010351,"island reload");
        Console.WriteLine("PASS Hellbound global migration, timer, trust reload and Derek gate");
        var war=new TerritoryWarSuperClassLoader(Quest.All);
        Check(war.getForTheSakeScripts().Count==9&&war.getProtectTheScripts().Count==5&&war.getKillTheScripts()[5].Id==734,"territory maps");
        var points=HellboundPointData.getInstance();
        Check(points.getPointsAmount(22322)==-10&&points.getMinHbLvl(22322)==1&&points.getMaxHbLvl(22322)==4&&points.getLowestTrustLimit(22322)==100020,"Hellbound point definitions");
        var boundary=new HellboundEngine{Level=1,Trust=100020};boundary.Kill(22322);Check(boundary.Trust==100020,"trust floor");
        var enemy=new Player(new Progress{Xp=Realm.Data.ExpForLevel(61),Profession=5},0);
        war.Enter(hero,81);war.Enter(enemy,82);
        var rules=Quest.All.OfType<TerritoryWarSuperClass>().ToArray();
        Check(rules.Length==19,"territory templates");
        foreach(var defense in rules.Where(r=>r.Id is >=729 and <=733))
        {
            var objective=defense.NPC_IDS.First(n=>defense.getTerritoryIdForThisNPCId(n)==81);
            defense.onAttack(new(objective),hero,1,false);
            Check(hero.P.Stages[defense.Id]==1,"defend "+defense.Name);
        }
        var gludio=rules.Single(q=>q.Id==717);
        gludio.onKill(new(36499),enemy,false);gludio.onKill(new(36499),enemy,false);
        Check(enemy.P.War.Points==4,"catapult duplicate");
        for(int i=0;i<18;i++)war.Death(hero,enemy);
        Check(hero.P.War.QuestPoints==1&&hero.P.War.Points==18,"opposing knight");
        var registry=new ClanRegistry();
        var ally=new Player(new(),0,9001);
        var distant=new Player(new(),0,9002){Position=new(2001,0,0)};
        var rival=new Player(new(),0,9003);
        foreach(var m in new[]{ally,distant,rival}){registry.Enter(m);war.Enter(m,m==rival?82:81);}
        var objectiveRule=rules.Single(q=>q.Id==729);
        var flag=objectiveRule.NPC_IDS.First(id=>objectiveRule.getTerritoryIdForThisNPCId(id)==81);
        objectiveRule.onAttack(new(flag),rival,1,false);
        Check(ally.P.Stages[729]==1&&distant.P.Stages[729]==1&&!rival.P.Stages.ContainsKey(729),"notify defending side");
        var attacker=new Player(new(),0,9004){Position=new(0,0,0)};
        war.Enter(attacker,81);
        attacker.Group=new Party(attacker,0);
        attacker.Group.Members.AddRange([ally,distant,rival]);
        ally.Position=new(2000,0,0);
        war.Death(attacker,enemy);
        Check(ally.P.Stages.ContainsKey(734)&&!distant.P.Stages.ContainsKey(734)&&!rival.P.Stages.ContainsKey(734),"territory party range and sides");
        Console.WriteLine("PASS territory defense notifications and party credit at 2000/2001");
        var captain=new Player(new(),0,9100){Guild=new Clan{Id=33,Founder=9100}};
        registry.Enter(captain);war.Enter(captain,81);
        captain.P.Stages[147]=1;captain.P.Stages[176]=1;
        for(int i=0;i<10;i++)war.Death(captain,enemy);
        Check(captain.P.Stages[147]==2&&captain.P.Stages[176]==2,"honor and elite objectives");
        var dion=rules.Single(r=>r.Id==718);
        dion.onKill(new(dion.CATAPULT_ID),captain,false);
        Check(captain.P.Stages[147]==4,"elite catapult");
        captain.P.Stages[147]=-1;captain.P.Stages[148]=1;
        for(int i=0;i<30;i++)war.Death(captain,enemy);
        foreach(var r in rules.Where(r=>r.Id is 719 or 720))r.onKill(new(r.CATAPULT_ID),captain,false);
        Check(captain.P.Stages[148]==4,"exalted objectives");
        var scene=new ScriptScene{Viewer=captain,Estates=registry};
        captain.Session=scene;
        var post=scene.Spawn(36590,new(0,0,0),false,0);
        var ward=scene.Spawn(36573,WardBattle.Positions[(82,36573)],false,0);
        Check(registry.Battle.Build(captain,post)&&registry.Battle.Take(captain,ward),"outpost capture");
        gludio.onSkillSee(post,captain,new(847,1),[post],false);
        Check(registry.Battle.Owner(36573)==81&&captain.P.War.Wards==1,"ward delivered");
        gludio.onSkillSee(post,ally,new(845,1),[post],false);
        Check(!post.Removed,"foreign outpost");
        gludio.onSkillSee(post,captain,new(845,1),[post],false);
        war.Leave(captain);
        Check(post.Removed&&captain.P.War.Side==0,"outpost demolition and exit");
        Console.WriteLine("PASS Q147, Q148, Q176, territory ward ownership, transport and demolition");
        var boss=NpcScript.Dialogs.Single(s=>s.Name=="CrimsonHatuOtis");
        var otis=boss.Scene.Spawn(18558,new(0,0,0),false,0);
        boss.onAttack(otis,hero,1,false);
        Check(!boss.Scene.Run(4999)&&boss.Scene.Run(5000)&&boss.Scene.Slashes.Count==1,"boss timer");
        boss.Scene.Forget(otis.getObjectId());
        Check(!boss.Scene.Run(65000),"cancel after death");
        Console.WriteLine("PASS Q131 to Q133, Hellbound trust and Derek, 19 territory rules loaded, 5 defense hooks, knight credit, catapult, Otis timer");
    }
}
