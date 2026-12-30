#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00117_TheOceanOfDistantStars : Quest
{
	
	private const int OBI = 32052;
	private const int ABEY = 32053;
	private const int GHOST_OF_A_RAILROAD_ENGINEER = 32054;
	private const int GHOST_OF_AN_ANCIENT_RAILROAD_ENGINEER = 32055;
	private const int BOX = 32076;
	
	
	private const int ENGRAVED_HAMMER = 8488;
	private const int BOOK_OF_GREY_STAR = 8495;
	
	
	private const int MIN_LEVEL = 39;
	
	
	private const int BANDIT_WARRIOR = 22023;
	private const int BANDIT_INSPECTOR = 22024;
	private static readonly Dictionary<int, Double> MONSTER_DROP_CHANCES = new();
	static Q00117_TheOceanOfDistantStars()
 {
		MONSTER_DROP_CHANCES.Add(BANDIT_WARRIOR, 0.179);
		MONSTER_DROP_CHANCES.Add(BANDIT_INSPECTOR, 0.1);
	}
	
	public Q00117_TheOceanOfDistantStars()
	{
		Id=117;
		addStartNpc(ABEY);
		addTalkId(ABEY, GHOST_OF_A_RAILROAD_ENGINEER, GHOST_OF_AN_ANCIENT_RAILROAD_ENGINEER, BOX, OBI);
		addKillId(BANDIT_WARRIOR, BANDIT_INSPECTOR);
		registerQuestItems(ENGRAVED_HAMMER, BOOK_OF_GREY_STAR);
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
			case "railman_abu_q0117_0104.htm":
			{
				qs.setMemoState(1);
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "railman_abu_q0117_0401.html":
			{
				if (qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "railman_abu_q0117_0601.html":
			{
				if (qs.isMemoState(5) && hasQuestItems(player, ENGRAVED_HAMMER))
				{
					qs.setMemoState(6);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "ghost_of_railroadman_q0117_1001.html":
			{
				if (qs.isMemoState(9))
				{
					htmltext = evt;
				}
				break;
			}
			case "ghost_of_railroadman_q0117_1002.html":
			{
				if (qs.isMemoState(9))
				{
					giveAdena(player, 17647, true);
					addExpAndSp(player, 107387, 7369);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "ghost_of_railroadman2_q0117_0201.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "ghost_of_railroadman2_q0117_0901.html":
			{
				if (qs.isMemoState(8))
				{
					if (hasQuestItems(player, ENGRAVED_HAMMER))
					{
						qs.setMemoState(9);
						qs.setCond(10, true);
						takeItems(player, ENGRAVED_HAMMER, -1);
						htmltext = evt;
					}
					else
					{
						htmltext = "ghost_of_railroadman2_q0117_0902.html";
					}
				}
				break;
			}
			case "q_box_of_railroad_q0117_0501.html":
			{
				if (qs.isMemoState(4))
				{
					qs.setMemoState(5);
					qs.setCond(5, true);
					giveItems(player, ENGRAVED_HAMMER, 1);
					htmltext = evt;
				}
				break;
			}
			case "railman_obi_q0117_0301.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "railman_obi_q0117_0701.html":
			{
				if (qs.isMemoState(6))
				{
					qs.setMemoState(7);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "railman_obi_q0117_0801.html":
			{
				if (qs.isMemoState(7) && hasQuestItems(player, BOOK_OF_GREY_STAR))
				{
					qs.setMemoState(8);
					qs.setCond(9, true);
					takeItems(player, BOOK_OF_GREY_STAR, -1);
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
		if (qs.isCompleted())
		{
			if (npc.getId() == ABEY)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		else if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "railman_abu_q0117_0101.htm" : "railman_abu_q0117_0103.htm";
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case ABEY:
				{
					switch (qs.getMemoState())
					{
						case 1:
						{
							htmltext = "railman_abu_q0117_0105.html";
							break;
						}
						case 3:
						{
							htmltext = "railman_abu_q0117_0301.html";
							break;
						}
						case 4:
						{
							htmltext = "railman_abu_q0117_0403.html";
							break;
						}
						case 5:
						{
							if (hasQuestItems(player, ENGRAVED_HAMMER))
							{
								htmltext = "railman_abu_q0117_0501.html";
							}
							break;
						}
						case 6:
						{
							htmltext = "railman_abu_q0117_0603.html";
							break;
						}
					}
					break;
				}
				case GHOST_OF_A_RAILROAD_ENGINEER:
				{
					if (qs.isMemoState(9))
					{
						htmltext = "ghost_of_railroadman_q0117_0901.html";
					}
					break;
				}
				case GHOST_OF_AN_ANCIENT_RAILROAD_ENGINEER:
				{
					switch (qs.getMemoState())
					{
						case 1:
						{
							htmltext = "ghost_of_railroadman2_q0117_0101.html";
							break;
						}
						case 2:
						{
							htmltext = "ghost_of_railroadman2_q0117_0203.html";
							break;
						}
						case 8:
						{
							htmltext = "ghost_of_railroadman2_q0117_0801.html";
							break;
						}
						case 9:
						{
							htmltext = "ghost_of_railroadman2_q0117_0903.html";
							break;
						}
					}
					break;
				}
				case BOX:
				{
					if (qs.isMemoState(4))
					{
						htmltext = "q_box_of_railroad_q0117_0401.html";
					}
					else if (qs.isMemoState(5))
					{
						htmltext = "q_box_of_railroad_q0117_0503.html";
					}
					break;
				}
				case OBI:
				{
					switch (qs.getMemoState())
					{
						case 2:
						{
							htmltext = "railman_obi_q0117_0201.html";
							break;
						}
						case 3:
						{
							htmltext = "railman_obi_q0117_0303.html";
							break;
						}
						case 6:
						{
							htmltext = "railman_obi_q0117_0601.html";
							break;
						}
						case 7:
						{
							htmltext = hasQuestItems(player, BOOK_OF_GREY_STAR) ? "railman_obi_q0117_0704.html" : "railman_obi_q0117_0705.html";
							break;
						}
						case 8:
						{
							htmltext = "railman_obi_q0117_0803.html";
							break;
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 7, 3, npc);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		if (giveItemRandomly(killer, npc, BOOK_OF_GREY_STAR, 1, 1, MONSTER_DROP_CHANCES[npc.getId()], true))
		{
			qs.setCond(8);
		}
	}
}
