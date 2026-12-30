#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00289_NoMoreSoupForYou : Quest
{
	
	public const int STAN = 30200;
	
	
	public const int SOUP = 15712;
	
	
	public const int RATE = 5;
	
	private static readonly int[] MOBS =
	{
		18908,
		22779,
		22786,
		22787,
		22788
	};
	
	private static readonly int[][] WEAPONS =
	{
		
		new int[] { 10377, 1 },
		new int[] { 10401, 1 },
		new int[] { 10401, 2 },
		new int[] { 10401, 3 },
		new int[] { 10401, 4 },
		new int[] { 10401, 5 },
		new int[] { 10401, 6 }
		
	};
	
	private static readonly int[][] ARMORS =
	{
		
		new int[] { 15812, 1 },
		new int[] { 15813, 1 },
		new int[] { 15814, 1 },
		new int[] { 15791, 1 },
		new int[] { 15787, 1 },
		new int[] { 15784, 1 },
		new int[] { 15781, 1 },
		new int[] { 15778, 1 },
		new int[] { 15775, 1 },
		new int[] { 15774, 5 },
		new int[] { 15773, 5 },
		new int[] { 15772, 5 },
		new int[] { 15693, 5 },
		new int[] { 15657, 5 },
		new int[] { 15654, 5 },
		new int[] { 15651, 5 },
		new int[] { 15648, 5 },
		new int[] { 15645, 5 }
		
	};
	
	public Q00289_NoMoreSoupForYou()
	{
		Id=289;
		addStartNpc(STAN);
		addTalkId(STAN);
		addKillId(MOBS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return htmltext;
		}
		
		int b = getRandom(18);
		int c = getRandom(7);
		if (npc.getId() == STAN)
		{
			if (evt.equalsIgnoreCase("30200-03.htm"))
			{
				qs.startQuest();
			}
			else if (evt.equalsIgnoreCase("30200-05.htm"))
			{
				if (getQuestItemsCount(player, SOUP) >= 500)
				{
					giveItems(player, WEAPONS[c][0], WEAPONS[c][1]);
					takeItems(player, SOUP, 500);
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					htmltext = "30200-04.htm";
				}
				else
				{
					htmltext = "30200-07.htm";
				}
			}
			else if (evt.equalsIgnoreCase("30200-06.htm"))
			{
				if (getQuestItemsCount(player, SOUP) >= 100)
				{
					giveItems(player, ARMORS[b][0], ARMORS[b][1]);
					takeItems(player, SOUP, 100);
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					htmltext = "30200-04.htm";
				}
				else
				{
					htmltext = "30200-07.htm";
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || (qs.getState() != Phase.STARTED))
		{
			return;
		}
		
		int npcId = npc.getId();
		if (MOBS.Contains(npcId))
		{
			giveItems(player, SOUP, 1 * RATE);
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == STAN)
		{
			switch (qs.getState())
			{
				case Phase.CREATED:
				{
					QuestState prev = player.getQuestState("Q00252_ItSmellsDelicious");
					htmltext = ((prev != null) && prev.isCompleted() && (player.getLevel() >= 82)) ? "30200-01.htm" : "30200-00.htm";
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						htmltext = (getQuestItemsCount(player, SOUP) >= 100) ? "30200-04.htm" : "30200-03.htm";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
}
