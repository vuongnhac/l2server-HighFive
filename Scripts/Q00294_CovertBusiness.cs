#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00294_CovertBusiness : Quest
{
	
	private const int KEEF = 30534;
	
	
	private const int BAT_FANG = 1491;
	
	
	private static readonly Dictionary<int, List<int>> MONSTER_DROP_CHANCE = new();
	static Q00294_CovertBusiness()
 {
		MONSTER_DROP_CHANCE.Add(20370, Arrays.asList(6, 3, 1, -1));
		MONSTER_DROP_CHANCE.Add(20480, Arrays.asList(5, 2, -1));
	}
	
	
	private const int RING_OF_RACCOON = 1508;
	
	
	private const int MIN_LEVEL = 10;
	private const int FANG_COUNT = 100;
	
	public Q00294_CovertBusiness()
	{
		Id=294;
		addStartNpc(KEEF);
		addTalkId(KEEF);
		addKillId(MONSTER_DROP_CHANCE.Keys.ToArray());
		registerQuestItems(BAT_FANG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.Equals("30534-03.htm"))
		{
			return null;
		}
		
		
		if (!qs.isCreated() || (player.getRace() != Race.DWARF) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (qs.isCreated())
		{
			if (talker.getRace() != Race.DWARF)
			{
				return "30534-00.htm";
			}
			
			return (talker.getLevel() >= MIN_LEVEL) ? "30534-02.htm" : "30534-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		if (!qs.isCond(2))
		{
			return "30534-04.html";
		}
		
		
		string htmltext;
		if (hasQuestItems(talker, RING_OF_RACCOON))
		{
			giveAdena(talker, 2400, true);
			htmltext = "30534-06.html";
		}
		else
		{
			giveItems(talker, RING_OF_RACCOON, 1);
			htmltext = "30534-05.html";
		}
		
		addExpAndSp(talker, 0, 600);
		qs.exitQuest(true, true);
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int chance = getRandom(10);
		int count = 0;
		foreach (int rollFloor in MONSTER_DROP_CHANCE[npc.getId()])
		{
			count++;
			if (chance > rollFloor)
			{
				if (giveItemRandomly(killer, npc, BAT_FANG, count, FANG_COUNT, 1, true))
				{
					qs.setCond(2);
				}
				
				break;
			}
		}
	}
}
