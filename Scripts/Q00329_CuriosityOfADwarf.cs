#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00329_CuriosityOfADwarf : Quest
{
	
	private const int TRADER_ROLENTO = 30437;
	
	
	private const int GOLEM_HEARTSTONE = 1346;
	private const int BROKEN_HEARTSTONE = 1365;
	
	
	private const int MIN_LEVEL = 33;
	
	
	private static readonly Dictionary<int, List<ItemHolder>> MONSTER_DROPS = new();
	static Q00329_CuriosityOfADwarf()
 {
		MONSTER_DROPS.Add(20083, Arrays.asList(new ItemHolder(GOLEM_HEARTSTONE, 3), new ItemHolder(BROKEN_HEARTSTONE, 54))); 
		MONSTER_DROPS.Add(20085, Arrays.asList(new ItemHolder(GOLEM_HEARTSTONE, 3), new ItemHolder(BROKEN_HEARTSTONE, 58))); 
	}
	
	public Q00329_CuriosityOfADwarf()
	{
		Id=329;
		addStartNpc(TRADER_ROLENTO);
		addTalkId(TRADER_ROLENTO);
		addKillId(MONSTER_DROPS.Keys.ToArray());
		registerQuestItems(GOLEM_HEARTSTONE, BROKEN_HEARTSTONE);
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
			case "trader_rolento_q0329_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "trader_rolento_q0329_06.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "trader_rolento_q0329_07.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "trader_rolento_q0329_02.htm" : "trader_rolento_q0329_01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		int[] questItemIds = getRegisteredItemIds();
		if (!hasAtLeastOneQuestItem(player, questItemIds))
		{
			return "trader_rolento_q0329_04.html";
		}
		
		long broken = getQuestItemsCount(player, BROKEN_HEARTSTONE);
		long golem = getQuestItemsCount(player, GOLEM_HEARTSTONE);
		giveAdena(player, ((broken * 50) + (golem * 1000) + (((broken + golem) >= 10) ? 1183 : 0)), true);
		takeItems(player, -1, questItemIds);
		return "trader_rolento_q0329_05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int rnd = getRandom(100);
		foreach (ItemHolder drop in MONSTER_DROPS[npc.getId()])
		{
			if (rnd < drop.getCount())
			{
				giveItemRandomly(killer, npc, drop.getId(), 1, 0, 1, true);
				break;
			}
		}
	}
}
