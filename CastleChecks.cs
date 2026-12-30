using HighFiveQuests;
internal static class CastleChecks
{
    static void Check(bool ok,string why){if(!ok)throw new InvalidDataException(why);}
    public static void Run()
    {
        var scene=new ScriptScene();
        NpcScript Script(string name)
        {
            var script=(NpcScript)Activator.CreateInstance(NpcScript.Dialogs.Single(q=>q.Name==name).GetType(),true)!;
            script.Scene=scene;return script;
        }
        var p=new Player(new Progress{Xp=Realm.Data.ExpForLevel(72)},0,1){Name="Leader",Position=new(-16800,109300,-1700)};
        var guest=new Player(new(),0,2){Position=new(0,0,0)};
        scene.Estates.Enter(p);scene.Estates.Enter(guest);
        new ClanMaster().onEvent("create_clan Cedar",new(31331),p);
        p.Guild!.Castle=1;
        Npc Spawn(int id)=>scene.Spawn(id,p.Position,false,0);
        var npc=Spawn(35095);
        var siege=npc.getCastle().getSiege();
        var tele=Script("CastleTeleporter");
        Check(tele.onTalk(npc,p)=="teleporter-01.html","normal teleport");
        siege.Towers=0;siege.EndsAt=Environment.TickCount64+600000;
        Check(tele.onTalk(npc,p)=="teleporter-02.html","destroyed towers");
        tele.onEvent("TELEPORT_START",npc,p);tele.onEvent("TELEPORT_START",npc,p);
        scene.Run(479999);Check(p.Destination==null,"siege delay");
        scene.Run(480000);Check(p.Destination?.X == -18099&&guest.Destination==null&&npc.isScriptValue(0),"teleport area");
        var manager=Script("CastleSiegeManager");
        var messenger=Spawn(35104);
        Check(manager.onTalk(messenger,p)=="CastleSiegeManager.html","owner siege");
        siege.EndsAt=0;
        manager.onTalk(messenger,guest);
        Check(guest.Pending.Any(b=>b[0]==201&&BitConverter.ToInt32(b,1)==1),"castle info");
        manager.onTalk(Spawn(35420),guest);
        Check(guest.Pending.Any(b=>b[0]==201&&BitConverter.ToInt32(b,1)==34),"hall info");
        var merchant=Script("CastleMercenaryManager");
        var trader=Spawn(35102);
        scene.Signs.OverrideTime=new DateTime(2024,1,11);
        p.P.Grant(57,60000);
        Check(merchant.onEvent("buy 1 3960",trader,guest)=="mercmanager-no.html","mercenary authority");
        merchant.onEvent("buy 1 999",trader,p);
        Check(p.getAdena()==60000,"reject unrelated ticket");
        merchant.onEvent("buy 1 3960",trader,p);merchant.onEvent("buy 1 3960",trader,p);
        Check(p.getAdena()==0&&p.P.Bag.GetValueOrDefault(3960)==1,"mercenary purchase");
        var arena=new KrateiArena(1);
        Check(arena.Join(p)&&!arena.Join(guest),"Kratei level");
        var cube=Script("KrateisCube");
        cube.onKill(new(18579),p,false);
        Check(arena.Score(p)==1,"Kratei point");
        arena.Leave(p);cube.onKill(new(18579),p,false);
        Check(arena.Score(p)==0,"Kratei leave");
        var ninja=Script("SplendorNinjas");
        var clone=Spawn(21525);ninja.onSpawn(clone);
        scene.Run(780000);Check(clone.Removed,"clone timeout");
        Console.WriteLine("PASS castle teleport, siege and hall info, mercenary authorization and payment, Kratei points, clone cleanup");
        var c=p.Guild;
        c.Level=5;c.Reputation=200000;
        Check(!c.Promote(p),"require 30 members");
        for(int i=2;i<=30;i++)
        {
            var member=new Player(new Progress{ClanId=c.Id},0,500+i){Name="Member"+i};
            scene.Estates.Enter(member);
        }
        Check(c.Promote(p)&&c.Level==6&&c.Reputation==195000,"rank 6");
        Check(scene.Estates.ManageUnit(p,"create_royal Guard Member2")&&c.Units[100].Leader==502,"royal guard");
        Check(!scene.Estates.ManageUnit(p,"create_royal Other Member2")&&!scene.Estates.ManageUnit(guest,"rename_pledge 100 Fake"),"officer exclusivity and permissions");
        Check(scene.Estates.ManageUnit(p,"rename_pledge 100 First")&&scene.Estates.ManageUnit(p,"assign_subpl_leader First Member3"),"rename and appoint");
        Check(!scene.Estates.ManageUnit(p,"create_knight Knights Member4"),"knight rank");
        for(int i=31;i<=140;i++)scene.Estates.Enter(new Player(new Progress{ClanId=c.Id},0,500+i));
        Check(c.Promote(p)&&scene.Estates.ManageUnit(p,"create_knight Knights Member4")&&c.Promote(p),"rank 7/8");
        var balance=c.Reputation;
        Check(!c.Promote(p)&&c.Reputation==balance,"rank 9 fee atomicity");
        p.P.Grant(9910,150);p.P.Grant(9911,5);
        Check(c.Promote(p)&&c.Promote(p)&&c.Level==10&&!p.P.Bag.ContainsKey(9911),"rank 9/10");
        Check(c.Capacity(100)==20&&c.Capacity(1001)==25,"unit capacity");
        var saved=System.Text.Json.JsonSerializer.Serialize(c);
        Check(System.Text.Json.JsonSerializer.Deserialize<Clan>(saved)!.Units[100].Leader==503,"officer persistence");
        Console.WriteLine("PASS clan ranks 6-10, royal guard, knight unit, officer assignment, permission and persistence");
    }
}
