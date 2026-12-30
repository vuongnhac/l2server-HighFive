#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00252_ItSmellsDelicious : Quest
{
	
	private const int STAN = 30200;
	
	
	private const int DIARY = 15500;
	private const int COOKBOOK_PAGE = 15501;
	
	
	private static readonly int[] MOBS =
	{
		22786,
		22787,
		22788
	};
	private const int CHEF = 18908;
	
	
	private const double DIARY_CHANCE = 0.599;
	private const int DIARY_MAX_COUNT = 10;
	private const double COOKBOOK_PAGE_CHANCE = 0.36;
	private const int COOKBOOK_PAGE_MAX_COUNT = 5;
	private const int MIN_LEVEL = 82;
	
	public Q00252_ItSmellsDelicious()
	{
		Id=252;
		addStartNpc(STAN);
		addTalkId(STAN);
		addKillId(CHEF);
		addKillId(MOBS);
		registerQuestItems(DIARY, COOKBOOK_PAGE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "stan_q0252_04.htm":
			{
				htmltext = evt;
				break;
			}
			case "stan_q0252_05.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "stan_q0252_08.html":
			{
				if (qs.isCond(2) && hasMaxDiaries(qs) && hasMaxCookbookPages(qs))
				{
					giveAdena(player, 147656, true);
					addExpAndSp(player, 716238, 78324);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "stan_q0252_01.htm" : "stan_q0252_02.htm");
		}
		else if (qs.isStarted())
		{
			if (qs.isCond(1))
			{
				htmltext = "stan_q0252_06.html";
			}
			else if (qs.isCond(2) && hasMaxDiaries(qs) && hasMaxCookbookPages(qs))
			{
				htmltext = "stan_q0252_07.html";
			}
		}
		else
		{
			htmltext = "stan_q0252_03.html";
		}
		
		return htmltext;
	}
	
	
	public override bool checkPartyMember(QuestState qs, Npc npc)
	{
		return !hasMaxDiaries(qs);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs;
		if (npc.getId() == CHEF) 
		{
			qs = getQuestState(killer, false);
			if ((qs != null) && qs.isCond(1) && giveItemRandomly(killer, npc, COOKBOOK_PAGE, 1, COOKBOOK_PAGE_MAX_COUNT, COOKBOOK_PAGE_CHANCE, true) && hasMaxDiaries(qs))
			{
				qs.setCond(2, true);
			}
		}
		else
		{
			qs = getRandomPartyMemberState(killer, 1, 3, npc);
			if ((qs != null) && giveItemRandomly(qs.getPlayer(), npc, DIARY, 1, DIARY_MAX_COUNT, DIARY_CHANCE, true) && hasMaxCookbookPages(qs))
			{
				qs.setCond(2, true);
			}
		}
	}
	
	private static bool hasMaxDiaries(QuestState qs)
	{
		return (getQuestItemsCount(qs.getPlayer(), DIARY) >= DIARY_MAX_COUNT);
	}
	
	private static bool hasMaxCookbookPages(QuestState qs)
	{
		return (getQuestItemsCount(qs.getPlayer(), COOKBOOK_PAGE) >= COOKBOOK_PAGE_MAX_COUNT);
	}
}
