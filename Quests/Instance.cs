using System.Xml.Linq;
namespace HighFiveQuests;

internal sealed partial class Instance
{
    static int sequence=10000;
    internal readonly int Id=Interlocked.Increment(ref sequence);
    readonly Player owner;
    readonly ScriptScene scene;
    readonly int template;
    readonly Location exit;
    long due,next;
    int status;
    /// <summary>The dungeon of the shared world this one stands for, when a quest of a character inside asks for it.</summary>
    readonly HighFiveWorld.WorldInstance? common;
    Instance(HighFiveWorld.WorldInstance common,Player player)
    {
        this.common=common;Id=common.getId();template=common.getTemplateId();status=common.getStatus();owner=player;scene=player.Session!;exit=player.Position;
    }
    internal static Instance? Shared(int id,Player? player)=>id>=HighFiveWorld.InstanceManager.FIRST&&player!=null&&HighFiveWorld.GameWorld.Current!=null
        &&HighFiveWorld.InstanceManager.getInstance().getInstance(id) is {} w?new(w,player):null;
    public Instance(Player player,ScriptScene scene,int template,Location exit,int minutes)
    {
        if(player.World!=null||scene.World!=null)throw new InvalidOperationException("Instance already active");
        party.Add(player);sessions.Add(scene);owner=player;this.scene=scene;this.template=template;this.exit=exit;
        scene.World=player.World=this;
        scene.InstanceId=player.P.InstanceId=Id;
        player.P.ReturnPoint=exit;
        setDuration(minutes);
        next=scene.Now+180000;
    }
    public bool containsPlayer(Player p)=>party.Contains(p)&&p.World==this;
    public int getTemplateId()=>template;
    public bool isStatus(int value)=>value==status;
    public void setDuration(int minutes){if(common!=null)common.setDuration(minutes);else due=scene.Now+60000L*minutes;}
    public void finishInstance(int delay)
    {
        if(common!=null){common.finishInstance(delay);return;}
        if(party.Count==0||!party.Any(containsPlayer))return;
        if(delay>0){due=scene.Now+delay*1000L;return;}
        LeaveAll();
    }
    internal bool Tick()
    {
        if(sessions.Count==0)return false;
        if(template is >=123 and <=126)TickTroops();
        if(sessions.Max(s=>s.Now)>=due){finishInstance(0);return true;}
        if(template!=137||scene.Now<next)return false;
        var freya=scene.Units.Values.FirstOrDefault(n=>n.InstanceId==Id&&n.Id==18847&&!n.isDead());
        if(status==0&&freya!=null)
        {
            freya.setTarget(owner);freya.doCast(new(6276,1));
            status=1;next=scene.Now+1830;
        }
        else if(status==1&&freya!=null)
        {
            owner.Film=21;owner.Pending.Add(WorldPackets.Extended(ServerPackets.EX_START_SCENE_PLAYER,21));
            freya.deleteMe();status=2;next=scene.Now+24000;
        }
        else if(status==2)
        {
            if(owner.getQuestState("Q10285_MeetingSirra") is {} q&&q.isStarted())
            {q.setMemoState(3);q.setCond(10,true);}
            finishInstance(0);
        }
        else return false;
        return true;
    }
}
internal sealed class IceQueensCastle:NpcScript
{
    static readonly XElement data=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","IceQueensCastle.xml"));
    internal static readonly Location Exit=new(113883,-108777,-848);
    public IceQueensCastle(){addStartNpc(32781);addTalkId(32781);}
    public override string? onTalk(Npc npc,Player player)
    {
        if(player.getLevel()<82||player.World!=null||Scene.World!=null)return getNoQuestMsg(player);
        _=new Instance(player,Scene,137,Exit,(int)data.Element("time")!.Attribute("duration")!);
        Scene.getDoor(23140101)?.openMe();
        foreach(var n in data.Descendants("npc"))
        {
            int Value(string name)=>(int?)n.Attribute(name)??0;
            var unit=Scene.Spawn(Value("id"),new(Value("x"),Value("y"),Value("z"),Value("heading")),false,0);
            if(unit.Body is {} m&&n.Attribute("respawnTime")?.Value=="30sec")m.Home=m.Home with{Delay=30000};
        }
        player.teleToLocation(114000,-112357,-11200);
        return null;
    }
}

internal abstract class Pailaka(int quest,Location entry):NpcScript
{
    readonly XElement data=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data",quest switch
    {
        128=>"PailakaSongOfIceAndFire.xml",129=>"PailakaDevilsLegacy.xml",_=>"PailakaInjuredDragon.xml"
    }));
    public override string? onEvent(string evt,Npc npc,Player player)
    {
        if(evt!="enter"||player.World!=null||Scene.World!=null||player.P.Stages.GetValueOrDefault(quest)<=0)return null;
        var exit=data.Descendants("exit").Single().Element("location")!;
        static Location Point(XElement n)=>new((int)n.Attribute("x")!,(int)n.Attribute("y")!,(int)n.Attribute("z")!,(int?)n.Attribute("heading")??0);
        _=new Instance(player,Scene,(int)data.Attribute("id")!,Point(exit),(int)data.Element("time")!.Attribute("duration")!);
        foreach(var n in data.Descendants("npc"))
        {
            var unit=Scene.Spawn((int)n.Attribute("id")!,Point(n),false,0);
            if(unit.Body is {} m)m.NoRespawn=true;
        }
        player.teleToLocation(entry);
        if(quest==129&&player.P.Stages[quest]==1)player.P.Stages[quest]=2;
        return null;
    }
}
internal sealed class PailakaSongOfIceAndFire:Pailaka
{
    public PailakaSongOfIceAndFire():base(128,new(-52875,188232,-4696)){addTalkId(32497);}
}
internal sealed class PailakaDevilsLegacy:Pailaka
{
    public PailakaDevilsLegacy():base(129,new(76427,-219045,-3780)){addTalkId(32498);}
}
internal sealed class PailakaInjuredDragon:Pailaka
{
    public PailakaInjuredDragon():base(144,new(125738,-40933,-3770)){}
}
