using System.Xml.Linq;
using System.Globalization;
namespace HighFiveQuests;
internal static class NpcBuffersData
{
    static readonly XElement root=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","buffers.xml"));
    internal static readonly Dictionary<int,NpcBufferData> Buffers=root.Elements("npc").Select(n=>new NpcBufferData(
        (int)n.Attribute("id")!,n.Elements("skill").Select(s=>new NpcBufferSkillData(
        new((int)s.Attribute("id")!,(int)s.Attribute("level")!),((int?)s.Attribute("initialDelay")??0)*1000,
        (int)s.Attribute("delay")!*1000,(string?)s.Attribute("affectScope")=="PARTY",
        (string?)s.Attribute("affectObject")=="FRIEND")).ToArray())).ToDictionary(n=>n.Id);
    internal static readonly Dictionary<int,XElement> Skills=root.Elements("skill").ToDictionary(s=>(int)s.Attribute("id")!);
    internal static readonly Dictionary<int,(int Npc,int Duration,int Reuse)> Items=root.Elements("item").ToDictionary(
        n=>(int)n.Attribute("id")!,n=>((int)n.Attribute("npc")!,(int)n.Attribute("duration")!,(int)n.Attribute("reuse")!));
}
internal sealed class AuraList
{
    readonly Dictionary<int,(int Level,long End)> active=[];
    internal bool Any(long now)=>active.Values.Any(v=>v.End>now);
    internal int Level(int id,long now)=>active.TryGetValue(id,out var a)&&a.End>now?a.Level:0;
    internal void Apply(Skill skill,long now)
    {
        var xml=NpcBuffersData.Skills[skill.Id];
        if(xml.Element("abnormalType") is {} type)
            foreach(var id in active.Keys.Where(k=>NpcBuffersData.Skills[k].Element("abnormalType")?.Value==type.Value).ToArray())active.Remove(id);
        int seconds=(int?)xml.Element("abnormalTime")??0;
        if(seconds>0)active[skill.Id]=(skill.Level,now+seconds*1000L);
    }
    internal double Modify(string stat,double value,long now)
    {
        foreach(var (id,a) in active)
        {
            if(a.End<=now)continue;
            foreach(var e in NpcBuffersData.Skills[id].Elements("effects").Elements("effect").Where(e=>e.Element("stat")?.Value==stat))
            {
                var amount=e.Element("amount");
                var raw=amount?.Elements("value").FirstOrDefault(x=>(int?)x.Attribute("level")==a.Level)?.Value??amount?.Value;
                if(double.TryParse(raw,NumberStyles.Float,CultureInfo.InvariantCulture,out var delta))
                    value=e.Element("mode")?.Value=="PER"?value*(1+delta/100):value+delta;
            }
        }
        return Math.Max(0,value);
    }
}
