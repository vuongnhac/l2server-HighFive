using System.Xml.Linq;
using HighFiveQuests;
using Inner=HighFiveQuests.Party;
namespace HighFiveWorld;

/// <summary>One room of the rift between the worlds.</summary>
internal sealed class RiftRoom
{
    internal readonly int Area,Number;internal readonly bool Boss;internal readonly Location Entrance;
    readonly int left,right,low,high,floor,ceiling;
    readonly SpawnPoint[] points;
    internal bool Taken;
    internal RiftRoom(string[] f,XElement? foes)
    {
        int[] v=[..f.Select(int.Parse)];(Area,Number,left,right,low,high,floor,ceiling)=(v[0],v[1],v[2],v[3],v[4],v[5],v[6],v[7]);Entrance=new(v[8],v[9],v[10]);Boss=v[11]!=0;
        points=[..(foes?.Elements("spawn")??[]).SelectMany(s=>Enumerable.Range(0,(int)s.Attribute("count")!).Select(_=>
        {
            var p=new SpawnPoint((int)s.Attribute("mobId")!);p.setAmount(1);p.setRespawnDelay((int)s.Attribute("delay")!);p.stopRespawn();return p;
        }))];
    }
    internal bool Holds(WorldObject o)=>o.X>=left&&o.X<=right&&o.Y>=low&&o.Y<=high&&o.Z>=floor&&o.Z<=ceiling;
    internal void Fill()
    {
        foreach(var p in points)
        {
            p.setXYZ(Rnd.get(left+128,right-128),Rnd.get(low+128,high-128),Entrance.getZ());p.setHeading(Rnd.get(65536));
            SpawnTable.getInstance().addSpawn(p);p.startRespawn();p.init();
        }
    }
    internal void Clear()
    {
        Taken=false;foreach(var p in points){p.stopRespawn();foreach(var n in p.getSpawnedNpcs())n.deleteMe();SpawnTable.getInstance().removeSpawn(p);}
    }
    internal IEnumerable<Npc> Foes=>points.SelectMany(p=>p.getSpawnedNpcs()).Where(n=>n.Present);
}
/// <summary>A party on its way through the rooms of one area (Java DimensionalRift).</summary>
internal sealed class RiftJourney
{
    const string QUEST="Q00635_IntoTheDimensionalRift";
    readonly Inner party;readonly int area;readonly HashSet<int> seen=[];readonly HashSet<int> fallen=[];
    int jumps=1;bool over;ScheduledFuture? leave,quake,fill;
    internal RiftRoom Room {get;private set;}
    internal int Jumps=>jumps;
    internal RiftJourney(Inner party,int area)
    {
        this.party=party;this.area=area;var free=Rift.Free(area);Room=free[Rnd.get(free.Length)];Room.Taken=true;party.Rift=this;
        foreach(var p in People){if(p.Q.getQuestState(QUEST)is not {} q||!q.isStarted())Quest.All.FirstOrDefault(x=>x.Name==QUEST)?.getQuestState(p.Q,true)?.startQuest();p.teleToLocation(Room.Entrance);}
        Settle(false);
    }
    Player[] People=>[..party.Members.Select(m=>GameWorld.Current.Of(m)).OfType<Player>()];
    static int Most=>GeneralConfig.RIFT_MAX_JUMPS is >=1 and <=8 and var n?n:4;
    void Settle(bool boss)
    {
        leave?.cancel(false);quake?.cancel(false);fill?.cancel(false);
        var room=Room;fill=ThreadPool.schedule(()=>{if(!over&&Room==room)room.Fill();},GeneralConfig.RIFT_SPAWN_DELAY);
        long stay=(long)(Rnd.get(GeneralConfig.RIFT_AUTO_JUMPS_TIME_MIN,GeneralConfig.RIFT_AUTO_JUMPS_TIME_MAX)*1000*(boss?GeneralConfig.RIFT_BOSS_ROOM_TIME_MUTIPLY:1));
        quake=ThreadPool.schedule(()=>{foreach(var p in People)p.sendPacket(new Earthquake(p.X,p.Y,p.Z,65,9));},Math.Max(0,stay-7000));
        leave=ThreadPool.schedule(()=>{if(jumps<Most&&party.Members.Count>fallen.Count)Jump();else Disband();},stay);
    }
    /// <summary>On to a free room, if possible one not seen yet.</summary>
    void Jump()
    {
        jumps++;seen.Add(Room.Number);Room.Clear();
        var free=Rift.Free(area);var fresh=free.Where(r=>!seen.Contains(r.Number)).ToArray();if(fresh.Length>0)free=fresh;
        Room=free[Rnd.get(free.Length)];Room.Taken=true;foreach(var p in People)p.teleToLocation(Room.Entrance);
        Settle(Room.Boss);
    }
    /// <summary>The chance card: the leader asks for another room before the time is up.</summary>
    internal void Change(Player p,Npc n)
    {
        if(!party.isLeader(p.Q))Rift.Page(p,n,"NotPartyLeader");else if(jumps>=Most)Rift.Page(p,n,"AlreadyTeleported");else Jump();
    }
    internal void GiveUp(Player p,Npc n){if(!party.isLeader(p.Q))Rift.Page(p,n,"NotPartyLeader");else Disband();}
    /// <summary>Back to the waiting room, all of them and whoever has just left the party.</summary>
    internal void Disband(Player? gone=null)
    {
        if(over)return;
        over=true;party.Rift=null;leave?.cancel(false);quake?.cancel(false);fill?.cancel(false);Room.Clear();
        foreach(var p in People.Append(gone).OfType<Player>().Distinct())
        {
            if(p.Leaving)continue;
            Rift.Wait(p);if(p.Q.getQuestState(QUEST) is {} q&&q.isCond(1))q.exitQuest(true,true);
        }
    }
    internal void Died(Player p)=>fallen.Add(p.ObjectId);
    internal void Rose(Player p){if(!Rift.Waiting(p))fallen.Remove(p.ObjectId);}
}
/// <summary>The rift between the worlds: six areas of nine rooms (Java DimensionalRiftManager).</summary>
internal sealed class Rift
{
    const int FRAGMENT=7079;
    static Rift Own=>GameWorld.Current.Service<Rift>();
    readonly RiftRoom[] rooms;readonly RiftRoom hall,all;
    public Rift()
    {
        var foes=XElement.Load(DataFile.At("DimensionalRift.xml")).Elements("area").SelectMany(a=>a.Elements("room").Select(r=>(Key:((int)a.Attribute("type")!,(int)r.Attribute("id")!),Room:r))).ToDictionary(r=>r.Key,r=>r.Room);
        var every=File.ReadLines(DataFile.At("rift_rooms.tsv")).Where(l=>l.Length>0).Select(l=>l.Split('\t')).Select(f=>new RiftRoom(f,foes.GetValueOrDefault((int.Parse(f[0]),int.Parse(f[1]))))).ToArray();
        hall=every.First(r=>r is {Area:0,Number:0});all=every.First(r=>r is {Area:0,Number:1});rooms=[..every.Where(r=>r.Area>0)];
    }
    internal static RiftRoom[] Of(int area)=>[..Own.rooms.Where(r=>r.Area==area)];
    internal static RiftRoom[] Free(int area)=>[..Own.rooms.Where(r=>r.Area==area&&!r.Taken)];
    internal static bool Waiting(Player p)=>Own.hall.Holds(p);
    internal static void Wait(Player p)=>p.teleToLocation(Own.hall.Entrance);
    /// <summary>Whoever left the game inside the rift comes back in front of it.</summary>
    internal static void Entered(Player p){if(Own.all.Holds(p)&&!Waiting(p))Wait(p);}
    internal static RiftJourney? Journey(Player p)=>p.Q.Group?.Rift;
    internal static void Page(Player p,Npc n,string name,int count=0)
    {
        var html=new NpcHtmlMessage(n.ObjectId);html.setFile(p,"data/html/seven_signs/rift/"+name+".htm");html.replace("%npc_name%",n.getName());html.replace("%count%",count);html.replace("%objectId%",n.ObjectId);p.sendPacket(html);
    }
    static int Cost(int area)=>area switch{1=>GeneralConfig.RIFT_ENTER_COST_RECRUIT,2=>GeneralConfig.RIFT_ENTER_COST_SOLDIER,3=>GeneralConfig.RIFT_ENTER_COST_OFFICER,4=>GeneralConfig.RIFT_ENTER_COST_CAPTAIN,5=>GeneralConfig.RIFT_ENTER_COST_COMMANDER,_=>GeneralConfig.RIFT_ENTER_COST_HERO};
    /// <summary>Somebody without a journey asks the guardian inside for one.</summary>
    static void Cheat(Player p,Npc n)
    {
        Page(p,n,"Cheater");if(!p.isGM())Penalties.Illegal(p,$"Warning!! Character {p.getName()} tried to cheat in dimensional rift.");
    }
    internal static bool Run(Player p,Npc n,string verb,string rest)
    {
        if(verb!="enterrift")
        {
            if(Journey(p) is not {} on)Cheat(p,n);else if(verb=="changeriftroom")on.Change(p,n);else on.GiveUp(p,n);
            return true;
        }
        if(!int.TryParse(rest,out int area)||area is <1 or >6)return false;
        Start(p,n,area);return true;
    }
    static void Start(Player p,Npc n,int area)
    {
        if(p.Q.Group is not {} party){Page(p,n,"NoParty");return;}
        if(!party.isLeader(p.Q)){Page(p,n,"NotPartyLeader");return;}
        if(party.Rift!=null){Cheat(p,n);return;}
        if(party.Members.Count<GeneralConfig.RIFT_MIN_PARTY_SIZE){Page(p,n,"SmallParty",GeneralConfig.RIFT_MIN_PARTY_SIZE);return;}
        // One room always stays free, so that everybody can go on.
        if(Free(area).Length<2){p.sendMessage("Rift is full. Try later.");return;}
        var all=p.getParty()!.getMembers();if(all.Any(m=>!Waiting(m))){Page(p,n,"NotInWaitingRoom");return;}
        int cost=Cost(area);if(all.Any(m=>m.P.Bag.GetValueOrDefault(FRAGMENT)<cost)){Page(p,n,"NoFragments",cost);return;}
        foreach(var m in all)m.destroyItemByItemId(ItemProcessType.FEE,FRAGMENT,cost,null,false);
        _=new RiftJourney(party,area);
    }
}
