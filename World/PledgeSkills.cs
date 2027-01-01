namespace HighFiveWorld;
using HighFiveQuests;
using static Wire;
using M=SystemMessageId;
/// <summary>Skills a clan buys with its reputation. Members have them as far as their social rank reaches.</summary>
internal static class PledgeSkills
{
    static readonly string[] ranks=["VAGABOND","VASSAL","APPRENTICE","HEIR","KNIGHT","ELDER","BARON","VISCOUNT","COUNT","MARQUIS","DUKE","GRAND_DUKE","DISTINGUISHED_KING","EMPEROR"];
    internal const int FIRST=370,LAST=391,HIGHEST=3;
    internal static int Rank(SkillLearn s)=>s.getSocialClass() is {} name?Array.IndexOf(ranks,name):0;
    /// <summary>The social rank within a clan (ClanMember.calculatePledgeClass).</summary>
    internal static int ClassOf(HighFiveQuests.Player q)
    {
        int rank=0;
        if(q.Guild is {} c)
        {
            int level=c.Level,unit=q.P.AcademyMember?-1:q.P.ClanUnitId;bool lord=q.isClanLeader();
            bool royal=unit is 100 or 200;int leads=c.Units.Where(u=>u.Key>0&&u.Value.Leader==q.getObjectId()).Select(u=>u.Key).FirstOrDefault();
            rank=level switch
            {
                4=>lord?3:1,
                5=>lord?4:2,
                6=>unit==-1?1:royal?2:unit!=0?0:lord?5:leads is 100 or 200?4:3,
                7=>unit==-1?1:royal?3:unit!=0?2:lord?7:leads is 100 or 200?6:leads!=0?5:4,
                >=8=>unit==-1?1:royal?level-4:unit!=0?level-5:lord?level:leads is 100 or 200?level-1:leads!=0?level-2:level-3,
                _=>0
            };
        }
        if(q.P.Noble&&rank<5)rank=5;
        if(q.P.HeroStatus&&rank<8)rank=8;
        return rank;
    }
    /// <summary>What a member has of the skills of the clan. Nothing while its reputation is below zero or an Olympiad match goes on.</summary>
    internal static IEnumerable<SkillHolder> Of(HighFiveQuests.Player q)
    {
        if(q.Guild is not {} c||c.Reputation<0||c.Asleep||GameWorld.Current.Of(q)?.isInOlympiadMode()==true)yield break;
        int reach=ClassOf(q)+1;var data=SkillTreeData.getInstance();
        foreach(var (id,level) in c.PledgeSkills)if(data.getPledgeSkill(id,level) is not {} s||Rank(s)<=reach)yield return new(id,level);
        if(q.P.ClanUnitId!=0||q.P.AcademyMember)yield break;
        foreach(var (id,level) in c.SquadSkills)if(data.getSubPledgeSkill(id,level) is not {} s||Rank(s)<=reach)yield return new(id,level);
    }
    internal static byte[] List(Clan c)=>WorldPackets.Extended(ServerPackets.PLEDGE_SKILL_LIST,[c.PledgeSkills.Count,c.SquadSkills.Count,..c.PledgeSkills.SelectMany(s=>new object[]{s.Key,s.Value}),..c.SquadSkills.SelectMany(s=>new object[]{0,s.Key,s.Value})]);
    static Player[] Members(Clan c)=>GameWorld.Current.Everyone.Where(p=>p.getClan()==c).ToArray();
    /// <summary>The clan knows something new. Everybody hears of it and gets the skill at once.</summary>
    internal static void Add(Clan c,params SkillHolder[] skills)
    {
        foreach(var s in skills)
        {
            (s.Id is >=FIRST and <=LAST?c.PledgeSkills:c.SquadSkills)[s.Id]=s.Level;
            foreach(var p in Members(c))p.sendPacket(new SystemMessage(M.THE_CLAN_SKILL_S1_HAS_BEEN_ADDED).addSkillName(s.Id));
        }
        var list=List(c);foreach(var p in Members(c)){p.Post(list);p.Changed();}
        GameWorld.Current.SaveRequested=true;
    }
    /// <summary>The reputation of a clan ran out or came back, and its skills with it.</summary>
    internal static void Turned(Clan c,bool told)
    {
        if(GameWorld.Current is null)return;
        foreach(var p in Members(c))
        {
            if(told)p.sendPacket(c.Asleep?M.SINCE_THE_CLAN_REPUTATION_SCORE_HAS_DROPPED_TO_0_OR_LOWER_YOUR_CLAN_SKILL_S_WILL_BE_DE_ACTIVATED:M.CLAN_SKILLS_WILL_NOW_BE_ACTIVATED_SINCE_THE_CLAN_S_REPUTATION_SCORE_IS_0_OR_HIGHER);
            p.Changed();
        }
    }
    /// <summary>The window of the clan master.</summary>
    internal static void Show(Player p)
    {
        if(p.getClan() is not {} c||!p.isClanLeader())return;
        var list=new AcquireSkillList(AcquireSkillType.PLEDGE);bool any=false;
        foreach(var s in SkillTreeData.getInstance().getAvailablePledgeSkills(c)){list.addSkill(s.getSkillId(),s.getSkillLevel(),s.getSkillLevel(),s.getLevelUpSp(),Rank(s));any=true;}
        if(any){p.sendPacket(list);return;}
        if(c.Level<8){p.sendPacket(new SystemMessage(M.YOU_DO_NOT_HAVE_ANY_FURTHER_SKILLS_TO_LEARN_COME_BACK_WHEN_YOU_HAVE_REACHED_LEVEL_S1).addInt(c.Level<5?5:c.Level+1));return;}
        var html=new NpcHtmlMessage(1);html.setFile(p,"data/html/villagemaster/NoMoreSkills.htm");p.sendPacket(html);
    }
    internal static void Learn(Player p,SkillLearn s)
    {
        if(!p.isClanLeader()||p.getClan() is not {} c||c.Level<s.getGetLevel()||c.PledgeSkills.GetValueOrDefault(s.getSkillId())+1!=s.getSkillLevel())return;
        int cost=s.getLevelUpSp();
        if(c.Reputation<cost){p.sendPacket(M.THE_ATTEMPT_TO_ACQUIRE_THE_SKILL_HAS_FAILED_BECAUSE_OF_AN_INSUFFICIENT_CLAN_REPUTATION_SCORE);Show(p);return;}
        var needed=PlayerConfig.LIFE_CRYSTAL_NEEDED?s.getRequiredItems():[];
        if(needed.Any(i=>p.P.Bag.GetValueOrDefault(i.Id)<i.Count)){p.sendPacket(M.YOU_DO_NOT_HAVE_THE_NECESSARY_MATERIALS_OR_PREREQUISITES_TO_LEARN_THIS_SKILL);Show(p);return;}
        foreach(var i in needed)
        {
            p.destroyItemByItemId(ItemProcessType.FEE,i.Id,i.Count,null,false);
            p.sendPacket(new SystemMessage(M.S2_S1_HAS_DISAPPEARED).addItemName(i.Id).addLong(i.Count));
        }
        c.addReputationScore(-cost);p.sendPacket(new SystemMessage(M.S1_POINTS_HAVE_BEEN_DEDUCTED_FROM_THE_CLAN_S_REPUTATION_SCORE).addInt(cost));
        Add(c,new SkillHolder(s.getSkillId(),s.getSkillLevel()));c.broadcastClanStatus();
        p.sendPacket(new RawPacket(Packets.AcquireSkillDone()));Show(p);
    }
}
