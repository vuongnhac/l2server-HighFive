using System.Reflection;
using System.Xml.Linq;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>
/// A script with one instance for the whole realm. Method names and rules follow the Java Quest class,
/// but NPCs, timers and players are the ones every session shares.
/// </summary>
internal abstract class WorldScript
{
    protected static readonly WorldLog LOGGER=Java.LOGGER;
    protected static ScriptEvents Hooks=>GameWorld.Current.Events;
    readonly Dictionary<string,Dictionary<(Npc?,Player?),ScheduledFuture>> timers=[];
    readonly Quest journal;
    /// <summary>Keeps per-player state in the character's saved variables under a private negative id.</summary>
    sealed class Journal:Quest{internal Journal(int id)=>Id=id;}
    protected WorldScript()
    {
        uint hash=2166136261;
        foreach(char c in GetType().Name)hash=(hash^c)*16777619;
        // The converted quests read the newbie guide's progress from one shared record.
        journal=GetType().Name=="NewbieGuide"?Quest.Guide:new Journal(-(1_000_000+(int)(hash%100_000_000)));
    }
    /// <summary>The units it brought into the world while it was set up.</summary>
    readonly List<Npc> crew=[];
    /// <summary>Creates a script and connects it. Its units go with it when it is taken out of service.</summary>
    internal static WorldScript Raise(Type type,Action<WorldScript> register)
    {
        // The constructor already spawns, so its units are gathered before the script is known.
        var before=gathering;var mine=gathering=[];
        try
        {
            var script=(WorldScript)Activator.CreateInstance(type,true)!;register(script);script.crew.AddRange(mine);return script;
        }
        finally{gathering=before;}
    }
    static List<Npc>? gathering;
    /// <summary>Connects the script and gathers what it brings into the world on the way.</summary>
    internal void Rise(){var before=gathering;gathering=crew;try{Initialize();}finally{gathering=before;}}
    internal void Dismiss(){foreach(var n in crew)n.deleteMe();crew.Clear();}
    public virtual string getName()=>GetType().Name;
    public virtual string getScriptName()=>getName();
    /// <summary>Script directory below data/scripts, for its HTML.</summary>
    public string getPath()=>HtmCache.ScriptPath(getName());

    /// <summary>Connects methods carrying event attributes, then lets the script load its data.</summary>
    internal void Initialize()
    {
        foreach(var method in GetType().GetMethods(BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic))
        {
            if(method.GetCustomAttribute<RegisterEvent>() is not {} on)continue;
            var listener=new AbstractEventListener(this,on.Type,e=>
            {
                try{method.Invoke(method.IsStatic?null:this,[e]);}
                catch(TargetInvocationException x) when(x.InnerException!=null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(x.InnerException);}
            });
            var kind=method.GetCustomAttribute<RegisterType>()?.Type??ListenerRegisterType.GLOBAL;
            var world=GameWorld.Current;
            if(kind==ListenerRegisterType.NPC)
                foreach(int id in method.GetCustomAttribute<Id>()?.Ids??throw new InvalidOperationException(getName()+"."+method.Name+" names no NPC"))
                {
                    world.Creatures.Add(listener,null,id);Hooks.Claim(id);
                }
            else if(kind==ListenerRegisterType.GLOBAL_PLAYERS)world.Players.Add(listener);
            else world.Global.Add(listener);
        }
    }
    public virtual void unload()=>unload(true);
    public virtual void unload(bool removeFromList)
    {
        cancelAllScriptTimers();
        Hooks.Unregister(this);
        GameWorld.Current.Players.Drop(this);GameWorld.Current.Creatures.Drop(this);GameWorld.Current.Global.Drop(this);
    }

    // Callbacks. A script overrides the ones it registers for.
    public virtual string? onEvent(string @event,Npc? npc,Player? player)=>null;
    public virtual void onTimerEvent(string @event,StatSet? @params,Npc? npc,Player? player)=>onTimerEvent(@event,npc,player);
    public virtual void onTimerEvent(string @event,Npc? npc,Player? player)=>notifyEvent(@event,npc,player);
    public virtual string? onTalk(Npc npc,Player talker)=>null;
    public virtual string? onFirstTalk(Npc npc,Player player)=>null;
    public virtual void onSpawn(Npc npc){}
    /// <summary>A unit registered for kills fell to another NPC.</summary>
    public virtual void onKillByMob(Npc npc,Npc killer){}
    public virtual void onKill(Npc npc,Player killer,bool isSummon){}
    public virtual void onAttack(Npc npc,Player attacker,int damage,bool isSummon,Skill? skill)=>onAttack(npc,attacker,damage,isSummon);
    public virtual void onAttack(Npc npc,Player attacker,int damage,bool isSummon){}
    public virtual void onSkillSee(Npc npc,Player caster,Skill skill,List<WorldObject> targets,bool isSummon){}
    public virtual void onSpellFinished(Npc npc,Player? player,Skill skill){}
    public virtual void onFactionCall(Npc npc,Npc caller,Player? attacker,bool isSummon){}
    public virtual void onAggroRangeEnter(Npc npc,Player player,bool isSummon){}
    public virtual void onCreatureSee(Npc npc,Creature creature){}
    public virtual string? onEventReceived(string eventName,Npc sender,Npc receiver,WorldObject? reference)=>null;
    public virtual void onMoveFinished(Npc npc){}
    public virtual void onNodeArrived(Npc npc){}
    public virtual void onRouteFinished(Npc npc){}
    public virtual bool onNpcHate(Npc npc,Player? player,bool isSummon)=>true;
    public virtual void onTeleport(Npc npc){}
    public virtual void onAcquireSkill(Npc npc,Player player,Skill skill,AcquireSkillType type){}
    public virtual void onEnterZone(Creature creature,ZoneType zone){}
    public virtual void onExitZone(Creature creature,ZoneType zone){}
    public virtual void actionForEachPlayer(Player player,Npc npc,bool isSummon){}
    public virtual void onTrapAction(TrapNpc trap,Creature trigger,TrapAction action){}
    protected virtual void onLoad(){}
    /// <summary>The realm goes down; what must outlast it is stored now.</summary>
    public virtual void onSave(){}

    // Entry points used by the server
    /// <summary>Asks for the static spawns of units the script looks up without listening to them.</summary>
    protected static void needsNpc(params int[] ids){foreach(int id in ids)GameWorld.Current.Events.Claim(id);}
    public void notifyEvent(string @event,Npc? npc,Player? player)=>showResult(player,onEvent(@event,npc,player),npc);
    internal void notifyTalk(Npc npc,Player player)=>showResult(player,onTalk(npc,player),npc);
    internal void notifyFirstTalk(Npc npc,Player player)=>showResult(player,onFirstTalk(npc,player),npc);

    // Registration
    /// <summary>What this script listens to.</summary>
    internal IEnumerable<(Hook Hook,int Id)> Watching=>Hooks.Of(this);
    internal bool Watches(int npc)=>Watching.Any(w=>w.Id==npc&&w.Hook is not (Hook.ENTER_ZONE or Hook.EXIT_ZONE));
    void On(Hook hook,IEnumerable<int> ids){foreach(int id in ids)Hooks.Register(this,hook,id);}
    public void addStartNpc(params int[] ids)=>On(Hook.START,ids);
    public void addStartNpc(IEnumerable<int> ids)=>On(Hook.START,ids);
    public void addTalkId(params int[] ids)=>On(Hook.TALK,ids);
    public void addTalkId(IEnumerable<int> ids)=>On(Hook.TALK,ids);
    public void addFirstTalkId(params int[] ids)=>On(Hook.FIRST_TALK,ids);
    public void addFirstTalkId(IEnumerable<int> ids)=>On(Hook.FIRST_TALK,ids);
    public void addKillId(params int[] ids)=>On(Hook.KILL,ids);
    public void addKillId(IEnumerable<int> ids)=>On(Hook.KILL,ids);
    public void addAttackId(params int[] ids)=>On(Hook.ATTACK,ids);
    public void addAttackId(IEnumerable<int> ids)=>On(Hook.ATTACK,ids);
    public void addSpawnId(params int[] ids)=>On(Hook.SPAWN,ids);
    public void addSpawnId(IEnumerable<int> ids)=>On(Hook.SPAWN,ids);
    public void addSkillSeeId(params int[] ids)=>On(Hook.SKILL_SEE,ids);
    public void addSkillSeeId(IEnumerable<int> ids)=>On(Hook.SKILL_SEE,ids);
    public void addSpellFinishedId(params int[] ids)=>On(Hook.SPELL_FINISHED,ids);
    public void addSpellFinishedId(IEnumerable<int> ids)=>On(Hook.SPELL_FINISHED,ids);
    public void addFactionCallId(params int[] ids)=>On(Hook.FACTION_CALL,ids);
    public void addAggroRangeEnterId(params int[] ids)=>On(Hook.AGGRO_RANGE_ENTER,ids);
    public void addAggroRangeEnterId(IEnumerable<int> ids)=>On(Hook.AGGRO_RANGE_ENTER,ids);
    public void addCreatureSeeId(params int[] ids)=>On(Hook.CREATURE_SEE,ids);
    public void addCreatureSeeId(IEnumerable<int> ids)=>On(Hook.CREATURE_SEE,ids);
    public void addEventReceivedId(params int[] ids)=>On(Hook.EVENT_RECEIVED,ids);
    public void addEventReceivedId(IEnumerable<int> ids)=>On(Hook.EVENT_RECEIVED,ids);
    public void addMoveFinishedId(params int[] ids)=>On(Hook.MOVE_FINISHED,ids);
    public void addNodeArrivedId(params int[] ids)=>On(Hook.NODE_ARRIVED,ids);
    public void addRouteFinishedId(params int[] ids)=>On(Hook.ROUTE_FINISHED,ids);
    public void addNpcHateId(params int[] ids)=>On(Hook.NPC_HATE,ids);
    public void addTeleportId(params int[] ids)=>On(Hook.TELEPORT,ids);
    public void addAcquireSkillId(params int[] ids)=>On(Hook.ACQUIRE_SKILL,ids);
    public void addEnterZoneId(params int[] ids)=>On(Hook.ENTER_ZONE,ids);
    public void addTrapActionId(params int[] ids)=>On(Hook.TRAP_ACTION,ids);
    public void addExitZoneId(params int[] ids)=>On(Hook.EXIT_ZONE,ids);
    void Siege(EventType type,Action<object> run,int[] castles)
        =>GameWorld.Current.Global.Add(new AbstractEventListener(this,type,e=>{if(castles.Contains(((IResidenceEvent)e).Residence))run(e);}));
    public void setCastleSiegeStartId(Action<OnCastleSiegeStart> run,params int[] castles)=>Siege(EventType.ON_CASTLE_SIEGE_START,e=>run((OnCastleSiegeStart)e),castles);
    public void setCastleSiegeFinishId(Action<OnCastleSiegeFinish> run,params int[] castles)=>Siege(EventType.ON_CASTLE_SIEGE_FINISH,e=>run((OnCastleSiegeFinish)e),castles);

    // Timers. A second timer with the same name, NPC and player is ignored while the first still runs.
    public void startScriptTimer(string name,StatSet? @params,long delay,long period,Npc? npc,Player? player)
    {
        if(!timers.TryGetValue(name,out var own))timers[name]=own=[];
        var key=(npc,player);
        if(own.ContainsKey(key))return;
        ScheduledFuture? task=null;
        void Run()
        {
            if(period<=0&&own.TryGetValue(key,out var current)&&current==task)own.Remove(key);
            onTimerEvent(name,@params,npc,player);
        }
        own[key]=task=period>0?ThreadPool.scheduleAtFixedRate(Run,delay,period):ThreadPool.schedule(Run,delay);
    }
    public void startScriptTimer(string name,StatSet? @params,long time,Npc? npc,Player? player)=>startScriptTimer(name,@params,time,0,npc,player);
    public void startScriptTimer(string name,StatSet? @params,long time)=>startScriptTimer(name,@params,time,0,null,null);
    public void startScriptTimer(string name,StatSet? @params,long time,Npc? npc)=>startScriptTimer(name,@params,time,0,npc,null);
    public void startScriptTimer(string name,long time,Npc? npc,Player? player)=>startScriptTimer(name,null,time,0,npc,player);
    public void startScriptTimer(string name,long time,Npc? npc,Player? player,bool repeating)=>startScriptTimer(name,null,time,repeating?time:0,npc,player);
    public void startScriptTimer(string name,long delay,long period,Npc? npc,Player? player)=>startScriptTimer(name,null,delay,period,npc,player);
    public void startScriptTimer(string name,long time)=>startScriptTimer(name,null,time,0,null,null);
    public void startScriptTimer(string name,long time,Npc? npc)=>startScriptTimer(name,null,time,0,npc,null);
    public void startScriptTimer(string name,long time,Player? player)=>startScriptTimer(name,null,time,0,null,player);
    public void startScriptTimer(string name,long time,bool repeating)=>startScriptTimer(name,null,time,repeating?time:0,null,null);
    public void startScriptTimer(string name,long time,Npc? npc,bool repeating)=>startScriptTimer(name,null,time,repeating?time:0,npc,null);
    public void startScriptTimer(string name,long time,Player? player,bool repeating)=>startScriptTimer(name,null,time,repeating?time:0,null,player);
    public void startScriptTimer(string name,long delay,long period)=>startScriptTimer(name,null,delay,period,null,null);
    public void startScriptTimer(string name,long delay,long period,Npc? npc)=>startScriptTimer(name,null,delay,period,npc,null);
    public bool hasScriptTimer(string name,Npc? npc=null,Player? player=null)=>timers.TryGetValue(name,out var own)&&own.ContainsKey((npc,player));
    public void cancelScriptTimer(string name,Npc? npc=null,Player? player=null)
    {
        if(timers.TryGetValue(name,out var own)&&own.Remove((npc,player),out var task))task.cancel(false);
    }
    public void cancelScriptTimer(string name,Player? player)=>cancelScriptTimer(name,null,player);
    public void cancelScriptTimers(string name)
    {
        if(!timers.Remove(name,out var own))return;
        foreach(var task in own.Values)task.cancel(false);
        own.Clear();
    }
    /// <summary>A unit or player that is gone for good takes its timers along.</summary>
    internal void CancelTimersOf(WorldObject o)
    {
        foreach(var own in timers.Values)
            foreach(var key in own.Keys.Where(k=>k.Item1==o||k.Item2==o).ToArray())if(own.Remove(key,out var task))task.cancel(false);
    }
    public void cancelAllScriptTimers(){foreach(string name in timers.Keys.ToArray())cancelScriptTimers(name);}
    /// <summary>Timers waiting now, so tests can check that a script left none behind.</summary>
    internal int PendingTimers=>timers.Values.Sum(t=>t.Count);

    // Spawns
    public static Npc? addSpawn(Npc? summoner,int npcId,int x,int y,int z,int heading,bool randomOffset,long despawnDelay,bool isSummonSpawn,int instanceId)
    {
        if(x==0&&y==0){LOGGER.severe("addSpawn(): invalid spawn coordinates for NPC #"+npcId);return null;}
        if(NpcData.getInstance().getTemplate(npcId)==null){LOGGER.warning("Could not spawn NPC #"+npcId);return null;}
        if(randomOffset)
        {
            x+=Rnd.get(50,100)*(Rnd.nextBoolean()?-1:1);
            y+=Rnd.get(50,100)*(Rnd.nextBoolean()?-1:1);
        }
        var spawn=new SpawnPoint(npcId);
        spawn.setInstanceId(instanceId);spawn.setHeading(heading);spawn.setXYZ(x,y,z);spawn.stopRespawn();
        var npc=spawn.doSpawn(isSummonSpawn);
        if(npc!=null)gathering?.Add(npc);
        if(npc==null)return null;
        if(despawnDelay>0)npc.scheduleDespawn(despawnDelay);
        if(summoner!=null)npc.setSummoner(summoner);
        return npc;
    }
    public static Npc? addSpawn(int npcId,int x,int y,int z,int heading,bool randomOffset=false,long despawnDelay=0,bool isSummonSpawn=false,int instanceId=0)
        =>addSpawn(null,npcId,x,y,z,heading,randomOffset,despawnDelay,isSummonSpawn,instanceId);
    public static Npc? addSpawn(int npcId,IPositionable at)=>addSpawn(null,npcId,at.getX(),at.getY(),at.getZ(),at.getHeading(),false,0,false,0);
    public static Npc? addSpawn(int npcId,Location at,int instanceId)=>addSpawn(null,npcId,at.getX(),at.getY(),at.getZ(),at.getHeading(),false,0,false,instanceId);
    public static Npc? addSpawn(int npcId,IPositionable at,bool isSummonSpawn)=>addSpawn(null,npcId,at.getX(),at.getY(),at.getZ(),at.getHeading(),false,0,isSummonSpawn,0);
    public static Npc? addSpawn(int npcId,IPositionable at,bool randomOffset,long despawnDelay,bool isSummonSpawn=false,int instanceId=0)
        =>addSpawn(null,npcId,at.getX(),at.getY(),at.getZ(),at.getHeading(),randomOffset,despawnDelay,isSummonSpawn,instanceId);
    public static Npc? addSpawn(Npc summoner,int npcId,IPositionable at,bool randomOffset,long despawnDelay)
        =>addSpawn(summoner,npcId,at.getX(),at.getY(),at.getZ(),at.getHeading(),randomOffset,despawnDelay,false,0);
    public Npc? addMinion(Npc master,int minion)=>MinionList.spawnMinion(master,minion);
    /// <summary>World traps are scenery that cannot be harmed.</summary>
    public TrapNpc? addTrap(int trapId,int x,int y,int z,int heading,int instanceId)
    {
        if(NpcData.getInstance().getTemplate(trapId) is not {} species)return null;
        var trap=new TrapNpc(species){InstanceId=instanceId,Heading=heading};
        trap.setInvul(true);trap.spawnMe(x,y,z);return trap;
    }

    // Behaviour requests
    public static void addAttackDesire(Npc npc,Creature target)=>addAttackDesire(npc,target,999);
    public static void addAttackDesire(Npc npc,Creature target,int desire)
    {
        if(npc.isAttackable())npc.addDamageHate(target,0,desire);
        npc.setRunning();npc.getAI().setIntentionAttack(target);
    }
    public static void addSkillCastDesire(Npc npc,Creature target,Skill skill,int desire)
    {
        if(npc.isAttackable())npc.addDamageHate(target,0,desire);
        npc.setTarget(target);npc.getAI().setIntentionCast(skill,target);
    }
    public static void addSkillCastDesire(Npc npc,Creature target,SkillHolder skill,int desire)=>addSkillCastDesire(npc,target,skill.getSkill(),desire);

    // Dialogs
    public bool showResult(Player? player,string? res,Npc? npc=null)
    {
        if(string.IsNullOrEmpty(res)||player==null)return true;
        if(res.EndsWith(".htm")||res.EndsWith(".html"))showHtmlFile(player,res,npc);
        else if(res.StartsWith("<html"))
        {
            player.sendPacket(new NpcHtmlMessage(npc?.ObjectId??0,res.Replace("%playername%",player.getName())));
            player.sendPacket(ActionFailed.STATIC_PACKET);
        }
        else player.sendMessage(res);
        return false;
    }
    public string? showHtmlFile(Player player,string filename,Npc? npc=null)
    {
        string? content=getHtm(player,filename);
        if(content==null)return null;
        if(npc!=null)content=content.Replace("%objectId%",JInteger.toString(npc.ObjectId));
        player.sendPacket(new NpcHtmlMessage(npc?.ObjectId??0,content.Replace("%playername%",player.getName())));
        player.sendPacket(ActionFailed.STATIC_PACKET);
        return content;
    }
    public string getHtm(Player? player,string file)
    {
        var cache=HtmCache.getInstance();
        string? text=file.StartsWith("data/")?cache.getHtm(player,file):null;
        text??=cache.getHtm(player,"data/scripts/"+getPath()+"/"+file);
        if(text==null)LOGGER.warning(getName()+": missing HTML "+file);
        return text!;
    }
    public static string getNoQuestMsg(Player player)=>HtmCache.getInstance().getHtm(player,"data/html/noquest.htm")??"<html><body>You are either not on a quest that involves this NPC, or you don't meet this NPC's minimum quest requirements.</body></html>";

    // Players
    public QuestState? getQuestState(Player player,bool create)=>journal.getQuestState(player.Q,create);
    public QuestState newQuestState(Player player)=>journal.getQuestState(player.Q,true)!;
    public static bool haveNRMemo(QuestState q,int id)=>Quest.haveNRMemo(q,id);
    public static void setNRMemo(QuestState q,int id)=>Quest.setNRMemo(q,id);
    public static void setNRMemoState(QuestState q,int id,int value)=>Quest.setNRMemoState(q,id,value);
    public static int getNRMemoState(QuestState q,int id)=>Quest.getNRMemoState(q,id);
    /// <summary>One-time quests are finished or merely known; the flag is that state.</summary>
    public static int getOneTimeQuestFlag(Player talker,int quest)=>ScriptManager.getInstance().getQuest(quest)?.getQuestState(talker,true)?.isCompleted()==true?1:0;
    public static void setOneTimeQuestFlag(Player talker,int quest,int flag)=>ScriptManager.getInstance().getQuest(quest)?.getQuestState(talker,true)?.setState(flag==1?Phase.COMPLETED:Phase.STARTED);
    public static bool takeAllItems(Player player,params ItemHolder[] items)
    {
        if(items.Any(i=>getQuestItemsCount(player,i.Id)<i.Count))return false;
        foreach(var i in items)takeItems(player,i.Id,i.Count);
        return true;
    }
    public static T getRandomEntry<T>(List<T> items)=>getRandomEntry((ICollection<T>)items);
    public static int getRandom(int max)=>Rnd.get(max);
    public static int getRandom(int min,int max)=>Rnd.get(min,max);
    public static bool getRandomBoolean()=>Rnd.nextBoolean();
    public static T getRandomEntry<T>(params T[] items)=>items.Length==0?default!:items[Rnd.get(items.Length)];
    public static T getRandomEntry<T>(ICollection<T> items)=>items.Count==0?default!:items.ElementAt(Rnd.get(items.Count));
    public static Player? getRandomPartyMember(Player? player)
    {
        if(player?.getParty()?.getMembers().Where(m=>m.InstanceId==player.InstanceId).ToList() is {Count:>0} members)return members[Rnd.get(members.Count)];
        return player;
    }
    public void executeForEachPlayer(Player player,Npc npc,bool isSummon,bool includeParty,bool includeCommandChannel)
    {
        List<Player> all=[player];
        if((includeParty||includeCommandChannel)&&player.getParty() is {} party)
        {
            if(includeCommandChannel&&party.getCommandChannel() is {} channel)all=channel.getMembers();
            else if(includeParty)all=party.getMembers();
        }
        foreach(var member in all)actionForEachPlayer(member,npc,isSummon);
    }
    public static long getQuestItemsCount(Player player,int item)=>player.getInventory().getInventoryItemCount(item,-1);
    public static bool hasQuestItems(Player player,params int[] items)=>items.Length>0&&items.All(i=>getQuestItemsCount(player,i)>0);
    public static bool hasAtLeastOneQuestItem(Player player,params int[] items)=>items.Any(i=>getQuestItemsCount(player,i)>0);
    public static void giveItems(Player player,int item,long count){count=QuestRates.Given(item,count);if(count>0)player.addItem(ItemProcessType.QUEST,item,count,player,true);}
    public static void giveItems(Player player,int item,long count,int enchant)=>giveItems(player,item,count);
    public static void giveItems(Player player,ItemHolder item)=>giveItems(player,item.Id,item.Count);
    public static void rewardItems(Player player,int item,long count){count=QuestRates.Reward(item,count);if(count>0)player.addItem(ItemProcessType.QUEST,item,count,player,true);}
    public static void giveAdena(Player player,long count,bool applyRates){if(applyRates)rewardItems(player,57,count);else giveItems(player,57,count);}
    public static bool takeItems(Player player,int item,long amount)
    {
        long owned=getQuestItemsCount(player,item),taken=amount<0?owned:Math.Min(owned,amount);
        if(taken>0)player.destroyItemByItemId(ItemProcessType.QUEST,item,taken,player,true);
        return true;
    }
    // C# would otherwise prefer the variable list for two plain numbers, which Java never does.
    public static bool takeItems(Player player,int item,int amount)=>takeItems(player,item,(long)amount);
    public static bool takeItems(Player player,int amount,params int[] items)
    {
        foreach(int item in items)takeItems(player,item,(long)amount);
        return true;
    }
    public static void addExpAndSp(Player player,long exp,int sp)
    {
        (exp,sp)=QuestRates.Privileged(player,exp,sp);player.addExpAndSp((long)(exp*RatesConfig.RATE_QUEST_REWARD_XP),(int)(sp*RatesConfig.RATE_QUEST_REWARD_SP));
        CafePoints.Hunted(player,exp*RatesConfig.RATE_QUEST_REWARD_XP);
    }
    public static void playSound(Player player,string sound)=>player.sendPacket(new PlaySound(sound));
    public static void playSound(Player player,PlaySound sound)=>player.sendPacket(sound);
    public static void addRadar(Player player,int x,int y,int z)=>player.sendPacket(new RawPacket(Packets.RadarControl(0,1,x,y,z)));
    public static void removeRadar(Player player,int x,int y,int z)=>player.sendPacket(new RawPacket(Packets.RadarControl(1,1,x,y,z)));
    public static void clearRadar(Player player)=>player.sendPacket(new RawPacket(Packets.RadarControl(2,2,0,0,0)));
    public static void playMovie(Player player,Movie movie)=>player.playMovie(movie);
    public static void playMovie(ICollection<Player> players,Movie movie){foreach(var p in players.ToArray())p.playMovie(movie);}
    public static void playMovie(WorldInstance? instance,Movie movie){foreach(var p in instance?.getPlayers()??[])p.playMovie(movie);}
    public static void showOnScreenMsg(Player player,string text,int time)=>player.sendPacket(new ExShowScreenMessage(text,time));
    public static void showOnScreenMsg(Player player,NpcStringId id,int position,int time,params string[] values)=>player.sendPacket(new ExShowScreenMessage(id,position,time,values));
    public static void showOnScreenMsg(Player player,NpcStringId id,int position,int time,bool effect,params string[] values)=>player.sendPacket(new ExShowScreenMessage(id,position,time,effect,values));
    public static void showOnScreenMsg(Player player,SystemMessageId id,int position,int time,params string[] values)=>player.sendPacket(new ExShowScreenMessage(id,position,time,values));
    public static void teleportPlayer(Player player,Location to,int instanceId)=>teleportPlayer(player,to,instanceId,true);
    public static void teleportPlayer(Player player,Location to,int instanceId,bool randomOffset)
        =>player.teleToLocation(to,randomOffset?PlayerConfig.MAX_OFFSET_ON_TELEPORT:0,InstanceManager.getInstance().getInstance(instanceId));

    // Doors
    public Door? getDoor(int id,int instanceId)=>instanceId<=0?DoorData.getInstance().getDoor(id):InstanceManager.getInstance().getInstance(instanceId)?.getDoor(id);
    public void openDoor(int id,int instanceId=0){if(getDoor(id,instanceId) is {} door)door.openMe();else LOGGER.warning(getName()+" opens missing door "+id);}
    public void closeDoor(int id,int instanceId=0){if(getDoor(id,instanceId) is {} door)door.closeMe();else LOGGER.warning(getName()+" closes missing door "+id);}

    // XML data
    public virtual void load(){}
    public virtual bool isValidating()=>true;
    public static void castSkill(Npc? npc,Creature target,Skill skill){npc?.setTarget(target);npc?.doCast(skill);}
    public virtual void castSkill(Npc npc,Creature target,SkillHolder skill)=>castSkill(npc,target,skill.getSkill());
    public virtual void parseDocument(Document document,JFile file)=>throw new InvalidOperationException(getName()+" reads no data file");
    /// <summary>Lets a test read another version of a data file without touching the one on disk.</summary>
    [ThreadStatic] internal static Func<string,XDocument,XDocument>? Amend;
    protected void parseDatapackFile(string path)
    {
        var file=XDocument.Load(HtmCache.Resolve(path));
        parseDocument(new Document(Amend?.Invoke(path,file)??file),new(path));
    }
    static string? Attribute(NamedNodeMap attributes,string name)=>attributes.Value(name);
    public static int parseInteger(NamedNodeMap attributes,string name)=>Attribute(attributes,name) is {} v?JInteger.parseInt(v):throw new InvalidDataException("Missing attribute "+name);
    public static int parseInteger(NamedNodeMap attributes,string name,int fallback)=>Attribute(attributes,name) is {} v?JInteger.parseInt(v):fallback;
    public static bool parseBoolean(NamedNodeMap attributes,string name,bool fallback)=>Attribute(attributes,name) is {} v?JBoolean.parseBoolean(v):fallback;
    public static string parseString(NamedNodeMap attributes,string name)=>Attribute(attributes,name)??throw new InvalidDataException("Missing attribute "+name);
    public static string parseString(NamedNodeMap attributes,string name,string fallback)=>Attribute(attributes,name)??fallback;
}
internal interface IResidenceEvent{int Residence {get;}}
/// <summary>Scripts bound to instance templates that share one entry procedure.</summary>
internal abstract class InstanceScript:WorldScript
{
    readonly HashSet<int> templates;
    protected InstanceScript(params int[] templates)
    {
        if(templates.Length==0)throw new InvalidOperationException("No template ids were provided!");
        this.templates=[..templates];
    }
    public ISet<int> getTemplateId()=>templates;
    public bool isInInstance(WorldInstance? instance)=>instance!=null&&templates.Contains(instance.getTemplateId());
    public WorldInstance? getPlayerInstance(Player player)=>InstanceManager.getInstance().getPlayerInstance(player,false);
    public static void showOnScreenMsg(WorldInstance instance,NpcStringId id,int position,int time,params string[] values)=>instance.broadcastPacket(new ExShowScreenMessage(id,position,time,values));
    public static void showOnScreenMsg(WorldInstance instance,NpcStringId id,int position,int time,bool effect,params string[] values)=>instance.broadcastPacket(new ExShowScreenMessage(id,position,time,effect,values));
    protected virtual void enterInstance(Player player,Npc npc,int templateId)
    {
        const SystemMessageId Other=SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON;
        var manager=InstanceManager.getInstance();
        if(getPlayerInstance(player) is {} current)
        {
            if(current.getTemplateId()!=templateId)player.sendPacket(Other);
            else onEnter(player,current,false);
            return;
        }
        if(manager.getInstanceTemplate(templateId) is not {} template){LOGGER.warning(player+" wants to create instance with unknown template id "+templateId);return;}
        // No shipped template declares group conditions, so the scripts gather parties themselves.
        List<Player> group=[player];
        if(!validateConditions(group,npc,template))return;
        if(template.MaxWorlds!=-1&&manager.getWorldCount(templateId)>=template.MaxWorlds)
        {
            player.sendPacket(SystemMessageId.THE_NUMBER_OF_INSTANT_ZONES_THAT_CAN_BE_CREATED_HAS_BEEN_EXCEEDED_PLEASE_TRY_AGAIN_LATER);return;
        }
        foreach(var member in group)
        {
            if(getPlayerInstance(member)!=null){foreach(var p in group)p.sendPacket(Other);return;}
            if(manager.getInstanceTime(member,templateId)>0)
            {
                foreach(var p in group)p.sendPacket(new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET).addString(member.getName()));
                return;
            }
        }
        var instance=manager.createInstance(template,player)!;
        foreach(var member in group){instance.addAllowed(member);onEnter(member,instance,true);}
        if(instance.getReenterType()==InstanceReenterType.ON_ENTER)instance.setReenterTime();
    }
    public virtual void onEnter(Player player,WorldInstance instance,bool isFirstEntry)=>teleportPlayerIn(player,instance);
    public virtual void teleportPlayerIn(Player player,WorldInstance instance)
    {
        if(instance.getEnterLocation() is {} at)player.teleToLocation(at,instance);
        else LOGGER.warning("Missing start location for instance "+instance);
    }
    protected virtual void teleportPlayerOut(Player player,WorldInstance instance)=>instance.ejectPlayer(player);
    protected void finishInstance(Player player)=>player.getWorldInstance()?.finishInstance();
    protected void finishInstance(Player player,int minutes)=>player.getWorldInstance()?.finishInstance(minutes);
    protected virtual bool validateConditions(List<Player> group,Npc npc,InstanceTemplate template)=>true;
}

// The slice of org.w3c.dom that parseDocument implementations use.
internal sealed record JFile(string Path){public string getName()=>System.IO.Path.GetFileName(Path);public string getPath()=>Path;}
internal class Node(XNode node)
{
    internal readonly XNode X=node;
    static Node? Wrap(XNode? n)=>n==null?null:new(n);
    public Node? getFirstChild()=>X is XContainer c?Wrap(c.FirstNode):null;
    public Node? getNextSibling()=>Wrap(X.NextNode);
    /// <summary>Null for elements, as in org.w3c.dom.</summary>
    public string? getNodeValue()=>X switch{XText t=>t.Value,XComment c=>c.Value,_=>null};
    public string getNodeName()=>X switch{XElement e=>e.Name.LocalName,XText=>"#text",XComment=>"#comment",XDocument=>"#document",_=>""};
    public string getTextContent()=>X switch{XElement e=>e.Value,XText t=>t.Value,_=>""};
    public NamedNodeMap getAttributes()=>new((X as XElement)?.Attributes().ToDictionary(a=>a.Name.LocalName,a=>a.Value)??[]);
}
internal sealed class Document(XDocument source):Node(source);
internal sealed class NamedNodeMap(Dictionary<string,string> values)
{
    internal string? Value(string name)=>values.GetValueOrDefault(name);
    public Attr? getNamedItem(string name)=>values.TryGetValue(name,out var v)?new(name,v):null;
    public int getLength()=>values.Count;
}
internal sealed record Attr(string Name,string Text){public string getNodeValue()=>Text;public string getNodeName()=>Name;}
