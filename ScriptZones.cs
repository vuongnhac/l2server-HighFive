using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed class ZoneType(XElement xml)
{
    static readonly Dictionary<int,ZoneType> areas=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","custom_script.xml"))
        .Elements("zone").Where(z=>z.Attribute("id")!=null).Select(z=>new ZoneType(z)).ToDictionary(z=>z.getId());
    internal static ZoneType ById(int id)=>areas[id];
    public int getId()=>(int)xml.Attribute("id")!;
    readonly Location[] nodes=xml.Elements("node").Select(n=>new Location((int)n.Attribute("X")!,(int)n.Attribute("Y")!,0)).ToArray();
    public bool isCharacterInZone(Player p)=>Contains(p.Position);
    public bool Contains(Location p)
    {
        if(p.Z<(int)xml.Attribute("minZ")!||p.Z>(int)xml.Attribute("maxZ")!||nodes.Length==0)return false;
        var a=nodes[0];
        switch((string?)xml.Attribute("shape"))
        {
            case "Cylinder":return LocationUtil.Distance(p,a,false)<=(int)xml.Attribute("rad")!;
            case "Cuboid":
                var b=nodes[1];
                return p.X>=Math.Min(a.X,b.X)&&p.X<=Math.Max(a.X,b.X)&&p.Y>=Math.Min(a.Y,b.Y)&&p.Y<=Math.Max(a.Y,b.Y);
            case "NPoly":
                bool hit=false;
                a=nodes[^1];
                foreach(var v in nodes)
                {
                    if((a.Y>p.Y)!=(v.Y>p.Y)&&p.X<a.X+(double)(v.X-a.X)*(p.Y-a.Y)/(v.Y-a.Y))hit=!hit;
                    a=v;
                }
                return hit;
            default:return false;
        }
    }
}
internal abstract partial class Quest
{
    internal readonly HashSet<int> Zones=[];
    protected void addEnterZoneId(params int[] ids)=>Zones.UnionWith(ids);
    public virtual void onEnterZone(Player actor,ZoneType area){}
}
internal sealed class ZoneWatcher
{
    readonly HashSet<(Quest,int)> inside=[];
    internal bool Visit(IEnumerable<Quest> scripts,Player actor)
    {
        bool changed=false;
        foreach(var script in scripts)
        foreach(int id in script.Zones)
        {
            var area=ZoneType.ById(id);
            if(!area.isCharacterInZone(actor))inside.Remove((script,id));
            else if(inside.Add((script,id)))
            {
                script.onEnterZone(actor,area);changed=true;
            }
        }
        return changed;
    }
}

internal sealed partial class ScriptScene
{
    internal Npc[] Inside(ZoneType area)
    {
        foreach(var m in Visible().ToArray())
            if(m.Hp>0&&area.Contains(new(m.X,m.Y,m.Z)))Wrap(m);
        return Units.Values.Where(n=>!n.isDead()&&n.InstanceId==InstanceId&&area.Contains(n.getLocation())).ToArray();
    }
    internal List<Player> PlayersInside(ZoneType area)=>Estates.OnlinePlayers.Cast<Player?>().Append(Viewer).OfType<Player>()
        .Where(p=>p.getInstanceId()==InstanceId&&area.isCharacterInZone(p)).Distinct().ToList();
}
