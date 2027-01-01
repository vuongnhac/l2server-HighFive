using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>What the clan window asks for: members, ranks, crests, titles, wars and alliances.</summary>
internal static class Pledges
{
    const int WAR_LEVEL=3,MOST_WARS=30,CREST=256,CREST_LARGE=2176,CREST_ALLY=192,TITLE=16,LOWEST_RANK=9,NEAR=30000;
    static long Seconds=>GameWorld.Millis/1000;
    static long After(int days)=>Seconds+days*86400L;
    static ClanRegistry Clans(Player p)=>p.Q.Clans!;
    static bool No(Player p,M id){p.sendPacket(id);return false;}
    static bool Yes(Player p,M id){p.sendPacket(id);return true;}
    static ClanRegistry.Member[] Members(Player p,Clan c)=>Clans(p).Members(c);
    static ClanRegistry.Member? Member(Player p,string name)=>p.getClan() is {} c?Members(p,c).FirstOrDefault(m=>m.Name.Equals(name,StringComparison.OrdinalIgnoreCase)):null;
    static void Tell(Clan c,SystemMessage sm){foreach(var m in Online(c))m.sendPacket(sm);}
    static IEnumerable<Player> Online(Clan c)=>GameWorld.Current.Everyone.Where(o=>o.getClan()==c);
    /// <summary>Shows a clan's new state to its members and their looks to everyone around.</summary>
    static void Refresh(Clan c){c.broadcastClanStatus();foreach(var m in Online(c)){m.Changed();GameWorld.Current.Reshow(m);}}

    /// <returns>Null when the request belongs to someone else, false when it was refused.</returns>
    internal static bool? Handle(Player p,ClientPackets op,BinaryReader r)
    {
        switch(op)
        {
            case ClientPackets.REQUEST_PLEDGE_INFO:
                if(Clans(p).Get(r.ReadInt32()) is not {} asked)return false;
                p.Post(Packet((int)ServerPackets.PLEDGE_INFO,asked.Id,asked.Name,asked.AllianceName??""));return true;
            case ClientPackets.REQUEST_PLEDGE_MEMBER_LIST:
                if(p.getClan() is not {} own)return false;
                foreach(var packet in Clans(p).Roll(own))p.Post(packet);return true;
            case ClientPackets.REQUEST_PLEDGE_CREST:return Crest(p,ServerPackets.PLEDGE_CREST,r.ReadInt32());
            case ClientPackets.REQUEST_ALLY_CREST:return Crest(p,ServerPackets.ALLIANCE_CREST,r.ReadInt32());
            case ClientPackets.REQUEST_SET_PLEDGE_CREST:return SetCrest(p,r,false);
            case ClientPackets.REQUEST_GIVE_NICK_NAME:return Title(p,r.Text(64),r.Text(128));
            case ClientPackets.REQUEST_OUST_PLEDGE_MEMBER:return Oust(p,r.Text(64));
            case ClientPackets.REQUEST_START_PLEDGE_WAR:return Declare(p,r.Text(64));
            case ClientPackets.REQUEST_STOP_PLEDGE_WAR:return Stop(p,r.Text(64));
            case ClientPackets.REQUEST_SURRENDER_PLEDGE_WAR:return Yield(p,r.Text(64));
            case ClientPackets.REQUEST_PLEDGE_POWER:return Power(p,r.ReadInt32(),r.ReadInt32(),r);
            case ClientPackets.REQUEST_JOIN_ALLY:return Invite(p,r.ReadInt32());
            case ClientPackets.REQUEST_ANSWER_JOIN_ALLY:return Answer(p,r.ReadInt32());
            case ClientPackets.ALLY_LEAVE:return Withdraw(p);
            case ClientPackets.ALLY_DISMISS:return Dismiss(p,r.Text(64));
            case ClientPackets.REQUEST_DISMISS_ALLY:return Dissolve(p);
            case ClientPackets.REQUEST_SET_ALLY_CREST:return SetAllyCrest(p,r);
            case ClientPackets.REQUEST_ALLY_INFO:return AllyInfo(p);
            case ClientPackets.REQUEST_SIEGE_INFO:return true;
            case ClientPackets.REQUEST_SIEGE_ATTACKER_LIST:return Besiegers(p,r.ReadInt32());
            case ClientPackets.REQUEST_SIEGE_DEFENDER_LIST:return Defenders(p,r.ReadInt32());
            case ClientPackets.REQUEST_JOIN_SIEGE:return Enlist(p,r.ReadInt32(),r.ReadInt32()==1,r.ReadInt32()==1);
            case ClientPackets.REQUEST_CONFIRM_SIEGE_WAITING_LIST:return Approve(p,r.ReadInt32(),r.ReadInt32(),r.ReadInt32()==1);
            default:return null;
        }
    }
    internal static bool? Extended(Player p,ExClientPackets op,BinaryReader r)
    {
        switch(op)
        {
            case ExClientPackets.REQUEST_EX_PLEDGE_CREST_LARGE:
                int large=r.ReadInt32();var art=Clans(p).CrestData(large)??[];
                p.Post(WorldPackets.Extended(ServerPackets.EX_PLEDGE_EMBLEM,0,large,art.Length,art));return true;
            case ExClientPackets.REQUEST_EX_SET_PLEDGE_CREST_LARGE:return SetCrest(p,r,true);
            case ExClientPackets.REQUEST_PLEDGE_POWER_GRADE_LIST:
                if(p.getClan() is not {} c)return false;
                p.Post(WorldPackets.Extended(ServerPackets.PLEDGE_POWER_GRADE_LIST,[LOWEST_RANK,..Enumerable.Range(1,LOWEST_RANK).SelectMany(i=>new object[]{i,0})]));return true;
            case ExClientPackets.REQUEST_PLEDGE_MEMBER_POWER_INFO:
                r.ReadInt32();if(Member(p,r.Text(64)) is not {} m)return false;
                PowerOf(p,m);return true;
            case ExClientPackets.REQUEST_PLEDGE_MEMBER_INFO:
                r.ReadInt32();if(Member(p,r.Text(64)) is not {} one)return false;
                var clan=p.getClan()!;int unit=one.Unit;int friend=one.P.Sponsor!=0?one.P.Sponsor:one.P.Apprentice;
                p.Post(WorldPackets.Extended(ServerPackets.PLEDGE_RECEIVE_MEMBER_INFO,unit,one.Name,one.P.Title,clan.RankOf(one.Id,one.P),unit!=0&&clan.Units.TryGetValue(unit,out var group)?group.Name:clan.Name,
                    Members(p,clan).FirstOrDefault(x=>x.Id==friend)?.Name??""));return true;
            case ExClientPackets.REQUEST_PLEDGE_SET_MEMBER_POWER_GRADE:return Rank(p,r.Text(64),r.ReadInt32());
            case ExClientPackets.REQUEST_PLEDGE_REORGANIZE_MEMBER:
                return r.ReadInt32()==0?false:Exchange(p,r.Text(64),r.ReadInt32(),r.Text(64));
            case ExClientPackets.REQUEST_PLEDGE_WAR_LIST:
                r.ReadInt32();int tab=r.ReadInt32();if(p.getClan() is not {} mine)return false;
                var foes=tab==0?Clans(p).All.Where(x=>mine.Wars.Contains(x.Id)).ToArray():Clans(p).All.Where(x=>x.Wars.Contains(mine.Id)).ToArray();
                p.Post(WorldPackets.Extended(ServerPackets.PLEDGE_RECEIVE_WAR_LIST,[tab,0,foes.Length,..foes.SelectMany(x=>new object[]{x.Name,tab,tab})]));return true;
            case ExClientPackets.REQUEST_EX_MPCC_SHOW_PARTY_MEMBERS_INFO:
                if(People.Playing(r.ReadInt32())?.Q.Group is not {Channel:{} channel} team||p.Q.Group?.Channel!=channel)return false;
                p.Post(WorldPackets.Extended(ServerPackets.EX_MPCC_SHOW_PARTY_MEMBER_INFO,[team.Members.Count,..team.Members.SelectMany(x=>new object[]{x.Name,x.getObjectId(),x.getClassId()})]));return true;
            default:return null;
        }
    }

    // Crests
    static bool Crest(Player p,ServerPackets op,int id){var art=Clans(p).CrestData(id)??[];p.Post(Packet((int)op,id,art.Length,art));return true;}
    static byte[]? Picture(BinaryReader r,int most)
    {
        int size=r.ReadInt32();
        return size<0||size>most||size>r.BaseStream.Length-r.BaseStream.Position?null:r.ReadBytes(size);
    }
    static bool SetCrest(Player p,BinaryReader r,bool large)
    {
        var art=Picture(r,large?CREST_LARGE:CREST);
        if(art==null)return No(p,large?M.THE_SIZE_OF_THE_UPLOADED_CREST_OR_INSIGNIA_DOES_NOT_MEET_THE_STANDARD_REQUIREMENTS:M.THE_SIZE_OF_THE_IMAGE_FILE_IS_INAPPROPRIATE_PLEASE_ADJUST_TO_16X12_PIXELS);
        if(p.getClan() is not {} c)return false;
        if(c.DissolveAt>GameWorld.Millis)return No(p,M.AS_YOU_ARE_CURRENTLY_SCHEDULE_FOR_CLAN_DISSOLUTION_YOU_CANNOT_REGISTER_OR_DELETE_A_CLAN_CREST);
        if(!p.hasAccess(ClanAccess.CHANGE_CREST))return No(p,M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);
        int old=large?c.CrestLargeId:c.CrestId;
        if(art.Length==0&&old==0)return true;
        if(art.Length>0&&c.Level<3)return No(p,M.A_CLAN_CREST_CAN_ONLY_BE_REGISTERED_WHEN_THE_CLAN_S_SKILL_LEVEL_IS_3_OR_ABOVE);
        c.Crests.Remove(old);int id=art.Length==0?0:Clans(p).StoreCrest(c,art);
        if(large)c.CrestLargeId=id;else c.CrestId=id;
        Refresh(c);p.store();
        return Yes(p,id==0?M.THE_CLAN_S_CREST_HAS_BEEN_DELETED:large?M.THE_CLAN_CREST_WAS_SUCCESSFULLY_REGISTERED_REMEMBER_ONLY_A_CLAN_THAT_OWNS_A_CLAN_HALL_OR_CASTLE_CAN_DISPLAY_A_CREST:M.THE_CREST_WAS_SUCCESSFULLY_REGISTERED);
    }
    static bool SetAllyCrest(Player p,BinaryReader r)
    {
        if(Picture(r,CREST_ALLY) is not {} art)return No(p,M.PLEASE_ADJUST_THE_IMAGE_SIZE_TO_8X12);
        if(!Heads(p,out var c))return false;
        if(art.Length==0&&c.AllyCrestId==0)return true;
        c.Crests.Remove(c.AllyCrestId);int id=art.Length==0?0:Clans(p).StoreCrest(c,art);
        foreach(var ally in Allies(p,c.Id)){ally.AllyCrestId=id;Refresh(ally);}
        p.store();return id==0||Yes(p,M.THE_CREST_WAS_SUCCESSFULLY_REGISTERED);
    }

    // Members
    static bool Title(Player p,string name,string title)
    {
        if(title.Length>TITLE)return No(p,M.YOUR_TITLE_CANNOT_EXCEED_16_CHARACTERS_IN_LENGTH_PLEASE_TRY_AGAIN);
        var who=p;
        if(!p.isNoble()||!name.Equals(p.getName(),StringComparison.OrdinalIgnoreCase))
        {
            if(p.getClan() is not {} c||!p.hasAccess(ClanAccess.ASSIGN_TITLE))return No(p,M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);
            if(c.Level<3)return No(p,M.A_PLAYER_CAN_ONLY_BE_GRANTED_A_TITLE_IF_THE_CLAN_IS_LEVEL_3_OR_ABOVE);
            if(Member(p,name) is not {} m)return No(p,M.THE_TARGET_MUST_BE_A_CLAN_MEMBER);
            if(People.Playing(m.Id) is not {} there)return No(p,M.THAT_PLAYER_IS_NOT_ONLINE);
            who=there;
        }
        who.P.Title=title;who.Changed();who.sendPacket(M.YOUR_TITLE_HAS_BEEN_CHANGED);
        who.broadcastPacket(new RawPacket(Packet((int)ServerPackets.NICK_NAME_CHANGED,who.ObjectId,title)));return true;
    }
    static bool Oust(Player p,string name)
    {
        if(p.getClan() is not {} c)return No(p,M.YOU_ARE_NOT_A_CLAN_MEMBER_AND_CANNOT_PERFORM_THIS_ACTION);
        if(!p.hasAccess(ClanAccess.REMOVE_MEMBER))return No(p,M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);
        if(name.Equals(p.getName(),StringComparison.OrdinalIgnoreCase))return No(p,M.YOU_CANNOT_DISMISS_YOURSELF);
        // The leader never appears in the list of those who can be sent away.
        if(Member(p,name) is not {} m||m.Id==c.Founder)return false;
        var there=People.Playing(m.Id);
        if(there?.isInCombat()==true)return No(p,M.A_CLAN_MEMBER_MAY_NOT_BE_DISMISSED_DURING_COMBAT);
        Clans(p).Remove(c,m.Id,After(PlayerConfig.ALT_CLAN_JOIN_DAYS));c.NoMembersUntil=After(PlayerConfig.ALT_CLAN_JOIN_DAYS);
        Tell(c,new SystemMessage(M.CLAN_MEMBER_S1_HAS_BEEN_EXPELLED).addString(m.Name));
        foreach(var o in Online(c))o.Post(Packet((int)ServerPackets.PLEDGE_SHOW_MEMBER_LIST_DELETE,m.Name));
        p.sendPacket(M.YOU_HAVE_SUCCEEDED_IN_EXPELLING_THE_CLAN_MEMBER);p.sendPacket(M.AFTER_A_CLAN_MEMBER_IS_DISMISSED_FROM_A_CLAN_THE_CLAN_MUST_WAIT_AT_LEAST_A_DAY_BEFORE_ACCEPTING_A_NEW_MEMBER);
        if(there!=null)
        {
            there.sendPacket(M.YOU_HAVE_RECENTLY_BEEN_DISMISSED_FROM_A_CLAN_YOU_ARE_NOT_ALLOWED_TO_JOIN_ANOTHER_CLAN_FOR_24_HOURS);
            there.Changed();GameWorld.Current.Reshow(there);
        }
        p.store();return true;
    }
    static bool Exchange(Player p,string name,int unit,string other)
    {
        if(p.getClan() is not {} c||!p.hasAccess(ClanAccess.MODIFY_RANKS)||Member(p,name) is not {} a||Member(p,other) is not {} b||a.Id==c.Founder||b.Id==c.Founder)return false;
        // Both change places, so the asked unit has to be the one the other member is in.
        if(a.Unit==unit||b.Unit!=unit||a.Unit==-1||unit==-1)return false;
        (a.P.ClanUnitId,b.P.ClanUnitId)=(b.P.ClanUnitId,a.P.ClanUnitId);
        c.broadcastClanStatus();foreach(var o in Online(c))foreach(var packet in Clans(p).Roll(c))o.Post(packet);return true;
    }

    // Ranks
    static void PowerOf(Player p,ClanRegistry.Member m){var c=p.getClan()!;int rank=c.RankOf(m.Id,m.P);p.Post(WorldPackets.Extended(ServerPackets.PLEDGE_RECEIVE_POWER_INFO,rank,m.Name,c.Powers.GetValueOrDefault(rank)));}
    static bool Rank(Player p,string name,int rank)
    {
        if(p.getClan() is not {} c||rank is <1 or >LOWEST_RANK||!p.hasAccess(ClanAccess.MODIFY_RANKS)||Member(p,name) is not {} m||m.Id==c.Founder)return false;
        if(m.P.AcademyMember){p.sendMessage("You cannot change academy member grade");return false;}
        m.P.ClanRank=rank;c.broadcastClanStatus();PowerOf(p,m);return true;
    }
    static bool Power(Player p,int rank,int action,BinaryReader r)
    {
        if(p.getClan() is not {} c||rank is <1 or >LOWEST_RANK)return false;
        if(action==1){p.Post(Packet((int)ServerPackets.MANAGE_PLEDGE_POWER,0,0,c.Powers.GetValueOrDefault(rank)));return true;}
        if(action!=2||!p.isClanLeader())return false;
        int powers=r.ReadInt32();
        if(rank==LOWEST_RANK)powers&=new[]{ClanAccess.ACCESS_WAREHOUSE,ClanAccess.HALL_OPEN_DOOR,ClanAccess.HALL_FUNCTIONS,ClanAccess.CASTLE_OPEN_DOOR,ClanAccess.CASTLE_FUNCTIONS}.Sum(a=>1<<(int)a);
        c.Powers[rank]=powers;c.broadcastClanStatus();p.store();return true;
    }

    // Wars
    static bool Declare(Player p,string name)
    {
        if(p.getClan() is not {} c)return false;
        const M weak=M.A_CLAN_WAR_CAN_ONLY_BE_DECLARED_IF_THE_CLAN_IS_LEVEL_3_OR_ABOVE_AND_THE_NUMBER_OF_CLAN_MEMBERS_IS_FIFTEEN_OR_GREATER;
        bool Strong(Clan x)=>x.Level>=WAR_LEVEL&&Clans(p).CountMembers(x.Id)>=PlayerConfig.ALT_CLAN_MEMBERS_FOR_WAR;
        if(!Strong(c))return No(p,weak);
        if(!p.hasAccess(ClanAccess.WAR_DECLARATION))return No(p,M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);
        if(Clans(p).Named(name) is not {} foe)return No(p,M.A_CLAN_WAR_CANNOT_BE_DECLARED_AGAINST_A_CLAN_THAT_DOES_NOT_EXIST);
        if(foe==c||foe.DissolveAt>GameWorld.Millis||c.DissolveAt>GameWorld.Millis)return No(p,M.THE_TARGET_FOR_DECLARATION_IS_WRONG);
        if(c.AllyId!=0&&c.AllyId==foe.AllyId)return No(p,M.A_DECLARATION_OF_CLAN_WAR_AGAINST_AN_ALLIED_CLAN_CAN_T_BE_MADE);
        if(!foe.Wars.Contains(c.Id)&&!Strong(foe))return No(p,weak);
        if(c.Wars.Contains(foe.Id)){p.sendPacket(new SystemMessage(M.YOU_HAVE_ALREADY_BEEN_AT_WAR_WITH_THE_S1_CLAN_5_DAYS_MUST_PASS_BEFORE_YOU_CAN_DECLARE_WAR_AGAIN).addString(foe.Name));return false;}
        if(c.Wars.Count>=MOST_WARS)return No(p,M.A_DECLARATION_OF_WAR_AGAINST_MORE_THAN_30_CLANS_CAN_T_BE_MADE_AT_THE_SAME_TIME);
        c.Wars.Add(foe.Id);
        Tell(c,new SystemMessage(M.A_CLAN_WAR_HAS_BEEN_DECLARED_AGAINST_THE_CLAN_S1_IF_YOU_ARE_KILLED_DURING_THE_CLAN_WAR_BY_MEMBERS_OF_THE_OPPOSING_CLAN_YOU_WILL_ONLY_LOSE_A_QUARTER_OF_THE_NORMAL_EXPERIENCE_FROM_DEATH).addString(foe.Name));
        Tell(foe,new SystemMessage(M.S1_HAS_DECLARED_A_CLAN_WAR).addString(c.Name));
        Refresh(c);Refresh(foe);p.store();return true;
    }
    static bool Stop(Player p,string name)
    {
        if(p.getClan() is not {} c)return false;
        if(Clans(p).Named(name) is not {} foe){p.sendMessage("No such clan.");return false;}
        if(!c.Wars.Contains(foe.Id)){p.sendMessage("You aren't at war with this clan.");return false;}
        if(!p.hasAccess(ClanAccess.WAR_DECLARATION))return No(p,M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);
        if(Online(c).Any(m=>m.isInCombat()))return No(p,M.A_CEASE_FIRE_DURING_A_CLAN_WAR_CAN_NOT_BE_CALLED_WHILE_MEMBERS_OF_YOUR_CLAN_ARE_ENGAGED_IN_BATTLE);
        End(c,foe);p.store();return true;
    }
    static void End(Clan c,Clan foe)
    {
        // Only this declaration ends; one made by the other clan goes on.
        c.Wars.Remove(foe.Id);
        Tell(c,new SystemMessage(M.THE_WAR_AGAINST_S1_CLAN_HAS_BEEN_STOPPED).addString(foe.Name));Tell(foe,new SystemMessage(M.THE_CLAN_S1_HAS_DECIDED_TO_STOP_THE_WAR).addString(c.Name));
        Refresh(c);Refresh(foe);
    }
    /// <summary>Gives a war up. The right to declare wars is needed for it too; the original server lets any member do it.</summary>
    static bool Yield(Player p,string name)
    {
        if(p.getClan() is not {} c)return false;
        if(Clans(p).Named(name) is not {} foe){p.sendMessage("No such clan.");return false;}
        if(!c.Wars.Contains(foe.Id)){p.sendMessage("You aren't at war with this clan.");return false;}
        if(!p.hasAccess(ClanAccess.WAR_DECLARATION))return No(p,M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);
        p.sendPacket(new SystemMessage(M.YOU_HAVE_SURRENDERED_TO_THE_S1_CLAN).addString(foe.Name));
        End(c,foe);p.store();return true;
    }

    // Alliances
    static Clan[] Allies(Player p,int ally)=>Clans(p).All.Where(c=>c.AllyId==ally&&ally!=0).ToArray();
    static bool Heads(Player p,out Clan c){c=p.getClan()!;return c!=null&&c.AllyId!=0&&c.AllyId==c.Id&&p.isClanLeader()||No(p,M.THIS_FEATURE_IS_ONLY_AVAILABLE_TO_ALLIANCE_LEADERS);}
    static bool Fighting(Player p,Clan c)=>CastleManager.getInstance().getCastles().Any(x=>x.getSiege().isInProgress()&&(x.getSiege().checkIsAttacker(c)||x.getSiege().checkIsDefender(c)));
    static bool Fits(Player p,Player target)
    {
        if(!Heads(p,out var c))return false;
        if(c.AllianceCooldown>Seconds&&c.AllianceBan==AllyBan.Dismissed_Someone)return No(p,M.YOU_MAY_NOT_ACCEPT_ANY_CLAN_WITHIN_A_DAY_AFTER_EXPELLING_ANOTHER_CLAN);
        if(target==p)return No(p,M.YOU_CANNOT_ASK_YOURSELF_TO_APPLY_TO_A_CLAN);
        if(target.getClan() is not {} other)return No(p,M.THE_TARGET_MUST_BE_A_CLAN_MEMBER);
        if(!target.isClanLeader()){p.sendPacket(new SystemMessage(M.S1_IS_NOT_A_CLAN_LEADER).addString(target.getName()));return false;}
        if(other.AllyId!=0){p.sendPacket(new SystemMessage(M.S1_CLAN_IS_ALREADY_A_MEMBER_OF_S2_ALLIANCE).addString(other.Name).addString(other.AllianceName??""));return false;}
        if(other.AllianceCooldown>Seconds&&other.AllianceBan==AllyBan.Left){p.sendPacket(new SystemMessage(M.S1_CLAN_CANNOT_JOIN_THE_ALLIANCE_BECAUSE_ONE_DAY_HAS_NOT_YET_PASSED_SINCE_THEY_LEFT_ANOTHER_ALLIANCE).addString(other.Name));return false;}
        if(other.AllianceCooldown>Seconds&&other.AllianceBan==AllyBan.Was_Dismissed)return No(p,M.A_CLAN_THAT_HAS_WITHDRAWN_OR_BEEN_EXPELLED_CANNOT_ENTER_INTO_AN_ALLIANCE_WITHIN_ONE_DAY_OF_WITHDRAWAL_OR_EXPULSION);
        if(p.isInsideZone(ZoneId.SIEGE)&&target.isInsideZone(ZoneId.SIEGE))return No(p,M.THE_OPPOSING_CLAN_IS_PARTICIPATING_IN_A_SIEGE_BATTLE);
        if(c.Wars.Contains(other.Id)||other.Wars.Contains(c.Id))return No(p,M.YOU_MAY_NOT_ALLY_WITH_A_CLAN_YOU_ARE_CURRENTLY_AT_WAR_WITH_THAT_WOULD_BE_DIABOLICAL_AND_TREACHEROUS);
        return Allies(p,c.Id).Length<PlayerConfig.ALT_MAX_NUM_OF_CLANS_IN_ALLY||No(p,M.YOU_HAVE_EXCEEDED_THE_LIMIT);
    }
    static bool Invite(Player p,int id)
    {
        if(People.Playing(id) is not {} target)return No(p,M.YOU_HAVE_INVITED_THE_WRONG_TARGET);
        if(p.getClan()==null)return No(p,M.YOU_ARE_NOT_A_CLAN_MEMBER_AND_CANNOT_PERFORM_THIS_ACTION);
        if(!Fits(p,target))return false;
        if(Barter.Busy(target)){p.sendPacket(new SystemMessage(M.C1_IS_ON_ANOTHER_TASK_PLEASE_TRY_AGAIN_LATER).addString(target.getName()));return false;}
        Barter.Put(p,target,"ally");string name=p.getClan()!.AllianceName??"";
        target.sendPacket(new SystemMessage(M.S1_LEADER_S2_HAS_REQUESTED_AN_ALLIANCE).addString(name).addString(p.getName()));
        target.Post(Packet((int)ServerPackets.ASK_JOIN_ALLIANCE,p.ObjectId,name));return true;
    }
    static bool Answer(Player p,int yes)
    {
        if(Barter.Take(p,"ally",out bool late) is not {} from||late)return false;
        if(yes==0){p.sendPacket(M.NO_RESPONSE_YOUR_ENTRANCE_TO_THE_ALLIANCE_HAS_BEEN_CANCELLED);from.sendPacket(M.NO_RESPONSE_INVITATION_TO_JOIN_AN_ALLIANCE_HAS_BEEN_CANCELLED);return true;}
        if(!Fits(from,p))return false;
        var host=from.getClan()!;var c=p.getClan()!;
        c.AllyId=host.AllyId;c.AllianceName=host.AllianceName;c.AllyCrestId=host.AllyCrestId;c.AllianceCooldown=0;c.AllianceBan=AllyBan.None;
        from.sendPacket(M.THAT_PERSON_HAS_BEEN_SUCCESSFULLY_ADDED_TO_YOUR_FRIEND_LIST);p.sendPacket(M.YOU_HAVE_ACCEPTED_THE_ALLIANCE);
        Refresh(c);p.store();return true;
    }
    static void Part(Clan c,AllyBan why){c.AllyId=0;c.AllianceName=null;c.AllyCrestId=0;c.AllianceCooldown=why==AllyBan.None?0:After(why==AllyBan.Was_Dismissed?PlayerConfig.ALT_ALLY_JOIN_DAYS_WHEN_DISMISSED:why==AllyBan.Dissolved?PlayerConfig.ALT_CREATE_ALLY_DAYS_WHEN_DISSOLVED:PlayerConfig.ALT_ALLY_JOIN_DAYS_WHEN_LEAVED);c.AllianceBan=why;Refresh(c);}
    static bool Withdraw(Player p)
    {
        if(p.getClan() is not {} c)return No(p,M.YOU_ARE_NOT_A_CLAN_MEMBER_AND_CANNOT_PERFORM_THIS_ACTION);
        if(!p.isClanLeader())return No(p,M.ONLY_THE_CLAN_LEADER_MAY_APPLY_FOR_WITHDRAWAL_FROM_THE_ALLIANCE);
        if(c.AllyId==0)return No(p,M.YOU_ARE_NOT_CURRENTLY_ALLIED_WITH_ANY_CLANS);
        if(c.AllyId==c.Id)return No(p,M.ALLIANCE_LEADERS_CANNOT_WITHDRAW);
        Part(c,AllyBan.Left);p.store();return Yes(p,M.YOU_HAVE_WITHDRAWN_FROM_THE_ALLIANCE);
    }
    static bool Dismiss(Player p,string name)
    {
        if(p.getClan() is not {} c)return No(p,M.YOU_ARE_NOT_A_CLAN_MEMBER_AND_CANNOT_PERFORM_THIS_ACTION);
        if(c.AllyId==0)return No(p,M.YOU_ARE_NOT_CURRENTLY_ALLIED_WITH_ANY_CLANS);
        if(!Heads(p,out _))return false;
        if(Clans(p).Named(name) is not {} other)return No(p,M.THAT_CLAN_DOES_NOT_EXIST);
        if(other==c)return No(p,M.ALLIANCE_LEADERS_CANNOT_WITHDRAW);
        if(other.AllyId!=c.AllyId)return No(p,M.DIFFERENT_ALLIANCE);
        if(Fighting(p,other))return No(p,M.YOU_CANNOT_BANISH_A_CLAN_FROM_AN_ALLIANCE_WHILE_THE_CLAN_IS_PARTICIPATING_IN_A_SIEGE);
        c.AllianceCooldown=After(PlayerConfig.ALT_ACCEPT_CLAN_DAYS_WHEN_DISMISSED);c.AllianceBan=AllyBan.Dismissed_Someone;Part(other,AllyBan.Was_Dismissed);p.store();
        return Yes(p,M.YOU_HAVE_SUCCEEDED_IN_EXPELLING_THE_CLAN);
    }
    static bool Dissolve(Player p)
    {
        if(!Heads(p,out var c))return false;
        var allies=Allies(p,c.Id);
        if(p.isInsideZone(ZoneId.SIEGE)||allies.Any(a=>Fighting(p,a)))return No(p,M.YOU_CANNOT_DISSOLVE_AN_ALLIANCE_WHILE_AN_AFFILIATED_CLAN_IS_PARTICIPATING_IN_A_SIEGE_BATTLE);
        foreach(var a in allies)Tell(a,new SystemMessage(M.THE_ALLIANCE_HAS_BEEN_DISSOLVED));
        c.Crests.Remove(c.AllyCrestId);foreach(var a in allies)Part(a,a==c?AllyBan.Dissolved:AllyBan.None);
        p.store();return true;
    }
    static bool AllyInfo(Player p)
    {
        if(p.getClan() is not {AllyId:>0} mine||Clans(p).Get(mine.AllyId) is not {} head)return No(p,M.YOU_ARE_NOT_CURRENTLY_ALLIED_WITH_ANY_CLANS);
        var rows=Allies(p,head.Id).Select(c=>(Clan:c,All:Clans(p).CountMembers(c.Id),Here:Online(c).Count())).ToArray();int total=rows.Sum(x=>x.All),here=rows.Sum(x=>x.Here);
        p.Post(Packet((int)ServerPackets.ALLIANCE_INFO,[head.AllianceName??"",total,here,head.Name,head.getLeaderName(),rows.Length,..rows.SelectMany(x=>new object[]{x.Clan.Name,0,x.Clan.Level,x.Clan.getLeaderName(),x.All,x.Here})]));
        p.sendPacket(M.ALLIANCE_INFORMATION);p.sendPacket(new SystemMessage(M.ALLIANCE_NAME_S1).addString(head.AllianceName??""));
        p.sendPacket(new SystemMessage(M.ALLIANCE_LEADER_S2_OF_S1).addString(head.Name).addString(head.getLeaderName()));p.sendPacket(new SystemMessage(M.CONNECTION_S1_TOTAL_S2).addInt(here).addInt(total));
        p.sendPacket(new SystemMessage(M.AFFILIATED_CLANS_TOTAL_S1_CLAN_S).addInt(rows.Length));
        foreach(var x in rows)
        {
            p.sendPacket(M.CLAN_INFORMATION);p.sendPacket(new SystemMessage(M.CLAN_NAME_S1).addString(x.Clan.Name));p.sendPacket(new SystemMessage(M.CLAN_LEADER_S1).addString(x.Clan.getLeaderName()));
            p.sendPacket(new SystemMessage(M.CLAN_LEVEL_S1).addInt(x.Clan.Level));p.sendPacket(new SystemMessage(M.CONNECTION_S1_TOTAL_S2).addInt(x.Here).addInt(x.All));
        }
        return Yes(p,M.EMPTY_5);
    }

    // Castle sieges
    const int SIEGE_LEVEL=5,DEADLINE=86400,MOST_SIDES=500;
    static object[] Row(Clan c,params object[] side)=>[c.Id,c.Name,c.getLeaderName(),c.CrestId,0,..side,c.AllyId,c.AllianceName??"","",c.AllyCrestId];
    static bool Besiegers(Player p,int castle)
    {
        if((Clans(p).getCastleById(castle)??(HallWar.Of(castle)!=null?Clans(p).Hall(castle):null))?.getSiege() is not {} siege)return false;
        var rows=siege.Attackers.Select(Clans(p).Get).OfType<Clan>().ToArray();
        p.Post(Packet((int)ServerPackets.CASTLE_SIEGE_ATTACKER_LIST,[castle,0,1,0,rows.Length,rows.Length,..rows.SelectMany(c=>Row(c))]));return true;
    }
    static bool Defenders(Player p,int castle)
    {
        if(Clans(p).getCastleById(castle) is not {} home)return false;
        var siege=home.getSiege();var rows=new List<object[]>();
        if(home.getOwner() is {} owner)rows.Add(Row(owner,1));
        rows.AddRange(siege.Defenders.Select(Clans(p).Get).OfType<Clan>().Select(c=>Row(c,3)));rows.AddRange(siege.Volunteers.Select(Clans(p).Get).OfType<Clan>().Select(c=>Row(c,2)));
        p.Post(Packet((int)ServerPackets.CASTLE_SIEGE_DEFENDER_LIST,[castle,0,1,0,rows.Count,rows.Count,..rows.SelectMany(x=>x)]));return true;
    }
    /// <summary>Registration ends a day before the siege. A castle without a date takes nobody.</summary>
    static bool Closed(HighFiveQuests.Siege s)=>s.isInProgress()||s.NextUnix-DEADLINE<=Seconds;
    static bool Enlist(Player p,int castle,bool attack,bool join)
    {
        if(!p.hasAccess(ClanAccess.CASTLE_SIEGE))return No(p,M.YOU_ARE_NOT_AUTHORIZED_TO_DO_THAT);
        if(p.getClan() is not {} c)return false;
        if(HallWar.Of(castle) is {} war){if(join)war.Register(p,c);else war.Withdraw(c);war.Show(p);return true;}
        if(Clans(p).getCastleById(castle) is not {} home)return false;
        var siege=home.getSiege();const M late=M.THIS_IS_NOT_THE_TIME_FOR_SIEGE_REGISTRATION_AND_SO_REGISTRATION_AND_CANCELLATION_CANNOT_BE_DONE;
        bool Signed(HighFiveQuests.Siege s)=>s.Attackers.Contains(c.Id)||s.Defenders.Contains(c.Id)||s.Volunteers.Contains(c.Id);
        if(join)
        {
            if(c.DissolveAt>GameWorld.Millis)return No(p,M.YOUR_CLAN_MAY_NOT_REGISTER_TO_PARTICIPATE_IN_A_SIEGE_WHILE_UNDER_A_GRACE_PERIOD_OF_THE_CLAN_S_DISSOLUTION);
            var owner=home.getOwner();
            if(attack&&owner is {AllyId:>0}&&owner!=c&&owner.AllyId==c.AllyId)return No(p,M.YOU_CANNOT_REGISTER_AS_AN_ATTACKER_BECAUSE_YOU_ARE_IN_AN_ALLIANCE_WITH_THE_CASTLE_OWNING_CLAN);
            if(!attack&&owner==null){p.sendMessage("You cannot register as a defender because "+home.getName()+" is owned by NPC.");return false;}
            if(Closed(siege))return No(p,late);
            if(c.Level<SIEGE_LEVEL)return No(p,M.ONLY_CLANS_OF_LEVEL_5_OR_HIGHER_MAY_REGISTER_FOR_A_CASTLE_SIEGE);
            if(owner==c)return No(p,M.CASTLE_OWNING_CLANS_ARE_AUTOMATICALLY_REGISTERED_ON_THE_DEFENDING_SIDE);
            if(c.Castle>0)return No(p,M.A_CLAN_THAT_OWNS_A_CASTLE_CANNOT_PARTICIPATE_IN_ANOTHER_SIEGE);
            if(Signed(siege))return No(p,M.YOU_HAVE_ALREADY_REQUESTED_A_CASTLE_SIEGE);
            if(Enumerable.Range(1,9).Any(i=>i!=castle&&Clans(p).getCastleById(i)!.getSiege() is var s&&s.NextUnix/86400==siege.NextUnix/86400&&Signed(s))||HallWar.Binds(c,siege.NextUnix*1000L))
                return No(p,M.YOUR_APPLICATION_HAS_BEEN_DENIED_BECAUSE_YOU_HAVE_ALREADY_SUBMITTED_A_REQUEST_FOR_ANOTHER_CASTLE_SIEGE);
            if(attack&&siege.Attackers.Count>=MOST_SIDES)return No(p,M.NO_MORE_REGISTRATIONS_MAY_BE_ACCEPTED_FOR_THE_ATTACKER_SIDE);
            if(!attack&&siege.Defenders.Count+siege.Volunteers.Count>=MOST_SIDES)return No(p,M.NO_MORE_REGISTRATIONS_MAY_BE_ACCEPTED_FOR_THE_DEFENDER_SIDE);
            (attack?siege.Attackers:siege.Volunteers).Add(c.Id);
        }
        else
        {
            if(Closed(siege))return No(p,late);
            siege.Drop(c.Id);
        }
        CastleManager.getInstance().getCastleById(castle)!.getSiege().Keep();home.showSiegeInfo(p.Q);return true;
    }
    static bool Approve(Player p,int castle,int clan,bool yes)
    {
        if(p.getClan() is not {} c||!p.isClanLeader()||Clans(p).getCastleById(castle) is not {} home||home.getOwner()!=c||Clans(p).Get(clan)==null)return false;
        var siege=home.getSiege();
        if(!Closed(siege))
        {
            if(yes){if(!siege.Volunteers.Remove(clan))return false;siege.Defenders.Add(clan);}
            else if(siege.Defenders.Contains(clan)||siege.Volunteers.Contains(clan))siege.Drop(clan);
            CastleManager.getInstance().getCastleById(castle)!.getSiege().Keep();
        }
        return Defenders(p,castle);
    }
}
