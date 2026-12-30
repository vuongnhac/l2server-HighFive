#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00174_SupplyCheck : Quest
{
	
	private const int CASCA = 32139;
	private const int ERINU = 32164;
	private const int NIKA = 32167;
	private const int BENIS = 32170;
	private const int MARCELA = 32173;
	
	
	private const int WAREHOUSE_MANIFEST = 9792;
	private const int GROCERY_STORE_MANIFEST = 9793;
	private const int WEAPON_SHOP_MANIFEST = 9794;
	private const int SUPPLY_REPORT = 9795;
	private static readonly int[] REWARD =
	{
		23, 
		43, 
		49, 
		2386, 
		37, 
	};
	
	
	private const int MIN_LEVEL = 2;
	private const int GUIDE_MISSION = 41;
	
	public Q00174_SupplyCheck()
	{
		Id=174;
		addStartNpc(MARCELA);
		addTalkId(MARCELA, BENIS, NIKA, ERINU, CASCA);
		registerQuestItems(WAREHOUSE_MANIFEST, GROCERY_STORE_MANIFEST, WEAPON_SHOP_MANIFEST, SUPPLY_REPORT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.Equals("zerstorer_morsell_q0174_04.html") || !qs.isCreated())
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case MARCELA:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "zerstorer_morsell_q0174_01.html" : "zerstorer_morsell_q0174_02.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "zerstorer_morsell_q0174_05.html";
								break;
							}
							case 2:
							{
								if (hasQuestItems(player, WAREHOUSE_MANIFEST))
								{
									takeItems(player, WAREHOUSE_MANIFEST, -1);
									qs.setCond(3, true);
									htmltext = "zerstorer_morsell_q0174_06.html";
								}
								break;
							}
							case 3:
							{
								htmltext = "zerstorer_morsell_q0174_07.html";
								break;
							}
							case 5:
							{
								htmltext = "zerstorer_morsell_q0174_09.html";
								break;
							}
							case 6:
							{
								if (hasQuestItems(player, WEAPON_SHOP_MANIFEST))
								{
									takeItems(player, WEAPON_SHOP_MANIFEST, -1);
									giveItems(player, SUPPLY_REPORT, 1);
									qs.setCond(7, true);
									htmltext = "zerstorer_morsell_q0174_10.html";
								}
								break;
							}
							case 7:
							{
								htmltext = "zerstorer_morsell_q0174_11.html";
								break;
							}
							
							case 4:
							case 8:
							{
								takeItems(player, GROCERY_STORE_MANIFEST, -1);
								foreach (int itemId in REWARD)
								{
									giveItems(player, itemId, 1);
								}
								
								
								Quest newbieGuide = Guide;
								if (newbieGuide != null)
								{
									QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
									if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
									{
										setNRMemo(newbieGuideQs, GUIDE_MISSION);
										setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1);
										showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
									}
									else if ((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 10) != 1)
									{
										setNRMemo(newbieGuideQs, GUIDE_MISSION);
										setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 1);
										showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
									}
								}
								
								addExpAndSp(player, 5672, 446);
								giveAdena(player, 2466, true);
								qs.exitQuest(false, true);
								htmltext = "zerstorer_morsell_q0174_12.html";
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case BENIS:
			{
				if (qs.isCond(1))
				{
					giveItems(player, WAREHOUSE_MANIFEST, 1);
					qs.setCond(2, true);
					htmltext = "warehouse_keeper_benis_q0174_01.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "warehouse_keeper_benis_q0174_02.html";
				}
				else if (qs.isStarted())
				{
					htmltext = "warehouse_keeper_benis_q0174_03.html";
				}
				break;
			}
			case NIKA:
			{
				if (qs.isCond(3))
				{
					giveItems(player, GROCERY_STORE_MANIFEST, 1);
					qs.setCond(4, true);
					htmltext = "trader_neagel_q0174_02.html";
				}
				else if (qs.isCond(4))
				{
					htmltext = "trader_neagel_q0174_03.html";
				}
				else
				{
					htmltext = qs.isStarted() ? "trader_neagel_q0174_04.html" : "trader_neagel_q0174_01.html";
				}
				break;
			}
			case ERINU:
			{
				if (qs.isCond(5))
				{
					giveItems(player, WEAPON_SHOP_MANIFEST, 1);
					qs.setCond(6, true);
					htmltext = "trader_erinu_q0174_02.html";
				}
				else if (qs.isCond(6))
				{
					htmltext = "trader_erinu_q0174_03.html";
				}
				else
				{
					htmltext = qs.isStarted() ? "trader_erinu_q0174_04.html" : "trader_erinu_q0174_01.html";
				}
				break;
			}
			case CASCA:
			{
				if (qs.isCond(7) && hasQuestItems(player, SUPPLY_REPORT))
				{
					takeItems(player, SUPPLY_REPORT, -1);
					qs.setCond(8, true);
					htmltext = "subelder_casca_q0174_02.html";
				}
				else if (qs.isCond(8))
				{
					htmltext = "subelder_casca_q0174_03.html";
				}
				else if (qs.isStarted())
				{
					htmltext = "subelder_casca_q0174_01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
