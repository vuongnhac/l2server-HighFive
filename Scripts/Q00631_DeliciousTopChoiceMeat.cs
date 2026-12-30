#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00631_DeliciousTopChoiceMeat : Quest
{
	
	private const int TUNATUN = 31537;
	
	
	private const int PRIME_MEAT = 15534;
	
	
	private const int MIN_LEVEL = 82;
	private const int PRIME_MEAT_COUNT = 120;
	
	
	private static readonly int[] RECIPE =
	{
		10373, 
		10374, 
		10375, 
		10376, 
		10377, 
		10378, 
		10379, 
		10380, 
		10381, 
	};
	private static readonly int[] PIECE =
	{
		10397, 
		10398, 
		10399, 
		10400, 
		10401, 
		10402, 
		10403, 
		10404, 
		10405, 
	};
	private const int GOLDEN_SPICE_CRATE = 15482;
	private const int CRYSTAL_SPICE_COMPRESSED_PACK = 15483;
	private static readonly Dictionary<int, Double> MOBS_MEAT = new();
	static Q00631_DeliciousTopChoiceMeat()
 {
		MOBS_MEAT.Add(18878, 0.172); 
		MOBS_MEAT.Add(18879, 0.334); 
		MOBS_MEAT.Add(18885, 0.172); 
		MOBS_MEAT.Add(18886, 0.334); 
		MOBS_MEAT.Add(18892, 0.182); 
		MOBS_MEAT.Add(18893, 0.349); 
		MOBS_MEAT.Add(18899, 0.182); 
		MOBS_MEAT.Add(18900, 0.349); 
	}
	
	public Q00631_DeliciousTopChoiceMeat()
	{
		Id=631;
		addStartNpc(TUNATUN);
		addTalkId(TUNATUN);
		addKillId(MOBS_MEAT.Keys.ToArray());
		registerQuestItems(PRIME_MEAT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("quest_accept"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return "31537-03.html";
			}
			
			qs.startQuest();
			return "31537-02.html";
		}
		
		if (!evt.Equals("31537-06.html") || !qs.isCond(2) || (getQuestItemsCount(player, PRIME_MEAT) < PRIME_MEAT_COUNT))
		{
			return null;
		}
		
		switch (getRandom(10))
		{
			case 0:
			{
				giveItems(player, getRandomEntry(RECIPE), 1);
				break;
			}
			case 1:
			{
				giveItems(player, getRandomEntry(PIECE), 1);
				break;
			}
			case 2:
			{
				giveItems(player, getRandomEntry(PIECE), 2);
				break;
			}
			case 3:
			{
				giveItems(player, getRandomEntry(PIECE), 3);
				break;
			}
			case 4:
			{
				giveItems(player, getRandomEntry(PIECE), getRandom(5) + 2);
				break;
			}
			case 5:
			{
				giveItems(player, getRandomEntry(PIECE), getRandom(7) + 2);
				break;
			}
			case 6:
			{
				giveItems(player, GOLDEN_SPICE_CRATE, 1);
				break;
			}
			case 7:
			{
				giveItems(player, GOLDEN_SPICE_CRATE, 2);
				break;
			}
			case 8:
			{
				giveItems(player, CRYSTAL_SPICE_COMPRESSED_PACK, 1);
				break;
			}
			case 9:
			{
				giveItems(player, CRYSTAL_SPICE_COMPRESSED_PACK, 2);
				break;
			}
		}
		
		qs.exitQuest(true, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = "31537-01.htm";
		}
		else if (qs.isStarted())
		{
			if (qs.isCond(1))
			{
				if (getQuestItemsCount(player, PRIME_MEAT) < PRIME_MEAT_COUNT)
				{
					htmltext = "31537-04.html";
				}
			}
			else if (qs.isCond(2) && (getQuestItemsCount(player, PRIME_MEAT) >= PRIME_MEAT_COUNT))
			{
				htmltext = "31537-05.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		if (giveItemRandomly(player, npc, PRIME_MEAT, 1, PRIME_MEAT_COUNT, MOBS_MEAT[npc.getId()], true))
		{
			qs.setCond(2, true);
		}
	}
}
