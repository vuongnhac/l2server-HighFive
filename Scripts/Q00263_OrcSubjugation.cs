#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00263_OrcSubjugation : Quest
{
	
	private const int KAYLEEN = 30346;
	
	
	private const int ORC_AMULET = 1116;
	private const int ORC_NECKLACE = 1117;
	
	
	private const int MIN_LEVEL = 8;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00263_OrcSubjugation()
 {
		MONSTERS.Add(20385, ORC_AMULET); 
		MONSTERS.Add(20386, ORC_NECKLACE); 
		MONSTERS.Add(20387, ORC_NECKLACE); 
		MONSTERS.Add(20388, ORC_NECKLACE); 
	}
	
	public Q00263_OrcSubjugation()
	{
		Id=263;
		addStartNpc(KAYLEEN);
		addTalkId(KAYLEEN);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(ORC_AMULET, ORC_NECKLACE);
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
			case "30346-04.htm":
			{
				if (qs.isCreated() && (player.getRace() == Race.DARK_ELF) && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					return evt;
				}
				break;
			}
			case "30346-07.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					return evt;
				}
				break;
			}
			case "30346-08.html":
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
			if (player.getRace() != Race.DARK_ELF)
			{
				return "30346-01.htm";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "30346-03.htm" : "30346-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		int[] itemIds = getRegisteredItemIds();
		if (!hasAtLeastOneQuestItem(player, itemIds))
		{
			return "30346-05.html";
		}
		
		long amulets = getQuestItemsCount(player, ORC_AMULET);
		long necklaces = getQuestItemsCount(player, ORC_NECKLACE);
		giveAdena(player, ((amulets * 20) + (necklaces * 30) + (((amulets + necklaces) >= 10) ? 1100 : 0)), true);
		takeItems(player, -1, itemIds);
		return "30346-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (getRandom(10) <= 4)
		{
			return;
		}
		
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, MONSTERS[npc.getId()], 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
