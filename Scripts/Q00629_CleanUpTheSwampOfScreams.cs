#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00629_CleanUpTheSwampOfScreams : Quest
{
	
	private const int PIERCE = 31553;
	
	
	private const int TALON_OF_STAKATO = 7250;
	private const int GOLDEN_RAM_COIN = 7251;
	
	
	private const int REQUIRED_TALON_COUNT = 100;
	private const int MIN_LEVEL = 66;
	
	
	private static readonly Dictionary<int, Double> MOBS_DROP_CHANCES = new();
	static Q00629_CleanUpTheSwampOfScreams()
 {
		MOBS_DROP_CHANCES.Add(21508, 0.599); 
		MOBS_DROP_CHANCES.Add(21509, 0.524); 
		MOBS_DROP_CHANCES.Add(21510, 0.640); 
		MOBS_DROP_CHANCES.Add(21511, 0.830); 
		MOBS_DROP_CHANCES.Add(21512, 0.970); 
		MOBS_DROP_CHANCES.Add(21513, 0.682); 
		MOBS_DROP_CHANCES.Add(21514, 0.595); 
		MOBS_DROP_CHANCES.Add(21515, 0.727); 
		MOBS_DROP_CHANCES.Add(21516, 0.879); 
		MOBS_DROP_CHANCES.Add(21517, 0.999); 
	}
	
	public Q00629_CleanUpTheSwampOfScreams()
	{
		Id=629;
		addStartNpc(PIERCE);
		addTalkId(PIERCE);
		addKillId(MOBS_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(TALON_OF_STAKATO);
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
			case "31553-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31553-04.html":
			case "31553-06.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
			case "31553-07.html":
			{
				if (qs.isStarted() && (getQuestItemsCount(player, TALON_OF_STAKATO) >= REQUIRED_TALON_COUNT))
				{
					giveItems(player, GOLDEN_RAM_COIN, 20);
					takeItems(player, TALON_OF_STAKATO, REQUIRED_TALON_COUNT);
					htmltext = evt;
				}
				else
				{
					htmltext = "31553-08.html";
				}
				break;
			}
			case "31553-09.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					htmltext = evt;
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
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "31553-01.htm" : "31553-02.htm");
		}
		else if (qs.isStarted())
		{
			htmltext = ((getQuestItemsCount(player, TALON_OF_STAKATO) >= REQUIRED_TALON_COUNT) ? "31553-04.html" : "31553-05.html");
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		giveItemRandomly(qs.getPlayer(), npc, TALON_OF_STAKATO, 1, 0, MOBS_DROP_CHANCES[npc.getId()], true);
	}
}
