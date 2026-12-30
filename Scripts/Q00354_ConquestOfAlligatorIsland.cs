#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00354_ConquestOfAlligatorIsland : Quest
{
	
	private const int KLUCK = 30895;
	
	
	private const int ALLIGATOR_TOOTH = 5863;
	private const int MYSTERIOUS_MAP_PIECE = 5864;
	private const int PIRATES_TREASURE_MAP = 5915;
	
	
	private const int MIN_LEVEL = 38;
	
	
	private static readonly Dictionary<int, Double> MOB1 = new();
	private static readonly Dictionary<int,int> MOB2 = new();
	static Q00354_ConquestOfAlligatorIsland()
 {
		MOB1.Add(20804, 0.84); 
		MOB1.Add(20805, 0.91); 
		MOB1.Add(20806, 0.88); 
		MOB1.Add(20807, 0.92); 
		MOB2.Add(20808, 14); 
		MOB2.Add(20991, 69); 
	}
	
	public Q00354_ConquestOfAlligatorIsland()
	{
		Id=354;
		addStartNpc(KLUCK);
		addTalkId(KLUCK);
		addKillId(MOB1.Keys.ToArray());
		addKillId(MOB2.Keys.ToArray());
		registerQuestItems(ALLIGATOR_TOOTH, MYSTERIOUS_MAP_PIECE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "warehouse_keeper_kluck_q0354_04.html":
			case "warehouse_keeper_kluck_q0354_04a.html":
			case "warehouse_keeper_kluck_q0354_07.html":
			{
				htmltext = evt;
				break;
			}
			case "warehouse_keeper_kluck_q0354_03.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "ADENA":
			{
				long count = getQuestItemsCount(player, ALLIGATOR_TOOTH);
				if (count >= 100)
				{
					giveAdena(player, (count * 220) + 10700, true);
					takeItems(player, ALLIGATOR_TOOTH, -1);
					htmltext = "warehouse_keeper_kluck_q0354_06b.html";
				}
				else if (count > 0)
				{
					giveAdena(player, (count * 220) + 3100, true);
					takeItems(player, ALLIGATOR_TOOTH, -1);
					htmltext = "warehouse_keeper_kluck_q0354_06a.html";
				}
				else
				{
					htmltext = "warehouse_keeper_kluck_q0354_06.html";
				}
				break;
			}
			case "warehouse_keeper_kluck_q0354_08.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "REWARD":
			{
				long count = getQuestItemsCount(player, MYSTERIOUS_MAP_PIECE);
				if (count >= 10)
				{
					giveItems(player, PIRATES_TREASURE_MAP, 1);
					takeItems(player, MYSTERIOUS_MAP_PIECE, 10);
					htmltext = "warehouse_keeper_kluck_q0354_10.html";
				}
				else if (count > 0)
				{
					htmltext = "warehouse_keeper_kluck_q0354_09.html";
				}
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
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "warehouse_keeper_kluck_q0354_02.htm" : "warehouse_keeper_kluck_q0354_01.html");
		}
		else if (qs.isStarted())
		{
			htmltext = (hasQuestItems(player, MYSTERIOUS_MAP_PIECE) ? "warehouse_keeper_kluck_q0354_05.html" : "warehouse_keeper_kluck_q0354_04.html");
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		
		Player rewarded = qs.getPlayer();
		int npcId = npc.getId();
		if (MOB1.TryGetValue(npcId,out var mob1Chance))
		{
			giveItemRandomly(rewarded, npc, ALLIGATOR_TOOTH, 1, 0, mob1Chance, true);
		}
		else
		{
			giveItemRandomly(rewarded, npc, ALLIGATOR_TOOTH, (getRandom(100) < MOB2[npcId]) ? 2 : 1, 0, 1, true);
		}
		
		giveItemRandomly(rewarded, npc, MYSTERIOUS_MAP_PIECE, 1, 0, 0.1, false);
	}
}
