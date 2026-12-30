using System.Xml.Linq;
namespace HighFiveQuests;
internal sealed class NestEffect
{
    readonly ZoneMap.Polygon polygon;
    readonly bool mobs;
    readonly Skill skill;
    readonly int reuse;
    bool enabled;
    long next;
    public NestEffect(string name)
    {
        var z=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","nest-effects.xml")).Elements("zone").Single(r=>(string?)r.Attribute("name")==name);
        var stats=z.Elements("stat").ToDictionary(r=>(string)r.Attribute("name")!,r=>(string)r.Attribute("val")!);
        var ids=stats["skillIdLvl"].TrimEnd(';').Split('-');
        skill=new(int.Parse(ids[0]),int.Parse(ids[1]));reuse=int.Parse(stats["reuse"]);mobs=stats["targetClass"]=="Npc";
        polygon=new(0,(int)z.Attribute("minZ")!,(int)z.Attribute("maxZ")!,z.Elements("node").Select(n=>new Location((int)n.Attribute("X")!,(int)n.Attribute("Y")!,0)).ToArray());
    }
    internal void setEnabled(bool value){enabled=value;next=0;}
    internal void Tick(ScriptScene s)
    {
        if(!enabled||s.InstanceId!=0||next>s.Now||s.Viewer is not {} p||!polygon.Contains(p.Position))return;
        if(mobs){
            foreach(var m in s.Visible().Where(m=>m.Hp>0&&polygon.Contains(new(m.X,m.Y,m.Z))))m.Auras.Apply(skill,s.Now);
        }else p.Auras.Apply(skill,s.Now);
        next=s.Now+reuse;
    }
}
