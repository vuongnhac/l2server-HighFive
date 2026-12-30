#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00192_SevenSignsSeriesOfDoubt : Quest
{
	
	private const int HOLLINT = 30191;
	private const int HECTOR = 30197;
	private const int STAN = 30200;
	private const int CROOP = 30676;
	private const int UNIDENTIFIED_BODY = 32568;
	
	
	private const int CROOPS_INTRODUCTION = 13813;
	private const int JACOBS_NECKLACE = 13814;
	private const int CROOPS_LETTER = 13815;
	
	
	private const int MIN_LEVEL = 79;
	
	public Q00192_SevenSignsSeriesOfDoubt()
	{
		Id=192;
		addStartNpc(CROOP, UNIDENTIFIED_BODY);
		addTalkId(CROOP, STAN, UNIDENTIFIED_BODY, HECTOR, HOLLINT);
		registerQuestItems(CROOPS_INTRODUCTION, JACOBS_NECKLACE, CROOPS_LETTER);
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
			case "warehouse_chief_croop_q0192_04.htm":
			{
				htmltext = evt;
				break;
			}
			case "warehouse_chief_croop_q0192_05.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "video":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					playMovie(player, Movie.SSQ_SUSPICIOUS_DEATHS);
					startScriptTimer("back", 32000, npc, player);
					return "";
				}
				break;
			}
			case "warehouse_chief_croop_q0192_11.html":
			case "warehouse_chief_croop_q0192_12.html":
			case "warehouse_chief_croop_q0192_13.html":
			case "warehouse_chief_croop_q0192_14.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, JACOBS_NECKLACE))
				{
					htmltext = evt;
				}
				break;
			}
			case "warehouse_chief_croop_q0192_15.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, JACOBS_NECKLACE))
				{
					giveItems(player, CROOPS_LETTER, 1);
					takeItems(player, JACOBS_NECKLACE, -1);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "stan_q0192_02.html":
			case "stan_q0192_03.html":
			{
				if (qs.isCond(4))
				{
					htmltext = evt;
				}
				break;
			}
			case "stan_q0192_04.html":
			{
				if (qs.isCond(4))
				{
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "contractor_jacob_q0192_02.html":
			{
				if (qs.isCond(5))
				{
					giveItems(player, JACOBS_NECKLACE, 1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "heiac_q0192_02.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, CROOPS_INTRODUCTION))
				{
					htmltext = evt;
				}
				break;
			}
			case "heiac_q0192_03.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, CROOPS_INTRODUCTION))
				{
					takeItems(player, CROOPS_INTRODUCTION, -1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "hollin_q0192_02.html":
			{
				if (qs.isCond(7) && hasQuestItems(player, CROOPS_LETTER))
				{
					htmltext = evt;
				}
				break;
			}
			case "reward":
			{
				if (qs.isCond(7) && hasQuestItems(player, CROOPS_LETTER))
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						addExpAndSp(player, 52518015, 5817677);
						qs.exitQuest(false, true);
						htmltext = "hollin_q0192_03.html";
					}
					else
					{
						htmltext = "level_check.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (getQuestState(player, false) == null)
		{
			return;
		}
		
		if (evt.Equals("back"))
		{
			player.teleToLocation(81654, 54851, -1513);
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				if (npc.getId() == CROOP)
				{
					htmltext = "warehouse_chief_croop_q0192_02.html";
				}
				else if (npc.getId() == UNIDENTIFIED_BODY)
				{
					htmltext = "contractor_jacob_q0192_04.html";
				}
				break;
			}
			case Phase.CREATED:
			{
				if (npc.getId() == CROOP)
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "warehouse_chief_croop_q0192_01.htm" : "warehouse_chief_croop_q0192_03.html";
				}
				else if (npc.getId() == UNIDENTIFIED_BODY)
				{
					htmltext = "contractor_jacob_q0192_04.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case CROOP:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "warehouse_chief_croop_q0192_16.html";
								break;
							}
							case 2:
							{
								giveItems(player, CROOPS_INTRODUCTION, 1);
								qs.setCond(3, true);
								htmltext = "warehouse_chief_croop_q0192_07.html";
								break;
							}
							case 3:
							case 4:
							case 5:
							{
								htmltext = "warehouse_chief_croop_q0192_09.html";
								break;
							}
							case 6:
							{
								if (hasQuestItems(player, JACOBS_NECKLACE))
								{
									htmltext = "warehouse_chief_croop_q0192_10.html";
								}
								break;
							}
						}
						break;
					}
					case HECTOR:
					{
						if (qs.isCond(3))
						{
							if (hasQuestItems(player, CROOPS_INTRODUCTION))
							{
								htmltext = "heiac_q0192_01.html";
							}
						}
						else if (qs.getCond() > 3)
						{
							htmltext = "heiac_q0192_04.html";
						}
						break;
					}
					case STAN:
					{
						if (qs.isCond(4))
						{
							htmltext = "stan_q0192_01.html";
						}
						else if (qs.getCond() > 4)
						{
							htmltext = "stan_q0192_05.html";
						}
						break;
					}
					case UNIDENTIFIED_BODY:
					{
						if (qs.isCond(5))
						{
							htmltext = "contractor_jacob_q0192_01.html";
						}
						else if (qs.getCond() < 5)
						{
							htmltext = "contractor_jacob_q0192_03.html";
						}
						break;
					}
					case HOLLINT:
					{
						if (qs.isCond(7) && hasQuestItems(player, CROOPS_LETTER))
						{
							htmltext = "hollin_q0192_01.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
