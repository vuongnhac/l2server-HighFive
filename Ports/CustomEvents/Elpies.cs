using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>A hundred elpies overrun a town. Whoever strikes them down within two minutes keeps what they drop. Skills do nothing to them.</summary>
internal sealed class Elpies:GameEvent
{
    const int ELPY=900100,ELPY_AMOUNT=100,EVENT_DURATION_MINUTES=2;
    /// <summary>Item, chance to beat, least and most.</summary>
    static readonly int[][] consumables=[[1540,80,10,15],[1538,60,5,10],[3936,40,5,10],[6387,25,5,10],[22025,15,5,10],[6622,10,1,1],[20034,5,1,1],[20004,1,1,1],[20004,0,1,1]];
    static readonly int[][] crystals=[[1458,80,50,100],[1459,60,40,80],[1460,40,30,60],[1461,20,20,30],[1462,0,10,20]];
    static readonly (string Name,int MinX,int MaxX,int MinY,int MaxY,int Z)[] towns=[("Aden",146558,148341,26622,28560,-2200),("Dion",18564,19200,144377,145782,-3081),("Gludin",-84040,-81420,150257,151175,-3125),
        ("Hunters Village",116094,117141,75776,77072,-2700),("Oren",82048,82940,53240,54126,-1490)];
    bool active;
    readonly HashSet<Npc> elpies=[];
    public Elpies(){addSpawnId(ELPY);addKillId(ELPY);}
    public override void onTimerEvent(string @event,StatSet? @params,Npc? npc,Player? player)
    {
        if(@event=="EVENT_TIME_UP"){Tell("Time is up!");eventStop();}
        else base.onTimerEvent(@event,@params,npc,player);
    }
    internal override bool eventStart(Player? eventMaker)
    {
        if(active)return false;
        active=true;var at=getRandomEntry(towns);const long despawnDelay=EVENT_DURATION_MINUTES*60000L;
        for(int i=0;i<ELPY_AMOUNT;i++)if(addSpawn(ELPY,getRandom(at.MinX,at.MaxX),getRandom(at.MinY,at.MaxY),at.Z,0,true,despawnDelay) is {} elpy)elpies.Add(elpy);
        Tell("*Squeak Squeak*");Tell("Elpy invasion in "+at.Name);Tell("Help us exterminate them!");Tell($"You have {EVENT_DURATION_MINUTES} minutes!");
        startScriptTimer("EVENT_TIME_UP",despawnDelay);return true;
    }
    internal override bool eventStop()
    {
        if(!active)return false;
        active=false;cancelScriptTimer("EVENT_TIME_UP",null,null);
        foreach(var npc in elpies)npc.deleteMe();
        elpies.Clear();Tell("*Squeak Squeak*");Tell("Elpy Event finished!");return true;
    }
    public override void onKill(Npc npc,Player killer,bool isSummon)
    {
        if(!active)return;
        elpies.Remove(npc);Prize(npc,killer,consumables);Prize(npc,killer,crystals);
        if(elpies.Count==0){Tell("All elpies have been killed!");eventStop();}
    }
    public override void onSpawn(Npc npc)=>npc.SkillProof=true;
    static void Prize(Npc npc,Player player,int[][] list)
    {
        int chance=getRandom(100);
        if(Array.Find(list,d=>chance>=d[1]) is {} drop)npc.dropItem(player,drop[0],getRandom(drop[2],drop[3]));
    }
}
