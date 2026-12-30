#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00218_TestimonyOfLife : Quest
{
	
	private const int HIERARCH_ASTERIOS = 30154;
	private const int BLACKSMITH_PUSHKIN = 30300;
	private const int THALIA = 30371;
	private const int PRIEST_ADONIUS = 30375;
	private const int ARKENIA = 30419;
	private const int MASTER_CARDIEN = 30460;
	private const int ISAEL_SILVERSHADOW = 30655;
	
	
	private const int TALINS_SPEAR = 3026;
	private const int CARDIENS_LETTER = 3141;
	private const int CAMOMILE_CHARM = 3142;
	private const int HIERARCHS_LETTER = 3143;
	private const int MOONFLOWER_CHARM = 3144;
	private const int GRAIL_DIAGRAM = 3145;
	private const int THALIAS_1ST_LETTER = 3146;
	private const int THALIAS_2ND_LETTER = 3147;
	private const int THALIAS_INSTRUCTIONS = 3148;
	private const int PUSHKINS_LIST = 3149;
	private const int PURE_MITHRIL_CUP = 3150;
	private const int ARKENIAS_CONTRACT = 3151;
	private const int ARKENIAS_INSTRUCTIONS = 3152;
	private const int ADONIUS_LIST = 3153;
	private const int ANDARIEL_SCRIPTURE_COPY = 3154;
	private const int STARDUST = 3155;
	private const int ISAELS_INSTRUCTIONS = 3156;
	private const int ISAELS_LETTER = 3157;
	private const int GRAIL_OF_PURITY = 3158;
	private const int TEARS_OF_UNICORN = 3159;
	private const int WATER_OF_LIFE = 3160;
	private const int PURE_MITHRIL_ORE = 3161;
	private const int ANT_SOLDIER_ACID = 3162;
	private const int WYRMS_TALON = 3163;
	private const int SPIDER_ICHOR = 3164;
	private const int HARPYS_DOWN = 3165;
	private const int TALINS_SPEAR_BLADE = 3166;
	private const int TALINS_SPEAR_SHAFT = 3167;
	private const int TALINS_RUBY = 3168;
	private const int TALINS_AQUAMARINE = 3169;
	private const int TALINS_AMETHYST = 3170;
	private const int TALINS_PERIDOT = 3171;
	
	
	private const int MARK_OF_LIFE = 3140;
	private const int DIMENSIONAL_DIAMOND = 7562;
	
	
	private const int ANT_RECRUIT = 20082;
	private const int ANT_PATROL = 20084;
	private const int ANT_GUARD = 20086;
	private const int ANT_SOLDIER = 20087;
	private const int ANT_WARRIOR_CAPTAIN = 20088;
	private const int HARPY = 20145;
	private const int WYRM = 20176;
	private const int MARSH_SPIDER = 20233;
	private const int GUARDIAN_BASILISK = 20550;
	private const int LETO_LIZARDMAN_SHAMAN = 20581;
	private const int LETO_LIZARDMAN_OVERLORD = 20582;
	
	
	private const int UNICORN_OF_EVA = 27077;
	
	
	private const int MIN_LEVEL = 37;
	private const int LEVEL = 38;
	
	public Q00218_TestimonyOfLife()
	{
		Id=218;
		addStartNpc(MASTER_CARDIEN);
		addTalkId(MASTER_CARDIEN, HIERARCH_ASTERIOS, BLACKSMITH_PUSHKIN, THALIA, PRIEST_ADONIUS, ARKENIA, ISAEL_SILVERSHADOW);
		addKillId(ANT_RECRUIT, ANT_PATROL, ANT_GUARD, ANT_SOLDIER, ANT_WARRIOR_CAPTAIN, HARPY, WYRM, MARSH_SPIDER, GUARDIAN_BASILISK, LETO_LIZARDMAN_SHAMAN, LETO_LIZARDMAN_OVERLORD, UNICORN_OF_EVA);
		registerQuestItems(TALINS_SPEAR, CARDIENS_LETTER, CAMOMILE_CHARM, HIERARCHS_LETTER, MOONFLOWER_CHARM, GRAIL_DIAGRAM, THALIAS_1ST_LETTER, THALIAS_2ND_LETTER, THALIAS_INSTRUCTIONS, PUSHKINS_LIST, PURE_MITHRIL_CUP, ARKENIAS_CONTRACT, ARKENIAS_INSTRUCTIONS, ADONIUS_LIST, ANDARIEL_SCRIPTURE_COPY, STARDUST, ISAELS_INSTRUCTIONS, ISAELS_LETTER, GRAIL_OF_PURITY, TEARS_OF_UNICORN, WATER_OF_LIFE, PURE_MITHRIL_ORE, ANT_SOLDIER_ACID, WYRMS_TALON, SPIDER_ICHOR, HARPYS_DOWN, TALINS_SPEAR_BLADE, TALINS_SPEAR_SHAFT, TALINS_RUBY, TALINS_AQUAMARINE, TALINS_AMETHYST, TALINS_PERIDOT);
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
					if (!hasQuestItems(player, CARDIENS_LETTER))
					{
						giveItems(player, CARDIENS_LETTER, 1);
					}
					
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					if (player.getVariables().getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						giveItems(player, DIMENSIONAL_DIAMOND, 102);
						player.getVariables().set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = "30460-04a.htm";
					}
					else
					{
						htmltext = "30460-04.htm";
					}
				}
				break;
			}
			case "30154-02.html":
			case "30154-03.html":
			case "30154-04.html":
			case "30154-05.html":
			case "30154-06.html":
			case "30300-02.html":
			case "30300-03.html":
			case "30300-04.html":
			case "30300-05.html":
			case "30300-09.html":
			case "30300-07a.html":
			case "30371-02.html":
			case "30371-10.html":
			case "30419-02.html":
			case "30419-03.html":
			{
				htmltext = evt;
				break;
			}
			case "30154-07.html":
			{
				if (hasQuestItems(player, CARDIENS_LETTER))
				{
					takeItems(player, CARDIENS_LETTER, -1);
					giveItems(player, HIERARCHS_LETTER, 1);
					giveItems(player, MOONFLOWER_CHARM, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30300-06.html":
			{
				if (hasQuestItems(player, GRAIL_DIAGRAM))
				{
					takeItems(player, GRAIL_DIAGRAM, -1);
					giveItems(player, PUSHKINS_LIST, 1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "30300-10.html":
			{
				if (hasQuestItems(player, PUSHKINS_LIST))
				{
					takeItems(player, PUSHKINS_LIST, -1);
					giveItems(player, PURE_MITHRIL_CUP, 1);
					takeItems(player, PURE_MITHRIL_ORE, -1);
					takeItems(player, ANT_SOLDIER_ACID, -1);
					takeItems(player, WYRMS_TALON, -1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "30371-03.html":
			{
				if (hasQuestItems(player, HIERARCHS_LETTER))
				{
					takeItems(player, HIERARCHS_LETTER, -1);
					giveItems(player, GRAIL_DIAGRAM, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30371-11.html":
			{
				if (hasQuestItems(player, STARDUST))
				{
					giveItems(player, THALIAS_2ND_LETTER, 1);
					takeItems(player, STARDUST, -1);
					qs.setCond(14, true);
					htmltext = evt;
				}
				break;
			}
			case "30419-04.html":
			{
				if (hasQuestItems(player, THALIAS_1ST_LETTER))
				{
					takeItems(player, THALIAS_1ST_LETTER, -1);
					giveItems(player, ARKENIAS_CONTRACT, 1);
					giveItems(player, ARKENIAS_INSTRUCTIONS, 1);
					qs.setCond(8, true);
					htmltext = evt;
				}
				break;
			}
			case "30375-02.html":
			{
				if (hasQuestItems(player, ARKENIAS_INSTRUCTIONS))
				{
					takeItems(player, ARKENIAS_INSTRUCTIONS, -1);
					giveItems(player, ADONIUS_LIST, 1);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "30655-02.html":
			{
				if (hasQuestItems(player, THALIAS_2ND_LETTER))
				{
					takeItems(player, THALIAS_2ND_LETTER, -1);
					giveItems(player, ISAELS_INSTRUCTIONS, 1);
					qs.setCond(15, true);
					htmltext = evt;
				}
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
				case ANT_RECRUIT:
				case ANT_PATROL:
				case ANT_GUARD:
				case ANT_SOLDIER:
				case ANT_WARRIOR_CAPTAIN:
				{
					if (hasQuestItems(killer, MOONFLOWER_CHARM, PUSHKINS_LIST) && (getQuestItemsCount(killer, ANT_SOLDIER_ACID) < 20))
					{
						giveItems(killer, ANT_SOLDIER_ACID, 2);
						if (getQuestItemsCount(killer, ANT_SOLDIER_ACID) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, PURE_MITHRIL_ORE) >= 10) && (getQuestItemsCount(killer, WYRMS_TALON) >= 20))
							{
								qs.setCond(5);
							}
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case HARPY:
				{
					if (hasQuestItems(killer, MOONFLOWER_CHARM, ADONIUS_LIST) && (getQuestItemsCount(killer, HARPYS_DOWN) < 20))
					{
						giveItems(killer, HARPYS_DOWN, 4);
						if (getQuestItemsCount(killer, HARPYS_DOWN) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if (getQuestItemsCount(killer, SPIDER_ICHOR) >= 20)
							{
								qs.setCond(10);
							}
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
					if (hasQuestItems(killer, MOONFLOWER_CHARM, PUSHKINS_LIST) && (getQuestItemsCount(killer, WYRMS_TALON) < 20))
					{
						giveItems(killer, WYRMS_TALON, 4);
						if (getQuestItemsCount(killer, WYRMS_TALON) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, PURE_MITHRIL_ORE) >= 10) && (getQuestItemsCount(killer, ANT_SOLDIER_ACID) >= 20))
							{
								qs.setCond(5);
							}
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case MARSH_SPIDER:
				{
					if (hasQuestItems(killer, MOONFLOWER_CHARM, ADONIUS_LIST) && (getQuestItemsCount(killer, SPIDER_ICHOR) < 20))
					{
						giveItems(killer, SPIDER_ICHOR, 4);
						if (getQuestItemsCount(killer, SPIDER_ICHOR) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if (getQuestItemsCount(killer, HARPYS_DOWN) >= 20)
							{
								qs.setCond(10);
							}
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case GUARDIAN_BASILISK:
				{
					if (hasQuestItems(killer, MOONFLOWER_CHARM, PUSHKINS_LIST) && (getQuestItemsCount(killer, PURE_MITHRIL_ORE) < 10))
					{
						giveItems(killer, PURE_MITHRIL_ORE, 2);
						if (getQuestItemsCount(killer, PURE_MITHRIL_ORE) >= 10)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, WYRMS_TALON) >= 20) && (getQuestItemsCount(killer, ANT_SOLDIER_ACID) >= 20))
							{
								qs.setCond(5);
							}
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case LETO_LIZARDMAN_SHAMAN:
				case LETO_LIZARDMAN_OVERLORD:
				{
					if (hasQuestItems(killer, ISAELS_INSTRUCTIONS))
					{
						if (!hasQuestItems(killer, TALINS_SPEAR_BLADE))
						{
							giveItems(killer, TALINS_SPEAR_BLADE, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else if (!hasQuestItems(killer, TALINS_SPEAR_SHAFT))
						{
							giveItems(killer, TALINS_SPEAR_SHAFT, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else if (!hasQuestItems(killer, TALINS_RUBY))
						{
							giveItems(killer, TALINS_RUBY, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else if (!hasQuestItems(killer, TALINS_AQUAMARINE))
						{
							giveItems(killer, TALINS_AQUAMARINE, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else if (!hasQuestItems(killer, TALINS_AMETHYST))
						{
							giveItems(killer, TALINS_AMETHYST, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else if (!hasQuestItems(killer, TALINS_PERIDOT))
						{
							giveItems(killer, TALINS_PERIDOT, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
					}
					break;
				}
				case UNICORN_OF_EVA:
				{
					if (!hasQuestItems(killer, TEARS_OF_UNICORN) && hasQuestItems(killer, MOONFLOWER_CHARM, TALINS_SPEAR, GRAIL_OF_PURITY) && (npc.getKillingBlowWeapon() == TALINS_SPEAR))
					{
						takeItems(killer, TALINS_SPEAR, 1);
						takeItems(killer, GRAIL_OF_PURITY, -1);
						giveItems(killer, TEARS_OF_UNICORN, 1);
						qs.setCond(19, true);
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
			if (npc.getId() == MASTER_CARDIEN)
			{
				if (player.getRace() == Race.ELF)
				{
					if ((player.getLevel() >= MIN_LEVEL) && player.isInCategory("ELF_2ND_GROUP"))
					{
						htmltext = "30460-03.htm";
					}
					else if (player.getLevel() >= MIN_LEVEL)
					{
						htmltext = "30460-01a.html";
					}
					else
					{
						htmltext = "30460-02.html";
					}
				}
				else
				{
					htmltext = "30460-01.html";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MASTER_CARDIEN:
				{
					if (hasQuestItems(player, CARDIENS_LETTER))
					{
						htmltext = "30460-05.html";
					}
					else if (hasQuestItems(player, MOONFLOWER_CHARM))
					{
						htmltext = "30460-06.html";
					}
					else if (hasQuestItems(player, CAMOMILE_CHARM))
					{
						giveAdena(player, 342288, true);
						giveItems(player, MARK_OF_LIFE, 1);
						addExpAndSp(player, 1886832, 125918);
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "30460-07.html";
					}
					break;
				}
				case HIERARCH_ASTERIOS:
				{
					if (hasQuestItems(player, CARDIENS_LETTER))
					{
						htmltext = "30154-01.html";
					}
					else if (hasQuestItems(player, MOONFLOWER_CHARM))
					{
						if (!hasQuestItems(player, WATER_OF_LIFE))
						{
							htmltext = "30154-08.html";
						}
						else
						{
							giveItems(player, CAMOMILE_CHARM, 1);
							takeItems(player, MOONFLOWER_CHARM, -1);
							takeItems(player, WATER_OF_LIFE, -1);
							qs.setCond(21, true);
							htmltext = "30154-09.html";
						}
					}
					else if (hasQuestItems(player, CAMOMILE_CHARM))
					{
						htmltext = "30154-10.html";
					}
					break;
				}
				case BLACKSMITH_PUSHKIN:
				{
					if (hasQuestItems(player, MOONFLOWER_CHARM))
					{
						if (hasQuestItems(player, GRAIL_DIAGRAM))
						{
							htmltext = "30300-01.html";
						}
						else if (hasQuestItems(player, PUSHKINS_LIST))
						{
							if ((getQuestItemsCount(player, PURE_MITHRIL_ORE) >= 10) && (getQuestItemsCount(player, ANT_SOLDIER_ACID) >= 20) && (getQuestItemsCount(player, WYRMS_TALON) >= 20))
							{
								htmltext = "30300-08.html";
							}
							else
							{
								htmltext = "30300-07.html";
							}
						}
						else if (hasQuestItems(player, PURE_MITHRIL_CUP))
						{
							htmltext = "30300-11.html";
						}
						else if (!hasAtLeastOneQuestItem(player, GRAIL_DIAGRAM, PUSHKINS_LIST, PURE_MITHRIL_CUP))
						{
							htmltext = "30300-12.html";
						}
					}
					break;
				}
				case THALIA:
				{
					if (hasQuestItems(player, MOONFLOWER_CHARM))
					{
						if (hasQuestItems(player, HIERARCHS_LETTER))
						{
							htmltext = "30371-01.html";
						}
						else if (hasQuestItems(player, GRAIL_DIAGRAM))
						{
							htmltext = "30371-04.html";
						}
						else if (hasQuestItems(player, PUSHKINS_LIST))
						{
							htmltext = "30371-05.html";
						}
						else if (hasQuestItems(player, PURE_MITHRIL_CUP))
						{
							giveItems(player, THALIAS_1ST_LETTER, 1);
							takeItems(player, PURE_MITHRIL_CUP, -1);
							qs.setCond(7, true);
							htmltext = "30371-06.html";
						}
						else if (hasQuestItems(player, THALIAS_1ST_LETTER))
						{
							htmltext = "30371-07.html";
						}
						else if (hasQuestItems(player, ARKENIAS_CONTRACT))
						{
							htmltext = "30371-08.html";
						}
						else if (hasQuestItems(player, STARDUST))
						{
							htmltext = "30371-09.html";
						}
						else if (hasQuestItems(player, THALIAS_INSTRUCTIONS))
						{
							if (player.getLevel() >= LEVEL)
							{
								takeItems(player, THALIAS_INSTRUCTIONS, 1);
								giveItems(player, THALIAS_2ND_LETTER, 1);
								qs.setCond(14, true);
								htmltext = "30371-13.html";
							}
							else
							{
								htmltext = "30371-12.html";
							}
						}
						else if (hasQuestItems(player, THALIAS_2ND_LETTER))
						{
							htmltext = "30371-14.html";
						}
						else if (hasQuestItems(player, ISAELS_INSTRUCTIONS))
						{
							htmltext = "30371-15.html";
						}
						else if (hasQuestItems(player, TALINS_SPEAR, ISAELS_LETTER))
						{
							takeItems(player, ISAELS_LETTER, -1);
							giveItems(player, GRAIL_OF_PURITY, 1);
							qs.setCond(18, true);
							htmltext = "30371-16.html";
						}
						else if (hasQuestItems(player, TALINS_SPEAR, GRAIL_OF_PURITY))
						{
							htmltext = "30371-17.html";
						}
						else if (hasQuestItems(player, TEARS_OF_UNICORN))
						{
							takeItems(player, TEARS_OF_UNICORN, -1);
							giveItems(player, WATER_OF_LIFE, 1);
							qs.setCond(20, true);
							htmltext = "30371-18.html";
						}
						else if (hasAtLeastOneQuestItem(player, CAMOMILE_CHARM, WATER_OF_LIFE))
						{
							htmltext = "30371-19.html";
						}
					}
					break;
				}
				case ARKENIA:
				{
					if (hasQuestItems(player, MOONFLOWER_CHARM))
					{
						if (hasQuestItems(player, THALIAS_1ST_LETTER))
						{
							htmltext = "30419-01.html";
						}
						else if (hasAtLeastOneQuestItem(player, ARKENIAS_INSTRUCTIONS, ADONIUS_LIST))
						{
							htmltext = "30419-05.html";
						}
						else if (hasQuestItems(player, ANDARIEL_SCRIPTURE_COPY))
						{
							takeItems(player, ARKENIAS_CONTRACT, -1);
							takeItems(player, ANDARIEL_SCRIPTURE_COPY, -1);
							giveItems(player, STARDUST, 1);
							qs.setCond(12, true);
							htmltext = "30419-06.html";
						}
						else if (hasQuestItems(player, STARDUST))
						{
							htmltext = "30419-07.html";
						}
						else if (!hasAtLeastOneQuestItem(player, THALIAS_1ST_LETTER, ARKENIAS_CONTRACT, ANDARIEL_SCRIPTURE_COPY, STARDUST))
						{
							htmltext = "30419-08.html";
						}
					}
					break;
				}
				case PRIEST_ADONIUS:
				{
					if (hasQuestItems(player, MOONFLOWER_CHARM))
					{
						if (hasQuestItems(player, ARKENIAS_INSTRUCTIONS))
						{
							htmltext = "30375-01.html";
						}
						else if (hasQuestItems(player, ADONIUS_LIST))
						{
							if ((getQuestItemsCount(player, SPIDER_ICHOR) >= 20) && (getQuestItemsCount(player, HARPYS_DOWN) >= 20))
							{
								takeItems(player, ADONIUS_LIST, -1);
								giveItems(player, ANDARIEL_SCRIPTURE_COPY, 1);
								takeItems(player, SPIDER_ICHOR, -1);
								takeItems(player, HARPYS_DOWN, -1);
								qs.setCond(11, true);
								htmltext = "30375-04.html";
							}
							else
							{
								htmltext = "30375-03.html";
							}
						}
						else if (hasQuestItems(player, ANDARIEL_SCRIPTURE_COPY))
						{
							htmltext = "30375-05.html";
						}
						else if (!hasAtLeastOneQuestItem(player, ARKENIAS_INSTRUCTIONS, ADONIUS_LIST, ANDARIEL_SCRIPTURE_COPY))
						{
							htmltext = "30375-06.html";
						}
					}
					break;
				}
				case ISAEL_SILVERSHADOW:
				{
					if (hasQuestItems(player, MOONFLOWER_CHARM))
					{
						if (hasQuestItems(player, THALIAS_2ND_LETTER))
						{
							htmltext = "30655-01.html";
						}
						else if (hasQuestItems(player, ISAELS_INSTRUCTIONS))
						{
							if (hasQuestItems(player, TALINS_SPEAR_BLADE, TALINS_SPEAR_SHAFT, TALINS_RUBY, TALINS_AQUAMARINE, TALINS_AMETHYST, TALINS_PERIDOT))
							{
								giveItems(player, TALINS_SPEAR, 1);
								takeItems(player, ISAELS_INSTRUCTIONS, -1);
								giveItems(player, ISAELS_LETTER, 1);
								takeItems(player, TALINS_SPEAR_BLADE, -1);
								takeItems(player, TALINS_SPEAR_SHAFT, -1);
								takeItems(player, TALINS_RUBY, -1);
								takeItems(player, TALINS_AQUAMARINE, -1);
								takeItems(player, TALINS_AMETHYST, -1);
								takeItems(player, TALINS_PERIDOT, -1);
								qs.setCond(17, true);
								htmltext = "30655-04.html";
							}
							else
							{
								htmltext = "30655-03.html";
							}
						}
						else if (hasQuestItems(player, TALINS_SPEAR, ISAELS_LETTER))
						{
							htmltext = "30655-05.html";
						}
						else if (hasAtLeastOneQuestItem(player, GRAIL_OF_PURITY, WATER_OF_LIFE, CAMOMILE_CHARM))
						{
							htmltext = "30655-06.html";
						}
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == MASTER_CARDIEN)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
}
