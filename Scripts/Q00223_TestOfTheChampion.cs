#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00223_TestOfTheChampion : Quest
{
	
	private const int TRADER_GROOT = 30093;
	private const int CAPTAIN_MOUEN = 30196;
	private const int VETERAN_ASCALON = 30624;
	private const int MASON = 30625;
	
	
	private const int ASCALONS_1ST_LETTER = 3277;
	private const int MASONS_LETTER = 3278;
	private const int IRON_ROSE_RING = 3279;
	private const int ASCALONS_2ND_LETTER = 3280;
	private const int WHITE_ROSE_INSIGNIA = 3281;
	private const int GROOTS_LETTER = 3282;
	private const int ASCALONS_3RD_LETTER = 3283;
	private const int MOUENS_1ST_ORDER = 3284;
	private const int MOUENS_2ND_ORDER = 3285;
	private const int MOUENS_LETTER = 3286;
	private const int HARPYS_EGG = 3287;
	private const int MEDUSA_VENOM = 3288;
	private const int WINDSUS_BILE = 3289;
	private const int BLOODY_AXE_HEAD = 3290;
	private const int ROAD_RATMAN_HEAD = 3291;
	private const int LETO_LIZARDMAN_FANG = 3292;
	
	
	private const int MARK_OF_CHAMPION = 3276;
	private const int DIMENSIONAL_DIAMOND = 7562;
	
	
	private const int HARPY = 20145;
	private const int MEDUSA = 20158;
	private const int ROAD_SCAVENGER = 20551;
	private const int WINDSUS = 20553;
	private const int LETO_LIZARDMAN = 20577;
	private const int LETO_LIZARDMAN_ARCHER = 20578;
	private const int LETO_LIZARDMAN_SOLDIER = 20579;
	private const int LETO_LIZARDMAN_WARRIOR = 20580;
	private const int LETO_LIZARDMAN_SHAMAN = 20581;
	private const int LETO_LIZARDMAN_OCERLORD = 20582;
	private const int BLOODY_AXE_ELITE = 20780;
	
	
	private const int HARPY_MATRIARCH = 27088;
	private const int ROAD_COLLECTOR = 27089;
	
	
	private const int MIN_LEVEL = 39;
	
	public Q00223_TestOfTheChampion()
	{
		Id=223;
		addStartNpc(VETERAN_ASCALON);
		addTalkId(VETERAN_ASCALON, TRADER_GROOT, CAPTAIN_MOUEN, MASON);
		addKillId(HARPY, MEDUSA, WINDSUS, ROAD_SCAVENGER, LETO_LIZARDMAN, LETO_LIZARDMAN_ARCHER, LETO_LIZARDMAN_SOLDIER, LETO_LIZARDMAN_WARRIOR, LETO_LIZARDMAN_SHAMAN, LETO_LIZARDMAN_OCERLORD, BLOODY_AXE_ELITE, HARPY_MATRIARCH, ROAD_COLLECTOR);
		addAttackId(HARPY, ROAD_SCAVENGER, BLOODY_AXE_ELITE);
		registerQuestItems(ASCALONS_1ST_LETTER, MASONS_LETTER, IRON_ROSE_RING, ASCALONS_2ND_LETTER, WHITE_ROSE_INSIGNIA, GROOTS_LETTER, ASCALONS_3RD_LETTER, MOUENS_1ST_ORDER, MOUENS_2ND_ORDER, MOUENS_LETTER, HARPYS_EGG, MEDUSA_VENOM, WINDSUS_BILE, BLOODY_AXE_HEAD, ROAD_RATMAN_HEAD, LETO_LIZARDMAN_FANG);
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
					giveItems(player, ASCALONS_1ST_LETTER, 1);
					if (player.getVariables().getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						if (player.getPlayerClass() == PlayerClass.WARRIOR)
						{
							giveItems(player, DIMENSIONAL_DIAMOND, 72);
						}
						else
						{
							giveItems(player, DIMENSIONAL_DIAMOND, 64);
						}
						
						player.getVariables().set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = "30624-06a.htm";
					}
					else
					{
						htmltext = "30624-06.htm";
					}
				}
				break;
			}
			case "30624-05.htm":
			case "30196-02.html":
			case "30625-02.html":
			{
				htmltext = evt;
				break;
			}
			case "30624-10.html":
			{
				if (hasQuestItems(player, MASONS_LETTER))
				{
					takeItems(player, MASONS_LETTER, -1);
					giveItems(player, ASCALONS_2ND_LETTER, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "30624-14.html":
			{
				if (hasQuestItems(player, GROOTS_LETTER))
				{
					takeItems(player, GROOTS_LETTER, -1);
					giveItems(player, ASCALONS_3RD_LETTER, 1);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "30093-02.html":
			{
				if (hasQuestItems(player, ASCALONS_2ND_LETTER))
				{
					takeItems(player, ASCALONS_2ND_LETTER, -1);
					giveItems(player, WHITE_ROSE_INSIGNIA, 1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "30196-03.html":
			{
				if (hasQuestItems(player, ASCALONS_3RD_LETTER))
				{
					takeItems(player, ASCALONS_3RD_LETTER, -1);
					giveItems(player, MOUENS_1ST_ORDER, 1);
					qs.setCond(10, true);
					htmltext = evt;
				}
				break;
			}
			case "30196-06.html":
			{
				if (getQuestItemsCount(player, ROAD_RATMAN_HEAD) >= 10)
				{
					takeItems(player, MOUENS_1ST_ORDER, -1);
					giveItems(player, MOUENS_2ND_ORDER, 1);
					takeItems(player, ROAD_RATMAN_HEAD, -1);
					qs.setCond(12, true);
					htmltext = evt;
				}
				break;
			}
			case "30625-03.html":
			{
				if (hasQuestItems(player, ASCALONS_1ST_LETTER))
				{
					takeItems(player, ASCALONS_1ST_LETTER, -1);
					giveItems(player, IRON_ROSE_RING, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		QuestState qs = getQuestState(attacker, false);
		if ((qs != null) && qs.isStarted())
		{
			switch (npc.getId())
			{
				case HARPY:
				{
					switch (npc.getScriptValue())
					{
						case 0:
						{
							npc.getVariables().set("lastAttacker", attacker.getObjectId());
							if (hasQuestItems(attacker, WHITE_ROSE_INSIGNIA) && (getQuestItemsCount(attacker, HARPYS_EGG) < 30) && getRandomBoolean())
							{
								if (getRandom(10) < 7)
								{
									addAttackDesire(addSpawn(HARPY_MATRIARCH, npc, true, 0, false), attacker);
								}
								else
								{
									addAttackDesire(addSpawn(HARPY_MATRIARCH, npc, true, 0, false), attacker);
									addAttackDesire(addSpawn(HARPY_MATRIARCH, npc, true, 0, false), attacker);
								}
							}
							
							npc.setScriptValue(1);
							break;
						}
						case 1:
						{
							npc.setScriptValue(2);
							break;
						}
					}
					break;
				}
				case ROAD_SCAVENGER:
				{
					switch (npc.getScriptValue())
					{
						case 0:
						{
							npc.getVariables().set("lastAttacker", attacker.getObjectId());
							if (hasQuestItems(attacker, MOUENS_1ST_ORDER) && (getQuestItemsCount(attacker, ROAD_RATMAN_HEAD) < 10) && getRandomBoolean())
							{
								if (getRandom(10) < 7)
								{
									addAttackDesire(addSpawn(ROAD_COLLECTOR, npc, true, 0, false), attacker);
								}
								else
								{
									addAttackDesire(addSpawn(ROAD_COLLECTOR, npc, true, 0, false), attacker);
									addAttackDesire(addSpawn(ROAD_COLLECTOR, npc, true, 0, false), attacker);
								}
							}
							
							npc.setScriptValue(1);
							break;
						}
						case 1:
						{
							npc.setScriptValue(2);
							break;
						}
					}
					break;
				}
				case BLOODY_AXE_ELITE:
				{
					switch (npc.getScriptValue())
					{
						case 0:
						{
							npc.getVariables().set("lastAttacker", attacker.getObjectId());
							if (hasQuestItems(attacker, IRON_ROSE_RING) && (getQuestItemsCount(attacker, BLOODY_AXE_HEAD) < 10) && getRandomBoolean())
							{
								addAttackDesire(addSpawn(BLOODY_AXE_ELITE, npc, true, 0, false), attacker);
							}
							
							npc.setScriptValue(1);
							break;
						}
						case 1:
						{
							npc.setScriptValue(2);
							break;
						}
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
			switch (npc.getId())
			{
				case HARPY:
				case HARPY_MATRIARCH:
				{
					if (hasQuestItems(killer, WHITE_ROSE_INSIGNIA) && (getQuestItemsCount(killer, HARPYS_EGG) < 30))
					{
						if (getQuestItemsCount(killer, HARPYS_EGG) >= 28)
						{
							giveItems(killer, HARPYS_EGG, 2);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, MEDUSA_VENOM) >= 30) && (getQuestItemsCount(killer, WINDSUS_BILE) >= 30))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, HARPYS_EGG, 2);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case MEDUSA:
				{
					if (hasQuestItems(killer, WHITE_ROSE_INSIGNIA) && (getQuestItemsCount(killer, MEDUSA_VENOM) < 30))
					{
						if (getQuestItemsCount(killer, MEDUSA_VENOM) >= 27)
						{
							giveItems(killer, MEDUSA_VENOM, 3);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, HARPYS_EGG) >= 30) && (getQuestItemsCount(killer, WINDSUS_BILE) >= 30))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, MEDUSA_VENOM, 3);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case WINDSUS:
				{
					if (hasQuestItems(killer, WHITE_ROSE_INSIGNIA) && (getQuestItemsCount(killer, WINDSUS_BILE) < 30))
					{
						if (getQuestItemsCount(killer, WINDSUS_BILE) >= 27)
						{
							giveItems(killer, WINDSUS_BILE, 3);
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
							if ((getQuestItemsCount(killer, HARPYS_EGG) >= 30) && (getQuestItemsCount(killer, MEDUSA_VENOM) >= 30))
							{
								qs.setCond(7);
							}
						}
						else
						{
							giveItems(killer, WINDSUS_BILE, 3);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case ROAD_SCAVENGER:
				case ROAD_COLLECTOR:
				{
					if (hasQuestItems(killer, MOUENS_1ST_ORDER) && (getQuestItemsCount(killer, ROAD_RATMAN_HEAD) < 10))
					{
						if (getQuestItemsCount(killer, ROAD_RATMAN_HEAD) >= 9)
						{
							giveItems(killer, ROAD_RATMAN_HEAD, 1);
							qs.setCond(11, true);
						}
						else
						{
							giveItems(killer, ROAD_RATMAN_HEAD, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case LETO_LIZARDMAN:
				case LETO_LIZARDMAN_ARCHER:
				case LETO_LIZARDMAN_SOLDIER:
				case LETO_LIZARDMAN_WARRIOR:
				case LETO_LIZARDMAN_SHAMAN:
				case LETO_LIZARDMAN_OCERLORD:
				{
					if (hasQuestItems(killer, MOUENS_2ND_ORDER) && (getQuestItemsCount(killer, LETO_LIZARDMAN_FANG) < 10))
					{
						if (getQuestItemsCount(killer, LETO_LIZARDMAN_FANG) >= 9)
						{
							giveItems(killer, LETO_LIZARDMAN_FANG, 1);
							qs.setCond(13, true);
						}
						else
						{
							giveItems(killer, LETO_LIZARDMAN_FANG, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case BLOODY_AXE_ELITE:
				{
					if (hasQuestItems(killer, IRON_ROSE_RING) && (getQuestItemsCount(killer, BLOODY_AXE_HEAD) < 10))
					{
						if (getQuestItemsCount(killer, BLOODY_AXE_HEAD) >= 9)
						{
							giveItems(killer, BLOODY_AXE_HEAD, 1);
							qs.setCond(3, true);
						}
						else
						{
							giveItems(killer, BLOODY_AXE_HEAD, 1);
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
			if (npc.getId() == VETERAN_ASCALON)
			{
				if ((player.getPlayerClass() == PlayerClass.WARRIOR) || (player.getPlayerClass() == PlayerClass.ORC_RAIDER))
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (player.getPlayerClass() == PlayerClass.WARRIOR)
						{
							htmltext = "30624-03.htm";
						}
						else
						{
							htmltext = "30624-04.html";
						}
					}
					else
					{
						htmltext = "30624-01.html";
					}
				}
				else
				{
					htmltext = "30624-02.html";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case VETERAN_ASCALON:
				{
					if (hasQuestItems(player, ASCALONS_1ST_LETTER))
					{
						htmltext = "30624-07.html";
					}
					else if (hasQuestItems(player, IRON_ROSE_RING))
					{
						htmltext = "30624-08.html";
					}
					else if (hasQuestItems(player, MASONS_LETTER))
					{
						htmltext = "30624-09.html";
					}
					else if (hasQuestItems(player, ASCALONS_2ND_LETTER))
					{
						htmltext = "30624-11.html";
					}
					else if (hasQuestItems(player, WHITE_ROSE_INSIGNIA))
					{
						htmltext = "30624-12.html";
					}
					else if (hasQuestItems(player, GROOTS_LETTER))
					{
						htmltext = "30624-13.html";
					}
					else if (hasQuestItems(player, ASCALONS_3RD_LETTER))
					{
						htmltext = "30624-15.html";
					}
					else if (hasAtLeastOneQuestItem(player, MOUENS_1ST_ORDER, MOUENS_2ND_ORDER))
					{
						htmltext = "30624-16.html";
					}
					else if (hasQuestItems(player, MOUENS_LETTER))
					{
						giveAdena(player, 229764, true);
						giveItems(player, MARK_OF_CHAMPION, 1);
						addExpAndSp(player, 635371, 43600);
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "30624-17.html";
					}
					break;
				}
				case TRADER_GROOT:
				{
					if (hasQuestItems(player, ASCALONS_2ND_LETTER))
					{
						htmltext = "30093-01.html";
					}
					else if (hasQuestItems(player, WHITE_ROSE_INSIGNIA))
					{
						if ((getQuestItemsCount(player, HARPYS_EGG) >= 30) && (getQuestItemsCount(player, MEDUSA_VENOM) >= 30) && (getQuestItemsCount(player, WINDSUS_BILE) >= 30))
						{
							takeItems(player, WHITE_ROSE_INSIGNIA, -1);
							giveItems(player, GROOTS_LETTER, 1);
							takeItems(player, HARPYS_EGG, -1);
							takeItems(player, MEDUSA_VENOM, -1);
							takeItems(player, WINDSUS_BILE, -1);
							qs.setCond(8, true);
							htmltext = "30093-04.html";
						}
						else
						{
							htmltext = "30093-03.html";
						}
					}
					else if (hasQuestItems(player, GROOTS_LETTER))
					{
						htmltext = "30093-05.html";
					}
					else if (hasAtLeastOneQuestItem(player, ASCALONS_3RD_LETTER, MOUENS_1ST_ORDER, MOUENS_2ND_ORDER, MOUENS_LETTER))
					{
						htmltext = "30093-06.html";
					}
					break;
				}
				case CAPTAIN_MOUEN:
				{
					if (hasQuestItems(player, ASCALONS_3RD_LETTER))
					{
						htmltext = "30196-01.html";
					}
					else if (hasQuestItems(player, MOUENS_1ST_ORDER))
					{
						if (getQuestItemsCount(player, ROAD_RATMAN_HEAD) < 10)
						{
							htmltext = "30196-04.html";
						}
						else
						{
							htmltext = "30196-05.html";
						}
					}
					else if (hasQuestItems(player, MOUENS_2ND_ORDER))
					{
						if (getQuestItemsCount(player, LETO_LIZARDMAN_FANG) < 10)
						{
							htmltext = "30196-07.html";
						}
						else
						{
							takeItems(player, MOUENS_2ND_ORDER, -1);
							giveItems(player, MOUENS_LETTER, 1);
							takeItems(player, LETO_LIZARDMAN_FANG, -1);
							qs.setCond(14, true);
							htmltext = "30196-08.html";
						}
					}
					else if (hasQuestItems(player, MOUENS_LETTER))
					{
						htmltext = "30196-09.html";
					}
					break;
				}
				case MASON:
				{
					if (hasQuestItems(player, ASCALONS_1ST_LETTER))
					{
						htmltext = "30625-01.html";
					}
					else if (hasQuestItems(player, IRON_ROSE_RING))
					{
						if (getQuestItemsCount(player, BLOODY_AXE_HEAD) < 10)
						{
							htmltext = "30625-04.html";
						}
						else
						{
							giveItems(player, MASONS_LETTER, 1);
							takeItems(player, IRON_ROSE_RING, -1);
							takeItems(player, BLOODY_AXE_HEAD, -1);
							qs.setCond(4, true);
							htmltext = "30625-05.html";
						}
					}
					else if (hasQuestItems(player, MASONS_LETTER))
					{
						htmltext = "30625-06.html";
					}
					else if (hasAtLeastOneQuestItem(player, ASCALONS_2ND_LETTER, WHITE_ROSE_INSIGNIA, GROOTS_LETTER, ASCALONS_3RD_LETTER, MOUENS_1ST_ORDER, MOUENS_2ND_ORDER, MOUENS_LETTER))
					{
						htmltext = "30625-07.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == VETERAN_ASCALON)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
}
