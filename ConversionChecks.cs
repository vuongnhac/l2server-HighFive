using HighFiveQuests;
using System.Text.Json;
internal static class ConversionChecks
{
    static void Require(bool result,string message)
    {
        if(!result)throw new InvalidDataException(message);
    }
    public static void Run()
    {
        Hero h=new(501,"Test",0,53,0,0,0,0,0,0);
        h.Progress.Xp=Realm.Data.ExpForLevel(80);
        var p=new Player(h.Progress,h.Job,h.Id);
        Require(WorldPackets.CanSpoil(h),"Spoil level");
        Require(!WorldPackets.ToggleWeapon(h,h.Id),"invalid item");
        foreach(int id in new[]{1142,3026,3028,3029})
        {
            h.Progress.Grant(id,1);
            int oid=h.Id+WorldPackets.Inventory(h).Count();
            Require(WorldPackets.ToggleWeapon(h,oid)&&p.getActiveWeaponInstance()?.Id==id,"equip "+id);
            Require(WorldPackets.Inventory(h).Last().Equipped,"inventory equip");
            Require(JsonSerializer.Deserialize<Progress>(JsonSerializer.Serialize(h.Progress))!.QuestWeapon==id,"weapon persistence");
            h.Progress.Grant(id,-1);
            Require(h.Progress.QuestWeapon==0,"quest weapon consumed");
        }
        var scene=new ScriptScene();
        var unit=scene.Spawn(18342,new(0,0,0),false,0);
        var mob=unit.Body!;
        mob.Spoiler=h.Id;
        Require(unit.isSpoiled()&&!unit.isSweepActive(),"living spoil");
        mob.Hp=0;mob.KillingWeapon=3026;
        Require(unit.isSweepActive()&&unit.getKillingBlowWeapon()==3026,"corpse state");
        mob.Transform(mob.T);
        Require(!unit.isSpoiled()&&unit.getKillingBlowWeapon()==0,"respawn reset");
        long now=10000;
        var seed=scene.Seed;
        seed.Clock=()=>now;
        var gaze=new AbyssGaze{Scene=scene};
        string Page()=>gaze.onEvent("request_permission",new(32539),p);
        var q=new Q00696_ConquerTheHallOfErosion{Scene=scene};
        q.onTalk(new(32603),p);
        p.P.Grant(13691,1);
        Require(q.onEvent("32603-02.html",new(32603),p)=="32603-02.html","Q696");
        seed.Kill(29150);
        for(int i=0;i<9;i++)seed.Kill(25634);
        Require(Page()=="32539-1.htm","stage one");
        seed.Kill(25634);
        Require(Page()=="32539-2.htm","stage two");
        for(int i=0;i<5;i++)seed.Kill(29150);
        Require(Page()=="32539-3.htm","open gate");
        now+=86400;
        Require(!seed.isSeedOpen()&&seed.Stage==4,"gate timeout");
        for(int i=0;i<10;i++)seed.HallDefended();
        Require(seed.Stage==5,"defence transition");
        foreach(string side in new[]{"dawn","dusk"})
        {
            var actor=new Player(new Progress{Xp=h.Progress.Xp},0);
            var selector=Quest.All.Single(x=>x.Id==998);
            actor.P.Stages[998]=1;
            var npc=new Npc(30894);
            selector.onEvent(side,npc,actor);
            Require(!actor.P.Stages.ContainsKey(142)&&!actor.P.Stages.ContainsKey(143),"Q141 prerequisite");
            actor.P.Stages[141]=-1;
            selector.onEvent(side,npc,actor);
            selector.onEvent(side=="dawn"?"dusk":"dawn",npc,actor);
            Require(actor.P.Stages[998]==-1&&actor.P.Stages[side=="dawn"?142:143]==1&&
                !actor.P.Stages.ContainsKey(side=="dawn"?143:142),"exclusive branch "+side);
        }
        Console.WriteLine("PASS weapon equip and removal, spoil reset, Q696, Seed stages 1-5, Q998 branch exclusivity");
        var castle=new IceQueensCastle();
        var hero=new Player(new Progress(),0);
        castle.onTalk(new(32781),hero);
        Require(hero.World==null,"castle level");
        hero.P.Xp=Realm.Data.ExpForLevel(82);
        hero.P.Stages[10285]=9;
        castle.onTalk(new(32781),hero);
        var session=hero.World!;
        Require(session.containsPlayer(hero)&&!session.containsPlayer(p)&&session.getTemplateId()==137,"instance membership");
        Require(castle.Scene.Units.Values.Any(n=>n.Id==18847&&n.getInstanceWorld()==session),"instance spawn");
        foreach(long time in new long[]{180000,181830,205830})
        {
            castle.Scene.Now=time;
            Require(session.Tick(),"castle transition "+time);
        }
        Require(hero.World==null&&hero.P.InstanceId==0&&hero.Destination==IceQueensCastle.Exit&&hero.P.Stages[10285]==10,"castle exit");
        Require(castle.Scene.Units.Values.All(n=>n.Removed),"instance cleanup");
        Console.WriteLine("PASS Ice Queen level, membership, timed Freya scene, Q10285 progression and cleanup");
        foreach(var (script,quest,template,total) in new (Pailaka,int,int,int)[]{
            (new PailakaSongOfIceAndFire(),128,43,105),
            (new PailakaDevilsLegacy(),129,44,179),
            (new PailakaInjuredDragon(),144,45,89)})
        {
            var user=new Player(new(),0);
            script.onEvent("enter",new(32497),user);
            Require(user.World==null,"Pailaka prerequisite");
            user.P.Stages[quest]=1;
            script.onEvent("enter",new(32497),user);
            var inst=user.World!;
            Require(inst.getTemplateId()==template&&user.P.ReturnPoint!=null,"Pailaka entry");
            Require(script.Scene.Units.Count==total,"Pailaka spawn "+template+" count "+script.Scene.Units.Count);
            inst.setDuration(5);
            script.Scene.Now=299999;
            Require(!inst.Tick(),"premature timeout");
            script.Scene.Now++;
            Require(inst.Tick()&&user.World==null&&user.P.ReturnPoint==null,"Pailaka exit");
        }
        Console.WriteLine("PASS Pailaka 43/44/45 entry, 373 spawns, timer and exit");
    }
}
