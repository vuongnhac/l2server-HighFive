#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00228_TestOfMagus : Quest
{
	
	private const int PARINA = 30391;
	private const int EARTH_SNAKE = 30409;
	private const int FLAME_SALAMANDER = 30411;
	private const int WIND_SYLPH = 30412;
	private const int WATER_UNDINE = 30413;
	private const int ELDER_CASIAN = 30612;
	private const int BARD_RUKAL = 30629;
	
	
	private const int RUKALS_LETTER = 2841;
	private const int PARINAS_LETTER = 2842;
	private const int LILAC_CHARM = 2843;
	private const int GOLDEN_SEED_1ST = 2844;
	private const int GOLDEN_SEED_2ND = 2845;
	private const int GOLDEN_SEED_3RD = 2846;
	private const int SCORE_OF_ELEMENTS = 2847;
	private const int DAZZLING_DROP = 2848;
	private const int FLAME_CRYSTAL = 2849;
	private const int HARPYS_FEATHER = 2850;
	private const int WYRMS_WINGBONE = 2851;
	private const int WINDSUS_MANE = 2852;
	private const int ENCHANTED_MONSTER_EYE_SHELL = 2853;
	private const int ENCHANTED_GOLEM_POWDER = 2854;
	private const int ENCHANTED_IRON_GOLEM_SCRAP = 2855;
	private const int TONE_OF_WATER = 2856;
	private const int TONE_OF_FIRE = 2857;
	private const int TONE_OF_WIND = 2858;
	private const int TONE_OF_EARTH = 2859;
	private const int SALAMANDER_CHARM = 2860;
	private const int SYLPH_CHARM = 2861;
	private const int UNDINE_CHARM = 2862;
	private const int SERPENT_CHARM = 2863;
	
	
	private const int MARK_OF_MAGUS = 2840;
	private const int DIMENSIONAL_DIAMOND = 7562;
	
	
	private const int HARPY = 20145;
	private const int MARSH_STAKATO = 20157;
	private const int WYRM = 20176;
	private const int MARSH_STAKATO_WORKER = 20230;
	private const int TOAD_LORD = 20231;
	private const int MARSH_STAKATO_SOLDIER = 20232;
	private const int MARSH_STAKATO_DRONE = 20234;
	private const int WINDSUS = 20553;
	private const int ENCHANTED_MONSTEREYE = 20564;
	private const int ENCHANTED_STOLEN_GOLEM = 20565;
	private const int ENCHANTED_IRON_GOLEM = 20566;
	
	
	private const int SINGING_FLOWER_PHANTASM = 27095;
	private const int SINGING_FLOWER_NIGTMATE = 27096;
	private const int SINGING_FLOWER_DARKLING = 27097;
	private const int GHOST_FIRE = 27098;
	
	
	private const int MIN_LEVEL = 39;
	
	public Q00228_TestOfMagus()
	{
		Id=228;
		addStartNpc(BARD_RUKAL);
		addTalkId(BARD_RUKAL, PARINA, EARTH_SNAKE, FLAME_SALAMANDER, WIND_SYLPH, WATER_UNDINE, ELDER_CASIAN);
		addKillId(HARPY, MARSH_STAKATO, WYRM, MARSH_STAKATO_WORKER, TOAD_LORD, MARSH_STAKATO_SOLDIER, MARSH_STAKATO_DRONE, WINDSUS, ENCHANTED_MONSTEREYE, ENCHANTED_STOLEN_GOLEM, ENCHANTED_IRON_GOLEM, SINGING_FLOWER_PHANTASM, SINGING_FLOWER_NIGTMATE, SINGING_FLOWER_DARKLING, GHOST_FIRE);
		registerQuestItems(RUKALS_LETTER, PARINAS_LETTER, LILAC_CHARM, GOLDEN_SEED_1ST, GOLDEN_SEED_2ND, GOLDEN_SEED_3RD, SCORE_OF_ELEMENTS, DAZZLING_DROP, FLAME_CRYSTAL, HARPYS_FEATHER, WYRMS_WINGBONE, WINDSUS_MANE, ENCHANTED_MONSTER_EYE_SHELL, ENCHANTED_GOLEM_POWDER, ENCHANTED_IRON_GOLEM_SCRAP, TONE_OF_WATER, TONE_OF_FIRE, TONE_OF_WIND, TONE_OF_EARTH, SALAMANDER_CHARM, SYLPH_CHARM, UNDINE_CHARM, SERPENT_CHARM);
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
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					giveItems(player, RUKALS_LETTER, 1);
					if (player.getVariables().getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						giveItems(player, DIMENSIONAL_DIAMOND, 122);
						player.getVariables().set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = "30629-04a.htm";
					}
					else
					{
						htmltext = "30629-04.htm";
					}
				}
				break;
			}
			case "30629-09.html":
			case "30409-02.html":
			{
				htmltext = evt;
				break;
			}
			case "30629-10.html":
			{
				if (hasQuestItems(player, GOLDEN_SEED_3RD))
				{
					takeItems(player, LILAC_CHARM, -1);
					takeItems(player, GOLDEN_SEED_1ST, -1);
					takeItems(player, GOLDEN_SEED_2ND, -1);
					takeItems(player, GOLDEN_SEED_3RD, -1);
					giveItems(player, SCORE_OF_ELEMENTS, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "30391-02.html":
			{
				if (hasQuestItems(player, RUKALS_LETTER))
				{
					takeItems(player, RUKALS_LETTER, -1);
					giveItems(player, PARINAS_LETTER, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30409-03.html":
			{
				giveItems(player, SERPENT_CHARM, 1);
				htmltext = evt;
				break;
			}
			case "30412-02.html":
			{
				giveItems(player, SYLPH_CHARM, 1);
				htmltext = evt;
				break;
			}
			case "30612-02.html":
			{
				takeItems(player, PARINAS_LETTER, -1);
				giveItems(player, LILAC_CHARM, 1);
				qs.setCond(3, true);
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
				case HARPY:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, SYLPH_CHARM) && (getQuestItemsCount(killer, HARPYS_FEATHER) < 20))
					{
						giveItems(killer, HARPYS_FEATHER, 1);
						if (getQuestItemsCount(killer, HARPYS_FEATHER) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case MARSH_STAKATO:
				case MARSH_STAKATO_WORKER:
				case TOAD_LORD:
				case MARSH_STAKATO_SOLDIER:
				case MARSH_STAKATO_DRONE:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, UNDINE_CHARM) && (getQuestItemsCount(killer, DAZZLING_DROP) < 20))
					{
						giveItems(killer, DAZZLING_DROP, 1);
						if (getQuestItemsCount(killer, DAZZLING_DROP) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case WYRM:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, SYLPH_CHARM) && (getQuestItemsCount(killer, WYRMS_WINGBONE) < 10) && getRandomBoolean())
					{
						giveItems(killer, WYRMS_WINGBONE, 1);
						if (getQuestItemsCount(killer, WYRMS_WINGBONE) >= 10)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case WINDSUS:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, SYLPH_CHARM) && (getQuestItemsCount(killer, WINDSUS_MANE) < 10) && getRandomBoolean())
					{
						giveItems(killer, WINDSUS_MANE, 1);
						if (getQuestItemsCount(killer, WINDSUS_MANE) >= 10)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case ENCHANTED_MONSTEREYE:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, SERPENT_CHARM) && (getQuestItemsCount(killer, ENCHANTED_MONSTER_EYE_SHELL) < 10))
					{
						giveItems(killer, ENCHANTED_MONSTER_EYE_SHELL, 1);
						if (getQuestItemsCount(killer, ENCHANTED_MONSTER_EYE_SHELL) >= 10)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case ENCHANTED_STOLEN_GOLEM:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, SERPENT_CHARM) && (getQuestItemsCount(killer, ENCHANTED_GOLEM_POWDER) < 10))
					{
						giveItems(killer, ENCHANTED_GOLEM_POWDER, 1);
						if (getQuestItemsCount(killer, ENCHANTED_GOLEM_POWDER) >= 10)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case ENCHANTED_IRON_GOLEM:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, SERPENT_CHARM) && (getQuestItemsCount(killer, ENCHANTED_IRON_GOLEM_SCRAP) < 10))
					{
						giveItems(killer, ENCHANTED_IRON_GOLEM_SCRAP, 1);
						if (getQuestItemsCount(killer, ENCHANTED_IRON_GOLEM_SCRAP) >= 10)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case SINGING_FLOWER_PHANTASM:
				{
					if (hasQuestItems(killer, LILAC_CHARM) && !hasQuestItems(killer, GOLDEN_SEED_1ST))
					{
						giveItems(killer, GOLDEN_SEED_1ST, 1);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.I_AM_A_TREE_OF_NOTHING_A_TREE_THAT_KNOWS_WHERE_TO_RETURN));
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, GOLDEN_SEED_2ND, GOLDEN_SEED_3RD))
						{
							qs.setCond(4);
						}
					}
					break;
				}
				case SINGING_FLOWER_NIGTMATE:
				{
					if (hasQuestItems(killer, LILAC_CHARM) && !hasQuestItems(killer, GOLDEN_SEED_2ND))
					{
						giveItems(killer, GOLDEN_SEED_2ND, 1);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.I_AM_A_CREATURE_THAT_SHOWS_THE_TRUTH_OF_THE_PLACE_DEEP_IN_MY_HEART));
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, GOLDEN_SEED_1ST, GOLDEN_SEED_3RD))
						{
							qs.setCond(4);
						}
					}
					break;
				}
				case SINGING_FLOWER_DARKLING:
				{
					if (hasQuestItems(killer, LILAC_CHARM) && !hasQuestItems(killer, GOLDEN_SEED_3RD))
					{
						giveItems(killer, GOLDEN_SEED_3RD, 1);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.I_AM_A_MIRROR_OF_DARKNESS_A_VIRTUAL_IMAGE_OF_DARKNESS));
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						if (hasQuestItems(killer, GOLDEN_SEED_1ST, GOLDEN_SEED_2ND))
						{
							qs.setCond(4);
						}
					}
					break;
				}
				case GHOST_FIRE:
				{
					if (hasQuestItems(killer, SCORE_OF_ELEMENTS, SALAMANDER_CHARM) && (getQuestItemsCount(killer, FLAME_CRYSTAL) < 5) && getRandomBoolean())
					{
						giveItems(killer, FLAME_CRYSTAL, 1);
						if (getQuestItemsCount(killer, FLAME_CRYSTAL) >= 5)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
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
			if (npc.getId() == BARD_RUKAL)
			{
				if ((player.getPlayerClass() == PlayerClass.WIZARD) || (player.getPlayerClass() == PlayerClass.ELVEN_WIZARD) || (player.getPlayerClass() == PlayerClass.DARK_WIZARD))
				{
					if (player.getLevel() < MIN_LEVEL)
					{
						htmltext = "30629-02.html";
					}
					else
					{
						htmltext = "30629-03.htm";
					}
				}
				else
				{
					htmltext = "30629-01.html";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case BARD_RUKAL:
				{
					if (hasQuestItems(player, RUKALS_LETTER))
					{
						htmltext = "30629-05.html";
					}
					else if (hasQuestItems(player, PARINAS_LETTER))
					{
						htmltext = "30629-06.html";
					}
					else if (hasQuestItems(player, LILAC_CHARM))
					{
						if (hasQuestItems(player, GOLDEN_SEED_1ST, GOLDEN_SEED_2ND, GOLDEN_SEED_3RD))
						{
							htmltext = "30629-08.html";
						}
						else
						{
							htmltext = "30629-07.html";
						}
					}
					else if (hasQuestItems(player, SCORE_OF_ELEMENTS))
					{
						if (hasQuestItems(player, TONE_OF_WATER, TONE_OF_FIRE, TONE_OF_WIND, TONE_OF_EARTH))
						{
							giveAdena(player, 372154, true);
							giveItems(player, MARK_OF_MAGUS, 1);
							addExpAndSp(player, 2058244, 141240);
							qs.exitQuest(false, true);
							player.sendPacket(new SocialAction(player.getObjectId(), 3));
							htmltext = "30629-12.html";
						}
						else
						{
							htmltext = "30629-11.html";
						}
					}
					break;
				}
				case PARINA:
				{
					if (hasQuestItems(player, RUKALS_LETTER))
					{
						htmltext = "30391-01.html";
					}
					else if (hasQuestItems(player, PARINAS_LETTER))
					{
						htmltext = "30391-03.html";
					}
					else if (hasQuestItems(player, LILAC_CHARM))
					{
						htmltext = "30391-04.html";
					}
					else if (hasQuestItems(player, SCORE_OF_ELEMENTS))
					{
						htmltext = "30391-05.html";
					}
					break;
				}
				case EARTH_SNAKE:
				{
					if (hasQuestItems(player, SCORE_OF_ELEMENTS))
					{
						if (!hasAtLeastOneQuestItem(player, TONE_OF_EARTH, SERPENT_CHARM))
						{
							htmltext = "30409-01.html";
						}
						else if (hasQuestItems(player, SERPENT_CHARM))
						{
							if ((getQuestItemsCount(player, ENCHANTED_MONSTER_EYE_SHELL) >= 10) && (getQuestItemsCount(player, ENCHANTED_GOLEM_POWDER) >= 10) && (getQuestItemsCount(player, ENCHANTED_IRON_GOLEM_SCRAP) >= 10))
							{
								takeItems(player, ENCHANTED_MONSTER_EYE_SHELL, -1);
								takeItems(player, ENCHANTED_GOLEM_POWDER, -1);
								takeItems(player, ENCHANTED_IRON_GOLEM_SCRAP, -1);
								giveItems(player, TONE_OF_EARTH, 1);
								takeItems(player, SERPENT_CHARM, -1);
								if (hasQuestItems(player, TONE_OF_FIRE, TONE_OF_WATER, TONE_OF_WIND))
								{
									qs.setCond(6, true);
								}
								
								htmltext = "30409-05.html";
							}
							else
							{
								htmltext = "30409-04.html";
							}
						}
						else if (hasQuestItems(player, TONE_OF_EARTH) && !hasQuestItems(player, SERPENT_CHARM))
						{
							htmltext = "30409-06.html";
						}
					}
					break;
				}
				case FLAME_SALAMANDER:
				{
					if (hasQuestItems(player, SCORE_OF_ELEMENTS))
					{
						if (!hasAtLeastOneQuestItem(player, TONE_OF_FIRE, SALAMANDER_CHARM))
						{
							htmltext = "30411-01.html";
							giveItems(player, SALAMANDER_CHARM, 1);
						}
						else if (hasQuestItems(player, SALAMANDER_CHARM))
						{
							if (getQuestItemsCount(player, FLAME_CRYSTAL) < 5)
							{
								htmltext = "30411-02.html";
							}
							else
							{
								takeItems(player, FLAME_CRYSTAL, -1);
								giveItems(player, TONE_OF_FIRE, 1);
								takeItems(player, SALAMANDER_CHARM, -1);
								if (hasQuestItems(player, TONE_OF_WATER, TONE_OF_WIND, TONE_OF_EARTH))
								{
									qs.setCond(6, true);
								}
								
								htmltext = "30411-03.html";
							}
						}
						else if (hasQuestItems(player, TONE_OF_FIRE) && !hasQuestItems(player, SALAMANDER_CHARM))
						{
							htmltext = "30411-04.html";
						}
					}
					break;
				}
				case WIND_SYLPH:
				{
					if (hasQuestItems(player, SCORE_OF_ELEMENTS))
					{
						if (!hasAtLeastOneQuestItem(player, TONE_OF_WIND, SYLPH_CHARM))
						{
							htmltext = "30412-01.html";
						}
						else if (hasQuestItems(player, SYLPH_CHARM))
						{
							if ((getQuestItemsCount(player, HARPYS_FEATHER) >= 20) && (getQuestItemsCount(player, WYRMS_WINGBONE) >= 10) && (getQuestItemsCount(player, WINDSUS_MANE) >= 10))
							{
								takeItems(player, HARPYS_FEATHER, -1);
								takeItems(player, WYRMS_WINGBONE, -1);
								takeItems(player, WINDSUS_MANE, -1);
								giveItems(player, TONE_OF_WIND, 1);
								takeItems(player, SYLPH_CHARM, -1);
								if (hasQuestItems(player, TONE_OF_WATER, TONE_OF_FIRE, TONE_OF_EARTH))
								{
									qs.setCond(6, true);
								}
								
								htmltext = "30412-04.html";
							}
							else
							{
								htmltext = "30412-03.html";
							}
						}
						else if (hasQuestItems(player, TONE_OF_WIND) && !hasQuestItems(player, SYLPH_CHARM))
						{
							htmltext = "30412-05.html";
						}
					}
					break;
				}
				case WATER_UNDINE:
				{
					if (hasQuestItems(player, SCORE_OF_ELEMENTS))
					{
						if (!hasAtLeastOneQuestItem(player, TONE_OF_WATER, UNDINE_CHARM))
						{
							htmltext = "30413-01.html";
							giveItems(player, UNDINE_CHARM, 1);
						}
						else if (hasQuestItems(player, UNDINE_CHARM))
						{
							if (getQuestItemsCount(player, DAZZLING_DROP) < 20)
							{
								htmltext = "30413-02.html";
							}
							else
							{
								takeItems(player, DAZZLING_DROP, -1);
								giveItems(player, TONE_OF_WATER, 1);
								takeItems(player, UNDINE_CHARM, -1);
								if (hasQuestItems(player, TONE_OF_FIRE, TONE_OF_WIND, TONE_OF_EARTH))
								{
									qs.setCond(6, true);
								}
								
								htmltext = "30413-03.html";
							}
						}
						else if (hasQuestItems(player, TONE_OF_WATER) && !hasQuestItems(player, UNDINE_CHARM))
						{
							htmltext = "30413-04.html";
						}
					}
					break;
				}
				case ELDER_CASIAN:
				{
					if (hasQuestItems(player, PARINAS_LETTER))
					{
						htmltext = "30612-01.html";
					}
					else if (hasQuestItems(player, LILAC_CHARM))
					{
						if (hasQuestItems(player, GOLDEN_SEED_1ST, GOLDEN_SEED_2ND, GOLDEN_SEED_3RD))
						{
							htmltext = "30612-04.html";
						}
						else
						{
							htmltext = "30612-03.html";
						}
					}
					else if (hasQuestItems(player, SCORE_OF_ELEMENTS))
					{
						htmltext = "30612-05.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == BARD_RUKAL)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
}
