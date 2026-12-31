using System.Xml.Linq;
using System.Net;
namespace HighFiveQuests;

internal static class Trade
{
    internal record Goods(int Id,long Count);
    record Recipe(Goods[] Inputs,Goods[] Outputs);
    static XElement Read(string name)=>XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","Trade",name+".xml"));
    static Goods[] Items(XElement row,string field)=>row.Elements(field).Select(x=>new Goods((int)x.Attribute("id")!,(long)x.Attribute("count")!)).ToArray();
    static readonly Dictionary<int,Recipe[]> Lists=new[]{322980001,322980002}.ToDictionary(id=>id,id=>
        Read(id.ToString()).Elements("item").Select(x=>new Recipe(Items(x,"ingredient"),Items(x,"production"))).ToArray());
    internal static bool Exchange(Player p,Goods[] costs,Goods[] rewards)
    {
        var bag=p.P.Bag;
        var next=new Dictionary<int,long>();
        try
        {
            foreach(var g in costs.Concat(rewards))
                if(g.Id<=0||g.Count<0)return false;
            foreach(var g in costs)
            {
                long balance=next.GetValueOrDefault(g.Id,bag.GetValueOrDefault(g.Id));
                if(balance<g.Count)return false;
                next[g.Id]=balance-g.Count;
            }
            foreach(var g in rewards)
                next[g.Id]=checked(next.GetValueOrDefault(g.Id,bag.GetValueOrDefault(g.Id))+g.Count);
        }
        catch(OverflowException){return false;}
        foreach(var (id,amount) in next)
            if(amount==0)bag.Remove(id);else bag[id]=amount;
        p.Dirty=true;
        return true;
    }
    static string Link(string script,string evt,string title)=>$"<a action=\"bypass Script {script} {evt}\">{WebUtility.HtmlEncode(title)}</a><br>";
    static string Menu(string script,string command,int page,List<string> entries,string message="")
    {
        const int size=10;
        if(page<0||page>Math.Max(0,(entries.Count-1)/size))page=0;
        string html="<html><body>"+message+"<br>"+string.Concat(entries.Skip(page*size).Take(size));
        if(page>0)html+=Link(script,command+"_"+(page-1),"Previous");
        if((page+1)*size<entries.Count)html+=Link(script,command+"_"+(page+1),"Next");
        return html+"</body></html>";
    }
    static string Describe(Goods[] goods)=>string.Join(", ",goods.Select(g=>$"{g.Count} x #{g.Id}"));
    public static string? Hude(Player p,Npc npc,string evt)
    {
        var args=evt.Split('_');
        int id=args[0] switch{"multisell1"=>322980001,"multisell2"=>322980002,_=>0};
        if(npc.Id!=32298||id==0||!(p.P.Bag.GetValueOrDefault(9852)>0||id==322980001&&p.P.Bag.GetValueOrDefault(9851)>0))return null;
        var rows=Lists[id];
        int page=0;
        if(args.Length>1&&!int.TryParse(args[1],out page))return null;
        string result="";
        if(args.Length==3)
        {
            if(!int.TryParse(args[2],out int i)||(uint)i>=rows.Length||i/10!=page)return null;
            result=Exchange(p,rows[i].Inputs,rows[i].Outputs)?"Exchange complete.":"Missing materials.";
        }
        return Menu("Hude",args[0],page,rows.Select((r,i)=>Link("Hude",$"{args[0]}_{i/10}_{i}",Describe(r.Inputs)+" → "+Describe(r.Outputs))).ToList(),result);
    }
    static readonly HighFiveWorld.Table<Dictionary<int,XElement>> dyes=new(()=>Read("hennaList").Elements("henna").ToDictionary(x=>(int)x.Attribute("dyeId")!));
    static Dictionary<int,XElement> Dyes=>dyes.Value;
    /// <summary>One dye: what it changes, what drawing and removing it costs and who may wear it.</summary>
    internal sealed record DyeInfo(int Id,int Item,int[] Stats,int WearCount,long WearFee,int CancelCount,int CancelFee,int[] Jobs);
    static readonly HighFiveWorld.Table<Dictionary<int,DyeInfo>> infos=new(()=>Dyes.Values.Select(d=>new DyeInfo((int)d.Attribute("dyeId")!,(int)d.Attribute("dyeItemId")!,Names!.Select(n=>(int?)d.Element("stats")?.Attribute(n)??0).ToArray(),
        (int)d.Element("wear")!.Attribute("count")!,(long)d.Element("wear")!.Attribute("fee")!,(int)d.Element("cancel")!.Attribute("count")!,(int)d.Element("cancel")!.Attribute("fee")!,d.Elements("classId").Select(c=>(int)c).ToArray())).ToDictionary(d=>d.Id));
    internal static IEnumerable<DyeInfo> AllDyes=>infos.Value.Values;
    internal static DyeInfo? Dye(int id)=>infos.Value.GetValueOrDefault(id);
    /// <summary>What a class's symbols add to STR, DEX, CON, INT, WIT and MEN before the limit of five.</summary>
    internal static int[] SymbolStats(Progress p,int job){var sum=new int[6];foreach(var d in (p.Symbols.GetValueOrDefault(job)??[]).Select(Dye).OfType<DyeInfo>())for(int i=0;i<6;i++)sum[i]+=d.Stats[i];return sum;}
    static readonly string[] Names=["str","dex","con","int","wit","men"];
    public static int[] Stats(Progress p,int[] stats)
    {
        var delta=new int[6];
        foreach(int id in p.Symbols.GetValueOrDefault(p.Profession??-1)??[])
            if(Dyes.TryGetValue(id,out var dye))
                for(int i=0;i<6;i++)delta[i]+=(int?)dye.Element("stats")?.Attribute(Names[i])??0;
        return stats.Select((v,i)=>Math.Max(1,v+Math.Min(5,delta[i]))).ToArray();
    }
    public static string? Symbols(Player p,string evt)
    {
        int job=p.getClassId();
        var args=evt.Split('_');
        bool draw=args[0]=="Draw";
        if(!draw&&args[0]!="Remove")return null;
        var symbols=p.P.Symbols.GetValueOrDefault(job)??[];
        int slots=p.classTier() switch{0=>0,1=>2,_=>3};
        bool Allowed(int id)=>draw?symbols.Count<slots&&Dyes[id].Elements("classId").Any(x=>(int)x==job):symbols.Contains(id);
        int page=0;
        if(args.Length>1&&!int.TryParse(args[1],out page))return null;
        string field=draw?"wear":"cancel";
        string message=$"{symbols.Count}/{slots}";
        if(args.Length==3)
        {
            if(!int.TryParse(args[2],out int id)||!Dyes.TryGetValue(id,out var dye)||!Allowed(id))return null;
            var price=dye.Element(field)!;
            var ink=new Goods((int)dye.Attribute("dyeItemId")!,(int)price.Attribute("count")!);
            var fee=new Goods(57,(long)price.Attribute("fee")!);
            if(Exchange(p,draw?[fee,ink]:[fee],draw?[]:[ink]))
            {
                if(draw)symbols.Add(id);else symbols.Remove(id);
                p.P.Symbols[job]=symbols;
                message="Symbol updated.";
            }
            else message="Insufficient items or Adena.";
        }
        var entries=Dyes.Keys.Where(Allowed).Select((id,i)=>{
            var dye=Dyes[id];var price=dye.Element(field)!;
            return Link("SymbolMaker",$"{args[0]}_{i/10}_{id}",$"{dye.Attribute("dyeName")!.Value} #{dye.Attribute("dyeItemId")!.Value} x {price.Attribute("count")!.Value}, {price.Attribute("fee")!.Value} Adena");
        }).ToList();
        return Menu("SymbolMaker",args[0],page,entries,message);
    }
}
