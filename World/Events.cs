using System.Reflection;
using HighFiveQuests;
namespace HighFiveWorld;

internal enum Hook {TRAP_ACTION,START,TALK,FIRST_TALK,KILL,ATTACK,SPAWN,SKILL_SEE,SPELL_FINISHED,FACTION_CALL,AGGRO_RANGE_ENTER,CREATURE_SEE,EVENT_RECEIVED,MOVE_FINISHED,NODE_ARRIVED,ROUTE_FINISHED,NPC_HATE,TELEPORT,ACQUIRE_SKILL,ENTER_ZONE,EXIT_ZONE}
/// <summary>Routes world happenings to the scripts registered for an NPC or zone id.</summary>
internal sealed class ScriptEvents
{
    readonly Dictionary<(Hook,int),List<WorldScript>> handlers=[];
    readonly HashSet<int> claimed=[];
    /// <summary>Calls made per script and hook, so tests can prove a registration is live.</summary>
    internal readonly Dictionary<(string Script,Hook Hook),int> Calls=[];
    internal void Register(WorldScript script,Hook hook,int id)
    {
        if(!handlers.TryGetValue((hook,id),out var list))handlers[(hook,id)]=list=[];
        if(!list.Contains(script))list.Add(script);
        if(hook is not (Hook.ENTER_ZONE or Hook.EXIT_ZONE))claimed.Add(id);
    }
    internal void Unregister(WorldScript script){foreach(var list in handlers.Values)list.Remove(script);}
    internal IReadOnlySet<int> Claimed=>claimed;
    internal void Claim(int id)=>claimed.Add(id);
    internal WorldScript[] For(Hook hook,int id)=>handlers.TryGetValue((hook,id),out var list)?[..list]:[];
    internal bool Any(Hook hook,int id)=>handlers.TryGetValue((hook,id),out var list)&&list.Count>0;
    internal IEnumerable<(Hook Hook,int Id)> Of(WorldScript script)=>handlers.Where(h=>h.Value.Contains(script)).Select(h=>h.Key);
    internal void Count(WorldScript s,Hook hook)=>Calls[(s.getName(),hook)]=Calls.GetValueOrDefault((s.getName(),hook))+1;
    void Fire(Hook hook,int id,Action<WorldScript> call)
    {
        foreach(var s in For(hook,id))
        {
            Count(s,hook);
            GameWorld.Guard(()=>call(s));
        }
    }
    internal void Spawned(Npc n){Fire(Hook.SPAWN,n.getId(),s=>s.onSpawn(n));}
    internal void Teleported(Npc n)=>Fire(Hook.TELEPORT,n.getId(),s=>s.onTeleport(n));
    internal void Attacked(Npc n,Player p,int damage,bool summon,Skill? skill)
    {
        Fire(Hook.ATTACK,n.getId(),s=>s.onAttack(n,p,damage,summon,skill));
        if(!n.Removed)GameWorld.Guard(()=>p.Session.QuestAttack(n,damage,summon,skill));
    }
    internal void KilledByMob(Npc n,Npc by)=>Fire(Hook.KILL,n.getId(),s=>{if(n.T.Kind=="FriendlyNpc")s.onKill(n,null!,false);else s.onKillByMob(n,by);});
    internal void Killed(Npc n,Player p,bool summon)
    {
        Fire(Hook.KILL,n.getId(),s=>s.onKill(n,p,summon));
    }
    /// <summary>The quests of whoever struck the last blow.</summary>
    internal void Credited(Npc n,Player p,bool summon)
    {
        if(p.isOnline())GameWorld.Guard(()=>p.Session.QuestKill(n,summon));
    }
    internal void AggroRangeEnter(Npc n,Player p,bool summon)=>Fire(Hook.AGGRO_RANGE_ENTER,n.getId(),s=>s.onAggroRangeEnter(n,p,summon));
    internal void FactionCall(Npc n,Npc caller,Player? attacker,bool summon)=>Fire(Hook.FACTION_CALL,n.getId(),s=>s.onFactionCall(n,caller,attacker,summon));
    internal void SpellFinished(Npc n,Player? p,Skill skill)=>Fire(Hook.SPELL_FINISHED,n.getId(),s=>s.onSpellFinished(n,p,skill));
    internal void MoveFinished(Npc n)=>Fire(Hook.MOVE_FINISHED,n.getId(),s=>s.onMoveFinished(n));
    internal void NodeArrived(Npc n)=>Fire(Hook.NODE_ARRIVED,n.getId(),s=>s.onNodeArrived(n));
    internal void RouteFinished(Npc n)=>Fire(Hook.ROUTE_FINISHED,n.getId(),s=>s.onRouteFinished(n));
    internal void Received(string name,Npc from,Npc to,WorldObject? reference)=>Fire(Hook.EVENT_RECEIVED,to.getId(),s=>s.onEventReceived(name,from,to,reference));
    internal void Trapped(TrapNpc trap,Creature by,TrapAction action)=>Fire(Hook.TRAP_ACTION,trap.getId(),s=>s.onTrapAction(trap,by,action));
    internal bool AllowsHate(Npc n,Player? p,bool summon)
    {
        foreach(var s in For(Hook.NPC_HATE,n.getId()))
        {
            Count(s,Hook.NPC_HATE);
            if(!s.onNpcHate(n,p,summon))return false;
        }
        return true;
    }
    internal void AcquireSkill(Npc n,Player p,Skill skill,AcquireSkillType type)=>Fire(Hook.ACQUIRE_SKILL,n.getId(),s=>s.onAcquireSkill(n,p,skill,type));
    internal void ZoneEntered(Creature c,ZoneType z)=>Fire(Hook.ENTER_ZONE,z.getId(),s=>s.onEnterZone(c,z));
    internal void ZoneLeft(Creature c,ZoneType z)=>Fire(Hook.EXIT_ZONE,z.getId(),s=>s.onExitZone(c,z));
    /// <summary>NPCs within 1000 units see a player's cast.</summary>
    internal void SkillSeen(Creature caster,Skill skill,List<WorldObject> targets)
    {
        if(caster.asPlayer() is not {} p)return;
        foreach(var n in World.getVisibleObjectsInRange<Npc>(p,1000))
            if(!n.isDead())
            {
                Fire(Hook.SKILL_SEE,n.getId(),s=>s.onSkillSee(n,p,skill,targets,caster.isSummon()));
                if(n.Present&&!n.isDead())GameWorld.Guard(()=>p.Session.QuestSkill(n,skill,targets.Contains(n)));
                // Whoever helps the prey of an attackable unit draws some of its anger.
                if(n.Present&&!n.isDead()&&n.isAttackable()&&skill.getEffectPoint()>0&&n.getAI().getIntention()==Intention.ATTACK&&n.Target is {} prey&&targets.Contains(prey))
                    n.addDamageHate(caster,0,skill.getEffectPoint()*150L/(n.getLevel()+7));
            }
    }
    /// <summary>Creature-see: each creature is reported once until it leaves sight.</summary>
    internal void LookAround()
    {
        var world=GameWorld.Current;var lively=world.Lively();
        if(lively.Count==0)return;
        foreach(var n in world.Lookouts.ToArray())
        {
            if(!n.Present||n.isDead()||!world.In(lively,n))continue;
            foreach(var gone in n.Seen.Where(c=>!c.Present||c.InstanceId!=n.InstanceId||!n.isInSurroundingRegion(c)).ToArray())n.Seen.Remove(gone);
            foreach(var c in World.getVisibleObjectsInRange<Creature>(n,PlayerConfig.ALT_PARTY_RANGE))
            {
                if(!n.Present)break;
                if(!c.isInvisible()&&n.Seen.Add(c))Fire(Hook.CREATURE_SEE,n.getId(),s=>s.onCreatureSee(n,c));
            }
        }
    }
}
internal enum EventType {ON_CASTLE_SIEGE_FINISH,ON_CASTLE_SIEGE_START,ON_CREATURE_DEATH,ON_CREATURE_SKILL_USE,ON_DAY_NIGHT_CHANGE,ON_FORT_SIEGE_FINISH,ON_NPC_MANOR_BYPASS,ON_PLAYER_BYPASS,ON_PLAYER_LEVEL_CHANGED,ON_PLAYER_LOGIN,ON_PLAYER_PRESS_TUTORIAL_MARK,ON_PLAYER_PROFESSION_CHANGE}
internal enum ListenerRegisterType {NPC,GLOBAL,GLOBAL_PLAYERS}
[AttributeUsage(AttributeTargets.Method)] internal sealed class RegisterEvent(EventType type):Attribute{public EventType Type=>type;}
[AttributeUsage(AttributeTargets.Method)] internal sealed class RegisterType(ListenerRegisterType type):Attribute{public ListenerRegisterType Type=>type;}
[AttributeUsage(AttributeTargets.Method)] internal sealed class Id(params int[] ids):Attribute{public int[] Ids=>ids;}
/// <summary>Marks a WorldScript subclass that is created by another script instead of the realm.</summary>
[AttributeUsage(AttributeTargets.Class)] internal sealed class HelperScript:Attribute;
internal interface IWorldEvent;
internal sealed record OnCreatureDeath(Creature? Attacker,Creature Target):IWorldEvent{public Creature? getAttacker()=>Attacker;public Creature getTarget()=>Target;}
internal sealed record OnCreatureSkillUse(Creature Caster,Skill Skill,WorldObject? Target):IWorldEvent{public Creature getCaster()=>Caster;public Skill getSkill()=>Skill;public WorldObject? getTarget()=>Target;public List<WorldObject> getTargets()=>Target is Creature c?SkillCaster.Targets(Caster,c,Skill).Cast<WorldObject>().ToList():[];}
internal sealed record OnPlayerLogin(Player Player):IWorldEvent{public Player getPlayer()=>Player;}
internal sealed record OnPlayerLevelChanged(Player Player,int Old,int New):IWorldEvent{public Player getPlayer()=>Player;public int getOldLevel()=>Old;public int getNewLevel()=>New;}
internal sealed record OnPlayerProfessionChange(Player Player,PlayerClass Class,bool Sub):IWorldEvent{public Player getPlayer()=>Player;public bool isSubClass()=>Sub;}
internal sealed record OnPlayerBypass(Player Player,string Command):IWorldEvent{public Player getPlayer()=>Player;public string getCommand()=>Command;}
internal sealed record OnPlayerPressTutorialMark(Player Player,int Mark):IWorldEvent{public Player getPlayer()=>Player;public int getMarkId()=>Mark;}
internal sealed record OnNpcManorBypass(Player Player,Npc Target,int Request,int Manor,bool Next):IWorldEvent
{
    public Player getPlayer()=>Player;public Npc getTarget()=>Target;public int getRequest()=>Request;public int getManorId()=>Manor;public bool isNextPeriod()=>Next;
}
internal sealed record OnDayNightChange(bool Night):IWorldEvent{public bool isNight()=>Night;}
internal sealed record OnCastleSiegeStart(Siege Siege):IWorldEvent,IResidenceEvent{public int Residence=>Siege.getCastle().getResidenceId();public Siege getSiege()=>Siege;}
internal sealed record OnCastleSiegeFinish(Siege Siege):IWorldEvent,IResidenceEvent{public int Residence=>Siege.getCastle().getResidenceId();public Siege getSiege()=>Siege;}
internal sealed record OnFortSiegeFinish(FortSiege Siege):IWorldEvent{public FortSiege getSiege()=>Siege;}
internal class AbstractEventListener(object? owner,EventType type,Action<object> run)
{
    public object? getOwner()=>owner;
    public EventType getType()=>type;
    internal void Run(object e)=>run(e);
}
internal sealed class ConsumerEventListener(Player container,EventType type,Action<object> run,object? owner):AbstractEventListener(owner,type,run)
{
    public Player getContainer()=>container;
}
internal sealed class ListenerContainer
{
    readonly List<(WorldObject? On,int Id,AbstractEventListener Listener)> rows=[];
    public void Add(AbstractEventListener l,WorldObject? on=null,int id=0)=>rows.Add((on,id,l));
    public void removeListenerIf(EventType type,Func<AbstractEventListener,bool> test,WorldObject? on=null)=>rows.RemoveAll(r=>r.Listener.getType()==type&&(on==null||r.On==on)&&test(r.Listener));
    public void removeListener(AbstractEventListener l)=>rows.RemoveAll(r=>r.Listener==l);
    internal void Drop(object owner)=>rows.RemoveAll(r=>r.Listener.getOwner()==owner);
    internal bool Raise(EventType type,WorldObject? on,object e)
    {
        bool any=false;
        foreach(var (target,id,l) in rows.ToArray())
        {
            if(l.getType()!=type||target!=null&&target!=on||id!=0&&on?.getId()!=id)continue;
            any=true;GameWorld.Guard(()=>l.Run(e));
        }
        return any;
    }
}
