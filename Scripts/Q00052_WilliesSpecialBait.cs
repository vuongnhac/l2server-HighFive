#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00052_WilliesSpecialBait : Quest
{
	
	private const int WILLIE = 31574;
	private const int TARLK_BASILISK = 20573;
	
	
	private const int TARLK_EYE = 7623;
	private const int EARTH_FISHING_LURE = 7612;
	
	public Q00052_WilliesSpecialBait()
	{
		Id=52;
		addStartNpc(WILLIE);
		addTalkId(WILLIE);
		addKillId(TARLK_BASILISK);
		registerQuestItems(TARLK_EYE);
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
			case "31574-03.htm":
			{
				qs.startQuest();
				break;
			}
			case "31574-07.html":
			{
				if (qs.isCond(2) && (getQuestItemsCount(player, TARLK_EYE) >= 100))
				{
					htmltext = "31574-06.htm";
					giveItems(player, EARTH_FISHING_LURE, 4);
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
				htmltext = (player.getLevel() >= 48) ? "31574-01.htm" : "31574-02.html";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = (qs.isCond(2) && (getQuestItemsCount(player, TARLK_EYE) >= 100)) ? "31574-04.html" : "31574-05.html";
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
		
		if (giveItemRandomly(qs.getPlayer(), npc, TARLK_EYE, 1, 100, 0.5, true))
		{
			qs.setCond(2, true);
		}
	}
}
