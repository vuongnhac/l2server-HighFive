#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00700_CursedLife : Quest
{
	
	private const int ORBYU = 32560;
	
	
	private const int ROK = 25624;
	
	
	private const int SWALLOWED_BONES = 13874;
	private const int SWALLOWED_STERNUM = 13873;
	private const int SWALLOWED_SKULL = 13872;
	
	
	private static readonly int[] BIRD_DROPS =
	{
		SWALLOWED_SKULL,
		SWALLOWED_STERNUM,
		SWALLOWED_BONES
	};
	
	private static readonly Dictionary<int, int[]> MONSTERS = new();
	
	static Q00700_CursedLife()
 {
		MONSTERS.Add(22602, new int[]{15, 139, 965}); 
		MONSTERS.Add(22603, new int[]{15, 143, 999}); 
		MONSTERS.Add(25627, new int[]{14, 125, 993}); 
		MONSTERS.Add(22604, new int[]{ 5,  94, 994}); 
		MONSTERS.Add(22605, new int[]{ 5,  99, 993}); 
		MONSTERS.Add(25628, new int[]{ 3,  73, 991}); 
	}
	
	
	private static readonly int[][] ROK_SKULLS =
	{
		new int[] { 700,  1,  1 }, new int[] { 885,  1,  2 }, new int[] { 949,  1,  3 }, new int[] { 966,  5,  4 }, new int[] { 985,  9,  4 },
		new int[] { 993,  7, 13 }, new int[] { 997, 15,  9 }, new int[] { 999, 23, 53 }, new int[] { 1000, 49, 76 }
	};
	
	private static readonly int[][] ROK_STERNUMS =
	{
		new int[] { 520,  1,  1 }, new int[] { 771,  1,  2 }, new int[] { 836,  1,  3 }, new int[] { 985,  2,  4 }, new int[] { 995,  4,  5 },
		new int[] { 1000,  8,  6 }
	};
	
	private static readonly int[][] ROK_BONES =
	{
		new int[] { 185,  2,  1 }, new int[] { 370,  6,  2 }, new int[] { 570,  6,  7 }, new int[] { 850,  6, 12 }, new int[] { 1000,  6, 17 }
	};
	
	
	
	private const int MIN_LEVEL = 75;
	private const int SWALLOWED_BONES_ADENA = 500;
	private const int SWALLOWED_STERNUM_ADENA = 5000;
	private const int SWALLOWED_SKULL_ADENA = 50000;
	private const int BONUS = 16670;
	private const int BONUS_COUNT = 10;
	
	public Q00700_CursedLife()
	{
		Id=700;
		addStartNpc(ORBYU);
		addTalkId(ORBYU);
		addKillId(ROK);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(SWALLOWED_BONES, SWALLOWED_STERNUM, SWALLOWED_SKULL);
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
			case "32560-02.htm":
			{
				return qs.isCreated() && canStart(player) ? evt : "32560-03.htm";
			}
			case "32560-04.htm":
			{
				return qs.isCreated() && canStart(player) ? evt : null;
			}
			case "32560-05.htm":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32560-09.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "32560-10.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.exitQuest(true, true);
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
			return "32560-01.htm";
		}
		
		if (!qs.isCond(1))
		{
			return getNoQuestMsg(player);
		}
		
		long bones = getQuestItemsCount(player, SWALLOWED_BONES);
		long sternums = getQuestItemsCount(player, SWALLOWED_STERNUM);
		long skulls = getQuestItemsCount(player, SWALLOWED_SKULL);
		long sum = bones + sternums + skulls;
		if (sum < 1)
		{
			return "32560-06.html";
		}
		
		bool bonus = sum >= BONUS_COUNT;
		giveAdena(player, (bones * SWALLOWED_BONES_ADENA) + (sternums * SWALLOWED_STERNUM_ADENA) + (skulls * SWALLOWED_SKULL_ADENA) + (bonus ? BONUS : 0), true);
		takeItems(player, -1, SWALLOWED_BONES, SWALLOWED_STERNUM, SWALLOWED_SKULL);
		return bonus ? "32560-08.html" : "32560-07.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		int npcId = npc.getId();
		if (npcId == ROK)
		{
			Party party = killer.getParty();
			if (party == null)
			{
				rewardBones(killer, npc);
				return;
			}
			
			foreach (Player member in party.getMembers())
			{
				rewardBones(member, npc);
			}
			
			return;
		}
		
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		int[] chances = MONSTERS[npcId];
		int roll = getRandom(1000);
		for (int i = 0; i < chances.Length; i++)
		{
			if (roll < chances[i])
			{
				Player winner = qs.getPlayer();
				giveItems(winner, BIRD_DROPS[i], 1);
				winner.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				return;
			}
		}
	}
	
	private void rewardBones(Player player, Npc npc)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		giveLadderDrop(player, SWALLOWED_SKULL, ROK_SKULLS);
		giveLadderDrop(player, SWALLOWED_STERNUM, ROK_STERNUMS);
		giveLadderDrop(player, SWALLOWED_BONES, ROK_BONES);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private void giveLadderDrop(Player player, int itemId, int[][] ladder)
	{
		int roll = getRandom(1000);
		foreach (int[] rung in ladder)
		{
			if (roll < rung[0])
			{
				giveItems(player, itemId, getRandom(rung[1]) + rung[2]);
				return;
			}
		}
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10273_GoodDayToFly");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
