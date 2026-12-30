#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00219_TestimonyOfFate : Quest
{
	
	private const int MAGISTER_ROA = 30114;
	private const int WAREHOUSE_KEEPER_NORMAN = 30210;
	private const int TETRARCH_THIFIELL = 30358;
	private const int ARKENIA = 30419;
	private const int MASTER_IXIA = 30463;
	private const int MAGISTER_KAIRA = 30476;
	private const int ALDERS_SPIRIT = 30613;
	private const int BROTHER_METHEUS = 30614;
	private const int BLOODY_PIXY = 31845;
	private const int BLIGHT_TREANT = 31850;
	
	
	private const int KAIRAS_LETTER = 3173;
	private const int METHEUSS_FUNERAL_JAR = 3174;
	private const int KASANDRAS_REMAINS = 3175;
	private const int HERBALISM_TEXTBOOK = 3176;
	private const int IXIAS_LIST = 3177;
	private const int MEDUSAS_ICHOR = 3178;
	private const int MARSH_SPIDER_FLUIDS = 3179;
	private const int DEAD_SEEKER_DUNG = 3180;
	private const int TYRANTS_BLOOD = 3181;
	private const int NIGHTSHADE_ROOT = 3182;
	private const int BELLADONNA = 3183;
	private const int ALDERS_SKULL1 = 3184;
	private const int ALDERS_SKULL2 = 3185;
	private const int ALDERS_RECEIPT = 3186;
	private const int REVELATIONS_MANUSCRIPT = 3187;
	private const int KAIRAS_RECOMMENDATION = 3189;
	private const int KAIRAS_INSTRUCTIONS = 3188;
	private const int PALUS_CHARM = 3190;
	private const int THIFIELLS_LETTER = 3191;
	private const int ARKENIAS_NOTE = 3192;
	private const int PIXY_GARNET = 3193;
	private const int GRANDISS_SKULL = 3194;
	private const int KARUL_BUGBEAR_SKULL = 3195;
	private const int BREKA_OVERLORD_SKULL = 3196;
	private const int LETO_OVERLORD_SKULL = 3197;
	private const int RED_FAIRY_DUST = 3198;
	private const int TIMIRIRAN_SEED = 3199;
	private const int BLACK_WILLOW_LEAF = 3200;
	private const int BLIGHT_TREANT_SAP = 3201;
	private const int ARKENIAS_LETTER = 3202;
	
	
	private const int MARK_OF_FATE = 3172;
	private const int DIMENSIONAL_DIAMOND = 7562;
	
	
	private const int HANGMAN_TREE = 20144;
	private const int MARSH_STAKATO = 20157;
	private const int MEDUSA = 20158;
	private const int TYRANT = 20192;
	private const int TYRANT_KINGPIN = 20193;
	private const int DEAD_SEEKER = 20202;
	private const int MARSH_STAKATO_WORKER = 20230;
	private const int MARSH_STAKATO_SOLDIER = 20232;
	private const int MARSH_SPIDER = 20233;
	private const int MARSH_STAKATO_DRONE = 20234;
	private const int BREKA_ORC_OVERLORD = 20270;
	private const int GRANDIS = 20554;
	private const int LETO_LIZARDMAN_OVERLORD = 20582;
	private const int KARUL_BUGBEAR = 20600;
	
	
	private const int BLACK_WILLOW_LURKER = 27079;
	
	
	private const int MIN_LEVEL = 37;
	
	public Q00219_TestimonyOfFate()
	{
		Id=219;
		addStartNpc(MAGISTER_KAIRA);
		addTalkId(MAGISTER_KAIRA, MAGISTER_ROA, WAREHOUSE_KEEPER_NORMAN, TETRARCH_THIFIELL, ARKENIA, MASTER_IXIA, ALDERS_SPIRIT, BROTHER_METHEUS, BLOODY_PIXY, BLIGHT_TREANT);
		addKillId(HANGMAN_TREE, MARSH_STAKATO, MEDUSA, TYRANT, TYRANT_KINGPIN, DEAD_SEEKER, MARSH_STAKATO_WORKER, MARSH_STAKATO_SOLDIER, MARSH_SPIDER, MARSH_STAKATO_DRONE, BREKA_ORC_OVERLORD, GRANDIS, LETO_LIZARDMAN_OVERLORD, KARUL_BUGBEAR, BLACK_WILLOW_LURKER);
		registerQuestItems(KAIRAS_LETTER, METHEUSS_FUNERAL_JAR, KASANDRAS_REMAINS, HERBALISM_TEXTBOOK, IXIAS_LIST, MEDUSAS_ICHOR, MARSH_SPIDER_FLUIDS, DEAD_SEEKER_DUNG, TYRANTS_BLOOD, NIGHTSHADE_ROOT, BELLADONNA, ALDERS_SKULL1, ALDERS_SKULL2, ALDERS_RECEIPT, REVELATIONS_MANUSCRIPT, KAIRAS_RECOMMENDATION, KAIRAS_INSTRUCTIONS, PALUS_CHARM, THIFIELLS_LETTER, ARKENIAS_NOTE, PIXY_GARNET, GRANDISS_SKULL, KARUL_BUGBEAR_SKULL, BREKA_OVERLORD_SKULL, LETO_OVERLORD_SKULL, RED_FAIRY_DUST, TIMIRIRAN_SEED, BLACK_WILLOW_LEAF, BLIGHT_TREANT_SAP, ARKENIAS_LETTER);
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
					giveItems(player, KAIRAS_LETTER, 1);
					if (player.getVariables().getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						giveItems(player, DIMENSIONAL_DIAMOND, 98);
						player.getVariables().set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = "30476-05a.htm";
					}
					else
					{
						htmltext = "30476-05.htm";
					}
				}
				break;
			}
			case "30476-04.htm":
			case "30476-13.html":
			case "30476-14.html":
			case "30114-02.html":
			case "30114-03.html":
			case "30463-02a.html":
			{
				htmltext = evt;
				break;
			}
			case "30476-12.html":
			{
				if (hasQuestItems(player, REVELATIONS_MANUSCRIPT))
				{
					takeItems(player, REVELATIONS_MANUSCRIPT, -1);
					giveItems(player, KAIRAS_RECOMMENDATION, 1);
					qs.setCond(15, true);
					htmltext = evt;
				}
				break;
			}
			case "30114-04.html":
			{
				if (hasQuestItems(player, ALDERS_SKULL2))
				{
					takeItems(player, ALDERS_SKULL2, -1);
					giveItems(player, ALDERS_RECEIPT, 1);
					qs.setCond(12, true);
					htmltext = evt;
				}
				break;
			}
			case "30419-02.html":
			{
				if (hasQuestItems(player, THIFIELLS_LETTER))
				{
					takeItems(player, THIFIELLS_LETTER, -1);
					giveItems(player, ARKENIAS_NOTE, 1);
					qs.setCond(17, true);
					htmltext = evt;
				}
				break;
			}
			case "30419-05.html":
			{
				if (hasQuestItems(player, ARKENIAS_NOTE, RED_FAIRY_DUST, BLIGHT_TREANT_SAP))
				{
					takeItems(player, ARKENIAS_NOTE, -1);
					takeItems(player, RED_FAIRY_DUST, -1);
					takeItems(player, BLIGHT_TREANT_SAP, -1);
					giveItems(player, ARKENIAS_LETTER, 1);
					qs.setCond(18, true);
					htmltext = evt;
				}
				break;
			}
			case "31845-02.html":
			{
				giveItems(player, PIXY_GARNET, 1);
				htmltext = evt;
				break;
			}
			case "31850-02.html":
			{
				giveItems(player, TIMIRIRAN_SEED, 1);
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
				case HANGMAN_TREE:
				{
					if (hasQuestItems(killer, METHEUSS_FUNERAL_JAR) && !hasQuestItems(killer, KASANDRAS_REMAINS))
					{
						takeItems(killer, METHEUSS_FUNERAL_JAR, -1);
						giveItems(killer, KASANDRAS_REMAINS, 1);
						qs.setCond(3, true);
					}
					break;
				}
				case MARSH_STAKATO:
				case MARSH_STAKATO_WORKER:
				case MARSH_STAKATO_SOLDIER:
				case MARSH_STAKATO_DRONE:
				{
					if (hasQuestItems(killer, IXIAS_LIST) && (getQuestItemsCount(killer, NIGHTSHADE_ROOT) < 10))
					{
						if (getQuestItemsCount(killer, NIGHTSHADE_ROOT) >= 9)
						{
							giveItems(killer, NIGHTSHADE_ROOT, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, MEDUSAS_ICHOR) >= 10) && (getQuestItemsCount(killer, MARSH_SPIDER_FLUIDS) >= 10) && (getQuestItemsCount(killer, DEAD_SEEKER_DUNG) >= 10) && (getQuestItemsCount(killer, TYRANTS_BLOOD) >= 10))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, NIGHTSHADE_ROOT, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case MEDUSA:
				{
					if (hasQuestItems(killer, IXIAS_LIST) && (getQuestItemsCount(killer, MEDUSAS_ICHOR) < 10))
					{
						if (getQuestItemsCount(killer, MEDUSAS_ICHOR) >= 9)
						{
							giveItems(killer, MEDUSAS_ICHOR, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, MARSH_SPIDER_FLUIDS) >= 10) && (getQuestItemsCount(killer, DEAD_SEEKER_DUNG) >= 10) && (getQuestItemsCount(killer, TYRANTS_BLOOD) >= 10) && (getQuestItemsCount(killer, NIGHTSHADE_ROOT) >= 10))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, MEDUSAS_ICHOR, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case TYRANT:
				case TYRANT_KINGPIN:
				{
					if (hasQuestItems(killer, IXIAS_LIST) && (getQuestItemsCount(killer, TYRANTS_BLOOD) < 10))
					{
						if (getQuestItemsCount(killer, TYRANTS_BLOOD) >= 9)
						{
							giveItems(killer, TYRANTS_BLOOD, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, MEDUSAS_ICHOR) >= 10) && (getQuestItemsCount(killer, MARSH_SPIDER_FLUIDS) >= 10) && (getQuestItemsCount(killer, DEAD_SEEKER_DUNG) >= 10) && (getQuestItemsCount(killer, NIGHTSHADE_ROOT) >= 10))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, TYRANTS_BLOOD, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case DEAD_SEEKER:
				{
					if (hasQuestItems(killer, IXIAS_LIST) && (getQuestItemsCount(killer, DEAD_SEEKER_DUNG) < 10))
					{
						if (getQuestItemsCount(killer, DEAD_SEEKER_DUNG) >= 9)
						{
							giveItems(killer, DEAD_SEEKER_DUNG, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, MEDUSAS_ICHOR) >= 10) && (getQuestItemsCount(killer, MARSH_SPIDER_FLUIDS) >= 10) && (getQuestItemsCount(killer, TYRANTS_BLOOD) >= 10) && (getQuestItemsCount(killer, NIGHTSHADE_ROOT) >= 10))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, DEAD_SEEKER_DUNG, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case MARSH_SPIDER:
				{
					if (hasQuestItems(killer, IXIAS_LIST) && (getQuestItemsCount(killer, MARSH_SPIDER_FLUIDS) < 10))
					{
						if (getQuestItemsCount(killer, MARSH_SPIDER_FLUIDS) >= 9)
						{
							giveItems(killer, MARSH_SPIDER_FLUIDS, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, MEDUSAS_ICHOR) >= 10) && (getQuestItemsCount(killer, DEAD_SEEKER_DUNG) >= 10) && (getQuestItemsCount(killer, TYRANTS_BLOOD) >= 10) && (getQuestItemsCount(killer, NIGHTSHADE_ROOT) >= 10))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, MARSH_SPIDER_FLUIDS, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case BREKA_ORC_OVERLORD:
				{
					if (hasQuestItems(killer, PALUS_CHARM, ARKENIAS_NOTE, PIXY_GARNET) && !hasQuestItems(killer, RED_FAIRY_DUST, BREKA_OVERLORD_SKULL) && !hasQuestItems(killer, BREKA_OVERLORD_SKULL))
					{
						giveItems(killer, BREKA_OVERLORD_SKULL, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					}
					break;
				}
				case GRANDIS:
				{
					if (hasQuestItems(killer, PALUS_CHARM, ARKENIAS_NOTE, PIXY_GARNET) && !hasQuestItems(killer, RED_FAIRY_DUST, GRANDISS_SKULL) && !hasQuestItems(killer, GRANDISS_SKULL))
					{
						giveItems(killer, GRANDISS_SKULL, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					}
					break;
				}
				case LETO_LIZARDMAN_OVERLORD:
				{
					if (hasQuestItems(killer, PALUS_CHARM, ARKENIAS_NOTE, PIXY_GARNET) && !hasQuestItems(killer, RED_FAIRY_DUST, LETO_OVERLORD_SKULL) && !hasQuestItems(killer, LETO_OVERLORD_SKULL))
					{
						giveItems(killer, LETO_OVERLORD_SKULL, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					}
					break;
				}
				case KARUL_BUGBEAR:
				{
					if (hasQuestItems(killer, PALUS_CHARM, ARKENIAS_NOTE, PIXY_GARNET) && !hasQuestItems(killer, RED_FAIRY_DUST, KARUL_BUGBEAR_SKULL) && !hasQuestItems(killer, KARUL_BUGBEAR_SKULL))
					{
						giveItems(killer, KARUL_BUGBEAR_SKULL, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					}
					break;
				}
				case BLACK_WILLOW_LURKER:
				{
					if (hasQuestItems(killer, PALUS_CHARM, ARKENIAS_NOTE, TIMIRIRAN_SEED) && !hasQuestItems(killer, BLIGHT_TREANT_SAP, BLACK_WILLOW_LEAF))
					{
						giveItems(killer, BLACK_WILLOW_LEAF, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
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
			if (npc.getId() == MAGISTER_KAIRA)
			{
				if (player.getRace() == Race.DARK_ELF)
				{
					if ((player.getLevel() >= MIN_LEVEL) && player.isInCategory("DELF_2ND_GROUP"))
					{
						htmltext = "30476-03.htm";
					}
					else if (player.getLevel() >= MIN_LEVEL)
					{
						htmltext = "30476-01a.html";
					}
					else
					{
						htmltext = "30476-02.html";
					}
				}
				else
				{
					htmltext = "30476-01.html";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MAGISTER_KAIRA:
				{
					if (hasQuestItems(player, KAIRAS_LETTER))
					{
						htmltext = "30476-06.html";
					}
					else if (hasAtLeastOneQuestItem(player, METHEUSS_FUNERAL_JAR, KASANDRAS_REMAINS))
					{
						htmltext = "30476-07.html";
					}
					else if (hasAtLeastOneQuestItem(player, HERBALISM_TEXTBOOK, IXIAS_LIST))
					{
						qs.setCond(5, true);
						htmltext = "30476-08.html";
					}
					else if (hasQuestItems(player, ALDERS_SKULL1))
					{
						takeItems(player, ALDERS_SKULL1, -1);
						giveItems(player, ALDERS_SKULL2, 1);
						addSpawn(ALDERS_SPIRIT, 78977, 149036, -3597, 0, false, 200000, false);
						qs.setCond(10, true);
						htmltext = "30476-09.html";
					}
					else if (hasAtLeastOneQuestItem(player, ALDERS_SKULL2, ALDERS_RECEIPT))
					{
						qs.setCond(11, true);
						htmltext = "30476-10.html";
					}
					else if (hasQuestItems(player, REVELATIONS_MANUSCRIPT))
					{
						htmltext = "30476-11.html";
					}
					else if (hasQuestItems(player, KAIRAS_INSTRUCTIONS))
					{
						giveItems(player, KAIRAS_RECOMMENDATION, 1);
						takeItems(player, KAIRAS_INSTRUCTIONS, 1);
						qs.setCond(15, true);
						htmltext = "30476-15.html";
					}
					else if (hasQuestItems(player, KAIRAS_RECOMMENDATION))
					{
						htmltext = "30476-16.html";
					}
					else if (hasQuestItems(player, PALUS_CHARM))
					{
						htmltext = "30476-17.html";
					}
					break;
				}
				case BROTHER_METHEUS:
				{
					if (hasQuestItems(player, KAIRAS_LETTER))
					{
						takeItems(player, KAIRAS_LETTER, -1);
						giveItems(player, METHEUSS_FUNERAL_JAR, 1);
						qs.setCond(2, true);
						htmltext = "30614-01.html";
					}
					else if (hasQuestItems(player, METHEUSS_FUNERAL_JAR) && !hasQuestItems(player, KASANDRAS_REMAINS))
					{
						htmltext = "30614-02.html";
					}
					else if (hasQuestItems(player, KASANDRAS_REMAINS) && !hasQuestItems(player, METHEUSS_FUNERAL_JAR))
					{
						takeItems(player, KASANDRAS_REMAINS, -1);
						giveItems(player, HERBALISM_TEXTBOOK, 1);
						qs.setCond(4, true);
						htmltext = "30614-03.html";
					}
					else if (hasAtLeastOneQuestItem(player, HERBALISM_TEXTBOOK, IXIAS_LIST))
					{
						qs.setCond(5, true);
						htmltext = "30614-04.html";
					}
					else if (hasQuestItems(player, BELLADONNA))
					{
						takeItems(player, BELLADONNA, -1);
						giveItems(player, ALDERS_SKULL1, 1);
						qs.setCond(9, true);
						htmltext = "30614-05.html";
					}
					else if (hasAtLeastOneQuestItem(player, ALDERS_SKULL1, ALDERS_SKULL2, ALDERS_RECEIPT, REVELATIONS_MANUSCRIPT, KAIRAS_INSTRUCTIONS, KAIRAS_RECOMMENDATION))
					{
						htmltext = "30614-06.html";
					}
					break;
				}
				case MASTER_IXIA:
				{
					if (hasQuestItems(player, HERBALISM_TEXTBOOK))
					{
						takeItems(player, HERBALISM_TEXTBOOK, -1);
						giveItems(player, IXIAS_LIST, 1);
						qs.setCond(6, true);
						htmltext = "30463-01.html";
					}
					else if (hasQuestItems(player, IXIAS_LIST))
					{
						if ((getQuestItemsCount(player, MEDUSAS_ICHOR) >= 10) && (getQuestItemsCount(player, MARSH_SPIDER_FLUIDS) >= 10) && (getQuestItemsCount(player, DEAD_SEEKER_DUNG) >= 10) && (getQuestItemsCount(player, TYRANTS_BLOOD) >= 10) && (getQuestItemsCount(player, NIGHTSHADE_ROOT) >= 10))
						{
							takeItems(player, IXIAS_LIST, -1);
							takeItems(player, MEDUSAS_ICHOR, -1);
							takeItems(player, MARSH_SPIDER_FLUIDS, -1);
							takeItems(player, DEAD_SEEKER_DUNG, -1);
							takeItems(player, TYRANTS_BLOOD, -1);
							takeItems(player, NIGHTSHADE_ROOT, -1);
							giveItems(player, BELLADONNA, 1);
							qs.setCond(8, true);
							htmltext = "30463-03.html";
						}
						else
						{
							htmltext = "30463-02.html";
						}
					}
					else if (hasQuestItems(player, BELLADONNA))
					{
						htmltext = "30463-04.html";
					}
					else if (hasAtLeastOneQuestItem(player, ALDERS_SKULL1, ALDERS_SKULL2, ALDERS_RECEIPT, REVELATIONS_MANUSCRIPT, KAIRAS_INSTRUCTIONS, KAIRAS_RECOMMENDATION))
					{
						htmltext = "30463-05.html";
					}
					break;
				}
				case MAGISTER_ROA:
				{
					if (hasQuestItems(player, ALDERS_SKULL2))
					{
						htmltext = "30114-01.html";
					}
					else if (hasQuestItems(player, ALDERS_RECEIPT))
					{
						htmltext = "30114-05.html";
					}
					else if (hasAtLeastOneQuestItem(player, REVELATIONS_MANUSCRIPT, KAIRAS_INSTRUCTIONS, KAIRAS_RECOMMENDATION))
					{
						htmltext = "30114-06.html";
					}
					break;
				}
				case WAREHOUSE_KEEPER_NORMAN:
				{
					if (hasQuestItems(player, ALDERS_RECEIPT))
					{
						takeItems(player, ALDERS_RECEIPT, -1);
						giveItems(player, REVELATIONS_MANUSCRIPT, 1);
						qs.setCond(13, true);
						htmltext = "30210-01.html";
					}
					else if (hasQuestItems(player, REVELATIONS_MANUSCRIPT))
					{
						htmltext = "30210-02.html";
					}
					break;
				}
				case TETRARCH_THIFIELL:
				{
					if (hasQuestItems(player, KAIRAS_RECOMMENDATION))
					{
						takeItems(player, KAIRAS_RECOMMENDATION, -1);
						giveItems(player, PALUS_CHARM, 1);
						giveItems(player, THIFIELLS_LETTER, 1);
						qs.setCond(16, true);
						htmltext = "30358-01.html";
					}
					else if (hasQuestItems(player, PALUS_CHARM))
					{
						if (hasQuestItems(player, THIFIELLS_LETTER))
						{
							htmltext = "30358-02.html";
						}
						else if (hasQuestItems(player, ARKENIAS_NOTE))
						{
							htmltext = "30358-03.html";
						}
						else if (hasQuestItems(player, ARKENIAS_LETTER))
						{
							giveAdena(player, 247708, true);
							giveItems(player, MARK_OF_FATE, 1);
							addExpAndSp(player, 682735, 45562);
							qs.exitQuest(false, true);
							player.sendPacket(new SocialAction(player.getObjectId(), 3));
							htmltext = "30358-04.html";
						}
					}
					break;
				}
				case ARKENIA:
				{
					if (hasQuestItems(player, PALUS_CHARM))
					{
						if (hasQuestItems(player, THIFIELLS_LETTER))
						{
							htmltext = "30419-01.html";
						}
						else if (hasQuestItems(player, ARKENIAS_NOTE) && !hasQuestItems(player, RED_FAIRY_DUST, BLIGHT_TREANT_SAP))
						{
							htmltext = "30419-03.html";
						}
						else if (hasQuestItems(player, ARKENIAS_NOTE, RED_FAIRY_DUST, BLIGHT_TREANT_SAP))
						{
							htmltext = "30419-04.html";
						}
						else if (hasQuestItems(player, ARKENIAS_LETTER))
						{
							htmltext = "30419-06.html";
						}
					}
					break;
				}
				case ALDERS_SPIRIT:
				{
					if (hasAtLeastOneQuestItem(player, ALDERS_SKULL1, ALDERS_SKULL2))
					{
						htmltext = "30613-01.html";
					}
					break;
				}
				case BLOODY_PIXY:
				{
					if (hasQuestItems(player, PALUS_CHARM, ARKENIAS_NOTE))
					{
						if (!hasAtLeastOneQuestItem(player, RED_FAIRY_DUST, PIXY_GARNET))
						{
							htmltext = "31845-01.html";
						}
						else if (!hasQuestItems(player, RED_FAIRY_DUST) && hasQuestItems(player, PIXY_GARNET) && !hasAtLeastOneQuestItem(player, GRANDISS_SKULL, KARUL_BUGBEAR_SKULL, BREKA_OVERLORD_SKULL, LETO_OVERLORD_SKULL))
						{
							htmltext = "31845-03.html";
						}
						else if (!hasQuestItems(player, RED_FAIRY_DUST) && hasQuestItems(player, PIXY_GARNET, GRANDISS_SKULL, KARUL_BUGBEAR_SKULL, BREKA_OVERLORD_SKULL, LETO_OVERLORD_SKULL))
						{
							takeItems(player, PIXY_GARNET, -1);
							takeItems(player, GRANDISS_SKULL, 1);
							takeItems(player, KARUL_BUGBEAR_SKULL, 1);
							takeItems(player, BREKA_OVERLORD_SKULL, 1);
							takeItems(player, LETO_OVERLORD_SKULL, 1);
							giveItems(player, RED_FAIRY_DUST, 1);
							htmltext = "31845-04.html";
						}
						else if (!hasQuestItems(player, PIXY_GARNET) && hasQuestItems(player, PALUS_CHARM, ARKENIAS_NOTE, RED_FAIRY_DUST))
						{
							htmltext = "31845-05.html";
						}
					}
					break;
				}
				case BLIGHT_TREANT:
				{
					if (hasQuestItems(player, PALUS_CHARM, ARKENIAS_NOTE))
					{
						if (!hasAtLeastOneQuestItem(player, BLIGHT_TREANT_SAP, TIMIRIRAN_SEED))
						{
							htmltext = "31850-01.html";
						}
						else if (hasQuestItems(player, TIMIRIRAN_SEED) && !hasAtLeastOneQuestItem(player, BLIGHT_TREANT_SAP, BLACK_WILLOW_LEAF))
						{
							htmltext = "31850-03.html";
						}
						else if (hasQuestItems(player, TIMIRIRAN_SEED, BLACK_WILLOW_LEAF) && !hasQuestItems(player, BLIGHT_TREANT_SAP))
						{
							takeItems(player, TIMIRIRAN_SEED, -1);
							takeItems(player, BLACK_WILLOW_LEAF, 1);
							giveItems(player, BLIGHT_TREANT_SAP, 1);
							htmltext = "31850-04.html";
						}
						else if (hasQuestItems(player, BLIGHT_TREANT_SAP) && !hasQuestItems(player, TIMIRIRAN_SEED))
						{
							htmltext = "31850-05.html";
						}
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == MAGISTER_KAIRA)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
}
