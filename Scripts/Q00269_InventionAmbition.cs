#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00269_InventionAmbition : Quest
{
	
	private const int INVENTOR_MARU = 32486;
	
	
	private const int ENERGY_ORE = 10866;
	
	
	private static readonly Dictionary<int, Double> MONSTERS = new();
	static Q00269_InventionAmbition()
 {
		MONSTERS.Add(21124, 0.46); 
		MONSTERS.Add(21125, 0.48); 
		MONSTERS.Add(21126, 0.5); 
		MONSTERS.Add(21127, 0.64); 
		MONSTERS.Add(21128, 0.66); 
		MONSTERS.Add(21129, 0.68); 
		MONSTERS.Add(21130, 0.76); 
		MONSTERS.Add(21131, 0.78); 
	}
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00269_InventionAmbition()
	{
		Id=269;
		addStartNpc(INVENTOR_MARU);
		addTalkId(INVENTOR_MARU);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(ENERGY_ORE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "32486-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					return evt;
				}
				break;
			}
			case "32486-04.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					return evt;
				}
				break;
			}
			case "32486-07.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					return evt;
				}
				break;
			}
			case "32486-08.html":
			{
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "32486-01.htm" : "32486-02.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long count = getQuestItemsCount(player, ENERGY_ORE);
		if (count == 0)
		{
			return "32486-05.html";
		}
		
		giveAdena(player, (count * 50) + ((count >= 10) ? 2044 : 0), true);
		takeItems(player, ENERGY_ORE, -1);
		return "32486-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		giveItemRandomly(qs.getPlayer(), npc, ENERGY_ORE, 1, 0, MONSTERS[npc.getId()], true);
	}
}
