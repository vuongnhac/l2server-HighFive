#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00552_OlympiadVeteran : Quest
{
	
	private const int MANAGER = 31688;
	
	
	private const int TEAM_EVENT_CERTIFICATE = 17241;
	private const int CLASS_FREE_BATTLE_CERTIFICATE = 17242;
	private const int CLASS_BATTLE_CERTIFICATE = 17243;
	private const int OLY_CHEST = 17169;
	
	
	private const int MIN_LEVEL = 75;
	private const int MATCHES_PER_CERTIFICATE = 5;
	
	public Q00552_OlympiadVeteran()
	{
		Id=552;
		addStartNpc(MANAGER);
		addTalkId(MANAGER);
		registerQuestItems(TEAM_EVENT_CERTIFICATE, CLASS_FREE_BATTLE_CERTIFICATE, CLASS_BATTLE_CERTIFICATE);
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
		
		if (!evt.equalsIgnoreCase("31688-04.html"))
		{
			return null;
		}
		
		
		long count = certificateCount(player);
		if (!qs.isStarted() || (count < 1) || (count > 2))
		{
			return null;
		}
		
		giveItems(player, OLY_CHEST, count);
		qs.exitQuest(QuestFinishType.DAILY, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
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
		else if (qs.isStarted())
		{
			long count = certificateCount(player);
			if (count == 3)
			{
				htmltext = "31688-04.html";
				giveItems(player, OLY_CHEST, 3);
				qs.exitQuest(QuestFinishType.DAILY, true);
			}
			else
			{
				htmltext = "31688-s" + count + ".html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onOlympiadMatchFinish(Participant winner, Participant looser, CompetitionType type)
	{
		if (winner != null)
		{
			countMatch(winner.getPlayer(), type);
		}
		
		if (looser != null)
		{
			countMatch(looser.getPlayer(), type);
		}
	}
	
	
	private void countMatch(Player player, CompetitionType type)
	{
		if (player == null)
		{
			return;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		string counter;
		int certificate;
		switch (type)
		{
			case CompetitionType.CLASSED:
			{
				counter = "classed";
				certificate = CLASS_BATTLE_CERTIFICATE;
				break;
			}
			case CompetitionType.NON_CLASSED:
			{
				counter = "nonclassed";
				certificate = CLASS_FREE_BATTLE_CERTIFICATE;
				break;
			}
			case CompetitionType.TEAMS:
			{
				counter = "teams";
				certificate = TEAM_EVENT_CERTIFICATE;
				break;
			}
			default:
			{
				return;
			}
		}
		
		int matches = qs.getInt(counter) + 1;
		qs.set(counter, matches);
		if ((matches == MATCHES_PER_CERTIFICATE) && !hasQuestItems(player, certificate))
		{
			giveItems(player, certificate, 1);
		}
	}
	
	
	private static long certificateCount(Player player)
	{
		return getQuestItemsCount(player, TEAM_EVENT_CERTIFICATE) + getQuestItemsCount(player, CLASS_FREE_BATTLE_CERTIFICATE) + getQuestItemsCount(player, CLASS_BATTLE_CERTIFICATE);
	}
}
