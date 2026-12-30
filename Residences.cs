namespace HighFiveQuests;
internal sealed partial class Siege
{
    public long EndsAt {get;set;}
    public bool isInProgress()=>Environment.TickCount64<EndsAt;
}
internal sealed partial record Castle(int Id, ClanRegistry Registry)
{
    readonly Siege siege=new();
    public Siege getSiege()=>siege;
    public Clan? getOwner()=>Registry.Owner(Id,false);
    public int getOwnerId()=>getOwner()?.Id??0;
    public int getResidenceId()=>Id;
}
internal sealed record Fort(int Id, ClanRegistry Registry)
{
    public Siege getSiege()=>Registry.FortSiege(Id);
    public Clan? getOwnerClan()=>Registry.Owner(Id,true);
    public int getContractedCastleId()=>getOwnerClan()?.ContractedCastle??0;
    public int getFortState()=>getOwnerClan()==null?0:getContractedCastleId()>0?2:1;
    public int getResidenceId()=>Id;
}
internal sealed partial class ClanRegistry
{
    readonly Dictionary<int,Castle> castles=[];
    readonly Dictionary<int,Siege> fortSieges=[];
    internal Siege FortSiege(int id)
    {
        if(!fortSieges.TryGetValue(id,out var siege))fortSieges[id]=siege=new Siege();
        return siege;
    }
    public Siege TerritoryWar {get;}=new();
    public bool isTWInProgress()=>TerritoryWar.isInProgress();
    public Castle? getCastleById(int id)
    {
        if(id<1||id>9)return null;
        if(!castles.TryGetValue(id,out var castle))castles[id]=castle=new(id,this);
        return castle;
    }
    public Fort? getFortById(int id)=>id is >=101 and <=121?new(id,this):null;
}
/// <summary>Clan rights. The position of each is its bit in what the client sends and shows.</summary>
internal enum ClanAccess
{
    NONE,INVITE_MEMBER,ASSIGN_TITLE,ACCESS_WAREHOUSE,MODIFY_RANKS,WAR_DECLARATION,REMOVE_MEMBER,CHANGE_CREST,DISMISS_MENTEE,MEMBER_FAME,ACCESS_AIRSHIP,
    HALL_OPEN_DOOR,HALL_FUNCTIONS,HALL_AUCTION,HALL_BANISH,HALL_MANAGE_FUNCTIONS,
    CASTLE_OPEN_DOOR,CASTLE_MANOR,CASTLE_SIEGE,CASTLE_FUNCTIONS,CASTLE_BANISH,CASTLE_VAULT,CASTLE_MERCENARIES,CASTLE_MANAGE_FUNCTIONS
}
internal sealed partial class Npc
{
    static readonly ClanRegistry unowned=new();
    public Castle getCastle()
    {
        var registry=Context?.Estates??unowned;
        return registry.getCastleById(CastleNumber())??new Castle(0,unowned);
    }
    public Fort getFort()
    {
        var registry=Context?.Estates??unowned;
        return registry.getFortById(ZoneMap.FortAt(getLocation()))??new Fort(0,unowned);
    }
    public bool isMyLord(Player p)=>p.isClanLeader()&&p.Guild!=null&&getCastle().getOwner()==p.Guild;
}

internal sealed partial class ClanRegistry
{
    // UTC milliseconds. An unscheduled hall stays closed.
    public long BeastSiegeAt=long.TryParse(Environment.GetEnvironmentVariable("HF_BEAST_SIEGE_MS"),out var ms)?ms:0;
    public bool BeastRegistrationOpen(long now)=>BeastSiegeAt>now&&BeastSiegeAt-now<=7200000;
}
