using static Wire;
using System.Text.Json.Serialization;
namespace HighFiveQuests;

internal sealed record ClanMember(Player? Online)
{
    public Player? getPlayer()=>Online;
}
internal record PledgeShowInfoUpdate(Clan Data,bool War=false)
{
    public byte[] PacketBytes()=>Packet(142,Data.Id,Data.CrestId,Data.Level,Data.Castle,Data.Hideout,Data.Fort,0,Data.Reputation,0,0,Data.AllyId,Data.AllianceName??"",Data.AllyCrestId,War||Data.Wars.Count>0?1:0);
}
internal sealed partial class Clan
{
    public int Id {get;set;}
    public int Founder {get;set;}
    public string Name {get;set;}="";
    public int Level {get;set;}
    public int Castle {get;set;}
    public int Fort {get;set;}
    public int ContractedCastle {get;set;}
    public int Hideout {get;set;}
    int renown;
    /// <summary>Skills of the clan sleep from the moment its reputation is used up until it has some again (setReputationScore).</summary>
    internal bool Asleep {get;private set;}
    public int Reputation
    {
        get=>renown;
        set
        {
            int before=renown;renown=Math.Clamp(value,-100_000_000,100_000_000);
            if(before>0==renown>0&&before<0==renown<0)return;
            bool turned=before>0!=renown>0;if(turned)Asleep=renown<=0;
            if(Online.Count>0)HighFiveWorld.PledgeSkills.Turned(this,turned);
        }
    }
    public bool AirshipLicensed {get;set;}
    public int AirshipFuel {get;set;}
    [System.Text.Json.Serialization.JsonIgnore] public bool AirshipActive {get;set;}
    public int BloodAlliances {get;set;}
    public int getBloodAllianceCount()=>BloodAlliances;
    public void resetBloodAllianceCount()=>BloodAlliances=0;
    /// <summary>What a clan earns by holding a fortress. Its supply officer hands them out.</summary>
    public int BloodOaths {get;set;}
    internal readonly Dictionary<int,Player> Online=[];
    static readonly (int Sp,int Item,int Amount)[] upgrades=[
        (20000,57,650000),(100000,57,2500000),(350000,1419,1),(1000000,3874,1),(2500000,3870,1)];
    public bool Promote(Player actor)
    {
        if(Level>=5)return RaiseRank(actor);
        if(actor.Guild!=this||!actor.isClanLeader()||(uint)Level>=upgrades.Length)return false;
        var fee=upgrades[Level];
        if(actor.P.Sp<fee.Sp||actor.P.Bag.GetValueOrDefault(fee.Item)<fee.Amount)return false;
        actor.P.Sp-=fee.Sp;
        actor.P.Grant(fee.Item,-fee.Amount);
        Level++;
        broadcastToOnlineMembers(new(this));
        return true;
    }
    public int getId()=>Id;
    public string getName()=>Name;
    public int getLevel()=>Level;
    public int getCastleId()=>Castle;
    public int getFortId()=>Fort;
    public int getHideoutId()=>Hideout;
    public int getReputationScore()=>Reputation;
    public void addReputationScore(int reward)=>Reputation=(int)Math.Clamp((long)Reputation+reward,int.MinValue,int.MaxValue);
    public ClanMember getLeader()=>new(Online.GetValueOrDefault(Founder));
    public void broadcastToOnlineMembers(PledgeShowInfoUpdate update)
    {
        var packet=update.PacketBytes();
        foreach(var member in Online.Values)member.Post(packet);
    }
}
internal sealed partial class ClanRegistry
{
    readonly Dictionary<int,Clan> clans=[];
    internal Clan? Owner(int id,bool fort)=>clans.Values.FirstOrDefault(c=>(fort?c.Fort:c.Castle)==id);
    readonly Dictionary<int,Player> online=[];
    readonly Dictionary<int,(int Host,long Due,int Type)> offers=[];
    readonly Dictionary<int,Progress> roster=[];
    public void Load(IEnumerable<Hero> heroes)
    {
        foreach(var h in heroes)
        {
            roster[h.Id]=h.Progress;faces[h.Id]=(h.Name,h.Job,h.Sex);
            if(h.Progress.Founded is {} c&&c.Founder==h.Id)clans[c.Id]=c;
        }
        ApplyLeadershipRequests();
        ExpireClans(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    }
    internal Player[] OnlinePlayers=>online.Values.ToArray();
    internal Player[] Defenders(int side)=>online.Values.Where(p=>p.P.War.Side==side).ToArray();
    public void Enter(Player p,Hero? hero=null)
    {
        p.Clans=this;
        int id=p.getObjectId();
        roster[id]=p.P;online[id]=p;
        if(hero!=null)faces[id]=(hero.Name,hero.Job,hero.Sex);
        else if(!faces.ContainsKey(id))faces[id]=(p.Name,0,0);
        if(!clans.TryGetValue(p.P.ClanId,out var c))return;
        Attach(p,c);Announce(c,id);
        var here=new SystemMessage(SystemMessageId.CLAN_MEMBER_S1_HAS_LOGGED_INTO_GAME).addString(p.Name).Encode();
        foreach(var (other,mate) in c.Online)if(other!=id)mate.Post(here);
    }
    public void Disconnect(Player p)
    {
        p.Arena?.Leave(p);
        ExitFlight(p);
        int id=p.getObjectId();
        Battle.Release(p);
        online.Remove(id);offers.Remove(id);
        if(p.Guild is {} left&&left.Online.Remove(id))Announce(left,id);
        foreach(var key in offers.Where(x=>x.Value.Host==id).Select(x=>x.Key).ToArray())offers.Remove(key);
    }
    /// <summary>A character has another name or sex now.</summary>
    internal void Known(Hero h)
    {
        faces[h.Id]=(h.Name,h.Job,h.Sex);
        if(!online.TryGetValue(h.Id,out var p)||p.Guild is not {} c)return;
        if(c.Founder==h.Id)c.LeaderName=h.Name;
        foreach(var mate in c.Online.Values)mate.Post(new PledgeShowInfoUpdate(c).PacketBytes());
        Announce(c,h.Id);
    }
    static void Attach(Player p,Clan c)
    {
        p.Guild=c;p.P.ClanId=c.Id;c.Online[p.getObjectId()]=p;if(c.Founder==p.getObjectId())c.LeaderName=p.Name;
        p.Post(new PledgeShowInfoUpdate(c).PacketBytes());
    }
    static long Clock=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    internal bool Create(Player p,string name)
    {
        if(p.getLevel()<10||p.Guild!=null||p.P.NoNewClanUntil>Clock||!System.Text.RegularExpressions.Regex.IsMatch(name,@"\A[A-Za-z][A-Za-z0-9]{1,15}\z")
            ||clans.Values.Any(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase)))return false;
        int id=p.getObjectId();
        int clanId=id+1_000_000;while(clans.ContainsKey(clanId))clanId++;
        var clan=new Clan{Id=clanId,Founder=id,Name=name};
        clans.Add(clan.Id,clan);p.P.Founded=clan;Attach(p,clan);return true;
    }
    internal bool Handle(Player p,ClientPackets op,BinaryReader r,long now)
    {
        int id=p.getObjectId();
        switch(op)
        {
            case ClientPackets.REQUEST_JOIN_PLEDGE:
                int target=r.ReadInt32(),type=r.ReadInt32();
                if(p.Guild!=null&&online.TryGetValue(target,out var wanted)&&p.hasAccess(ClanAccess.INVITE_MEMBER))
                {
                    if(p.Guild.NoMembersUntil>Clock){p.sendPacket(new SystemMessage(SystemMessageId.AFTER_A_CLAN_MEMBER_IS_DISMISSED_FROM_A_CLAN_THE_CLAN_MUST_WAIT_AT_LEAST_A_DAY_BEFORE_ACCEPTING_A_NEW_MEMBER));p.Post([31]);break;}
                    if(wanted.P.NoClanUntil>Clock){p.sendPacket(new SystemMessage(SystemMessageId.C1_CANNOT_JOIN_THE_CLAN_BECAUSE_ONE_DAY_HAS_NOT_YET_PASSED_SINCE_THEY_LEFT_ANOTHER_CLAN).addPcName(wanted));p.Post([31]);break;}
                }
                if(!p.hasAccess(ClanAccess.INVITE_MEMBER)||p.Guild!.Capacity(type)==0||!online.TryGetValue(target,out var other)||other.Guild!=null
                    ||type==-1&&!AcademyEligible(other,p.Guild!)||offers.TryGetValue(target,out var prior)&&prior.Due>now){p.Post([31]);break;}
                offers[target]=(id,now+30000,type);other.Post(Packet(44,id,p.Guild!.Name,type,p.Guild.Name));break;
            case ClientPackets.REQUEST_ANSWER_JOIN_PLEDGE:
                bool accept=r.ReadInt32()==1;
                if(!offers.Remove(id,out var offer)||offer.Due<=now||!online.TryGetValue(offer.Host,out var host)
                    ||!host.hasAccess(ClanAccess.INVITE_MEMBER)||p.Guild!=null||p.P.NoClanUntil>Clock||host.Guild!.NoMembersUntil>Clock){p.Post([31]);break;}
                var c=host.Guild!;
                int cap=c.Capacity(offer.Type);
                bool academy=offer.Type==-1;
                if(!accept||academy&&!AcademyEligible(p,c)||roster.Values.Count(x=>x.ClanId==c.Id&&(x.AcademyMember?-1:x.ClanUnitId)==offer.Type)>=cap){host.Post(Packets.JoinPledge(0));break;}
                p.P.ClanUnitId=academy?0:offer.Type;p.P.AcademyMember=academy;p.P.AcademySince=academy?p.getLevel():0;p.P.ClanRank=0;p.P.NoClanUntil=0;Attach(p,c);Announce(c,id);host.Post(Packets.JoinPledge(c.Id));p.Post(Packets.JoinPledge(c.Id));break;
            case ClientPackets.REQUEST_WITHDRAWAL_PLEDGE:
                if(p.Guild==null||p.isClanLeader()){p.Post([31]);break;}
                if(p.Fighting){p.sendPacket(new SystemMessage(SystemMessageId.YOU_CANNOT_LEAVE_A_CLAN_WHILE_ENGAGED_IN_COMBAT));p.Post([31]);break;}
                var old=p.Guild;Remove(old,id,Clock+HighFiveWorld.PlayerConfig.ALT_CLAN_JOIN_DAYS*86400L);
                var gone=new SystemMessage(SystemMessageId.S1_HAS_WITHDRAWN_FROM_THE_CLAN).addString(p.Name).Encode();
                foreach(var mate in old.Online.Values){mate.Post(gone);mate.Post(Packet((int)ServerPackets.PLEDGE_SHOW_MEMBER_LIST_DELETE,p.Name));}
                p.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_WITHDRAWN_FROM_THE_CLAN));
                p.sendPacket(new SystemMessage(SystemMessageId.AFTER_LEAVING_OR_HAVING_BEEN_DISMISSED_FROM_A_CLAN_YOU_MUST_WAIT_AT_LEAST_A_DAY_BEFORE_JOINING_ANOTHER_CLAN));break;
            default:return false;
        }
        return true;
    }
}

internal record RadarControl(int Show,int Type,int X,int Y,int Z);
internal sealed class SystemMessage(SystemMessageId id)
{
    readonly List<object> fields=[];
    public SystemMessage addPcName(Player member){fields.AddRange([0,member.getName()]);return this;}
    public SystemMessage addInstanceName(int id){fields.AddRange([10,id]);return this;}
    public SystemMessage addString(string text){fields.AddRange([0,text]);return this;}
    public SystemMessage addInt(int amount){fields.AddRange([1,amount]);return this;}
    public byte[] Encode()=>Packet(98,[(int)id,fields.Count/2, ..fields]);
}
