namespace HighFiveQuests;
internal sealed partial class Clan
{
    public int Successor {get;set;}
    public long DissolveAt {get;set;}
    public HashSet<int> Wars {get;set;}=[];
    public Dictionary<int,int> PledgeSkills {get;set;}=[];
}
internal sealed partial class ClanRegistry
{
    internal string? ManageLeadership(Player p,string evt,long now)
    {
        if(!p.isClanLeader()||p.Guild is not {} c)return "NotClanLeader.htm";
        if(evt=="recover_clan"){
            if(c.DissolveAt<=now)return "No pending dissolution.";
            c.DissolveAt=0;return "Dissolution canceled.";
        }
        if(evt=="dissolve_clan"){
            if(c.DissolveAt!=0||c.AllyId!=0||c.Wars.Count>0||c.Castle!=0||c.Fort!=0||c.Hideout!=0||
                p.P.War.Side!=0||castles.Values.Select(x=>x.getSiege()).Concat(fortSieges.Values).Any(s=>s.Attackers.Contains(c.Id)))return "Clan cannot be dissolved.";
            c.DissolveAt=now+HighFiveWorld.PlayerConfig.ALT_CLAN_DISSOLVE_DAYS*86400000L;c.Successor=0;
            int lv=p.getLevel();
            if(lv<85)p.P.Xp=Math.Max(0,p.P.Xp-(Realm.Data.ExpForLevel(lv+1)-Realm.Data.ExpForLevel(lv))*4/100);
            return "Dissolution scheduled in seven days.";
        }
        if(evt=="cancel_clan_leader_change"){
            if(c.Successor==0)return "No pending delegation.";
            c.Successor=0;return "9000-07-canceled.htm";
        }
        var name=evt.Split(' ',2);
        if(name.Length!=2||c.DissolveAt!=0)return null;
        var member=c.Online.Values.FirstOrDefault(m=>m.Name.Equals(name[1],StringComparison.OrdinalIgnoreCase));
        if(member==null||member==p||member.P.AcademyMember)return "Invalid successor.";
        if(c.Successor!=0)return "9000-07-in-progress.htm";
        if(HighFiveWorld.PlayerConfig.ALT_CLAN_LEADER_INSTANT_ACTIVATION)return Succeed(c,member.getObjectId())?"9000-07-success.htm":"Invalid successor.";
        c.Successor=member.getObjectId();return "9000-07-success.htm";
    }
    internal void ApplyLeadershipRequests()
    {
        foreach(var c in clans.Values.Where(c=>c.Successor>0).ToArray())Succeed(c,c.Successor);
    }
    /// <summary>Makes a member the leader of the clan.</summary>
    internal bool Succeed(Clan c,int id)
    {
        c.Successor=0;
        if(!roster.TryGetValue(id,out var member)||member.ClanId!=c.Id||member.AcademyMember||member.Founded!=null)return false;
        int before=c.Founder;
        roster[before].Founded=null;
        c.Founder=id;member.Founded=c;
        foreach(var k in c.Units.Where(u=>u.Value.Leader==id).Select(u=>u.Key).ToArray())c.Units[k]=c.Units[k] with{Leader=0};
        member.ClanUnitId=0;
        foreach(int one in new[]{before,id})if(c.Online.GetValueOrDefault(one) is {} p)p.Dirty=true;
        return true;
    }
    long nextCheck;
    internal void ExpireClans(long now)
    {
        if(now<nextCheck)return;
        nextCheck=now+1000;
        foreach(var c in clans.Values.Where(c=>c.DissolveAt>0&&c.DissolveAt<=now).ToArray())Dissolve(c);
    }
    internal void Dissolve(Clan c)
    {
        foreach(var member in roster.Values.Where(m=>m.ClanId==c.Id)){
            if(roster.GetValueOrDefault(c.Founder)==member)member.NoNewClanUntil=Clock+HighFiveWorld.PlayerConfig.ALT_CLAN_CREATE_DAYS*86400L;
            member.Founded=null;member.ClanId=member.ClanUnitId=member.Apprentice=member.Sponsor=0;member.AcademyMember=false;member.ClanRank=0;
        }
        foreach(var other in clans.Values)other.Wars.Remove(c.Id);
        foreach(var m in c.Online.Values){m.Guild=null;m.Dirty=true;m.Post(Packets.JoinPledge(0));}
        c.Online.Clear();clans.Remove(c.Id);HighFiveWorld.HallAuctions.Forget(c.Id);HighFiveWorld.HallWar.Forget(c.Id);
    }
}
