#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00340_SubjugationOfLizardmen : Quest
{
	
	private const int HIGH_PRIESTESS_LEVIAN = 30037;
	private const int PRIEST_ADONIUS = 30375;
	private const int GUARD_WEISZ = 30385;
	private const int CHEST_OF_BIFRONS = 30989;
	
	
	private const int TRADE_CARGO = 4255;
	private const int AGNESS_HOLY_SYMBOL = 4256;
	private const int AGNESS_ROSARY = 4257;
	private const int SINISTER_TOTEM = 4258;
	
	
	private const int FELIM_LIZARDMAN = 20008;
	private const int FELIM_LIZARDMAN_SCOUT = 20010;
	private const int FELIM_LIZARDMAN_WARRIOR = 20014;
	private const int LANGK_LIZARDMAN_WARRIOR = 20024;
	private const int LANGK_LIZARDMAN_SCOUT = 20027;
	private const int LANGK_LIZARDMAN = 20030;
	
	
	private const int SERPENT_DEMON_BIFRONS = 25146;
	
	
	private const int MIN_LEVEL = 17;
	
	public Q00340_SubjugationOfLizardmen()
	{
		Id=340;
		addStartNpc(GUARD_WEISZ);
		addTalkId(GUARD_WEISZ, HIGH_PRIESTESS_LEVIAN, PRIEST_ADONIUS, CHEST_OF_BIFRONS);
		addKillId(FELIM_LIZARDMAN, FELIM_LIZARDMAN_SCOUT, FELIM_LIZARDMAN_WARRIOR, LANGK_LIZARDMAN_WARRIOR, LANGK_LIZARDMAN_SCOUT, LANGK_LIZARDMAN, SERPENT_DEMON_BIFRONS);
		registerQuestItems(TRADE_CARGO, AGNESS_HOLY_SYMBOL, AGNESS_ROSARY, SINISTER_TOTEM);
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
			case "guard_weisz_q0340_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "guard_weisz_q0340_04.html":
			case "guard_weisz_q0340_08.html":
			{
				htmltext = evt;
				break;
			}
			case "guard_weisz_q0340_07.html":
			{
				takeItems(player, TRADE_CARGO, -1);
				qs.setMemoState(2);
				qs.setCond(2, true);
				htmltext = evt;
				break;
			}
			case "guard_weisz_q0340_09.html":
			{
				if (getQuestItemsCount(player, TRADE_CARGO) >= 30)
				{
					giveAdena(player, 4090, true);
					takeItems(player, TRADE_CARGO, -1);
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "guard_weisz_q0340_10.html":
			{
				if (getQuestItemsCount(player, TRADE_CARGO) >= 30)
				{
					giveAdena(player, 4090, true);
					takeItems(player, TRADE_CARGO, -1);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "levian_q0340_02.html":
			{
				qs.setMemoState(5);
				qs.setCond(5, true);
				htmltext = evt;
				break;
			}
			case "priest_adonius_q0340_02.html":
			{
				qs.setMemoState(3);
				qs.setCond(3, true);
				htmltext = evt;
				break;
			}
			case "chest_of_bifrons_q0340_02.html":
			{
				if (qs.isMemoState(5))
				{
					qs.setMemoState(6);
					qs.setCond(6, true);
					giveItems(player, SINISTER_TOTEM, 1);
					htmltext = evt;
				}
				else
				{
					htmltext = "chest_of_bifrons_q0340_03.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == GUARD_WEISZ)
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "guard_weisz_q0340_02.htm" : "guard_weisz_q0340_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case GUARD_WEISZ:
				{
					if (memoState == 1)
					{
						if (getQuestItemsCount(player, TRADE_CARGO) < 30)
						{
							htmltext = "guard_weisz_q0340_05.html";
						}
						else
						{
							htmltext = "guard_weisz_q0340_06.html";
						}
					}
					else if (memoState == 2)
					{
						htmltext = "guard_weisz_q0340_11.html";
					}
					else if ((memoState >= 3) && (memoState < 7))
					{
						htmltext = "guard_weisz_q0340_12.html";
					}
					else if (memoState == 7)
					{
						giveAdena(player, 14700, true);
						qs.exitQuest(false, true);
						htmltext = "guard_weisz_q0340_13.html";
					}
					break;
				}
				case HIGH_PRIESTESS_LEVIAN:
				{
					if (memoState == 4)
					{
						htmltext = "levian_q0340_01.html";
					}
					else if (memoState == 5)
					{
						htmltext = "levian_q0340_03.html";
					}
					else if (memoState == 6)
					{
						takeItems(player, SINISTER_TOTEM, -1);
						qs.setMemoState(7);
						qs.setCond(7, true);
						htmltext = "levian_q0340_04.html";
					}
					else if (memoState == 7)
					{
						htmltext = "levian_q0340_05.html";
					}
					break;
				}
				case PRIEST_ADONIUS:
				{
					if (memoState == 2)
					{
						htmltext = "priest_adonius_q0340_01.html";
					}
					else if (memoState == 3)
					{
						if (hasQuestItems(player, AGNESS_HOLY_SYMBOL, AGNESS_ROSARY))
						{
							takeItems(player, AGNESS_HOLY_SYMBOL, -1);
							takeItems(player, AGNESS_ROSARY, -1);
							qs.setMemoState(4);
							qs.setCond(4, true);
							htmltext = "priest_adonius_q0340_04.html";
						}
						else
						{
							htmltext = "priest_adonius_q0340_03.html";
						}
					}
					else if (memoState == 4)
					{
						htmltext = "priest_adonius_q0340_05.html";
					}
					else if (memoState >= 5)
					{
						htmltext = "priest_adonius_q0340_06.html";
					}
					break;
				}
				case CHEST_OF_BIFRONS:
				{
					if (memoState == 5)
					{
						htmltext = "chest_of_bifrons_q0340_01.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == GUARD_WEISZ)
			{
				htmltext = getAlreadyCompletedMsg(player);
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
				case FELIM_LIZARDMAN:
				case FELIM_LIZARDMAN_SCOUT:
				{
					if (qs.isMemoState(1))
					{
						giveItemRandomly(killer, npc, TRADE_CARGO, 1, 30, 0.63, true);
					}
					break;
				}
				case FELIM_LIZARDMAN_WARRIOR:
				{
					if (qs.isMemoState(1))
					{
						giveItemRandomly(killer, npc, TRADE_CARGO, 1, 30, 0.68, true);
					}
					break;
				}
				case LANGK_LIZARDMAN_WARRIOR:
				{
					if (qs.isMemoState(3))
					{
						if (!hasQuestItems(killer, AGNESS_HOLY_SYMBOL) && (getRandom(100) <= 19))
						{
							giveItems(killer, AGNESS_HOLY_SYMBOL, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
						else if (hasQuestItems(killer, AGNESS_HOLY_SYMBOL) && !hasQuestItems(killer, AGNESS_ROSARY) && (getRandom(100) <= 19))
						{
							giveItems(killer, AGNESS_ROSARY, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case LANGK_LIZARDMAN_SCOUT:
				case LANGK_LIZARDMAN:
				{
					if (qs.isMemoState(3))
					{
						if (!hasQuestItems(killer, AGNESS_HOLY_SYMBOL) && (getRandom(100) <= 18))
						{
							giveItems(killer, AGNESS_HOLY_SYMBOL, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
						else if (hasQuestItems(killer, AGNESS_HOLY_SYMBOL) && !hasQuestItems(killer, AGNESS_ROSARY) && (getRandom(100) <= 18))
						{
							giveItems(killer, AGNESS_ROSARY, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case SERPENT_DEMON_BIFRONS:
				{
					addSpawn(CHEST_OF_BIFRONS, npc, true, 30000);
					break;
				}
			}
		}
	}
}
