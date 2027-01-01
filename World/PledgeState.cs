using static Wire;
namespace HighFiveQuests;

/// <summary>Why a clan has to wait before its next alliance.</summary>
internal enum AllyBan {None,Left,Was_Dismissed,Dismissed_Someone,Dissolved}
internal sealed partial class Clan
{
    const int NEWCOMER=5,STUDENT=9;
    /// <summary>What each rank from 1 to 9 may do, one bit per right.</summary>
    public Dictionary<int,int> Powers {get;set;}=[];
    public int CrestId {get;set;}
    public int CrestLargeId {get;set;}
    public int AllyCrestId {get;set;}
    /// <summary>Pictures this clan uploaded. An alliance's crest is kept by the clan that leads it.</summary>
    public Dictionary<int,byte[]> Crests {get;set;}=[];
    /// <summary>Unix seconds until which nobody may join after a member was sent away.</summary>
    public long NoMembersUntil {get;set;}
    public AllyBan AllianceBan {get;set;}
    /// <summary>Enemies killed and members lost in the siege being fought.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal int SiegeKills,SiegeDeaths;
    internal int RankOf(int id,Progress p)=>id==Founder?0:p.AcademyMember?STUDENT:p.ClanRank>0?p.ClanRank:NEWCOMER;
    const int EVERYTHING=(1<<(int)ClanAccess.CASTLE_MANAGE_FUNCTIONS+1)-1;
    internal int PowersOf(int id,Progress p)=>id==Founder?EVERYTHING:Powers.GetValueOrDefault(RankOf(id,p));
    internal bool Allows(int id,Progress p,ClanAccess access)=>(PowersOf(id,p)&1<<(int)access)!=0;
}
internal sealed partial class Progress
{
    /// <summary>The rank the clan gave, from 1 to 9. Zero is a newcomer's.</summary>
    public int ClanRank {get;set;}
    /// <summary>Skills that come with rank and residence, worked out anew in each session.</summary>
    [System.Text.Json.Serialization.JsonIgnore] internal HighFiveWorld.SkillHolder[] Offices=[];
    /// <summary>Unix seconds until which no clan may be joined.</summary>
    public long NoClanUntil {get;set;}
    /// <summary>The level at which the character entered the clan's academy.</summary>
    public int AcademySince {get;set;}
    /// <summary>Until when the leader of a dissolved clan may not found another.</summary>
    public long NoNewClanUntil {get;set;}
}
internal sealed partial class Siege
{
    /// <summary>Clans the owner accepted, and those still waiting for an answer.</summary>
    public HashSet<int> Defenders {get;}=[];
    public HashSet<int> Volunteers {get;}=[];
    /// <summary>Hours the lord may choose from. None once the date is settled.</summary>
    internal Func<int[]>? Hours;
    internal void Drop(int clan){Attackers.Remove(clan);Defenders.Remove(clan);Volunteers.Remove(clan);}
}
internal sealed partial class ClanRegistry
{
    internal sealed record Member(int Id,string Name,int Job,int Sex,Progress P,bool Online)
    {
        internal int Unit=>P.AcademyMember?-1:P.ClanUnitId;
        internal int Class=>P.Profession??Job;
        internal int Race=>Realm.Root(P.BaseClass(Job)).Race;
    }
    readonly Dictionary<int,(string Name,int Job,int Sex)> faces=[];
    internal IEnumerable<Clan> All=>clans.Values;
    internal Clan? Named(string name)=>clans.Values.FirstOrDefault(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
    internal Member[] Members(Clan c)=>roster.Where(m=>m.Value.ClanId==c.Id).Select(m=>
    {
        var face=faces.GetValueOrDefault(m.Key,("",0,0));
        return new Member(m.Key,face.Item1,face.Item2,face.Item3,m.Value,online.TryGetValue(m.Key,out var here)&&HighFiveWorld.GameWorld.Current?.Of(here)?.Detached!=true);
    }).OrderBy(m=>m.Id).ToArray();
    internal byte[]? CrestData(int id)=>id==0?null:clans.Values.Select(c=>c.Crests.GetValueOrDefault(id)).FirstOrDefault(b=>b!=null);
    /// <summary>Numbers are never used twice, because clients keep the pictures they have seen.</summary>
    internal int StoreCrest(Clan c,byte[] art)
    {
        int id=Math.Max((int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds()-1_600_000_000),clans.Values.SelectMany(x=>x.Crests.Keys).DefaultIfEmpty().Max()+1);
        lastCrest=id=Math.Max(id,lastCrest+1);c.Crests[id]=art;return id;
    }
    int lastCrest;
    internal bool AtWar(Clan c)=>c.Wars.Count>0||clans.Values.Any(x=>x.Wars.Contains(c.Id));
    /// <summary>The member list as the clan window wants it: the main clan first, then the units and everyone in them.</summary>
    internal IEnumerable<byte[]> Roll(Clan c)
    {
        var all=Members(c);var main=all.Where(m=>m.Unit==0).ToArray();
        yield return Packet((int)ServerPackets.PLEDGE_SHOW_MEMBER_LIST_ALL,[0,c.Id,0,c.Name,c.getLeaderName(),c.CrestId,c.Level,c.Castle,c.Hideout,c.Fort,0,c.Reputation,0,0,c.AllyId,c.AllianceName??"",c.AllyCrestId,AtWar(c)?1:0,0,
            main.Length,..main.SelectMany(m=>new object[]{m.Name,m.P.Level,m.Class,m.Online?m.Sex:1,m.Online?m.Race:1,m.Online?m.Id:0,m.P.Sponsor!=0?1:0})]);
        foreach(var (id,unit) in c.Units.OrderBy(u=>u.Key))
            yield return WorldPackets.Extended(ServerPackets.PLEDGE_RECEIVE_SUB_PLEDGE_CREATED,1,id,unit.Name,id==-1?"":all.FirstOrDefault(m=>m.Id==unit.Leader)?.Name??"");
        foreach(var m in all.Where(m=>m.Unit!=0))
            yield return Packet((int)ServerPackets.PLEDGE_SHOW_MEMBER_LIST_ADD,m.Name,m.P.Level,m.Class,0,1,m.Online?m.Id:0,m.Unit);
    }
    /// <summary>The client of a member is gone although the character stays.</summary>
    internal void Away(Player p){if(p.Guild is {} c)Announce(c,p.getObjectId());}
    void Announce(Clan c,int id)
    {
        if(Members(c).FirstOrDefault(m=>m.Id==id) is not {} m)return;
        var line=Packet((int)ServerPackets.PLEDGE_SHOW_MEMBER_LIST_UPDATE,m.Name,m.P.Level,m.Class,m.Sex,m.Race,m.Online?m.Id:0,m.Online?m.Unit:0,m.Unit==-1&&m.P.Sponsor!=0?1:0);
        foreach(var (other,p) in c.Online)if(other!=id)p.Post(line);
    }
    /// <summary>Takes a member out of the clan, whether present or not. Until when, in Unix seconds, no other clan may be joined.</summary>
    internal void Remove(Clan c,int id,long until)
    {
        if(id==c.Founder||!roster.TryGetValue(id,out var m)||m.ClanId!=c.Id)return;
        foreach(int key in c.Units.Where(u=>u.Value.Leader==id).Select(u=>u.Key).ToArray())c.Units[key]=c.Units[key] with{Leader=0};
        if(roster.TryGetValue(m.Sponsor,out var sponsor))sponsor.Apprentice=0;
        if(roster.TryGetValue(m.Apprentice,out var trainee))trainee.Sponsor=0;
        HighFiveWorld.Circlets.Take(m,c.Castle);
        m.Apprentice=m.Sponsor=m.ClanUnitId=m.ClanId=m.ClanRank=m.AcademySince=0;m.AcademyMember=false;m.NoClanUntil=until;
        if(!m.Noble)m.Title="";
        c.Online.Remove(id);
        if(!online.TryGetValue(id,out var p))return;
        p.Guild=null;p.Dirty=true;p.Post(Packets.JoinPledge(0));p.Post(Packet((int)ServerPackets.PLEDGE_SHOW_MEMBER_LIST_DELETE_ALL));
    }
}
