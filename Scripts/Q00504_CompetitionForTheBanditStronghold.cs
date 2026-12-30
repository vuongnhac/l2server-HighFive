#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00504_CompetitionForTheBanditStronghold : Quest
{
	private const int MESSENGER = 35437;
	
	private const int TARLK_AMULET = 4332;
	private const int TROPHY_OF_ALLIANCE = 5009;
	
	private static readonly int[] MOBS =
	{
		20570,
		20571,
		20572,
		20573,
		20574
	};
	
	private Siege BANDIT_STRONGHOLD=>Scene.Estates.Hall(35).getSiege();
	
	private const int CLAN_MIN_LEVEL = 4;
	
	public Q00504_CompetitionForTheBanditStronghold()
	{
		Id=504;
		
		addStartNpc(MESSENGER);
		addTalkId(MESSENGER);
		
		foreach (int mob in MOBS)
		{
			addKillId(mob);
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		QuestState st = getQuestState(player, true);
		if (st == null)
		{
			return htmltext;
		}
		
		if (st.isCreated())
		{
			if (!player.isClanLeader())
			{
				htmltext = "35437-05.htm";
			}
			else
			{
				Clan clan = player.getClan();
				if (clan.getLevel() < CLAN_MIN_LEVEL)
				{
					htmltext = "35437-04.htm";
				}
				else if (clan.getHideoutId() != 0)
				{
					htmltext = "35437-10.htm";
				}
				
				else if (!BANDIT_STRONGHOLD.isWaitingBattle())
				{
					htmltext = getHtm(player, "35437-06.htm").Replace("%nextSiege%", BANDIT_STRONGHOLD.NextDate);
				}
				else if (getChallengerCount() >= 5)
				{
					htmltext = "35437-00.htm";
				}
				else
				{
					htmltext = "35437-01.htm";
					st.startQuest();
					st.set("siege", Convert.ToString(BANDIT_STRONGHOLD.getNextSiegeTime()));
				}
			}
		}
		else if (st.isStarted())
		{
			
			if (!Convert.ToString(BANDIT_STRONGHOLD.getNextSiegeTime()).Equals(st.get("siege")))
			{
				takeItems(player, TARLK_AMULET, -1);
				takeItems(player, TROPHY_OF_ALLIANCE, -1);
				st.exitQuest(true);
				return onTalk(npc, player);
			}
			
			if (hasQuestItems(player, TROPHY_OF_ALLIANCE))
			{
				htmltext = "35437-03.htm";
			}
			else if (getQuestItemsCount(player, TARLK_AMULET) < 30)
			{
				htmltext = "35437-02.htm";
			}
			else
			{
				takeItems(player, TARLK_AMULET, 30);
				rewardItems(player, TROPHY_OF_ALLIANCE, 1);
				htmltext = "35437-03.htm";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		if (isSummon)
		{
			return;
		}
		
		QuestState st = getQuestState(killer, false);
		if ((st == null) || !st.isStarted() || hasQuestItems(killer, TROPHY_OF_ALLIANCE) || (getRandom(10) >= 6))
		{
			return;
		}
		
		long amulets = getQuestItemsCount(killer, TARLK_AMULET);
		if (amulets < 30)
		{
			giveItems(killer, TARLK_AMULET, 1);
			killer.Sounds.Add((amulets == 29) ? "ITEMSOUND_QUEST_MIDDLE" : "ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	
	private int getChallengerCount()
	{
		return BANDIT_STRONGHOLD.Attackers.Count(id=>id!=Scene.Estates.HallOwner(35)?.Id);
	}
}
