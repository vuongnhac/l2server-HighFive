#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00303_CollectArrowheads : Quest
{
	
	private const int MINIA = 30029;
	
	
	private const int ORCISH_ARROWHEAD = 963;
	
	
	private const int MIN_LEVEL = 10;
	private const int REQUIRED_ITEM_COUNT = 10;
	
	
	private const int TUNATH_ORC_MARKSMAN = 20361;
	
	public Q00303_CollectArrowheads()
	{
		Id=303;
		addStartNpc(MINIA);
		addTalkId(MINIA);
		addKillId(TUNATH_ORC_MARKSMAN);
		registerQuestItems(ORCISH_ARROWHEAD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("minx_q0303_04.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = player.getLevel() >= MIN_LEVEL ? "minx_q0303_03.htm" : "minx_q0303_02.htm";
		}
		else if (qs.isCond(1))
		{
			if (getQuestItemsCount(player, ORCISH_ARROWHEAD) < REQUIRED_ITEM_COUNT)
			{
				htmltext = "minx_q0303_05.html";
			}
		}
		else if (qs.isCond(2) && (getQuestItemsCount(player, ORCISH_ARROWHEAD) >= REQUIRED_ITEM_COUNT))
		{
			giveAdena(player, 1000, true);
			addExpAndSp(player, 2000, 0);
			qs.exitQuest(true, true);
			htmltext = "minx_q0303_06.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isCond(1) && giveItemRandomly(player, npc, ORCISH_ARROWHEAD, 1, REQUIRED_ITEM_COUNT, 0.4, true))
		{
			qs.setCond(2);
		}
	}
}
