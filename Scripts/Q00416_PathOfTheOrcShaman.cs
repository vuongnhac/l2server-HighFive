#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00416_PathOfTheOrcShaman : Quest
{
	
	private const int UMOS = 30502;
	private const int TATARU_ZU_HESTUI = 30585;
	private const int HESTUI_TOTEM_SPIRIT = 30592;
	private const int DUDA_MARA_TOTEM_SPIRIT = 30593;
	private const int MOIRA = 31979;
	private const int TOTEM_SPIRIT_OF_GANDI = 32057;
	private const int DEAD_LEOPARDS_CARCASS = 32090;
	
	
	private const int FIRE_CHARM = 1616;
	private const int KASHA_BEAR_PELT = 1617;
	private const int KASHA_BLADE_SPIDER_HUSK = 1618;
	private const int FIRST_FIERY_EGG = 1619;
	private const int HESTUI_MASK = 1620;
	private const int SECOND_FIERY_EGG = 1621;
	private const int TOTEM_SPIRIT_CLAW = 1622;
	private const int TATARUS_LETTER = 1623;
	private const int FLAME_CHARM = 1624;
	private const int GRIZZLY_BLOOD = 1625;
	private const int BLOOD_CAULDRON = 1626;
	private const int SPIRIT_NET = 1627;
	private const int BOUND_DURKA_SPIRIT = 1628;
	private const int DURKA_PARASITE = 1629;
	private const int TOTEM_SPIRIT_BLOOD = 1630;
	private const int MASK_OF_MEDIUM = 1631;
	
	
	private const int DURKA_SPIRIT = 27056;
	private const int BLACK_LEOPARD = 27319;
	
	
	private const int MIN_LEVEL = 18;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MOBS = new();
	static Q00416_PathOfTheOrcShaman()
 {
		MOBS.Add(20415, new ItemChanceHolder(FIRST_FIERY_EGG, 1, 1)); 
		MOBS.Add(20478, new ItemChanceHolder(KASHA_BLADE_SPIDER_HUSK, 1, 1)); 
		MOBS.Add(20479, new ItemChanceHolder(KASHA_BEAR_PELT, 1, 1)); 
		MOBS.Add(20335, new ItemChanceHolder(GRIZZLY_BLOOD, 1, 6)); 
		MOBS.Add(20038, new ItemChanceHolder(DURKA_PARASITE, 1, 9)); 
		MOBS.Add(20043, new ItemChanceHolder(DURKA_PARASITE, 1, 9)); 
		MOBS.Add(27056, new ItemChanceHolder(DURKA_PARASITE, 1, 9)); 
	}
	
	public Q00416_PathOfTheOrcShaman()
	{
		Id=416;
		addStartNpc(TATARU_ZU_HESTUI);
		addTalkId(TATARU_ZU_HESTUI, UMOS, MOIRA, DEAD_LEOPARDS_CARCASS, DUDA_MARA_TOTEM_SPIRIT, HESTUI_TOTEM_SPIRIT, TOTEM_SPIRIT_OF_GANDI);
		addKillId(MOBS.Keys.ToArray());
		addKillId(BLACK_LEOPARD);
		addAttackId(MOBS.Keys.ToArray());
		registerQuestItems(FIRE_CHARM, KASHA_BEAR_PELT, KASHA_BLADE_SPIDER_HUSK, FIRST_FIERY_EGG, HESTUI_MASK, SECOND_FIERY_EGG, TOTEM_SPIRIT_CLAW, TATARUS_LETTER, FLAME_CHARM, GRIZZLY_BLOOD, BLOOD_CAULDRON, SPIRIT_NET, BOUND_DURKA_SPIRIT, DURKA_PARASITE, TOTEM_SPIRIT_BLOOD);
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
			case "START":
			{
				if (player.getPlayerClass() != PlayerClass.ORC_MAGE)
				{
					if (player.getPlayerClass() == PlayerClass.ORC_SHAMAN)
					{
						htmltext = "tataru_zu_hestui_q0416_02a.htm";
					}
					else
					{
						htmltext = "tataru_zu_hestui_q0416_02.htm";
					}
				}
				else if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "tataru_zu_hestui_q0416_03.htm";
				}
				else if (hasQuestItems(player, MASK_OF_MEDIUM))
				{
					htmltext = "tataru_zu_hestui_q0416_04.htm";
				}
				else
				{
					htmltext = "tataru_zu_hestui_q0416_05.htm";
				}
				break;
			}
			case "tataru_zu_hestui_q0416_06.htm":
			{
				qs.startQuest();
				qs.setMemoState(1);
				giveItems(player, FIRE_CHARM, 1);
				htmltext = evt;
				break;
			}
			case "tataru_zu_hestui_q0416_11a.html":
			{
				if (hasQuestItems(player, TOTEM_SPIRIT_CLAW))
				{
					htmltext = evt;
				}
				break;
			}
			case "tataru_zu_hestui_q0416_11b.html":
			{
				if (hasQuestItems(player, TOTEM_SPIRIT_CLAW))
				{
					takeItems(player, TOTEM_SPIRIT_CLAW, -1);
					giveItems(player, TATARUS_LETTER, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "tataru_zu_hestui_q0416_11c.html":
			{
				if (hasQuestItems(player, TOTEM_SPIRIT_CLAW))
				{
					takeItems(player, TOTEM_SPIRIT_CLAW, -1);
					qs.setCond(12, true);
					qs.setMemoState(100);
					htmltext = evt;
				}
				break;
			}
			case "seer_umos_q0416_07.html":
			{
				if (hasQuestItems(player, TOTEM_SPIRIT_BLOOD))
				{
					takeItems(player, TOTEM_SPIRIT_BLOOD, -1);
					giveItems(player, MASK_OF_MEDIUM, 1);
					int level = player.getLevel();
					if (level >= 20)
					{
						addExpAndSp(player, 320534, 22992);
					}
					else if (level >= 19)
					{
						addExpAndSp(player, 456128, 29690);
					}
					else
					{
						addExpAndSp(player, 591724, 36388);
					}
					
					giveAdena(player, 163800, true);
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = evt;
				}
				break;
			}
			case "dead_leopard_q0416_03.html":
			{
				if (qs.isMemoState(106))
				{
					htmltext = evt;
				}
				break;
			}
			case "dead_leopard_q0416_04.html":
			{
				if (qs.isMemoState(106))
				{
					qs.setMemoState(107);
					qs.setCond(18, true);
					htmltext = evt;
				}
				break;
			}
			case "dudamara_totem_spirit_q0416_02.html":
			{
				if (hasQuestItems(player, BLOOD_CAULDRON))
				{
					htmltext = evt;
				}
				break;
			}
			case "dudamara_totem_spirit_q0416_03.html":
			{
				if (hasQuestItems(player, BLOOD_CAULDRON))
				{
					takeItems(player, BLOOD_CAULDRON, -1);
					giveItems(player, SPIRIT_NET, 1);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "hestui_totem_spirit_q0416_02.html":
			{
				if (hasQuestItems(player, HESTUI_MASK, SECOND_FIERY_EGG))
				{
					htmltext = evt;
				}
				break;
			}
			case "hestui_totem_spirit_q0416_03.html":
			{
				if (hasQuestItems(player, HESTUI_MASK, SECOND_FIERY_EGG))
				{
					takeItems(player, -1, HESTUI_MASK, SECOND_FIERY_EGG);
					giveItems(player, TOTEM_SPIRIT_CLAW, 1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "totem_spirit_gandi_q0416_02.html":
			{
				if (qs.isMemoState(101))
				{
					qs.setMemoState(102);
					qs.setCond(14, true);
					htmltext = evt;
				}
				break;
			}
			case "totem_spirit_gandi_q0416_05.html":
			{
				if (qs.isMemoState(109))
				{
					qs.setMemoState(110);
					qs.setCond(21, true);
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
		if (qs.isCreated())
		{
			if (npc.getId() == TATARU_ZU_HESTUI)
			{
				htmltext = "tataru_zu_hestui_q0416_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case TATARU_ZU_HESTUI:
				{
					if (qs.isMemoState(1))
					{
						if (hasQuestItems(player, FIRE_CHARM))
						{
							if (getQuestItemsCount(player, KASHA_BEAR_PELT, KASHA_BLADE_SPIDER_HUSK, FIRST_FIERY_EGG) < 3)
							{
								htmltext = "tataru_zu_hestui_q0416_07.html";
							}
							else
							{
								takeItems(player, -1, FIRE_CHARM, KASHA_BEAR_PELT, KASHA_BLADE_SPIDER_HUSK, FIRST_FIERY_EGG);
								giveItems(player, HESTUI_MASK, 1);
								giveItems(player, SECOND_FIERY_EGG, 1);
								qs.setCond(3, true);
								htmltext = "tataru_zu_hestui_q0416_08.html";
							}
						}
						else if (hasQuestItems(player, HESTUI_MASK, SECOND_FIERY_EGG))
						{
							htmltext = "tataru_zu_hestui_q0416_09.html";
						}
						else if (hasQuestItems(player, TOTEM_SPIRIT_CLAW))
						{
							htmltext = "tataru_zu_hestui_q0416_10.html";
						}
						else if (hasQuestItems(player, TATARUS_LETTER))
						{
							htmltext = "tataru_zu_hestui_q0416_12.html";
						}
						else if (hasAtLeastOneQuestItem(player, GRIZZLY_BLOOD, FLAME_CHARM, BLOOD_CAULDRON, SPIRIT_NET, BOUND_DURKA_SPIRIT, TOTEM_SPIRIT_BLOOD))
						{
							htmltext = "tataru_zu_hestui_q0416_13.html";
						}
					}
					else if (qs.isMemoState(100))
					{
						htmltext = "tataru_zu_hestui_q0416_11c.html";
					}
					break;
				}
				case UMOS:
				{
					if (qs.isMemoState(1))
					{
						if (hasQuestItems(player, TATARUS_LETTER))
						{
							giveItems(player, FLAME_CHARM, 1);
							takeItems(player, TATARUS_LETTER, -1);
							qs.setCond(6, true);
							htmltext = "seer_umos_q0416_01.html";
						}
						else if (hasQuestItems(player, FLAME_CHARM))
						{
							if (getQuestItemsCount(player, GRIZZLY_BLOOD) < 3)
							{
								htmltext = "seer_umos_q0416_02.html";
							}
							else
							{
								takeItems(player, -1, FLAME_CHARM, GRIZZLY_BLOOD);
								giveItems(player, BLOOD_CAULDRON, 1);
								qs.setCond(8, true);
								htmltext = "seer_umos_q0416_03.html";
							}
						}
						else if (hasQuestItems(player, BLOOD_CAULDRON))
						{
							htmltext = "seer_umos_q0416_04.html";
						}
						else if (hasAtLeastOneQuestItem(player, BOUND_DURKA_SPIRIT, SPIRIT_NET))
						{
							htmltext = "seer_umos_q0416_05.html";
						}
						else if (hasQuestItems(player, TOTEM_SPIRIT_BLOOD))
						{
							htmltext = "seer_umos_q0416_06.html";
						}
					}
					break;
				}
				case MOIRA:
				{
					int memoState = qs.getMemoState();
					if (memoState == 100)
					{
						qs.setMemoState(101);
						qs.setCond(13, true);
						htmltext = "seer_moirase_q0416_01.html";
					}
					else if ((memoState >= 101) && (memoState < 108))
					{
						htmltext = "seer_moirase_q0416_02.html";
					}
					else if (memoState == 110)
					{
						giveItems(player, MASK_OF_MEDIUM, 1);
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 160267, 11496);
						}
						else if (level >= 19)
						{
							addExpAndSp(player, 228064, 14845);
						}
						else
						{
							addExpAndSp(player, 295862, 18194);
						}
						
						giveAdena(player, 81900, true);
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "seer_moirase_q0416_03.html";
					}
					break;
				}
				case DEAD_LEOPARDS_CARCASS:
				{
					switch (qs.getMemoState())
					{
						case 102:
						case 103:
						{
							htmltext = "dead_leopard_q0416_01a.html";
							break;
						}
						case 104:
						{
							qs.setMemoState(105);
							qs.setCond(16, true);
							htmltext = "dead_leopard_q0416_01.html";
							break;
						}
						case 105:
						{
							htmltext = "dead_leopard_q0416_01a.html";
							break;
						}
						case 106:
						{
							htmltext = "dead_leopard_q0416_02.html";
							break;
						}
						case 107:
						{
							htmltext = "dead_leopard_q0416_05.html";
							break;
						}
						case 108:
						{
							qs.setMemoState(109);
							qs.setCond(20, true);
							htmltext = "dead_leopard_q0416_06.html";
							break;
						}
					}
					break;
				}
				case DUDA_MARA_TOTEM_SPIRIT:
				{
					if (qs.isMemoState(1))
					{
						if (hasQuestItems(player, BLOOD_CAULDRON))
						{
							htmltext = "dudamara_totem_spirit_q0416_01.html";
						}
						else if (hasQuestItems(player, SPIRIT_NET) && !hasQuestItems(player, BOUND_DURKA_SPIRIT))
						{
							htmltext = "dudamara_totem_spirit_q0416_04.html";
						}
						else if (!hasQuestItems(player, SPIRIT_NET) && hasQuestItems(player, BOUND_DURKA_SPIRIT))
						{
							takeItems(player, BOUND_DURKA_SPIRIT, -1);
							giveItems(player, TOTEM_SPIRIT_BLOOD, 1);
							qs.setCond(11, true);
							htmltext = "dudamara_totem_spirit_q0416_05.html";
						}
						else if (hasQuestItems(player, TOTEM_SPIRIT_BLOOD))
						{
							htmltext = "dudamara_totem_spirit_q0416_06.html";
						}
					}
					break;
				}
				case HESTUI_TOTEM_SPIRIT:
				{
					if (qs.isMemoState(1))
					{
						if (hasQuestItems(player, HESTUI_MASK, SECOND_FIERY_EGG))
						{
							htmltext = "hestui_totem_spirit_q0416_01.html";
						}
						else if (hasQuestItems(player, TOTEM_SPIRIT_CLAW))
						{
							htmltext = "hestui_totem_spirit_q0416_04.html";
						}
						else if (hasAtLeastOneQuestItem(player, GRIZZLY_BLOOD, FLAME_CHARM, BLOOD_CAULDRON, SPIRIT_NET, BOUND_DURKA_SPIRIT, TOTEM_SPIRIT_BLOOD, TATARUS_LETTER))
						{
							htmltext = "hestui_totem_spirit_q0416_05.html";
						}
					}
					break;
				}
				case TOTEM_SPIRIT_OF_GANDI:
				{
					switch (qs.getMemoState())
					{
						case 101:
						{
							htmltext = "totem_spirit_gandi_q0416_01.html";
							break;
						}
						case 102:
						{
							htmltext = "totem_spirit_gandi_q0416_03.html";
							break;
						}
						case 109:
						{
							htmltext = "totem_spirit_gandi_q0416_04.html";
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
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		if (npc.getId() == BLACK_LEOPARD)
		{
			QuestState partyState = getRandomPartyMemberState(player, -1, 3, npc);
			if (partyState == null)
			{
				return;
			}
			
			switch (partyState.getMemoState())
			{
				case 102:
				{
					partyState.setMemoState(103);
					break;
				}
				case 103:
				{
					partyState.setMemoState(104);
					partyState.setCond(15, true);
					if (getRandom(100) < 66)
					{
						npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.MY_DEAR_FRIEND_OF_S1_WHO_HAS_GONE_ON_AHEAD_OF_ME).addStringParameter(partyState.getPlayer().getName()));
					}
					break;
				}
				case 105:
				{
					partyState.setMemoState(106);
					partyState.setCond(17, true);
					if (getRandom(100) < 66)
					{
						npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.LISTEN_TO_TEJAKAR_GANDI_YOUNG_OROKA_THE_SPIRIT_OF_THE_SLAIN_LEOPARD_IS_CALLING_YOU_S1).addStringParameter(partyState.getPlayer().getName()));
					}
					break;
				}
				case 107:
				{
					partyState.setMemoState(108);
					partyState.setCond(19, true);
					break;
				}
			}
			return;
		}
		
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !npc.isScriptValue(1) || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		int npcId = npc.getId();
		ItemChanceHolder item = MOBS[npcId];
		if (item.getCount() != qs.getCond())
		{
			return;
		}
		
		if (qs.isCond(1) && hasQuestItems(player, FIRE_CHARM))
		{
			if (giveItemRandomly(player, npc, item.getId(), 1, 1, item.getChance(), true) 
				&& hasQuestItems(player, FIRST_FIERY_EGG, KASHA_BLADE_SPIDER_HUSK, KASHA_BEAR_PELT))
			{
				qs.setCond(2, true);
			}
		}
		else if (qs.isCond(6) && hasQuestItems(player, FLAME_CHARM))
		{
			if (giveItemRandomly(player, npc, item.getId(), 1, 3, item.getChance(), true))
			{
				qs.setCond(7);
			}
		}
		else if (qs.isCond(9) && hasQuestItems(player, SPIRIT_NET) 
			&& !hasQuestItems(player, BOUND_DURKA_SPIRIT) 
			&& (getQuestItemsCount(player, DURKA_PARASITE) <= 8))
		{
			if ((npcId == 20038) || (npcId == 20043))
			{
				int random = getRandom(10);
				long itemCount = getQuestItemsCount(player, DURKA_PARASITE);
				if (((itemCount == 5) && (random < 1)) 
					|| ((itemCount == 6) && (random < 2)) 
					|| ((itemCount == 7) && (random < 2)) 
					|| (itemCount >= 8))
				{
					takeItems(player, DURKA_PARASITE, -1);
					addSpawn(DURKA_SPIRIT, npc.getX(), npc.getY(), npc.getZ(), 0, true, 0, false);
					player.Sounds.Add("ITEMSOUND_QUEST_BEFORE_BATTLE");
				}
				else
				{
					giveItems(player, DURKA_PARASITE, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
			}
			else
			{
				giveItems(player, BOUND_DURKA_SPIRIT, 1);
				takeItems(player, -1, DURKA_PARASITE, SPIRIT_NET);
				qs.setCond(10, true);
			}
		}
	}
}
