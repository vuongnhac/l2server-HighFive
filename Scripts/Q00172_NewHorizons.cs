#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00172_NewHorizons : Quest
{
	
	private const int ZENYA = 32140;
	private const int RAGARA = 32163;
	
	
	private const int SCROLL_OF_ESCAPE_GIRAN = 7559;
	private const int MARK_OF_TRAVELER = 7570;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00172_NewHorizons()
	{
		Id=172;
		addStartNpc(ZENYA);
		addTalkId(ZENYA, RAGARA);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "subelder_zenya_q0172_04.htm":
			{
				qs.startQuest();
				break;
			}
			case "gatekeeper_ragara_q0172_02.html":
			{
				if (!qs.isStarted())
				{
					htmltext = null;
					break;
				}
				
				giveItems(player, SCROLL_OF_ESCAPE_GIRAN, 1);
				giveItems(player, MARK_OF_TRAVELER, 1);
				qs.exitQuest(false, true);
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
		if (npc.getId() == RAGARA)
		{
			return qs.isStarted() ? "gatekeeper_ragara_q0172_01.html" : htmltext;
		}
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() == Race.KAMAEL) ? (player.getLevel() >= MIN_LEVEL) ? "subelder_zenya_q0172_01.htm" : "subelder_zenya_q0172_02.htm" : "subelder_zenya_q0172_03.htm";
				break;
			}
			case Phase.STARTED:
			{
				htmltext = "subelder_zenya_q0172_05.html";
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
