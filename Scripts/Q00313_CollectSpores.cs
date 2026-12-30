#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00313_CollectSpores : Quest
{
	
	private const int HERBIEL = 30150;
	
	
	private const int SPORE_SAC = 1118;
	
	
	private const int MIN_LEVEL = 8;
	private const int REQUIRED_SAC_COUNT = 10;
	
	
	private const int SPORE_FUNGUS = 20509;
	
	public Q00313_CollectSpores()
	{
		Id=313;
		addStartNpc(HERBIEL);
		addTalkId(HERBIEL);
		addKillId(SPORE_FUNGUS);
		registerQuestItems(SPORE_SAC);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("green_q0313_04.htm"))
		{
			return evt;
		}
		
		if (evt.Equals("green_q0313_05.htm") && qs.isCreated())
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
			htmltext = player.getLevel() >= MIN_LEVEL ? "green_q0313_03.htm" : "green_q0313_02.htm";
		}
		else if (qs.isCond(1))
		{
			if (getQuestItemsCount(player, SPORE_SAC) < REQUIRED_SAC_COUNT)
			{
				htmltext = "green_q0313_06.html";
			}
		}
		else if (qs.isCond(2) && (getQuestItemsCount(player, SPORE_SAC) >= REQUIRED_SAC_COUNT))
		{
			giveAdena(player, 3500, true);
			qs.exitQuest(true, true);
			htmltext = "green_q0313_07.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(1) && LocationUtil.checkIfInRange(1500, npc, killer, false) && giveItemRandomly(killer, npc, SPORE_SAC, 1, REQUIRED_SAC_COUNT, 0.4, true))
		{
			qs.setCond(2);
		}
	}
}
