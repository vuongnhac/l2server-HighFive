#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00647_InfluxOfMachines : Quest
{
	
	private const int GUTENHAGEN = 32069;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00647_InfluxOfMachines()
 {
		MOBS.Add(22801, 280); 
		MOBS.Add(22802, 227); 
		MOBS.Add(22803, 286); 
		MOBS.Add(22804, 288); 
		MOBS.Add(22805, 235); 
		MOBS.Add(22806, 295); 
		MOBS.Add(22807, 273); 
		MOBS.Add(22808, 143); 
		MOBS.Add(22809, 629); 
		MOBS.Add(22810, 465); 
		MOBS.Add(22811, 849); 
		MOBS.Add(22812, 463); 
	}
	
	
	private const int BROKEN_GOLEM_FRAGMENT = 15521;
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
	
	
	private const int MIN_LEVEL = 70;
	private const int FRAGMENT_COUNT = 500;
	
	public Q00647_InfluxOfMachines()
	{
		Id=647;
		addStartNpc(GUTENHAGEN);
		addTalkId(GUTENHAGEN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(BROKEN_GOLEM_FRAGMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32069-03.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (evt.Equals("32069-06.html"))
		{
			if (!qs.isStarted())
			{
				return null;
			}
			
			if (!qs.isCond(2) || (getQuestItemsCount(player, BROKEN_GOLEM_FRAGMENT) < FRAGMENT_COUNT))
			{
				return "32069-07.html";
			}
			
			giveItems(player, getRandomEntry(RECIPES), 1);
			qs.exitQuest(true, true);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32069-01.htm" : "32069-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return qs.isCond(2) && (getQuestItemsCount(player, BROKEN_GOLEM_FRAGMENT) >= FRAGMENT_COUNT) ? "32069-05.html" : "32069-04.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		
		if (giveItemRandomly(qs.getPlayer(), npc, BROKEN_GOLEM_FRAGMENT, 1, FRAGMENT_COUNT, MOBS[npc.getId()] / 1000.0, true))
		{
			qs.setCond(2);
		}
	}
}
