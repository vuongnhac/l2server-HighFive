#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10286_ReunionWithSirra : Quest
{
	
	private const int RAFFORTY = 32020;
	private const int JINIA = 32760;
	private const int SIRRA = 32762;
	private const int JINIA2 = 32781;
	
	
	private const int BLACK_FROZEN_CORE = 15470;
	
	
	private static readonly Location EXIT_LOC = new Location(113793, -109342, -845, 0);
	
	public Q10286_ReunionWithSirra()
	{
		Id=10286;
		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY, JINIA, SIRRA, JINIA2);
		registerQuestItems(BLACK_FROZEN_CORE);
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
			case "32020-03.html":
			case "32760-02.html":
			case "32760-03.html":
			case "32760-04.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32760-05.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 0))
				{
					Npc sirra = addSpawn(SIRRA, -23905, -8790, -5384, 56238, false, 0, false, npc.getInstanceId());
					sirra.broadcastPacket(new NpcSay(sirra.getObjectId(), ChatType.NPC_GENERAL, sirra.getId(), NpcStringId.YOU_ADVANCED_BRAVELY_BUT_GOT_SUCH_A_TINY_RESULT_HOHOHO));
					qs.set("ex", 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "32760-07.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 2))
				{
					qs.unset("ex");
					qs.setMemoState(2);
					Instance world = player.getInstanceWorld();
					if (world != null)
					{
						world.finishInstance(0);
					}
					
					htmltext = evt;
				}
				break;
			}
			case "32760-08.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setCond(5, true);
					player.teleToLocation(EXIT_LOC, 0);
					htmltext = evt;
				}
				break;
			}
			case "32762-02.html":
			case "32762-03.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32762-04.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 1))
				{
					if (!hasQuestItems(player, BLACK_FROZEN_CORE))
					{
						giveItems(player, BLACK_FROZEN_CORE, 5);
					}
					
					qs.set("ex", 2);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "32781-03.html":
			case "32781-04.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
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
					htmltext = "32020-05.html";
				}
				break;
			}
			case Phase.CREATED:
			{
				if (npcId == RAFFORTY)
				{
					htmltext = canStart(player) ? "32020-01.htm" : "32020-04.htm";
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
							htmltext = "32020-06.html";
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
							switch (qs.getInt("ex"))
							{
								case 0:
								{
									htmltext = "32760-01.html";
									break;
								}
								case 1:
								{
									htmltext = "32760-05.html";
									break;
								}
								case 2:
								{
									htmltext = "32760-06.html";
									break;
								}
							}
						}
						break;
					}
					case SIRRA:
					{
						if (qs.isMemoState(1))
						{
							int state = qs.getInt("ex");
							if (state == 1)
							{
								htmltext = "32762-01.html";
							}
							else if (state == 2)
							{
								htmltext = "32762-05.html";
							}
						}
						break;
					}
					case JINIA2:
					{
						if (qs.isMemoState(2))
						{
							htmltext = "32781-02.html";
						}
						else if (qs.isMemoState(10))
						{
							addExpAndSp(player, 2152200, 181070);
							qs.exitQuest(false, true);
							htmltext = "32781-01.html";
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
		QuestState previous = player.getQuestState("Q10285_MeetingSirra");
		return (player.getLevel() >= 82) && (previous != null) && previous.isCompleted();
	}
}
