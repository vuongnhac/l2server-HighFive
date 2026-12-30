#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10287_StoryOfThoseLeft : Quest
{
	
	private const int RAFFORTY = 32020;
	private const int JINIA = 32760;
	private const int KEGOR = 32761;
	
	
	private static readonly Location EXIT_LOC = new Location(113793, -109342, -845, 0);
	
	public Q10287_StoryOfThoseLeft()
	{
		Id=10287;
		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY, JINIA, KEGOR);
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
			case "32020-02.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "32020-08.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "32760-02.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32760-03.html":
			{
				if (qs.isMemoState(1))
				{
					qs.set("ex1", 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "32760-06.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setCond(5, true);
					player.teleToLocation(EXIT_LOC, 0);
				}
				break;
			}
			case "32761-02.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex1") == 1) && (qs.getInt("ex2") == 0))
				{
					htmltext = evt;
				}
				break;
			}
			case "32761-03.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex1") == 1) && (qs.getInt("ex2") == 0))
				{
					qs.set("ex2", 1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "10549":
			case "10550":
			case "10551":
			case "10552":
			case "10553":
			case "14219":
			{
				if (qs.isMemoState(2))
				{
					rewardItems(player, int.Parse(evt), 1);
					htmltext = "32020-09.html";
					qs.exitQuest(false, true);
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				if (npcId == RAFFORTY)
				{
					htmltext = "32020-04.html";
				}
				break;
			}
			case Phase.CREATED:
			{
				if (npcId == RAFFORTY)
				{
					htmltext = canStart(player) ? "32020-01.htm" : "32020-03.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npcId)
				{
					case RAFFORTY:
					{
						if (qs.isMemoState(1))
						{
							htmltext = "32020-05.html";
						}
						else if (qs.isMemoState(2))
						{
							htmltext = "32020-07.html";
						}
						break;
					}
					case JINIA:
					{
						if (qs.isMemoState(1))
						{
							int state1 = qs.getInt("ex1");
							int state2 = qs.getInt("ex2");
							if ((state1 == 0) && (state2 == 0))
							{
								htmltext = "32760-01.html";
							}
							else if ((state1 == 1) && (state2 == 0))
							{
								htmltext = "32760-04.html";
							}
							else if ((state1 == 1) && (state2 == 1))
							{
								qs.setCond(5, true);
								qs.setMemoState(2);
								qs.unset("ex1");
								qs.unset("ex2");
								Instance world = player.getInstanceWorld();
								if (world != null)
								{
									world.finishInstance(0);
								}
								
								htmltext = "32760-05.html";
							}
						}
						break;
					}
					case KEGOR:
					{
						if (qs.isMemoState(1))
						{
							int state1 = qs.getInt("ex1");
							int state2 = qs.getInt("ex2");
							if ((state1 == 1) && (state2 == 0))
							{
								htmltext = "32761-01.html";
							}
							else if ((state1 == 0) && (state2 == 0))
							{
								htmltext = "32761-04.html";
							}
							else if ((state1 == 1) && (state2 == 1))
							{
								htmltext = "32761-05.html";
							}
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10286_ReunionWithSirra");
		return (player.getLevel() >= 82) && (previous != null) && previous.isCompleted();
	}
}
