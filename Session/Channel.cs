using static Wire;
namespace HighFiveQuests;
internal sealed class CommandChannel
{
    internal readonly List<Party> Teams=[];
    public int getMemberCount()=>Teams.Sum(team=>team.getMemberCount());
    public void Join(Party party)
    {
        if(party.Channel==null&&party.Members.Count>1)Take(party);
    }
    /// <summary>Takes in a party of any size.</summary>
    internal void Take(Party party)
    {
        Teams.Add(party);
        party.Channel=this;
        foreach(var member in party.Members)member.Post(Packets.ExOpenMPCC());
    }
    public void Leave(Party party)
    {
        if(!Teams.Remove(party))return;
        party.Channel=null;
        foreach(var member in party.Members)member.Post(Packets.ExCloseMPCC());
        if(Teams.Count==1)Leave(Teams[0]);
    }
    public void forEachMember(Func<Player,bool> visit)
    {
        foreach(var member in Teams.SelectMany(t=>t.Members).ToArray())
        {
            if(!visit(member))break;
            member.Dirty=true;
        }
    }
}
internal sealed partial class PartyLobby
{
    readonly Dictionary<Player,(Player Host,Party From,Party To,long Until)> requests=[];
    internal void ChannelRequest(Player p,ExClientPackets op,BinaryReader r,long now)
    {
        if(p.Group is not {} team||!team.isLeader(p))return;
        if(op==ExClientPackets.REQUEST_EX_ACCEPT_JOIN_MPCC)
        {
            if(!requests.Remove(p,out var offer)||r.ReadInt32()!=1||now>=offer.Until||
                team!=offer.To||team.Channel!=null||offer.Host.Group!=offer.From||!offer.From.isLeader(offer.Host)||
                (offer.From.Channel!=null&&offer.From.Channel.Teams[0]!=offer.From))return;
            var channel=offer.From.Channel??new CommandChannel();
            channel.Join(offer.From);
            channel.Join(team);
            return;
        }
        if(!online.TryGetValue(r.Text(32),out var target)||target.Group is not {} other||other==team||
            !other.isLeader(target)||team.Channel!=null&&team.Channel.Teams[0]!=team)return;
        if(op==ExClientPackets.REQUEST_EX_ASK_JOIN_MPCC&&other.Channel==null)
        {
            requests[target]=(p,team,other,now+30000);
            target.Post(Packets.ExAskJoinMPCC(p.Name));
        }
        else if(op==ExClientPackets.REQUEST_EX_OUST_FROM_MPCC&&team.Channel!=null&&other.Channel==team.Channel)
            team.Channel.Leave(other);
    }
}
