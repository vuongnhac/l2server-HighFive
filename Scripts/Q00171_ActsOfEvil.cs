#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00171_ActsOfEvil : Quest
{
	
	private const int TRADER_ARODIN = 30207;
	private const int GUARD_ALVAH = 30381;
	private const int TYRA = 30420;
	private const int NETI = 30425;
	private const int TRADER_ROLENTO = 30437;
	private const int TUREK_CHIEF_BURAI = 30617;
	
	
	private const int BLADE_MOLD = 4239;
	private const int TYRAS_BILL = 4240;
	private const int RANGERS_REPORT1 = 4241;
	private const int RANGERS_REPORT2 = 4242;
	private const int RANGERS_REPORT3 = 4243;
	private const int RANGERS_REPORT4 = 4244;
	private const int WEAPONS_TRADE_CONTRACT = 4245;
	private const int ATTACK_DIRECTIVES = 4246;
	private const int CERTIFICATE_OF_THE_SILVER_GUILD = 4247;
	private const int ROLENTOS_CARGOBOX = 4248;
	private const int OL_MAHUM_CAPTAINS_HEAD = 4249;
	
	
	private const int TUMRAN_BUGBEAR = 20062;
	private const int TUMRAN_BUGBEAR_WARRIOR = 20064;
	private const int OL_MAHUM_CAPTAIN = 20066;
	private const int OL_MAHUM_GENERAL = 20438;
	private const int TUREK_ORC_ARCHER = 20496;
	private const int TUREK_ORC_SKIRMISHER = 20497;
	private const int TUREK_ORC_SUPPLIER = 20498;
	private const int TUREK_ORC_FOOTMAN = 20499;
	
	
	private const int OL_MAHUM_SUPPORT_TROOP = 27190;
	
	
	private const int MIN_LEVEL = 27;
	
	public Q00171_ActsOfEvil()
	{
		Id=171;
		addStartNpc(GUARD_ALVAH);
		addTalkId(GUARD_ALVAH, TRADER_ARODIN, TYRA, NETI, TRADER_ROLENTO, TUREK_CHIEF_BURAI);
		addKillId(TUMRAN_BUGBEAR, TUMRAN_BUGBEAR_WARRIOR, OL_MAHUM_CAPTAIN, OL_MAHUM_GENERAL, TUREK_ORC_ARCHER, TUREK_ORC_SKIRMISHER, TUREK_ORC_SUPPLIER, TUREK_ORC_FOOTMAN, OL_MAHUM_SUPPORT_TROOP);
		addSpawnId(OL_MAHUM_SUPPORT_TROOP);
		registerQuestItems(BLADE_MOLD, TYRAS_BILL, RANGERS_REPORT1, RANGERS_REPORT2, RANGERS_REPORT3, RANGERS_REPORT4, WEAPONS_TRADE_CONTRACT, ATTACK_DIRECTIVES, CERTIFICATE_OF_THE_SILVER_GUILD, ROLENTOS_CARGOBOX, OL_MAHUM_CAPTAINS_HEAD);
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
			case "guard_alvah_q0171_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "guard_alvah_q0171_07.html":
			{
				if (!qs.isMemoState(4))
				{
					break;
				}
				
				qs.setMemoState(5);
				qs.setCond(5, true);
				htmltext = evt;
				break;
			}
			case "guard_alvah_q0171_12.html":
			{
				if (!qs.isMemoState(6) || !hasQuestItems(player, WEAPONS_TRADE_CONTRACT, ATTACK_DIRECTIVES))
				{
					break;
				}
				
				qs.setMemoState(7);
				qs.setCond(7, true);
				htmltext = evt;
				break;
			}
			case "trader_rolento_q0171_04.html":
			{
				if (!qs.isMemoState(8) || !hasQuestItems(player, WEAPONS_TRADE_CONTRACT))
				{
					break;
				}
				
				takeItems(player, WEAPONS_TRADE_CONTRACT, -1);
				giveItems(player, CERTIFICATE_OF_THE_SILVER_GUILD, 1);
				giveItems(player, ROLENTOS_CARGOBOX, 1);
				qs.setMemoState(9);
				qs.setCond(9, true);
				htmltext = evt;
				break;
			}
			case "trader_arodin_q0171_01a.html":
			case "trader_rolento_q0171_02.html":
			case "trader_rolento_q0171_03.html":
			case "turek_chief_burai_q0171_03.html":
			case "turek_chief_burai_q0171_04.html":
			{
				htmltext = evt;
				break;
			}
			case "turek_chief_burai_q0171_05.html":
			{
				if (!qs.isMemoState(9) || !hasQuestItems(player, ATTACK_DIRECTIVES, CERTIFICATE_OF_THE_SILVER_GUILD, ROLENTOS_CARGOBOX))
				{
					break;
				}
				
				takeItems(player, ATTACK_DIRECTIVES, -1);
				takeItems(player, CERTIFICATE_OF_THE_SILVER_GUILD, -1);
				takeItems(player, ROLENTOS_CARGOBOX, -1);
				qs.setMemoState(10);
				qs.setCond(10, true);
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
			if (npc != null)
			{
				npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.YOU_SHOULD_CONSIDER_GOING_BACK));
				npc.deleteMe();
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == GUARD_ALVAH)
			{
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "guard_alvah_q0171_01.htm";
				}
				else
				{
					htmltext = "guard_alvah_q0171_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case GUARD_ALVAH:
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "guard_alvah_q0171_04.html";
							break;
						}
						case 2:
						case 3:
						{
							htmltext = "guard_alvah_q0171_05.html";
							break;
						}
						case 4:
						{
							htmltext = "guard_alvah_q0171_06.html";
							break;
						}
						case 5:
						{
							if (hasQuestItems(player, RANGERS_REPORT1, RANGERS_REPORT2, RANGERS_REPORT3, RANGERS_REPORT4))
							{
								takeItems(player, RANGERS_REPORT1, -1);
								takeItems(player, RANGERS_REPORT2, -1);
								takeItems(player, RANGERS_REPORT3, -1);
								takeItems(player, RANGERS_REPORT4, -1);
								qs.setMemoState(6);
								qs.setCond(6, true);
								htmltext = "guard_alvah_q0171_09.html";
							}
							else
							{
								htmltext = "guard_alvah_q0171_08.html";
							}
							break;
						}
						case 6:
						{
							if (hasQuestItems(player, WEAPONS_TRADE_CONTRACT, ATTACK_DIRECTIVES))
							{
								htmltext = "guard_alvah_q0171_11.html";
							}
							else
							{
								htmltext = "guard_alvah_q0171_10.html";
							}
							break;
						}
						case 7:
						{
							htmltext = "guard_alvah_q0171_13.html";
							break;
						}
						case 8:
						{
							htmltext = "guard_alvah_q0171_14.html";
							break;
						}
						case 9:
						{
							htmltext = "guard_alvah_q0171_15.html";
							break;
						}
						case 10:
						{
							htmltext = "guard_alvah_q0171_16.html";
							break;
						}
						case 11:
						{
							giveAdena(player, 95000, true);
							addExpAndSp(player, 159820, 9182);
							htmltext = "guard_alvah_q0171_17.html";
							qs.exitQuest(false, true);
							break;
						}
					}
					break;
				}
				case TRADER_ARODIN:
				{
					if (memoState == 1)
					{
						qs.setMemoState(2);
						qs.setCond(2, true);
						htmltext = "trader_arodin_q0171_01.html";
					}
					else if (memoState == 2)
					{
						if (getQuestItemsCount(player, BLADE_MOLD) < 20)
						{
							htmltext = "trader_arodin_q0171_02.html";
						}
						else
						{
							htmltext = "trader_arodin_q0171_03.html";
						}
					}
					else if (memoState == 3)
					{
						takeItems(player, TYRAS_BILL, -1);
						qs.setMemoState(4);
						qs.setCond(4, true);
						htmltext = "trader_arodin_q0171_04.html";
					}
					else if (memoState >= 4)
					{
						htmltext = "trader_arodin_q0171_05.html";
					}
					break;
				}
				case TYRA:
				{
					if (memoState == 2)
					{
						if (getQuestItemsCount(player, BLADE_MOLD) < 20)
						{
							htmltext = "tweety_q0171_01.html";
						}
						else
						{
							takeItems(player, BLADE_MOLD, -1);
							giveItems(player, TYRAS_BILL, 1);
							qs.setMemoState(3);
							qs.setCond(3, true);
							htmltext = "tweety_q0171_02.html";
						}
					}
					else if (memoState == 3)
					{
						htmltext = "tweety_q0171_03.html";
					}
					else if (memoState >= 4)
					{
						htmltext = "tweety_q0171_04.html";
					}
					break;
				}
				case NETI:
				{
					if (memoState == 7)
					{
						qs.setMemoState(8);
						qs.setCond(8, true);
						htmltext = "neti_q0171_01.html";
					}
					else if (memoState == 8)
					{
						htmltext = "neti_q0171_02.html";
					}
					else if (memoState >= 9)
					{
						htmltext = "neti_q0171_03.html";
					}
					break;
				}
				case TRADER_ROLENTO:
				{
					if (memoState == 8)
					{
						htmltext = "trader_rolento_q0171_02.html";
					}
					else if (memoState == 9)
					{
						htmltext = "trader_rolento_q0171_05.html";
					}
					else if (memoState >= 10)
					{
						htmltext = "trader_rolento_q0171_06.html";
					}
					break;
				}
				case TUREK_CHIEF_BURAI:
				{
					if (memoState < 9)
					{
						htmltext = "turek_chief_burai_q0171_01.html";
					}
					else if (memoState == 9)
					{
						htmltext = "turek_chief_burai_q0171_02.html";
					}
					else if (memoState == 10)
					{
						if (getQuestItemsCount(player, OL_MAHUM_CAPTAINS_HEAD) < 30)
						{
							htmltext = "turek_chief_burai_q0171_06.html";
						}
						else
						{
							giveAdena(player, 8000, true);
							takeItems(player, OL_MAHUM_CAPTAINS_HEAD, -1);
							qs.setMemoState(11);
							qs.setCond(11, true);
							htmltext = "turek_chief_burai_q0171_07.html";
						}
					}
					else if (memoState == 11)
					{
						htmltext = "turek_chief_burai_q0171_08.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == GUARD_ALVAH)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("DESPAWN", 200000, npc);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		switch (npc.getId())
		{
			case TUMRAN_BUGBEAR:
			case TUMRAN_BUGBEAR_WARRIOR:
			{
				if (qs.isMemoState(5))
				{
					if (!hasQuestItems(killer, RANGERS_REPORT1))
					{
						giveItems(killer, RANGERS_REPORT1, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
					else if (hasQuestItems(killer, RANGERS_REPORT1) && !hasQuestItems(killer, RANGERS_REPORT2))
					{
						if (getRandom(100) <= 19)
						{
							giveItems(killer, RANGERS_REPORT2, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					else if (hasQuestItems(killer, RANGERS_REPORT1, RANGERS_REPORT2) && !hasQuestItems(killer, RANGERS_REPORT3))
					{
						if (getRandom(100) <= 19)
						{
							giveItems(killer, RANGERS_REPORT3, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					else if (hasQuestItems(killer, RANGERS_REPORT1, RANGERS_REPORT2, RANGERS_REPORT3) && !hasQuestItems(killer, RANGERS_REPORT4))
					{
						if (getRandom(100) <= 19)
						{
							giveItems(killer, RANGERS_REPORT4, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
				}
				break;
			}
			case OL_MAHUM_CAPTAIN:
			{
				if (qs.isMemoState(10) && (getQuestItemsCount(killer, OL_MAHUM_CAPTAINS_HEAD) < 30) && (getRandom(100) <= 49))
				{
					giveItems(killer, OL_MAHUM_CAPTAINS_HEAD, 1);
					if (getQuestItemsCount(killer, OL_MAHUM_CAPTAINS_HEAD) >= 30)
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
			case OL_MAHUM_GENERAL:
			{
				if (qs.isMemoState(6) && (getRandom(100) <= 9))
				{
					if (!hasQuestItems(killer, WEAPONS_TRADE_CONTRACT))
					{
						giveItems(killer, WEAPONS_TRADE_CONTRACT, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
					
					if (!hasQuestItems(killer, ATTACK_DIRECTIVES))
					{
						giveItems(killer, ATTACK_DIRECTIVES, 1);
						killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
				break;
			}
			case TUREK_ORC_ARCHER:
			{
				if (qs.isMemoState(2) && (getQuestItemsCount(killer, BLADE_MOLD) < 20))
				{
					if (getRandom(100) < 53)
					{
						giveItems(killer, BLADE_MOLD, 1);
						if (getQuestItemsCount(killer, BLADE_MOLD) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					
					long molds = getQuestItemsCount(killer, BLADE_MOLD);
					if (molds == 5)
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
					
					if ((molds >= 10) && (getRandom(100) <= 24))
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
				}
				break;
			}
			case TUREK_ORC_SKIRMISHER:
			{
				if (qs.isMemoState(2) && (getQuestItemsCount(killer, BLADE_MOLD) < 20))
				{
					if (getRandom(100) < 55)
					{
						giveItems(killer, BLADE_MOLD, 1);
						if (getQuestItemsCount(killer, BLADE_MOLD) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					
					long molds = getQuestItemsCount(killer, BLADE_MOLD);
					if (molds == 5)
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
					
					if ((molds >= 10) && (getRandom(100) <= 24))
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
				}
				break;
			}
			case TUREK_ORC_SUPPLIER:
			{
				if (qs.isMemoState(2) && (getQuestItemsCount(killer, BLADE_MOLD) < 20))
				{
					if (getRandom(100) < 51)
					{
						giveItems(killer, BLADE_MOLD, 1);
						if (getQuestItemsCount(killer, BLADE_MOLD) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					
					long molds = getQuestItemsCount(killer, BLADE_MOLD);
					if (molds == 5)
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
					
					if ((molds >= 10) && (getRandom(100) <= 24))
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
				}
				break;
			}
			case TUREK_ORC_FOOTMAN:
			{
				if (qs.isMemoState(2) && (getQuestItemsCount(killer, BLADE_MOLD) < 20))
				{
					if (getRandom(2) < 1)
					{
						giveItems(killer, BLADE_MOLD, 1);
						if (getQuestItemsCount(killer, BLADE_MOLD) >= 20)
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					
					long molds = getQuestItemsCount(killer, BLADE_MOLD);
					if (molds == 5)
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
					
					if ((molds >= 10) && (getRandom(100) <= 24))
					{
						addAttackDesire(addSpawn(OL_MAHUM_SUPPORT_TROOP, npc, true, 0, false), killer);
					}
				}
				break;
			}
		}
	}
}
