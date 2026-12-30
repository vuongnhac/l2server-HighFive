using System.Xml.Linq;
namespace HighFiveQuests;

internal sealed class HellboundPointData
{
    internal readonly record struct Rule(int Points,int Minimum,int Maximum,int Floor);
    static readonly Lazy<HellboundPointData> Shared=new(()=>new());
    public static HellboundPointData getInstance()=>Shared.Value;
    IReadOnlyDictionary<int,Rule> rules=new Dictionary<int,Rule>();
    public HellboundPointData()=>load();
    public void load()=>parseDocument(XDocument.Load(Path.Combine(AppContext.BaseDirectory,"Data","hellboundTrustPoints.xml")));
    public void parseDocument(XDocument document)
    {
        var next=new Dictionary<int,Rule>();
        foreach(var n in document.Element("list")?.Elements("npc")??[])
        {
            if(!int.TryParse((string?)n.Attribute("id"),out int id)||
               !int.TryParse((string?)n.Attribute("points"),out int amount)||
               !int.TryParse((string?)n.Attribute("minHellboundLvl"),out int min)||
               !int.TryParse((string?)n.Attribute("maxHellboundLvl"),out int max))
            {
                Console.Error.WriteLine($"Skipping incomplete Hellbound record {n}");
                continue;
            }
            next[id]=new(amount,min,max,(int?)n.Attribute("lowestTrustLimit")??0);
        }
        rules=next;
    }
    public IReadOnlyDictionary<int,Rule> getPointsInfo()=>rules;
    public int getPointsAmount(int id)=>rules[id].Points;
    public int getMinHbLvl(int id)=>rules[id].Minimum;
    public int getMaxHbLvl(int id)=>rules[id].Maximum;
    public int getLowestTrustLimit(int id)=>rules[id].Floor;
}
