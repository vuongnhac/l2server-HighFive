using System.Xml.Linq;
namespace HighFiveQuests;
internal static class HellboundSpawns
{
    internal sealed record Entry(Spawn Home,int Min,int Max,int Spread);
    internal static readonly Entry[] Entries=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","hellboundSpawns.xml"))
        .Elements("npc").Select((x,i)=>{
            var loc=x.Element("location")!;
            var limits=x.Element("hellboundLevel");
            var respawn=x.Element("respawn");
            return new Entry(new Spawn(0x2F000000+i,Zone.Types[(int)x.Attribute("id")!],
                (int)loc.Attribute("x")!,(int)loc.Attribute("y")!,(int)loc.Attribute("z")!,
                (int?)loc.Attribute("heading")??0,1000*((int?)respawn?.Attribute("delay")??0)),
                (int?)limits?.Attribute("min")??1,(int?)limits?.Attribute("max")??100,
                1000*((int?)respawn?.Attribute("randomInterval")??0));
        }).ToArray();
    internal static IEnumerable<Spawn> Near(Hero h,int level)
    {
        if(level==0)yield break;
        foreach(var row in Entries)
        {
            var s=row.Home;
            if(level>=row.Min&&level<=row.Max&&Math.Abs((long)s.Z-h.Z)<600&&double.Hypot((double)s.X-h.X,(double)s.Y-h.Y)<1800)
                yield return s;
        }
    }
    internal static long Delay(Spawn spawn)
    {
        if(spawn.Id is <0x2F000000 or >=0x30000000)return spawn.Delay;
        int spread=Entries[spawn.Id-0x2F000000].Spread;
        return Math.Max(0,spawn.Delay+Random.Shared.Next(-spread,spread+1));
    }
}
internal sealed partial class ScriptScene
{
    static readonly (int,int)[] IslandDoors=[(19250001,5),(19250002,5),(20250001,9),(20250002,7)];
    int previousIslandLevel=-1;
    internal bool UpdateIsland()
    {
        if(InstanceId!=0)return false;
        bool refresh=previousIslandLevel>=0&&previousIslandLevel!=Hellbound.Level;
        if(refresh&&previousIslandLevel>0)Out.Add(Wire.Packet(74,0,10,"",-1,"Hellbound has reached level: "+Hellbound.Level));
        previousIslandLevel=Hellbound.Level;
        foreach(var (id,threshold) in IslandDoors)
        {
            var door=getDoor(id);
            if(door==null||templates[id].Element("location") is not {} loc)continue;
            var visible=Viewer is {} p&&double.Hypot((double)loc.Attribute("x")!-p.Position.X,(double)loc.Attribute("y")!-p.Position.Y)<1800;
            door.IslandState(Hellbound.Level>=threshold,visible);
        }
        return refresh;
    }
}
