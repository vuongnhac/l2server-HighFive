using System.Xml.Linq;
namespace HighFiveQuests;

internal enum ZoneId { PEACE,PVP }
internal sealed class StatSet
{
    readonly Dictionary<string,int> values=[];
    readonly Dictionary<string,SkillHolder> skills=[];
    public SkillHolder? getSkillHolder(string key)=>skills.GetValueOrDefault(key);
    public StatSet(XElement? parameters)
    {
        if(parameters==null)return;
        foreach(var s in parameters.Elements("skill"))if((string?)s.Attribute("name") is {} name&&int.TryParse((string?)s.Attribute("id"),out var id))skills[name]=new(id,(int?)s.Attribute("level")??1);
        foreach(var item in parameters.Elements("param"))
            if((string?)item.Attribute("name") is {} key)
            {
                string? raw=(string?)item.Attribute("value");
                if(int.TryParse(raw,out var value))values[key]=value;
                else if(bool.TryParse(raw,out bool flag))values[key]=flag?1:0;
            }
    }
    public int getInt(string key,int fallback=0)=>values.GetValueOrDefault(key,fallback);
}
internal sealed partial class Npc
{
    public StatSet getParameters()=>Body?.Home.Parameters??Body?.T.Parameters??Zone.Types.GetValueOrDefault(Id)?.Parameters??new(null);
    public bool isInsideZone(ZoneId zone)=>ZoneMap.Contains(zone,getLocation());
}
internal static class PeaceZones
{
    static readonly (int Min,int Max,(int X,int Y)[] Nodes)[] polygons=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","peace.xml"))
        .Elements("zone").Select(z=>((int)z.Attribute("minZ")!,(int)z.Attribute("maxZ")!,
        z.Elements("node").Select(n=>((int)n.Attribute("X")!,(int)n.Attribute("Y")!)).ToArray())).ToArray();
    public static bool Contains(Location p)
    {
        foreach(var (min,max,nodes) in polygons)
        {
            if(p.Z<min||p.Z>max)continue;
            bool inside=false;
            for(int i=0,j=nodes.Length-1;i<nodes.Length;j=i++)
            {
                var a=nodes[i];var b=nodes[j];
                if((a.Y>p.Y)!=(b.Y>p.Y)&&p.X<a.X+(double)(b.X-a.X)*(p.Y-a.Y)/(b.Y-a.Y))inside=!inside;
            }
            if(inside)return true;
        }
        return false;
    }
}

internal static partial class ZoneMap
{
    internal sealed record Polygon(int Id,int Low,int High,Location[] Vertices)
    {
        internal bool Contains(Location p)
        {
            if(p.Z<Low||p.Z>High)return false;
            bool inside=false;
            var b=Vertices[^1];
            foreach(var a in Vertices)
            {
                if((a.Y>p.Y)!=(b.Y>p.Y)&&p.X<a.X+(double)(b.X-a.X)*(p.Y-a.Y)/(b.Y-a.Y))inside=!inside;
                b=a;
            }
            return inside;
        }
    }
    static Polygon[] Load(string file,string key)=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data",file+".xml"))
        .Elements("zone").Where(z=>(string?)z.Attribute("shape")=="NPoly")
        .Select(z=>new Polygon((int?)z.Elements("stat").FirstOrDefault(s=>(string?)s.Attribute("name")==key)?.Attribute("val")??0,
            (int)z.Attribute("minZ")!,(int)z.Attribute("maxZ")!,z.Elements("node").Select(n=>new Location((int)n.Attribute("X")!,(int)n.Attribute("Y")!,0)).ToArray())).ToArray();
    static readonly Polygon[] towns=Load("custom_town","townId");
    public static int TownAt(Location point)=>towns.FirstOrDefault(t=>t.Contains(point))?.Id??0;
    static readonly Polygon[] castles=Load("castle_siege","castleId"),forts=Load("fortress_siege","fortId"),arenas=Load("pvp","");
    public static bool Contains(ZoneId zone,Location p)=>zone==ZoneId.PVP?arenas.Any(a=>a.Contains(p)):PeaceZones.Contains(p);
    public static int CastleAt(Location p)=>castles.FirstOrDefault(a=>a.Contains(p))?.Id??0;
    public static int FortAt(Location p)=>forts.FirstOrDefault(a=>a.Contains(p))?.Id??0;
}
