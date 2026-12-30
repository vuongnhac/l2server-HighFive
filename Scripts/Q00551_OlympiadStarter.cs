#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00551_OlympiadStarter : Quest
{
	private const int MANAGER = 31688;
	
	private const int CERT_3 = 17238;
	private const int CERT_5 = 17239;
	private const int CERT_10 = 17240;
	
	
	private const int MIN_LEVEL = 75;
	
	private const int OLY_CHEST = 17169;
	private const int MEDAL_OF_GLORY = 21874;
	
	public Q00551_OlympiadStarter()
	{
		Id=551;
		addStartNpc(MANAGER);
		addTalkId(MANAGER);
		registerQuestItems(CERT_3, CERT_5, CERT_10);
		addOlympiadMatchFinishId();
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		switch (evt)
		{
			case "31688-02.htm":
			{
				break;
			}
			case "31688-03.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !player.isNoble())
				{
					return null;
				}
				
				qs.startQuest();
				qs.setMemoState(1);
				qs.setMemoStateEx(1, 0);
				break;
			}
			case "31688-04.html":
			{
				
				
				if (!qs.isStarted() || !hasQuestItems(player, CERT_3))
				{
					return null;
				}
				
				takeItems(player, CERT_3, -1);
				if (hasQuestItems(player, CERT_5))
				{
					takeItems(player, CERT_5, -1);
					giveItems(player, OLY_CHEST, 2);
					giveItems(player, MEDAL_OF_GLORY, 2);
				}
				else
				{
					giveItems(player, OLY_CHEST, 1);
				}
				
				qs.exitQuest(QuestFinishType.DAILY, true);
				break;
			}
			default:
			{
				return null;
			}
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if ((player.getLevel() < MIN_LEVEL) || !player.isNoble())
		{
			return "31688-00.htm";
		}
		
		if (qs.isCompleted())
		{
			if (!qs.isNowAvailable())
			{
				return "31688-05.html";
			}
			
			qs.setState(Phase.CREATED);
		}
		
		if (qs.isCreated())
		{
			return "31688-01.htm";
		}
		
		string htmltext = getNoQuestMsg(player);
		if (qs.isMemoState(1))
		{
			htmltext = hasAtLeastOneQuestItem(player, CERT_3, CERT_5, CERT_10) ? "31688-07.html" : "31688-06.html";
		}
		else if (qs.isMemoState(2) && hasQuestItems(player, CERT_3, CERT_5, CERT_10))
		{
			giveItems(player, OLY_CHEST, 4);
			giveItems(player, MEDAL_OF_GLORY, 5);
			qs.exitQuest(QuestFinishType.DAILY, true);
			htmltext = "31688-04.html";
		}
		
		return htmltext;
	}
	
	
	public override void onOlympiadMatchFinish(Participant winner, Participant looser, CompetitionType type)
	{
		if (winner != null)
		{
			countMatch(winner.getPlayer());
		}
		
		if (looser != null)
		{
			countMatch(looser.getPlayer());
		}
	}
	
	
	private void countMatch(Player player)
	{
		if (player == null)
		{
			return;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !qs.isMemoState(1))
		{
			return;
		}
		
		int matches = qs.getMemoStateEx(1);
		if (matches > 9)
		{
			return;
		}
		
		qs.setMemoStateEx(1, matches + 1);
		if (matches == 9)
		{
			qs.setMemoState(2);
			qs.setCond(2, true);
			giveItems(player, CERT_10, 1);
			return;
		}
		
		if (matches == 2)
		{
			giveItems(player, CERT_3, 1);
		}
		else if (matches == 4)
		{
			giveItems(player, CERT_5, 1);
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
