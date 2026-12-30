#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00173_ToTheIsleOfSouls : Quest
{
	
	private const int GALLADUCCI = 30097;
	private const int GENTLER = 30094;
	
	
	private const int GALLADUCCIS_ORDER = 7563;
	private const int MAGIC_SWORD_HILT = 7568;
	private const int MARK_OF_TRAVELER = 7570;
	private const int SCROLL_OF_ESCAPE_KAMAEL_VILLAGE = 9716;
	
	public Q00173_ToTheIsleOfSouls()
	{
		Id=173;
		addStartNpc(GALLADUCCI);
		addTalkId(GALLADUCCI, GENTLER);
		registerQuestItems(GALLADUCCIS_ORDER, MAGIC_SWORD_HILT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState st = getQuestState(player, false);
		if (st == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "galladuchi_q0173_03.htm":
			{
				st.startQuest();
				giveItems(player, GALLADUCCIS_ORDER, 1);
				break;
			}
			case "galladuchi_q0173_06.html":
			{
				if (!st.isCond(2) || !hasQuestItems(player, MAGIC_SWORD_HILT))
				{
					htmltext = null;
					break;
				}
				
				giveItems(player, SCROLL_OF_ESCAPE_KAMAEL_VILLAGE, 1);
				takeItems(player, MARK_OF_TRAVELER, 1);
				st.exitQuest(false, true);
				break;
			}
			case "gentler_q0173_02.html":
			{
				if (!st.isCond(1) || !hasQuestItems(player, GALLADUCCIS_ORDER))
				{
					htmltext = null;
					break;
				}
				
				st.setCond(2, true);
				takeItems(player, GALLADUCCIS_ORDER, -1);
				giveItems(player, MAGIC_SWORD_HILT, 1);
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
		QuestState st = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == GENTLER)
		{
			return st.isStarted() ? (st.isCond(1) ? "gentler_q0173_01.html" : "gentler_q0173_03.html") : htmltext;
		}
		
		switch (st.getState())
		{
			case Phase.CREATED:
			{
				QuestState qs = player.getQuestState("Q00172_NewHorizons");
				htmltext = ((qs != null) && qs.isCompleted() && (player.getRace() == Race.KAMAEL) && hasQuestItems(player, MARK_OF_TRAVELER)) ? "galladuchi_q0173_01.htm" : "galladuchi_q0173_02.htm";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = (st.isCond(1)) ? "galladuchi_q0173_04.html" : "galladuchi_q0173_05.html";
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
}
