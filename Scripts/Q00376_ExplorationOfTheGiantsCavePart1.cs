#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00376_ExplorationOfTheGiantsCavePart1 : Quest
{
	
	private const int SOBLING = 31147;
	
	
	private const int ANCIENT_PARCHMENT = 14841;
	private const int BOOK1 = 14836;
	private const int BOOK2 = 14837;
	private const int BOOK3 = 14838;
	private const int BOOK4 = 14839;
	private const int BOOK5 = 14840;
	
	
	private static readonly Dictionary<int, Double> MOBS = new();
	static Q00376_ExplorationOfTheGiantsCavePart1()
 {
		MOBS.Add(22670, 0.314); 
		MOBS.Add(22671, 0.302); 
		MOBS.Add(22672, 0.300); 
		MOBS.Add(22673, 0.258); 
		MOBS.Add(22674, 0.248); 
		MOBS.Add(22675, 0.264); 
		MOBS.Add(22676, 0.258); 
		MOBS.Add(22677, 0.266); 
	}
	
	public Q00376_ExplorationOfTheGiantsCavePart1()
	{
		Id=376;
		addStartNpc(SOBLING);
		addTalkId(SOBLING);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(ANCIENT_PARCHMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "sobling_q0376_03.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "sobling_q0376_07.html":
			case "sobling_q0376_06.html":
			{
				htmltext = evt;
				break;
			}
			case "sobling_q0376_09.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= 79) ? "sobling_q0376_01.htm" : "sobling_q0376_02.html";
		}
		else if (qs.isStarted())
		{
			htmltext = hasQuestItems(player, BOOK1, BOOK2, BOOK3, BOOK4, BOOK5) ? "sobling_q0376_05.html" : "sobling_q0376_04.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs != null)
		{
			giveItemRandomly(qs.getPlayer(), npc, ANCIENT_PARCHMENT, 1, 0, MOBS[npc.getId()], true);
		}
	}
}
