using HighFiveQuests;
using M=SystemMessageId;
namespace HighFiveWorld;

/// <summary>Fame for holding out in the battle for a castle or a fortress.</summary>
internal static class BattleFame
{
    /// <summary>Counts from when each fighter came in; whoever leaves starts anew.</summary>
    internal static void Beat(Dictionary<Player,long> since,IReadOnlySet<Player> inside,int seconds,int points)
    {
        foreach(var p in since.Keys.Where(p=>!inside.Contains(p)).ToArray())since.Remove(p);
        if(!PlayerConfig.FAME_SYSTEM_ENABLED||seconds<=0)return;
        foreach(var p in inside)
        {
            if(!since.TryGetValue(p,out long start)){if(p.getLevel()>=40&&p.Q.classTier()>=2)since[p]=GameWorld.Now;continue;}
            if(GameWorld.Now-start<seconds*1000L)continue;
            since[p]=GameWorld.Now;
            if(p.isDead()&&!PlayerConfig.FAME_FOR_DEAD_PLAYERS||p.Detached&&!OfflineTradeConfig.OFFLINE_FAME)continue;
            p.setFame(p.getFame()+points);p.sendPacket(new SystemMessage(M.YOU_HAVE_ACQUIRED_S1_REPUTATION).addInt(points));
        }
    }
}
/// <summary>Circlets belong to the lords of a castle: they go when the castle or the clan does.</summary>
internal static class Circlets
{
    static readonly int[] ids=[0,6838,6835,6839,6837,6840,6834,6836,8182,8183];
    internal static void Take(Clan clan,int castle)
    {
        if(castle<=0)return;
        foreach(var m in GameWorld.Current.Clans.Members(clan).Select(m=>m.P))Take(m,castle);
    }
    internal static void Take(Progress m,int castle)
    {
        if(!PlayerConfig.REMOVE_CASTLE_CIRCLETS||castle<=0||castle>=ids.Length||m.Bag.Items.FirstOrDefault(i=>i.Id==ids[castle]) is not {} circlet)return;
        var p=GameWorld.Current.Everyone.FirstOrDefault(p=>p.P==m);
        if(p!=null){if(circlet.Worn)ItemDesk.TakeOff(p,circlet.Slot,false);p.destroyItemByItemId(ItemProcessType.DESTROY,circlet.Id,1,p,true);}
        else m.Bag.Take(circlet,1);
    }
}
/// <summary>A student of the clan academy finishes the second change of class and leaves as a graduate.</summary>
internal static class Graduation
{
    const int CIRCLET=8181;
    internal static void Of(Player p)
    {
        if(p.getClan() is not {} clan||!p.P.AcademyMember)return;
        int since=p.P.AcademySince,most=FeatureConfig.JOIN_ACADEMY_MAX_REP_SCORE;
        // Students of older saves have no level on record; they count as having joined late.
        clan.addReputationScore(since is >0 and <=16?most:since is 0 or >=39?FeatureConfig.JOIN_ACADEMY_MIN_REP_SCORE:most-(since-16)*20);
        foreach(var m in GameWorld.Current.Everyone)if(m.getClan()==clan)m.sendPacket(new SystemMessage(M.CLAN_MEMBER_S1_HAS_BEEN_EXPELLED).addString(p.getName()));
        GameWorld.Current.Clans.Remove(clan,p.ObjectId,0);clan.broadcastClanStatus();
        p.sendPacket(M.CONGRATULATIONS_YOU_WILL_NOW_GRADUATE_FROM_THE_CLAN_ACADEMY_AND_LEAVE_YOUR_CURRENT_CLAN_AS_A_GRADUATE_OF_THE_ACADEMY_YOU_CAN_IMMEDIATELY_JOIN_A_CLAN_AS_A_REGULAR_MEMBER_WITHOUT_BEING_SUBJECT_TO_ANY_PENALTIES);
        p.addItem(ItemProcessType.REWARD,CIRCLET,1,p,true);p.Changed();p.broadcastUserInfo();
    }
}
