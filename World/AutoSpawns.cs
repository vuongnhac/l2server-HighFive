using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>NPCs that come and go by themselves, at places from a list (Java AutoSpawnHandler).</summary>
internal sealed class AutoSpawn
{
    const long FIRST=30000,HOUR=3600000;
    internal readonly int Id;
    readonly int count;readonly long first,again,stay;readonly bool random,announced;
    readonly Location[] places;
    readonly List<Npc> out_=[];
    ScheduledFuture? next;int last=-1;
    internal bool Active {get;private set;}
    internal AutoSpawn(string[] f)
    {
        static long Or(string v,long usual)=>long.Parse(v) is >=0 and var given?given:usual;
        Id=int.Parse(f[1]);count=int.Parse(f[2]);first=Or(f[3],FIRST);again=Or(f[4],HOUR);stay=Or(f[5],HOUR);announced=f[6]=="true";random=f[7]=="true";
        places=[..f[8].Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(p=>p.Split(',').Select(int.Parse).ToArray()).Select(v=>new Location(v[0],v[1],v[2],v[3]))];
    }
    internal IReadOnlyList<Npc> Standing=>out_;
    /// <summary>Milliseconds until the next one comes.</summary>
    internal long Wait=>next is {} n?n.getDelay(TimeUnit.MILLISECONDS):0;
    /// <summary>Starts or ends the coming and going. Asking again for what is already so changes nothing.</summary>
    internal void Set(bool on)
    {
        if(Active==on)return;
        Active=on;next?.cancel(false);next=null;
        if(!on){Leave();return;}
        next=stay>0?ThreadPool.scheduleAtFixedRate(Come,first,again):ThreadPool.schedule(Come,first);
    }
    void Leave(){foreach(var n in out_)n.deleteMe();out_.Clear();}
    void Come()
    {
        if(!Active||places.Length==0)return;
        int at=random?Rnd.get(places.Length):last+1==places.Length?0:last+1;last=at;
        Npc? npc=null;
        for(int i=0;i<count;i++)
        {
            var p=places[at];int spread=count>1?50:0;
            npc=WorldScript.addSpawn(Id,p.getX()+(spread>0?Rnd.get(spread):0),p.getY()+(spread>0?Rnd.get(spread):0),p.getZ(),p.getHeading()==-1?0:p.getHeading());
            if(npc!=null)out_.Add(npc);
        }
        if(npc==null)return;
        // Two of a kind do not share a place.
        for(int tries=0;random&&tries<places.Length&&GameWorld.Current.Within(npc,5).Any(o=>o is Npc);tries++)npc.teleToLocation(places[Rnd.get(places.Length)]);
        if(announced&&NpcConfig.ANNOUNCE_MAMMON_SPAWN)World.broadcastToAllOnlinePlayers($"The {npc.getName()} has spawned near {MapRegionData.getInstance().getClosestTownName(npc)}!");
        if(stay>0)ThreadPool.schedule(Leave,stay-1000);
    }
}
internal sealed class AutoSpawns
{
    internal static AutoSpawns Own=>GameWorld.Current.Service<AutoSpawns>();
    const int MERCHANT=31113,SMITH=31126,ORATOR=31094,PREACHER=31093,LILITH=25283,ANAKIM=25286,DAWN_CREST=31170,DUSK_CREST=31171;
    static readonly HashSet<int> governed=[MERCHANT,SMITH,ORATOR,PREACHER,LILITH,ANAKIM,DAWN_CREST,DUSK_CREST];
    static readonly Lazy<string[][]> rows=new(()=>[..File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Data","autospawns.tsv")).Where(l=>l.Length>0).Select(l=>l.Split('\t'))]);
    internal static IEnumerable<int> Kinds=>rows.Value.Select(r=>int.Parse(r[1])).Distinct();
    readonly AutoSpawn[] all=[..rows.Value.Select(r=>new AutoSpawn(r))];
    internal AutoSpawn? Of(int npc)=>all.FirstOrDefault(s=>s.Id==npc);
    internal IEnumerable<AutoSpawn> Everything=>all;
    internal void Open(){foreach(var s in all)if(!governed.Contains(s.Id))s.Set(true);Govern();}
    internal void Close(){foreach(var s in all)s.Set(false);}
    /// <summary>Who may stand in the world depends on who holds the seals (SevenSigns.spawnSevenSignsNPC).</summary>
    internal void Govern()
    {
        var signs=GameWorld.Current.Signs;bool decided=signs.isSealValidationPeriod()||signs.isCompResultsPeriod();int winner=signs.getCabalHighestScore();
        bool Holds(int seal)=>decided&&winner!=0&&signs.getSealOwner(seal)==winner;
        bool gnosis=Holds(HighFiveQuests.SevenSigns.SEAL_GNOSIS),avarice=Holds(HighFiveQuests.SevenSigns.SEAL_AVARICE),dawn=avarice&&winner==HighFiveQuests.SevenSigns.CABAL_DAWN,dusk=avarice&&!dawn;
        foreach(var s in all)
            if(governed.Contains(s.Id))s.Set(s.Id switch{SMITH or ORATOR or PREACHER=>gnosis,MERCHANT=>avarice,LILITH or DAWN_CREST=>dawn,_=>dusk});
    }
}
