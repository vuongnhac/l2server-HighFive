#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00905_RefinedDragonBlood : Quest
{
	
	private static readonly int[] SEPARATED_SOULS =
	{
		32864,
		32865,
		32866,
		32867,
		32868,
		32869,
		32870,
		32891
	};
	
	
	private const int UNREFINED_RED_DRAGON_BLOOD = 21913;
	private const int UNREFINED_BLUE_DRAGON_BLOOD = 21914;
	private const int REFINED_RED_DRAGON_BLOOD = 21903;
	private const int REFINED_BLUE_DRAGON_BLOOD = 21904;
	
	
	
	private static readonly Dictionary<int, int[]> MONSTERS = new();
	
	static Q00905_RefinedDragonBlood()
 {
		MONSTERS.Add(22844, new int[]{UNREFINED_BLUE_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22845, new int[]{UNREFINED_BLUE_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22846, new int[]{UNREFINED_BLUE_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22848, new int[]{UNREFINED_RED_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22849, new int[]{UNREFINED_RED_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22850, new int[]{UNREFINED_RED_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22851, new int[]{UNREFINED_RED_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22852, new int[]{UNREFINED_BLUE_DRAGON_BLOOD, 20, 0}); 
		MONSTERS.Add(22853, new int[]{UNREFINED_BLUE_DRAGON_BLOOD, 30, 1500}); 
	}
	
	
	
	private const int MIN_LEVEL = 83;
	private const int DRAGON_BLOOD_COUNT = 10;
	
	public Q00905_RefinedDragonBlood()
	{
		Id=905;
		addStartNpc(SEPARATED_SOULS);
		addTalkId(SEPARATED_SOULS);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(UNREFINED_RED_DRAGON_BLOOD, UNREFINED_BLUE_DRAGON_BLOOD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		switch (evt)
		{
			case "32864-04.htm":
			{
				return qs.isCreated() ? evt : null;
			}
			case "32864-05.htm":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32864-09.html":
			case "32864-10.html":
			{
				return qs.isCond(2) ? evt : null;
			}
			case "32864-11.html":
			{
				return refineBlood(qs, REFINED_RED_DRAGON_BLOOD, evt);
			}
			case "32864-12.html":
			{
				return refineBlood(qs, REFINED_BLUE_DRAGON_BLOOD, evt);
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCompleted())
		{
			if (!qs.isNowAvailable())
			{
				return "32864-03.html";
			}
			
			qs.setState(Phase.CREATED);
		}
		
		if (qs.isCreated())
		{
			return player.getLevel() < MIN_LEVEL ? "32864-02.html" : "32864-01.htm";
		}
		
		if (qs.isCond(1))
		{
			return "32864-06.html";
		}
		
		if (!qs.isCond(2))
		{
			return getNoQuestMsg(player);
		}
		
		
		if (qs.isSet("wait"))
		{
			return "32864-08.html";
		}
		
		qs.set("wait", 1);
		return "32864-07.html";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		int[] drop = MONSTERS[npc.getId()];
		if ((drop[2] > 0) && !LocationUtil.checkIfInRange(drop[2], npc, player, true))
		{
			return;
		}
		
		if ((getRandom(100) >= drop[1]) || (getQuestItemsCount(player, drop[0]) >= DRAGON_BLOOD_COUNT))
		{
			return;
		}
		
		giveItems(player, drop[0], 1);
		if ((getQuestItemsCount(player, UNREFINED_RED_DRAGON_BLOOD) >= DRAGON_BLOOD_COUNT) && (getQuestItemsCount(player, UNREFINED_BLUE_DRAGON_BLOOD) >= DRAGON_BLOOD_COUNT))
		{
			qs.setCond(2, true);
			return;
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
	
	private string refineBlood(QuestState qs, int itemId, string page)
	{
		if (!qs.isCond(2))
		{
			return null;
		}
		
		Player player = qs.getPlayer();
		giveItems(player, itemId, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		qs.exitQuest(QuestFinishType.DAILY, true);
		return page;
	}
}
