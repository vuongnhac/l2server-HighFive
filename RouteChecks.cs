using HighFiveQuests;
internal static class RouteChecks
{
    static void Check(bool ok,string reason){if(!ok)throw new InvalidDataException(reason);}
    public static void Run()
    {
        Check(Quest.All.Length>0&&QuestMasterHandler.Failed.Count==0,"quest registration");
        Console.WriteLine($"PASS quest registry {Quest.All.Length} active, {QuestMasterHandler.Missing.Count} unavailable");
        var a=new Player(new Progress{Noble=true,Xp=Realm.Data.ExpForLevel(80)},0,90);
        var b=new Player(new Progress{Noble=true,Xp=a.P.Xp},0,91);
        foreach(var actor in new[]{a,b})
        {
            foreach(int id in new[]{551,552,553})actor.P.Stages[id]=1;
            new QuestState(Quest.All.Single(q=>q.Name.StartsWith("Q00551_")),actor).setMemoState(1);
        }
        for(int i=0;i<5;i++)
        {
            var match=new OlympiadMatch(a,b,CompetitionType.CLASSED);
            Check(match.Finish(a)&&!match.Finish(a),"duplicate Olympiad result");
        }
        foreach(var actor in new[]{a,b})
            Check(actor.P.Bag.GetValueOrDefault(17238)==1&&actor.P.Bag.GetValueOrDefault(17243)==1,"participation");
        Check(a.P.Bag.GetValueOrDefault(17245)==1&&!b.P.Bag.ContainsKey(17245),"win streak");
        Check(new OlympiadMatch(a,b,CompetitionType.CLASSED).Finish(b)&&a.P.Bag.GetValueOrDefault(17245)==0,"defeat");
        Console.WriteLine("PASS Q551–553 participation, duplicate result, five wins and defeat");
        var player=new Player(new Progress(),0,21);
        var ghost=new Q00021_HiddenTruth();
        player.P.Stages[21]=2;
        ghost.Scene.Estates.Enter(player);
        ghost.onEvent("31524-06.html",new(31524),player);
        var page=ghost.Scene.Units.Values.Single(n=>n.Id==31525);
        long t=0;
        while(!page.getBoolean("ARRIVED")&&t<110000)
        {
            t+=100;
            ghost.Scene.Run(t);
            page.Advance(t);
        }
        Check(page.getBoolean("ARRIVED")&&page.getX()==51891&&page.getY()==-51628,"guide route");
        ghost.Scene.Run(t+14999);
        Check(!page.Removed,"guide timeout early");
        ghost.Scene.Run(t+15000);
        Check(page.Removed,"guide timeout");
        Console.WriteLine("PASS Q21 guide waypoints, arrival event and 15-second departure");
        string root=Directory.CreateTempSubdirectory("realm-clock-").FullName;
        try
        {
            var realm=new Realm(root);
            var water=new Q00610_MagicalPowerOfWaterPart2();
            water.Scene.Globals=realm.Globals;
            long now=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            water.onKill(new(25316),player,false);
            long wait=realm.Globals.getLong("Q00610_respawn")-now;
            Check(wait>=43200000&&wait<=129601000,"respawn window");
            Check(realm.Add("temporary",Guid.NewGuid().ToString("N")[..12]),"realm save");
            var reload=new Realm(root);
            var q=new Q00610_MagicalPowerOfWaterPart2();
            q.Scene.Globals=reload.Globals;
            q.Initialize();
            Check(q.Scene.Units.Count==0,"no totem during cooldown");
            q.Scene.Run(wait+1000);
            Check(q.Scene.Units.Values.Count(n=>n.Id==31560)==1,"delayed totem");
            q.Scene.Run(wait+2000);
            Check(q.Scene.Units.Count==1,"duplicate totem");
            Console.WriteLine("PASS Q610 cooldown persists across realm reload and expires once");
        }
        finally{Directory.Delete(root,true);}
    }
}
