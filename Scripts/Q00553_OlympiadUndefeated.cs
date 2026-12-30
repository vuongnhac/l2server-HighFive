#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00553_OlympiadUndefeated : Quest
{
	
	private const int MANAGER = 31688;
	
	
	private const int WIN_CONF_2 = 17244;
	private const int WIN_CONF_5 = 17245;
	private const int WIN_CONF_10 = 17246;
	private const int OLY_CHEST = 17169;
	private const int MEDAL_OF_GLORY = 21874;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q00553_OlympiadUndefeated()
	{
		Id=553;
		addStartNpc(MANAGER);
		addTalkId(MANAGER);
		registerQuestItems(WIN_CONF_2, WIN_CONF_5, WIN_CONF_10);
		addOlympiadMatchFinishId();
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		if (evt.equalsIgnoreCase("31688-02.htm"))
		{
			return evt;
		}
		
		if (evt.equalsIgnoreCase("31688-03.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !player.isNoble())
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.equalsIgnoreCase("31688-04.html") || !qs.isStarted() || !hasQuestItems(player, WIN_CONF_2))
		{
			return null;
		}
		
		
		
		if (hasQuestItems(player, WIN_CONF_5))
		{
			giveItems(player, OLY_CHEST, 3);
			giveItems(player, MEDAL_OF_GLORY, 1);
		}
		else
		{
			giveItems(player, OLY_CHEST, 1);
		}
		
		qs.exitQuest(QuestFinishType.DAILY, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext;
		if ((player.getLevel() < MIN_LEVEL) || !player.isNoble())
		{
			htmltext = "31688-00.htm";
		}
		else if (qs.isCreated())
		{
			htmltext = "31688-01.htm";
		}
		else if (qs.isCompleted())
		{
			if (qs.isNowAvailable())
			{
				qs.setState(Phase.CREATED);
				htmltext = "31688-01.htm";
			}
			else
			{
				htmltext = "31688-05.html";
			}
		}
		else
		{
			long count = getQuestItemsCount(player, WIN_CONF_2) + getQuestItemsCount(player, WIN_CONF_5) + getQuestItemsCount(player, WIN_CONF_10);
			if ((count == 3) && qs.isCond(2))
			{
				giveItems(player, OLY_CHEST, 6);
				giveItems(player, MEDAL_OF_GLORY, 10);
				qs.exitQuest(QuestFinishType.DAILY, true);
				htmltext = "31688-04.html";
			}
			else
			{
				htmltext = "31688-w" + count + ".html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onOlympiadMatchFinish(Participant winner, Participant looser, CompetitionType type)
	{
		if (winner != null)
		{
			countWin(winner.getPlayer());
		}
		
		if (looser != null)
		{
			resetStreak(looser.getPlayer());
		}
	}
	
	
	private void countWin(Player player)
	{
		if (player == null)
		{
			return;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !qs.isCond(1))
		{
			return;
		}
		
		int wins = qs.getInt("undefeatable") + 1;
		qs.set("undefeatable", wins);
		switch (wins)
		{
			case 2:
			{
				if (!hasQuestItems(player, WIN_CONF_2))
				{
					giveItems(player, WIN_CONF_2, 1);
				}
				break;
			}
			case 5:
			{
				if (!hasQuestItems(player, WIN_CONF_5))
				{
					giveItems(player, WIN_CONF_5, 1);
				}
				break;
			}
			case 10:
			{
				if (!hasQuestItems(player, WIN_CONF_10))
				{
					giveItems(player, WIN_CONF_10, 1);
					qs.setCond(2);
				}
				break;
			}
		}
	}
	
	
	private void resetStreak(Player player)
	{
		if (player == null)
		{
			return;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !qs.isCond(1))
		{
			return;
		}
		
		qs.unset("undefeatable");
		takeItems(player, WIN_CONF_2, -1);
		takeItems(player, WIN_CONF_5, -1);
		takeItems(player, WIN_CONF_10, -1);
	}
}
