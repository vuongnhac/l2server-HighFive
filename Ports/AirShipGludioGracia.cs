using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed class AirShipGludioGracia:NpcScript
{
    internal record Stop(Location Dock,Location Exit,long Start,long End,long Arrival);
    internal static readonly Stop[] Stops;
    internal static readonly long Cycle;
    static readonly long Epoch=Environment.TickCount64;
    static AirShipGludioGracia()
    {
        var ship=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","AirShipData.xml")).Elements("airship").Single(x=>(int)x.Attribute("id")! ==0);
        var speed=(int)ship.Attribute("moveSpeed")!;
        static Location At(XElement e)=>new((int)e.Attribute("x")!,(int)e.Attribute("y")!,(int)e.Attribute("z")!);
        var prev=At(ship.Element("start")!);
        var stops=new List<Stop>();
        long t=0;
        foreach(var e in ship.Elements())
        {
            var to=At(e);
            if(e.Name!="teleport")t+=(long)Math.Ceiling(LocationUtil.Distance(prev,to,true)*1000/speed);
            prev=to;
            if(e.Name!="port")continue;
            var end=t+(int)e.Attribute("stopover")!;
            stops.Add(new(to,At(e.Element("oust")!),t,end,0));t=end;
        }
        Cycle=t;
        Stops=stops.Select((s,i)=>s with{Arrival=stops[(i+1)%stops.Count].Start+(i+1==stops.Count?Cycle:0)}).ToArray();
        Epoch+=(int)ship.Attribute("initialDelay")!;
    }
    public AirShipGludioGracia(){addStartNpc(32607,32609);addFirstTalkId(32607,32609);addTalkId(32607,32609);}
    public override string onTalk(Npc n,Player p)=>n.Id+".htm";
    public override string? onEvent(string evt,Npc n,Player p)
    {
        if(evt!="board"||!AirShipController.Eligible(p)||Scene.Estates.Aboard(p))return null;
        var time=(Scene.Now-Epoch)%Cycle;
        for(int i=0;i<Stops.Length;i++)
        {
            var stop=Stops[i];
            if(time<stop.Start||time>=stop.End||n.calculateDistance3D(stop.Dock)>1000)continue;
            Scene.Estates.Shuttle.Add(p,(Stops[(i+1)%Stops.Length].Exit,Scene.Now+stop.Arrival-time));
            return "Boarded.";
        }
        return "The airship is away.";
    }
    internal static long FirstDock=>Epoch+Stops[0].Start;
}
