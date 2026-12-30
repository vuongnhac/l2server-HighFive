#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00418_PathOfTheArtisan : Quest
{
	
	private const int BLACKSMITH_SILVERA = 30527;
	private const int BLACKSMITH_PINTER = 30298;
	private const int BLACKSMITH_KLUTO = 30317;
	private const int IRON_GATES_LOCKIRIN = 30531;
	private const int WAREHOUSE_KEEPER_RYDEL = 31956;
	private const int MINERAL_TRADER_HITCHI = 31963;
	private const int RAILROAD_WORKER_OBI = 32052;
	
	
	private const int SILVERYS_RING = 1632;
	private const int PASS_1ST_CERTIFICATE = 1633;
	private const int PASS_2ND_CERTIFICATE = 1634;
	private const int BOOGLE_RATMAN_TOOTH = 1636;
	private const int BOOGLE_RATMAN_LEADERS_TOOTH = 1637;
	private const int KLUTOS_LETTER = 1638;
	private const int FOOTPRINT_OF_THIEF = 1639;
	private const int STOLEN_SECRET_BOX = 1640;
	private const int SECRET_BOX = 1641;
	
	
	private const int FINAL_PASS_CERTIFICATE = 1635;
	
	
	private const int VUKU_ORC_FIGHTER = 20017;
	private const int BOOGLE_RATMAN = 20389;
	private const int BOOGLE_RATMAN_LEADER = 20390;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00418_PathOfTheArtisan()
	{
		Id=418;
		addStartNpc(BLACKSMITH_SILVERA);
		addTalkId(BLACKSMITH_SILVERA, BLACKSMITH_PINTER, BLACKSMITH_KLUTO, IRON_GATES_LOCKIRIN, WAREHOUSE_KEEPER_RYDEL, MINERAL_TRADER_HITCHI, RAILROAD_WORKER_OBI);
		addKillId(VUKU_ORC_FIGHTER, BOOGLE_RATMAN, BOOGLE_RATMAN_LEADER);
		addAttackId(BOOGLE_RATMAN, BOOGLE_RATMAN_LEADER);
		registerQuestItems(SILVERYS_RING, PASS_1ST_CERTIFICATE, PASS_2ND_CERTIFICATE, BOOGLE_RATMAN_TOOTH, BOOGLE_RATMAN_LEADERS_TOOTH, KLUTOS_LETTER, FOOTPRINT_OF_THIEF, STOLEN_SECRET_BOX, SECRET_BOX);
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
				if (player.getPlayerClass() == PlayerClass.DWARVEN_FIGHTER)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, FINAL_PASS_CERTIFICATE))
						{
							htmltext = "blacksmith_silvery_q0418_04.htm";
						}
						else
						{
							htmltext = "blacksmith_silvery_q0418_05.htm";
						}
					}
					else
					{
						htmltext = "blacksmith_silvery_q0418_03.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.ARTISAN)
				{
					htmltext = "blacksmith_silvery_q0418_02a.htm";
				}
				else
				{
					htmltext = "blacksmith_silvery_q0418_02.htm";
				}
				break;
			}
			case "blacksmith_silvery_q0418_06.htm":
			{
				qs.startQuest();
				giveItems(player, SILVERYS_RING, 1);
				htmltext = evt;
				break;
			}
			case "blacksmith_silvery_q0418_08b.html":
			{
				takeItems(player, SILVERYS_RING, -1);
				takeItems(player, BOOGLE_RATMAN_TOOTH, -1);
				takeItems(player, BOOGLE_RATMAN_LEADERS_TOOTH, -1);
				giveItems(player, PASS_1ST_CERTIFICATE, 1);
				qs.setCond(3, true);
				htmltext = evt;
				break;
			}
			case "blacksmith_silvery_q0418_08c.html":
			{
				takeItems(player, SILVERYS_RING, -1);
				takeItems(player, BOOGLE_RATMAN_TOOTH, -1);
				takeItems(player, BOOGLE_RATMAN_LEADERS_TOOTH, -1);
				qs.setMemoState(10);
				qs.setCond(8, true);
				htmltext = evt;
				break;
			}
			case "blacksmith_pinter_q0418_02.html":
			case "blacksmith_kluto_q0418_02.html":
			case "blacksmith_kluto_q0418_03.html":
			case "blacksmith_kluto_q0418_05.html":
			case "blacksmith_kluto_q0418_06.html":
			case "blacksmith_kluto_q0418_11.html":
			case "first_elder_lockirin_q0418_02.html":
			case "first_elder_lockirin_q0418_03.html":
			case "first_elder_lockirin_q0418_04.html":
			case "warehouse_keeper_rydie_q0418_02.html":
			case "warehouse_keeper_rydie_q0418_03.html":
			case "railman_obi_q0418_02.html":
			case "railman_obi_q0418_03.html":
			case "railman_obi_q0418_04.html":
			case "railman_obi_q0418_05.html":
			case "railman_obi_q0418_06.html":
			case "railman_obi_q0418_10.html":
			case "railman_obi_q0418_11.html":
			case "railman_obi_q0418_12.html":
			{
				htmltext = evt;
				break;
			}
			case "blacksmith_pinter_q0418_03.html":
			{
				if (hasQuestItems(player, KLUTOS_LETTER))
				{
					takeItems(player, KLUTOS_LETTER, -1);
					giveItems(player, FOOTPRINT_OF_THIEF, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "blacksmith_pinter_q0418_06.html":
			{
				if (hasQuestItems(player, FOOTPRINT_OF_THIEF, STOLEN_SECRET_BOX))
				{
					giveItems(player, PASS_2ND_CERTIFICATE, 1);
					takeItems(player, FOOTPRINT_OF_THIEF, -1);
					takeItems(player, STOLEN_SECRET_BOX, -1);
					giveItems(player, SECRET_BOX, 1);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "blacksmith_kluto_q0418_04.html":
			{
				giveItems(player, KLUTOS_LETTER, 1);
				qs.setCond(4, true);
				htmltext = evt;
				break;
			}
			case "blacksmith_kluto_q0418_07.html":
			{
				giveItems(player, KLUTOS_LETTER, 1);
				qs.setCond(4);
				htmltext = evt;
				break;
			}
			case "blacksmith_kluto_q0418_10.html":
			{
				if (hasQuestItems(player, PASS_2ND_CERTIFICATE, SECRET_BOX))
				{
					giveAdena(player, 163800, true);
					giveItems(player, FINAL_PASS_CERTIFICATE, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 320534, 32452);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 456128, 30150);
					}
					else
					{
						addExpAndSp(player, 591724, 36848);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "blacksmith_kluto_q0418_12.html":
			{
				if (hasQuestItems(player, PASS_2ND_CERTIFICATE, SECRET_BOX))
				{
					giveAdena(player, 81900, true);
					giveItems(player, FINAL_PASS_CERTIFICATE, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 11726);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 15075);
					}
					else
					{
						addExpAndSp(player, 295862, 18424);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "first_elder_lockirin_q0418_05.html":
			{
				if (qs.isMemoState(101))
				{
					giveAdena(player, 81900, true);
					giveItems(player, FINAL_PASS_CERTIFICATE, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 11726);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 15075);
					}
					else
					{
						addExpAndSp(player, 295862, 18424);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "warehouse_keeper_rydie_q0418_04.html":
			{
				if (qs.isMemoState(201))
				{
					giveAdena(player, 81900, true);
					giveItems(player, FINAL_PASS_CERTIFICATE, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 11726);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 15075);
					}
					else
					{
						addExpAndSp(player, 295862, 18424);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "mineral_trader_hittchi_q0418_02.html":
			case "mineral_trader_hittchi_q0418_06.html":
			{
				if (qs.isMemoState(100))
				{
					htmltext = evt;
				}
				break;
			}
			case "mineral_trader_hittchi_q0418_03.html":
			{
				if (qs.isMemoState(100))
				{
					qs.setMemoState(101);
					qs.setCond(10, true);
					htmltext = evt;
				}
				break;
			}
			case "mineral_trader_hittchi_q0418_05.html":
			{
				if (qs.isMemoState(100))
				{
					qs.setMemoState(102);
					qs.setCond(11, true);
					htmltext = evt;
				}
				break;
			}
			case "mineral_trader_hittchi_q0418_07.html":
			{
				if (qs.isMemoState(100))
				{
					qs.setMemoState(201);
					qs.setCond(12, true);
					htmltext = evt;
				}
				break;
			}
			case "mineral_trader_hittchi_q0418_09.html":
			{
				if (qs.isMemoState(100))
				{
					qs.setMemoState(202);
					htmltext = evt;
				}
				break;
			}
			case "mineral_trader_hittchi_q0418_10.html":
			{
				if (qs.isMemoState(202))
				{
					giveAdena(player, 81900, true);
					giveItems(player, FINAL_PASS_CERTIFICATE, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 11726);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 15075);
					}
					else
					{
						addExpAndSp(player, 295862, 18424);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "railman_obi_q0418_07.html":
			{
				if (qs.isMemoState(10))
				{
					qs.setMemoState(100);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "railman_obi_q0418_13.html":
			{
				if (qs.isMemoState(102))
				{
					giveAdena(player, 81900, true);
					giveItems(player, FINAL_PASS_CERTIFICATE, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 160267, 11726);
					}
					else if (level == 19)
					{
						addExpAndSp(player, 228064, 15075);
					}
					else
					{
						addExpAndSp(player, 295862, 18424);
					}
					
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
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
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == BLACKSMITH_SILVERA)
			{
				htmltext = "blacksmith_silvery_q0418_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case BLACKSMITH_SILVERA:
				{
					if (hasQuestItems(player, SILVERYS_RING) && ((getQuestItemsCount(player, BOOGLE_RATMAN_TOOTH) + getQuestItemsCount(player, BOOGLE_RATMAN_LEADERS_TOOTH)) < 12))
					{
						htmltext = "blacksmith_silvery_q0418_07.html";
					}
					else if (hasQuestItems(player, SILVERYS_RING) && (getQuestItemsCount(player, BOOGLE_RATMAN_TOOTH) >= 10) && (getQuestItemsCount(player, BOOGLE_RATMAN_LEADERS_TOOTH) >= 2))
					{
						htmltext = "blacksmith_silvery_q0418_08a.html";
					}
					else if (hasQuestItems(player, PASS_1ST_CERTIFICATE))
					{
						htmltext = "blacksmith_silvery_q0418_09.html";
					}
					else if (!hasQuestItems(player, PASS_1ST_CERTIFICATE) && qs.isMemoState(10))
					{
						htmltext = "blacksmith_silvery_q0418_09a.html";
					}
					break;
				}
				case BLACKSMITH_PINTER:
				{
					if (hasQuestItems(player, PASS_1ST_CERTIFICATE, KLUTOS_LETTER))
					{
						htmltext = "blacksmith_pinter_q0418_01.html";
					}
					else if (hasQuestItems(player, PASS_1ST_CERTIFICATE, FOOTPRINT_OF_THIEF) && !hasQuestItems(player, STOLEN_SECRET_BOX))
					{
						htmltext = "blacksmith_pinter_q0418_04.html";
					}
					else if (hasQuestItems(player, PASS_1ST_CERTIFICATE, FOOTPRINT_OF_THIEF, STOLEN_SECRET_BOX))
					{
						htmltext = "blacksmith_pinter_q0418_05.html";
					}
					else if (hasQuestItems(player, PASS_1ST_CERTIFICATE, PASS_2ND_CERTIFICATE, SECRET_BOX))
					{
						htmltext = "blacksmith_pinter_q0418_07.html";
					}
					break;
				}
				case BLACKSMITH_KLUTO:
				{
					if (hasQuestItems(player, PASS_1ST_CERTIFICATE) && !hasAtLeastOneQuestItem(player, FOOTPRINT_OF_THIEF, KLUTOS_LETTER, PASS_2ND_CERTIFICATE, SECRET_BOX))
					{
						htmltext = "blacksmith_kluto_q0418_01.html";
					}
					else if (hasQuestItems(player, PASS_1ST_CERTIFICATE) && hasAtLeastOneQuestItem(player, KLUTOS_LETTER, FOOTPRINT_OF_THIEF))
					{
						htmltext = "blacksmith_kluto_q0418_08.html";
					}
					else if (hasQuestItems(player, PASS_1ST_CERTIFICATE, PASS_2ND_CERTIFICATE, SECRET_BOX))
					{
						htmltext = "blacksmith_kluto_q0418_09.html";
					}
					break;
				}
				case IRON_GATES_LOCKIRIN:
				{
					if (qs.isMemoState(101))
					{
						htmltext = "first_elder_lockirin_q0418_01.html";
					}
					break;
				}
				case WAREHOUSE_KEEPER_RYDEL:
				{
					if (qs.isMemoState(201))
					{
						htmltext = "warehouse_keeper_rydie_q0418_01.html";
					}
					break;
				}
				case MINERAL_TRADER_HITCHI:
				{
					switch (qs.getMemoState())
					{
						case 100:
						{
							htmltext = "mineral_trader_hittchi_q0418_01.html";
							break;
						}
						case 101:
						{
							htmltext = "mineral_trader_hittchi_q0418_04.html";
							break;
						}
						case 102:
						{
							htmltext = "mineral_trader_hittchi_q0418_06a.html";
							break;
						}
						case 201:
						{
							htmltext = "mineral_trader_hittchi_q0418_08.html";
							break;
						}
						case 202:
						{
							htmltext = "mineral_trader_hittchi_q0418_11.html";
							break;
						}
					}
					break;
				}
				case RAILROAD_WORKER_OBI:
				{
					switch (qs.getMemoState())
					{
						case 10:
						{
							htmltext = "railman_obi_q0418_01.html";
							break;
						}
						case 100:
						{
							htmltext = "railman_obi_q0418_08.html";
							break;
						}
						case 102:
						{
							htmltext = "railman_obi_q0418_09.html";
							break;
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		
		if (getQuestState(attacker, false) == null)
		{
			return;
		}
		
		switch (npc.getScriptValue())
		{
			case 0:
			{
				npc.setScriptValue(1);
				npc.getVariables().set("firstAttacker", attacker.getObjectId());
				break;
			}
			case 1:
			{
				if (npc.getVariables().getInt("firstAttacker") != attacker.getObjectId())
				{
					npc.setScriptValue(2);
				}
				break;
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
				case VUKU_ORC_FIGHTER:
				{
					if (hasQuestItems(killer, FOOTPRINT_OF_THIEF) && !hasQuestItems(killer, STOLEN_SECRET_BOX) && (getRandom(10) < 2))
					{
						giveItems(killer, STOLEN_SECRET_BOX, 1);
						qs.setCond(6, true);
					}
					break;
				}
				case BOOGLE_RATMAN:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, SILVERYS_RING) && (getQuestItemsCount(killer, BOOGLE_RATMAN_TOOTH) < 10) && (getRandom(10) < 7))
					{
						if (getQuestItemsCount(killer, BOOGLE_RATMAN_TOOTH) >= 9)
						{
							giveItems(killer, BOOGLE_RATMAN_TOOTH, 1);
							if (getQuestItemsCount(killer, BOOGLE_RATMAN_LEADERS_TOOTH) >= 2)
							{
								qs.setCond(2, true);
							}
						}
						else
						{
							giveItems(killer, BOOGLE_RATMAN_TOOTH, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case BOOGLE_RATMAN_LEADER:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, SILVERYS_RING) && (getQuestItemsCount(killer, BOOGLE_RATMAN_LEADERS_TOOTH) < 2) && (getRandom(10) < 5))
					{
						if (getQuestItemsCount(killer, BOOGLE_RATMAN_LEADERS_TOOTH) >= 1)
						{
							giveItems(killer, BOOGLE_RATMAN_LEADERS_TOOTH, 1);
							if (getQuestItemsCount(killer, BOOGLE_RATMAN_TOOTH) >= 10)
							{
								qs.setCond(2, true);
							}
						}
						else
						{
							giveItems(killer, BOOGLE_RATMAN_LEADERS_TOOTH, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
			}
		}
	}
}
