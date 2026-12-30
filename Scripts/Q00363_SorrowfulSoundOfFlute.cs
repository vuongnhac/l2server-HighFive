#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00363_SorrowfulSoundOfFlute : Quest
{
	
	private const int ALDO = 30057;
	private const int HOLVAS = 30058;
	private const int POITAN = 30458;
	private const int RANSPO = 30594;
	private const int OPIX = 30595;
	private const int NANARIN = 30956;
	private const int BARBADO = 30959;
	
	
	private const int EVENT_CLOTHES = 4318;
	private const int NANARINS_FLUTE = 4319;
	private const int SABRINS_BLACK_BEER = 4320;
	private const int THEME_OF_SOLITUDE = 4420;
	
	
	private const int MIN_LEVEL = 15;
	
	public Q00363_SorrowfulSoundOfFlute()
	{
		Id=363;
		addStartNpc(NANARIN);
		addTalkId(NANARIN, POITAN, RANSPO, ALDO, HOLVAS, OPIX, BARBADO);
		registerQuestItems(EVENT_CLOTHES, NANARINS_FLUTE, SABRINS_BLACK_BEER);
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
			case "START":
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					qs.startQuest();
					qs.setMemoState(2);
					htmltext = "nanarin_q0363_02.htm";
				}
				else
				{
					htmltext = "nanarin_q0363_03.htm";
				}
				break;
			}
			case "nanarin_q0363_05.html":
			{
				giveItems(player, EVENT_CLOTHES, 1);
				qs.setMemoState(4);
				qs.setCond(3, true);
				htmltext = evt;
				break;
			}
			case "nanarin_q0363_06.html":
			{
				giveItems(player, NANARINS_FLUTE, 1);
				qs.setMemoState(4);
				qs.setCond(3, true);
				htmltext = evt;
				break;
			}
			case "nanarin_q0363_07.html":
			{
				giveItems(player, SABRINS_BLACK_BEER, 1);
				qs.setMemoState(4);
				qs.setCond(3, true);
				htmltext = evt;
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
			case Phase.CREATED:
			{
				if (npc.getId() == NANARIN)
				{
					htmltext = "nanarin_q0363_01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case NANARIN:
					{
						switch (qs.getMemoState())
						{
							case 2:
							{
								htmltext = "nanarin_q0363_04.html";
								break;
							}
							case 4:
							{
								htmltext = "nanarin_q0363_08.html";
								break;
							}
							case 5:
							{
								rewardItems(player, THEME_OF_SOLITUDE, 1);
								qs.exitQuest(true, true);
								htmltext = "nanarin_q0363_09.html";
								break;
							}
							case 6:
							{
								qs.exitQuest(true, false);
								player.Sounds.Add("ITEMSOUND_QUEST_GIVEUP");
								htmltext = "nanarin_q0363_10.html";
								break;
							}
						}
						break;
					}
					case POITAN:
					{
						if (qs.isMemoState(2) && ((qs.getInt("ex") % 100) < 10))
						{
							int ex = qs.getInt("ex");
							qs.set("ex", ex + 11);
							switch (getRandom(3))
							{
								case 0:
								{
									htmltext = "poitan_q0363_01.html";
									break;
								}
								case 1:
								{
									htmltext = "poitan_q0363_02.html";
									break;
								}
								case 2:
								{
									htmltext = "poitan_q0363_03.html";
									break;
								}
							}
							
							qs.setCond(2, true);
						}
						else if ((qs.getMemoState() >= 2) && ((qs.getInt("ex") % 100) >= 10))
						{
							htmltext = "poitan_q0363_04.html";
						}
						break;
					}
					case RANSPO:
					{
						if (qs.isMemoState(2) && ((qs.getInt("ex") % 10000) < 1000))
						{
							int ex = qs.getInt("ex");
							qs.set("ex", ex + 1001);
							switch (getRandom(3))
							{
								case 0:
								{
									htmltext = "ranspo_q0363_01.html";
									break;
								}
								case 1:
								{
									htmltext = "ranspo_q0363_02.html";
									break;
								}
								case 2:
								{
									htmltext = "ranspo_q0363_03.html";
									break;
								}
							}
							
							qs.setCond(2, true);
						}
						else if ((qs.getMemoState() >= 2) && ((qs.getInt("ex") % 10000) >= 1000))
						{
							htmltext = "ranspo_q0363_04.html";
						}
						break;
					}
					case ALDO:
					{
						if (qs.isMemoState(2) && ((qs.getInt("ex") % 100000) < 10000))
						{
							int ex = qs.getInt("ex");
							qs.set("ex", ex + 10001);
							switch (getRandom(3))
							{
								case 0:
								{
									htmltext = "aldo_q0363_01.html";
									break;
								}
								case 1:
								{
									htmltext = "aldo_q0363_02.html";
									break;
								}
								case 2:
								{
									htmltext = "aldo_q0363_03.html";
									break;
								}
							}
							
							qs.setCond(2, true);
						}
						else if ((qs.getMemoState() >= 2) && ((qs.getInt("ex") % 100000) >= 10000))
						{
							htmltext = "aldo_q0363_04.html";
						}
						break;
					}
					case HOLVAS:
					{
						if (qs.isMemoState(2) && ((qs.getInt("ex") % 1000) < 100))
						{
							int ex = qs.getInt("ex");
							qs.set("ex", ex + 101);
							switch (getRandom(3))
							{
								case 0:
								{
									htmltext = "holvas_q0363_01.html";
									break;
								}
								case 1:
								{
									htmltext = "holvas_q0363_02.html";
									break;
								}
								case 2:
								{
									htmltext = "holvas_q0363_03.html";
									break;
								}
							}
							
							qs.setCond(2, true);
						}
						else if ((qs.getMemoState() >= 2) && ((qs.getInt("ex") % 1000) >= 100))
						{
							htmltext = "holvas_q0363_04.html";
						}
						break;
					}
					case OPIX:
					{
						if (qs.isMemoState(2) && (qs.getInt("ex") < 100000))
						{
							int ex = qs.getInt("ex");
							qs.set("ex", ex + 100001);
							switch (getRandom(3))
							{
								case 0:
								{
									htmltext = "head_blacksmith_opix_q0363_01.html";
									break;
								}
								case 1:
								{
									htmltext = "head_blacksmith_opix_q0363_02.html";
									break;
								}
								case 2:
								{
									htmltext = "head_blacksmith_opix_q0363_03.html";
									break;
								}
							}
							
							qs.setCond(2, true);
						}
						else if ((qs.getMemoState() >= 2) && (qs.getInt("ex") >= 100000))
						{
							htmltext = "head_blacksmith_opix_q0363_04.html";
						}
						break;
					}
					case BARBADO:
					{
						if (qs.isMemoState(4))
						{
							int ex = (qs.getInt("ex") % 10) * 20;
							if (getRandom(100) < ex)
							{
								if (hasQuestItems(player, EVENT_CLOTHES))
								{
									takeItems(player, EVENT_CLOTHES, -1);
								}
								else if (hasQuestItems(player, NANARINS_FLUTE))
								{
									takeItems(player, NANARINS_FLUTE, -1);
								}
								else if (hasQuestItems(player, SABRINS_BLACK_BEER))
								{
									takeItems(player, SABRINS_BLACK_BEER, -1);
								}
								
								qs.setMemoState(5);
								qs.setCond(4, true);
								htmltext = "barbado_q0363_01.html";
							}
							else
							{
								qs.setMemoState(6);
								qs.setCond(4, true);
								htmltext = "barbado_q0363_02.html";
							}
						}
						else if (qs.getMemoState() >= 5)
						{
							htmltext = "barbado_q0363_03.html";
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
