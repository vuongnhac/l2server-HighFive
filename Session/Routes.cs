using System.Xml.Linq;
namespace HighFiveQuests;
internal abstract partial class Quest
{
    internal readonly HashSet<int> RouteEnds=[];
    protected void addRouteFinishedId(params int[] ids)=>RouteEnds.UnionWith(ids);
    public virtual void onRouteFinished(Npc npc){}
}
internal sealed partial class Npc
{
    internal sealed record StepPoint(Location Target,bool Run,int Delay);
    static readonly Dictionary<string,StepPoint[]> paths=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","GhostOfVonHellmannsPage.xml"))
        .Elements("route").ToDictionary(x=>(string)x.Attribute("name")!,x=>x.Elements("point").Select(n=>new StepPoint(
            new((int)n.Attribute("X")!,(int)n.Attribute("Y")!,(int)n.Attribute("Z")!),(bool?)n.Attribute("run")??false,(int?)n.Attribute("delay")??0)).ToArray());
    Queue<StepPoint>? route;
    internal bool OnPatrol=>route!=null;
    internal void DetachLeader()
    {
        Summoner=null;
        if(Body!=null)Body.Home=Body.Home with{Leader=0};
    }
    Quest? listener;
    int wait;
    long resume;
    public void BeginRoute(string name,Quest owner)
    {
        if(Body==null||isDead()||!paths.TryGetValue(name,out var points))return;
        route=new(points);
        listener=owner;
        wait=0;resume=0;
        ContinueRoute(Context?.Now??0);
    }
    void ContinueRoute(long now)
    {
        if(route==null||Body==null||isDead()||now<resume)return;
        if(wait>0){resume=now+wait;wait=0;return;}
        if(route.TryDequeue(out var next))
        {
            Body.Running=next.Run;
            wait=route.Count==0?0:checked(next.Delay*1000);
            setIntentionMoveTo(next.Target);
            return;
        }
        route=null;
        var owner=listener;listener=null;
        if(owner?.RouteEnds.Contains(Id)==true)owner.onRouteFinished(this);
    }
}
