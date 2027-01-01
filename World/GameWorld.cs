using System.Reflection;
using System.Text.Json;
using HighFiveQuests;
using static Wire;
namespace HighFiveWorld;

internal sealed class ScheduledFuture(Action run,long due,long every,long order)
{
    internal readonly Action Run=run;
    internal long Due=due;
    internal readonly long Every=every,Order=order;
    internal bool Cancelled,Finished;
    public bool cancel(bool interrupt){bool was=!Cancelled&&!Finished;Cancelled=true;return was;}
    public bool isDone()=>Finished||Cancelled;
    public bool isCancelled()=>Cancelled;
    public long getDelay(object unit)=>Math.Max(0,Due-GameWorld.Now);
}
internal enum TimeUnit {MILLISECONDS,SECONDS}
/// <summary>Java's thread pool, run on the single realm clock so scripts never overlap.</summary>
internal static class ThreadPool
{
    public static ScheduledFuture schedule(Action run,long delay)=>GameWorld.Current.Schedule(run,delay,0);
    public static ScheduledFuture scheduleAtFixedRate(Action run,long delay,long period)=>GameWorld.Current.Schedule(run,delay,Math.Max(1,period));
    public static void execute(Action run)=>GameWorld.Current.Schedule(run,0,0);
}
/// <summary>State the shared world keeps across restarts.</summary>
internal sealed class WorldSave
{
    public Dictionary<string,string> Variables {get;set;}=[];
    public Dictionary<int,BossRecord> Bosses {get;set;}=[];
    public Dictionary<int,List<int>> Lairs {get;set;}=[];
    public Dictionary<int,Dictionary<int,long>> Reenter {get;set;}=[];
    public Dictionary<int,long> RaidRespawn {get;set;}=[];
    public Dictionary<int,CastleRecord> Castles {get;set;}=[];
    public Dictionary<int,FortRecord> Forts {get;set;}=[];
    public Dictionary<int,HallRecord> Halls {get;set;}=[];
    public List<HallAuction> HallAuctions {get;set;}=[];
    public ManorRecord? Manor {get;set;}
    /// <summary>What lies on the ground, when it is to outlast a restart.</summary>
    public List<GroundRecord> Ground {get;set;}=[];
    public Dictionary<int,int> SwordTreasury {get;set;}=[];

    /// <summary>Names pets already carry, by the kind of their collar.</summary>
    public HashSet<string> PetNames {get;set;}=[];
    public HighFiveQuests.SignsRecord Signs {get;set;}=new();
    /// <summary>The holders of the cursed swords.</summary>
    public List<CurseRecord> Curses {get;set;}=[];
    public List<Letter> Mail {get;set;}=[];
    public int LastMail {get;set;}
    public FishingRecord Fishing {get;set;}=new();
    public Dictionary<string,int> TerritoryPoints {get;set;}=[];
    public OlympiadRecord Olympiad {get;set;}=new();
    public BoardArchive Boards {get;set;}=new();
    public List<PenaltyRecord> Penalties {get;set;}=[];
    public List<FeedbackRecord> Feedback {get;set;}=[];
    public List<NoticeLine> Announcements {get;set;}=[];
    public List<CoupleRecord> Couples {get;set;}=[];
    /// <summary>Stores and hunters whose player has left.</summary>
    public List<TraderRecord> OfflineTraders {get;set;}=[];
    public List<HunterRecord> OfflineHunters {get;set;}=[];
    /// <summary>Until when an account or character has better rates, in unix milliseconds.</summary>
    public Dictionary<string,long> Premium {get;set;}=[];
    /// <summary>Gear whose look an account or character may use.</summary>
    public Dictionary<string,HashSet<int>> Looks {get;set;}=[];
    /// <summary>Who was reported as a bot, by whom and when.</summary>
    public Dictionary<int,Dictionary<int,long>> BotReports {get;set;}=[];
    /// <summary>NPCs the staff placed for good.</summary>
    public List<PlacedNpc> Placed {get;set;}=[];
    /// <summary>Points for raid bosses, by character and boss.</summary>
    public Dictionary<int,Dictionary<int,int>> RaidPoints {get;set;}=[];
    public List<ItemAuctionRecord> ItemAuctions {get;set;}=[];
    public int LastItemAuction {get;set;}
    public List<LotteryRound> Lottery {get;set;}=[];
    public RaceRecord Races {get;set;}=new();
    public PitRecord Coliseum {get;set;}=new();
    /// <summary>Points of the shop, by account, and what each character bought there, the latest last.</summary>
    public Dictionary<string,long> GamePoints {get;set;}=[];
    public Dictionary<int,List<int>> Purchases {get;set;}=[];
}
/// <summary>
/// The part of the game every connected player shares: script NPCs, bosses, instances, zones and timers.
/// All calls happen under the realm gate.
/// </summary>
internal sealed class GameWorld
{
    public static GameWorld Current {get;private set;}=null!;
    public static long Now=>Current?.now??Environment.TickCount64;
    public static long Millis=>Current==null?DateTimeOffset.UtcNow.ToUnixTimeMilliseconds():Current.epoch+Current.now;
    const int SightRange=2600;
    long now,epoch,order;
    internal readonly long Started;
    internal readonly Realm? Realm;
    internal readonly WorldSave Save;
    internal readonly HighFiveQuests.ClanRegistry Clans;
    internal readonly HighFiveQuests.ScriptGlobals Globals;
    internal readonly HighFiveQuests.SevenSigns Signs;
    internal readonly HighFiveQuests.SeedOfInfinity Infinity;
    readonly PriorityQueue<ScheduledFuture,(long,long)> tasks=new();
    readonly Dictionary<(int,int),HashSet<WorldObject>> cells=[];
    readonly Dictionary<WorldObject,(int,int)> placed=[];
    internal readonly Dictionary<int,WorldObject> Objects=[];
    readonly Dictionary<HighFiveQuests.Player,Player> players=[];
    internal readonly Dictionary<string,WorldScript> Scripts=[];
    internal readonly ScriptEvents Events=new();
    internal readonly ListenerContainer Players=new(),Creatures=new(),Global=new();
    internal readonly Dictionary<Type,object> Services=[];
    internal bool SaveRequested;
    /// <summary>Ends the server with this exit code. Set by the server that runs this world.</summary>
    internal Action<int>? Stop;
    int nextId=0x60000000;
    long nextRegen,nextSight,nextPost,nextWatch;

    internal T Service<T>() where T:class,new()
    {
        if(!Services.TryGetValue(typeof(T),out var s))Services[typeof(T)]=s=new T();
        return (T)s;
    }
    /// <param name="start">First clock value. The server passes Environment.TickCount64.</param>
    internal GameWorld(long start,long unixMillis,WorldSave? save=null,Realm? realm=null)
    {
        now=start;epoch=unixMillis-start;Started=start;Save=save??new();Realm=realm;
        Clans=realm?.Clans??new();Globals=realm?.Globals??new();Signs=realm?.Signs??new();Infinity=realm?.Seed??new();
        Signs.Continue(Save.Signs);
        Current=this;
    }
    /// <summary>Creates every shared script once and brings its NPCs into the world.</summary>
    internal GameWorld Start(Func<Type,bool>? only=null)
    {
        Current=this;
        foreach(var type in ScriptTypes.Where(t=>only==null?(GeneralConfig.ENABLE_BLOCK_CHECKER_EVENT||t!=typeof(HandysBlockCheckerEvent))&&!DevelopmentConfig.NO_QUESTS:only(t)))
        {
            WorldScript.Raise(type,s=>Scripts[s.getName()]=s);
        }
        foreach(var s in Scripts.Values.ToArray())s.Rise();
        if(only==null)foreach(var fort in FortManager.getInstance().getForts())foreach(int id in fort.Staff)Events.Claim(id);
        // Shops, warehouses, trainers and gatekeepers answer to everyone, so they stand in the shared world too.
        if(only==null)
        {
            foreach(var type in Zone.Types.Values.Where(t=>Stewards.Kinds.Contains(t.Kind)||t.Kind is "Merchant" or SchemeBuffer.KIND or "Warehouse" or "Fisherman" or "PetManager" or "Teleporter" or "Trainer" or "Artefact" or "OlympiadManager" or "BroadcastingTower" or "DawnPriest" or "DuskPriest" or "SignsPriest" or "FestivalGuide" or "DungeonGatekeeper" or "RaceManager" or "UCManager" or "UCHelper" or "KrateisCubeManager" or "KrateisMatchManager"))Events.Claim(type.Id);
            foreach(int id in Henna.Artists)Events.Claim(id);
            foreach(int id in ItemAuctions.Own.Brokers)Events.Claim(id);Service<Daily>();
        }
        // Everything that can be fought stands there for all to see, with the treasures and the guards.
        if(only==null)foreach(var type in Zone.Types.Values.Where(t=>t.Kind is "Monster" or "FestivalMonster" or "RiftInvader" or "RaidBoss" or "GrandBoss" or "Chest" or "FriendlyMob" or "Guard"))Events.Claim(type.Id);
        // Escorts are spawned by their leader, so a script for the escort needs the leader here too.
        foreach(var type in Zone.Types.Values)if(!Events.Claimed.Contains(type.Id)&&type.Packs.Values.Any(p=>p.Any(m=>Events.Claimed.Contains(m.Id))))Events.Claim(type.Id);
        // Kinds that stand somewhere only when the settings ask for them.
        if(only==null&&FakePlayersConfig.FAKE_PLAYERS_ENABLED)foreach(var type in Zone.Types.Values.Where(t=>t.Look!=null))Events.Claim(type.Id);
        if(!DevelopmentConfig.NO_SPAWNS)SpawnData.getInstance().Populate();
        Service<DayAndNight>().Open();
        Service<IslandPopulation>().Open();
        if(only==null)foreach(var fort in FortManager.getInstance().getForts())fort.Populate();
        StaticObjectData.getInstance();
        if(only==null)Service<Vessels>().OpenFerries();
        if(only==null)foreach(var castle in CastleManager.getInstance().getCastles())castle.getSiege().Plan();
        if(only==null)DoorData.getInstance().OpenAll();
        if(only==null){ClanHallTable.getInstance().Open();HallAuctions.Own.Open();}
        if(only==null)FenceData.getInstance().Load();
        // Should the server break down, characters come back as they were at most this long ago.
        if(only==null&&GeneralConfig.CHAR_DATA_STORE_INTERVAL>0)ThreadPool.scheduleAtFixedRate(()=>{foreach(var p in Everyone)Keepsakes.Store(p);},GeneralConfig.CHAR_DATA_STORE_INTERVAL,GeneralConfig.CHAR_DATA_STORE_INTERVAL);
        if(only==null&&OlympiadConfig.OLYMPIAD_ENABLED)Service<Olympiad>().Open();
        foreach(var one in Save.Placed)Guard(()=>Placing.Raise(one));
        Guard(GroundKeeper.Open);
        if(only==null){Service<SignsKeeper>().Open();Mercenaries.Own.Open();Service<FishingContest>().Open();Lottery.Own.Open();MonsterRace.Own.Open();CubeHall.Own.Open();Coliseum.Own.Open();}
        foreach(var e in Scripts.Values.OfType<LongTimeEvent>())Guard(e.Open);
        Bulletins.Start();
        if(only==null)Guard(Service<Restarts>().Open);
        return this;
    }
    internal static readonly Type[] ScriptTypes=typeof(WorldScript).Assembly.GetTypes().Where(t=>t.IsSubclassOf(typeof(WorldScript))&&!t.IsAbstract&&!t.IsNested&&t.GetCustomAttribute<HelperScript>()==null)
        .OrderBy(t=>t.Name,StringComparer.Ordinal).ToArray();
    internal void Activate()=>Current=this;
    IReadOnlySet<int>? statics;
    /// <summary>Static spawns sessions must leave to this world.</summary>
    internal IReadOnlySet<int> StaticSpawns=>statics??=Zone.Shared(Events.Claimed);
    /// <summary>Puts bosses and lairs into the save before the realm goes down.</summary>
    internal void Close(){Current=this;foreach(var s in Scripts.Values.ToArray())Guard(s.onSave);Service<Vessels>().Store();GrandBossManager.getInstance().storeMe();}
    internal int NextId()=>nextId++;
    /// <summary>Whom the server lets in.</summary>
    internal readonly Reception Reception=new();
    internal readonly Exile Exile=new();
    /// <summary>Starts one more script while the world runs.</summary>
    internal bool Launch(Type type)
    {
        bool done=false;
        Guard(()=>{WorldScript.Raise(type,s=>{Scripts[s.getName()]=s;s.Rise();});done=true;});
        return done;
    }
    internal ScheduledFuture Schedule(Action run,long delay,long every)
    {
        var task=new ScheduledFuture(run,now+Math.Max(0,delay),every,order++);
        tasks.Enqueue(task,(task.Due,task.Order));return task;
    }
    /// <summary>Moves the clock forward, running due tasks in time order.</summary>
    internal void Tick(long at)
    {
        at=Due(at);
        foreach(var p in players.Values.ToArray())
        {
            if(p.Checked==(p.X,p.Y,p.Z))continue;
            Moved(p);
            // Entering another part of the world shows at once what stands there.
            if(p.Looked!=Cell(p.X,p.Y))See(p);
        }
        if(now>=nextSight){nextSight=now+500;foreach(var p in players.Values.ToArray())See(p);Events.LookAround();}
        foreach(var p in players.Values.ToArray()){p.SyncForm();ItemDesk.Upkeep(p);Wardrobe.Watch(p);PetRides.Tick(p);Lungs.Tick(p);if(p.Beast is {} s)Guard(s.Keep);}
        if(now>=nextPost){nextPost=now+10000;Guard(Mail.Sweep);}
        if(now>=nextWatch){nextWatch=now+1000;Guard(Penalties.Watch);Guard(Doorway.Watch);}
        Service<Vessels>().Tick(now);
        var active=Active();
        foreach(var n in active)
        {
            if(!n.Present)continue;
            n.Walk(now);
            if(n.Present&&!n.isDead()&&n.Thinks)Guard(()=>n.getAI().Think(now));
            if(n.Present)n.Fidget(now);
        }
        foreach(var c in Fighters())c.Effects.Tick(now);
        if(now>=nextRegen)
        {
            nextRegen=now+3000;
            foreach(var n in active)
            {
                if(n.isDead()||!n.Present||n.RegenStopped)continue;
                if(n.getCurrentHp()<n.getMaxHp()&&n.Stat("regHp")>0)n.setCurrentHp(n.getCurrentHp()+n.Stat("regHp")*(n.isRaid()?NpcConfig.RAID_HP_REGEN_MULTIPLIER:PlayerConfig.HP_REGEN_MULTIPLIER)*(n is Pet?NpcConfig.PET_HP_REGEN_MULTIPLIER:1));
                if(n.getCurrentMp()<n.getMaxMp())n.setCurrentMp(n.getCurrentMp()+n.Stat("regMp")*(n.isRaid()?NpcConfig.RAID_MP_REGEN_MULTIPLIER:PlayerConfig.MP_REGEN_MULTIPLIER)*(n is Pet?NpcConfig.PET_MP_REGEN_MULTIPLIER:1));
            }
        }
        if(SaveRequested){SaveRequested=false;Realm?.SaveWorld();}
    }
    /// <summary>Only runs the tasks that are due, which costs little and may be done between two ticks.</summary>
    internal long Due(long at)
    {
        Current=this;
        at=Math.Max(at,now);
        while(tasks.TryPeek(out var next,out _)&&next.Due<=at)
        {
            tasks.Dequeue();
            if(next.Cancelled)continue;
            now=Math.Max(now,next.Due);
            if(next.Every==0)next.Finished=true;
            Guard(next.Run);
            if(next.Every>0&&!next.Cancelled){next.Due=Math.Max(now,next.Due+next.Every);tasks.Enqueue(next,(next.Due,next.Order));}
        }
        return now=at;
    }
    readonly HashSet<Npc> restless=[];
    /// <summary>NPCs that need work this tick: near a player, moving, fighting or affected by something.</summary>
    List<Npc> Active()
    {
        var set=new HashSet<Npc>(restless.Where(n=>n.Present));
        restless.Clear();
        foreach(var p in players.Values)
        {
            if(p.Beast is {Present:true} own)set.Add(own);
            foreach(var o in Around(p.X,p.Y))
                if(o is Npc n&&o.InstanceId==p.InstanceId)set.Add(n);
        }
        foreach(var n in set)
            if(n.isMoving()||n.Hate.Count>0||!n.Effects.isEmpty()||n.getAI().getIntention()is Intention.ATTACK or Intention.FOLLOW)restless.Add(n);
        return [..set];
    }
    internal void Wake(Npc n)=>restless.Add(n);
    /// <summary>Everyone something works on. Those it no longer works on drop out with the next look.</summary>
    readonly HashSet<Creature> affected=[];
    internal void Affected(Creature c)=>affected.Add(c);
    IEnumerable<Creature> Fighters()
    {
        affected.RemoveWhere(c=>c.Effects.isEmpty());
        return affected.Where(c=>Objects.GetValueOrDefault(c.ObjectId)==c||c is Player p&&players.GetValueOrDefault(p.Q)==p).ToArray();
    }
    /// <summary>Units whose scripts want to know who comes into their sight.</summary>
    internal readonly HashSet<Npc> Lookouts=[];
    /// <summary>Those here with the look of a player.</summary>
    internal readonly HashSet<Npc> Guised=[];
    internal bool TakePetName(int collar,string name){bool free=Save.PetNames.Add(collar+"/"+name.ToLowerInvariant());SaveRequested|=free;return free;}
    internal static void Guard(Action run)
    {
        try{run();}
        catch(Exception e){Java.LOGGER.severe(e.ToString());Failures++;if(Strict)throw;}
    }
    /// <summary>Tests stop on the first script error instead of logging it.</summary>
    internal static bool Strict;
    internal static int Failures;

    // Players
    internal Player? Of(HighFiveQuests.Player p)=>players.GetValueOrDefault(p);
    internal IEnumerable<Player> AllPlayers=>players.Values;
    internal IEnumerable<Player> Everyone=>players.Values;
    internal Player Join(HighFiveQuests.Player inner,IWorldSession session)
    {
        Current=this;
        var p=new Player(inner,session);session.Attach(p);
        if(players.Remove(inner,out var stale))Leave(stale);
        players[inner]=p;Objects[p.ObjectId]=p;p.Present=true;Place(p);
        InstanceManager.getInstance().Returned(p);ZoneManager.getInstance().Revalidate(p);
        Players.Raise(EventType.ON_PLAYER_LOGIN,p,new OnPlayerLogin(p));
        See(p);Show(p);Friends.Presence(p,true);Mail.Entered(p);if(p.P.Macros.Count>0)Macros.Send(p);
        Keepsakes.Restore(p);PetCalls.Return(p);Audience.Entered(p);Boards.Entered(p);Access.Entered(p);StaffSkills.Entered(p);PvpColours.Update(p);Bulletins.Entered(p);RunningEvents.Entered(p);Esteem.Entered(p);Nevit.Entered(p);ClanHallTable.Entered(p);Curses.Entered(p);SignsKeeper.Entered(p);Rift.Entered(p);Festival.Discard(p);FortFlags.Lost(p);Premium.Entered(p);Couples.Entered(p);Voiced.Entered(p);Factions.Entered(p);AutoPlay.Entered(p);Doorway.Entered(p);p.Recover();
        if(p.P.Dimensional.Count>0)p.Post(Packets.ExNotifyPremiumItem());
        if(p.getClan() is {} clan)p.Post(PledgeSkills.List(clan));
        return p;
    }
    internal void Leave(Player p)
    {
        Current=this;
        if(!p.Present)return;
        Barter.Cancel(p);p.Stall=null;Friends.Presence(p,false);PartyRooms.Gone(p);OlympiadManager.Gone(p);PetCalls.Part(p);Keepsakes.Store(p);p.Vessel?.Oust(p);
        p.Easel.Close();p.Leaving=true;p.getCubicList().stopAll();p.getTrap()?.deleteMe();p.getDecoy()?.deleteMe();Esteem.Left(p);Nevit.Gone(p);FortFlags.Lost(p);Arenas.Left(p);p.Skirmish?.Left(p);CafePoints.Gone(p);Potions.Stop(p);p.Angler?.Drop();p.P.LeftAt=Millis;
        p.getWorldInstance()?.onPlayerLogout(p);
        AerialCleftManager.getInstance().onLogout(p);if(p.getBlockCheckerArena()!=-1)HandysBlockCheckerManager.getInstance().onDisconnect(p);
        foreach(var script in Scripts.Values)script.CancelTimersOf(p);
        Hide(p);
        ZoneManager.getInstance().Clear(p);
        foreach(var n in Objects.Values.OfType<Npc>()){n.Hate.Remove(p);n.Seen.Remove(p);if(n.Target==p)n.Target=null;}
        p.Present=false;Unplace(p);Objects.Remove(p.ObjectId);players.Remove(p.Q);p.Effects.stopAllEffects();
    }
    /// <summary>The player changed instance: what was visible no longer is.</summary>
    internal void Relocated(Player p){HideFrom(p);Hide(p);ZoneManager.getInstance().Clear(p);}
    internal void HideFrom(Player p)
    {
        foreach(var n in p.Visible.Keys)p.Post(Packet(8,n.ObjectId,0));
        p.Visible.Clear();
    }

    // Placement and sight
    static (int,int) Cell(int x,int y)=>(x>>11,y>>11);
    void Place(WorldObject o)
    {
        var key=Cell(o.X,o.Y);
        if(placed.TryGetValue(o,out var old)){if(old==key)return;cells[old].Remove(o);}
        placed[o]=key;
        if(!cells.TryGetValue(key,out var set))cells[key]=set=[];
        set.Add(o);
    }
    void Unplace(WorldObject o){if(placed.Remove(o,out var key))cells[key].Remove(o);}
    /// <summary>The parts of the world somebody is in or next to. Nothing looks round anywhere else.</summary>
    internal HashSet<(int,int)> Lively()
    {
        var all=new HashSet<(int,int)>();
        foreach(var p in players.Values){var (x,y)=Cell(p.X,p.Y);for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)all.Add((x+i,y+j));}
        return all;
    }
    internal bool In(HashSet<(int,int)> parts,WorldObject o)=>parts.Contains(Cell(o.X,o.Y));
    internal IEnumerable<WorldObject> Around(int x,int y,int reach=1)
    {
        var (cx,cy)=Cell(x,y);
        // A reach wider than the map looks at the cells there are, not at every square of the plane.
        if((2L*reach+1)*(2L*reach+1)>cells.Count)
        {
            foreach(var ((i,j),set) in cells)if(Math.Abs((long)i-cx)<=reach&&Math.Abs((long)j-cy)<=reach)foreach(var o in set)yield return o;
            yield break;
        }
        for(int i=-reach;i<=reach;i++)for(int j=-reach;j<=reach;j++)
            if(cells.TryGetValue((cx+i,cy+j),out var set))foreach(var o in set)yield return o;
    }
    internal IEnumerable<WorldObject> Within(WorldObject from,int range)
        =>Around(from.X,from.Y,Math.Max(1,(range>>11)+1)).Where(o=>o!=from&&o.InstanceId==from.InstanceId&&from.calculateDistance3D(o)<=range&&!(o is Mirage image&&(from as Creature)?.asPlayer() is {} own&&!image.ShownTo(own)));
    internal IEnumerable<Creature> PlayablesNear(Npc n,int range)
    {
        foreach(var o in Around(n.X,n.Y).ToArray())
            if(o is Player or Summon&&o.InstanceId==n.InstanceId&&n.calculateDistance3D(o)<=range)yield return (Creature)o;
    }
    internal void Moved(WorldObject o)
    {
        if(!o.Present)return;
        Place(o);
        if(o is Player p)p.Checked=(p.X,p.Y,p.Z);
        if(o is Creature c)ZoneManager.getInstance().Revalidate(c);
    }
    internal void Add(WorldObject o)
    {
        if(o.Present)return;
        o.Present=true;Objects[o.ObjectId]=o;Place(o);
        if(o is Creature c)ZoneManager.getInstance().Revalidate(c);
        if(o is Npc{T.Look:not null} guised)Guised.Add(guised);
        if(o is Npc looker&&Events.Any(Hook.CREATURE_SEE,looker.getId()))Lookouts.Add(looker);
        if(o is Npc n and not Summon)getInstanceOf(o)?.AddNpc(n);
        Show(o);
    }
    static WorldInstance? getInstanceOf(WorldObject o)=>o.InstanceId==0?null:o.getWorldInstance();
    internal void Remove(WorldObject o)
    {
        if(!o.Present)return;
        Hide(o);o.Present=false;
        if(o is Creature c){c.Halt();ZoneManager.getInstance().Clear(c);}
        Unplace(o);Objects.Remove(o.ObjectId);if(o is Npc looker){Lookouts.Remove(looker);Guised.Remove(looker);}
        foreach(var p in players.Values)if(p.Target==o)p.Target=null;
    }
    /// <summary>Drops the last references once a unit will never return.</summary>
    internal void Forget(Npc n)
    {
        Objects.Remove(n.ObjectId);getInstanceOf(n)?.RemoveNpc(n);
        foreach(var other in Objects.Values.OfType<Npc>())if(other.Hate.Count>0)other.Hate.Remove(n);
    }
    static bool Sees(Player p,WorldObject n)=>!p.Travels&&n!=p&&n is Npc or Door or Fence or StaticObject or DroppedItem or HighFiveWorld.Vessel or Player {Leaving:false}&&n!=p&&n.Present&&n.InstanceId==p.InstanceId&&!n.isInvisible()&&(n as Npc)?.isDecayed()!=true&&(n as Npc)?.ShownTo(p)!=false&&InSight(p,n)&&Math.Abs(p.Z-n.Z)<=3500;
    /// <summary>Java shows everything in the player's part of the world and the eight around it, up to two parts of 2048 away.</summary>
    static bool InSight(Player p,WorldObject n)
    {
        var (x,y)=Cell(p.X,p.Y);var (i,j)=Cell(n.X,n.Y);
        return Math.Abs(x-i)<=1&&Math.Abs(y-j)<=1||p.calculateDistance2D(n)<=SightRange;
    }
    void See(Player p)
    {
        if(!p.Present||p.Leaving)return;
        p.Looked=Cell(p.X,p.Y);
        foreach(var n in p.Visible.Keys.Where(n=>!Sees(p,n)).ToArray()){p.Visible.Remove(n);p.Post(Packet(8,n.ObjectId,0));}
        foreach(var n in Around(p.X,p.Y,2).ToArray())if(!p.Visible.ContainsKey(n)&&Sees(p,n))Reveal(p,n);
    }
    /// <summary>
    /// The client has loaded the place it was sent to (Java onTeleported). Creatures shown to it earlier would sink into ground it does not have yet,
    /// so everything around is shown only now.
    /// </summary>
    internal void Arrived(Player p){p.Arriving=false;HideFrom(p);Place(p);See(p);p.Session.Reappear();}
    static void Reveal(Player p,WorldObject n){p.Visible[n]=1;foreach(var packet in n.Appearance(p))p.Post(packet);}
    internal void Show(WorldObject n)
    {
        foreach(var p in players.Values)if(!p.Visible.ContainsKey(n)&&Sees(p,n))Reveal(p,n);
    }
    /// <summary>Sends a changed look to those who already see it.</summary>
    internal void Reshow(WorldObject n)
    {
        foreach(var p in players.Values)if(p.Visible.ContainsKey(n))foreach(var packet in n.Appearance(p))p.Post(packet);
    }
    internal void Hide(WorldObject n)
    {
        foreach(var p in players.Values)if(p.Visible.Remove(n))p.Post(Packet(8,n.ObjectId,0));
    }
    internal void Refresh(WorldObject n)
    {
        foreach(var p in players.Values)
        {
            bool seen=p.Visible.ContainsKey(n),now=Sees(p,n);
            if(seen&&!now){p.Visible.Remove(n);p.Post(Packet(8,n.ObjectId,0));}
            else if(now)Reveal(p,n);
        }
    }
    internal void Broadcast(WorldObject from,byte[] packet,int radius=int.MaxValue)
    {
        if(from is Player me)packet=me.Session.Abroad(packet);
        foreach(var p in players.Values)
            if(p!=from&&p.InstanceId==from.InstanceId&&(p.Visible.ContainsKey(from)||from is Player&&InSight(p,from))&&(radius==int.MaxValue||p.calculateDistance2D(from)<=radius))p.Post(packet);
    }
}
internal static class World
{
    static GameWorld W=>GameWorld.Current;
    static bool Fits<T>(WorldObject o,Kind? kind) where T:WorldObject=>o is T&&o.Present&&(kind switch{Kind.Monster=>o.isMonster(),Kind.Attackable=>o.isAttackable(),_=>true});
    public static List<T> getVisibleObjectsInRange<T>(WorldObject from,int range) where T:WorldObject=>W.Within(from,range).Where(o=>Fits<T>(o,null)).Cast<T>().ToList();
    public static List<T> getVisibleObjectsInRange<T>(WorldObject from,Kind kind,int range) where T:WorldObject=>W.Within(from,range).Where(o=>Fits<T>(o,kind)).Cast<T>().ToList();
    public static List<T> getVisibleObjectsInRange<T>(WorldObject from,int range,Func<T,bool> test) where T:WorldObject=>getVisibleObjectsInRange<T>(from,range).Where(test).ToList();
    public static void forEachVisibleObject<T>(WorldObject from,Action<T> visit) where T:WorldObject{foreach(var o in getVisibleObjectsInRange<T>(from,4000))visit(o);}
    public static void forEachVisibleObjectInRange<T>(WorldObject from,int range,Action<T> visit) where T:WorldObject{foreach(var o in getVisibleObjectsInRange<T>(from,range))visit(o);}
    public static void forEachVisibleObjectInRange<T>(WorldObject from,Kind kind,int range,Action<T> visit) where T:WorldObject{foreach(var o in getVisibleObjectsInRange<T>(from,kind,range))visit(o);}
    public static T? getFirstVisibleObjectInRange<T>(WorldObject from,int range) where T:WorldObject=>getVisibleObjectsInRange<T>(from,range).FirstOrDefault();
    public static T? getFirstVisibleObjectInRange<T>(WorldObject from,int range,Func<T,bool> test) where T:WorldObject=>getVisibleObjectsInRange<T>(from,range).FirstOrDefault(test);
    public static T? getFirstVisibleObjectInRange<T>(WorldObject from,Kind kind,int range,Func<T,bool> test) where T:WorldObject=>getVisibleObjectsInRange<T>(from,kind,range).FirstOrDefault(test);
    public static T? getNearestVisibleObjectInRange<T>(WorldObject from,int range,Func<T,bool> test) where T:WorldObject=>getVisibleObjectsInRange<T>(from,range).Where(test).MinBy(o=>from.calculateDistance3D(o));
    public static bool forFirstVisibleObjectInRange<T>(WorldObject from,int range,Func<T,bool> test,Action<T> visit) where T:WorldObject
    {
        if(getFirstVisibleObjectInRange(from,range,test) is not {} hit)return false;
        visit(hit);return true;
    }
    public static bool forFirstVisibleObjectInRange<T>(WorldObject from,Kind kind,int range,Func<T,bool> test,Action<T> visit) where T:WorldObject
    {
        if(getFirstVisibleObjectInRange(from,kind,range,test) is not {} hit)return false;
        visit(hit);return true;
    }
    public static WorldObject? findObject(int id)=>W.Objects.GetValueOrDefault(id) is {Present:true} o?o:null;
    /// <summary>The first unit of a kind, as Java looks it up by template id.</summary>
    public static Npc? getNpc(int npcId)=>W.Objects.Values.OfType<Npc>().FirstOrDefault(n=>n.Present&&n is not Mirage&&n.getId()==npcId);
    public static Player? getPlayer(int id)=>findObject(id) as Player;
    public static Player? getPlayer(string name)=>W.AllPlayers.FirstOrDefault(p=>p.getName().Equals(name,StringComparison.OrdinalIgnoreCase));
    public static List<Player> getPlayers()=>W.AllPlayers.ToList();
    public static void broadcastToAllOnlinePlayers(ServerPacket packet){foreach(var p in getPlayers())p.sendPacket(packet);}
    public static void broadcastToAllOnlinePlayers(string text,bool critical=false){foreach(var p in getPlayers())p.Post(Bulletins.Line(text,critical));}
}
