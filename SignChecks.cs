using HighFiveQuests;
internal static class SignChecks
{
    static void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);}
    public static void Run()
    {
        var signs=new SevenSigns{OverrideTime=new DateTime(2024,1,1,18,14,59)};
        var p=new Player(new Progress{Profession=1},0,83);
        var other=new Player(new Progress{Profession=1},0,84);
        signs.Register(83,p.P);signs.Register(84,other.P);
        var priest=new SignsPriest();
        priest.Scene.Signs=signs;
        var dawn=new Npc(31078);
        priest.onEvent("enroll 1",dawn,p);
        Check(signs.getPlayerCabal(83)==0,"Dawn fee");
        p.P.Grant(57,100000);
        priest.onEvent("enroll 1",dawn,p);
        priest.onEvent("enroll 2",dawn,p);
        Check(p.getAdena()==50000&&signs.getPlayerSeal(83)==1,"once per cycle");
        p.P.Grant(6362,10);
        Check(!signs.Deposit(83,6362,10),"recruitment gate");
        signs.OverrideTime=new DateTime(2024,1,1,18,15,0);
        Check(signs.Deposit(83,6362,10)&&p.P.SignScore==100&&!signs.Deposit(83,6362,1),"stone credit");
        var guard=NpcScript.Dialogs.Single(x=>x.Name=="SevenSignsDungeonGuard");
        guard.Scene.Signs=signs;
        var spawn=Zone.Near(new(1,"Test",0,0,0,0,0,-20200,-249000,-8100))
            .First(s=>guard.Sight.Contains(s.Type.Id)&&s.Parameters?.getInt("SSQTelPosX")==74795);
        var unit=guard.Scene.Wrap(new(spawn));
        guard.onCreatureSee(unit,p);guard.onCreatureSee(unit,other);
        Check(p.Destination==null&&other.Destination==new Location(74795,78390,-3392),"unregistered visitor");
        signs.OverrideTime=new DateTime(2024,1,8,18,15,0);
        var spirit=NpcScript.Dialogs.Single(x=>x.Name=="GatekeeperSpirit");
        spirit.Scene.Signs=signs;
        spirit.onEvent("ENTER",new(31111),p);
        Check(p.Destination==new Location(184448,-10112,-5504),"Dawn seal");
        signs.OverrideTime=new DateTime(2024,1,15,18,0,0);
        Check(signs.getPlayerCabal(83)==0&&signs.getCabalHighestScore()==0,"cycle reset");
        var angel=NpcScript.Dialogs.Single(x=>x.Name=="PolymorphingAngel");
        angel.onKill(new(20830),p,false);
        Check(angel.Scene.Units.Values.Single().Id==20859,"single successor");
        Console.WriteLine("PASS Seven Signs registration, fee, stones, dungeon guard, seal access, new cycle and angel successor");
    }
}
