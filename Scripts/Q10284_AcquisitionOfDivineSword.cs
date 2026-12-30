#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10284_AcquisitionOfDivineSword : Quest
{
	
	private const int RAFFORTY = 32020;
	private const int KRUN = 32653;
	private const int TARUN = 32654;
	private const int JINIA = 32760;
	
	
	private const int COLD_RESISTANCE_POTION = 15514;
	
	
	private static readonly Location EXIT_LOC = new Location(113793, -109342, -845, 0);
	
	
	private static readonly string[] TOLD =
	{
		"", 
		"a", 
		"b", 
		"f", 
		"c", 
		"e", 
		"d", 
		"g" 
	};
	
	public Q10284_AcquisitionOfDivineSword()
	{
		Id=10284;
		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY, JINIA, TARUN, KRUN);
		registerQuestItems(COLD_RESISTANCE_POTION);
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
			case "32020-02.html":
			{
				if (!qs.isCreated() || !canStart(player))
				{
					return null;
				}
				
				qs.startQuest();
				qs.setMemoState(1);
				return evt;
			}
			case "32020-03.html":
			case "32760-02a.html":
			case "32760-02b.html":
			case "32760-03a.html":
			case "32760-03b.html":
			case "32760-04a.html":
			case "32760-04b.html":
			{
				return qs.isMemoState(1) ? evt : null;
			}
			case "32760-02c.html":
			{
				return heard(qs, "ex1", evt);
			}
			case "32760-03c.html":
			{
				return heard(qs, "ex2", evt);
			}
			case "32760-04c.html":
			{
				return heard(qs, "ex3", evt);
			}
			case "another_story":
			{
				if (!qs.isMemoState(1))
				{
					return null;
				}
				
				int told = story(qs);
				return told == 0 ? null : "32760-05" + TOLD[told] + ".html";
			}
			case "32760-06.html":
			{
				return (qs.isMemoState(1) && (story(qs) == 7)) ? evt : null;
			}
			case "32760-07.html":
			{
				if (!qs.isMemoState(1) || (story(qs) != 7))
				{
					return null;
				}
				
				qs.unset("ex1");
				qs.unset("ex2");
				qs.unset("ex3");
				qs.setCond(3, true);
				qs.setMemoState(2);
				
				Instance world = player.getInstanceWorld();
				if (world != null)
				{
					world.finishInstance(0);
				}
				
				return evt;
			}
			case "exit_instance":
			{
				if (qs.isMemoState(2))
				{
					player.teleToLocation(EXIT_LOC, 0);
				}
				
				return null;
			}
			case "32654-02.html":
			case "32654-03.html":
			case "32653-02.html":
			case "32653-03.html":
			{
				return qs.isMemoState(2) ? evt : null;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		if (qs.isCompleted())
		{
			return npcId == RAFFORTY ? "32020-05.html" : getNoQuestMsg(player);
		}
		
		if (qs.isCreated())
		{
			if (npcId != RAFFORTY)
			{
				return getNoQuestMsg(player);
			}
			
			return canStart(player) ? "32020-01.htm" : "32020-04.html";
		}
		
		switch (npcId)
		{
			case RAFFORTY:
			{
				if (qs.isMemoState(1))
				{
					return "32020-06.html";
				}
				
				return qs.isMemoState(2) ? "32020-07.html" : getNoQuestMsg(player);
			}
			case JINIA:
			{
				if (!qs.isMemoState(1))
				{
					return getNoQuestMsg(player);
				}
				
				return "32760-01" + TOLD[story(qs)] + ".html";
			}
			case KRUN:
			{
				return mineGuard(qs, player, "32653-01.html", "32653-04.html");
			}
			case TARUN:
			{
				return mineGuard(qs, player, "32654-01.html", "32654-04.html");
			}
		}
		
		return getNoQuestMsg(player);
	}
	
	private string mineGuard(QuestState qs, Player player, string directions, string reward)
	{
		if (qs.isMemoState(2))
		{
			return directions;
		}
		
		if (!qs.isMemoState(3))
		{
			return getNoQuestMsg(player);
		}
		
		giveAdena(player, 296425, true);
		addExpAndSp(player, 921805, 82230);
		qs.exitQuest(false, true);
		return reward;
	}
	
	private static string heard(QuestState qs, string tale, string page)
	{
		if (!qs.isMemoState(1))
		{
			return null;
		}
		
		qs.set(tale, 1);
		return page;
	}
	
	
	private static int story(QuestState qs)
	{
		return qs.getInt("ex1") + (qs.getInt("ex2") * 2) + (qs.getInt("ex3") * 4);
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10283_RequestOfIceMerchant");
		return (player.getLevel() >= 82) && (previous != null) && previous.isCompleted();
	}
}
