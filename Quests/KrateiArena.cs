using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed class KrateiArena
{
    static readonly XElement data=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","KrateisCube.xml"));
    readonly Dictionary<Player,int> points=[];
    readonly Dictionary<string,int> rewards;
    readonly int min,max,cap;
    internal KrateiArena(int id)
    {
        var row=data.Elements("arena").Single(n=>(int)n.Attribute("id")! ==id);
        min=(int)row.Attribute("minLevel")!;max=(int)row.Attribute("maxLevel")!;cap=(int)row.Attribute("maxPlayers")!;
        rewards=row.Descendants("set").Where(s=>(string?)s.Attribute("name") is "pointPerMob" or "pointPerPlayer")
            .ToDictionary(x=>(string)x.Attribute("name")!,x=>(int)x.Attribute("value")!);
    }
    internal bool Join(Player p)
    {
        if(p.Arena!=null||points.Count>=cap||p.getLevel()<min||p.getLevel()>max)return false;
        points.Add(p,0);p.Arena=this;return true;
    }
    internal void Leave(Player p){if(points.Remove(p))p.Arena=null;}
    internal int Score(Player p)=>points.GetValueOrDefault(p);
    public void addPoints(Player p,bool isPlayer)
    {
        if(!points.ContainsKey(p))return;
        points[p]+=rewards[isPlayer?"pointPerPlayer":"pointPerMob"];
        p.Post(Packets.ExPVPMatchCCMyRecord(points[p]));Publish();
    }
    /// <summary>Shows everybody the ranking: 0 for the final one, 1 while the match goes on.</summary>
    internal void Publish(int state=1)
    {
        var fields=new List<object>{state,Math.Min(points.Count,25)};
        foreach(var pair in points.OrderByDescending(x=>x.Value).Take(25)){fields.Add(pair.Key.getName());fields.Add(pair.Value);}
        var packet=WorldPackets.Extended(ServerPackets.EX_PVP_MATCH_CC_RECORD,fields.ToArray());
        foreach(var member in points.Keys)member.Post(packet);
    }
}
