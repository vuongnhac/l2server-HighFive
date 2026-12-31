using HighFiveQuests;
internal static class BufferChecks
{
    static void Check(bool ok,string msg){if(!ok)throw new InvalidDataException(msg);}
    public static void Run()
    {
        var p=new Player(new(),0,1){Position=new(0,0,0)};
        var friend=new Player(new(),0,2){Position=new(200,0,0)};
        var outsider=new Player(new(),0,3){Position=new(0,0,0)};
        var scene=new ScriptScene{Viewer=p};
        scene.Estates.Enter(p);scene.Estates.Enter(friend);scene.Estates.Enter(outsider);
        p.Group=friend.Group=new Party(p,0);p.Group.Members.Add(friend);
        var script=new NpcBuffers{Scene=scene};
        p.P.Grant(20868,2);
        Check(script.Use(p,20868)&&!script.Use(p,20868)&&p.P.Bag[20868]==1,"item cooldown");
        var n=scene.Units.Values.Single();
        script.onSpawn(n);script.onSpawn(n);
        scene.Run(999);
        Check(p.Auras.Level(22118,999)==0,"initial delay");
        scene.Run(1000);
        Check(p.Auras.Level(22118,1000)==1&&friend.Auras.Level(22118,1000)==1&&outsider.Auras.Level(22118,1000)==0,"friends and range");
        Check(p.Auras.Modify("regHp",100,1000)==140,"warmth stat");
        friend.Position=new(201,0,0);
        scene.Run(26000);
        Check(friend.Auras.Level(22118,26000)==0&&p.Auras.Level(22118,26000)==1,"refresh and expiry");
        n.deleteMe();scene.Run(51000);
        Check(p.Auras.Level(22118,51000)==0,"despawn");
        foreach(var data in NpcBuffersData.Buffers.Values)
            foreach(var effect in data.Skills)Check(effect.Delay>0&&NpcBuffersData.Skills.ContainsKey(effect.Spell.Id),"skill table");
        Console.WriteLine($"PASS {NpcBuffersData.Buffers.Count} NPC buffer definitions, cooldown, friend selection, range 200/201, refresh and despawn");
        var s=new ScriptScene{Viewer=p};
        s.Visible=()=>s.Units.Values.Select(v=>v.Body!);
        Npc Unit(int id,int x=0)=>s.Spawn(id,new(x,0,0),false,0);
        NpcScript Load(string name)
        {
            var ai=(NpcScript)Activator.CreateInstance(NpcScript.Dialogs.Single(x=>x.Name==name).GetType(),true)!;
            ai.Scene=s;
            return ai;
        }
        var gate=Load("AltarGatekeeper");
        var keeper=Unit(32051);
        gate.onSpawn(keeper);gate.onSpawn(keeper);
        Check(s.Out.Count==1,"altar announcement cooldown");
        var commander=Unit(20767);
        var ai=Load("TimakOrcTroopLeader");
        for(int i=0;i<64;i++)ai.onAttack(commander,p,1,false);
        Check(commander.getSpawnedMinions().Select(m=>m.Id).Order().SequenceEqual(new[]{20768,20769,20770}),"Timak private group");
        var core=Unit(32331);
        var naia=Unit(18484,900);
        Unit(18484,901);
        var beam=Load("HellboundCore");
        beam.onSpawn(core);beam.onSpawn(naia);
        s.Run(10000);
        Check(s.Casts.Count(c=>c.Spell.Id==5493)==1&&!naia.Body!.RandomWalking,"Naia beam radius");
        s.Hellbound.setLevel(7);
        s.Run(20000);
        Check(s.Casts.Count(c=>c.Spell.Id==5493)==1,"Naia level gate");
        var pet=Unit(14870);
        p.Summon=pet;pet.Owner=p;
        p.P.Form=258;p.P.FormExpiry=DateTimeOffset.UtcNow.ToUnixTimeSeconds()+600;
        Load("DivineBeast").onSpawn(pet);
        s.Run(22000);Check(p.hasSummon(),"valid divine form");
        p.P.Form=0;s.Run(24000);Check(!p.hasSummon()&&pet.Removed,"invalid divine form");
        var flags=new StatSet(System.Xml.Linq.XElement.Parse("<parameters><param name='disableRandomWalk' value='true'/><param name='disableRandomAnimation' value='true'/></parameters>"));
        var body=commander.Body!;
        body.Home=body.Home with{Parameters=flags};
        NoRandomActivity.OnSpawn(body);
        Check(!body.RandomAnimation&&!body.RandomWalking,"spawn settings");
        Console.WriteLine("PASS Altar cooldown, Timak minions, Naia range and level, Divine Beast transformation, spawn settings");
        Check(HellboundSpawns.Entries.Length==598,"Hellbound spawn definitions");
        var restricted=HellboundSpawns.Entries.First(x=>x.Min==6&&x.Max==6);
        var home=restricted.Home;
        var hero=new Hero(1,"Visitor",0,0,0,0,0,home.X,home.Y,home.Z);
        foreach(int level in new[]{0,5,6,7})Check(HellboundSpawns.Near(hero,level).Contains(home)==(level==6),"Hellbound eligibility "+level);
        Check(restricted.Home.Delay>=0,"Hellbound respawn");
        s.Out.Clear();
        s.Hellbound.setLevel(5);s.UpdateIsland();
        Check(s.getDoor(19250001)?.Open==true&&s.getDoor(20250001)?.Open==false,"island gate 5");
        Check(s.Out.Count==0,"remote door packets");
        p.Position=new(-28564,249888,-3505);s.UpdateIsland();
        Check(s.Out.Count>=2,"local door packets");
        s.Out.Clear();s.UpdateIsland();Check(s.Out.Count==0,"no duplicate door packets");
        s.Hellbound.setLevel(9);s.UpdateIsland();
        Check(s.getDoor(20250001)?.Open==true&&s.getDoor(20250002)?.Open==true,"island gate 9");
        s.Hellbound.setLevel(1);s.UpdateIsland();
        Check(s.getDoor(20250002)?.Open==false,"island downgrade");
        Console.WriteLine("PASS 598 Hellbound spawns and island door thresholds");
    }
}
