using HighFiveQuests;
internal static class EscortChecks
{
    static void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);}
    public static void Run()
    {
        var p=new Player(new Progress{Xp=Realm.Data.ExpForLevel(84)},0,215);
        var scene=new ScriptScene{Viewer=p};
        var q=new Q00457_LostAndFound{Scene=scene};
        var gumiel=scene.Spawn(32759,new(0,0,0),false,0);
        var exit=scene.Spawn(32764,new(1250,0,0),false,0);
        scene.Visible=()=>new[]{gumiel.Body!,exit.Body!};
        Check(q.onTalk(gumiel,p)=="32759-01.htm","Gumiel level");
        q.onEvent("32759-06.html",gumiel,p);
        p.Position=new(500,0,0);
        gumiel.Advance(20000);scene.Run(20000);scene.Run(21000);scene.Run(23000);
        Check(gumiel.Removed&&p.P.Bag.GetValueOrDefault(15716)==1&&p.P.Stages[457]==-1,"escort arrival");
        foreach(bool timeout in new[]{true,false})
        {
            var late=new Player(new Progress{Xp=p.P.Xp},0,216);
            var s=new ScriptScene{Viewer=late};
            var g=s.Spawn(32759,new(0,0,0),false,0);
            var quest=new Q00457_LostAndFound{Scene=s};
            quest.onTalk(g,late);quest.onEvent("32759-06.html",g,late);
            if(!timeout)late.Position=new(5500,0,0);
            long t=timeout?600000:1000;
            s.Run(t);s.Run(t+3000);
            Check(g.Removed&&late.P.Stages[457]==0&&!late.P.Bag.ContainsKey(15716),"escort failure");
        }
        var soldier=scene.Spawn(32738,new(0,0,0),false,0);
        var ermian=scene.Spawn(32736,new(520,0,0),false,0);
        scene.Visible=()=>new[]{soldier.Body!,ermian.Body!};
        var lost=new Q00454_CompletelyLost{Scene=scene};
        lost.onTalk(soldier,p);
        lost.onEvent("wunded_gracia_soldier_q0454_04.htm",soldier,p);
        lost.onEvent("agree2",soldier,p);
        soldier.Advance(scene.Now+30000);
        Check(lost.onTalk(ermian,p)=="ermian_q0454_03.html"&&p.P.Stages[454]==-1,"soldier reward");
        var after=p.P.Bag.Values.Sum();
        lost.onTalk(ermian,p);
        Check(p.P.Bag.Values.Sum()==after,"daily reward repeat");
        Console.WriteLine("PASS Q454 escort and daily payout, Q457 arrival, timeout and abandonment");
        var raid=new Q00456_DontKnowDontCare();
        var channel=new CommandChannel();
        var actors=Enumerable.Range(1,18).Select(id=>new Player(new Progress(),0,id)).ToArray();
        foreach(var members in actors.Chunk(9))
        {
            var group=new Party(members[0],0);
            group.Members.AddRange(members.Skip(1));
            foreach(var actor in members)
            {
                actor.Group=group;
                actor.P.Stages[456]=1;
            }
            channel.Join(group);
        }
        var drake=raid.Scene.Spawn(25725,new(0,0,0),false,0);
        drake.Contributors.Add(actors[0]);
        raid.onKill(drake,actors[0],false);
        var corpse=raid.Scene.Units.Values.Single(n=>n.Id==32884);
        raid.onFirstTalk(corpse,actors[1]);
        raid.onFirstTalk(corpse,actors[0]);
        raid.onFirstTalk(corpse,actors[0]);
        Check(actors[0].P.Bag[17251]==1&&!actors[1].P.Bag.ContainsKey(17251),"raid participation");
        Console.WriteLine("PASS Q456 18-player channel, contribution and duplicate essence");
        var handler=new Player(new Progress(),0,410);
        handler.P.Bag[Penitent.Manacles]=1;
        var petScene=new ScriptScene{Viewer=handler};
        Penitent.Toggle(handler,petScene);
        Check(handler.hasSummon()&&Penitent.Award(handler,55100)==0&&handler.P.PenitentLevel==1,"pet before threshold");
        Penitent.Award(handler,1);
        Check(handler.P.PenitentLevel==2,"pet level threshold");
        Penitent.Toggle(handler,petScene);
        Check(!handler.hasSummon()&&Penitent.Award(handler,10)==10,"pet dismissal");
        Console.WriteLine("PASS Sin Eater summon, XP threshold and dismissal");
        var judge=NpcScript.Dialogs.Single(script=>script.Name=="BlackJudge");
        var debtor=new Player(new Progress{DeathPenaltyLevel=2},0);
        debtor.P.Bag[57]=3599;
        Check(judge.onEvent("remove_dp",new(30981),debtor)=="30981-07.html"&&debtor.P.DeathPenaltyLevel==2,"penalty insufficient funds");
        debtor.P.Bag[57]=3600;
        judge.onEvent("remove_dp",new(30981),debtor);
        Check(debtor.P.DeathPenaltyLevel==1&&debtor.getAdena()==0&&debtor.Pending.Count==2,"penalty fee and status");
        var teleport=NpcScript.Dialogs.Single(script=>script.Name=="DelusionTeleport");
        teleport.onTalk(new(32658),debtor);
        Check(debtor.Destination?.X==43835,"unknown town fallback");
        Console.WriteLine("PASS Black Judge fee and penalty update, Delusion return fallback");
        var merchant=new Npc(32298);
        p.P.Bag[57]=25000;
        Trade.Hude(p,merchant,"multisell1_0_0");
        Check(p.getAdena()==25000,"missing certificate");
        p.P.Bag[9851]=1;
        Trade.Hude(p,merchant,"multisell1_0_0");
        Check(p.getAdena()==0&&p.P.Bag[9702]==1,"Hude trade");
        var wizard=new Player(new Progress{Profession=11},10);
        wizard.P.Bag[4445]=9;wizard.P.Bag[57]=44400;
        Trade.Symbols(wizard,"Draw_0_1");
        Check(wizard.getAdena()==44400&&wizard.P.Bag[4445]==9,"partial charge");
        wizard.P.Bag[4445]=10;
        Trade.Symbols(wizard,"Draw_0_1");
        Check(wizard.getAdena()==7400&&Trade.Stats(wizard.P,[20,20,20,20,20,20])[2]==17,"draw");
        Trade.Symbols(wizard,"Remove_0_1");
        Check(wizard.getAdena()==0&&wizard.P.Bag[4445]==5,"cancel");
        var veteran=new Player(new Progress{Xp=p.P.Xp,Profession=2,Fame=5000,PkKills=1},0);
        var fame=NpcScript.Dialogs.Single(n=>n.Name=="FameManager");
        fame.onEvent("decreasePk",new(36479),veteran);
        Check(veteran.getFame()==0&&veteran.getPkKills()==0,"fame redemption");
        Console.WriteLine("PASS Hude certificate, henna fees, removal, fame redemption");
    }
}
