#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00115_TheOtherSideOfTruth : Quest
{
	
	private const int MISA = 32018;
	private const int RAFFORTY = 32020;
	private const int ICE_SCULPTURE1 = 32021;
	private const int KIER = 32022;
	private const int ICE_SCULPTURE2 = 32077;
	private const int ICE_SCULPTURE3 = 32078;
	private const int ICE_SCULPTURE4 = 32079;
	
	
	private const int MISAS_LETTER = 8079;
	private const int RAFFORTYS_LETTER = 8080;
	private const int PIECE_OF_TABLET = 8081;
	private const int REPORT_PIECE = 8082;
	
	
	private const int MIN_LEVEL = 53;
	
	public Q00115_TheOtherSideOfTruth()
	{
		Id=115;
		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY, MISA, KIER, ICE_SCULPTURE1, ICE_SCULPTURE2, ICE_SCULPTURE3, ICE_SCULPTURE4);
		registerQuestItems(MISAS_LETTER, RAFFORTYS_LETTER, PIECE_OF_TABLET, REPORT_PIECE);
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
			case "32020-02.html":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "32020-07.html":
			{
				if (qs.isCond(2))
				{
					takeItems(player, MISAS_LETTER, -1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "32020-05.html":
			{
				if (qs.isCond(2))
				{
					takeItems(player, MISAS_LETTER, -1);
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "32020-10.html":
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "32020-11.html":
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "32020-12.html":
			{
				if (qs.isCond(3))
				{
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "32020-08.html":
			case "32020-09.html":
			case "32020-13.html":
			case "32020-14.html":
			{
				htmltext = evt;
				break;
			}
			case "32020-15.html":
			{
				if (qs.isCond(4))
				{
					qs.setCond(5, true);
					player.Sounds.Add("AMBSOUND_WINGFLAP");
					htmltext = evt;
				}
				break;
			}
			case "32020-23.html":
			{
				if (qs.isCond(9))
				{
					qs.setCond(10, true);
					htmltext = evt;
				}
				break;
			}
			case "finish":
			{
				if (qs.isCond(10))
				{
					if (hasQuestItems(player, PIECE_OF_TABLET))
					{
						giveAdena(player, 115673, true);
						addExpAndSp(player, 493595, 40442);
						qs.exitQuest(false, true);
						htmltext = "32020-25.html";
					}
					else
					{
						qs.setCond(11, true);
						htmltext = "32020-26.html";
						player.Sounds.Add("AMBSOUND_THUNDER");
					}
				}
				break;
			}
			case "finish2":
			{
				if (qs.isCond(10))
				{
					if (hasQuestItems(player, PIECE_OF_TABLET))
					{
						giveAdena(player, 115673, true);
						addExpAndSp(player, 493595, 40442);
						qs.exitQuest(false, true);
						htmltext = "32020-27.html";
					}
					else
					{
						qs.setCond(11, true);
						htmltext = "32020-28.html";
						player.Sounds.Add("AMBSOUND_THUNDER");
					}
				}
				break;
			}
			case "32018-05.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, RAFFORTYS_LETTER))
				{
					takeItems(player, RAFFORTYS_LETTER, -1);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "32022-02.html":
			{
				if (qs.isCond(8))
				{
					giveItems(player, REPORT_PIECE, 1);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "32021-02.html":
			{
				switch (npc.getId())
				{
					case ICE_SCULPTURE1:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if (((ex % 2) <= 1) && ((ex == 6) || (ex == 10) || (ex == 12)))
							{
								qs.set("ex", ex + 1);
								giveItems(player, PIECE_OF_TABLET, 1);
								htmltext = evt;
							}
						}
						break;
					}
					case ICE_SCULPTURE2:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if (((ex % 4) <= 1) && ((ex == 5) || (ex == 9) || (ex == 12)))
							{
								qs.set("ex", ex + 2);
								giveItems(player, PIECE_OF_TABLET, 1);
								htmltext = evt;
							}
						}
						break;
					}
					case ICE_SCULPTURE3:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if (((ex % 8) <= 3) && ((ex == 3) || (ex == 9) || (ex == 10)))
							{
								qs.set("ex", ex + 4);
								giveItems(player, PIECE_OF_TABLET, 1);
								htmltext = evt;
							}
						}
						break;
					}
					case ICE_SCULPTURE4:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if ((ex <= 7) && ((ex == 3) || (ex == 5) || (ex == 6)))
							{
								qs.set("ex", ex + 8);
								giveItems(player, PIECE_OF_TABLET, 1);
								htmltext = evt;
							}
						}
						break;
					}
				}
				break;
			}
			case "32021-03.html":
			{
				switch (npc.getId())
				{
					case ICE_SCULPTURE1:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if (((ex % 2) <= 1) && ((ex == 6) || (ex == 10) || (ex == 12)))
							{
								qs.set("ex", ex + 1);
								htmltext = evt;
							}
						}
						break;
					}
					case ICE_SCULPTURE2:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if (((ex % 4) <= 1) && ((ex == 5) || (ex == 9) || (ex == 12)))
							{
								qs.set("ex", ex + 2);
								htmltext = evt;
							}
						}
						break;
					}
					case ICE_SCULPTURE3:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if (((ex % 8) <= 3) && ((ex == 3) || (ex == 9) || (ex == 12)))
							{
								qs.set("ex", ex + 4);
								htmltext = evt;
							}
						}
						break;
					}
					case ICE_SCULPTURE4:
					{
						if (qs.isCond(7))
						{
							int ex = qs.getInt("ex");
							if ((ex <= 7) && ((ex == 3) || (ex == 5) || (ex == 6)))
							{
								qs.set("ex", ex + 8);
								htmltext = evt;
							}
						}
						break;
					}
				}
				break;
			}
			case "32021-06.html":
			{
				switch (npc.getId())
				{
					case ICE_SCULPTURE1:
					{
						if (qs.isCond(7) && (qs.getInt("ex") == 14))
						{
							qs.setCond(8);
							htmltext = evt;
						}
						break;
					}
					case ICE_SCULPTURE2:
					{
						if (qs.isCond(7) && (qs.getInt("ex") == 13))
						{
							qs.setCond(8);
							htmltext = evt;
						}
						break;
					}
					case ICE_SCULPTURE3:
					{
						if (qs.isCond(7) && (qs.getInt("ex") == 11))
						{
							qs.setCond(8);
							htmltext = evt;
						}
						break;
					}
					case ICE_SCULPTURE4:
					{
						if (qs.isCond(7) && (qs.getInt("ex") == 7))
						{
							qs.setCond(8);
							htmltext = evt;
						}
						break;
					}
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
					htmltext = getAlreadyCompletedMsg(player);
				}
				break;
			}
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "32020-01.htm" : "32020-03.html";
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case RAFFORTY:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "32020-04.html";
								break;
							}
							case 2:
							{
								htmltext = !hasQuestItems(player, MISAS_LETTER) ? "32020-05.html" : "32020-06.html";
								break;
							}
							case 3:
							{
								htmltext = "32020-16.html";
								break;
							}
							case 4:
							{
								htmltext = "32020-17.html";
								break;
							}
							case 5:
							{
								giveItems(player, RAFFORTYS_LETTER, 1);
								qs.setCond(6, true);
								htmltext = "32020-18.html";
								break;
							}
							case 6:
							{
								if (hasQuestItems(player, RAFFORTYS_LETTER))
								{
									htmltext = "32020-19.html";
								}
								else
								{
									giveItems(player, RAFFORTYS_LETTER, 1);
									htmltext = "32020-20.html";
								}
								break;
							}
							case 7:
							case 8:
							{
								htmltext = "32020-21.html";
								break;
							}
							case 9:
							{
								if (hasQuestItems(player, REPORT_PIECE))
								{
									htmltext = "32020-22.html";
								}
								break;
							}
							case 10:
							{
								htmltext = "32020-24.html";
								break;
							}
							case 11:
							{
								if (!hasQuestItems(player, PIECE_OF_TABLET))
								{
									htmltext = "32020-29.html";
								}
								else
								{
									giveAdena(player, 115673, true);
									addExpAndSp(player, 493595, 40442);
									qs.exitQuest(false, true);
									htmltext = "32020-30.html";
								}
								break;
							}
						}
						break;
					}
					case MISA:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								giveItems(player, MISAS_LETTER, 1);
								qs.setCond(2, true);
								htmltext = "32018-01.html";
								break;
							}
							case 2:
							{
								htmltext = "32018-02.html";
								break;
							}
							case 3:
							case 4:
							{
								htmltext = "32018-03.html";
								break;
							}
							case 5:
							{
								break;
							}
							case 6:
							{
								if (hasQuestItems(player, RAFFORTYS_LETTER))
								{
									htmltext = "32018-04.html";
								}
								break;
							}
							case 7:
							{
								htmltext = "32018-06.html";
								break;
							}
						}
						break;
					}
					case KIER:
					{
						switch (qs.getCond())
						{
							case 8:
							{
								htmltext = "32022-01.html";
								break;
							}
							case 9:
							{
								if (hasQuestItems(player, REPORT_PIECE))
								{
									htmltext = "32022-03.html";
								}
								else
								{
									giveItems(player, REPORT_PIECE, 1);
									htmltext = "32022-04.html";
								}
								break;
							}
							case 11:
							{
								if (!hasQuestItems(player, REPORT_PIECE))
								{
									htmltext = "32022-05.html";
								}
								break;
							}
						}
						break;
					}
					case ICE_SCULPTURE1:
					{
						switch (qs.getCond())
						{
							case 7:
							{
								int ex = qs.getInt("ex");
								if ((ex % 2) <= 1)
								{
									if ((ex == 6) || (ex == 10) || (ex == 12))
									{
										htmltext = "32021-01.html";
									}
									else if (ex == 14)
									{
										htmltext = "32021-05.html";
									}
									else
									{
										qs.set("ex", ex + 1);
										htmltext = "32021-07.html";
									}
								}
								else
								{
									htmltext = "32021-04.html";
								}
								break;
							}
							case 8:
							{
								htmltext = "32021-08.html";
								break;
							}
							case 11:
							{
								if (!hasQuestItems(player, PIECE_OF_TABLET))
								{
									giveItems(player, PIECE_OF_TABLET, 1);
									htmltext = "32021-09.html";
								}
								else
								{
									htmltext = "32021-10.html";
								}
								break;
							}
						}
						break;
					}
					case ICE_SCULPTURE2:
					{
						switch (qs.getCond())
						{
							case 7:
							{
								int ex = qs.getInt("ex");
								if ((ex % 4) <= 1)
								{
									if ((ex == 5) || (ex == 9) || (ex == 12))
									{
										htmltext = "32021-01.html";
									}
									else if (ex == 13)
									{
										htmltext = "32021-05.html";
									}
									else
									{
										qs.set("ex", ex + 2);
										htmltext = "32021-07.html";
									}
								}
								else
								{
									htmltext = "32021-04.html";
								}
								break;
							}
							case 8:
							{
								htmltext = "32021-08.html";
								break;
							}
							case 11:
							{
								if (!hasQuestItems(player, PIECE_OF_TABLET))
								{
									giveItems(player, PIECE_OF_TABLET, 1);
									htmltext = "32021-09.html";
								}
								else
								{
									htmltext = "32021-10.html";
								}
								break;
							}
						}
						break;
					}
					case ICE_SCULPTURE3:
					{
						switch (qs.getCond())
						{
							case 7:
							{
								int ex = qs.getInt("ex");
								if ((ex % 8) <= 3)
								{
									if ((ex == 3) || (ex == 9) || (ex == 10))
									{
										htmltext = "32021-01.html";
									}
									else if (ex == 11)
									{
										htmltext = "32021-05.html";
									}
									else
									{
										qs.set("ex", ex + 4);
										htmltext = "32021-07.html";
									}
								}
								else
								{
									htmltext = "32021-04.html";
								}
								break;
							}
							case 8:
							{
								htmltext = "32021-08.html";
								break;
							}
							case 11:
							{
								if (!hasQuestItems(player, PIECE_OF_TABLET))
								{
									giveItems(player, PIECE_OF_TABLET, 1);
									htmltext = "32021-09.html";
								}
								else
								{
									htmltext = "32021-10.html";
								}
								break;
							}
						}
						break;
					}
					case ICE_SCULPTURE4:
					{
						switch (qs.getCond())
						{
							case 7:
							{
								int ex = qs.getInt("ex");
								if (ex <= 7)
								{
									if ((ex == 3) || (ex == 5) || (ex == 6))
									{
										htmltext = "32021-01.html";
									}
									else if (ex == 7)
									{
										htmltext = "32021-05.html";
									}
									else
									{
										qs.set("ex", ex + 8);
										htmltext = "32021-07.html";
									}
								}
								else
								{
									htmltext = "32021-04.html";
								}
								break;
							}
							case 8:
							{
								htmltext = "32021-08.html";
								break;
							}
							case 11:
							{
								if (!hasQuestItems(player, PIECE_OF_TABLET))
								{
									giveItems(player, PIECE_OF_TABLET, 1);
									htmltext = "32021-09.html";
								}
								else
								{
									htmltext = "32021-10.html";
								}
								break;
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
}
