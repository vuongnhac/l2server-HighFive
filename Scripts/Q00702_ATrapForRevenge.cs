#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00702_ATrapForRevenge : Quest
{
	
	private const int PLENOS = 32563;
	private const int LEKON = 32557;
	private const int TENIUS = 32555;
	
	
	private const int MUTANT_DRAKE_WING = 25626;
	
	
	private static readonly Dictionary<int, int[]> DRAKES = new();
	
	static Q00702_ATrapForRevenge()
 {
		DRAKES.Add(22612, new int[]{413, 2, 1}); 
		DRAKES.Add(22613, new int[]{440, 2, 1}); 
		DRAKES.Add(25632, new int[]{996, 1, 0}); 
		DRAKES.Add(22610, new int[]{485, 2, 1}); 
		DRAKES.Add(22611, new int[]{451, 2, 1}); 
		DRAKES.Add(25631, new int[]{485, 2, 1}); 
	}
	
	
	private static readonly int[][] MUTANT_HORNS =
	{
		new int[] { 708, 2,  1 }, new int[] { 978, 3,  3 }, new int[] { 994, 4,  6 }, new int[] { 998, 4, 10 }, new int[] { 1000, 5, 14 }
	};
	
	
	private static readonly int[][] HORN_PRIZES =
	{
		new int[] { 210 },
		new int[] { 340, 9628 },
		new int[] { 470, 9629 },
		new int[] { 600, 9630 },
		new int[] { 720, 9628, 9629 },
		new int[] { 840, 9629, 9630 },
		new int[] { 960, 9628, 9630 },
		new int[] { 1000, 9628, 9629, 9630 }
	};
	
	
	
	private const int DRAKES_FLESH = 13877;
	private const int ROTTEN_BLOOD = 13878;
	private const int BAIT_FOR_DRAKES = 13879;
	private const int VARIANT_DRAKE_WING_HORNS = 13880;
	private const int EXTRACTED_RED_STAR_STONE = 14009;
	
	
	private const int MIN_LEVEL = 78;
	private const int DRAKES_FLESH_ADENA = 100;
	private const int VARIANT_DRAKE_WING_HORNS_ADENA = 200000;
	private const int BAIT_INGREDIENT_COUNT = 100;
	
	public Q00702_ATrapForRevenge()
	{
		Id=702;
		addStartNpc(PLENOS);
		addTalkId(PLENOS, LEKON, TENIUS);
		addKillId(MUTANT_DRAKE_WING);
		addKillId(DRAKES.Keys.ToArray());
		registerQuestItems(DRAKES_FLESH, ROTTEN_BLOOD, BAIT_FOR_DRAKES, VARIANT_DRAKE_WING_HORNS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		
		bool briefing = evt.Equals("32563-03.htm");
		if (briefing || evt.Equals("32563-04.htm"))
		{
			if (!qs.isCreated() || !canStart(player))
			{
				return null;
			}
			
			if (!briefing)
			{
				qs.startQuest();
			}
			
			return evt;
		}
		
		
		bool pitch = evt.Equals("32555-02.html");
		if (pitch || evt.Equals("32555-03.html"))
		{
			if (!qs.isCond(1))
			{
				return null;
			}
			
			if (!pitch)
			{
				qs.setCond(2, true);
			}
			
			return evt;
		}
		
		
		if (!qs.isCond(2))
		{
			return null;
		}
		
		switch (evt)
		{
			case "32563-07.html":
			{
				return hasQuestItems(player, DRAKES_FLESH) ? "32563-08.html" : evt;
			}
			case "32563-09.html":
			{
				long flesh = getQuestItemsCount(player, DRAKES_FLESH);
				if (flesh < 1)
				{
					return null;
				}
				
				giveAdena(player, flesh * DRAKES_FLESH_ADENA, false);
				takeItems(player, DRAKES_FLESH, -1);
				return evt;
			}
			case "32563-11.html":
			{
				long horns = getQuestItemsCount(player, VARIANT_DRAKE_WING_HORNS);
				if (horns < 1)
				{
					return evt;
				}
				
				giveAdena(player, horns * VARIANT_DRAKE_WING_HORNS_ADENA, false);
				takeItems(player, VARIANT_DRAKE_WING_HORNS, -1);
				return "32563-12.html";
			}
			case "32563-14.html":
			case "32555-05.html":
			{
				qs.exitQuest(true, true);
				return evt;
			}
			case "32557-03.html":
			{
				bool blood = hasQuestItems(player, ROTTEN_BLOOD);
				if (getQuestItemsCount(player, EXTRACTED_RED_STAR_STONE) < BAIT_INGREDIENT_COUNT)
				{
					return blood ? "32557-04.html" : evt;
				}
				
				if (!blood)
				{
					return "32557-05.html";
				}
				
				giveItems(player, BAIT_FOR_DRAKES, 1);
				takeItems(player, ROTTEN_BLOOD, -1);
				takeItems(player, EXTRACTED_RED_STAR_STONE, BAIT_INGREDIENT_COUNT);
				return "32557-06.html";
			}
			case "32555-06.html":
			{
				return getQuestItemsCount(player, DRAKES_FLESH) < BAIT_INGREDIENT_COUNT ? evt : "32555-07.html";
			}
			case "32555-08.html":
			{
				if (getQuestItemsCount(player, DRAKES_FLESH) < BAIT_INGREDIENT_COUNT)
				{
					return null;
				}
				
				giveItems(player, ROTTEN_BLOOD, 1);
				takeItems(player, DRAKES_FLESH, BAIT_INGREDIENT_COUNT);
				return evt;
			}
			case "32555-10.html":
			{
				return hasQuestItems(player, VARIANT_DRAKE_WING_HORNS) ? "32555-11.html" : evt;
			}
			case "32555-15.html":
			{
				return hasQuestItems(player, VARIANT_DRAKE_WING_HORNS) ? gambleHorn(player) : null;
			}
			case "32563-10.html":
			{
				return hasQuestItems(player, DRAKES_FLESH) ? evt : null;
			}
			case "32555-09.html":
			{
				return getQuestItemsCount(player, DRAKES_FLESH) < BAIT_INGREDIENT_COUNT ? null : evt;
			}
			case "32555-12.html":
			case "32555-13.html":
			case "32555-14.html":
			{
				return hasQuestItems(player, VARIANT_DRAKE_WING_HORNS) ? evt : null;
			}
			case "32563-13.html":
			{
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		if (qs.isCreated())
		{
			if (npcId != PLENOS)
			{
				return getNoQuestMsg(player);
			}
			
			return canStart(player) ? "32563-01.htm" : "32563-02.htm";
		}
		
		bool hunting = qs.isCond(2);
		if (!qs.isCond(1) && !hunting)
		{
			return getNoQuestMsg(player);
		}
		
		switch (npcId)
		{
			case PLENOS:
			{
				return hunting ? "32563-06.html" : "32563-05.html";
			}
			case LEKON:
			{
				return hunting ? "32557-02.html" : "32557-01.html";
			}
			case TENIUS:
			{
				return hunting ? "32555-04.html" : "32555-01.html";
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		int npcId = npc.getId();
		if (npcId == MUTANT_DRAKE_WING)
		{
			Party party = killer.getParty();
			if (party == null)
			{
				rewardHorns(killer, npc);
				return;
			}
			
			foreach (Player member in party.getMembers())
			{
				rewardHorns(member, npc);
			}
			
			return;
		}
		
		
		QuestState qs = getRandomPartyMemberState(killer, 2, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		int[] drop = DRAKES[npcId];
		int count = getRandom(1000) < drop[0] ? drop[1] : drop[2];
		if (count < 1)
		{
			return;
		}
		
		Player winner = qs.getPlayer();
		giveItems(winner, DRAKES_FLESH, count);
		winner.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private void rewardHorns(Player player, Npc npc)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(2) || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		int roll = getRandom(1000);
		foreach (int[] rung in MUTANT_HORNS)
		{
			if (roll < rung[0])
			{
				giveItems(player, VARIANT_DRAKE_WING_HORNS, getRandom(rung[1]) + rung[2]);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				return;
			}
		}
	}
	
	private string gambleHorn(Player player)
	{
		
		bool rich = getRandom(1000) >= 500;
		int roll = getRandom(1000);
		giveAdena(player, getRandom(49917) + (rich ? 125000 : 25000), false);
		foreach (int[] prize in HORN_PRIZES)
		{
			if (roll < prize[0])
			{
				for (int i = 1; i < prize.Length; i++)
				{
					giveItems(player, prize[i], getRandom(3) + 1);
				}
				
				break;
			}
		}
		
		takeItems(player, VARIANT_DRAKE_WING_HORNS, 1);
		if (roll < 600)
		{
			return rich ? "32555-16.html" : "32555-18.html";
		}
		
		return rich ? "32555-15.html" : "32555-17.html";
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10273_GoodDayToFly");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
