#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10285_MeetingSirra : Quest
{
	
	private const int RAFFORTY = 32020;
	private const int FREYAS_STEWARD = 32029;
	private const int JINIA = 32760;
	private const int KEGOR = 32761;
	private const int SIRRA = 32762;
	private const int JINIA2 = 32781;
	
	
	private static readonly Location EXIT_LOC = new Location(113793, -109342, -845, 0);
	private static readonly Location FREYA_LOC = new Location(103045, -124361, -2768, 0);
	
	public Q10285_MeetingSirra()
	{
		Id=10285;
		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY, JINIA, KEGOR, SIRRA, JINIA2, FREYAS_STEWARD);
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
					htmltext = evt;
				}
				break;
			}
			case "32020-03.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "32760-02.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 0))
				{
					qs.set("ex", 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "32760-05.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 2))
				{
					htmltext = evt;
				}
				break;
			}
			case "32760-06.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 2))
				{
					Npc sirra = addSpawn(SIRRA, -23905, -8790, -5384, 56238, false, 0, false, npc.getInstanceId());
					sirra.broadcastPacket(new NpcSay(sirra.getObjectId(), ChatType.NPC_GENERAL, sirra.getId(), NpcStringId.THERE_S_NOTHING_YOU_CAN_T_SAY_I_CAN_T_LISTEN_TO_YOU_ANYMORE));
					qs.set("ex", 3);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "32760-09.html":
			case "32760-10.html":
			case "32760-11.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 4))
				{
					htmltext = evt;
				}
				break;
			}
			case "32760-12.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 4))
				{
					qs.set("ex", 5);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "32760-13.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 5))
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
			case "32760-14.html":
			{
				if (qs.isMemoState(2))
				{
					player.teleToLocation(EXIT_LOC, 0);
					htmltext = evt;
				}
				break;
			}
			case "32761-02.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 1))
				{
					qs.set("ex", 2);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "32762-02.html":
			case "32762-03.html":
			case "32762-04.html":
			case "32762-05.html":
			case "32762-06.html":
			case "32762-07.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 3))
				{
					htmltext = evt;
				}
				break;
			}
			case "32762-08.html":
			{
				if (qs.isMemoState(1) && (qs.getInt("ex") == 3))
				{
					qs.set("ex", 4);
					qs.setCond(6, true);
					htmltext = evt;
					npc.deleteMe();
				}
				break;
			}
			case "32781-02.html":
			case "32781-03.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "TELEPORT":
			{
				if (qs.isMemoState(2))
				{
					player.teleToLocation(FREYA_LOC, 0);
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				if (npc.getId() == RAFFORTY)
				{
					htmltext = "32020-05.htm";
				}
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() == RAFFORTY)
				{
					htmltext = canStart(player) ? "32020-01.htm" : "32020-04.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case RAFFORTY:
					{
						switch (qs.getMemoState())
						{
							case 1:
							{
								htmltext = "32020-06.html";
								break;
							}
							case 2:
							{
								htmltext = "32020-07.html";
								break;
							}
							case 3:
							{
								giveAdena(player, 283425, true);
								addExpAndSp(player, 939075, 83855);
								qs.exitQuest(false, true);
								htmltext = "32020-08.html";
								break;
							}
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
									htmltext = "32760-03.html";
									break;
								}
								case 2:
								{
									htmltext = "32760-04.html";
									break;
								}
								case 3:
								{
									htmltext = "32760-07.html";
									break;
								}
								case 4:
								{
									htmltext = "32760-08.html";
									break;
								}
								case 5:
								{
									htmltext = "32760-15.html";
									break;
								}
							}
						}
						break;
					}
					case KEGOR:
					{
						if (qs.isMemoState(1))
						{
							switch (qs.getInt("ex"))
							{
								case 1:
								{
									htmltext = "32761-01.html";
									break;
								}
								case 2:
								{
									htmltext = "32761-03.html";
									break;
								}
								case 3:
								{
									htmltext = "32761-04.html";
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
							if (state == 3)
							{
								htmltext = "32762-01.html";
							}
							else if (state == 4)
							{
								htmltext = "32762-09.html";
							}
						}
						break;
					}
					case JINIA2:
					{
						if (qs.isMemoState(2))
						{
							htmltext = "32781-01.html";
						}
						else if (qs.isMemoState(3))
						{
							htmltext = "32781-04.html";
						}
						break;
					}
					case FREYAS_STEWARD:
					{
						if (qs.isMemoState(2))
						{
							htmltext = "32029-01.html";
							qs.setCond(8, true);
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
		QuestState previous = player.getQuestState("Q10284_AcquisitionOfDivineSword");
		return (player.getLevel() >= 82) && (previous != null) && previous.isCompleted();
	}
}
