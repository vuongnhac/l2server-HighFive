#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00108_JumbleTumbleDiamondFuss : Quest
{
	
	private const int COLLECTOR_GOUPH = 30523;
	private const int TRADER_REEP = 30516;
	private const int CARRIER_TOROCCO = 30555;
	private const int MINER_MARON = 30529;
	private const int BLACKSMITH_BRUNON = 30526;
	private const int WAREHOUSE_KEEPER_MURDOC = 30521;
	private const int WAREHOUSE_KEEPER_AIRY = 30522;
	
	
	private const int GOBLIN_BRIGAND_LEADER = 20323;
	private const int GOBLIN_BRIGAND_LIEUTENANT = 20324;
	private const int BLADE_BAT = 20480;
	
	
	private const int GOUPHS_CONTRACT = 1559;
	private const int REEPS_CONTRACT = 1560;
	private const int ELVEN_WINE = 1561;
	private const int BRUNONS_DICE = 1562;
	private const int BRUNONS_CONTRACT = 1563;
	private const int AQUAMARINE = 1564;
	private const int CHRYSOBERYL = 1565;
	private const int GEM_BOX = 1566;
	private const int COAL_PIECE = 1567;
	private const int BRUNONS_LETTER = 1568;
	private const int BERRY_TART = 1569;
	private const int BAT_DIAGRAM = 1570;
	private const int STAR_DIAMOND = 1571;
	
	
	private static readonly ItemHolder[] REWARDS =
	{
		new ItemHolder(1060, 100), 
		new ItemHolder(4412, 10), 
		new ItemHolder(4413, 10), 
		new ItemHolder(4414, 10), 
		new ItemHolder(4415, 10), 
		new ItemHolder(4416, 10), 
	};
	private const int SILVERSMITH_HAMMER = 1511;
	private static readonly ItemHolder SPIRITSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5790, 3000);
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 7000);
	
	
	private const int MIN_LEVEL = 10;
	private const int MAX_GEM_COUNT = 10;
	private static readonly Dictionary<int, Double> GOBLIN_DROP_CHANCES = new();
	static Q00108_JumbleTumbleDiamondFuss()
 {
		GOBLIN_DROP_CHANCES.Add(GOBLIN_BRIGAND_LEADER, 0.8);
		GOBLIN_DROP_CHANCES.Add(GOBLIN_BRIGAND_LIEUTENANT, 0.6);
	}
	private const int GUIDE_MISSION = 41;
	
	public Q00108_JumbleTumbleDiamondFuss()
	{
		Id=108;
		addStartNpc(COLLECTOR_GOUPH);
		addTalkId(COLLECTOR_GOUPH, TRADER_REEP, CARRIER_TOROCCO, MINER_MARON, BLACKSMITH_BRUNON, WAREHOUSE_KEEPER_MURDOC, WAREHOUSE_KEEPER_AIRY);
		addKillId(GOBLIN_BRIGAND_LEADER, GOBLIN_BRIGAND_LIEUTENANT, BLADE_BAT);
		registerQuestItems(GOUPHS_CONTRACT, REEPS_CONTRACT, ELVEN_WINE, BRUNONS_DICE, BRUNONS_CONTRACT, AQUAMARINE, CHRYSOBERYL, GEM_BOX, COAL_PIECE, BRUNONS_LETTER, BERRY_TART, BAT_DIAGRAM, STAR_DIAMOND);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "collector_gouph_q0108_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					giveItems(player, GOUPHS_CONTRACT, 1);
					htmltext = evt;
				}
				break;
			}
			case "carrier_torocco_q0108_02.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, REEPS_CONTRACT))
				{
					takeItems(player, REEPS_CONTRACT, -1);
					giveItems(player, ELVEN_WINE, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "blacksmith_bronp_q0108_02.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, BRUNONS_DICE))
				{
					takeItems(player, BRUNONS_DICE, -1);
					giveItems(player, BRUNONS_CONTRACT, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		
		switch (npc.getId())
		{
			case COLLECTOR_GOUPH:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						if (talker.getRace() != Race.DWARF)
						{
							htmltext = "collector_gouph_q0108_00.htm";
						}
						else if (talker.getLevel() < MIN_LEVEL)
						{
							htmltext = "collector_gouph_q0108_01.htm";
						}
						else
						{
							htmltext = "collector_gouph_q0108_02.htm";
						}
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								if (hasQuestItems(talker, GOUPHS_CONTRACT))
								{
									htmltext = "collector_gouph_q0108_04.html";
								}
								break;
							}
							case 2:
							case 3:
							case 4:
							case 5:
							case 6:
							{
								if (hasAtLeastOneQuestItem(talker, REEPS_CONTRACT, ELVEN_WINE, BRUNONS_DICE, BRUNONS_CONTRACT))
								{
									htmltext = "collector_gouph_q0108_05.html";
								}
								break;
							}
							case 7:
							{
								if (hasQuestItems(talker, GEM_BOX))
								{
									takeItems(talker, GEM_BOX, -1);
									giveItems(talker, COAL_PIECE, 1);
									qs.setCond(8, true);
									htmltext = "collector_gouph_q0108_06.html";
								}
								break;
							}
							case 8:
							case 9:
							case 10:
							case 11:
							{
								if (hasAtLeastOneQuestItem(talker, COAL_PIECE, BRUNONS_LETTER, BERRY_TART, BAT_DIAGRAM))
								{
									htmltext = "collector_gouph_q0108_07.html";
								}
								break;
							}
							case 12:
							{
								if (hasQuestItems(talker, STAR_DIAMOND))
								{
									if (talker.getLevel() < 25)
									{
										if (talker.isMageClass())
										{
											giveItems(talker, SPIRITSHOTS_NO_GRADE_FOR_ROOKIES);
											talker.Sounds.Add("tutorial_voice_027");
										}
										else
										{
											giveItems(talker, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
											talker.Sounds.Add("tutorial_voice_026");
										}
									}
									
									
									Quest newbieGuide = Guide;
									if (newbieGuide != null)
									{
										QuestState newbieGuideQs = newbieGuide.getQuestState(talker, true);
										if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
										{
											setNRMemo(newbieGuideQs, GUIDE_MISSION);
											setNRMemoState(newbieGuideQs, GUIDE_MISSION, 100000);
											showOnScreenMsg(talker, NpcStringId.ACQUISITION_OF_RACE_SPECIFIC_WEAPON_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
										}
										else
										{
											if (((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 1000000) / 100000) != 1)
											{
												setNRMemo(newbieGuideQs, GUIDE_MISSION);
												setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 100000);
												showOnScreenMsg(talker, NpcStringId.ACQUISITION_OF_RACE_SPECIFIC_WEAPON_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
											}
										}
									}
									
									addExpAndSp(talker, 34565, 2962);
									giveAdena(talker, 14666, true);
									foreach (ItemHolder reward in REWARDS)
									{
										giveItems(talker, reward);
									}
									
									giveItems(talker, SILVERSMITH_HAMMER, 1);
									qs.exitQuest(false, true);
									talker.sendPacket(new SocialAction(talker.getObjectId(), 3));
									htmltext = "collector_gouph_q0108_08.html";
								}
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(talker);
						break;
					}
				}
				break;
			}
			case TRADER_REEP:
			{
				int cond = qs.getCond();
				switch (cond)
				{
					case 1:
					{
						if (hasQuestItems(talker, GOUPHS_CONTRACT))
						{
							takeItems(talker, GOUPHS_CONTRACT, -1);
							giveItems(talker, REEPS_CONTRACT, 1);
							qs.setCond(2, true);
							htmltext = "trader_reep_q0108_01.html";
						}
						break;
					}
					case 2:
					{
						if (hasQuestItems(talker, REEPS_CONTRACT))
						{
							htmltext = "trader_reep_q0108_03.html";
						}
						break;
					}
					default:
					{
						if (cond > 2)
						{
							htmltext = "trader_reep_q0108_03.html";
						}
						break;
					}
				}
				break;
			}
			case CARRIER_TOROCCO:
			{
				switch (qs.getCond())
				{
					case 2:
					{
						if (hasQuestItems(talker, REEPS_CONTRACT))
						{
							htmltext = "carrier_torocco_q0108_01.html";
						}
						break;
					}
					case 3:
					{
						if (hasQuestItems(talker, ELVEN_WINE))
						{
							htmltext = "carrier_torocco_q0108_03.html";
						}
						break;
					}
					case 7:
					{
						if (hasQuestItems(talker, GEM_BOX))
						{
							htmltext = "carrier_torocco_q0108_04.html";
						}
						break;
					}
					default:
					{
						if (qs.isStarted())
						{
							htmltext = "carrier_torocco_q0108_05.html";
						}
						break;
					}
				}
				break;
			}
			case MINER_MARON:
			{
				int cond = qs.getCond();
				switch (cond)
				{
					case 3:
					{
						if (hasQuestItems(talker, ELVEN_WINE))
						{
							takeItems(talker, ELVEN_WINE, -1);
							giveItems(talker, BRUNONS_DICE, 1);
							qs.setCond(4, true);
							htmltext = "miner_maron_q0108_01.html";
						}
						break;
					}
					case 4:
					{
						if (hasQuestItems(talker, BRUNONS_DICE))
						{
							htmltext = "miner_maron_q0108_02.html";
						}
						break;
					}
					default:
					{
						if (cond > 4)
						{
							htmltext = "miner_maron_q0108_03.html";
						}
						break;
					}
				}
				break;
			}
			case BLACKSMITH_BRUNON:
			{
				switch (qs.getCond())
				{
					case 4:
					{
						if (hasQuestItems(talker, BRUNONS_DICE))
						{
							htmltext = "blacksmith_bronp_q0108_01.html";
						}
						break;
					}
					case 5:
					{
						if (hasQuestItems(talker, BRUNONS_CONTRACT))
						{
							htmltext = "blacksmith_bronp_q0108_03.html";
						}
						break;
					}
					case 6:
					{
						if (hasQuestItems(talker, BRUNONS_CONTRACT) && (getQuestItemsCount(talker, AQUAMARINE) >= MAX_GEM_COUNT) && (getQuestItemsCount(talker, CHRYSOBERYL) >= MAX_GEM_COUNT))
						{
							takeItems(talker, -1, BRUNONS_CONTRACT, AQUAMARINE, CHRYSOBERYL);
							giveItems(talker, GEM_BOX, 1);
							qs.setCond(7, true);
							htmltext = "blacksmith_bronp_q0108_04.html";
						}
						break;
					}
					case 7:
					{
						if (hasQuestItems(talker, GEM_BOX))
						{
							htmltext = "blacksmith_bronp_q0108_05.html";
						}
						break;
					}
					case 8:
					{
						if (hasQuestItems(talker, COAL_PIECE))
						{
							takeItems(talker, COAL_PIECE, -1);
							giveItems(talker, BRUNONS_LETTER, 1);
							qs.setCond(9, true);
							htmltext = "blacksmith_bronp_q0108_06.html";
						}
						break;
					}
					case 9:
					{
						if (hasQuestItems(talker, BRUNONS_LETTER))
						{
							htmltext = "blacksmith_bronp_q0108_07.html";
						}
						break;
					}
					case 10:
					case 11:
					case 12:
					{
						if (hasAtLeastOneQuestItem(talker, BERRY_TART, BAT_DIAGRAM, STAR_DIAMOND))
						{
							htmltext = "blacksmith_bronp_q0108_08.html";
						}
						break;
					}
				}
				break;
			}
			case WAREHOUSE_KEEPER_MURDOC:
			{
				switch (qs.getCond())
				{
					case 9:
					{
						if (hasQuestItems(talker, BRUNONS_LETTER))
						{
							takeItems(talker, BRUNONS_LETTER, -1);
							giveItems(talker, BERRY_TART, 1);
							qs.setCond(10, true);
							htmltext = "warehouse_murphrin_q0108_01.html";
						}
						break;
					}
					case 10:
					{
						if (hasQuestItems(talker, BERRY_TART))
						{
							htmltext = "warehouse_murphrin_q0108_02.html";
						}
						break;
					}
					case 11:
					case 12:
					{
						htmltext = "warehouse_murphrin_q0108_03.html";
						break;
					}
				}
				break;
			}
			case WAREHOUSE_KEEPER_AIRY:
			{
				switch (qs.getCond())
				{
					case 10:
					{
						if (hasQuestItems(talker, BERRY_TART))
						{
							takeItems(talker, BERRY_TART, -1);
							giveItems(talker, BAT_DIAGRAM, 1);
							qs.setCond(11, true);
							htmltext = "warehouse_airy_q0108_01.html";
						}
						break;
					}
					case 11:
					{
						if (hasQuestItems(talker, BAT_DIAGRAM))
						{
							htmltext = "warehouse_airy_q0108_02.html";
						}
						break;
					}
					case 12:
					{
						if (hasQuestItems(talker, STAR_DIAMOND))
						{
							htmltext = "warehouse_airy_q0108_03.html";
						}
						break;
					}
					default:
					{
						if (qs.isStarted())
						{
							htmltext = "warehouse_airy_q0108_04.html";
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int npcId = npc.getId();
		switch (npcId)
		{
			case GOBLIN_BRIGAND_LEADER:
			case GOBLIN_BRIGAND_LIEUTENANT:
			{
				if (qs.isCond(5) && hasQuestItems(killer, BRUNONS_CONTRACT))
				{
					Double dropChance = GOBLIN_DROP_CHANCES[npcId];
					bool playSound = false;
					if (giveItemRandomly(killer, npc, AQUAMARINE, 1, MAX_GEM_COUNT, dropChance, false))
					{
						if (getQuestItemsCount(killer, CHRYSOBERYL) >= MAX_GEM_COUNT)
						{
							qs.setCond(6, true);
							break;
						}
						
						playSound = true;
					}
					
					if (giveItemRandomly(killer, npc, CHRYSOBERYL, 1, MAX_GEM_COUNT, dropChance, false))
					{
						if (getQuestItemsCount(killer, AQUAMARINE) >= MAX_GEM_COUNT)
						{
							qs.setCond(6, true);
							break;
						}
						
						playSound = true;
					}
					
					if (playSound)
					{
						killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
				break;
			}
			case BLADE_BAT:
			{
				if (qs.isCond(11) && hasQuestItems(killer, BAT_DIAGRAM) && giveItemRandomly(killer, npc, STAR_DIAMOND, 1, 1, 0.2, true))
				{
					takeItems(killer, BAT_DIAGRAM, -1);
					qs.setCond(12);
				}
				break;
			}
		}
	}
}
