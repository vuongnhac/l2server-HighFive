using System.Xml.Linq;
using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>The four halls where parties duel and nobles compete, with the two ends of each and the place of the audience.</summary>
internal sealed record Arena(int Instance,string Name,Location Centre,Location[] Spawns,Location Gallery)
{
    static readonly Lazy<Arena[]> all=new(()=>XElement.Load(DataFile.At("zones","olympiad_stadium.xml")).Elements("zone").Take(4).Select((z,i)=>
    {
        static Location At(XElement e)=>new((int)e.Attribute("X")!,(int)e.Attribute("Y")!,(int?)e.Attribute("Z")??0);
        var spots=z.Elements("spawn").ToLookup(s=>(string?)s.Attribute("type")=="spectatorSpawn",At);
        return new Arena(147+i,(string)z.Attribute("name")!,At(z.Element("node")!),[..spots[false]],spots[true].First());
    }).ToArray());
    internal static Arena[] All=>all.Value;
    /// <summary>A place on the first or the second side.</summary>
    internal Location Side(bool first){int half=Spawns.Length/2;return Spawns[Rnd.get(first?0:half,(first?half:Spawns.Length)-1)];}
}
internal enum DuelState {NONE,FIGHTING,DEAD,WINNER,INTERRUPTED}
/// <summary>One agreed fight between two characters or two parties.</summary>
internal sealed class Duel
{
    const int PARTY_TIME=300000,SINGLE_TIME=120000,BEFORE=3000,TRAVEL=20000,BOW=5000,APART=1600,KNEEL=7;
    enum Result {GO_ON,FIRST,SECOND,CANCELLED,TIMEOUT}
    sealed record Before(double Hp,double Mp,Location At){internal readonly HashSet<int> Debuffs=[];}
    internal readonly int Id;
    internal readonly bool Teams;
    readonly Player one,two;
    readonly List<Player> first,second;
    readonly Dictionary<Player,Before> before=[];
    long ends;
    int count=5,gaveUp;
    bool over,started;
    WorldInstance? hall;
    IEnumerable<Player> Everyone=>first.Concat(second);
    internal Duel(int id,Player one,Player two,bool teams)
    {
        Id=id;this.one=one;this.two=two;Teams=teams;
        first=teams?one.getParty()!.getMembers():[one];second=teams?two.getParty()!.getMembers():[two];
        foreach(var p in Everyone)p.DuelPending=true;
        ends=GameWorld.Now+(teams?PARTY_TIME:SINGLE_TIME);
        if(teams)Say(new(M.IN_A_MOMENT_YOU_WILL_BE_TRANSPORTED_TO_THE_SITE_WHERE_THE_DUEL_WILL_TAKE_PLACE));
        ThreadPool.schedule(CountDown,BEFORE);
    }
    void Say(SystemMessage m){foreach(var p in Everyone)p.sendPacket(m);}
    void Post(byte[] packet){foreach(var p in Everyone)p.Post(packet);}
    int Kind=>Teams?1:0;
    static bool Here(Player p)=>p.Present&&!p.Leaving;
    void CountDown()
    {
        if(over)return;
        if(!Here(one)||!Here(two)){Cancel();return;}
        count--;
        if(count<=3)Say(count>0?new SystemMessage(M.THE_DUEL_WILL_BEGIN_IN_S1_SECOND_S).addInt(count):new(M.LET_THE_DUEL_BEGIN));
        if(count==4)
        {
            foreach(var p in Everyone)before[p]=new(p.getCurrentHp(),p.getCurrentMp(),p.getLocation());
            if(Teams)Travel();
            ThreadPool.schedule(CountDown,Teams?TRAVEL:1);
        }
        else if(count>0)ThreadPool.schedule(CountDown,1000);
        else Start();
    }
    void Travel()
    {
        var arena=Arena.All[Rnd.get(Arena.All.Length)];
        hall=InstanceManager.getInstance().createInstance(arena.Instance,null);
        foreach(var n in hall!.getNpcs().ToArray()){n.getSpawn()?.stopRespawn();n.deleteMe();}
        Location a=arena.Side(true),b=arena.Side(false);
        foreach(var p in first)p.teleToLocation(a,hall);
        foreach(var p in second)p.teleToLocation(b,hall);
    }
    /// <summary>It never came to a fight.</summary>
    void Cancel()
    {
        over=true;foreach(var p in Everyone)p.DuelPending=false;
        if(hall!=null)foreach(var (p,was) in before)if(Here(p))p.teleToLocation(was.At,null);
        hall?.destroy();Duels.Remove(this);
    }
    void Start()
    {
        if(Everyone.Any(p=>p.DuelId!=0)){Cancel();return;}
        started=true;
        if(Teams)
        {
            foreach(var leader in new[]{one,two})
            {
                if(leader.Q.Group is {Channel:{} channel} party)channel.Leave(party);
                PartyRooms.CloseOf(leader);
            }
            foreach(var p in Everyone)Barter.Cancel(p);
        }
        foreach(var p in Everyone){p.DuelPending=false;p.DuelId=Id;p.DuelState=DuelState.FIGHTING;p.setTeam(first.Contains(p)?Team.BLUE:Team.RED);}
        Post(WorldPackets.Extended(ServerPackets.EX_DUEL_READY,Kind));Post(WorldPackets.Extended(ServerPackets.EX_DUEL_START,Kind));
        foreach(var p in Everyone){Show(p);GameWorld.Current.Refresh(p);}
        if(hall!=null)foreach(var d in hall.getDoors())if(!d.isOpen())d.openMe();
        foreach(var p in Everyone)p.sendPacket(new PlaySound(1,"B04_S01",0,0,0,0,0));
        ThreadPool.schedule(Watch,1000);
    }
    /// <summary>Opponents see how someone is doing.</summary>
    internal void Show(Player p)
    {
        if(!started||over&&p.DuelId==0)return;
        var packet=WorldPackets.Extended(ServerPackets.EX_DUEL_UPDATE_USER_INFO,p.getName(),p.ObjectId,p.getClassId(),p.getLevel(),(int)p.getCurrentHp(),p.getMaxHp(),(int)p.getCurrentMp(),p.getMaxMp(),0,p.getMaxCp());
        foreach(var foe in first.Contains(p)?second:first)foe.Post(packet);
    }
    void Watch()
    {
        if(over)return;
        var now=Look();
        if(now==Result.GO_ON){ThreadPool.schedule(Watch,1000);return;}
        over=true;
        if(now==Result.CANCELLED){End(now);return;}
        if(now is Result.FIRST or Result.SECOND)foreach(var p in now==Result.FIRST?second:first)if(Here(p))p.broadcastPacket(new SocialAction(p.ObjectId,KNEEL));
        ThreadPool.schedule(()=>End(now),BOW);
        hall?.destroy();
    }
    Result Look()
    {
        if(!Here(one)||!Here(two))return Result.CANCELLED;
        if(gaveUp!=0)return gaveUp==1?Result.SECOND:Result.FIRST;
        if(GameWorld.Now>=ends){Calm();return Result.TIMEOUT;}
        if(one.DuelState==DuelState.WINNER){Calm();return Result.FIRST;}
        if(two.DuelState==DuelState.WINNER){Calm();return Result.SECOND;}
        if(Teams)return Result.GO_ON;
        if(one.DuelState==DuelState.INTERRUPTED||two.DuelState==DuelState.INTERRUPTED||one.InstanceId!=two.InstanceId||!one.isInsideRadius2D(two,APART))return Result.CANCELLED;
        ZoneId[] banned=[ZoneId.PEACE,ZoneId.NO_PVP,ZoneId.SIEGE,ZoneId.PVP];
        return Everyone.Any(p=>banned.Any(p.isInsideZone))?Result.CANCELLED:Result.GO_ON;
    }
    void Calm()
    {
        foreach(var p in Everyone.Where(Here))
        {
            p.abortCast();p.Session.Halt();p.Target=null;p.sendPacket(ActionFailed.STATIC_PACKET);
            if(p.Beast is {} s&&!s.isDead()){s.abortCast();s.setTarget(null);s.AI.setIntentionActive();}
        }
    }
    static void Free(Player p)
    {
        if(p.DuelState==DuelState.DEAD)p.enableAllSkills();
        p.DuelId=0;p.DuelState=DuelState.NONE;p.DuelPending=false;p.setTeam(Team.NONE);
        if(Here(p)){GameWorld.Current.Refresh(p);p.Changed();}
    }
    void Restore(Player p,Before was)
    {
        if(!Here(p))return;
        if(Teams)p.teleToLocation(was.At,null);
        if(p.isDead())return;
        p.setCurrentHp(was.Hp);p.setCurrentMp(was.Mp);
        foreach(int id in was.Debuffs)p.stopSkillEffects(SkillFinishType.REMOVED,id);
    }
    void End(Result how)
    {
        if(how is Result.CANCELLED or Result.TIMEOUT)Calm();
        foreach(var p in Everyone)Free(p);
        if(how!=Result.CANCELLED||Teams)foreach(var (p,was) in before)Restore(p,was);
        hall?.destroy();
        Say(how is Result.FIRST or Result.SECOND?new SystemMessage(Teams?M.C1_S_PARTY_HAS_WON_THE_DUEL:M.C1_HAS_WON_THE_DUEL).addString((how==Result.FIRST?one:two).getName()):new(M.THE_DUEL_HAS_ENDED_IN_A_TIE));
        Post(WorldPackets.Extended(ServerPackets.EX_DUEL_END,Kind));
        before.Clear();Duels.Remove(this);
    }
    internal void GiveUp(Player p)
    {
        if(gaveUp!=0||over)return;
        Calm();var side=first.Contains(p)?first:second;gaveUp=side==first?1:2;
        foreach(var m in Everyone)m.DuelState=side.Contains(m)?DuelState.DEAD:DuelState.WINNER;
    }
    internal void Beaten(Player p)
    {
        p.DuelState=DuelState.DEAD;
        var side=first.Contains(p)?first:second;
        if(side.All(m=>m.DuelState!=DuelState.FIGHTING))foreach(var m in side==first?second:first)m.DuelState=DuelState.WINNER;
    }
    internal bool Holds(Player p)=>first.Contains(p)||second.Contains(p);
    internal void Curse(Player p,int skill)=>before.GetValueOrDefault(p)?.Debuffs.Add(skill);
    /// <summary>Someone leaves the party that is fighting. Without one of its leaders the fight is off.</summary>
    internal void Left(Player p)
    {
        if(!Teams||over)return;
        if(p!=one&&p!=two&&first.Count>1&&second.Count>1)
        {
            if(before.Remove(p,out var was)){Free(p);Restore(p,was);}
            first.Remove(p);second.Remove(p);return;
        }
        if(!started){Cancel();return;}
        over=true;End(Result.CANCELLED);
    }
}
internal sealed class Duels
{
    const string ASK="duel";
    const int NEAR=250;
    readonly Dictionary<int,Duel> running=[];
    int next;
    static Duels All=>GameWorld.Current.Service<Duels>();
    internal static void Remove(Duel d)=>All.running.Remove(d.Id);
    static Duel? Of(Player p)=>p.DuelId==0?null:All.running.GetValueOrDefault(p.DuelId);
    static bool Tell(Player p,M id,Player? about=null){p.sendPacket(about==null?new SystemMessage(id):new SystemMessage(id).addString(about.getName()));return false;}
    /// <summary>Why someone cannot fight a duel at the moment.</summary>
    internal static M? Obstacle(Player p)
    {
        if(p.isInCombat()||p.isInsideZone(ZoneId.JAIL))return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_CURRENTLY_ENGAGED_IN_BATTLE;
        if(p.isDead()||p.getCurrentHp()<p.getMaxHp()/2||p.getCurrentMp()<p.getMaxMp()/2)return M.C1_CANNOT_DUEL_BECAUSE_C1_S_HP_OR_MP_IS_BELOW_50;
        if(p.isInDuel()||p.DuelPending)return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_ALREADY_ENGAGED_IN_A_DUEL;
        if(p.isInOlympiadMode())return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_PARTICIPATING_IN_THE_OLYMPIAD;
        if(p.isCursedWeaponEquipped()||p.getKarma()>0)return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_IN_A_CHAOTIC_STATE;
        if(p.getSiegeState()!=0)return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_PARTICIPATING_IN_A_SIEGE_WAR;
        if(p.Stall!=null)return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_CURRENTLY_ENGAGED_IN_A_PRIVATE_STORE_OR_MANUFACTURE;
        if(p.isFishing())return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_CURRENTLY_FISHING;
        if(p.isMounted()||p.isInVehicle())return M.C1_CANNOT_DUEL_BECAUSE_C1_IS_CURRENTLY_RIDING_A_BOAT_STEED_OR_STRIDER;
        ZoneId[] banned=[ZoneId.PVP,ZoneId.PEACE,ZoneId.SIEGE,ZoneId.NO_PVP,ZoneId.NO_RESTART];
        return banned.Any(p.isInsideZone)?M.C1_CANNOT_MAKE_A_CHALLENGE_TO_A_DUEL_BECAUSE_C1_IS_CURRENTLY_IN_A_DUEL_PROHIBITED_AREA_PEACEFUL_ZONE_SEVEN_SIGNS_ZONE_NEAR_WATER_RESTART_PROHIBITED_AREA:null;
    }
    internal static bool Challenge(Player p,string name,bool teams)
    {
        if(People.Playing(name) is not {} foe||foe==p)return Tell(p,M.THERE_IS_NO_OPPONENT_TO_RECEIVE_YOUR_CHALLENGE_FOR_A_DUEL);
        if(Obstacle(p)!=null)return Tell(p,M.YOU_ARE_UNABLE_TO_REQUEST_A_DUEL_AT_THIS_TIME);
        if(Obstacle(foe) is {} why)return Tell(p,why,foe);
        if(p.InstanceId!=foe.InstanceId||!p.isInsideRadius2D(foe,NEAR))return Tell(p,M.C1_CANNOT_RECEIVE_A_DUEL_CHALLENGE_BECAUSE_C1_IS_TOO_FAR_AWAY,foe);
        var asked=foe;
        if(teams)
        {
            if(p.getParty() is not {} mine||!mine.isLeader(p)){p.sendMessage("You have to be the leader of a party in order to request a party duel.");return false;}
            if(foe.getParty() is not {} theirs)return Tell(p,M.SINCE_THE_PERSON_YOU_CHALLENGED_IS_NOT_CURRENTLY_IN_A_PARTY_THEY_CANNOT_DUEL_AGAINST_YOUR_PARTY);
            if(mine.containsPlayer(foe)){p.sendMessage("This player is a member of your own party.");return false;}
            if(mine.getMembers().Any(m=>Obstacle(m)!=null)){p.sendMessage("Not all the members of your party are ready for a duel.");return false;}
            if(theirs.getMembers().Any(m=>Obstacle(m)!=null)||theirs.getLeader() is not {} leader)return Tell(p,M.THE_OPPOSING_PARTY_IS_CURRENTLY_UNABLE_TO_ACCEPT_A_CHALLENGE_TO_A_DUEL);
            asked=leader;
        }
        if(Barter.Busy(asked)||Barter.Busy(p))return Tell(p,M.C1_IS_ON_ANOTHER_TASK_PLEASE_TRY_AGAIN_LATER,asked);
        Barter.Put(p,asked,ASK+(teams?1:0));asked.Post(WorldPackets.Extended(ServerPackets.EX_DUEL_ASK_START,p.getName(),teams?1:0));
        Tell(p,teams?M.C1_S_PARTY_HAS_BEEN_CHALLENGED_TO_A_DUEL:M.C1_HAS_BEEN_CHALLENGED_TO_A_DUEL,asked);Tell(foe,teams?M.C1_S_PARTY_HAS_CHALLENGED_YOUR_PARTY_TO_A_DUEL:M.C1_HAS_CHALLENGED_YOU_TO_A_DUEL,p);
        return true;
    }
    internal static bool Answer(Player p,bool teams,int answer)
    {
        if(Barter.Take(p,ASK+(teams?1:0),out bool late) is not {} from||late)return false;
        if(answer==-1){from.sendPacket(new SystemMessage(M.C1_IS_SET_TO_REFUSE_DUEL_REQUESTS_AND_CANNOT_RECEIVE_A_DUEL_REQUEST).addPcName(p));return true;}
        if(answer!=1)
        {
            if(teams)Tell(from,M.THE_OPPOSING_PARTY_HAS_DECLINED_YOUR_CHALLENGE_TO_A_DUEL);else from.sendPacket(new SystemMessage(M.C1_HAS_DECLINED_YOUR_CHALLENGE_TO_A_DUEL).addPcName(p));
            return true;
        }
        if(from.isInDuel()||from.DuelPending)return Tell(p,M.C1_CANNOT_DUEL_BECAUSE_C1_IS_ALREADY_ENGAGED_IN_A_DUEL,from);
        if(Obstacle(p)!=null)return Tell(p,M.YOU_ARE_UNABLE_TO_REQUEST_A_DUEL_AT_THIS_TIME);
        if(Obstacle(from) is {} why)return Tell(p,why,from);
        // Parties may have changed since the question was asked.
        if(teams&&(from.getParty() is not {} a||p.getParty() is not {} b||a.Inner==b.Inner||!a.isLeader(from)||!b.isLeader(p)||a.getMembers().Concat(b.getMembers()).Any(m=>Obstacle(m)!=null)))
            return Tell(p,M.YOU_ARE_UNABLE_TO_REQUEST_A_DUEL_AT_THIS_TIME);
        Tell(p,teams?M.YOU_HAVE_ACCEPTED_C1_S_CHALLENGE_TO_A_PARTY_DUEL_THE_DUEL_WILL_BEGIN_IN_A_FEW_MOMENTS:M.YOU_HAVE_ACCEPTED_C1_S_CHALLENGE_A_DUEL_THE_DUEL_WILL_BEGIN_IN_A_FEW_MOMENTS,from);
        Tell(from,teams?M.S1_HAS_ACCEPTED_YOUR_CHALLENGE_TO_DUEL_AGAINST_THEIR_PARTY_THE_DUEL_WILL_BEGIN_IN_A_FEW_MOMENTS:M.C1_HAS_ACCEPTED_YOUR_CHALLENGE_TO_A_DUEL_THE_DUEL_WILL_BEGIN_IN_A_FEW_MOMENTS,p);
        var all=All;all.running[++all.next]=new(all.next,from,p,teams);return true;
    }
    internal static bool Surrender(Player p){if(Of(p) is not {} d)return false;d.GiveUp(p);return true;}
    /// <summary>In a duel of one against one, where the party has no part.</summary>
    internal static bool Alone(Player p)=>Of(p) is {Teams:false};
    internal static void Show(Player p)=>Of(p)?.Show(p);
    internal static void Curse(Player p,int skill)=>Of(p)?.Curse(p,skill);
    internal static void Left(Player p){foreach(var d in All.running.Values.Where(d=>d.Id==p.DuelId||p.DuelPending&&d.Holds(p)).ToArray())d.Left(p);}
    /// <summary>What a blow means for someone in a duel. False when it does nothing at all.</summary>
    internal static bool Struck(Player p,Creature? by)
    {
        if(by==null||by.asPlayer()==p)return true;
        if(by.asPlayer() is not {} foe){p.DuelState=p.DuelState==DuelState.FIGHTING?DuelState.INTERRUPTED:p.DuelState;return true;}
        if(p.DuelState is DuelState.DEAD or DuelState.WINNER)return false;
        if(foe.DuelId!=p.DuelId)p.DuelState=DuelState.INTERRUPTED;
        return true;
    }
    /// <summary>The loser of a duel stays alive with a single point of health.</summary>
    internal static void Beaten(Player p,Creature? by)
    {
        p.disableAllSkills();p.Session.Halt();
        if(by is Player foe){foe.Session.Halt();foe.Target=null;foe.abortAttack();foe.sendPacket(ActionFailed.STATIC_PACKET);}
        else if(by is Summon s){s.setTarget(null);s.AI.setIntentionActive();}
        Of(p)?.Beaten(p);
    }
}
