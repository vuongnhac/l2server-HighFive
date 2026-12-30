#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BlackMarketeerOfMammon : NpcScript
{
	
	private const int BLACK_MARKETEER = 31092;
	
	
	private const int MIN_LEVEL = 60;
	
	
	private BlackMarketeerOfMammon()
	{
		addStartNpc(BLACK_MARKETEER);
		addTalkId(BLACK_MARKETEER);
	}
	
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		return exchangeAvailable() ? "31092-01.html" : "31092-02.html";
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		if ("exchange".Equals(evt))
		{
			if (exchangeAvailable())
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					QuestState qs = getQuestState(player, true);
					if ((qs.get("restartTime") != null) && !qs.isNowAvailable())
					{
						htmltext = "31092-03.html";
					}
					else
					{
						if (player.getAdena() >= 2000000)
						{
							qs.setState(Phase.STARTED);
							takeItems(player, Inventory.ADENA_ID, 2000000);
							giveItems(player, Inventory.ANCIENT_ADENA_ID, 500000);
							htmltext = "31092-04.html";
							qs.exitQuest(QuestFinishType.DAILY, false);
						}
						else
						{
							htmltext = "31092-05.html";
						}
					}
				}
				else
				{
					htmltext = "31092-06.html";
				}
			}
			else
			{
				htmltext = "31092-02.html";
			}
		}
		
		return htmltext;
	}
	
	
	private bool exchangeAvailable()
	{
		return GameClock.Exchange(DateTime.Now);
	}
	
	
	
}
