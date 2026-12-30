using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>A notice for people looking for company. The first member owns it.</summary>
internal sealed class PartyRoom(int id,Player owner)
{
    internal readonly int Id=id;
    internal string Title="";
    internal int Loot,Least,Most,Seats;
    internal readonly List<Player> Members=[owner];
    internal Player Owner=>Members[0];
    /// <summary>The town of its owner, numbered as on the board of the client.</summary>
    internal int Place=>MapRegionData.getInstance().getMapRegion(Owner.X,Owner.Y)?.Board??0;
    internal bool Suits(Player p)=>p.getLevel()>=Least&&p.getLevel()<=Most;
}
/// <summary>Rooms and the list of those still looking (PartyMatchRoomList, PartyMatchWaitingList).</summary>
internal sealed class PartyRooms
{
    const string ASK="room";
    const int MOST_SEATS=12,TOP_LEVEL=99,LONGEST_TITLE=64;
    const int MADE=1,JOINED=0,REOPENED=2,ENTERS=0,CHANGES=1,LEAVES=2;
    readonly SortedDictionary<int,PartyRoom> rooms=[];
    readonly List<Player> waiting=[];
    int next=1;
    static PartyRooms All=>GameWorld.Current.Service<PartyRooms>();
    static PartyRoom? Room(int id)=>All.rooms.GetValueOrDefault(id);
    internal static PartyRoom? Of(Player p)=>All.rooms.Values.FirstOrDefault(r=>r.Members.Contains(p));
    static bool Tell(Player p,M id,string? name=null){p.sendPacket(name==null?new SystemMessage(id):new SystemMessage(id).addString(name));return true;}

    // Packets
    static byte[] Details(PartyRoom r)=>Wired.Plain(ServerPackets.PARTY_ROOM_INFO,r.Id,r.Seats,r.Least,r.Most,r.Loot,r.Place,r.Title,unchecked((short)59064));
    /// <summary>1 for the owner, 2 for people of the owner's party, 0 for everyone else.</summary>
    static int Tie(PartyRoom r,Player p)=>r.Owner==p?1:r.Owner.Q.Group is {} party&&party==p.Q.Group?2:0;
    static object[] Row(PartyRoom r,Player p)=>[p.ObjectId,p.getName(),p.getClassId(),p.getLevel(),r.Place,Tie(r,p)];
    static byte[] People(PartyRoom r,int mode)=>WorldPackets.Extended(ServerPackets.EX_PARTY_ROOM_MEMBER,[mode,r.Members.Count,..r.Members.SelectMany(m=>(object[])[..Row(r,m),0])]);
    static byte[] Change(PartyRoom r,Player p,int mode)=>WorldPackets.Extended(ServerPackets.EX_MANAGE_PARTY_ROOM_MEMBER,[mode,..Row(r,p)]);
    static byte[] Closed=>WorldPackets.Extended(ServerPackets.EX_CLOSE_PARTY_ROOM);
    static byte[] Board(Player p,int place,bool every)
    {
        var shown=All.rooms.Values.Where(r=>(place<=0||r.Place==place)&&(every||r.Suits(p))).ToArray();
        return Wired.Plain(ServerPackets.LIST_PARTY_WAITING,[shown.Length>0?1:0,shown.Length,..shown.SelectMany(r=>
            (object[])[r.Id,r.Title,r.Place,r.Least,r.Most,r.Seats,r.Owner.getName(),r.Members.Count,..r.Members.SelectMany(m=>new object[]{m.getClassId(),m.getName()})])]);
    }

    // Requests
    /// <summary>Opens the board, or the room the character is already in.</summary>
    internal static bool Open(Player p,int place,int limit)
    {
        if(p.isCursedWeaponEquipped())return false;
        if(Of(p) is {} mine){p.Post(Details(mine));p.Post(People(mine,REOPENED));return true;}
        if(p.Q.Group is {} party&&!party.isLeader(p.Q)){Tell(p,M.THE_LIST_OF_PARTY_ROOMS_CAN_ONLY_BE_VIEWED_BY_A_PERSON_WHO_IS_NOT_PART_OF_A_PARTY);return false;}
        Wait(p);p.Post(Board(p,place,limit!=0));return true;
    }
    static void Wait(Player p){if(!All.waiting.Contains(p))All.waiting.Add(p);}
    internal static bool StopWaiting(Player p){All.waiting.Remove(p);return true;}
    /// <summary>Makes a room, or changes the one the character owns.</summary>
    internal static bool Arrange(Player p,int id,int seats,int least,int most,int loot,string title)
    {
        if(p.isCursedWeaponEquipped()||seats is <1 or >MOST_SEATS||least<1||most>TOP_LEVEL||least>most||loot is <0 or >4||title.Length>LONGEST_TITLE)return false;
        void Set(PartyRoom r){r.Seats=seats;r.Least=least;r.Most=most;r.Loot=loot;r.Title=title;}
        if(id>0)
        {
            if(Room(id) is not {} known||known.Owner!=p||seats<known.Members.Count)return false;
            Set(known);foreach(var m in known.Members){m.Post(Details(known));Tell(m,M.THE_PARTY_ROOM_S_INFORMATION_HAS_BEEN_REVISED);}
            return true;
        }
        if(Of(p)!=null||p.Q.Group is {} group&&!group.isLeader(p.Q))return false;
        var room=new PartyRoom(All.next++,p);Set(room);All.rooms[room.Id]=room;StopWaiting(p);
        if(p.getParty() is {} party)foreach(var m in party.getMembers())if(m!=p&&Of(m)==null&&room.Members.Count<seats){room.Members.Add(m);StopWaiting(m);}
        p.Post(Details(room));p.Post(People(room,MADE));return Tell(p,M.YOU_HAVE_CREATED_A_PARTY_ROOM);
    }
    internal static bool Enter(Player p,int id)=>!p.isCursedWeaponEquipped()&&Room(id) is {} room&&Join(p,room);
    static bool Join(Player p,PartyRoom room)
    {
        if(Of(p)!=null)return false;
        if(!room.Suits(p)||room.Members.Count>=room.Seats){Tell(p,M.YOU_DO_NOT_MEET_THE_REQUIREMENTS_TO_ENTER_THAT_PARTY_ROOM);return false;}
        StopWaiting(p);
        foreach(var m in room.Members){m.Post(Change(room,p,ENTERS));Tell(m,M.C1_HAS_ENTERED_THE_PARTY_ROOM,p.getName());}
        room.Members.Add(p);p.Post(Details(room));p.Post(People(room,JOINED));return true;
    }
    /// <summary>Takes someone out. When the owner goes, the next member takes over.</summary>
    static void Drop(PartyRoom room,Player p)
    {
        if(room.Members.Count==1){Close(room);return;}
        bool owner=room.Owner==p;room.Members.Remove(p);
        foreach(var m in room.Members)
        {
            if(owner){m.Post(Change(room,room.Owner,CHANGES));Tell(m,M.THE_LEADER_OF_THE_PARTY_ROOM_HAS_CHANGED);}
            Tell(m,M.C1_HAS_LEFT_THE_PARTY_ROOM,p.getName());m.Post(Change(room,p,LEAVES));
        }
    }
    static void Close(PartyRoom room)
    {
        All.rooms.Remove(room.Id);
        foreach(var m in room.Members){m.Post(Closed);Tell(m,M.THE_PARTY_ROOM_HAS_BEEN_DISBANDED);}
        room.Members.Clear();
    }
    internal static bool Oust(Player p,int who)
    {
        if(HighFiveWorld.People.Playing(who) is not {} guest||guest==p||Of(guest) is not {} room||room.Owner!=p)return false;
        if(p.Q.Group is {} party&&party==guest.Q.Group){Tell(p,M.YOU_CANNOT_DISMISS_A_PARTY_MEMBER_BY_FORCE);return false;}
        Drop(room,guest);guest.Post(Closed);Wait(guest);guest.Post(Board(guest,0,guest.getLevel()!=0));return Tell(guest,M.YOU_HAVE_BEEN_OUSTED_FROM_THE_PARTY_ROOM);
    }
    internal static bool Dismiss(Player p,int id){if(Room(id) is not {} room||room.Owner!=p)return false;Close(room);return true;}
    internal static bool Withdraw(Player p,int id)
    {
        if(Room(id) is not {} room||!room.Members.Contains(p))return false;
        // People who came as a party leave as one.
        if(room.Owner!=p&&Tie(room,p)==2)return true;
        bool last=room.Members.Count==1;Drop(room,p);
        if(!last){p.Post(Closed);Tell(p,M.YOU_HAVE_EXITED_THE_PARTY_ROOM);}
        return true;
    }
    internal static bool Invite(Player p,string name)
    {
        if(HighFiveWorld.People.Playing(name) is not {} to||to==p){Tell(p,M.THAT_PLAYER_IS_NOT_ONLINE);return false;}
        if(Of(p)==null)return false;
        if(Barter.Busy(p)){Tell(p,M.WAITING_FOR_ANOTHER_REPLY);return false;}
        if(Chat.Refuses(to,p)){Tell(p,M.S1_HAS_PLACED_YOU_ON_HIS_HER_IGNORE_LIST,to.getName());return false;}
        if(Barter.Busy(to)){p.sendPacket(new SystemMessage(M.C1_IS_ON_ANOTHER_TASK_PLEASE_TRY_AGAIN_LATER).addPcName(to));return false;}
        Barter.Put(p,to,ASK);to.Post(WorldPackets.Extended(ServerPackets.EX_ASK_JOIN_PARTY_ROOM,p.getName()));return true;
    }
    internal static bool Answer(Player p,int yes)
    {
        if(Barter.Take(p,ASK,out bool late) is not {} host){Tell(p,M.THAT_PLAYER_IS_NOT_ONLINE);return false;}
        if(yes!=1||late){Tell(host,M.THE_RECIPIENT_OF_YOUR_INVITATION_DID_NOT_ACCEPT_THE_PARTY_MATCHING_INVITATION);return true;}
        return Of(host) is {} room&&Join(p,room);
    }
    /// <summary>Everyone still looking for company, for those who own a room.</summary>
    internal static bool Seekers(Player p,int least,int most,int mode)
    {
        if(mode==0){p.Post(WorldPackets.Extended(ServerPackets.EX_LIST_PARTY_MATCHING_WAITING_ROOM,0,0));return true;}
        var list=All.waiting.Where(w=>w!=p&&w.getLevel()>=least&&w.getLevel()<=most).ToArray();
        p.Post(WorldPackets.Extended(ServerPackets.EX_LIST_PARTY_MATCHING_WAITING_ROOM,[1,list.Length,..list.SelectMany(w=>new object[]{w.getName(),w.getClassId(),w.getLevel()})]));return true;
    }
    /// <summary>A character leaves the world.</summary>
    internal static void Gone(Player p){StopWaiting(p);if(Of(p) is {} room)Drop(room,p);}
    internal static void CloseOf(Player p){if(Of(p) is {} room&&room.Owner==p)Close(room);}
}

/// <summary>Who gets what a party finds, and voting on another way to share it.</summary>
internal sealed class PartyLoot
{
    const int FINDER=0,RANDOM=1,RANDOM_ALL=2,TURN=3,TURN_ALL=4,PATIENCE=15000;
    static readonly int[] names=[487,488,798,799,800];
    sealed class Vote{internal int Type;internal readonly HashSet<Player> Yes=[];internal ScheduledFuture End=null!;}
    readonly Dictionary<HighFiveQuests.Party,Vote> votes=[];
    static PartyLoot All=>GameWorld.Current.Service<PartyLoot>();
    static byte[] Result(int done,int type)=>WorldPackets.Extended(ServerPackets.EX_SET_PARTY_LOOTING,done,type);
    internal static bool Ask(Player p,int type)
    {
        if(type is <FINDER or >TURN_ALL)return false;
        if(p.getParty() is not {} party){p.Post(Result(0,type));return true;}
        if(!party.isLeader(p)||party.Inner.Distribution==type){p.Post(Result(0,party.Inner.Distribution));return true;}
        if(All.votes.ContainsKey(party.Inner))return false;
        var inner=party.Inner;All.votes[inner]=new(){Type=type,End=ThreadPool.schedule(()=>Settle(inner,false),PATIENCE)};
        foreach(var m in party.getMembers())if(m!=p)m.Post(WorldPackets.Extended(ServerPackets.EX_ASK_MODIFY_PARTY_LOOTING,p.getName(),type));
        p.sendPacket(new SystemMessage(M.REQUESTING_APPROVAL_FOR_CHANGING_PARTY_LOOT_TO_S1).addSystemString(names[type]));return true;
    }
    internal static bool Answer(Player p,int yes)
    {
        if(p.getParty() is not {} party||party.isLeader(p)||All.votes.GetValueOrDefault(party.Inner) is not {} vote||vote.Yes.Contains(p))return false;
        if(yes!=1)Settle(party.Inner,false);
        else {vote.Yes.Add(p);if(vote.Yes.Count>=party.getMemberCount()-1)Settle(party.Inner,true);}
        return true;
    }
    static void Settle(HighFiveQuests.Party party,bool agreed)
    {
        if(!All.votes.Remove(party,out var vote))return;
        vote.End.cancel(false);
        if(agreed)party.Distribution=vote.Type;
        var said=(agreed?new SystemMessage(M.PARTY_LOOT_WAS_CHANGED_TO_S1).addSystemString(names[vote.Type]):new SystemMessage(M.PARTY_LOOT_CHANGE_WAS_CANCELLED)).Encode();
        foreach(var m in party.Members){m.Post(Result(agreed?1:0,party.Distribution));m.Post(said);}
    }
    /// <summary>Someone leaves a party: open votes no longer match its members, and duels fought side by side end.</summary>
    internal static void Left(HighFiveQuests.Party party,HighFiveQuests.Player who)
    {
        if(GameWorld.Current==null)return;
        Settle(party,false);
        if(GameWorld.Current.Of(who) is {} p)Duels.Left(p);
    }
    static bool Able(Player m,int item,WorldObject at)=>!m.isDead()&&(ItemStack.Stackable(item)&&m.P.Bag.ContainsKey(item)||m.getInventory().validateCapacity(1))&&LocationUtil.checkIfInRange(PlayerConfig.ALT_PARTY_RANGE,at,m,true);
    static Player Taker(Party party,Player finder,int item,WorldObject at)
    {
        var members=party.getMembers();
        switch(party.Inner.Distribution)
        {
            case RANDOM or RANDOM_ALL:
                var able=members.Where(m=>Able(m,item,at)).ToArray();
                return able.Length>0?able[Rnd.get(able.Length)]:finder;
            case TURN or TURN_ALL:
                for(int i=0;i<members.Count;i++)
                {
                    party.Inner.Turn=(party.Inner.Turn+1)%members.Count;
                    if(Able(members[party.Inner.Turn],item,at))return members[party.Inner.Turn];
                }
                return finder;
            default:return finder;
        }
    }
    /// <summary>Shares money equally among everyone near and gives other things to whoever is next. False for someone without a party.</summary>
    internal static bool Share(Player finder,int item,long count,ItemStack? stack,WorldObject at)
    {
        if(finder.getParty() is not {} party)return false;
        if(item==57)
        {
            var near=party.getMembers().Where(m=>LocationUtil.checkIfInRange(PlayerConfig.ALT_PARTY_RANGE,at,m,true)).ToArray();
            if(near.Length==0)near=[finder];
            int lucky=Rnd.get(near.Length);
            for(int i=0;i<near.Length;i++)
            {
                long part=count/near.Length+((i-lucky+near.Length)%near.Length<count%near.Length?1:0);
                if(part<=0)continue;
                near[i].addAdena(ItemProcessType.LOOT,part,finder,true);near[i].sendPacket(new SystemMessage(M.YOU_HAVE_EARNED_S1_ADENA).addLong(part));
            }
            return true;
        }
        var to=Taker(party,finder,item,at);
        if(stack!=null){to.P.Bag.Put(stack);to.Changed();to.sendPacket(new SystemMessage(M.YOU_HAVE_OBTAINED_S1).addItemName(item));}
        else to.addItem(ItemProcessType.LOOT,item,count,at,true);
        var said=count>1?new SystemMessage(M.C1_HAS_OBTAINED_S3_S2).addString(to.getName()).addItemName(item).addLong(count)
            :stack?.Enchant>0?new SystemMessage(M.C1_HAS_OBTAINED_S2_S3).addString(to.getName()).addInt(stack.Enchant).addItemName(item)
            :new SystemMessage(M.C1_HAS_OBTAINED_S2).addString(to.getName()).addItemName(item);
        foreach(var m in party.getMembers())if(m!=to)m.sendPacket(said);
        return true;
    }
}
