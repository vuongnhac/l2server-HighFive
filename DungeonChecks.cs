using HighFiveQuests;
internal static class DungeonChecks
{
    static void Check(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
    static Player PlayerAt(int id,int quest)
    {
        var p=new Player(new Progress{Xp=Realm.Data.ExpForLevel(82)},0,id);
        p.P.Stages[quest]=quest==727?2:1;
        p.Session=new ScriptScene{Viewer=p};
        p.Session.Visible=()=>p.Session.Units.Values.Select(n=>n.Body!);
        return p;
    }
    static (Instance,Player,Player,ScriptScene) Start(int template,int quest)
    {
        var p=PlayerAt(template,quest);var peer=PlayerAt(template+100,quest);
        p.Group=peer.Group=new Party(p,0);p.Group.Members.Add(peer);
        var s=p.Session!;
        var w=new Instance(p,s,template,p.Position,30);w.addAllowed(peer);
        return(w,p,peer,s);
    }
    public static void Run()
    {
        var (fort,leader,peer,scene)=Start(22,511);
        var (light,a,b,s)=Start(89,726);
        var raids=new Q00511_AwlUnderFoot{Scene=scene};
        raids.onTimerEvent("SPAWN_RAID_"+fort.Id,null!,leader);
        for(int i=0;i<3;i++){
            Check(fort.getStatus()==i,"511 raid status");
            var boss=fort.getNpcs().Single(n=>!n.isDead());
            Check(peer.Session!.Units[boss.getObjectId()].Body==boss.Body&&light.getNpcs().Count==0,"party instance isolation");
            boss.Body!.Hp=0;raids.onKill(boss,leader,false);
            if(i<2)scene.Run(scene.Now+120000);
        }
        Check(leader.P.Bag.GetValueOrDefault(9797)>0&&peer.P.Bag[9797]==leader.P.Bag[9797]&&fort.getNpcs().Count==0,"511 marks");
        var q=new Q00726_LightWithinTheDarkness{Scene=s};
        q.onTimerEvent("FIRST_WAVE",null!,a);
        s.Run(10000);s.Run(490000);s.Run(970000);
        var guides=light.getNpcs().Where(n=>n.Id==25661).ToArray();
        Check(guides.Length==2&&light.getNpcs().Any(n=>n.Id==25660),"726 waves");
        a.Position=b.Position=guides[0].getLocation();
        foreach(var n in guides){n.Body!.Hp=0;q.onKill(n,a,false);}
        Check(a.P.Stages[726]==2&&b.P.Stages[726]==2&&light.getNpcs().Count==0,"726 both guides");
        var (castle,c,d,cs)=Start(80,727);
        var hope=new Q00727_HopeWithinTheDarkness{Scene=cs};
        hope.onTimerEvent("SPAWN_NPCS_INITIAL",null!,c);
        foreach(int now in new[]{180000,480000,660000,960000,1140000})cs.Run(now);
        Check(castle.getStatus()==3&&castle.getNpcs().Count(n=>n.Id is >=36562 and <=36565)==4,"727 waves");
        foreach(var n in castle.getNpcs().Where(n=>n.Id is >=25653 and <=25658)){
            n.Body!.Hp=0;hope.onKill(n,c,false);
        }
        cs.Run(1141500);
        Check(castle.getStatus()==4&&c.P.Stages[727]==3&&d.P.Stages[727]==3,"727 clear");
        castle.finishInstance(0);
        Check(c.World==null&&d.World==null&&light.containsPlayer(b),"instance teardown");
        var (failed,f,_,fs)=Start(81,727);
        hope=new(){Scene=fs};hope.onTimerEvent("SPAWN_NPCS_INITIAL",null!,f);
        var victim=failed.getNpcs().Single(n=>n.Id==36565);
        hope.onKill(victim,f,false);fs.Forget(victim.getObjectId());fs.Run(1500);
        Check(failed.getStatus()==5,"727 fourth victim failure");
        Console.WriteLine("PASS Q511 three raids, Q726 guides, Q727 castle waves, rewards, fourth victim, party isolation and exit");
    }
}
