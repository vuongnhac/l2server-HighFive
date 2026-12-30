#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00377_ExplorationOfTheGiantsCavePart2 : Quest
{
	
	private const int SOBLING = 31147;
	
	
	private const int TITAN_ANCIENT_BOOK = 14847;
	private const int BOOK1 = 14842;
	private const int BOOK2 = 14843;
	private const int BOOK3 = 14844;
	private const int BOOK4 = 14845;
	private const int BOOK5 = 14846;
	
	
	private static readonly Dictionary<int,int> MOBS1 = new();
	private static readonly Dictionary<int, Double> MOBS2 = new();
	static Q00377_ExplorationOfTheGiantsCavePart2()
 {
		MOBS1.Add(22660, 366); 
		MOBS1.Add(22661, 424); 
		MOBS1.Add(22662, 304); 
		MOBS1.Add(22663, 304); 
		MOBS1.Add(22664, 354); 
		MOBS1.Add(22665, 324); 
		MOBS2.Add(22666, 0.276); 
		MOBS2.Add(22667, 0.284); 
		MOBS2.Add(22668, 0.240); 
		MOBS2.Add(22669, 0.240); 
	}
	
	public Q00377_ExplorationOfTheGiantsCavePart2()
	{
		Id=377;
		addStartNpc(SOBLING);
		addTalkId(SOBLING);
		addKillId(MOBS1.Keys.ToArray());
		addKillId(MOBS2.Keys.ToArray());
		registerQuestItems(TITAN_ANCIENT_BOOK);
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
			case "sobling_q0377_03.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "sobling_q0377_08d.html":
			case "sobling_q0377_06.html":
			{
				htmltext = evt;
				break;
			}
			case "sobling_q0377_09.html":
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
			htmltext = (player.getLevel() >= 79) ? "sobling_q0377_01.htm" : "sobling_q0377_02.html";
		}
		else if (qs.isStarted())
		{
			htmltext = hasQuestItems(player, BOOK1, BOOK2, BOOK3, BOOK4, BOOK5) ? "sobling_q0377_05.html" : "sobling_q0377_04.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs != null)
		{
			int npcId = npc.getId();
			if (MOBS1.TryGetValue(npcId,out var mobs1Chance))
			{
				giveItemRandomly(qs.getPlayer(), npc, TITAN_ANCIENT_BOOK, (getRandom(1000) < mobs1Chance) ? 3 : 2, 0, 1, true);
			}
			else
			{
				giveItemRandomly(qs.getPlayer(), npc, TITAN_ANCIENT_BOOK, 1, 0, MOBS2[npcId], true);
			}
		}
	}
}
