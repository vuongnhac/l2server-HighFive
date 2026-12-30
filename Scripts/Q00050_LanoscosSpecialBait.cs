#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00050_LanoscosSpecialBait : Quest
{
	
	private const int LANOSCO = 31570;
	private const int SINGING_WIND = 21026;
	
	
	private const int ESSENCE_OF_WIND = 7621;
	private const int WIND_FISHING_LURE = 7610;
	
	public Q00050_LanoscosSpecialBait()
	{
		Id=50;
		addStartNpc(LANOSCO);
		addTalkId(LANOSCO);
		addKillId(SINGING_WIND);
		registerQuestItems(ESSENCE_OF_WIND);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = evt;
		
		switch (evt)
		{
			case "31570-03.htm":
			{
				qs.startQuest();
				break;
			}
			case "31570-07.html":
			{
				if ((qs.isCond(2)) && (getQuestItemsCount(player, ESSENCE_OF_WIND) >= 100))
				{
					htmltext = "31570-06.htm";
					giveItems(player, WIND_FISHING_LURE, 4);
					qs.exitQuest(false, true);
				}
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= 27) ? "31570-01.htm" : "31570-02.html";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = (qs.isCond(2) && (getQuestItemsCount(player, ESSENCE_OF_WIND) >= 100)) ? "31570-04.html" : "31570-05.html";
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		if (giveItemRandomly(qs.getPlayer(), npc, ESSENCE_OF_WIND, 1, 100, 0.5, true))
		{
			qs.setCond(2, true);
		}
	}
}
