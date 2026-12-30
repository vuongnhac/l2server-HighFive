using System.Text.RegularExpressions;
namespace HighFiveQuests;
internal sealed record ClanUnit(string Name,int Leader);
internal sealed partial class Clan
{
    public Dictionary<int,ClanUnit> Units {get;set;}=[];
    internal int Capacity(int type)=>type switch
    {
        -1=>Academy?20:0,
        0=>Level switch{0=>10,1=>15,2=>20,3=>30,_=>40},
        100 or 200 when Units.ContainsKey(type)=>Level>=11?30:20,
        1001 or 1002 or 2001 or 2002 when Units.ContainsKey(type)=>Level>=9?25:10,
        _=>0
    };
    internal bool RaiseRank(Player actor)
    {
        if(actor.Clans==null||!actor.isClanLeader()||actor.Guild!=this||Level is <5 or >9)return false;
        (int people,int cost,int item,int amount)=Level switch{
            5=>(30,5000,0,0),6=>(50,10000,0,0),7=>(80,20000,0,0),8=>(120,40000,9910,150),_=>(140,40000,9911,5)};
        if(actor.Clans.CountMembers(Id)<people||Reputation<cost||actor.P.Bag.GetValueOrDefault(item)<amount)return false;
        if(amount>0)actor.P.Grant(item,-amount);
        Reputation-=cost;Level++;broadcastToOnlineMembers(new(this));return true;
    }
}
internal sealed partial class ClanRegistry
{
    internal int CountMembers(int id)=>roster.Values.Count(p=>p.ClanId==id);
    internal bool ManageUnit(Player owner,string command)
    {
        if(owner.Guild is not {} c||!owner.isClanLeader())return false;
        var args=command.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if(args.Length is <2 or >3)return false;
        bool Valid(string name)=>Regex.IsMatch(name,@"^[a-zA-Z0-9]{2,16}$")&&!clans.Values.SelectMany(x=>x.Units.Values).Any(u=>u.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
        if(args[0]=="rename_pledge"&&args.Length==3&&int.TryParse(args[1],out int id)&&c.Units.TryGetValue(id,out var old)&&Valid(args[2]))
        {c.Units[id]=old with{Name=args[2]};return true;}
        if(args[0]=="create_academy"&&args.Length==2&&c.Level>=5&&!c.Academy&&Valid(args[1]))
        {c.Units[-1]=new(args[1],0);c.Academy=true;return true;}
        if(args.Length!=3)return false;
        var officer=c.Online.Values.FirstOrDefault(p=>p.Name.Equals(args[2],StringComparison.OrdinalIgnoreCase));
        if(officer==null||officer==owner||officer.getPledgeType()!=0||c.Units.Values.Any(u=>u.Leader==officer.getObjectId()))return false;
        if(args[0]=="assign_subpl_leader")
        {
            int key=c.Units.FirstOrDefault(k=>k.Value.Name.Equals(args[1],StringComparison.OrdinalIgnoreCase)).Key;
            if(key<=0)return false;
            c.Units[key]=c.Units[key] with{Leader=officer.getObjectId()};return true;
        }
        bool royal=args[0]=="create_royal";
        if(!royal&&args[0]!="create_knight"||c.Level<(royal?6:7)||!Valid(args[1]))return false;
        int fee=royal?5000:10000;
        int[] choices=royal?[100,200]:[1001,1002,2001,2002];
        int unit=choices.FirstOrDefault(k=>!c.Units.ContainsKey(k));
        if(unit==0||c.Reputation<fee)return false;
        c.Reputation-=fee;c.Units[unit]=new(args[1],officer.getObjectId());
        c.broadcastToOnlineMembers(new(c));return true;
    }
}
