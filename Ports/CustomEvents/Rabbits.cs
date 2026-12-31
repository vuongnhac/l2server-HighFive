using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>Unseen chests stand on the square of Fantasy Isle. As a rabbit one can make them visible and open them.</summary>
internal sealed class Rabbits:GameEvent
{
    const int NPC_MANAGER=900101,CHEST=900102,EVENT_TIME=10,TOTAL_CHEST_COUNT=75,TRANSFORMATION_ID=105,MAGIC_EYE=629,TORNADO=630;
    static readonly SkillHolder RABBIT_TRANSFORMATION=new(2428,1),RAID_CURSE=new(4515,1);
    static readonly int[][] prizes=[[1540,80,10,15],[1538,60,5,10],[3936,40,5,10],[6387,25,5,10],[22025,15,5,10],[6622,10,1,1],[20034,5,1,1],[20004,1,1,1],[20004,0,1,1]];
    readonly HashSet<Npc> chests=[];
    readonly HashSet<Player> players=[];
    Npc? manager;
    bool active;
    public Rabbits(){addFirstTalkId(NPC_MANAGER,CHEST);addTalkId(NPC_MANAGER);addStartNpc(NPC_MANAGER);addSkillSeeId(CHEST);addAttackId(CHEST);}
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(@event=="900101-1.htm")return @event;
        if(@event=="transform"&&active&&player!=null&&npc!=null)
        {
            if(player.isTransformed()||player.isInStance())player.untransform();
            RABBIT_TRANSFORMATION.getSkill().applyEffects(npc,player);players.Add(player);
        }
        return null;
    }
    public override void onTimerEvent(string @event,StatSet? @params,Npc? npc,Player? player)
    {
        if(@event=="END_RABBITS_EVENT"){Tell("Rabbits Event: Time up!");eventStop();}
        else base.onTimerEvent(@event,@params,npc,player);
    }
    internal override bool eventStart(Player? eventMaker)
    {
        if(active){eventMaker?.sendMessage($"Event {getName()} is already started!");return false;}
        active=true;const long time=EVENT_TIME*60000L;
        manager=addSpawn(NPC_MANAGER,-59227,-56939,-2039,64106);
        for(int i=0;i<=TOTAL_CHEST_COUNT;i++)
            if(addSpawn(CHEST,getRandom(-60653,-58772),getRandom(-58146,-55830),-2030,0,false,time) is {} chest){chest.setImmobilized(true);chest.disableCoreAI(true);chest.setInvisible(true);chests.Add(chest);}
        Tell("Rabbits Event: Chests spawned!");Tell("Rabbits Event: Go to Fantasy Isle and grab some rewards!");Tell($"Rabbits Event: You have {EVENT_TIME} minutes!");
        Tell("Rabbits Event: After that time all chests will disappear...");
        startScriptTimer("END_RABBITS_EVENT",time);return true;
    }
    internal override bool eventStop()
    {
        if(!active)return false;
        active=false;cancelScriptTimers("END_RABBITS_EVENT");
        manager?.deleteMe();manager=null;foreach(var npc in chests)npc.deleteMe();
        chests.Clear();
        foreach(var p in players)if(p.Present&&p.getTransformationId()==TRANSFORMATION_ID)p.untransform();
        players.Clear();Tell("Rabbits Event: Event has finished.");return true;
    }
    public override string? onFirstTalk(Npc npc,Player player)=>npc.getId()+".htm";
    public override void onSkillSee(Npc npc,Player caster,Skill skill,List<WorldObject> targets,bool isSummon)
    {
        if(skill.getId()==TORNADO)
        {
            if(npc.isInvisible()||!targets.Contains(npc)||!chests.Remove(npc))return;
            int chance=getRandom(100);
            if(Array.Find(prizes,d=>chance>d[1]) is {} drop)npc.dropItem(caster,drop[0],getRandom(drop[2],drop[3]));
            npc.deleteMe();
            // Java counts the manager too and so never notices that the last chest is gone.
            if(chests.Count==0){Tell("Rabbits Event: No more chests...");eventStop();}
        }
        else if(skill.getId()==MAGIC_EYE&&npc.isInvisible()&&npc.isInsideRadius2D(caster,skill.getAffectRange()))npc.setInvisible(false);
    }
    public override void onAttack(Npc npc,Player attacker,int damage,bool isSummon,Skill? skill){if(active&&skill?.getId()!=TORNADO)RAID_CURSE.getSkill().applyEffects(npc,attacker);}
}
