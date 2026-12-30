#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10292_SevenSignsGirlOfDoubt : Quest
{
	
	private const int HARDIN = 30832;
	private const int WOOD = 32593;
	private const int FRANZ = 32597;
	private const int ELCADIA = 32784;
	
	
	private static readonly ItemHolder ELCADIAS_MARK = new ItemHolder(17226, 10);
	
	
	private const int MIN_LEVEL = 81;
	
	
	private const string I_QUEST1 = "I_QUEST1";
	
	
	private const int CREATURE_OF_THE_DUSK1 = 27422;
	private const int CREATURE_OF_THE_DUSK2 = 27424;
	private static readonly int[] MOBS =
	{
		22801, 
		22802, 
		22803, 
		22804, 
		22805, 
		22806, 
	};
	
	public Q10292_SevenSignsGirlOfDoubt()
	{
		Id=10292;
		addStartNpc(WOOD);
		addSpawnId(ELCADIA);
		addTalkId(WOOD, FRANZ, ELCADIA, HARDIN);
		addKillId(MOBS);
		addKillId(CREATURE_OF_THE_DUSK1, CREATURE_OF_THE_DUSK2);
		registerQuestItems(ELCADIAS_MARK.getId());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "32593-02.htm":
			case "32593-04.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					htmltext = evt;
				}
				break;
			}
			case "32593-03.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "32597-02.html":
			case "32597-04.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32597-03.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "32784-02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "32784-03.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "32784-05.html":
			{
				if (qs.isMemoState(4))
				{
					htmltext = evt;
				}
				break;
			}
			case "32784-06.html":
			{
				if (qs.isMemoState(4))
				{
					qs.setMemoState(5);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "SPAWN":
			{
				if (!qs.isMemoState(5))
				{
					break;
				}
				
				Npc variables = npc.getVariables();
				if (variables.getBoolean(I_QUEST1, false))
				{
					htmltext = "32784-07.html";
					break;
				}
				
				qs.set("killCount", 0);
				variables.set(I_QUEST1, true);
				
				int instanceId = player.getInstanceId();
				addSpawn(CREATURE_OF_THE_DUSK1, 89440, -238016, -9632, getRandom(360), false, 0, false, instanceId);
				addSpawn(CREATURE_OF_THE_DUSK2, 89524, -238131, -9632, getRandom(360), false, 0, false, instanceId);
				break;
			}
			case "32784-11.html":
			case "32784-12.html":
			{
				if (qs.isMemoState(6))
				{
					htmltext = evt;
				}
				break;
			}
			case "32784-13.html":
			{
				if (qs.isMemoState(6))
				{
					qs.setMemoState(7);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "30832-02.html":
			{
				if (qs.isMemoState(7))
				{
					qs.setMemoState(8);
					qs.setCond(8, true);
					htmltext = evt;
				}
				break;
			}
			case "30832-03.html":
			{
				if (qs.isMemoState(8))
				{
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		if (MOBS.Contains(npc.getId()))
		{
			if (giveItemRandomly(qs.getPlayer(), npc, ELCADIAS_MARK.getId(), 1, ELCADIAS_MARK.getCount(), 0.7, true) && qs.isMemoState(3))
			{
				qs.setCond(4, true);
			}
			
			return;
		}
		
		
		int killCount = qs.getInt("killCount") + 1;
		qs.set("killCount", killCount);
		if (killCount == 2)
		{
			qs.setMemoState(6);
			qs.setCond(6);
		}
	}
	
	
	public override void onSpawn(Npc npc)
	{
		npc.getVariables().set(I_QUEST1, false);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCompleted())
		{
			if (npc.getId() == WOOD)
			{
				htmltext = "32593-05.html";
			}
		}
		else if (qs.isCreated())
		{
			htmltext = canStart(player) ? "32593-01.htm" : "32593-06.htm";
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case WOOD:
				{
					if (qs.isMemoState(1) || qs.isMemoState(3))
					{
						htmltext = "32593-07.html";
					}
					break;
				}
				case FRANZ:
				{
					int memoState = qs.getMemoState();
					if (memoState == 1)
					{
						htmltext = "32597-01.html";
					}
					else if ((memoState >= 2) && (memoState < 7))
					{
						htmltext = "32597-05.html";
					}
					else if (memoState == 7)
					{
						htmltext = "32597-06.html";
					}
					break;
				}
				case ELCADIA:
				{
					switch (qs.getMemoState())
					{
						case 2:
						{
							htmltext = "32784-01.html";
							break;
						}
						case 3:
						{
							if (!hasItem(player, ELCADIAS_MARK))
							{
								htmltext = "32784-03.html";
							}
							else
							{
								takeItem(player, ELCADIAS_MARK);
								qs.setMemoState(4);
								qs.setCond(4, true);
								htmltext = "32784-04.html";
							}
							break;
						}
						case 4:
						{
							htmltext = "32784-08.html";
							break;
						}
						case 5:
						{
							htmltext = "32784-09.html";
							break;
						}
						case 6:
						{
							htmltext = "32784-10.html";
							break;
						}
						case 7:
						{
							htmltext = "32784-14.html";
							break;
						}
						case 8:
						{
							if (player.isSubClassActive())
							{
								htmltext = "32784-15.html";
							}
							else
							{
								addExpAndSp(player, 10000000, 1000000);
								qs.exitQuest(false, true);
								htmltext = "32784-16.html";
							}
							break;
						}
					}
					break;
				}
				case HARDIN:
				{
					if (qs.isMemoState(7))
					{
						htmltext = "30832-01.html";
					}
					else if (qs.isMemoState(8))
					{
						htmltext = "30832-03.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q00198_SevenSignsEmbryo");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
