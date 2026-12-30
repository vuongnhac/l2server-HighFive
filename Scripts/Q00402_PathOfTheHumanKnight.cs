#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00402_PathOfTheHumanKnight : Quest
{
	
	private const int HIGH_PRIEST_BIOTIN = 30031;
	private const int LEVIAN = 30037;
	private const int CAPTAIN_GILBERT = 30039;
	private const int HIGH_PRIEST_RAYMOND = 30289;
	private const int CAPTAIN_BATHIS = 30332;
	private const int CAPTAIN_BEZIQUE = 30379;
	private const int SIR_KLAUS_VASPER = 30417;
	private const int SIR_ARON_TANFORD = 30653;
	
	
	private const int SQUIRES_MARK = 1271;
	private const int COIN_OF_LORDS1 = 1162;
	private const int COIN_OF_LORDS2 = 1163;
	private const int COIN_OF_LORDS3 = 1164;
	private const int COIN_OF_LORDS4 = 1165;
	private const int COIN_OF_LORDS5 = 1166;
	private const int COIN_OF_LORDS6 = 1167;
	private const int GLUDIO_GUARDS_1ST_BADGE = 1168;
	private const int BUGBEAR_NECKLACE = 1169;
	private const int EINHASADS_1ST_TEMPLE_BADGE = 1170;
	private const int EINHASAD_CRUCIFIX = 1171;
	private const int GLUDIO_GUARDS_2ND_BADGE = 1172;
	private const int VENOMOUS_SPIDERS_LEG = 1173;
	private const int EINHASADS_2ND_TEMPLE_BADGE = 1174;
	private const int LIZARDMANS_TOTEM = 1175;
	private const int GLUDIO_GUARDS_3RD_BADGE = 1176;
	private const int GIANT_SPIDERS_HUSK = 1177;
	private const int EINHASADS_3RD_TEMPLE_BADGE = 1178;
	private const int SKULL_OF_SILENT_HORROR = 1179;
	
	
	private const int SWORD_OF_RITUAL = 1161;
	
	
	private const int LANGK_LIZARDMAN_WARRIOR = 20024;
	private const int LANGK_LIZARDMAN_SCOUT = 20027;
	private const int LANGK_LIZARDMAN = 20030;
	private const int VENOMOUS_SPIDER = 20038;
	private const int ARACHNID_TRACKER = 20043;
	private const int ARACHNID_PREDATOR = 20050;
	private const int GIANT_SPIDER = 20103;
	private const int TALON_SPIDER = 20106;
	private const int BLADE_SPIDER = 20108;
	private const int SILENT_HORROR = 20404;
	private const int BUGBEAR_RAIDER = 20775;
	
	
	private const int UNDEAD_PRIEST = 27024;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00402_PathOfTheHumanKnight()
	{
		Id=402;
		addStartNpc(SIR_KLAUS_VASPER);
		addTalkId(SIR_KLAUS_VASPER, HIGH_PRIEST_BIOTIN, LEVIAN, HIGH_PRIEST_RAYMOND, CAPTAIN_GILBERT, CAPTAIN_BATHIS, CAPTAIN_BEZIQUE, SIR_ARON_TANFORD);
		addKillId(LANGK_LIZARDMAN_WARRIOR, LANGK_LIZARDMAN_SCOUT, LANGK_LIZARDMAN, VENOMOUS_SPIDER, ARACHNID_TRACKER, ARACHNID_PREDATOR, GIANT_SPIDER, TALON_SPIDER, BLADE_SPIDER, SILENT_HORROR, BUGBEAR_RAIDER, UNDEAD_PRIEST);
		registerQuestItems(SQUIRES_MARK, COIN_OF_LORDS1, COIN_OF_LORDS2, COIN_OF_LORDS3, COIN_OF_LORDS4, COIN_OF_LORDS5, COIN_OF_LORDS6, GLUDIO_GUARDS_1ST_BADGE, BUGBEAR_NECKLACE, EINHASADS_1ST_TEMPLE_BADGE, EINHASAD_CRUCIFIX, GLUDIO_GUARDS_2ND_BADGE, VENOMOUS_SPIDERS_LEG, EINHASADS_2ND_TEMPLE_BADGE, LIZARDMANS_TOTEM, GLUDIO_GUARDS_3RD_BADGE, GIANT_SPIDERS_HUSK, EINHASADS_3RD_TEMPLE_BADGE, SKULL_OF_SILENT_HORROR);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		long CoinCount = getQuestItemsCount(player, COIN_OF_LORDS1, COIN_OF_LORDS2, COIN_OF_LORDS3, COIN_OF_LORDS4, COIN_OF_LORDS5, COIN_OF_LORDS6);
		switch (evt)
		{
			case "ACCEPT":
			{
				if (player.getPlayerClass() == PlayerClass.FIGHTER)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, SWORD_OF_RITUAL))
						{
							htmltext = "sir_karrel_vasper_q0402_04.htm";
						}
						else
						{
							htmltext = "sir_karrel_vasper_q0402_05.htm";
						}
					}
					else
					{
						htmltext = "sir_karrel_vasper_q0402_02.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.KNIGHT)
				{
					htmltext = "sir_karrel_vasper_q0402_02a.htm";
				}
				else
				{
					htmltext = "sir_karrel_vasper_q0402_03.htm";
				}
				break;
			}
			case "sir_karrel_vasper_q0402_08.htm":
			{
				qs.startQuest();
				giveItems(player, SQUIRES_MARK, 1);
				htmltext = evt;
				break;
			}
			case "bishop_raimund_q0402_02.html":
			case "sir_karrel_vasper_q0402_06.html":
			case "sir_karrel_vasper_q0402_07.htm":
			case "sir_karrel_vasper_q0402_15.html":
			{
				htmltext = evt;
				break;
			}
			case "sir_karrel_vasper_q0402_13.html":
			{
				if (hasQuestItems(player, SQUIRES_MARK) && ((CoinCount) == 3))
				{
					giveAdena(player, 81900, true);
					giveItems(player, SWORD_OF_RITUAL, 1);
					
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 11576);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 14925);
					}
					else
					{
						addExpAndSp(player, 295862, 18274);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "sir_karrel_vasper_q0402_14.html":
			{
				if (hasQuestItems(player, SQUIRES_MARK) && ((CoinCount) > 3) && ((CoinCount) < 6))
				{
					giveAdena(player, 81900, true);
					giveItems(player, SWORD_OF_RITUAL, 1);
					
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 11576);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 14925);
					}
					else
					{
						addExpAndSp(player, 295862, 18274);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "quilt_q0402_02.html":
			{
				giveItems(player, EINHASADS_3RD_TEMPLE_BADGE, 1);
				htmltext = evt;
				break;
			}
			case "levian_q0402_02.html":
			{
				giveItems(player, EINHASADS_2ND_TEMPLE_BADGE, 1);
				htmltext = evt;
				break;
			}
			case "bishop_raimund_q0402_03.html":
			{
				giveItems(player, EINHASADS_1ST_TEMPLE_BADGE, 1);
				htmltext = evt;
				break;
			}
			case "gilbert_q0402_02.html":
			{
				giveItems(player, GLUDIO_GUARDS_3RD_BADGE, 1);
				htmltext = evt;
				break;
			}
			case "captain_bezique_q0402_02.html":
			{
				giveItems(player, GLUDIO_GUARDS_2ND_BADGE, 1);
				htmltext = evt;
				break;
			}
			case "captain_bathia_q0402_02.html":
			{
				giveItems(player, GLUDIO_GUARDS_1ST_BADGE, 1);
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
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == SIR_KLAUS_VASPER)
			{
				htmltext = "sir_karrel_vasper_q0402_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case SIR_KLAUS_VASPER:
				{
					long CoinCount = getQuestItemsCount(player, COIN_OF_LORDS1, COIN_OF_LORDS2, COIN_OF_LORDS3, COIN_OF_LORDS4, COIN_OF_LORDS5, COIN_OF_LORDS6);
					if (hasQuestItems(player, SQUIRES_MARK))
					{
						if ((CoinCount) < 3)
						{
							htmltext = "sir_karrel_vasper_q0402_09.html";
						}
						else if ((CoinCount) == 3)
						{
							htmltext = "sir_karrel_vasper_q0402_10.html";
						}
						else if (((CoinCount) > 3) && ((CoinCount) < 6))
						{
							htmltext = "sir_karrel_vasper_q0402_11.html";
						}
						else
						{
							giveAdena(player, 163800, true);
							giveItems(player, SWORD_OF_RITUAL, 1);
							
							int level = player.getLevel();
							if (level >= 20)
							{
								addExpAndSp(player, 320534, 23152);
							}
							else if (level == 19)
							{
								addExpAndSp(player, 456128, 29850);
							}
							else
							{
								addExpAndSp(player, 591724, 36542);
							}
							
							qs.exitQuest(false, true);
							player.sendPacket(new SocialAction(player.getObjectId(), 3));
							htmltext = "sir_karrel_vasper_q0402_12.html";
						}
					}
					break;
				}
				case HIGH_PRIEST_BIOTIN:
				{
					if (hasQuestItems(player, SQUIRES_MARK) && !hasAtLeastOneQuestItem(player, EINHASADS_3RD_TEMPLE_BADGE, COIN_OF_LORDS6))
					{
						htmltext = "quilt_q0402_01.html";
					}
					else if (hasQuestItems(player, EINHASADS_3RD_TEMPLE_BADGE))
					{
						if (getQuestItemsCount(player, SKULL_OF_SILENT_HORROR) < 10)
						{
							htmltext = "quilt_q0402_03.html";
						}
						else
						{
							giveItems(player, COIN_OF_LORDS6, 1);
							takeItems(player, EINHASADS_3RD_TEMPLE_BADGE, -1);
							takeItems(player, SKULL_OF_SILENT_HORROR, -1);
							htmltext = "quilt_q0402_04.html";
						}
					}
					else if (hasQuestItems(player, COIN_OF_LORDS6))
					{
						htmltext = "quilt_q0402_05.html";
					}
					break;
				}
				case LEVIAN:
				{
					if (hasQuestItems(player, SQUIRES_MARK) && !hasAtLeastOneQuestItem(player, EINHASADS_2ND_TEMPLE_BADGE, COIN_OF_LORDS4))
					{
						htmltext = "levian_q0402_01.html";
					}
					else if (hasQuestItems(player, EINHASADS_2ND_TEMPLE_BADGE))
					{
						if (getQuestItemsCount(player, LIZARDMANS_TOTEM) < 20)
						{
							htmltext = "levian_q0402_03.html";
						}
						else
						{
							giveItems(player, COIN_OF_LORDS4, 1);
							takeItems(player, EINHASADS_2ND_TEMPLE_BADGE, -1);
							takeItems(player, LIZARDMANS_TOTEM, -1);
							htmltext = "levian_q0402_04.html";
						}
					}
					else if (hasQuestItems(player, COIN_OF_LORDS4))
					{
						htmltext = "levian_q0402_05.html";
					}
					break;
				}
				case HIGH_PRIEST_RAYMOND:
				{
					if (hasQuestItems(player, SQUIRES_MARK) && !hasAtLeastOneQuestItem(player, EINHASADS_1ST_TEMPLE_BADGE, COIN_OF_LORDS2))
					{
						htmltext = "bishop_raimund_q0402_01.html";
					}
					else if (hasQuestItems(player, EINHASADS_1ST_TEMPLE_BADGE))
					{
						if (getQuestItemsCount(player, EINHASAD_CRUCIFIX) < 12)
						{
							htmltext = "bishop_raimund_q0402_04.html";
						}
						else
						{
							giveItems(player, COIN_OF_LORDS2, 1);
							takeItems(player, EINHASADS_1ST_TEMPLE_BADGE, -1);
							takeItems(player, EINHASAD_CRUCIFIX, -1);
							htmltext = "bishop_raimund_q0402_05.html";
						}
					}
					else if (hasQuestItems(player, COIN_OF_LORDS2))
					{
						htmltext = "bishop_raimund_q0402_06.html";
					}
					break;
				}
				case CAPTAIN_GILBERT:
				{
					if (hasQuestItems(player, SQUIRES_MARK) && !hasAtLeastOneQuestItem(player, GLUDIO_GUARDS_3RD_BADGE, COIN_OF_LORDS5))
					{
						htmltext = "gilbert_q0402_01.html";
					}
					else if (hasQuestItems(player, GLUDIO_GUARDS_3RD_BADGE))
					{
						if (getQuestItemsCount(player, GIANT_SPIDERS_HUSK) < 20)
						{
							htmltext = "gilbert_q0402_03.html";
						}
						else
						{
							giveItems(player, COIN_OF_LORDS5, 1);
							takeItems(player, GLUDIO_GUARDS_3RD_BADGE, -1);
							takeItems(player, GIANT_SPIDERS_HUSK, -1);
							htmltext = "gilbert_q0402_04.html";
						}
					}
					else if (hasQuestItems(player, COIN_OF_LORDS5))
					{
						htmltext = "gilbert_q0402_05.html";
					}
					break;
				}
				case CAPTAIN_BEZIQUE:
				{
					if (hasQuestItems(player, SQUIRES_MARK) && !hasAtLeastOneQuestItem(player, GLUDIO_GUARDS_2ND_BADGE, COIN_OF_LORDS3))
					{
						htmltext = "captain_bezique_q0402_01.html";
					}
					else if (hasQuestItems(player, GLUDIO_GUARDS_2ND_BADGE))
					{
						if (getQuestItemsCount(player, VENOMOUS_SPIDERS_LEG) < 20)
						{
							htmltext = "captain_bezique_q0402_03.html";
						}
						else
						{
							giveItems(player, COIN_OF_LORDS3, 1);
							takeItems(player, GLUDIO_GUARDS_2ND_BADGE, -1);
							takeItems(player, VENOMOUS_SPIDERS_LEG, -1);
							htmltext = "captain_bezique_q0402_04.html";
						}
					}
					else if (hasQuestItems(player, COIN_OF_LORDS3))
					{
						htmltext = "captain_bezique_q0402_05.html";
					}
					break;
				}
				case CAPTAIN_BATHIS:
				{
					if (hasQuestItems(player, SQUIRES_MARK) && !hasAtLeastOneQuestItem(player, GLUDIO_GUARDS_1ST_BADGE, COIN_OF_LORDS1))
					{
						htmltext = "captain_bathia_q0402_01.html";
					}
					else if (hasQuestItems(player, GLUDIO_GUARDS_1ST_BADGE))
					{
						if (getQuestItemsCount(player, BUGBEAR_NECKLACE) < 10)
						{
							htmltext = "captain_bathia_q0402_03.html";
						}
						else
						{
							giveItems(player, COIN_OF_LORDS1, 1);
							takeItems(player, GLUDIO_GUARDS_1ST_BADGE, -1);
							takeItems(player, BUGBEAR_NECKLACE, -1);
							htmltext = "captain_bathia_q0402_04.html";
						}
					}
					else if (hasQuestItems(player, COIN_OF_LORDS1))
					{
						htmltext = "captain_bathia_q0402_05.html";
					}
					break;
				}
				case SIR_ARON_TANFORD:
				{
					if (hasQuestItems(player, SQUIRES_MARK))
					{
						htmltext = "sir_aron_tanford_q0402_01.html";
					}
					break;
				}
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
				case LANGK_LIZARDMAN_WARRIOR:
				case LANGK_LIZARDMAN_SCOUT:
				case LANGK_LIZARDMAN:
				{
					if (hasQuestItems(killer, EINHASADS_2ND_TEMPLE_BADGE) && (getQuestItemsCount(killer, LIZARDMANS_TOTEM) < 20) && (getRandom(10) < 5))
					{
						giveItems(killer, LIZARDMANS_TOTEM, 1);
						if (getQuestItemsCount(killer, LIZARDMANS_TOTEM) >= 20)
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case VENOMOUS_SPIDER:
				case ARACHNID_TRACKER:
				case ARACHNID_PREDATOR:
				{
					if (hasQuestItems(killer, GLUDIO_GUARDS_2ND_BADGE) && (getQuestItemsCount(killer, VENOMOUS_SPIDERS_LEG) < 20))
					{
						giveItems(killer, VENOMOUS_SPIDERS_LEG, 1);
						if (getQuestItemsCount(killer, VENOMOUS_SPIDERS_LEG) >= 20)
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case GIANT_SPIDER:
				case TALON_SPIDER:
				case BLADE_SPIDER:
				{
					if (hasQuestItems(killer, GLUDIO_GUARDS_3RD_BADGE) && (getQuestItemsCount(killer, GIANT_SPIDERS_HUSK) < 20) && (getRandom(10) < 4))
					{
						giveItems(killer, GIANT_SPIDERS_HUSK, 1);
						if (getQuestItemsCount(killer, GIANT_SPIDERS_HUSK) >= 20)
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case SILENT_HORROR:
				{
					if (hasQuestItems(killer, EINHASADS_3RD_TEMPLE_BADGE) && (getQuestItemsCount(killer, SKULL_OF_SILENT_HORROR) < 10) && (getRandom(10) < 4))
					{
						giveItems(killer, SKULL_OF_SILENT_HORROR, 1);
						if (getQuestItemsCount(killer, SKULL_OF_SILENT_HORROR) >= 10)
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case BUGBEAR_RAIDER:
				{
					if (hasQuestItems(killer, GLUDIO_GUARDS_1ST_BADGE) && (getQuestItemsCount(killer, BUGBEAR_NECKLACE) < 10))
					{
						giveItems(killer, BUGBEAR_NECKLACE, 1);
						if (getQuestItemsCount(killer, BUGBEAR_NECKLACE) >= 10)
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case UNDEAD_PRIEST:
				{
					if (hasQuestItems(killer, EINHASADS_1ST_TEMPLE_BADGE) && (getQuestItemsCount(killer, EINHASAD_CRUCIFIX) < 12) && (getRandom(10) < 5))
					{
						giveItems(killer, EINHASAD_CRUCIFIX, 1);
						if (getQuestItemsCount(killer, EINHASAD_CRUCIFIX) >= 12)
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
			}
		}
	}
}
