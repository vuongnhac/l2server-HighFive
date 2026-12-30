#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00415_PathOfTheOrcMonk : Quest
{
	
	private const int PREFECT_KASMAN = 30501;
	private const int GANTAKI_ZU_URUTU = 30587;
	private const int KHAVATARI_ROSHEEK = 30590;
	private const int KHAVATARI_TORUKU = 30591;
	private const int SEER_MOIRA = 31979;
	private const int KHAVATARI_AREN = 32056;
	
	
	private const int POMEGRANATE = 1593;
	private const int LEATHER_POUCH_1ST = 1594;
	private const int LEATHER_POUCH_2ND = 1595;
	private const int LEATHER_POUCH_3RD = 1596;
	private const int LEATHER_POUCH_1ST_FULL = 1597;
	private const int LEATHER_POUCH_2ND_FULL = 1598;
	private const int LEATHER_POUCH_3RD_FULL = 1599;
	private const int KASHA_BEAR_CLAW = 1600;
	private const int KASHA_BLADE_SPIDER_TALON = 1601;
	private const int SCARLET_SALAMANDER_SCALE = 1602;
	private const int FIERY_SPIRIT_SCROLL = 1603;
	private const int ROSHEEKS_LETTER = 1604;
	private const int GANTAKIS_LETTRT_OF_RECOMMENDATION = 1605;
	private const int FIG = 1606;
	private const int LEATHER_POUCH_4TF = 1607;
	private const int LEATHER_POUCH_4TF_FULL = 1608;
	private const int VUKU_ORK_TUSK = 1609;
	private const int RATMAN_FANG = 1610;
	private const int LANGK_LIZARDMAN_TOOTH = 1611;
	private const int FELIM_LIZARDMAN_TOOTH = 1612;
	private const int IRON_WILL_SCROLL = 1613;
	private const int TORUKUS_LETTER = 1614;
	private const int KASHA_SPIDERS_TOOTH = 8545;
	private const int HORN_OF_BAAR_DRE_VANUL = 8546;
	
	
	private const int KHAVATARI_TOTEM = 1615;
	
	
	private const int FELIM_LIZARDMAN_WARRIOR = 20014;
	private const int VUKU_ORC_FIGHTER = 20017;
	private const int LANGK_LIZZARDMAN_WARRIOR = 20024;
	private const int RATMAN_WARRIOR = 20359;
	private const int SCARLET_SALAMANDER = 20415;
	private const int KASHA_FANG_SPIDER = 20476;
	private const int KASHA_BLADE_SPIDER = 20478;
	private const int KASHA_BEAR = 20479;
	private const int BAAR_DRE_VANUL = 21118;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00415_PathOfTheOrcMonk()
	{
		Id=415;
		addStartNpc(GANTAKI_ZU_URUTU);
		addTalkId(GANTAKI_ZU_URUTU, PREFECT_KASMAN, KHAVATARI_ROSHEEK, KHAVATARI_TORUKU, SEER_MOIRA, KHAVATARI_AREN);
		addAttackId(FELIM_LIZARDMAN_WARRIOR, VUKU_ORC_FIGHTER, LANGK_LIZZARDMAN_WARRIOR, RATMAN_WARRIOR, SCARLET_SALAMANDER, KASHA_BLADE_SPIDER, KASHA_BEAR);
		addKillId(FELIM_LIZARDMAN_WARRIOR, VUKU_ORC_FIGHTER, LANGK_LIZZARDMAN_WARRIOR, RATMAN_WARRIOR, SCARLET_SALAMANDER, KASHA_FANG_SPIDER, KASHA_BLADE_SPIDER, KASHA_BEAR, BAAR_DRE_VANUL);
		registerQuestItems(POMEGRANATE, LEATHER_POUCH_1ST, LEATHER_POUCH_2ND, LEATHER_POUCH_3RD, LEATHER_POUCH_1ST_FULL, LEATHER_POUCH_2ND_FULL, LEATHER_POUCH_3RD_FULL, KASHA_BEAR_CLAW, KASHA_BLADE_SPIDER_TALON, SCARLET_SALAMANDER_SCALE, FIERY_SPIRIT_SCROLL, ROSHEEKS_LETTER, GANTAKIS_LETTRT_OF_RECOMMENDATION, FIG, LEATHER_POUCH_4TF, LEATHER_POUCH_4TF_FULL, VUKU_ORK_TUSK, RATMAN_FANG, LANGK_LIZARDMAN_TOOTH, FELIM_LIZARDMAN_TOOTH, IRON_WILL_SCROLL, TORUKUS_LETTER, KASHA_SPIDERS_TOOTH, HORN_OF_BAAR_DRE_VANUL);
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
				if (player.getPlayerClass() == PlayerClass.ORC_FIGHTER)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, KHAVATARI_TOTEM))
						{
							htmltext = "gantaki_zu_urutu_q0415_04.htm";
						}
						else
						{
							htmltext = "gantaki_zu_urutu_q0415_05.htm";
						}
					}
					else
					{
						htmltext = "gantaki_zu_urutu_q0415_03.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.ORC_MONK)
				{
					htmltext = "gantaki_zu_urutu_q0415_02a.htm";
				}
				else
				{
					htmltext = "gantaki_zu_urutu_q0415_02.htm";
				}
				break;
			}
			case "gantaki_zu_urutu_q0415_06.htm":
			{
				qs.startQuest();
				giveItems(player, POMEGRANATE, 1);
				htmltext = evt;
				break;
			}
			case "gantaki_zu_urutu_q0415_09b.html":
			{
				if (hasQuestItems(player, FIERY_SPIRIT_SCROLL, ROSHEEKS_LETTER))
				{
					takeItems(player, ROSHEEKS_LETTER, -1);
					giveItems(player, GANTAKIS_LETTRT_OF_RECOMMENDATION, 1);
					qs.setCond(9);
					htmltext = evt;
				}
				break;
			}
			case "gantaki_zu_urutu_q0415_09c.html":
			{
				if (hasQuestItems(player, FIERY_SPIRIT_SCROLL, ROSHEEKS_LETTER))
				{
					takeItems(player, ROSHEEKS_LETTER, -1);
					qs.setMemoState(2);
					qs.setCond(14);
					htmltext = evt;
				}
				break;
			}
			case "seer_moirase_q0415_02.html":
			{
				if (qs.isMemoState(5))
				{
					htmltext = evt;
				}
				break;
			}
			case "seer_moirase_q0415_03.html":
			{
				if (qs.isMemoState(5))
				{
					giveAdena(player, 81900, true);
					giveItems(player, KHAVATARI_TOTEM, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 12646);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 15995);
					}
					else
					{
						addExpAndSp(player, 295862, 19344);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "seer_moirase_q0415_04.html":
			{
				if (qs.isMemoState(5))
				{
					qs.setCond(20);
					htmltext = evt;
				}
				break;
			}
			case "kavatari_aren_q0415_02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "kavatari_aren_q0415_03.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(15);
					htmltext = evt;
				}
				break;
			}
			case "kavatari_aren_q0415_08.html":
			{
				if (qs.isMemoState(4) && (getQuestItemsCount(player, HORN_OF_BAAR_DRE_VANUL) >= 1))
				{
					takeItems(player, HORN_OF_BAAR_DRE_VANUL, -1);
					qs.setMemoState(5);
					qs.setCond(19);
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
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == GANTAKI_ZU_URUTU)
			{
				htmltext = "gantaki_zu_urutu_q0415_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case GANTAKI_ZU_URUTU:
				{
					long letterCount = getQuestItemsCount(player, LEATHER_POUCH_1ST, LEATHER_POUCH_2ND, LEATHER_POUCH_3RD, LEATHER_POUCH_1ST_FULL, LEATHER_POUCH_2ND_FULL, LEATHER_POUCH_3RD_FULL);
					if (memoState == 2)
					{
						htmltext = "gantaki_zu_urutu_q0415_09c.html";
					}
					else if (hasQuestItems(player, POMEGRANATE) && !hasAtLeastOneQuestItem(player, FIERY_SPIRIT_SCROLL, GANTAKIS_LETTRT_OF_RECOMMENDATION, ROSHEEKS_LETTER) && (letterCount == 0))
					{
						htmltext = "gantaki_zu_urutu_q0415_07.html";
					}
					else if (!hasAtLeastOneQuestItem(player, FIERY_SPIRIT_SCROLL, POMEGRANATE, GANTAKIS_LETTRT_OF_RECOMMENDATION, ROSHEEKS_LETTER) && (letterCount == 1))
					{
						htmltext = "gantaki_zu_urutu_q0415_08.html";
					}
					else if (hasQuestItems(player, FIERY_SPIRIT_SCROLL, ROSHEEKS_LETTER) && !hasAtLeastOneQuestItem(player, POMEGRANATE, GANTAKIS_LETTRT_OF_RECOMMENDATION) && (letterCount == 0))
					{
						htmltext = "gantaki_zu_urutu_q0415_09a.html";
					}
					else if (memoState < 2)
					{
						if (hasQuestItems(player, FIERY_SPIRIT_SCROLL, GANTAKIS_LETTRT_OF_RECOMMENDATION) && !hasAtLeastOneQuestItem(player, POMEGRANATE, ROSHEEKS_LETTER) && (letterCount == 0))
						{
							htmltext = "gantaki_zu_urutu_q0415_10.html";
						}
						else if (hasQuestItems(player, FIERY_SPIRIT_SCROLL) && !hasAtLeastOneQuestItem(player, POMEGRANATE, GANTAKIS_LETTRT_OF_RECOMMENDATION, ROSHEEKS_LETTER) && (letterCount == 0))
						{
							htmltext = "gantaki_zu_urutu_q0415_11.html";
						}
					}
					break;
				}
				case PREFECT_KASMAN:
				{
					if (hasQuestItems(player, GANTAKIS_LETTRT_OF_RECOMMENDATION))
					{
						takeItems(player, GANTAKIS_LETTRT_OF_RECOMMENDATION, -1);
						giveItems(player, FIG, 1);
						qs.setCond(10);
						htmltext = "prefect_kasman_q0415_01.html";
					}
					else if (hasQuestItems(player, FIG) && !hasAtLeastOneQuestItem(player, LEATHER_POUCH_4TF, LEATHER_POUCH_4TF_FULL))
					{
						htmltext = "prefect_kasman_q0415_02.html";
					}
					else if (!hasQuestItems(player, FIG) && hasAtLeastOneQuestItem(player, LEATHER_POUCH_4TF, LEATHER_POUCH_4TF_FULL))
					{
						htmltext = "prefect_kasman_q0415_03.html";
					}
					else if (hasQuestItems(player, IRON_WILL_SCROLL))
					{
						giveAdena(player, 163800, true);
						giveItems(player, KHAVATARI_TOTEM, 1);
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 320534, 25292);
						}
						else if (level == 19)
						{
							addExpAndSp(player, 456128, 31990);
						}
						else
						{
							addExpAndSp(player, 591724, 38688);
						}
						
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "prefect_kasman_q0415_04.html";
					}
					break;
				}
				case KHAVATARI_ROSHEEK:
				{
					if (hasQuestItems(player, POMEGRANATE))
					{
						takeItems(player, POMEGRANATE, -1);
						giveItems(player, LEATHER_POUCH_1ST, 1);
						qs.setCond(2);
						htmltext = "khavatari_rosheek_q0415_01.html";
					}
					else if (hasQuestItems(player, LEATHER_POUCH_1ST) && !hasQuestItems(player, LEATHER_POUCH_1ST_FULL))
					{
						htmltext = "khavatari_rosheek_q0415_02.html";
					}
					else if (!hasQuestItems(player, LEATHER_POUCH_1ST) && hasQuestItems(player, LEATHER_POUCH_1ST_FULL))
					{
						giveItems(player, LEATHER_POUCH_2ND, 1);
						takeItems(player, LEATHER_POUCH_1ST_FULL, -1);
						qs.setCond(4);
						htmltext = "khavatari_rosheek_q0415_03.html";
					}
					else if (hasQuestItems(player, LEATHER_POUCH_2ND) && !hasQuestItems(player, LEATHER_POUCH_2ND_FULL))
					{
						htmltext = "khavatari_rosheek_q0415_04.html";
					}
					else if (!hasQuestItems(player, LEATHER_POUCH_2ND) && hasQuestItems(player, LEATHER_POUCH_2ND_FULL))
					{
						giveItems(player, LEATHER_POUCH_3RD, 1);
						takeItems(player, LEATHER_POUCH_2ND_FULL, -1);
						qs.setCond(6);
						htmltext = "khavatari_rosheek_q0415_05.html";
					}
					else if (hasQuestItems(player, LEATHER_POUCH_3RD) && !hasQuestItems(player, LEATHER_POUCH_3RD_FULL))
					{
						htmltext = "khavatari_rosheek_q0415_06.html";
					}
					else if (!hasQuestItems(player, LEATHER_POUCH_3RD) && hasQuestItems(player, LEATHER_POUCH_3RD_FULL))
					{
						takeItems(player, LEATHER_POUCH_3RD_FULL, -1);
						giveItems(player, FIERY_SPIRIT_SCROLL, 1);
						giveItems(player, ROSHEEKS_LETTER, 1);
						qs.setCond(8);
						htmltext = "khavatari_rosheek_q0415_07.html";
					}
					else if (hasQuestItems(player, ROSHEEKS_LETTER, FIERY_SPIRIT_SCROLL))
					{
						htmltext = "khavatari_rosheek_q0415_08.html";
					}
					else if (!hasQuestItems(player, ROSHEEKS_LETTER) && hasQuestItems(player, FIERY_SPIRIT_SCROLL))
					{
						htmltext = "khavatari_rosheek_q0415_09.html";
					}
					break;
				}
				case KHAVATARI_TORUKU:
				{
					if (hasQuestItems(player, FIG))
					{
						takeItems(player, FIG, -1);
						giveItems(player, LEATHER_POUCH_4TF, 1);
						qs.setCond(11);
						htmltext = "khavatari_toruku_q0415_01.html";
					}
					else if (hasQuestItems(player, LEATHER_POUCH_4TF) && !hasQuestItems(player, LEATHER_POUCH_4TF_FULL))
					{
						htmltext = "khavatari_toruku_q0415_02.html";
					}
					else if (!hasQuestItems(player, LEATHER_POUCH_4TF) && hasQuestItems(player, LEATHER_POUCH_4TF_FULL))
					{
						takeItems(player, LEATHER_POUCH_4TF_FULL, -1);
						giveItems(player, IRON_WILL_SCROLL, 1);
						giveItems(player, TORUKUS_LETTER, 1);
						qs.setCond(13);
						htmltext = "khavatari_toruku_q0415_03.html";
					}
					else if (hasQuestItems(player, IRON_WILL_SCROLL, TORUKUS_LETTER))
					{
						htmltext = "khavatari_toruku_q0415_04.html";
					}
					break;
				}
				case SEER_MOIRA:
				{
					if (memoState == 5)
					{
						htmltext = "seer_moirase_q0415_01.html";
					}
					break;
				}
				case KHAVATARI_AREN:
				{
					if (memoState == 2)
					{
						htmltext = "kavatari_aren_q0415_01.html";
					}
					else if (memoState == 3)
					{
						if (getQuestItemsCount(player, KASHA_SPIDERS_TOOTH) < 6)
						{
							htmltext = "kavatari_aren_q0415_04.html";
						}
						else
						{
							takeItems(player, KASHA_SPIDERS_TOOTH, -1);
							qs.setMemoState(4);
							qs.setCond(17);
							htmltext = "kavatari_aren_q0415_05.html";
						}
					}
					else if (memoState == 4)
					{
						if (!hasQuestItems(player, HORN_OF_BAAR_DRE_VANUL))
						{
							htmltext = "kavatari_aren_q0415_06.html";
						}
						else
						{
							htmltext = "kavatari_aren_q0415_07.html";
						}
					}
					else if (memoState == 5)
					{
						htmltext = "kavatari_aren_q0415_09.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	private static bool checkWeapon(Player player)
	{
		Item weapon = player.getActiveWeaponInstance();
		return ((weapon == null) || (weapon.getItemType() == WeaponType.FIST) || (weapon.getItemType() == WeaponType.DUALFIST));
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		QuestState qs = getQuestState(attacker, false);
		if ((qs != null) && qs.isStarted())
		{
			switch (npc.getScriptValue())
			{
				case 0:
				{
					if (!checkWeapon(attacker))
					{
						npc.setScriptValue(2);
					}
					else
					{
						npc.setScriptValue(1);
						npc.getVariables().set("Q00415_last_attacker", attacker.getObjectId());
					}
					break;
				}
				case 1:
				{
					if ((npc.getVariables().getInt("Q00415_last_attacker") != attacker.getObjectId()) || !checkWeapon(attacker))
					{
						npc.setScriptValue(2);
					}
					break;
				}
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			long itemCount = getQuestItemsCount(killer, RATMAN_FANG, LANGK_LIZARDMAN_TOOTH, FELIM_LIZARDMAN_TOOTH, VUKU_ORK_TUSK);
			switch (npc.getId())
			{
				case FELIM_LIZARDMAN_WARRIOR:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, LEATHER_POUCH_4TF) && (getQuestItemsCount(killer, FELIM_LIZARDMAN_TOOTH) < 3))
					{
						if (itemCount >= 11)
						{
							takeItems(killer, LEATHER_POUCH_4TF, -1);
							giveItems(killer, LEATHER_POUCH_4TF_FULL, 1);
							takeItems(killer, VUKU_ORK_TUSK, -1);
							takeItems(killer, RATMAN_FANG, -1);
							takeItems(killer, LANGK_LIZARDMAN_TOOTH, -1);
							takeItems(killer, FELIM_LIZARDMAN_TOOTH, -1);
							qs.setCond(12, true);
						}
						else
						{
							giveItems(killer, FELIM_LIZARDMAN_TOOTH, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case VUKU_ORC_FIGHTER:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, LEATHER_POUCH_4TF) && (getQuestItemsCount(killer, VUKU_ORK_TUSK) < 3))
					{
						if (itemCount >= 11)
						{
							takeItems(killer, LEATHER_POUCH_4TF, -1);
							giveItems(killer, LEATHER_POUCH_4TF_FULL, 1);
							takeItems(killer, VUKU_ORK_TUSK, -1);
							takeItems(killer, RATMAN_FANG, -1);
							takeItems(killer, LANGK_LIZARDMAN_TOOTH, -1);
							takeItems(killer, FELIM_LIZARDMAN_TOOTH, -1);
							qs.setCond(12, true);
						}
						else
						{
							giveItems(killer, VUKU_ORK_TUSK, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case LANGK_LIZZARDMAN_WARRIOR:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, LEATHER_POUCH_4TF) && (getQuestItemsCount(killer, LANGK_LIZARDMAN_TOOTH) < 3))
					{
						if (itemCount >= 11)
						{
							takeItems(killer, LEATHER_POUCH_4TF, -1);
							giveItems(killer, LEATHER_POUCH_4TF_FULL, 1);
							takeItems(killer, VUKU_ORK_TUSK, -1);
							takeItems(killer, RATMAN_FANG, -1);
							takeItems(killer, LANGK_LIZARDMAN_TOOTH, -1);
							takeItems(killer, FELIM_LIZARDMAN_TOOTH, -1);
							qs.setCond(12, true);
						}
						else
						{
							giveItems(killer, LANGK_LIZARDMAN_TOOTH, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case RATMAN_WARRIOR:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, LEATHER_POUCH_4TF) && (getQuestItemsCount(killer, RATMAN_FANG) < 3))
					{
						if (itemCount >= 11)
						{
							takeItems(killer, LEATHER_POUCH_4TF, -1);
							giveItems(killer, LEATHER_POUCH_4TF_FULL, 1);
							takeItems(killer, VUKU_ORK_TUSK, -1);
							takeItems(killer, RATMAN_FANG, -1);
							takeItems(killer, LANGK_LIZARDMAN_TOOTH, -1);
							takeItems(killer, FELIM_LIZARDMAN_TOOTH, -1);
							qs.setCond(12, true);
						}
						else
						{
							giveItems(killer, RATMAN_FANG, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case SCARLET_SALAMANDER:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, LEATHER_POUCH_3RD))
					{
						if (getQuestItemsCount(killer, SCARLET_SALAMANDER_SCALE) >= 4)
						{
							takeItems(killer, LEATHER_POUCH_3RD, -1);
							giveItems(killer, LEATHER_POUCH_3RD_FULL, 1);
							takeItems(killer, SCARLET_SALAMANDER_SCALE, -1);
							qs.setCond(7, true);
						}
						else
						{
							giveItems(killer, SCARLET_SALAMANDER_SCALE, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case KASHA_FANG_SPIDER:
				{
					if (qs.isMemoState(3) && checkWeapon(killer) && (getQuestItemsCount(killer, KASHA_SPIDERS_TOOTH) < 6) && (getRandom(100) < 70))
					{
						giveItems(killer, KASHA_SPIDERS_TOOTH, 1);
						if (getQuestItemsCount(killer, KASHA_SPIDERS_TOOTH) >= 6)
						{
							qs.setCond(16, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case KASHA_BLADE_SPIDER:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, LEATHER_POUCH_2ND))
					{
						if (getQuestItemsCount(killer, KASHA_BLADE_SPIDER_TALON) >= 4)
						{
							takeItems(killer, LEATHER_POUCH_2ND, -1);
							giveItems(killer, LEATHER_POUCH_2ND_FULL, 1);
							takeItems(killer, KASHA_BLADE_SPIDER_TALON, -1);
							qs.setCond(5, true);
						}
						else
						{
							giveItems(killer, KASHA_BLADE_SPIDER_TALON, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					else if (qs.isMemoState(3) && checkWeapon(killer) && (getQuestItemsCount(killer, KASHA_SPIDERS_TOOTH) < 6) && (getRandom(100) < 70))
					{
						giveItems(killer, KASHA_SPIDERS_TOOTH, 1);
						if (getQuestItemsCount(killer, KASHA_SPIDERS_TOOTH) >= 6)
						{
							qs.setCond(16, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case KASHA_BEAR:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, LEATHER_POUCH_1ST))
					{
						if (getQuestItemsCount(killer, KASHA_BEAR_CLAW) >= 4)
						{
							takeItems(killer, LEATHER_POUCH_1ST, -1);
							giveItems(killer, LEATHER_POUCH_1ST_FULL, 1);
							takeItems(killer, KASHA_BEAR_CLAW, -1);
							qs.setCond(3, true);
						}
						else
						{
							giveItems(killer, KASHA_BEAR_CLAW, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case BAAR_DRE_VANUL:
				{
					if (qs.isMemoState(4) && checkWeapon(killer) && !hasQuestItems(killer, HORN_OF_BAAR_DRE_VANUL) && (getRandom(100) < 90))
					{
						giveItems(killer, HORN_OF_BAAR_DRE_VANUL, 1);
						qs.setCond(18, true);
					}
					break;
				}
			}
		}
	}
}
