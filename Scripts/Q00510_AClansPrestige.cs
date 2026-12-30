#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00510_AClansPrestige : Quest
{
	
	private const int VALDIS = 31331;
	
	
	private const int TYRANNOSAURUS_CLAW = 8767;
	
	
	private const int CLAN_MIN_LEVEL = 5;
	
	public Q00510_AClansPrestige()
	{
		Id=510;
		addStartNpc(VALDIS);
		addTalkId(VALDIS);
		addKillId(22215, 22216, 22217); 
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		if (evt.Equals("31331-3.html"))
		{
			if (!qs.isCreated() || !player.isClanLeader() || (player.getClan().getLevel() < CLAN_MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
		}
		else if (evt.Equals("31331-6.html"))
		{
			takeItems(player, TYRANNOSAURUS_CLAW, -1);
			qs.exitQuest(true, true);
		}
		else
		{
			return null;
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (!player.isClanLeader())
			{
				return "31331-0.htm";
			}
			
			return (player.getClan().getLevel() < CLAN_MIN_LEVEL) ? "31331-0a.htm" : "31331-1.htm";
		}
		
		if (qs.isStarted())
		{
			if (!player.isClanLeader())
			{
				qs.exitQuest(true);
				return "31331-8.html";
			}
			
			if (!hasQuestItems(player, TYRANNOSAURUS_CLAW))
			{
				return "31331-4.html";
			}
			
			int count = (int) getQuestItemsCount(player, TYRANNOSAURUS_CLAW);
			int reward = (count < 10) ? (30 * count) : (118 + (30 * count));
			player.Sounds.Add("ITEMSOUND_QUEST_FANFARE_1");
			takeItems(player, TYRANNOSAURUS_CLAW, -1);
			
			Clan clan = player.getClan();
			clan.addReputationScore(reward);
			player.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_SUCCESSFULLY_COMPLETED_A_CLAN_QUEST_S1_POINTS_HAVE_BEEN_ADDED_TO_YOUR_CLAN_S_REPUTATION_SCORE).addInt(reward));
			clan.broadcastToOnlineMembers(new PledgeShowInfoUpdate(clan));
			htmltext = "31331-7.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Clan clan = player.getClan();
		if ((clan == null) || (clan.getLevel() < CLAN_MIN_LEVEL))
		{
			return;
		}
		
		Player leader = clan.getLeader().getPlayer();
		if ((leader == null) || !leader.isInsideRadius3D(npc, 1500))
		{
			return;
		}
		
		QuestState qs = getQuestState(leader, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		rewardItems(leader, TYRANNOSAURUS_CLAW, 1);
		leader.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
