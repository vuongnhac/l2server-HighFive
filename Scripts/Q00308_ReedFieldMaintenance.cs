#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00308_ReedFieldMaintenance : Quest
{
	
	private const int KATENSA = 32646;
	
	
	private const int AWAKENED_MUCROKIAN = 22655;
	private static readonly Dictionary<int,int> MUCROKIAN = new();
	static Q00308_ReedFieldMaintenance()
 {
		MUCROKIAN.Add(22650, 218); 
		MUCROKIAN.Add(22651, 258); 
		MUCROKIAN.Add(22652, 248); 
		MUCROKIAN.Add(22653, 290); 
		MUCROKIAN.Add(22654, 220); 
		MUCROKIAN.Add(22655, 124); 
	}
	
	
	private const int MUCROKIAN_HIDE = 14871;
	private const int AWAKENED_MUCROKIAN_HIDE = 14872;
	
	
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
	
	public Q00308_ReedFieldMaintenance()
	{
		Id=308;
		addStartNpc(KATENSA);
		addTalkId(KATENSA);
		addKillId(MUCROKIAN.Keys.ToArray());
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
			case "contract_worker_q0308_03.htm":
			case "contract_worker_q0308_06.htm":
			case "contract_worker_q0308_08.html":
			{
				QuestState qs309 = player.getQuestState("Q00309_ForAGoodCause");
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || ((qs309 != null) && !qs309.isCreated()))
				{
					break;
				}
				
				if (evt.Equals("contract_worker_q0308_08.html"))
				{
					qs.startQuest();
				}
				
				htmltext = evt;
				break;
			}
			case "contract_worker_q0308_10.html":
			case "contract_worker_q0308_13.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "contract_worker_q0308_11a.html":
			{
				if (qs.isCond(1) && hasAnyHide(player) && !hasCompletedBusinessQuest(player))
				{
					htmltext = evt;
				}
				break;
			}
			case "contract_worker_q0308_14.html":
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				
				if (!hasAnyHide(player))
				{
					qs.exitQuest(true, true);
					htmltext = "contract_worker_q0308_16.html";
					break;
				}
				
				htmltext = evt;
				break;
			}
			case "claimreward":
			{
				if (qs.isCond(1) && hasAnyHide(player))
				{
					htmltext = hasCompletedBusinessQuest(player) ? "contract_worker_q0308_11.html" : "contract_worker_q0308_12.html";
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
			case "contract_worker_q0308_16.html":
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
			return hasAnyHide(talker) ? "contract_worker_q0308_10.html" : "contract_worker_q0308_09.html";
		}
		
		QuestState qs309 = talker.getQuestState("Q00309_ForAGoodCause");
		if ((qs309 != null) && qs309.isStarted())
		{
			return "contract_worker_q0308_02.html";
		}
		
		return (talker.getLevel() >= MIN_LEVEL) ? "contract_worker_q0308_01.htm" : "contract_worker_q0308_04.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player partyMember = getRandomPartyMember(killer, 1);
		if (partyMember == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		if (getRandom(1000) < MUCROKIAN[npcId])
		{
			giveItems(partyMember, (npcId == AWAKENED_MUCROKIAN) ? AWAKENED_MUCROKIAN_HIDE : MUCROKIAN_HIDE, 1);
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private static bool hasAnyHide(Player player)
	{
		return hasQuestItems(player, MUCROKIAN_HIDE) || hasQuestItems(player, AWAKENED_MUCROKIAN_HIDE);
	}
	
	private static bool hasCompletedBusinessQuest(Player player)
	{
		QuestState qs = player.getQuestState("Q00238_SuccessFailureOfBusiness");
		return (qs != null) && qs.isCompleted();
	}
	
	private bool canGiveItem(Player player, int quanty)
	{
		long awakened = getQuestItemsCount(player, AWAKENED_MUCROKIAN_HIDE);
		if (awakened >= (quanty / 2))
		{
			takeItems(player, AWAKENED_MUCROKIAN_HIDE, (quanty / 2));
			return true;
		}
		
		long mucrokian = getQuestItemsCount(player, MUCROKIAN_HIDE);
		if (awakened > 0)
		{
			if (mucrokian >= (quanty - (awakened * 2)))
			{
				takeItems(player, AWAKENED_MUCROKIAN_HIDE, awakened);
				takeItems(player, MUCROKIAN_HIDE, (quanty - (awakened * 2)));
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
	
	private string onItemExchangeRequest(Player player, QuestState qs, int item, int quanty, bool afterBusinessQuest)
	{
		if (!canExchange(player, qs, afterBusinessQuest))
		{
			return null;
		}
		
		if (!canGiveItem(player, quanty))
		{
			return "contract_worker_q0308_21.html";
		}
		
		giveItems(player, item, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
		return "contract_worker_q0308_20.html";
	}
	
	private string onPieceExchangeRequest(Player player, QuestState qs, int quanty, bool afterBusinessQuest)
	{
		if (!canExchange(player, qs, afterBusinessQuest))
		{
			return null;
		}
		
		if (!canGiveItem(player, quanty))
		{
			return "contract_worker_q0308_21.html";
		}
		
		
		for (int i = 0; i < 5; i++)
		{
			giveItems(player, getRandomEntry(MOIRAI_PIECES), 1);
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_FINISH");
		return "contract_worker_q0308_20.html";
	}
	
	private static bool canExchange(Player player, QuestState qs, bool afterBusinessQuest)
	{
		return qs.isCond(1) && hasAnyHide(player) && (afterBusinessQuest == hasCompletedBusinessQuest(player));
	}
}
