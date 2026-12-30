#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00701_ProofOfExistence : Quest
{
	
	private const int ARTIUS = 32559;
	
	
	private const int DEADMANS_REMAINS = 13875;
	private const int BANSHEE_QUEENS_EYE = 13876;
	
	
	private const int ENIRA = 25625;
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00701_ProofOfExistence()
 {
		MOBS.Add(22606, 518); 
		MOBS.Add(22607, 858); 
		MOBS.Add(22608, 482); 
		MOBS.Add(22609, 466); 
		MOBS.Add(25629, 735); 
		MOBS.Add(25630, 391); 
	}
	
	
	private static readonly int[][] ENIRA_EYES =
	{
		
		new int[] { 708, 2,  1 }, new int[] { 978, 3,  3 }, new int[] { 994, 4,  6 }, new int[] { 998, 4, 10 }, new int[] { 1000, 5, 14 }
		
	};
	
	
	private const int MIN_LEVEL = 78;
	private const int DEADMANS_REMAINS_ADENA = 2500;
	private const int BANSHEE_QUEENS_EYE_ADENA = 50000;
	private const int BONUS = 23835;
	
	public Q00701_ProofOfExistence()
	{
		Id=701;
		addStartNpc(ARTIUS);
		addTalkId(ARTIUS);
		addKillId(MOBS.Keys.ToArray());
		addKillId(ENIRA);
		registerQuestItems(DEADMANS_REMAINS, BANSHEE_QUEENS_EYE);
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
			case "32559-03.htm":
			{
				return qs.isCreated() && canStart(player) ? evt : null;
			}
			case "32559-04.htm":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32559-08.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "32559-09.html":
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
			return canStart(player) ? "32559-01.htm" : "32559-02.htm";
		}
		
		if (!qs.isCond(1))
		{
			return getNoQuestMsg(player);
		}
		
		long remains = getQuestItemsCount(player, DEADMANS_REMAINS);
		if (hasQuestItems(player, BANSHEE_QUEENS_EYE))
		{
			giveAdena(player, (remains * DEADMANS_REMAINS_ADENA) + (getQuestItemsCount(player, BANSHEE_QUEENS_EYE) * BANSHEE_QUEENS_EYE_ADENA) + BONUS, true);
			takeItems(player, -1, BANSHEE_QUEENS_EYE, DEADMANS_REMAINS);
			return "32559-07.html";
		}
		
		if (remains < 1)
		{
			return "32559-05.html";
		}
		
		giveAdena(player, remains * DEADMANS_REMAINS_ADENA, true);
		takeItems(player, DEADMANS_REMAINS, -1);
		return "32559-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		int npcId = npc.getId();
		if (npcId == ENIRA)
		{
			Party party = killer.getParty();
			if (party == null)
			{
				rewardEye(killer, npc);
				return;
			}
			
			foreach (Player member in party.getMembers())
			{
				rewardEye(member, npc);
			}
			
			return;
		}
		
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if ((qs == null) || (getRandom(1000) >= MOBS[npcId]))
		{
			return;
		}
		
		Player winner = qs.getPlayer();
		giveItems(winner, DEADMANS_REMAINS, 1);
		winner.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private void rewardEye(Player player, Npc npc)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		int roll = getRandom(1000);
		foreach (int[] rung in ENIRA_EYES)
		{
			if (roll < rung[0])
			{
				giveItems(player, BANSHEE_QUEENS_EYE, getRandom(rung[1]) + rung[2]);
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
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
