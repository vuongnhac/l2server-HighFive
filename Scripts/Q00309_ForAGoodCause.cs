#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00309_ForAGoodCause : Quest
{
	
	private const int ATRA = 32647;
	
	
	private const int CORRUPTED_MUCROKIAN = 22654;
	private static readonly Dictionary<int,int> MUCROKIANS = new();
	static Q00309_ForAGoodCause()
 {
		MUCROKIANS.Add(22650, 218); 
		MUCROKIANS.Add(22651, 258); 
		MUCROKIANS.Add(22652, 248); 
		MUCROKIANS.Add(22653, 290); 
		MUCROKIANS.Add(22654, 124); 
		MUCROKIANS.Add(22655, 220); 
	}
	
	
	private const int MUCROKIAN_HIDE = 14873;
	private const int FALLEN_MUCROKIAN_HIDE = 14874;
	
	
	private const int REC_DYNASTY_EARRINGS_70 = 9985;
	private const int REC_DYNASTY_NECKLACE_70 = 9986;
	private const int REC_DYNASTY_RING_70 = 9987;
	private const int REC_DYNASTY_SIGIL_60 = 10115;
	
	private static readonly int[] MOIRAI_RECIPES =
	{
		15777,
		15780,
		15783,
		15786,
		15789,
		15790,
		15814,
		15813,
		15812
	};
	
	private static readonly int[] MOIRAI_PIECES =
	{
		15647,
		15650,
		15653,
		15656,
		15659,
		15692,
		15772,
		15773,
		15774
	};
	
	
	private const int MIN_LEVEL = 82;
	
	public Q00309_ForAGoodCause()
	{
		Id=309;
		addStartNpc(ATRA);
		addTalkId(ATRA);
		addKillId(MUCROKIANS.Keys.ToArray());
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
			case "pro_agitator_q0309_03.htm":
			case "pro_agitator_q0309_05.htm":
			case "pro_agitator_q0309_06.htm":
			case "pro_agitator_q0309_08.html":
			case "pro_agitator_q0309_07.html":
			{
				QuestState qs308 = player.getQuestState("Q00308_ReedFieldMaintenance");
				if (!qs.isCreated() || ((qs308 != null) && qs308.isCompleted()))
				{
					break;
				}
				
				
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "pro_agitator_q0309_04.html";
					break;
				}
				
				if (evt.Equals("pro_agitator_q0309_08.html"))
				{
					qs.startQuest();
				}
				
				htmltext = evt;
				break;
			}
			case "pro_agitator_q0309_10.html":
			case "pro_agitator_q0309_13.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "pro_agitator_q0309_22.html":
			{
				if (qs.isCond(1) && hasAnyHide(player) && !hasCompletedPurificationQuest(player))
				{
					htmltext = evt;
				}
				break;
			}
			case "pro_agitator_q0309_14.html":
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				
				if (!hasAnyHide(player))
				{
					qs.exitQuest(true, true);
					htmltext = "pro_agitator_q0309_16.html";
					break;
				}
				
				htmltext = evt;
				break;
			}
			case "claimreward":
			{
				if (qs.isCond(1) && hasAnyHide(player))
				{
					htmltext = hasCompletedPurificationQuest(player) ? "pro_agitator_q0309_23.html" : "pro_agitator_q0309_12.html";
				}
				break;
			}
			case "100":
			{
				htmltext = onPieceExchangeRequest(player, qs, 100, true);
				break;
			}
			case "120":
			{
				htmltext = onPieceExchangeRequest(player, qs, 120, false);
				break;
			}
			case "192":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_EARRINGS_70, 192, true);
				break;
			}
			case "230":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_EARRINGS_70, 230, false);
				break;
			}
			case "256":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_NECKLACE_70, 256, true);
				break;
			}
			case "308":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_NECKLACE_70, 308, false);
				break;
			}
			case "128":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_RING_70, 128, true);
				break;
			}
			case "154":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_RING_70, 154, false);
				break;
			}
			case "206":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_SIGIL_60, 206, true);
				break;
			}
			case "248":
			{
				htmltext = onItemExchangeRequest(player, qs, REC_DYNASTY_SIGIL_60, 248, false);
				break;
			}
			case "180":
			{
				htmltext = onItemExchangeRequest(player, qs, getRandomEntry(MOIRAI_RECIPES), 180, true);
				break;
			}
			case "216":
			{
				htmltext = onItemExchangeRequest(player, qs, getRandomEntry(MOIRAI_RECIPES), 216, false);
				break;
			}
			case "pro_agitator_q0309_16.html":
			{
				if (qs.isCond(1))
				{
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		if (getQuestState(talker, true).isStarted())
		{
			return hasAnyHide(talker) ? "pro_agitator_q0309_10.html" : "pro_agitator_q0309_09.html";
		}
		
		QuestState qs308 = talker.getQuestState("Q00308_ReedFieldMaintenance");
		if ((qs308 != null) && qs308.isStarted())
		{
			return "pro_agitator_q0309_02.html";
		}
		
		return "pro_agitator_q0309_01.htm";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(killer, 1);
		if (partyMember == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		if (getRandom(1000) < MUCROKIANS[npcId])
		{
			giveItems(partyMember, (npcId == CORRUPTED_MUCROKIAN) ? FALLEN_MUCROKIAN_HIDE : MUCROKIAN_HIDE, 1);
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private static bool hasAnyHide(Player player)
	{
		return hasQuestItems(player, MUCROKIAN_HIDE) || hasQuestItems(player, FALLEN_MUCROKIAN_HIDE);
	}
	
	private static bool hasCompletedPurificationQuest(Player player)
	{
		QuestState qs = player.getQuestState("Q00239_WontYouJoinUs");
		return (qs != null) && qs.isCompleted();
	}
	
	private bool canGiveItem(Player player, int quanty)
	{
		long fallen = getQuestItemsCount(player, FALLEN_MUCROKIAN_HIDE);
		if (fallen >= (quanty / 2))
		{
			takeItems(player, FALLEN_MUCROKIAN_HIDE, (quanty / 2));
			return true;
		}
		
		long mucrokian = getQuestItemsCount(player, MUCROKIAN_HIDE);
		if (fallen > 0)
		{
			if (mucrokian >= (quanty - (fallen * 2)))
			{
				takeItems(player, FALLEN_MUCROKIAN_HIDE, fallen);
				takeItems(player, MUCROKIAN_HIDE, (quanty - (fallen * 2)));
				return true;
			}
		}
		else if (mucrokian >= quanty)
		{
			takeItems(player, MUCROKIAN_HIDE, quanty);
			return true;
		}
		
		return false;
	}
	
	private string onItemExchangeRequest(Player player, QuestState qs, int item, int quanty, bool afterPurificationQuest)
	{
		if (!canExchange(player, qs, afterPurificationQuest))
		{
			return null;
		}
		
		if (!canGiveItem(player, quanty))
		{
			return "pro_agitator_q0309_21.html";
		}
		
		giveItems(player, item, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
		return "pro_agitator_q0309_24.html";
	}
	
	private string onPieceExchangeRequest(Player player, QuestState qs, int quanty, bool afterPurificationQuest)
	{
		if (!canExchange(player, qs, afterPurificationQuest))
		{
			return null;
		}
		
		if (!canGiveItem(player, quanty))
		{
			return "pro_agitator_q0309_21.html";
		}
		
		
		for (int i = 0; i < 5; i++)
		{
			giveItems(player, getRandomEntry(MOIRAI_PIECES), 1);
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
		return "pro_agitator_q0309_24.html";
	}
	
	private static bool canExchange(Player player, QuestState qs, bool afterPurificationQuest)
	{
		return qs.isCond(1) && hasAnyHide(player) && (afterPurificationQuest == hasCompletedPurificationQuest(player));
	}
}
