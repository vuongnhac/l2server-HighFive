using static Wire;
namespace HighFiveQuests;

internal sealed class Party(Player leader,int distribution)
{
    /// <summary>How finds are shared, as the client numbers it.</summary>
    public int Distribution=distribution;
    /// <summary>Who took the last find when members take turns.</summary>
    internal int Turn;
    internal List<Player> Members=[leader];
    public List<Player> getMembers()=>Members.ToList();
    public int getMemberCount()=>Members.Count;
    public Player getLeader()=>Members[0];
    public bool isLeader(Player p)=>Members.Count>0&&Members[0]==p;
    public int getLeaderObjectId()=>getLeader().getObjectId();
    public bool containsPlayer(Player p)=>Members.Contains(p);
    internal CommandChannel? Channel;
    /// <summary>The way through the Dimensional Rift, while the party is inside.</summary>
    internal HighFiveWorld.RiftJourney? Rift;
    /// <summary>The entry for the Underground Coliseum, while the party waits or fights there.</summary>
    internal HighFiveWorld.Squad? Squad;
    public bool isInCommandChannel()=>Channel!=null;
    public CommandChannel? getCommandChannel()=>Channel;
    /// <summary>A party put together by the server.</summary>
    internal static Party Of(IEnumerable<Player> members)
    {
        Party? made=null;foreach(var p in members){if(made==null)made=new(p,0);else made.Members.Add(p);p.Group=made;}
        made!.Publish();return made;
    }
    public void Publish()
    {
        foreach(var p in Members)
        {
            List<object> data=[getLeaderObjectId(),Distribution,Members.Count-1];
            foreach(var m in Members.Where(x=>x!=p))
                data.AddRange([m.getObjectId(),m.Name,0,0,m.Hp,m.MaxHp,m.Mp,m.MaxMp,m.getLevel(),m.getClassId(),0,(int)m.getRace(),0,0,0]);
            p.Post(Packet(78,data.ToArray()));
        }
    }
    /// <summary>Hands the leadership to another member, and the command channel with it.</summary>
    internal void Lead(Player next)
    {
        int at=Members.IndexOf(next);
        if(at<1)return;
        (Members[0],Members[at])=(next,Members[0]);
        var said=new HighFiveWorld.SystemMessage(SystemMessageId.C1_HAS_BECOME_THE_PARTY_LEADER).addString(next.Name).Encode();
        foreach(var m in Members){m.Post(said);m.Post(Packets.PartySmallWindowDeleteAll());m.Dirty=true;}
        Publish();
        if(Channel?.Teams[0]==this)foreach(var m in Channel.Teams.SelectMany(t=>t.Members))m.Post(new HighFiveWorld.SystemMessage(SystemMessageId.COMMAND_CHANNEL_AUTHORITY_HAS_BEEN_TRANSFERRED_TO_C1).addString(next.Name).Encode());
    }
    /// <param name="lost">Whether the connection of the member broke rather than that it chose to go.</param>
    public void Leave(Player p,bool lost=false)
    {
        // A party does not outlive its leader unless the settings allow it or the leader was cut off.
        if(!lost&&Members.Count>2&&isLeader(p)&&!HighFiveWorld.PlayerConfig.ALT_LEAVE_PARTY_LEADER)
        {
            foreach(var m in Members.ToArray())m.Post(new HighFiveWorld.SystemMessage(SystemMessageId.THE_PARTY_HAS_DISPERSED).Encode());
            while(Members.Count>0)Leave(Members[^1],true);
            return;
        }
        bool led=isLeader(p);if(!Members.Remove(p))return;
        if(Channel!=null){p.Post(Packets.ExCloseMPCC());if(Members.Count<2)Channel.Leave(this);}
        HighFiveWorld.Festival.Parted(p);p.Group=null;Rift?.Disband(HighFiveWorld.GameWorld.Current?.Of(p));p.Post(Packets.PartySmallWindowDeleteAll());HighFiveWorld.PartyLoot.Left(this,p);
        if(Members.Count==1){Leave(Members[0],true);return;}
        if(Members.Count==0)return;
        if(led)foreach(var m in Members){m.Post(new HighFiveWorld.SystemMessage(SystemMessageId.C1_HAS_BECOME_THE_PARTY_LEADER).addString(Members[0].Name).Encode());m.Post(Packets.PartySmallWindowDeleteAll());}
        Publish();
    }
}

internal sealed partial class PartyLobby
{
    readonly Dictionary<string,Player> online=new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<Player,(Player Host,int Mode,long Until)> offers=[];
    public void Register(Player p)=>online.Add(p.Name,p);
    /// <summary>A member goes by another name from now on.</summary>
    internal void Renamed(Player p,string before)
    {
        if(online.Remove(before))online[p.Name]=p;
        if(p.Group is not {} party)return;
        foreach(var m in party.Members)m.Post(Packets.PartySmallWindowDeleteAll());
        party.Publish();
    }
    public void Disconnect(Player p)
    {
        p.Group?.Leave(p,true);online.Remove(p.Name);
        requests.Remove(p);foreach(var key in requests.Where(kv=>kv.Value.Host==p).Select(kv=>kv.Key).ToArray())requests.Remove(key);
        offers.Remove(p);
        foreach(var guest in offers.Where(a=>a.Value.Host==p).Select(a=>a.Key).ToArray())offers.Remove(guest);
    }
    static bool InPit(Player p)=>HighFiveWorld.GameWorld.Current?.Of(p)?.PitState>0;
    static void Tell(Player p,string words)=>HighFiveWorld.GameWorld.Current?.Of(p)?.sendMessage(words);
    public bool Handle(Player p,ClientPackets op,BinaryReader r,long now)
    {
        switch(op)
        {
            case ClientPackets.REQUEST_JOIN_PARTY:
                var name=r.Text(32);
                int mode=r.ReadInt32();
                if(mode is <0 or >4||!online.TryGetValue(name,out var guest)||guest==p||guest.Group!=null||
                   p.Group is {} party&&(party.getLeader()!=p||party.getMemberCount()>=HighFiveWorld.PlayerConfig.ALT_PARTY_MAX_MEMBERS)||
                   offers.TryGetValue(guest,out var prev)&&prev.Until>now){p.Post([31]);break;}
                if(HighFiveWorld.GameWorld.Current is {} world&&world.Of(p) is {} asker&&world.Of(guest) is {} asked&&HighFiveWorld.OlympiadRules.Apart(asker,asked))
                {
                    asker.sendPacket(SystemMessageId.A_USER_CURRENTLY_PARTICIPATING_IN_THE_OLYMPIAD_CANNOT_SEND_PARTY_AND_FRIEND_INVITATIONS);p.Post([31]);break;
                }
                if(HighFiveWorld.GameWorld.Current is {} realm&&realm.Of(p) is {} from&&realm.Of(guest) is {} to)
                {
                    bool barred=true;
                    if(HighFiveWorld.Penalties.Has(from,HighFiveWorld.PenaltyType.PARTY_BAN))from.sendPacket(SystemMessageId.YOU_HAVE_BEEN_REPORTED_AS_AN_ILLEGAL_PROGRAM_USER_SO_PARTICIPATING_IN_A_PARTY_IS_NOT_ALLOWED);
                    else if(HighFiveWorld.Penalties.Has(to,HighFiveWorld.PenaltyType.PARTY_BAN))from.sendPacket(new HighFiveWorld.SystemMessage(SystemMessageId.C1_HAS_BEEN_REPORTED_AS_AN_ILLEGAL_PROGRAM_USER_AND_CANNOT_JOIN_A_PARTY).addString(to.getName()));
                    else if(HighFiveWorld.Penalties.Jailed(from)||HighFiveWorld.Penalties.Jailed(to))from.sendMessage("You cannot invite a player while is in Jail.");
                    else if(from.isCursedWeaponEquipped()||to.isCursedWeaponEquipped())from.sendPacket(SystemMessageId.INVALID_TARGET);
                    else if((from.isRegisteredOnEvent()||to.isRegisteredOnEvent())&&!(HighFiveWorld.GeneralConfig.ALLOW_PARTY_IN_SAME_EVENT&&from.InstanceId==to.InstanceId&&from.isRegisteredOnEvent()&&to.isRegisteredOnEvent()))from.sendMessage("Event paticipants cannot be invited to parties.");
                    else if(from.isRegisteredOnEvent()&&from.getTeam()!=to.getTeam())from.sendMessage("You cannot be invited to a party of another team.");
                    else barred=false;
                    if(barred){p.Post([31]);break;}
                }
                mode=p.Group?.Distribution??mode;
                offers[guest]=(p,mode,now+30000);
                guest.Post(Packet(57,p.Name,mode));break;
            case ClientPackets.REQUEST_ANSWER_JOIN_PARTY:
                bool yes=r.ReadInt32()==1;
                if(!offers.Remove(p,out var offer)||offer.Until<=now){p.Post([31]);break;}
                var host=offer.Host;
                if(!yes||p.Group!=null||host.Group is {} g&&(g.getLeader()!=host||g.getMemberCount()>=HighFiveWorld.PlayerConfig.ALT_PARTY_MAX_MEMBERS))
                {host.Post(Packets.JoinParty(0));break;}
                if(host.Group?.Rift!=null){Tell(host,"You cannot invite a player when you are in the Dimensional Rift.");host.Post(Packets.JoinParty(0));break;}
                host.Group??=new(host,offer.Mode);
                p.Group=host.Group;p.Group.Members.Add(p);
                if(p.Group.Channel!=null)p.Post(Packets.ExOpenMPCC());
                host.Post(Packets.JoinParty(1));p.Group.Publish();break;
            case ClientPackets.REQUEST_WITH_DRAWAL_PARTY:
                if(InPit(p))Tell(p,"You can't dismiss party member when you are in Underground Coliseum.");
                else if(p.Group?.Rift!=null)Tell(p,"You can't exit party when you are in Dimensional Rift.");else p.Group?.Leave(p);
                break;
            case ClientPackets.REQUEST_OUST_PARTY_MEMBER:
                string target=r.Text(32);
                if(InPit(p))Tell(p,"You can't dismiss party member when you are in Underground Coliseum.");
                else if(p.Group?.Rift!=null&&p.Group.getLeader()==p)Tell(p,"You can't dismiss party member when you are in Dimensional Rift.");
                else if(p.Group is {} group&&group.getLeader()==p&&online.TryGetValue(target,out var victim)&&victim.Group==group)
                    group.Leave(victim);
                else p.Post([31]);
                break;
            default:return false;
        }
        return true;
    }
}
