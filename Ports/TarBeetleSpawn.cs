using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed class TarBeetleSpawn
{
    sealed class Area(XElement xml)
    {
        static ZoneMap.Polygon Read(XElement x)=>new(0,(int)x.Attribute("minZ")!,(int)x.Attribute("maxZ")!,
            x.Elements("point").Select(p=>new Location((int)p.Attribute("x")!,(int)p.Attribute("y")!,0)).ToArray());
        readonly ZoneMap.Polygon main=Read(xml);
        readonly ZoneMap.Polygon[] holes=xml.Elements("bannedZone").Select(Read).ToArray();
        public bool Contains(Location loc)=>main.Contains(loc)&&!holes.Any(p=>p.Contains(loc));
        public Location? Point()
        {
            var v=main.Vertices;
            for(int i=0;i<128;i++){
                var loc=new Location(Random.Shared.Next(v.Min(p=>p.X),v.Max(p=>p.X)+1),Random.Shared.Next(v.Min(p=>p.Y),v.Max(p=>p.Y)+1),
                    (main.Low+main.High)/2,Random.Shared.Next(65536));
                if(Contains(loc))return loc;
            }
            return null;
        }
    }
    static readonly (int Cap,Area[] Areas)[] Groups=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","tar_beetle.xml"))
        .Elements("spawnZone").Select(x=>((int)x.Attribute("maxNpcCount")!,x.Elements("zone").Select(z=>new Area(z)).ToArray())).ToArray();
    internal static bool Valid(Npc n)=>Groups[n.getInt("zoneIndex")].Areas.Any(a=>a.Contains(n.getLocation()));
    internal readonly List<Npc> Live=[];
    internal void Refresh(ScriptScene scene)
    {
        if(scene.InstanceId!=0)return;
        Live.RemoveAll(n=>n.Removed||n.isDead());
        for(int i=0;i<Groups.Length;i++){
            var (cap,areas)=Groups[i];
            for(int count=Live.Count(n=>n.getInt("zoneIndex")==i);count<cap;count++){
                if(areas[Random.Shared.Next(areas.Length)].Point() is not {} loc)continue;
                var n=scene.Spawn(18804,loc,false,0);
                if(n.Removed)return;
                n.setRandomWalking(false);n.setImmobilized(true);n.setInvul(true);n.disableCoreAI(true);
                n.setScriptValue(5);n.set("zoneIndex",i);Live.Add(n);
            }
        }
    }
    internal void Recharge()
    {
        foreach(var n in Live){
            if(n.getScriptValue()>=5)n.deleteMe();
            else n.setScriptValue(n.getScriptValue()+1);
        }
        Live.RemoveAll(n=>n.Removed);
    }
}
