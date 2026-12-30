using HighFiveQuests;
internal static class BossChecks
{
    static void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);}
    public static void Run()
    {
        var p=new Player(new Progress(),0,78){Position=new(17726,108915,-6480)};
        var s=new ScriptScene{Viewer=p};p.Session=s;
        var core=new Core{Scene=s};core.Initialize();s.Run(1000);
        Check(core.boss?.Body?.Rooted==true,"core spawn");
        var n=core.boss!;
        core.onAttack(n,p,1,false,null);
        Check(s.Globals.getLong("coreAlert")==1,"core message");
        core.onKill(n,p,false);core.onKill(n,p,false);
        var cubes=s.Units.Values.Where(x=>x.getId()==899099).ToList();
        Check(cubes.Count==2,"core cubes");
        core.onEvent("TELEPORT ground",cubes[0],p);
        Check(p.Destination==new Location(17253,114232,-3440),"core ground");
        var restored=new ScriptScene{Viewer=p,Globals=s.Globals};p.Session=restored;
        core=new Core{Scene=restored};core.Initialize();restored.Run(1000);
        Check(core.boss==null,"core cooldown");
        s.Globals.set("boss/29006/until",1);restored.Run(2000);
        Check(core.boss!=null,"core respawn");
        p.Position=new(-21610,181594,-5734);
        var queen=new QueenAnt{Scene=restored};queen.Initialize();restored.Run(3000);
        Check(queen.boss!=null&&restored.Units.Values.Any(m=>m.getId()==29002&&m.Body!.Invulnerable),"larva");
        queen.boss!.setCurrentHpMp(100,0);restored.Run(4000);
        Check(restored.Casts.Any(c=>c.Target==queen.boss&&c.Spell.Id==4020),"nurse heal");
        p.Position=new(53504,21248,-5486);
        var orfen=new Orfen{Scene=restored};orfen.Initialize();restored.Run(5000);
        Check(orfen.boss!=null&&restored.Units.Values.Count(m=>m.getId()==29016)==4,"orfen guards");
        orfen.boss!.setCurrentHpMp(10,1);orfen.onAttack(orfen.boss,p,1,false,null);
        Check(orfen.boss.getX()==43728,"orfen retreat");
        var etis=new EtisVanEtina{Scene=restored};var ph=new EtisVanEtinaPhantom{Scene=restored};
        var host=restored.Spawn(18949,p.Position,false,0);etis.onSpawn(host);host.setCurrentHpMp(10,1);restored.Run(10000);
        var real=host.Etis!.Real!;var fake=host.Etis.Fake!;
        Check(real?.Body!=null&&fake?.Body!=null,"phantom pair");ph.onSpawn(fake!);restored.Run(11000);
        Check(fake!.Body!.Invulnerable,"petrify");ph.onKill(real!,p,false);Check(fake.Removed,"false phantom cleanup");
        restored.Run(15000);Check(host.Etis.Real!=null&&host.Etis.Real!=real,"phantom replacement");
        var next=host.Etis.Real!;etis.onKill(host,p,false);Check(next.Removed,"Etis cleanup");
        var secret=new SecretArea{Scene=restored};var ginby=new Npc(32566);
        Check(secret.onEvent("enter",ginby,p)=="32566-01.html"&&p.World?.getTemplateId()==117,"Ginby entry");
        var priest=p.World!.getNpcs().Single();
        Check(secret.onEvent("exit",priest,p)=="32567-01.html"&&p.World==null&&priest.Removed,"Lelrikia exit");
        secret.onEvent("enter",ginby,p);p.setInstanceById(0);Check(restored.World==null,"Q10270 exit");
        secret.onEvent("enter",ginby,p);restored.Now+=900000;Check(p.World!.Tick()&&p.World==null,"secret area timeout");
        Console.WriteLine("PASS SecretArea entry, exit, Q10270 cleanup and timeout");
        Console.WriteLine("PASS Etis transformation, petrify, phantom replacement and cleanup");
        Console.WriteLine("PASS Core alert, cubes, cooldown, Queen Ant larva, nurse cast and Orfen retreat");
    }
}
