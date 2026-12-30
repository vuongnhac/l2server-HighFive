#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00619_RelicsOfTheOldEmpire : Quest
{
	
	private const int GHOST_OF_ADVENTURER = 31538;
	
	
	private const int ENTRANCE_PASS_TO_THE_SEPULCHER = 7075;
	private const int BROKEN_RELIC_PART = 7254;
	
	
	private const int MIN_LEVEL = 74;
	private const int REQUIRED_RELIC_COUNT = 1000;
	
	
	private static readonly int[] RECIPES =
	{
		6881, 
		6883, 
		6885, 
		6887, 
		6891, 
		6893, 
		6895, 
		6897, 
		6899, 
		7580, 
	};
	
	
	private static readonly Dictionary<int, DropInfo> MOBS = new();
	static Q00619_RelicsOfTheOldEmpire()
 {
		MOBS.Add(21396, new DropInfo(0.51, 0, true)); 
		MOBS.Add(21397, new DropInfo(0.50, 0, true)); 
		MOBS.Add(21398, new DropInfo(0.95, 0, true)); 
		MOBS.Add(21399, new DropInfo(0.84, 0, true)); 
		MOBS.Add(21400, new DropInfo(0.76, 0, true)); 
		MOBS.Add(21401, new DropInfo(0.67, 0, true)); 
		MOBS.Add(21402, new DropInfo(0.69, 0, true)); 
		MOBS.Add(21403, new DropInfo(0.80, 0, true)); 
		MOBS.Add(21404, new DropInfo(0.90, 0, true)); 
		MOBS.Add(21405, new DropInfo(0.64, 0, true)); 
		MOBS.Add(21406, new DropInfo(0.87, 0, true)); 
		MOBS.Add(21407, new DropInfo(0.56, 0, true)); 
		MOBS.Add(21408, new DropInfo(0.82, 0, true)); 
		MOBS.Add(21409, new DropInfo(0.92, 0, true)); 
		MOBS.Add(21410, new DropInfo(0.81, 0, true)); 
		MOBS.Add(21411, new DropInfo(0.66, 0, true)); 
		MOBS.Add(21412, new DropInfo(1.00, 6, true)); 
		MOBS.Add(21413, new DropInfo(0.81, 0, true)); 
		MOBS.Add(21414, new DropInfo(0.79, 0, true)); 
		MOBS.Add(21415, new DropInfo(0.80, 0, true)); 
		MOBS.Add(21416, new DropInfo(0.82, 0, true)); 
		MOBS.Add(21417, new DropInfo(1.00, 27, true)); 
		MOBS.Add(21418, new DropInfo(0.66, 0, true)); 
		MOBS.Add(21419, new DropInfo(0.67, 0, true)); 
		MOBS.Add(21420, new DropInfo(0.82, 0, true)); 
		MOBS.Add(21421, new DropInfo(0.77, 0, true)); 
		MOBS.Add(21422, new DropInfo(0.88, 0, true)); 
		MOBS.Add(21423, new DropInfo(0.94, 0, true)); 
		MOBS.Add(21424, new DropInfo(1.00, 19, true)); 
		MOBS.Add(21425, new DropInfo(1.00, 21, true)); 
		MOBS.Add(21426, new DropInfo(1.00, 8, true)); 
		MOBS.Add(21427, new DropInfo(0.74, 0, true)); 
		MOBS.Add(21428, new DropInfo(0.76, 0, true)); 
		MOBS.Add(21429, new DropInfo(0.80, 0, true)); 
		MOBS.Add(21430, new DropInfo(1.00, 10, true)); 
		MOBS.Add(21431, new DropInfo(0.94, 0, true)); 
		MOBS.Add(21432, new DropInfo(1.00, 34, true)); 
		MOBS.Add(21433, new DropInfo(1.00, 34, true)); 
		MOBS.Add(21434, new DropInfo(1.00, 90, true)); 
		MOBS.Add(21435, new DropInfo(1.00, 60, true)); 
		MOBS.Add(21436, new DropInfo(1.00, 66, true)); 
		MOBS.Add(21437, new DropInfo(0.69, 0, true)); 
		MOBS.Add(21798, new DropInfo(0.33, 0, true)); 
		MOBS.Add(21799, new DropInfo(0.61, 0, true)); 
		MOBS.Add(21800, new DropInfo(0.31, 0, true)); 
		MOBS.Add(18120, new DropInfo(1.00, 28, false)); 
		MOBS.Add(18121, new DropInfo(1.00, 21, false)); 
		MOBS.Add(18122, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18123, new DropInfo(1.00, 28, false)); 
		MOBS.Add(18124, new DropInfo(1.00, 21, false)); 
		MOBS.Add(18125, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18126, new DropInfo(1.00, 28, false)); 
		MOBS.Add(18127, new DropInfo(1.00, 21, false)); 
		MOBS.Add(18128, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18129, new DropInfo(1.00, 28, false)); 
		MOBS.Add(18130, new DropInfo(1.00, 21, false)); 
		MOBS.Add(18131, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18132, new DropInfo(1.00, 30, false)); 
		MOBS.Add(18133, new DropInfo(1.00, 20, false)); 
		MOBS.Add(18134, new DropInfo(0.90, 0, false)); 
		MOBS.Add(18135, new DropInfo(1.00, 20, false)); 
		MOBS.Add(18136, new DropInfo(1.00, 20, false)); 
		MOBS.Add(18137, new DropInfo(0.89, 0, false)); 
		MOBS.Add(18138, new DropInfo(1.00, 19, false)); 
		MOBS.Add(18139, new DropInfo(1.00, 17, false)); 
		MOBS.Add(18140, new DropInfo(1.00, 19, false)); 
		MOBS.Add(18141, new DropInfo(0.76, 0, false)); 
		MOBS.Add(18142, new DropInfo(0.76, 0, false)); 
		MOBS.Add(18143, new DropInfo(0.76, 0, false)); 
		MOBS.Add(18144, new DropInfo(0.76, 0, false)); 
		MOBS.Add(18145, new DropInfo(0.65, 0, false)); 
		MOBS.Add(18146, new DropInfo(0.66, 0, false)); 
		MOBS.Add(18147, new DropInfo(0.62, 0, false)); 
		MOBS.Add(18148, new DropInfo(0.72, 0, false)); 
		MOBS.Add(18149, new DropInfo(0.63, 0, false)); 
		MOBS.Add(18166, new DropInfo(0.92, 0, false)); 
		MOBS.Add(18167, new DropInfo(0.90, 0, false)); 
		MOBS.Add(18168, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18169, new DropInfo(0.90, 0, false)); 
		MOBS.Add(18170, new DropInfo(0.90, 0, false)); 
		MOBS.Add(18171, new DropInfo(0.94, 0, false)); 
		MOBS.Add(18172, new DropInfo(0.89, 0, false)); 
		MOBS.Add(18173, new DropInfo(0.99, 0, false)); 
		MOBS.Add(18174, new DropInfo(1.00, 22, false)); 
		MOBS.Add(18175, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18176, new DropInfo(0.99, 0, false)); 
		MOBS.Add(18177, new DropInfo(1.00, 22, false)); 
		MOBS.Add(18178, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18179, new DropInfo(0.99, 0, false)); 
		MOBS.Add(18180, new DropInfo(1.00, 22, false)); 
		MOBS.Add(18181, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18182, new DropInfo(0.99, 0, false)); 
		MOBS.Add(18183, new DropInfo(1.00, 22, false)); 
		MOBS.Add(18184, new DropInfo(0.93, 0, false)); 
		MOBS.Add(18185, new DropInfo(1.00, 23, false)); 
		MOBS.Add(18186, new DropInfo(1.00, 24, false)); 
		MOBS.Add(18187, new DropInfo(1.00, 20, false)); 
		MOBS.Add(18188, new DropInfo(0.90, 0, false)); 
		MOBS.Add(18189, new DropInfo(1.00, 20, false)); 
		MOBS.Add(18190, new DropInfo(1.00, 20, false)); 
		MOBS.Add(18191, new DropInfo(0.89, 0, false)); 
		MOBS.Add(18192, new DropInfo(1.00, 19, false)); 
		MOBS.Add(18193, new DropInfo(1.00, 17, false)); 
		MOBS.Add(18194, new DropInfo(1.00, 19, false)); 
		MOBS.Add(18195, new DropInfo(0.91, 0, false)); 
		MOBS.Add(18220, new DropInfo(1.00, 24, false)); 
		MOBS.Add(18221, new DropInfo(1.00, 27, false)); 
		MOBS.Add(18222, new DropInfo(1.00, 21, false)); 
		MOBS.Add(18223, new DropInfo(0.90, 0, false)); 
		MOBS.Add(18224, new DropInfo(1.00, 22, false)); 
		MOBS.Add(18225, new DropInfo(1.00, 21, false)); 
		MOBS.Add(18226, new DropInfo(0.89, 0, false)); 
		MOBS.Add(18227, new DropInfo(1.00, 53, false)); 
		MOBS.Add(18228, new DropInfo(1.00, 15, false)); 
		MOBS.Add(18229, new DropInfo(1.00, 19, false)); 
		MOBS.Add(18230, new DropInfo(0.49, 0, false)); 
	}
	
	
	private static readonly int[] ARCHON_OF_HALISHA =
	{
		18212, 18213, 18214, 18215, 18216, 18217, 18218, 18219
	};
	
	
	public Q00619_RelicsOfTheOldEmpire()
	{
		Id=619;
		addStartNpc(GHOST_OF_ADVENTURER);
		addTalkId(GHOST_OF_ADVENTURER);
		addKillId(MOBS.Keys.ToArray());
		addKillId(ARCHON_OF_HALISHA);
		registerQuestItems(BROKEN_RELIC_PART);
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
			case "31538-02.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "31538-05.html":
			{
				htmltext = evt;
				break;
			}
			case "31538-06.html":
			{
				if (!qs.isStarted() || (getQuestItemsCount(player, BROKEN_RELIC_PART) < REQUIRED_RELIC_COUNT))
				{
					break;
				}
				
				giveItems(player, getRandomEntry(RECIPES), 1);
				takeItems(player, BROKEN_RELIC_PART, REQUIRED_RELIC_COUNT);
				htmltext = evt;
				break;
			}
			case "31538-08.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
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
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "31538-01.htm" : "31538-03.html");
		}
		else if (qs.isStarted())
		{
			htmltext = ((getQuestItemsCount(player, BROKEN_RELIC_PART) >= REQUIRED_RELIC_COUNT) ? "31538-04.html" : "31538-07.html");
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(player, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		int npcId = npc.getId();
		if (ARCHON_OF_HALISHA.Contains(npcId))
		{
			giveItemRandomly(member, npc, BROKEN_RELIC_PART, (getRandom(100) < 79) ? 4 : 3, 0, 1, true);
			return;
		}
		
		DropInfo info = MOBS[npcId];
		giveItemRandomly(member, npc, BROKEN_RELIC_PART, (getRandom(100) < info.doubleChance) ? 2 : 1, 0, info.chance, true);
		if (info.entrancePass)
		{
			giveItemRandomly(member, npc, ENTRANCE_PASS_TO_THE_SEPULCHER, 1, 0, 1.0 / 30, false);
		}
	}
	
	
	private record DropInfo(double chance, int doubleChance, bool entrancePass)
	{
	}
}
