using HighFiveQuests;
internal static class EncounterTimerChecks
{
    static void Check(bool ok,string reason){if(!ok)throw new InvalidDataException(reason);}
    internal static void Run()
    {
        var scene=new ScriptScene();
        var p=new Player(new(),91,900){Session=scene};
        scene.Viewer=p;
        scene.Visible=()=>scene.Units.Values.Select(n=>n.Body!);
        Npc Spawn(int id)=>scene.Spawn(id,new(-45474,247450,-13994),false,0);
        NpcScript Load(string name)
        {
            var script=(NpcScript)Activator.CreateInstance(NpcScript.Dialogs.Single(q=>q.Name==name).GetType(),true)!;
            script.Scene=scene;
            return script;
        }
        var legacy=new LegacyShadowSummoner{Scene=scene};
        var shadow=Spawn(25722);var banquet=Spawn(25731);
        legacy.onCreatureSee(shadow,banquet);
        Check(shadow.Rival==banquet,"legacy shadow NPC target");
        var epidos=Load("Epidos");
        var boss=Spawn(25609);
        epidos.onSpawn(boss);
        for(int i=1;i<=24;i++)scene.Run(10000*i);
        Check(boss.getSpawnedMinions().Count==11&&boss.getSpawnedMinions().All(m=>m.Id==25605),"Epidos minion limit");
        epidos.onKill(boss,p,false);
        Check(scene.Units.Values.Single(n=>n.Id==32376).getX()==-45482,"Epidos exit");
        var tower=Load("BaseTower");
        Check(tower.onTalk(Spawn(32301),p)=="32301-02.htm","Kendal class");
        var mob=Spawn(22363);
        tower.onAggroRangeEnter(mob,p,false);
        Check(scene.Casts.Any(c=>c.Spell.Id==5256),"death word cast");
        p.Effects[5256]=270000;
        tower.onKill(mob,p,false);
        Check(p.QuestDamage(270000)==0,"death word cancellation");
        p.Effects[5256]=270000;
        Check(p.QuestDamage(269999)==0&&p.QuestDamage(270000)>0&&p.QuestDamage(270001)==0,"death word timeout");
        var guzen=Spawn(22362);
        tower.onKill(guzen,p,false);
        guzen.deleteMe();
        Check(scene.getDoor(20260004)?.Open==true,"tower open");
        scene.Run(300000);
        Check(scene.getDoor(20260004)?.Open==false,"tower close");
        var general=Load("GeneralDilios");
        general.onSpawn(Spawn(32549));
        general.onSpawn(Spawn(32619));
        scene.Run(360000);
        var messages=scene.Out.Count;
        scene.Run(363400);scene.Run(364900);scene.Run(366400);
        Check(scene.Out.Count==messages+3,"Dilios guard animation");
        var prison=Load("Amaskari");
        var master=Spawn(22449);
        var captive=Spawn(22450);
        captive.Body!.Home=captive.Body.Home with{Leader=master.getObjectId()};
        master.Body!.PainLevel=3;
        prison.onKill(captive,p,false);
        Check(master.Body.Invulnerable,"prisoner shield");
        scene.Run(376400);
        Check(!master.Body.Invulnerable,"prisoner shield expiry");
        Console.WriteLine("PASS Epidos waves and exit, BaseTower class, death timer and doors, Dilios guards, Amaskari shield");
        var farm=new FeedableBeasts{Scene=scene};
        var quest=new Q00655_AGrandPlanForTamingWildBeasts{Scene=scene};
        var messenger=Spawn(35627);
        p.Guild=new Clan{Id=1,Founder=900,Level=4};
        p.Guild.Online[900]=p;
        p.Position=messenger.getLocation();
        scene.Estates.BeastSiegeAt=0;
        Check(quest.onTalk(messenger,p)=="35627-02.htm","closed registration");
        scene.Estates.BeastSiegeAt=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+3600000;
        Check(quest.onTalk(messenger,p)=="35627-01.htm"&&quest.onEvent("ACCEPT",messenger,p)=="35627-06.htm","beast entry");
        var wild=Spawn(21451);
        farm.onSkillSee(wild,p,new(2188,1),[wild],false);
        Check(wild.Removed&&scene.Units.Values.Any(n=>n.Id is >=21452 and <=21455),"golden spice");
        for(int i=0;i<11;i++)farm.Grow(Spawn(21460),p,16017,2188);
        Check(scene.Units.Values.Count(n=>n.Id==16017&&!n.Removed)==1,"one trained pet");
        Check(p.P.Bag.GetValueOrDefault(8084)==10,"crystal limit");
        Check(quest.onTalk(messenger,p)=="35627-10.htm"&&quest.onTalk(messenger,p)=="35627-09.htm"&&p.P.Bag.GetValueOrDefault(8293)==1,"license exchange");
        scene.Estates.BeastSiegeAt=0;
        Check(quest.onTalk(messenger,p)=="35627-07.htm"&&p.P.Bag.GetValueOrDefault(8293)==0,"license expiration");
        Console.WriteLine("PASS Q655 registration, Beast Farm feeding, one trained pet, crystal limit, license and expiry");
    }
}
