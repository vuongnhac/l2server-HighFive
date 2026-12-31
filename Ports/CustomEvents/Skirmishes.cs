using System.Globalization;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>
/// A fight people sign up for in Giran and are taken to an arena of their own for. What the three events of this kind have in common:
/// registration, the way there and back, the countdown, the score list and what becomes of the dead, the idle and the ones who leave.
/// </summary>
internal abstract class Skirmish:GameEvent
{
    protected enum Phase {INACTIVE,PARTICIPATING,STARTING,STARTED}
    const int INACTIVITY_TIME=2*60000,MAXIMUM_LEVEL=200,MINIMUM_COUNT=4;
    /// <summary>As many as the score list has room for, but one.</summary>
    const int MAXIMUM_COUNT=24;
    const int BLUE_DOOR=24190002,RED_DOOR=24190003,FIREWORK=5965;
    protected const long MINUTE=60000;
    static readonly Location managerPlace=new(83425,148585,-3406,32938);
    static readonly int[] fighterBuffs=[4322,4323,5637,4324,4325,4326,5632],mageBuffs=[4322,4323,5637,4328,4329,4330,4331];
    static readonly int[] warnings=[10,5,4,3,2,1];
    readonly Dictionary<Player,int> scores=[];
    readonly int manager;
    Npc? host;
    protected readonly List<Player> Fighters=[];
    protected Phase State=Phase.INACTIVE;
    protected WorldInstance? Arena;
    protected Skirmish(int manager){this.manager=manager;addTalkId(manager);addFirstTalkId(manager);}

    // What differs
    /// <summary>The name in announcements.</summary>
    protected abstract string Title {get;}
    protected virtual string Host=>Title+" Event Manager";
    protected virtual int InstanceId=>3049;
    protected virtual int Registration=>10;
    protected virtual long Wait=>MINUTE;
    protected virtual int Fight=>20;
    protected virtual int MinimumLevel=>76;
    /// <summary>Everyone is on the list and in the event; takes them to their places.</summary>
    protected abstract void Assemble();
    protected virtual void Begin(){}
    /// <summary>The last blow has fallen and nobody can move any more; honours the winners.</summary>
    protected abstract void Judge();
    /// <summary>Puts one fighter back to where the fight takes them from, before they rise.</summary>
    protected abstract void Return(Player p);
    protected virtual void Killed(Player p,Player killer){}
    /// <summary>Somebody is no longer among the fighters.</summary>
    protected virtual void Lost(Player p,bool idle){if(idle)Shout($"Player {p.getName()} was kicked for been inactive!",7);}
    /// <summary>A fighter is let go, at the end or before it.</summary>
    protected virtual void Release(Player p){}
    protected virtual void Clear(){}
    protected virtual void PutAway(){}

    // Signing up
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(State==Phase.INACTIVE||player==null)return null;
        switch(@event)
        {
            case "Participate":
                if(!MayRegister(player))return "registration-failed.html";
                if(Crowded(player))return "registration-ip.html";
                Fighters.Add(player);scores[player]=0;player.setRegisteredOnEvent(true);player.Skirmish=this;return "registration-success.html";
            case "CancelParticipation":
                if(player.isOnEvent()||player.Skirmish!=this)return null;
                Strike(player);player.setRegisteredOnEvent(false);return "registration-canceled.html";
            case "BuffHeal":
                if(npc==null||!player.isOnEvent()&&!player.isGM())return null;
                if(player.isInCombat())return "manager-combat.html";
                // All at once: a unit here casts one spell at a time, and the later ones would push the earlier ones aside.
                foreach(int id in player.isMageClass()?mageBuffs:fighterBuffs)SkillCaster.triggerCast(npc,player,SkillData.getInstance().getSkill(id,1)!);
                // The session counts the new strength in at its next beat; only then is there room to fill.
                ThreadPool.schedule(()=>{if(player.Present&&!player.isDead()){player.setCurrentHp(player.getMaxHp());player.setCurrentMp(player.getMaxMp());}},500);return null;
        }
        return null;
    }
    /// <summary>More people of one address than the server allows. No address is no reason.</summary>
    bool Crowded(Player p)=>p.Address.Length>0&&DualboxCheckConfig.Most(DualboxCheckConfig.DUALBOX_CHECK_MAX_L2EVENT_PARTICIPANTS_PER_IP,p.Address) is {} most&&Fighters.Count(f=>f.Address==p.Address)>=most;
    bool MayRegister(Player p)
    {
        string[] why=
            Fighters.Contains(p)?["You are already registered on this event."]:
            State!=Phase.PARTICIPATING?["There are too many players registered on the event."]:
            p.getLevel()<MinimumLevel?["Your level is too low to participate."]:p.getLevel()>MAXIMUM_LEVEL?["Your level is too high to participate."]:
            p.isRegisteredOnEvent()||p.getBlockCheckerArena()>-1?["You are already registered on an event."]:
            Fighters.Count>=MAXIMUM_COUNT?["There are too many players registered on the event."]:
            p.isFlyingMounted()?["You cannot register on the event while flying."]:p.isTransformed()?["You cannot register on the event while on a transformed state."]:
            !p.isInventoryUnder80(false)?["There are too many items in your inventory.","Try removing some items."]:
            p.getWeightPenalty()!=0?["Your invetory weight has exceeded the normal limit.","Try removing some items."]:
            p.isCursedWeaponEquipped()||p.getKarma()>0?["People with bad reputation can't register."]:p.isInDuel()?["You cannot register while on a duel."]:
            p.InOlympiad||OlympiadManager.getInstance().isRegistered(p)?["You cannot participate while registered on the Olympiad."]:
            p.isInInstance()?["You cannot register while in an instance."]:p.isInSiege()||p.isInsideZone(ZoneId.SIEGE)?["You cannot register while on a siege."]:
            p.isFishing()?["You cannot register while fishing."]:[];
        foreach(string line in why)p.sendMessage(line);
        return why.Length==0;
    }
    public override string? onFirstTalk(Npc npc,Player player)
    {
        if(State==Phase.INACTIVE)return null;
        if(Fighters.Contains(player)&&npc.isInInstance())return "manager-buffheal.html";
        string page=Fighters.Contains(player)?"manager-cancel":"manager-register";
        var html=new NpcHtmlMessage(npc.getObjectId());html.setFile(player,Pages+page+".html");html.replace("%player_numbers%",Fighters.Count);player.sendPacket(html);return null;
    }
    protected string Pages=>"data/scripts/"+getPath()+"/";

    // The course of the event
    internal override bool eventStart(Player? eventMaker)
    {
        if(State!=Phase.INACTIVE)return false;
        State=Phase.PARTICIPATING;foreach(string timer in Course())cancelScriptTimers(timer);
        Fighters.Clear();scores.Clear();Clear();
        host=addSpawn(manager,managerPlace,false,Registration*MINUTE);Welcome(host);
        startScriptTimer("TeleportToArena",Registration*MINUTE);
        Tell($"{Title} Event: Registration opened for {Registration} minutes.");Tell($"{Title} Event: You can register at Giran {Host}.");
        foreach(int left in warnings)if(Registration>left)startScriptTimer("RegistrationWarn:"+left,(Registration-left)*MINUTE);
        return true;
    }
    protected virtual void Welcome(Npc? host){}
    static IEnumerable<string> Course()=>[..Enumerable.Range(1,10).Select(i=>i.ToString(CultureInfo.InvariantCulture)),..warnings.Select(w=>"RegistrationWarn:"+w),"TeleportToArena","StartFight","EndFight","ScoreBoard","TeleportOut","ResurrectPlayer","KickPlayer","KickPlayerWarning"];
    internal override bool eventStop()
    {
        if(State==Phase.INACTIVE)return false;
        host?.deleteMe();foreach(string timer in Course())cancelScriptTimers(timer);
        PutAway();
        if(State==Phase.STARTED)Arena?.broadcastPacket(Board(2));
        foreach(var p in Fighters.ToArray())
        {
            if(p.isDead()&&p.isOnEvent())p.doRevive();
            if(State==Phase.STARTED)HideClock(p);
            Free(p);p.setRegisteredOnEvent(false);
        }
        Close();Tell($"{Title} Event: Event was canceled.");return true;
    }
    void Close(){Fighters.Clear();scores.Clear();Clear();Arena?.destroy();Arena=null;State=Phase.INACTIVE;}
    /// <summary>Ends what the event did to a fighter.</summary>
    void Free(Player p){Release(p);p.setOnEvent(false);p.setOnSoloEvent(false);p.Skirmish=null;Hold(p,false);}
    void Strike(Player p){Fighters.Remove(p);scores.Remove(p);p.Skirmish=null;cancelScriptTimer("KickPlayer",p);cancelScriptTimer("KickPlayerWarning",p);cancelScriptTimer("ResurrectPlayer",p);}
    /// <summary>Makes a fighter, and who serves them, stand still and safe.</summary>
    protected static void Hold(Player p,bool still)
    {
        foreach(var c in new Creature?[]{p,p.Beast}.OfType<Creature>())
        {
            c.setInvul(still);c.setImmobilized(still);if(still)c.disableAllSkills();else c.enableAllSkills();
        }
    }
    public override void onTimerEvent(string @event,StatSet? @params,Npc? npc,Player? player)
    {
        if(@event.StartsWith("Schedule",StringComparison.Ordinal)){base.onTimerEvent(@event,@params,npc,player);return;}
        if(State==Phase.INACTIVE)return;
        switch(@event)
        {
            case "TeleportToArena":Gather();break;
            case "StartFight":
                State=Phase.STARTED;Begin();Countdown(Fight*MINUTE,10);startScriptTimer("EndFight",Fight*MINUTE);break;
            case "EndFight":
                foreach(int door in new[]{BLUE_DOOR,RED_DOOR})Arena?.openCloseDoor(door,false);
                foreach(var p in Fighters)Hold(p,true);
                PutAway();foreach(var p in Fighters)if(p.isDead())p.doRevive();
                Judge();startScriptTimer("ScoreBoard",3500);startScriptTimer("TeleportOut",7000);break;
            case "ScoreBoard":Arena?.broadcastPacket(Board(2));foreach(var p in Fighters)HideClock(p);break;
            case "TeleportOut":foreach(var p in Fighters.ToArray()){Free(p);p.Q.Group?.Leave(p.Q);}Close();break;
            case "ResurrectPlayer":if(player!=null)Raise(player);break;
            case "KickPlayerWarning":if(player!=null&&Inside(player))Note(player,"You have been marked as inactive!",10);break;
            case "KickPlayer":if(player!=null&&Inside(player))Kick(player);break;
            default:
                if(@event.Length<=2)Arena?.broadcastPacket(Words(@event,ExShowScreenMessage.TOP_CENTER,4000,false));
                else if(@event.StartsWith("RegistrationWarn:",StringComparison.Ordinal))Tell($"{Title} Event: Registration opened for {@event[17..]} minutes.");
                break;
        }
    }
    void Gather()
    {
        Fighters.RemoveAll(p=>!p.isOnline());foreach(var p in scores.Keys.Except(Fighters).ToArray())scores.Remove(p);
        if(Fighters.Count<MINIMUM_COUNT)
        {
            Tell($"{Title} Event: Event was canceled, not enough participants.");
            foreach(var p in Fighters){p.setRegisteredOnEvent(false);p.Skirmish=null;}
            Close();return;
        }
        State=Phase.STARTING;Arena=InstanceManager.getInstance().createInstance(InstanceId,null)!;foreach(var door in Arena.getDoors())door.closeMe();
        for(int i=Fighters.Count-1;i>0;i--){int j=getRandom(i+1);(Fighters[i],Fighters[j])=(Fighters[j],Fighters[i]);}
        foreach(var p in Fighters){p.setOnEvent(true);p.setRegisteredOnEvent(false);Arena.addAllowed(p);p.Q.Group?.Leave(p.Q);}
        Assemble();
        Arena.broadcastPacket(Board(0));Countdown(Wait,5);startScriptTimer("StartFight",Wait);
    }
    void Countdown(long whole,int from){for(int left=from;left>0;left--)startScriptTimer(left.ToString(CultureInfo.InvariantCulture),whole-left*1000);}
    protected void OpenDoors(){foreach(int door in new[]{BLUE_DOOR,RED_DOOR})Arena!.openCloseDoor(door,true);}
    /// <summary>Nobody is left to fight: the end comes in ten seconds.</summary>
    protected void EndSoon()
    {
        foreach(string timer in Course().Take(10))cancelScriptTimers(timer);
        cancelScriptTimers("StartFight");cancelScriptTimers("EndFight");startScriptTimer("EndFight",10000);
    }
    protected bool Over=>State==Phase.INACTIVE||hasScriptTimer("TeleportOut");
    protected bool Inside(Player p)=>Arena!=null&&Fighters.Contains(p)&&p.getWorldInstance()==Arena;
    protected void Reward(Player p,long adena){if(p.getWorldInstance()==Arena)giveItems(p,57,adena);}
    protected static void Cheer(Player p)
    {
        if(SkillData.getInstance().getSkill(FIREWORK,1) is {} s)p.broadcastPacket(new MagicSkillUse(p,p,s.getId(),s.getLevel(),s.getHitTime(),s.getReuseDelay()));
        p.broadcastSocialAction(3);
    }

    // The dead, the idle and the ones who leave
    internal void Fell(Player p,Creature? by)
    {
        if(!Inside(p)||Over)return;
        if(by?.asPlayer() is {} killer&&killer!=p&&Inside(killer))Killed(p,killer);
        startScriptTimer("ResurrectPlayer",10000,p);
    }
    /// <summary>Brings a dead fighter back, after ten seconds or at the press of a button.</summary>
    internal void Raise(Player p)
    {
        cancelScriptTimer("ResurrectPlayer",p);if(!p.isDead()||!p.isOnEvent()||!Inside(p))return;
        p.doRevive();Return(p);Watch(p); // alive first: the dead take no protection
    }
    /// <summary>Gives a fighter two minutes, and what is left of the wait, to get going.</summary>
    protected virtual void Watch(Player p)
    {
        Unwatch(p);long extra=State==Phase.STARTED?0:Wait;
        startScriptTimer("KickPlayer",INACTIVITY_TIME+extra,p);startScriptTimer("KickPlayerWarning",INACTIVITY_TIME/2+extra,p);
    }
    protected void Unwatch(Player p){cancelScriptTimer("KickPlayer",p);cancelScriptTimer("KickPlayerWarning",p);}
    protected virtual void Kick(Player p)
    {
        if(Over)return;
        if(p.isDead())p.doRevive();
        Strike(p);Free(p);p.Q.Group?.Leave(p.Q);Arena!.ejectPlayer(p);
        p.sendMessage("You have been kicked for been inactive.");HideClock(p);p.sendPacket(Board(2));Lost(p,true);
    }
    /// <summary>A participant leaves the game.</summary>
    internal void Left(Player p){if(!Fighters.Contains(p))return;bool fighting=p.isOnEvent();if(fighting)Release(p);Strike(p);if(fighting&&!Over)Lost(p,false);}

    // Scores and words
    protected int Score(Player p)=>scores.GetValueOrDefault(p);
    protected void Point(Player p){if(scores.ContainsKey(p))scores[p]++;}
    protected void ShowScores()=>Arena?.broadcastPacket(Board(1));
    protected Player? Best=>scores.Count==0?null:scores.MaxBy(s=>s.Value).Key;
    /// <summary>0 opens the list, 1 brings it up to date, 2 is the final one.</summary>
    RawPacket Board(int state)=>new(WorldPackets.Extended(ServerPackets.EX_PVP_MATCH_CC_RECORD,[state,Math.Min(scores.Count,25),..scores.OrderByDescending(s=>s.Value).Take(25).SelectMany(s=>new object[]{s.Key.getName(),s.Value})]));
    static ExShowScreenMessage Words(string text,int place,int ms,bool effect)=>new(2,-1,place,0,0,0,0,effect,ms,true,text,null,null);
    protected static void Note(Player p,string text,int seconds)=>p.sendPacket(Words(text,ExShowScreenMessage.TOP_CENTER,seconds*1000,false));
    protected void Shout(string text,int seconds,bool effect=true)=>Arena?.broadcastPacket(Words(text,ExShowScreenMessage.TOP_CENTER,seconds*1000,effect));
    protected void Tally(string text)=>Arena?.broadcastPacket(Words(text,ExShowScreenMessage.BOTTOM_RIGHT,15000,false));
    protected void ShowClock(Player p)=>p.sendPacket(new ExSendUIEvent(p,false,false,Fight*60,10,NpcStringId.TIME_REMAINING));
    protected virtual bool Clock=>true;
    void HideClock(Player p){if(Clock)p.sendPacket(new ExSendUIEvent(p,false,false,0,0,NpcStringId.TIME_REMAINING));}
}
/// <summary>A skirmish between blue and red. Each side has its own quarters, which the other may not enter.</summary>
internal abstract class TeamSkirmish:Skirmish
{
    const int PARTY_MEMBER_COUNT=7,GHOST_WALKING=100000;
    static readonly Location bluePost=new(147450,46913,-3400,49000),redPost=new(151545,46528,-3400,16000);
    protected sealed class Side(string name,Team colour,string quarters)
    {
        internal readonly string Name=name,Quarters=quarters;internal readonly Team Colour=colour;internal readonly List<Player> Members=[];internal int Score;
    }
    protected readonly Side Blue=new("Blue",Team.BLUE,"colosseum_peace1"),Red=new("Red",Team.RED,"colosseum_peace2");
    readonly int manager;
    bool forfeit;
    protected TeamSkirmish(int manager):base(manager)
    {
        this.manager=manager;int[] quarters=[..new[]{Blue,Red}.Select(s=>ZoneManager.getInstance().getZoneByName(s.Quarters)!.getId())];addEnterZoneId(quarters);addExitZoneId(quarters);
    }
    protected abstract Location Place(Side side);
    protected Side? Of(Player p)=>Blue.Members.Contains(p)?Blue:Red.Members.Contains(p)?Red:null;
    protected Side Foe(Side s)=>s==Blue?Red:Blue;
    protected override void Clear(){forfeit=false;foreach(var s in new[]{Blue,Red}){s.Members.Clear();s.Score=0;}}
    protected override void Assemble()
    {
        // When the sides cannot be even, chance decides which is the larger one.
        bool blue=getRandomBoolean();
        foreach(var p in Fighters)
        {
            var side=blue?Blue:Red;blue=!blue;side.Members.Add(p);p.setTeam(side.Colour);p.teleToLocation(Place(side),Arena);
        }
        foreach(var side in new[]{Blue,Red})
        {
            if(side.Members.Count<2)continue;
            var parties=side.Members.Chunk(PARTY_MEMBER_COUNT).Select(m=>HighFiveQuests.Party.Of(m.Select(p=>p.Q))).ToArray();
            if(parties.Length>1){var channel=new HighFiveQuests.CommandChannel();foreach(var party in parties)channel.Take(party);}
        }
        foreach(var at in new[]{bluePost,redPost})addSpawn(manager,at,false,Wait+Fight*MINUTE,false,Arena!.getId());
    }
    protected override void Begin(){OpenDoors();foreach(var p in Fighters)ShowClock(p);}
    protected override void Judge()
    {
        var winner=forfeit?Blue.Members.Count==0&&Red.Members.Count>0?Red:Blue:Blue.Score>Red.Score?Blue:Red.Score>Blue.Score?Red:null;
        if(winner==null){Shout("The event ended with a tie!",7);foreach(var p in Fighters)p.broadcastSocialAction(13);return;}
        Shout($"Team {winner.Name} won the event{(forfeit?" by forfeit":"")}!",7);
        foreach(var p in winner.Members)if(Inside(p)){Cheer(p);Reward(p,100000);}
    }
    protected override void Return(Player p)
    {
        if(Of(p) is not {} side)return;
        p.teleToLocation(Place(side),Arena);SkillData.getInstance().getSkill(GHOST_WALKING,1)?.applyEffects(p,p);
    }
    protected override void Release(Player p){Blue.Members.Remove(p);Red.Members.Remove(p);p.setTeam(Team.NONE);}
    protected override void Lost(Player p,bool idle)
    {
        if(!forfeit&&(Blue.Members.Count==0)!=(Red.Members.Count==0)){forfeit=true;EndSoon();Shout("Enemy team forfeit!",7);}
        else base.Lost(p,idle);
    }
    protected void ShowTally()=>Tally($"Blue: {Blue.Score} - Red: {Red.Score}");
    public override void onEnterZone(Creature creature,ZoneType zone)
    {
        if(creature.asPlayer() is not {} p||!Inside(p)||Of(p) is not {} side||Over)return;
        if(zone.getName()==Foe(side).Quarters)
        {
            var home=Place(side);if(creature==p)p.teleToLocation(home,Arena);else creature.teleToLocation(home);Note(p,"Entering the enemy headquarters is prohibited!",10);if(creature==p)Trespassed(p,side);
        }
        else if(creature==p&&zone.getName()==side.Quarters)Watch(p);
    }
    protected virtual void Trespassed(Player p,Side side){}
    public override void onExitZone(Creature creature,ZoneType zone)
    {
        if(creature is not Player p||!Inside(p))return;
        Unwatch(p);if(State==Phase.STARTED)p.Effects.stopSkillEffects(GHOST_WALKING);
    }
}
/// <summary>Team vs Team: whoever strikes down more of the others wins.</summary>
internal sealed class TvT():TeamSkirmish(70010)
{
    protected override string Title=>"TvT";
    protected override Location Place(Side side)=>side==Blue?new(147447,46722,-3416):new(151536,46722,-3416);
    protected override void Begin(){base.Begin();Shout("The fight has began!",5);}
    protected override void Killed(Player p,Player killer)
    {
        if(Of(killer) is not {} side||Of(p)==side)return;
        Point(killer);side.Score++;ShowTally();ShowScores();
    }
}
/// <summary>Deathmatch: everyone against everyone. The best takes it all.</summary>
internal sealed class Deathmatch():Skirmish(70011)
{
    readonly Dictionary<Player,Location> risen=[];
    protected override string Title=>"Deathmatch";
    protected override string Host=>"Event Manager";
    protected override int Registration=>1;
    protected override long Wait=>20000;
    protected override int Fight=>3;
    protected override int MinimumLevel=>85;
    protected override bool Clock=>false;
    static Location Place()=>ZoneManager.getInstance().getZoneByName("colosseum_battle"+getRandom(1,3))!.getRandomPoint();
    protected override void Welcome(Npc? host)=>host?.setTitle("Deathmatch Event");
    protected override void Clear()=>risen.Clear();
    protected override void Assemble(){foreach(var p in Fighters){p.setOnSoloEvent(true);p.teleToLocation(Place(),Arena);Hold(p,true);}}
    protected override void Begin(){Shout("The fight has began!",5);foreach(var p in Fighters)Hold(p,false);}
    protected override void Judge(){if(Best is {} winner)winner.addItem(ItemProcessType.REWARD,57,1000000,null,true);}
    protected override void Return(Player p)=>p.teleToLocation(Place(),Arena);
    protected override void Watch(Player p){risen[p]=new(p.X,p.Y,p.Z);base.Watch(p);}
    /// <summary>There are no quarters to leave here, so only who still stands where they rose is idle.</summary>
    protected override void Kick(Player p){if(risen.GetValueOrDefault(p) is {} at&&p.calculateDistance2D(at)<100)base.Kick(p);}
    protected override void Killed(Player p,Player killer){Point(killer);ShowScores();}
}
/// <summary>Capture the Flag: a point for every flag of the others brought to one's own.</summary>
internal sealed class CtF:TeamSkirmish
{
    const int MANAGER=70012,BLUE_HEADQUARTERS=82016,RED_HEADQUARTERS=82017,BLUE_FLAG=13531,RED_FLAG=13534,REACH=70,VICTORIOUS=1034;
    static readonly Location bluePlace=new(148487,46703,-3414,297),redPlace=new(150452,46714,-3414,34490);
    /// <summary>The flag of a side: standing in its place, or in the hands of one of the others.</summary>
    sealed class Flag{internal Npc? Stand;internal Player? Bearer;internal ItemStack? Right,Left;}
    readonly Flag blue=new(),red=new();
    CtF():base(MANAGER){int[] all=[BLUE_HEADQUARTERS,RED_HEADQUARTERS];addTalkId(all);addFirstTalkId(all);}
    protected override string Title=>"CtF";
    protected override int InstanceId=>3050;
    protected override Location Place(Side side)=>ZoneManager.getInstance().getZoneByName(side==Blue?"blue_team_spawn":"red_team_spawn")!.getRandomPoint();
    Flag FlagOf(Side side)=>side==Blue?blue:red;
    static int Item(bool ofBlue)=>ofBlue?BLUE_FLAG:RED_FLAG;
    /// <summary>The flag somebody carries, which is never that of their own side.</summary>
    Flag? Borne(Player p)=>blue.Bearer==p?blue:red.Bearer==p?red:null;
    protected override void Assemble(){base.Assemble();Raise(blue);Raise(red);}
    protected override void Begin(){base.Begin();Shout("Capture The Flag Event Started - Go to flags!",5);}
    void Raise(Flag f)
    {
        f.Stand?.deleteMe();f.Stand=addSpawn(f==blue?BLUE_HEADQUARTERS:RED_HEADQUARTERS,f==blue?bluePlace:redPlace,false,Wait+Fight*MINUTE,false,Arena!.getId());
    }
    protected override void PutAway(){foreach(var f in new[]{blue,red}){Disarm(f);f.Stand?.deleteMe();f.Stand=null;}}
    void Seize(Player p,Flag f)
    {
        var bag=p.P.Bag;f.Bearer=p;f.Right=bag.Worn(Doll.RHAND);f.Left=bag.Worn(Doll.LHAND);
        ItemDesk.Force(p,bag.Add(Item(f==blue),1));p.Locked=true;p.broadcastUserInfo();f.Stand?.deleteMe();f.Stand=null;
    }
    /// <summary>Takes the flag from its bearer, who holds the own weapons again.</summary>
    void Disarm(Flag f)
    {
        if(f.Bearer is not {} p)return;
        var bag=p.P.Bag;int id=Item(f==blue);if(bag.Any(id) is {Worn:true} held)ItemDesk.TakeOff(p,held.Slot,false);
        bag.Remove(id);p.Locked=false;
        foreach(var arm in new[]{f.Right,f.Left})if(arm!=null&&bag.Find(arm.Oid)==arm)ItemDesk.Force(p,arm);
        f.Bearer=null;f.Right=f.Left=null;p.WearSkills();p.Changed();p.broadcastUserInfo();
    }
    protected override void Release(Player p)
    {
        if(Borne(p) is {} f){Disarm(f);if(!Over){Raise(f);if(!p.isOnline()||p.Leaving)Shout(p.getName()+" has logout, Flag returned to base",7,false);}}
        base.Release(p);
    }
    public override string? onFirstTalk(Npc npc,Player player)
    {
        if(npc.getId()==MANAGER)return base.onFirstTalk(npc,player);
        if(!Inside(player)||Of(player) is not {} side||Over)return null;
        var owner=npc.getId()==BLUE_HEADQUARTERS?Blue:Red;var foe=Foe(side);bool near=player.calculateDistance2D(npc)<=REACH;
        if(owner==side)
        {
            if(FlagOf(foe).Bearer!=player){Page(player,npc,FlagOf(side).Bearer==null?"flag_friendly":"flag_friendly_missing",side,player);return null;}
            if(!near)return TooFar(player,npc);
            player.broadcastPacket(new MagicSkillUse(player,npc,VICTORIOUS,1,1,1));Disarm(FlagOf(foe));Raise(FlagOf(foe));
            Arena!.broadcastPacket(new ExShowScreenMessage($"{player.getName()} has captured the {foe.Name} flag!",5000));side.Score++;ShowTally();return null;
        }
        if(FlagOf(foe).Bearer is {} mate){Page(player,npc,"flag_enemy_missing",side,mate);return null;}
        if(!near)return TooFar(player,npc);
        Page(player,npc,"flag_enemy",side,player);Seize(player,FlagOf(foe));
        Arena!.broadcastPacket(new ExShowScreenMessage($"{player.getName()} has taken the {foe.Name} flag!",7000));return null;
    }
    static string? TooFar(Player p,Npc npc){p.sendMessage(npc.getName()+" : Your request cannot be completed.");p.sendMessage(npc.getName()+" : you are not at the correct distance.");return null;}
    void Page(Player p,Npc npc,string page,Side side,Player named)
    {
        var html=new NpcHtmlMessage(npc.getObjectId());html.setFile(p,Pages+page+".html");html.replace("%enemyteam%",Foe(side).Name);html.replace("%team%",side.Name);html.replace("%player%",named.getName());p.sendPacket(html);
    }
    protected override void Trespassed(Player p,Side side)
    {
        if(Borne(p) is not {} f)return;
        Disarm(f);Raise(f);foreach(var foe in Foe(side).Members){startScriptTimer("ENEMY_ENTERED_ZONE",1000,foe);startScriptTimer("FLAG_RETURNED",4000,foe);}
    }
    public override void onTimerEvent(string @event,StatSet? @params,Npc? npc,Player? player)
    {
        if(@event=="ENEMY_ENTERED_ZONE")Note(player!,player!.getName()+" The enemy has entered your zone with the flag",4);
        else if(@event=="FLAG_RETURNED")Note(player!,player!.getName()+" Your flag returned to your base!",3);
        else base.onTimerEvent(@event,@params,npc,player);
    }
    protected override void Killed(Player p,Player killer)
    {
        if(Of(killer) is not {} side||Of(p)==side)return;
        Point(killer);ShowScores();
        foreach(var m in side.Members)m.sendPacket(new CreatureSay(killer,ChatType.WHISPER,killer.getName(),$"I have killed {p.getName()}!"));
        if(Borne(p) is {} f){Disarm(f);Raise(f);Shout($"{killer.getName()} has killed {p.getName()} Flag returned to base!",7,false);}
    }
}
