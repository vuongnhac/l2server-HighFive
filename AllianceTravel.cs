using System.Xml.Linq;
using System.Net;
namespace HighFiveQuests;

internal static class AllianceTravel
{
    sealed record Stop(string Name,Location Destination,int Cost);
    static readonly Dictionary<(int,string),Stop[]> Routes=new();
    static AllianceTravel()
    {
        foreach(var file in new[]{"Ketra","Varka"})
        foreach(var npc in XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data",file+".xml")).Elements("npc"))
        foreach(var list in npc.Elements("teleport"))
            Routes.Add(((int)npc.Attribute("id")!,(string)list.Attribute("name")!),list.Elements("location").Select(x=>
                new Stop((string)x.Attribute("name")!,new((int)x.Attribute("x")!,(int)x.Attribute("y")!,(int)x.Attribute("z")!),
                    (int?)x.Attribute("feeCount")??0)).ToArray());
    }
    public static string? Visit(Quest script,Npc npc,Player actor,int level,string evt)
    {
        if(!Routes.TryGetValue((npc.Id,"list"+level),out var locations))return null;
        if(evt=="TELEPORT")
        {
            var links=locations.Select((s,i)=>$"<a action=\"bypass Script {script.Name} travel_{level}_{i}\">{WebUtility.HtmlEncode(s.Name)} ({s.Cost} Adena)</a>");
            return "<html><body>"+string.Join("<br>",links)+"</body></html>";
        }
        var parts=evt.Split('_');
        if(parts.Length!=3||parts[0]!="travel"||parts[1]!=level.ToString()||
           !int.TryParse(parts[2],out var index)||(uint)index>=locations.Length)return null;
        var stop=locations[index];
        if(actor.getAdena()<stop.Cost)return "<html><body>Not enough Adena.</body></html>";
        if(stop.Cost>0)actor.P.Bag[57]-=stop.Cost;
        actor.teleToLocation(stop.Destination);
        actor.Dirty=true;
        return null;
    }
}
