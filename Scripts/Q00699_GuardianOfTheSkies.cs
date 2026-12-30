#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00699_GuardianOfTheSkies : Quest
{
	
	private const int LEKON = 32557;
	
	
	private const int VALDSTONE = 25623;
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00699_GuardianOfTheSkies()
 {
		MONSTERS.Add(22614, 840); 
		MONSTERS.Add(22615, 857); 
		MONSTERS.Add(25633, 719); 
	}
	
	
	private const int VULTURES_GOLDEN_FEATHER = 13871;
	
	
	private const int MIN_LEVEL = 75;
	private const int VULTURES_GOLDEN_FEATHER_ADENA = 1500;
	private const int BONUS = 8335;
	private const int BONUS_COUNT = 10;
	
	public Q00699_GuardianOfTheSkies()
	{
		Id=699;
		addStartNpc(LEKON);
		addTalkId(LEKON);
		addKillId(VALDSTONE);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(VULTURES_GOLDEN_FEATHER);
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
			case "32557-03.htm":
			{
				return qs.isCreated() && canStart(player) ? evt : null;
			}
			case "32557-04.htm":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32557-08.html":
			{
				return qs.isCond(1) ? evt : null;
			}
			case "32557-09.html":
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
			return canStart(player) ? "32557-01.htm" : "32557-02.htm";
		}
		
		if (!qs.isCond(1))
		{
			return getNoQuestMsg(player);
		}
		
		long feathers = getQuestItemsCount(player, VULTURES_GOLDEN_FEATHER);
		if (feathers < 1)
		{
			return "32557-05.html";
		}
		
		bool bonus = feathers >= BONUS_COUNT;
		giveAdena(player, (feathers * VULTURES_GOLDEN_FEATHER_ADENA) + (bonus ? BONUS : 0), true);
		takeItems(player, VULTURES_GOLDEN_FEATHER, -1);
		return bonus ? "32557-07.html" : "32557-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		int npcId = npc.getId();
		if (npcId != VALDSTONE)
		{
			QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
			if ((qs != null) && (getRandom(1000) < MONSTERS[npcId]))
			{
				Player winner = qs.getPlayer();
				giveItems(winner, VULTURES_GOLDEN_FEATHER, 1);
				winner.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
			
			return;
		}
		
		
		Party party = killer.getParty();
		if (party == null)
		{
			rewardFeathers(killer, npc);
			return;
		}
		
		foreach (Player member in party.getMembers())
		{
			rewardFeathers(member, npc);
		}
	}
	
	private void rewardFeathers(Player player, Npc npc)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		int chance = getRandom(1000);
		int amount;
		if (chance < 215)
		{
			amount = getRandom(10) + 90;
		}
		else if (chance < 446)
		{
			amount = getRandom(10) + 80;
		}
		else if (chance < 715)
		{
			amount = getRandom(10) + 70;
		}
		else
		{
			amount = getRandom(10) + 60;
		}
		
		giveItems(player, VULTURES_GOLDEN_FEATHER, amount);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10273_GoodDayToFly");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
