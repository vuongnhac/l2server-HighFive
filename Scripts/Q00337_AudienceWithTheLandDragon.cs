#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00337_AudienceWithTheLandDragon : Quest
{
	
	private const int WAREHOUSE_CHIEF_MOKE = 30498;
	private const int BLACKSMITH_HELTON = 30678;
	private const int PREFECT_CHAKIRIS = 30705;
	private const int MAGISTER_KAIENA = 30720;
	private const int GABRIELLE = 30753;
	private const int ANTHARAS_WATCHMAN_GILMORE = 30754;
	private const int ANTHARAS_WATCHMAN_THEODRIC = 30755;
	private const int MASTER_KENDRA = 30851;
	private const int HIGH_PRIEST_ORVEN = 30857;
	
	
	private const int FEATHER_OF_GABRIELLE = 3852;
	private const int MARSH_STALKER_HORN = 3853;
	private const int MARSH_DRAKE_TALONS = 3854;
	private const int KRANROT_SKIN = 3855;
	private const int HAMRUT_LEG = 3856;
	private const int REMAINS_OF_SACRAFICE = 3857;
	private const int TOTEM_OF_LAND_DRAGON = 3858;
	private const int FRAGMENT_OF_ABYSS_JEWEL_1ST = 3859;
	private const int FRAGMENT_OF_ABYSS_JEWEL_2ND = 3860;
	private const int FRAGMENT_OF_ABYSS_JEWEL_3RD = 3861;
	private const int MARA_FANG = 3862;
	private const int MUSFEL_FANG = 3863;
	private const int MARK_OF_WATCHMAN = 3864;
	private const int HERALD_OF_SLAYER = 3890;
	
	
	private const int PORTAL_STONE = 3865;
	
	
	private const int BLOOD_QUEEN = 18001;
	private const int CAVE_MAIDEN = 20134;
	private const int CAVE_KEEPER = 20246;
	private const int CAVE_KEEPER_HOLD = 20277;
	private const int CAVE_MAIDEN_HOLD = 20287;
	private const int HARIT_LIZARDMAN_SHAMAN = 20644;
	private const int HARIT_LIZARDMAN_MATRIARCH = 20645;
	private const int HAMRUT = 20649;
	private const int KRANROT = 20650;
	private const int MARSH_STALKER = 20679;
	private const int MARSH_DRAKE = 20680;
	
	
	private const int ABYSSAL_JEWEL_1 = 27165;
	private const int ABYSSAL_JEWEL_2 = 27166;
	private const int ABYSSAL_JEWEL_3 = 27167;
	private const int JEWEL_GUARDIAN_MARA = 27168;
	private const int JEWEL_GUARDIAN_MUSFEL = 27169;
	private const int JEWEL_GUARDIAN_PYTON = 27170;
	private const int GHOST_OF_OFFERING = 27171;
	private const int HARIT_LIZARDMAN_ZEALOT = 27172;
	
	
	private const int MIN_LEVEL = 50;
	
	public Q00337_AudienceWithTheLandDragon()
	{
		Id=337;
		addStartNpc(GABRIELLE);
		addTalkId(GABRIELLE, WAREHOUSE_CHIEF_MOKE, BLACKSMITH_HELTON, PREFECT_CHAKIRIS, MAGISTER_KAIENA, ANTHARAS_WATCHMAN_GILMORE, ANTHARAS_WATCHMAN_THEODRIC, MASTER_KENDRA, HIGH_PRIEST_ORVEN);
		addKillId(BLOOD_QUEEN, CAVE_MAIDEN, CAVE_KEEPER, CAVE_KEEPER_HOLD, CAVE_MAIDEN_HOLD, HARIT_LIZARDMAN_SHAMAN, HARIT_LIZARDMAN_MATRIARCH, HAMRUT, KRANROT, MARSH_STALKER, MARSH_DRAKE, ABYSSAL_JEWEL_1, ABYSSAL_JEWEL_2, ABYSSAL_JEWEL_3, JEWEL_GUARDIAN_MARA, JEWEL_GUARDIAN_MUSFEL, JEWEL_GUARDIAN_PYTON, GHOST_OF_OFFERING, HARIT_LIZARDMAN_ZEALOT);
		addAttackId(ABYSSAL_JEWEL_1, ABYSSAL_JEWEL_2, ABYSSAL_JEWEL_3);
		registerQuestItems(FEATHER_OF_GABRIELLE, MARSH_STALKER_HORN, MARSH_DRAKE_TALONS, KRANROT_SKIN, HAMRUT_LEG, REMAINS_OF_SACRAFICE, TOTEM_OF_LAND_DRAGON, FRAGMENT_OF_ABYSS_JEWEL_1ST, FRAGMENT_OF_ABYSS_JEWEL_2ND, FRAGMENT_OF_ABYSS_JEWEL_3RD, MARA_FANG, MUSFEL_FANG, MARK_OF_WATCHMAN, HERALD_OF_SLAYER);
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
			case "gabrielle_q0337_05.htm":
			{
				if (qs.isCreated())
				{
					giveItems(player, FEATHER_OF_GABRIELLE, 1);
					qs.startQuest();
					qs.setMemoState(20000);
					htmltext = evt;
				}
				break;
			}
			case "gabrielle_q0337_09.html":
			{
				takeItems(player, MARK_OF_WATCHMAN, -1);
				qs.setMemoState(40000);
				qs.setCond(2, true);
				htmltext = evt;
				break;
			}
			case "watcher_antaras_gilmore_q0337_03.html":
			{
				qs.setMemoState(70000);
				qs.setCond(4, true);
				htmltext = evt;
				break;
			}
			case "watcher_antaras_theodric_q0337_05.html":
			{
				if (qs.isMemoState(70000) && hasQuestItems(player, FRAGMENT_OF_ABYSS_JEWEL_3RD))
				{
					giveItems(player, PORTAL_STONE, 1);
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "warehouse_chief_moke_q0337_02.html":
			case "blacksmith_helton_q0337_01a.html":
			case "gabrielle_q0337_01a.html":
			case "gabrielle_q0337_03.htm":
			case "gabrielle_q0337_04.htm":
			case "gabrielle_q0337_06a.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ("DESPAWN".Equals(evt))
		{
			npc.deleteMe();
		}
		else if ("DESPAWN_240".Equals(evt))
		{
			npc.deleteMe();
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == GABRIELLE)
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "gabrielle_q0337_01.htm" : "gabrielle_q0337_02.htm";
			}
			
			return htmltext;
		}
		
		int memoState = qs.getMemoState();
		if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case GABRIELLE:
				{
					if ((memoState >= 20000) && (memoState < 30000))
					{
						htmltext = "gabrielle_q0337_06.html";
					}
					else if (memoState == 30000)
					{
						htmltext = "gabrielle_q0337_08.html";
					}
					else if ((memoState >= 40000) && (memoState < 50000))
					{
						htmltext = "gabrielle_q0337_10.html";
					}
					else if (memoState == 50000)
					{
						takeItems(player, FEATHER_OF_GABRIELLE, -1);
						takeItems(player, MARK_OF_WATCHMAN, -1);
						giveItems(player, HERALD_OF_SLAYER, 1);
						qs.setMemoState(60000);
						qs.setCond(3, true);
						htmltext = "gabrielle_q0337_11.html";
					}
					else if (memoState == 60000)
					{
						htmltext = "gabrielle_q0337_12.html";
					}
					else if (memoState == 70000)
					{
						htmltext = "gabrielle_q0337_13.html";
					}
					break;
				}
				case WAREHOUSE_CHIEF_MOKE:
				{
					if ((memoState == 40000) || (memoState == 40001))
					{
						if (hasQuestItems(player, FRAGMENT_OF_ABYSS_JEWEL_1ST, MARA_FANG))
						{
							takeItems(player, FRAGMENT_OF_ABYSS_JEWEL_1ST, -1);
							takeItems(player, MARA_FANG, -1);
							giveItems(player, MARK_OF_WATCHMAN, 1);
							if (qs.getMemoState() == 40001)
							{
								qs.setMemoState(50000);
							}
							else
							{
								qs.setMemoState(40010);
							}
							
							htmltext = "warehouse_chief_moke_q0337_03.html";
						}
						else
						{
							htmltext = "warehouse_chief_moke_q0337_01.html";
						}
					}
					else if (memoState == 40010)
					{
						htmltext = "warehouse_chief_moke_q0337_04.html";
					}
					else if (memoState >= 50000)
					{
						htmltext = "warehouse_chief_moke_q0337_05.html";
					}
					break;
				}
				case BLACKSMITH_HELTON:
				{
					if ((memoState == 40000) || (memoState == 40010))
					{
						if (hasQuestItems(player, FRAGMENT_OF_ABYSS_JEWEL_2ND, MUSFEL_FANG))
						{
							takeItems(player, FRAGMENT_OF_ABYSS_JEWEL_2ND, -1);
							takeItems(player, MUSFEL_FANG, -1);
							giveItems(player, MARK_OF_WATCHMAN, 1);
							if (qs.getMemoState() == 40010)
							{
								qs.setMemoState(50000);
							}
							else
							{
								qs.setMemoState(40001);
							}
							
							htmltext = "blacksmith_helton_q0337_02.html";
						}
						else
						{
							htmltext = "blacksmith_helton_q0337_01.html";
						}
					}
					else if (memoState == 40001)
					{
						htmltext = "blacksmith_helton_q0337_03.html";
					}
					else if (memoState >= 50000)
					{
						htmltext = "blacksmith_helton_q0337_04.html";
					}
					break;
				}
				case PREFECT_CHAKIRIS:
				{
					switch (qs.getMemoState())
					{
						case 21101:
						case 21000:
						case 21100:
						case 21001:
						case 20101:
						case 20100:
						case 20001:
						case 20000:
						{
							if (hasQuestItems(player, KRANROT_SKIN, HAMRUT_LEG))
							{
								takeItems(player, KRANROT_SKIN, -1);
								takeItems(player, HAMRUT_LEG, -1);
								giveItems(player, MARK_OF_WATCHMAN, 1);
								if ((qs.getMemoState() + 10) == 21111)
								{
									qs.setMemoState(30000);
								}
								else
								{
									qs.setMemoState(qs.getMemoState() + 10);
								}
								
								htmltext = "prefect_chakiris_q0337_02.html";
							}
							else
							{
								htmltext = "prefect_chakiris_q0337_01.html";
							}
							break;
						}
						case 21110:
						case 21011:
						case 21010:
						case 20111:
						case 20110:
						case 20011:
						case 20010:
						{
							htmltext = "prefect_chakiris_q0337_03.html";
							break;
						}
					}
					
					if (memoState >= 30000)
					{
						htmltext = "prefect_chakiris_q0337_04.html";
					}
					break;
				}
				case MAGISTER_KAIENA:
				{
					switch (qs.getMemoState())
					{
						case 20111:
						case 20110:
						case 20101:
						case 20100:
						case 20010:
						case 20011:
						case 20001:
						case 20000:
						{
							if (hasQuestItems(player, MARSH_STALKER_HORN, MARSH_DRAKE_TALONS))
							{
								takeItems(player, MARSH_STALKER_HORN, -1);
								takeItems(player, MARSH_DRAKE_TALONS, -1);
								giveItems(player, MARK_OF_WATCHMAN, 1);
								if ((qs.getMemoState() + 1000) == 21111)
								{
									qs.setMemoState(30000);
								}
								else
								{
									qs.setMemoState(qs.getMemoState() + 1000);
								}
								
								htmltext = "magister_kaiena_q0337_02.html";
							}
							else
							{
								htmltext = "magister_kaiena_q0337_01.html";
							}
							break;
						}
						case 21110:
						case 21101:
						case 21100:
						case 21011:
						case 21010:
						case 21001:
						case 21000:
						{
							htmltext = "magister_kaiena_q0337_03.html";
							break;
						}
					}
					
					if (memoState >= 30000)
					{
						htmltext = "magister_kaiena_q0337_04.html";
					}
					break;
				}
				case ANTHARAS_WATCHMAN_GILMORE:
				{
					if (memoState < 60000)
					{
						htmltext = "watcher_antaras_gilmore_q0337_01.html";
					}
					else if (memoState == 60000)
					{
						htmltext = "watcher_antaras_gilmore_q0337_02.html";
					}
					else if (memoState == 70000)
					{
						if (hasQuestItems(player, FRAGMENT_OF_ABYSS_JEWEL_3RD))
						{
							htmltext = "watcher_antaras_gilmore_q0337_05.html";
						}
						else
						{
							htmltext = "watcher_antaras_gilmore_q0337_04.html";
						}
					}
					break;
				}
				case ANTHARAS_WATCHMAN_THEODRIC:
				{
					if (memoState < 60000)
					{
						htmltext = "watcher_antaras_theodric_q0337_01.html";
					}
					else if (memoState == 60000)
					{
						htmltext = "watcher_antaras_theodric_q0337_02.html";
					}
					else if (memoState == 70000)
					{
						if (!hasQuestItems(player, FRAGMENT_OF_ABYSS_JEWEL_3RD))
						{
							htmltext = "watcher_antaras_theodric_q0337_03.html";
						}
						else
						{
							htmltext = "watcher_antaras_theodric_q0337_04.html";
						}
					}
					break;
				}
				case MASTER_KENDRA:
				{
					switch (qs.getMemoState())
					{
						case 21110:
						case 21100:
						case 21010:
						case 21000:
						case 20110:
						case 20100:
						case 20010:
						case 20000:
						{
							if (!hasQuestItems(player, TOTEM_OF_LAND_DRAGON))
							{
								htmltext = "master_kendra_q0337_01.html";
							}
							else
							{
								takeItems(player, TOTEM_OF_LAND_DRAGON, -1);
								giveItems(player, MARK_OF_WATCHMAN, 1);
								if ((qs.getMemoState() + 1) == 21111)
								{
									qs.setMemoState(30000);
								}
								else
								{
									qs.setMemoState(qs.getMemoState() + 1);
								}
								
								htmltext = "master_kendra_q0337_02.html";
							}
							break;
						}
						case 21101:
						case 21011:
						case 21001:
						case 20111:
						case 20101:
						case 20011:
						case 20001:
						{
							htmltext = "master_kendra_q0337_03.html";
							break;
						}
					}
					
					if (memoState >= 30000)
					{
						htmltext = "master_kendra_q0337_04.html";
					}
					break;
				}
				case HIGH_PRIEST_ORVEN:
				{
					switch (qs.getMemoState())
					{
						case 21011:
						case 21010:
						case 21001:
						case 21000:
						case 20011:
						case 20010:
						case 20001:
						case 20000:
						{
							if (!hasQuestItems(player, REMAINS_OF_SACRAFICE))
							{
								htmltext = "highpriest_orven_q0337_01.html";
							}
							else
							{
								takeItems(player, REMAINS_OF_SACRAFICE, -1);
								giveItems(player, MARK_OF_WATCHMAN, 1);
								if ((qs.getMemoState() + 100) == 21111)
								{
									qs.setMemoState(30000);
								}
								else
								{
									qs.setMemoState(qs.getMemoState() + 100);
								}
								
								htmltext = "highpriest_orven_q0337_02.html";
							}
							break;
						}
						case 21110:
						case 21101:
						case 21100:
						case 20111:
						case 20110:
						case 20101:
						case 20100:
						{
							htmltext = "highpriest_orven_q0337_03.html";
							break;
						}
					}
					
					if (memoState >= 30000)
					{
						htmltext = "highpriest_orven_q0337_04.html";
					}
					break;
				}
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
				case ABYSSAL_JEWEL_1:
				{
					if (qs.isMemoState(40000) || (qs.isMemoState(40001)))
					{
						if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.8)) && (npc.getVariables().getInt("i_quest0") == 0))
						{
							for (int i = 0; i < 20; i++)
							{
								addAttackDesire(addSpawn(JEWEL_GUARDIAN_MARA, npc, true, 180000), attacker);
							}
							
							npc.getVariables().set("i_quest0", 1);
							startScriptTimer("DESPAWN", 900000, npc, attacker);
						}
						
						if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.4)) && !hasQuestItems(attacker, FRAGMENT_OF_ABYSS_JEWEL_1ST))
						{
							giveItems(attacker, FRAGMENT_OF_ABYSS_JEWEL_1ST, 1);
							attacker.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							startScriptTimer("DESPAWN_240", 240000, npc, attacker);
						}
					}
					
					if (npc.getCurrentHp() < (npc.getMaxHp() * 0.1))
					{
						npc.deleteMe();
					}
					break;
				}
				case ABYSSAL_JEWEL_2:
				{
					if (qs.isMemoState(40000) || (qs.isMemoState(40010)))
					{
						if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.8)) && (npc.getVariables().getInt("i_quest0") == 0))
						{
							for (int i = 0; i < 20; i++)
							{
								addAttackDesire(addSpawn(JEWEL_GUARDIAN_MUSFEL, npc, true, 180000), attacker);
							}
							
							npc.getVariables().set("i_quest0", 1);
							startScriptTimer("DESPAWN", 900000, npc, attacker);
						}
						
						if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.4)) && !hasQuestItems(attacker, FRAGMENT_OF_ABYSS_JEWEL_2ND))
						{
							giveItems(attacker, FRAGMENT_OF_ABYSS_JEWEL_2ND, 1);
							attacker.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							startScriptTimer("DESPAWN_240", 240000, npc, attacker);
						}
					}
					
					if (npc.getCurrentHp() < (npc.getMaxHp() * 0.1))
					{
						npc.deleteMe();
					}
					break;
				}
				case ABYSSAL_JEWEL_3:
				{
					if (qs.isMemoState(70000))
					{
						if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.8)) && (npc.getVariables().getInt("i_quest0") == 0))
						{
							addAttackDesire(addSpawn(JEWEL_GUARDIAN_PYTON, npc, true, 180000), attacker);
							addAttackDesire(addSpawn(JEWEL_GUARDIAN_PYTON, npc, true, 180000), attacker);
							addAttackDesire(addSpawn(JEWEL_GUARDIAN_PYTON, npc, true, 180000), attacker);
							addAttackDesire(addSpawn(JEWEL_GUARDIAN_PYTON, npc, true, 180000), attacker);
							npc.getVariables().set("i_quest0", 1);
						}
						
						if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.4)) && !hasQuestItems(attacker, FRAGMENT_OF_ABYSS_JEWEL_3RD))
						{
							giveItems(attacker, FRAGMENT_OF_ABYSS_JEWEL_3RD, 1);
							attacker.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					
					if (npc.getCurrentHp() < (npc.getMaxHp() * 0.1))
					{
						npc.deleteMe();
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
				case BLOOD_QUEEN:
				{
					switch (qs.getMemoState())
					{
						case 21011:
						case 21010:
						case 21001:
						case 21000:
						case 20011:
						case 20010:
						case 20001:
						case 20000:
						{
							if (!hasQuestItems(killer, REMAINS_OF_SACRAFICE))
							{
								for (int i = 0; i < 8; i++)
								{
									addSpawn(GHOST_OF_OFFERING, npc, true, 180000);
								}
							}
							break;
						}
					}
					break;
				}
				case CAVE_MAIDEN:
				case CAVE_KEEPER:
				case CAVE_KEEPER_HOLD:
				case CAVE_MAIDEN_HOLD:
				{
					if (qs.isMemoState(70000) && !hasQuestItems(killer, FRAGMENT_OF_ABYSS_JEWEL_3RD) && (getRandom(5) == 0))
					{
						addSpawn(ABYSSAL_JEWEL_3, npc, true, 180000);
					}
					break;
				}
				case HARIT_LIZARDMAN_SHAMAN:
				{
					switch (qs.getMemoState())
					{
						case 21110:
						case 21100:
						case 21010:
						case 21000:
						case 20110:
						case 20100:
						case 20010:
						case 20000:
						{
							if (!hasQuestItems(killer, TOTEM_OF_LAND_DRAGON))
							{
								addAttackDesire(addSpawn(HARIT_LIZARDMAN_ZEALOT, npc, true, 180000), killer);
								addAttackDesire(addSpawn(HARIT_LIZARDMAN_ZEALOT, npc, true, 180000), killer);
								addAttackDesire(addSpawn(HARIT_LIZARDMAN_ZEALOT, npc, true, 180000), killer);
							}
							break;
						}
					}
					break;
				}
				case HARIT_LIZARDMAN_MATRIARCH:
				{
					switch (qs.getMemoState())
					{
						case 21110:
						case 21100:
						case 21010:
						case 21000:
						case 20110:
						case 20100:
						case 20010:
						case 20000:
						{
							if (!hasQuestItems(killer, TOTEM_OF_LAND_DRAGON) && (getRandom(5) == 0))
							{
								addAttackDesire(addSpawn(HARIT_LIZARDMAN_ZEALOT, npc, true, 180000), killer);
								addAttackDesire(addSpawn(HARIT_LIZARDMAN_ZEALOT, npc, true, 180000), killer);
								addAttackDesire(addSpawn(HARIT_LIZARDMAN_ZEALOT, npc, true, 180000), killer);
							}
							break;
						}
					}
					break;
				}
				case HAMRUT:
				{
					switch (qs.getMemoState())
					{
						case 21101:
						case 21100:
						case 21001:
						case 21000:
						case 20101:
						case 20100:
						case 20001:
						case 20000:
						{
							if (!hasQuestItems(killer, HAMRUT_LEG))
							{
								giveItems(killer, HAMRUT_LEG, 1);
								killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							}
							break;
						}
					}
					break;
				}
				case KRANROT:
				{
					switch (qs.getMemoState())
					{
						case 21101:
						case 21100:
						case 21001:
						case 21000:
						case 20101:
						case 20100:
						case 20001:
						case 20000:
						{
							if (!hasQuestItems(killer, KRANROT_SKIN))
							{
								giveItems(killer, KRANROT_SKIN, 1);
								killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							}
							break;
						}
					}
					break;
				}
				case MARSH_STALKER:
				{
					switch (qs.getMemoState())
					{
						case 20111:
						case 20110:
						case 20101:
						case 20100:
						case 20011:
						case 20010:
						case 20001:
						case 20000:
						{
							if (!hasQuestItems(killer, MARSH_STALKER_HORN))
							{
								giveItems(killer, MARSH_STALKER_HORN, 1);
								killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							}
							break;
						}
					}
					break;
				}
				case MARSH_DRAKE:
				{
					switch (qs.getMemoState())
					{
						case 20111:
						case 20110:
						case 20101:
						case 20100:
						case 20011:
						case 20010:
						case 20001:
						case 20000:
						{
							if (!hasQuestItems(killer, MARSH_DRAKE_TALONS))
							{
								giveItems(killer, MARSH_DRAKE_TALONS, 1);
								killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							}
							break;
						}
					}
					break;
				}
				case JEWEL_GUARDIAN_MARA:
				{
					if ((qs.isMemoState(40000) || (qs.isMemoState(40001))) && !hasQuestItems(killer, MARA_FANG))
					{
						giveItems(killer, MARA_FANG, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
					break;
				}
				case JEWEL_GUARDIAN_MUSFEL:
				{
					if ((qs.isMemoState(40000) || (qs.isMemoState(40010))) && !hasQuestItems(killer, MUSFEL_FANG))
					{
						giveItems(killer, MUSFEL_FANG, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
					break;
				}
				case GHOST_OF_OFFERING:
				{
					switch (qs.getMemoState())
					{
						case 21011:
						case 21010:
						case 21001:
						case 21000:
						case 20011:
						case 20010:
						case 20001:
						case 20000:
						{
							if (!hasQuestItems(killer, REMAINS_OF_SACRAFICE))
							{
								giveItems(killer, REMAINS_OF_SACRAFICE, 1);
								killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							}
							break;
						}
					}
					break;
				}
				case HARIT_LIZARDMAN_ZEALOT:
				{
					switch (qs.getMemoState())
					{
						case 21110:
						case 21100:
						case 21010:
						case 21000:
						case 20110:
						case 20100:
						case 20010:
						case 20000:
						{
							if (!hasQuestItems(killer, TOTEM_OF_LAND_DRAGON))
							{
								giveItems(killer, TOTEM_OF_LAND_DRAGON, 1);
								killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
							}
							break;
						}
					}
					break;
				}
			}
		}
	}
}
