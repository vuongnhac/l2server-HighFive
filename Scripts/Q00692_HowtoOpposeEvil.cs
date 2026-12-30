#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00692_HowtoOpposeEvil : Quest
{
	
	private const int DILIOS = 32549;
	private const int KIRKLAN = 32550;
	
	
	private const int LEKONS_CERTIFICATE = 13857;
	private static readonly int[] QUEST_ITEMS =
	{
		13863,
		13864,
		13865,
		13866,
		13867,
		15535,
		15536
	};
	
	
	private const int MIN_LEVEL = 75;
	private const int BATCH_COUNT = 5;
	private const int ADENA_PER_ITEM = 600;
	
	
	private static readonly Dictionary<int, int[]> MONSTERS = new();
	static Q00692_HowtoOpposeEvil()
 {
		
		
		MONSTERS.Add(22509, new int[] { 13863, 983, 1 }); 
		MONSTERS.Add(22510, new int[] { 13863, 877, 1 }); 
		MONSTERS.Add(22511, new int[] { 13863, 895, 1 }); 
		MONSTERS.Add(22512, new int[] { 13863, 935, 1 }); 
		MONSTERS.Add(22513, new int[] { 13863, 952, 1 }); 
		MONSTERS.Add(22514, new int[] { 13863, 838, 1 }); 
		MONSTERS.Add(22515, new int[] { 13863, 773, 1 }); 
		MONSTERS.Add(22516, new int[] { 13863, 689, 1 }); 
		MONSTERS.Add(22517, new int[] { 13863, 610, 1 }); 
		MONSTERS.Add(22518, new int[] { 13863, 618, 1 }); 
		MONSTERS.Add(22519, new int[] { 13863, 682, 1 }); 
		MONSTERS.Add(22520, new int[] { 13863, 661, 1 }); 
		MONSTERS.Add(22521, new int[] { 13863, 652, 1 }); 
		MONSTERS.Add(22522, new int[] { 13863, 609, 1 }); 
		MONSTERS.Add(22524, new int[] { 13863, 672, 1 }); 
		MONSTERS.Add(22525, new int[] { 13863, 684, 1 }); 
		MONSTERS.Add(22526, new int[] { 13863, 691, 1 }); 
		MONSTERS.Add(22527, new int[] { 13863, 703, 1 }); 
		MONSTERS.Add(22528, new int[] { 13863, 872, 1 }); 
		MONSTERS.Add(22529, new int[] { 13863, 887, 1 }); 
		MONSTERS.Add(22530, new int[] { 13863, 696, 1 }); 
		MONSTERS.Add(22531, new int[] { 13863, 708, 1 }); 
		MONSTERS.Add(22532, new int[] { 13863, 658, 1 }); 
		MONSTERS.Add(22533, new int[] { 13863, 669, 1 }); 
		MONSTERS.Add(22534, new int[] { 13863, 627, 1 }); 
		MONSTERS.Add(22535, new int[] { 13863, 638, 1 }); 
		
		MONSTERS.Add(22536, new int[] { 13865, 742, 1 }); 
		MONSTERS.Add(22537, new int[] { 13865, 157, 1 }); 
		MONSTERS.Add(22538, new int[] { 13865, 215, 1 }); 
		MONSTERS.Add(22539, new int[] { 13865, 222, 1 }); 
		MONSTERS.Add(22540, new int[] { 13865, 188, 1 }); 
		MONSTERS.Add(22541, new int[] { 13865, 195, 1 }); 
		MONSTERS.Add(22542, new int[] { 13865, 445, 1 }); 
		MONSTERS.Add(22543, new int[] { 13865, 181, 1 }); 
		MONSTERS.Add(22544, new int[] { 13865, 198, 1 }); 
		MONSTERS.Add(22546, new int[] { 13865, 139, 1 }); 
		MONSTERS.Add(22547, new int[] { 13865, 223, 1 }); 
		MONSTERS.Add(22548, new int[] { 13865, 223, 1 }); 
		MONSTERS.Add(22549, new int[] { 13865, 223, 1 }); 
		MONSTERS.Add(22571, new int[] { 13865, 217, 2 }); 
		MONSTERS.Add(22572, new int[] { 13865, 856, 3 }); 
		MONSTERS.Add(22573, new int[] { 13865, 787, 1 }); 
		MONSTERS.Add(22574, new int[] { 13865, 665, 1 }); 
		MONSTERS.Add(22575, new int[] { 13865, 688, 1 }); 
		MONSTERS.Add(22576, new int[] { 13865, 296, 1 }); 
		MONSTERS.Add(22577, new int[] { 13865, 300, 1 }); 
		MONSTERS.Add(22578, new int[] { 13865, 342, 1 }); 
		MONSTERS.Add(22579, new int[] { 13865, 359, 1 }); 
		MONSTERS.Add(22580, new int[] { 13865, 234, 1 }); 
		MONSTERS.Add(22581, new int[] { 13865, 389, 1 }); 
		MONSTERS.Add(22582, new int[] { 13865, 389, 1 }); 
		MONSTERS.Add(22583, new int[] { 13865, 305, 1 }); 
		MONSTERS.Add(22584, new int[] { 13865, 315, 1 }); 
		MONSTERS.Add(22585, new int[] { 13865, 203, 1 }); 
		MONSTERS.Add(22586, new int[] { 13865, 898, 3 }); 
		MONSTERS.Add(22587, new int[] { 13865, 815, 1 }); 
		MONSTERS.Add(22588, new int[] { 13865, 612, 1 }); 
		MONSTERS.Add(22589, new int[] { 13865, 633, 1 }); 
		MONSTERS.Add(22591, new int[] { 13865, 185, 1 }); 
		MONSTERS.Add(22592, new int[] { 13865, 188, 1 }); 
		MONSTERS.Add(22593, new int[] { 13865, 205, 1 }); 
		MONSTERS.Add(22594, new int[] { 13865, 816, 1 }); 
		MONSTERS.Add(22595, new int[] { 13865, 839, 5 }); 
		MONSTERS.Add(22596, new int[] { 13865, 202, 1 }); 
		
		MONSTERS.Add(22746, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22747, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22748, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22749, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22750, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22751, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22752, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22753, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22754, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22755, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22756, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22757, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22758, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22759, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22760, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22761, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22762, new int[] { 15536, 165, 1 }); 
		MONSTERS.Add(22763, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22764, new int[] { 15536, 12, 1 }); 
		MONSTERS.Add(22765, new int[] { 15536, 12, 1}); 
		
	}
	
	public Q00692_HowtoOpposeEvil()
	{
		Id=692;
		addStartNpc(DILIOS);
		addTalkId(DILIOS, KIRKLAN);
		addKillId(MONSTERS.Keys.ToArray());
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
			case "32549-02.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				return evt;
			}
			case "32549-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32550-02.htm":
			case "32550-03.htm":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				return evt;
			}
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		if (evt.Equals("32550-04.htm"))
		{
			if (!qs.isCond(2))
			{
				return null;
			}
			
			qs.setCond(3, true);
			return evt;
		}
		
		if (!qs.isCond(3))
		{
			return null;
		}
		
		switch (evt)
		{
			case "32550-07.htm":
			{
				return tradeBatch(player, 13863, 13796) ? evt : "32550-08.htm";
			}
			case "32550-12.htm":
			{
				return tradeBatch(player, 13865, 13841) ? evt : "32550-13.htm";
			}
			case "32550-17.htm":
			{
				return tradeBatch(player, 15536, 15486) ? evt : "32550-18.htm";
			}
			case "32550-09.htm":
			{
				return sellStock(player, 13866) ? evt : "32550-10.htm";
			}
			case "32550-14.htm":
			{
				return sellStock(player, 13867) ? evt : "32550-15.htm";
			}
			case "32550-19.htm":
			{
				return sellStock(player, 15535) ? evt : "32550-20.htm";
			}
			case "32550-21.htm":
			{
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated() && (npc.getId() == DILIOS))
		{
			return player.getLevel() >= MIN_LEVEL ? "32549-01.htm" : "32549-00.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (npc.getId() == DILIOS)
		{
			if (qs.isCond(1) && hasQuestItems(player, LEKONS_CERTIFICATE))
			{
				takeItems(player, LEKONS_CERTIFICATE, -1);
				qs.setCond(2, true);
				return "32549-04.htm";
			}
			
			if (qs.isCond(1))
			{
				return "32549-03a.htm";
			}
			
			return qs.isCond(2) ? "32549-05.htm" : getNoQuestMsg(player);
		}
		
		if (qs.isCond(2))
		{
			return "32550-01.htm";
		}
		
		if (!qs.isCond(3))
		{
			return getNoQuestMsg(player);
		}
		
		
		return hasAtLeastOneQuestItem(player, QUEST_ITEMS) ? "32550-05.htm" : "32550-04.htm";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 3, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		int[] drop = MONSTERS[npc.getId()];
		if (getRandom(1000) >= drop[1])
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, drop[0], drop[2]);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	private bool tradeBatch(Player player, int itemId, int rewardId)
	{
		if (getQuestItemsCount(player, itemId) < BATCH_COUNT)
		{
			return false;
		}
		
		takeItems(player, itemId, BATCH_COUNT);
		giveItems(player, rewardId, 1);
		return true;
	}
	
	
	private bool sellStock(Player player, int itemId)
	{
		long count = getQuestItemsCount(player, itemId);
		if (count == 0)
		{
			return false;
		}
		
		takeItems(player, itemId, -1);
		giveAdena(player, count * ADENA_PER_ITEM, true);
		return true;
	}
}
