using System.Xml.Linq;
namespace HighFiveQuests;
internal static class DragonPet
{
    static readonly Dictionary<int,int> Pets=new(){[3500]=12311,[3501]=12312,[3502]=12313,[4422]=12526,[4423]=12527,[4424]=12528,[14828]=16067};
    static readonly Dictionary<int,Dictionary<int,long>> Tables=Pets.ToDictionary(pair=>pair.Key,pair=>
        XElement.Load(Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Data"),pair.Value+"_*.xml").Single())
        .Descendants("stat").ToDictionary(row=>(int)row.Attribute("level")!,
            row=>(long)row.Elements("set").Single(s=>(string?)s.Attribute("name")=="exp").Attribute("val")!));
    static string Key(int item)=>"dragon/xp/"+item;
    static long Experience(Player p,int item)=>long.TryParse(p.P.Vars.GetValueOrDefault(Key(item)),out var xp)?xp:0;
    public static int Level(Player p,int item)=>Tables[item].Where(row=>row.Value<=Experience(p,item)).Select(row=>row.Key).DefaultIfEmpty(1).Max();
    public static bool Evolve(Player p,int item)
    {
        if(item is <3500 or >3502||p.hasSummon()||p.P.Bag.GetValueOrDefault(item)!=1||p.P.Bag.ContainsKey(item+922))return false;
        int level=Level(p,item);
        if(level<55||!Tables[item+922].TryGetValue(level,out long threshold))return false;
        if(p.P.Bag.Any(item)?.Beast is {} record)foreach(var i in record.Items.Items.ToArray())if(record.Items.Take(i,i.Count) is {} all)p.P.Bag.Put(all);
        p.P.Grant(item+922,1);
        p.P.Vars[Key(item+922)]=threshold.ToString();
        p.P.Vars.Remove(Key(item));
        return true;
    }
    public static bool Supports(int item)=>Pets.ContainsKey(item);
    public static void Toggle(Player p,ScriptScene scene,int item)
    {
        if(p.hasSummon()){
            if(p.Summon!.getInt("control")==item){p.Summon.deleteMe();p.Summon=null;}
            return;
        }
        if(p.P.Bag.GetValueOrDefault(item)!=1)return;
        var unit=scene.Spawn(Pets[item],p.Position,true,0);
        if(unit.Removed)return;
        unit.Owner=p;unit.set("control",item);unit.setRunning();unit.setIntentionFollow(p);p.Summon=unit;
    }
    public static long Award(Player p,long amount)
    {
        if(!p.hasSummon()||p.Summon!.InstanceId!=p.getInstanceId())return amount;
        int id=p.Summon.getInt("control");
        if(!Pets.ContainsKey(id)||!p.P.Bag.ContainsKey(id))return amount;
        long share=amount/2;
        p.P.Vars[Key(id)]=(Experience(p,id)+share).ToString();
        return amount-share;
    }
}
