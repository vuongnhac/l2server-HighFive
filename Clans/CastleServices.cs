using System.Xml.Linq;
namespace HighFiveQuests;
internal static partial class ZoneMap
{
    static readonly Polygon[] transfer=Load("castle_teleport","residenceId");
    static readonly Dictionary<int,Location[]> exits=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","castle_teleport.xml")).Elements("zone")
        .ToDictionary(z=>(int)z.Element("stat")!.Attribute("val")!,z=>z.Elements("spawn").Select(n=>new Location((int)n.Attribute("X")!,(int)n.Attribute("Y")!,(int)n.Attribute("Z")!)).ToArray());
    static readonly Dictionary<(int,int),int> regions=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","regions.xml")).Elements("map")
        .GroupBy(n=>((int)n.Attribute("X")!,(int)n.Attribute("Y")!)).ToDictionary(g=>g.Key,g=>(int)g.First().Attribute("id")!);
    internal static int Region(Location p)=>regions.GetValueOrDefault(((p.X>>15)+20,(p.Y>>15)+18));
    internal static Location? Transfer(int castle,Location p)
    {
        if(!transfer.Any(z=>z.Id==castle&&z.Contains(p))||!exits.TryGetValue(castle,out var points)||points.Length==0)return null;
        return points[Random.Shared.Next(points.Length)];
    }
}
internal sealed partial class Siege
{
    public int Towers {get;set;}=1;
    public int NextUnix {get;set;}
    public int getControlTowerCount()=>Towers;
}
internal sealed partial class ClanRegistry
{
    readonly Dictionary<int,Castle> halls=[];
    internal Castle Hall(int id)
    {
        if(halls.TryGetValue(id,out var h))return h;
        h=new(id,this);halls.Add(id,h);
        if(id==35&&int.TryParse(Environment.GetEnvironmentVariable("HF_BANDIT_SIEGE_UNIX"),out int end)&&int.TryParse(Environment.GetEnvironmentVariable("HF_BANDIT_REGISTRATION_UNIX"),out int start))
        {h.getSiege().NextUnix=end;h.getSiege().RegistrationStartsUnix=start;}
        return h;
    }
    internal Clan? HallOwner(int id)=>clans.Values.FirstOrDefault(c=>c.Hideout==id);
}
internal sealed partial record Castle
{
    static readonly string[] names=["","gludio","dion","giran","oren","aden","innadril","goddard","rune","schuttgart"];
    public string getName()=>Id is >=1 and <=9?names[Id]:"";
    public bool isInSiege()=>siege.isInProgress();
    public void showSiegeInfo(Player p)
    {
        var owner=Id>9?Registry.HallOwner(Id):getOwner();
        bool lord=owner!=null&&owner==p.Guild&&p.isClanLeader();int[] hours=lord?siege.Hours?.Invoke()??[]:[];
        object[] date=hours.Length>0?[0,hours.Length,hours]:[siege.NextUnix,0];
        byte[] window=Wire.Packet((int)ServerPackets.CASTLE_SIEGE_INFO,[Id,
            lord?1:0,owner?.Id??0,owner?.Name??"",
            owner?.getLeader().getPlayer()?.getName()??"",owner?.AllyId??0,owner?.AllianceName??"",
            (int)(HighFiveWorld.GameWorld.Millis/1000),..date]);
        // In the shared world the window opens at once; a session on its own collects what it sends.
        if(HighFiveWorld.GameWorld.Current?.Of(p) is {} there)there.Post(window);else p.Pending.Add(window);
    }
    public void oustAllPlayers()
    {
        foreach(var p in Registry.OnlinePlayers)
            if(p.getInstanceId()==0&&ZoneMap.Transfer(Id,p.Position) is {} point)p.teleToLocation(point);
    }
}
internal sealed partial class Npc
{
    internal int CastleNumber()=>Id switch
    {
        35104 or 35095 or 35102=>1,35146 or 35137 or 35144=>2,35188 or 35179 or 35186=>3,
        35232 or 35221 or 35228=>4,35278 or 35266 or 35276=>5,35320 or 35311 or 35318=>6,
        35367 or 35355 or 35365=>7,35513 or 35502 or 35511=>8,35559 or 35547 or 35557=>9,
        _=>ZoneMap.CastleAt(getLocation())
    };
    public Castle? getConquerableHall()=>Id switch{35639=>Context?.Estates.Hall(64),35420=>Context?.Estates.Hall(34),_=>null};
}
internal static class MercenaryShop
{
    static readonly XElement[] offers=XElement.Load(Path.Combine(AppContext.BaseDirectory,"Data","mercenaries.xml")).Elements().ToArray();
    internal static string Open(Npc npc,Player p,string[] args)
    {
        const string no="mercmanager-no.html";
        if(npc.getCastle().isInSiege())return "mercmanager-siege.html";
        if(args.Length is <2 or >3||!int.TryParse(args[1],out int page))return no;
        var items=offers.Where(x=>(int)x.Attribute("npc")! ==npc.Id&&(int)x.Attribute("page")! ==page).ToArray();
        if(items.Length==0)return no;
        string result="";
        if(args.Length==3)
        {
            if(!int.TryParse(args[2],out int id)||items.FirstOrDefault(x=>(int)x.Attribute("id")! ==id) is not {} offer)return no;
            long price=(long)offer.Attribute("price")!;
            if(price<=0||p.getAdena()<price)result="Not enough Adena.<br>";
            else {p.P.Grant(57,-price);p.P.Grant(id,1);result="Ticket purchased.<br>";}
        }
        return "<html><body>"+result+string.Concat(items.Select(x=>$"<a action=\"bypass -h Script CastleMercenaryManager buy {page} {x.Attribute("id")!.Value}\">{System.Net.WebUtility.HtmlEncode(x.Attribute("name")!.Value)} ({x.Attribute("price")!.Value})</a><br>"))+"</body></html>";
    }
}
internal sealed partial class Siege
{
    public HashSet<int> Attackers {get;}=[];
    public int RegistrationStartsUnix {get;set;}
    public string NextDate=>NextUnix<=0?"Unscheduled":DateTimeOffset.FromUnixTimeSeconds(NextUnix).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss",System.Globalization.CultureInfo.InvariantCulture);
    public long getNextSiegeTime()=>NextUnix*1000L;
    /// <summary>Whether registration is over and the battle has not begun, asked of whoever runs the battle.</summary>
    internal Func<bool>? Waiting;
    public bool isWaitingBattle()
    {
        if(Waiting!=null)return Waiting();
        var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        return RegistrationStartsUnix>0&&RegistrationStartsUnix<=now&&now<NextUnix&&!isInProgress();
    }
}
