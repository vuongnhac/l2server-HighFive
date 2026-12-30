#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00213_TrialOfTheSeeker : Quest
{
	
	private const int MASTER_TERRY = 30064;
	private const int MASTER_DUFNER = 30106;
	private const int BLACKSMITH_BRUNON = 30526;
	private const int TRADER_VIKTOR = 30684;
	private const int MAGISTER_MARINA = 30715;
	
	
	private const int DUFNERS_LETTER = 2647;
	private const int TERRYS_1ST_ORDER = 2648;
	private const int TERRYS_2ND_ORDER = 2649;
	private const int TERRYS_LETTER = 2650;
	private const int VIKTORS_LETTER = 2651;
	private const int HAWKEYES_LETTER = 2652;
	private const int MYSTERIOUS_SPIRIT_ORE = 2653;
	private const int OL_MAHUM_SPIRIT_ORE = 2654;
	private const int TUREK_SPIRIT_ORE = 2655;
	private const int ANT_SPIRIT_ORE = 2656;
	private const int TURAK_BUGBEAR_SPIRIT_ORE = 2657;
	private const int TERRY_BOX = 2658;
	private const int VIKTORS_REQUEST = 2659;
	private const int MEDUSA_SCALES = 2660;
	private const int SHILENS_SPIRIT_ORE = 2661;
	private const int ANALYSIS_REQUEST = 2662;
	private const int MARINAS_LETTER = 2663;
	private const int EXPERIMENT_TOOLS = 2664;
	private const int ANALYSIS_RESULT = 2665;
	private const int TERRYS_3RD_ORDER = 2666;
	private const int LIST_OF_HOST = 2667;
	private const int ABYSS_SPIRIT_ORE1 = 2668;
	private const int ABYSS_SPIRIT_ORE2 = 2669;
	private const int ABYSS_SPIRIT_ORE3 = 2670;
	private const int ABYSS_SPIRIT_ORE4 = 2671;
	private const int TERRYS_REPORT = 2672;
	
	
	private const int MARK_OF_SEEKER = 2673;
	private const int DIMENSIONAL_DIAMOND = 7562;
	
	
	private const int ANT_CAPTAIN = 20080;
	private const int ANT_WARRIOR_CAPTAIN = 20088;
	private const int MEDUSA = 20158;
	private const int NEER_GHOUL_BERSERKER = 20198;
	private const int OL_MAHUM_CAPTAIN = 20211;
	private const int MARSH_STAKATO_DRONE = 20234;
	private const int TURAK_BUGBEAR_WARRIOR = 20249;
	private const int BREKA_ORC_OVERLORD = 20270;
	private const int TUREK_ORC_WARLORD = 20495;
	private const int LETO_LIZARDMAN_WARRIOR = 20580;
	
	
	private const int MIN_LEVEL = 35;
	private const int LEVEL = 36;
	
	public Q00213_TrialOfTheSeeker()
	{
		Id=213;
		addStartNpc(MASTER_DUFNER);
		addTalkId(MASTER_DUFNER, MASTER_TERRY, BLACKSMITH_BRUNON, TRADER_VIKTOR, MAGISTER_MARINA);
		addKillId(ANT_CAPTAIN, ANT_WARRIOR_CAPTAIN, MEDUSA, NEER_GHOUL_BERSERKER, OL_MAHUM_CAPTAIN, MARSH_STAKATO_DRONE, TURAK_BUGBEAR_WARRIOR, BREKA_ORC_OVERLORD, TUREK_ORC_WARLORD, LETO_LIZARDMAN_WARRIOR);
		registerQuestItems(DUFNERS_LETTER, TERRYS_1ST_ORDER, TERRYS_2ND_ORDER, TERRYS_LETTER, VIKTORS_LETTER, HAWKEYES_LETTER, MYSTERIOUS_SPIRIT_ORE, OL_MAHUM_SPIRIT_ORE, TUREK_SPIRIT_ORE, ANT_SPIRIT_ORE, TURAK_BUGBEAR_SPIRIT_ORE, TERRY_BOX, VIKTORS_REQUEST, MEDUSA_SCALES, SHILENS_SPIRIT_ORE, ANALYSIS_REQUEST, MARINAS_LETTER, EXPERIMENT_TOOLS, ANALYSIS_RESULT, TERRYS_3RD_ORDER, LIST_OF_HOST, ABYSS_SPIRIT_ORE1, ABYSS_SPIRIT_ORE2, ABYSS_SPIRIT_ORE3, ABYSS_SPIRIT_ORE4, TERRYS_REPORT);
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
			case "ACCEPT":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					if (!hasQuestItems(player, DUFNERS_LETTER))
					{
						giveItems(player, DUFNERS_LETTER, 1);
					}
					
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					if (player.getVariables().getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						giveItems(player, DIMENSIONAL_DIAMOND, 128);
						player.getVariables().set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = "30106-05a.htm";
					}
					else
					{
						htmltext = "30106-05.htm";
					}
				}
				break;
			}
			case "30106-04.htm":
			case "30064-02.html":
			case "30064-07.html":
			case "30064-16.html":
			case "30064-17.html":
			case "30064-19.html":
			case "30684-02.html":
			case "30684-03.html":
			case "30684-04.html":
			case "30684-06.html":
			case "30684-07.html":
			case "30684-08.html":
			case "30684-09.html":
			case "30684-10.html":
			{
				htmltext = evt;
				break;
			}
			case "30064-03.html":
			{
				if (hasQuestItems(player, DUFNERS_LETTER))
				{
					takeItems(player, DUFNERS_LETTER, -1);
					giveItems(player, TERRYS_1ST_ORDER, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30064-06.html":
			{
				if (hasQuestItems(player, TERRYS_1ST_ORDER))
				{
					takeItems(player, TERRYS_1ST_ORDER, -1);
					giveItems(player, TERRYS_2ND_ORDER, 1);
					takeItems(player, MYSTERIOUS_SPIRIT_ORE, -1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "30064-10.html":
			{
				giveItems(player, TERRYS_LETTER, 1);
				takeItems(player, OL_MAHUM_SPIRIT_ORE, -1);
				takeItems(player, TUREK_SPIRIT_ORE, -1);
				takeItems(player, ANT_SPIRIT_ORE, -1);
				takeItems(player, TURAK_BUGBEAR_SPIRIT_ORE, -1);
				takeItems(player, TERRYS_2ND_ORDER, -1);
				giveItems(player, TERRY_BOX, 1);
				qs.setCond(6, true);
				htmltext = evt;
				break;
			}
			case "30064-18.html":
			{
				if (hasQuestItems(player, ANALYSIS_RESULT))
				{
					takeItems(player, ANALYSIS_RESULT, -1);
					giveItems(player, LIST_OF_HOST, 1);
					qs.setCond(15, true);
					htmltext = evt;
				}
				break;
			}
			case "30684-05.html":
			{
				if (hasQuestItems(player, TERRYS_LETTER))
				{
					takeItems(player, TERRYS_LETTER, -1);
					giveItems(player, VIKTORS_LETTER, 1);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "30684-11.html":
			{
				takeItems(player, TERRYS_LETTER, -1);
				takeItems(player, TERRY_BOX, -1);
				takeItems(player, HAWKEYES_LETTER, -1);
				takeItems(player, VIKTORS_LETTER, -1);
				giveItems(player, VIKTORS_REQUEST, 1);
				qs.setCond(9, true);
				htmltext = evt;
				break;
			}
			case "30684-15.html":
			{
				takeItems(player, VIKTORS_REQUEST, -1);
				takeItems(player, MEDUSA_SCALES, -1);
				giveItems(player, SHILENS_SPIRIT_ORE, 1);
				giveItems(player, ANALYSIS_REQUEST, 1);
				qs.setCond(11, true);
				htmltext = evt;
				break;
			}
			case "30715-02.html":
			{
				takeItems(player, SHILENS_SPIRIT_ORE, -1);
				takeItems(player, ANALYSIS_REQUEST, -1);
				giveItems(player, MARINAS_LETTER, 1);
				qs.setCond(12, true);
				htmltext = evt;
				break;
			}
			case "30715-05.html":
			{
				takeItems(player, EXPERIMENT_TOOLS, -1);
				giveItems(player, ANALYSIS_RESULT, 1);
				qs.setCond(14, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			switch (npc.getId())
			{
				case ANT_CAPTAIN:
				{
					if (hasQuestItems(killer, TERRYS_2ND_ORDER) && !hasQuestItems(killer, ANT_SPIRIT_ORE))
					{
						giveItems(killer, ANT_SPIRIT_ORE, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, OL_MAHUM_SPIRIT_ORE, TUREK_SPIRIT_ORE, TURAK_BUGBEAR_SPIRIT_ORE))
						{
							qs.setCond(5);
						}
					}
					break;
				}
				case ANT_WARRIOR_CAPTAIN:
				{
					if (hasQuestItems(killer, LIST_OF_HOST) && !hasQuestItems(killer, ABYSS_SPIRIT_ORE3))
					{
						giveItems(killer, ABYSS_SPIRIT_ORE3, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, ABYSS_SPIRIT_ORE1, ABYSS_SPIRIT_ORE2, ABYSS_SPIRIT_ORE4))
						{
							qs.setCond(16);
						}
					}
					break;
				}
				case MEDUSA:
				{
					if (hasQuestItems(killer, VIKTORS_REQUEST) && (getQuestItemsCount(killer, MEDUSA_SCALES) < 10))
					{
						giveItems(killer, MEDUSA_SCALES, 1);
						if (getQuestItemsCount(killer, MEDUSA_SCALES) >= 10)
						{
							qs.setCond(10, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case NEER_GHOUL_BERSERKER:
				{
					if (hasQuestItems(killer, TERRYS_1ST_ORDER) && !hasQuestItems(killer, MYSTERIOUS_SPIRIT_ORE) && getRandomBoolean())
					{
						giveItems(killer, MYSTERIOUS_SPIRIT_ORE, 1);
						qs.setCond(3, true);
					}
					break;
				}
				case OL_MAHUM_CAPTAIN:
				{
					if (hasQuestItems(killer, TERRYS_2ND_ORDER) && !hasQuestItems(killer, OL_MAHUM_SPIRIT_ORE))
					{
						giveItems(killer, OL_MAHUM_SPIRIT_ORE, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, TUREK_SPIRIT_ORE, ANT_SPIRIT_ORE, TURAK_BUGBEAR_SPIRIT_ORE))
						{
							qs.setCond(5);
						}
					}
					break;
				}
				case MARSH_STAKATO_DRONE:
				{
					if (hasQuestItems(killer, LIST_OF_HOST) && !hasQuestItems(killer, ABYSS_SPIRIT_ORE1))
					{
						giveItems(killer, ABYSS_SPIRIT_ORE1, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, ABYSS_SPIRIT_ORE2, ABYSS_SPIRIT_ORE3, ABYSS_SPIRIT_ORE4))
						{
							qs.setCond(16);
						}
					}
					break;
				}
				case TURAK_BUGBEAR_WARRIOR:
				{
					if (hasQuestItems(killer, TERRYS_2ND_ORDER) && !hasQuestItems(killer, TURAK_BUGBEAR_SPIRIT_ORE))
					{
						giveItems(killer, TURAK_BUGBEAR_SPIRIT_ORE, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, OL_MAHUM_SPIRIT_ORE, TUREK_SPIRIT_ORE, ANT_SPIRIT_ORE))
						{
							qs.setCond(5);
						}
					}
					break;
				}
				case BREKA_ORC_OVERLORD:
				{
					if (hasQuestItems(killer, LIST_OF_HOST) && !hasQuestItems(killer, ABYSS_SPIRIT_ORE2))
					{
						giveItems(killer, ABYSS_SPIRIT_ORE2, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, ABYSS_SPIRIT_ORE1, ABYSS_SPIRIT_ORE3, ABYSS_SPIRIT_ORE4))
						{
							qs.setCond(16);
						}
					}
					break;
				}
				case TUREK_ORC_WARLORD:
				{
					if (hasQuestItems(killer, TERRYS_2ND_ORDER) && !hasQuestItems(killer, TUREK_SPIRIT_ORE))
					{
						giveItems(killer, TUREK_SPIRIT_ORE, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, OL_MAHUM_SPIRIT_ORE, ANT_SPIRIT_ORE, TURAK_BUGBEAR_SPIRIT_ORE))
						{
							qs.setCond(5);
						}
					}
					break;
				}
				case LETO_LIZARDMAN_WARRIOR:
				{
					if (hasQuestItems(killer, LIST_OF_HOST) && !hasQuestItems(killer, ABYSS_SPIRIT_ORE4))
					{
						giveItems(killer, ABYSS_SPIRIT_ORE4, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, ABYSS_SPIRIT_ORE1, ABYSS_SPIRIT_ORE2, ABYSS_SPIRIT_ORE3))
						{
							qs.setCond(16);
						}
					}
					break;
				}
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == MASTER_DUFNER)
			{
				if ((player.getPlayerClass() == PlayerClass.ROGUE) || (player.getPlayerClass() == PlayerClass.ELVEN_SCOUT) || (player.getPlayerClass() == PlayerClass.ASSASSIN))
				{
					if (player.getLevel() < MIN_LEVEL)
					{
						htmltext = "30106-02.html";
					}
					else
					{
						htmltext = "30106-03.htm";
					}
				}
				else
				{
					htmltext = "30106-01.html";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MASTER_DUFNER:
				{
					if (hasQuestItems(player, DUFNERS_LETTER) && !hasQuestItems(player, TERRYS_REPORT))
					{
						htmltext = "30106-06.html";
					}
					else if (!hasAtLeastOneQuestItem(player, DUFNERS_LETTER, TERRYS_REPORT))
					{
						htmltext = "30106-07.html";
					}
					else if (hasQuestItems(player, TERRYS_REPORT) && !hasQuestItems(player, DUFNERS_LETTER))
					{
						giveAdena(player, 187606, true);
						giveItems(player, MARK_OF_SEEKER, 1);
						addExpAndSp(player, 1029478, 66768);
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "30106-08.html";
					}
					break;
				}
				case MASTER_TERRY:
				{
					if (hasQuestItems(player, DUFNERS_LETTER))
					{
						htmltext = "30064-01.html";
					}
					else if (hasQuestItems(player, TERRYS_1ST_ORDER))
					{
						if (!hasQuestItems(player, MYSTERIOUS_SPIRIT_ORE))
						{
							htmltext = "30064-04.html";
						}
						else
						{
							htmltext = "30064-05.html";
						}
					}
					else if (hasQuestItems(player, TERRYS_2ND_ORDER))
					{
						if ((getQuestItemsCount(player, OL_MAHUM_SPIRIT_ORE) + getQuestItemsCount(player, TUREK_SPIRIT_ORE) + getQuestItemsCount(player, ANT_SPIRIT_ORE) + getQuestItemsCount(player, TURAK_BUGBEAR_SPIRIT_ORE)) < 4)
						{
							htmltext = "30064-08.html";
						}
						else
						{
							htmltext = "30064-09.html";
						}
					}
					else if (hasQuestItems(player, TERRYS_LETTER))
					{
						htmltext = "30064-11.html";
					}
					else if (hasQuestItems(player, VIKTORS_LETTER))
					{
						takeItems(player, VIKTORS_LETTER, -1);
						giveItems(player, HAWKEYES_LETTER, 1);
						qs.setCond(8, true);
						htmltext = "30064-12.html";
					}
					else if (hasQuestItems(player, HAWKEYES_LETTER))
					{
						htmltext = "30064-13.html";
					}
					else if (hasAtLeastOneQuestItem(player, VIKTORS_REQUEST, ANALYSIS_REQUEST, MARINAS_LETTER, EXPERIMENT_TOOLS))
					{
						htmltext = "30064-14.html";
					}
					else if (hasQuestItems(player, ANALYSIS_RESULT))
					{
						htmltext = "30064-15.html";
					}
					else if (hasQuestItems(player, TERRYS_3RD_ORDER))
					{
						if (player.getLevel() < LEVEL)
						{
							htmltext = "30064-20.html";
						}
						else
						{
							takeItems(player, TERRYS_3RD_ORDER, 1);
							giveItems(player, LIST_OF_HOST, 1);
							qs.setCond(15, true);
							htmltext = "30064-21.html";
						}
					}
					else if (hasQuestItems(player, LIST_OF_HOST))
					{
						if ((getQuestItemsCount(player, ABYSS_SPIRIT_ORE1) + getQuestItemsCount(player, ABYSS_SPIRIT_ORE2) + getQuestItemsCount(player, ABYSS_SPIRIT_ORE3) + getQuestItemsCount(player, ABYSS_SPIRIT_ORE4)) < 4)
						{
							htmltext = "30064-22.html";
						}
						else
						{
							takeItems(player, LIST_OF_HOST, -1);
							takeItems(player, ABYSS_SPIRIT_ORE1, -1);
							takeItems(player, ABYSS_SPIRIT_ORE2, -1);
							takeItems(player, ABYSS_SPIRIT_ORE3, -1);
							takeItems(player, ABYSS_SPIRIT_ORE4, -1);
							giveItems(player, TERRYS_REPORT, 1);
							qs.setCond(17, true);
							htmltext = "30064-23.html";
						}
					}
					else if (hasQuestItems(player, TERRYS_REPORT))
					{
						htmltext = "30064-24.html";
					}
					break;
				}
				case BLACKSMITH_BRUNON:
				{
					if (hasQuestItems(player, MARINAS_LETTER))
					{
						takeItems(player, MARINAS_LETTER, -1);
						giveItems(player, EXPERIMENT_TOOLS, 1);
						qs.setCond(13, true);
						htmltext = "30526-01.html";
					}
					else if (hasQuestItems(player, EXPERIMENT_TOOLS))
					{
						htmltext = "30526-02.html";
					}
					break;
				}
				case TRADER_VIKTOR:
				{
					if (hasQuestItems(player, TERRYS_LETTER))
					{
						htmltext = "30684-01.html";
					}
					else if (hasQuestItems(player, HAWKEYES_LETTER))
					{
						htmltext = "30684-12.html";
					}
					else if (hasQuestItems(player, VIKTORS_REQUEST))
					{
						if (getQuestItemsCount(player, MEDUSA_SCALES) < 10)
						{
							htmltext = "30684-13.html";
						}
						else
						{
							htmltext = "30684-14.html";
						}
					}
					else if (hasQuestItems(player, SHILENS_SPIRIT_ORE, ANALYSIS_REQUEST))
					{
						htmltext = "30684-16.html";
					}
					else if (hasQuestItems(player, MARINAS_LETTER, EXPERIMENT_TOOLS, ANALYSIS_REQUEST, TERRYS_REPORT))
					{
						htmltext = "30684-17.html";
					}
					else if (hasQuestItems(player, VIKTORS_LETTER))
					{
						htmltext = "30684-05.html";
					}
					break;
				}
				case MAGISTER_MARINA:
				{
					if (hasQuestItems(player, SHILENS_SPIRIT_ORE, ANALYSIS_REQUEST))
					{
						htmltext = "30715-01.html";
					}
					else if (hasQuestItems(player, MARINAS_LETTER))
					{
						htmltext = "30715-03.html";
					}
					else if (hasQuestItems(player, EXPERIMENT_TOOLS))
					{
						htmltext = "30715-04.html";
					}
					else if (hasQuestItems(player, ANALYSIS_RESULT))
					{
						htmltext = "30715-06.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == MASTER_DUFNER)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
}
