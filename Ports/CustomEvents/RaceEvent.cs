using System.Globalization;
using HighFiveQuests;
namespace HighFiveWorld;

/// <summary>A race on foot from Dion to a place nobody knows beforehand. Only who arrives in the shape given at the start can win.</summary>
internal sealed class RaceEvent:GameEvent
{
    const int REGISTER_TIME=5,RACE_TIME=10,START_NPC=900103,STOP_NPC=900104,FROG=6201,NEAR=500,HASTE=268,TOTEM=298;
    const ChatType BATTLEFIELD=(ChatType)20;
    static readonly Location start=new(18429,145861,-3090,35000);
    static readonly (string Name,Location At)[] finishes=[("Heretic catacomb enterance",new(39177,144345,-3650)),("Dion castle bridge",new(22294,155892,-2950)),("Floran village enterance",new(16537,169937,-3500)),("Floran fort gate",new(7644,150898,-2890))];
    static readonly (int Item,int Count)[] rewards=[(6622,2),(9625,2),(9626,2),(9627,2),(9546,5),(9547,5),(9548,5),(9549,5),(9550,5),(9551,5),(9574,3),(9575,2),(9576,1),(20034,1)];
    readonly HashSet<Player> players=[];
    readonly List<Npc> npcs=[];
    Npc? host;
    Location? finish;
    bool active,started;
    int form=FROG;
    /// <summary>The name in the pages and commands; the class cannot have it, because the peoples of the world are called so.</summary>
    public override string getName()=>"Race";
    public RaceEvent(){addStartNpc(START_NPC,STOP_NPC);addFirstTalkId(START_NPC,STOP_NPC);addTalkId(START_NPC,STOP_NPC);}
    public override void onTimerEvent(string @event,StatSet? @params,Npc? npc,Player? player)
    {
        switch(@event)
        {
            case "START_RACE":Go();break;
            case "TIME_UP":Tell("Time up, nobody wins!");eventStop();break;
            default:base.onTimerEvent(@event,@params,npc,player);break;
        }
    }
    Npc? Post(int id,Location at){var npc=addSpawn(id,at);if(npc!=null)npcs.Add(npc);return npc;}
    internal override bool eventStart(Player? eventMaker)
    {
        if(active)return false;
        active=true;host=Post(START_NPC,start);
        Tell("* Race Event started! *");Tell($"Visit Event Manager in Dion village and signup, you have {REGISTER_TIME} min before Race Start...");
        startScriptTimer("START_RACE",REGISTER_TIME*60000L);return true;
    }
    void Go()
    {
        if(players.Count==0){Tell("Race aborted, nobody signup.");eventStop();return;}
        started=true;Tell("Race started!");
        var (name,at)=getRandomEntry(finishes);finish=at;Post(STOP_NPC,at);
        foreach(var p in players.ToArray())
        {
            if(!p.Present){players.Remove(p);continue;}
            if(host!=null&&p.isInsideRadius2D(host,NEAR))
            {
                Whisper(p,"Race started! Go find Finish NPC as fast as you can... He is located near "+name);Change(p);addRadar(p,at.getX(),at.getY(),at.getZ());
            }
            else{Whisper(p,"I told you stay near me right? Distance was too high, you are excluded from race");players.Remove(p);}
        }
        startScriptTimer("TIME_UP",RACE_TIME*60000L);
    }
    internal override bool eventStop()
    {
        if(!active)return false;
        active=started=false;cancelScriptTimers("START_RACE");cancelScriptTimers("TIME_UP");
        foreach(var p in players.ToArray())if(p.Present){p.untransform();p.teleToLocation(start.getX(),start.getY(),start.getZ());}
        players.Clear();foreach(var npc in npcs)npc.deleteMe();
        npcs.Clear();host=null;finish=null;Tell("* Race Event finished *");return true;
    }
    internal override bool eventBypass(Player player,string bypass)
    {
        if(bypass.StartsWith("skill",StringComparison.Ordinal))
        {
            if(started)player.sendMessage("Race already started, you cannot change transform skill now");
            else if(int.TryParse(bypass[5..],CultureInfo.InvariantCulture,out int id)&&SkillData.getInstance().getSkill(id,1) is {} skill){form=id;player.sendMessage("Transform skill set to:");player.sendMessage(skill.getName());}
            else player.sendMessage("Error while changing transform skill");
        }
        else if(bypass.StartsWith("tele",StringComparison.Ordinal))
        {
            var to=bypass!="tele0"&&finish!=null?finish:start;player.teleToLocation(to.getX(),to.getY(),to.getZ());
        }
        return Html(player);
    }
    public override string? onEvent(string @event,Npc? npc,Player? player)
    {
        if(player==null||!active)return null;
        switch(@event.ToLowerInvariant())
        {
            case "transform":if(started&&players.Contains(player))Change(player);return null;
            case "untransform":player.untransform();return null;
            case "showfinish":if(finish!=null)addRadar(player,finish.getX(),finish.getY(),finish.getZ());return null;
            case "signup":return started?"900103-started-0.htm":players.Add(player)?"900103-signup.htm":"900103-onlist.htm";
            case "quit":player.untransform();players.Remove(player);return "900103-quit.htm";
            case "finish":
                if(!started||!players.Contains(player)||npc?.getId()!=STOP_NPC)return null;
                if(!player.isAffectedBySkill(form))return "900104-notrans.htm";
                Win(player);return "900104-winner.htm";
            default:return null;
        }
    }
    public override string? onFirstTalk(Npc npc,Player player)
    {
        int id=npc.getId(),listed=players.Contains(player)?1:0;
        return id==START_NPC?$"{id}-{(started?"started-":"")}{listed}.htm":started?$"{id}-{listed}.htm":id+".htm";
    }
    bool Html(Player p){var page=new NpcHtmlMessage();page.setHtml(getHtm(p,"admin_menu.htm"));p.sendPacket(page);return true;}
    void Change(Player p)
    {
        if(p.isTransformed()||p.isInStance())p.untransform();
        p.StandUp();p.Effects.stopEffects(AbnormalType.SPEED_UP);p.stopSkillEffects(SkillFinishType.REMOVED,HASTE);p.stopSkillEffects(SkillFinishType.REMOVED,TOTEM);
        SkillData.getInstance().getSkill(form,1)?.applyEffects(p,p);
    }
    void Whisper(Player p,string text){if(host!=null)p.sendPacket(new CreatureSay(host,BATTLEFIELD,host.getName(),text));}
    void Win(Player p)
    {
        var (item,count)=getRandomEntry(rewards);p.addItem(ItemProcessType.REWARD,item,count,host,true);Tell(p.getName()+" is a winner!");eventStop();
    }
}
