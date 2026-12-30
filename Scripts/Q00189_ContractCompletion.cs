#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00189_ContractCompletion : Quest
{
	
	private const int SHEGFIELD = 30068;
	private const int HEAD_BLACKSMITH_KUSTO = 30512;
	private const int RESEARCHER_LORAIN = 30673;
	private const int BLUEPRINT_SELLER_LUKA = 31437;
	
	
	private const int SCROLL_OF_DECODING = 10370;
	
	
	private const int MIN_LEVEL = 42;
	private const int MAX_LEVEL_FOR_EXP_SP = 48;
	
	public Q00189_ContractCompletion()
	{
		Id=189;
		addStartNpc(BLUEPRINT_SELLER_LUKA);
		addTalkId(BLUEPRINT_SELLER_LUKA, HEAD_BLACKSMITH_KUSTO, RESEARCHER_LORAIN, SHEGFIELD);
		registerQuestItems(SCROLL_OF_DECODING);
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
			case "blueprint_seller_luka_q0189_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, SCROLL_OF_DECODING, 1);
					htmltext = evt;
				}
				break;
			}
			case "head_blacksmith_kusto_q0189_02.html":
			{
				if (qs.isMemoState(4))
				{
					giveAdena(player, 121527, true);
					if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
					{
						addExpAndSp(player, 309467, 20614);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0189_02.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					takeItems(player, SCROLL_OF_DECODING, -1);
					htmltext = evt;
				}
				break;
			}
			case "shegfield_q0189_02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "shegfield_q0189_03.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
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
			if (npc.getId() == BLUEPRINT_SELLER_LUKA)
			{
				QuestState q186 = player.getQuestState("Q00186_ContractExecution");
				if ((q186 != null) && q186.isCompleted())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "blueprint_seller_luka_q0189_01.htm" : "blueprint_seller_luka_q0189_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case BLUEPRINT_SELLER_LUKA:
				{
					if (qs.getMemoState() >= 1)
					{
						htmltext = "blueprint_seller_luka_q0189_04.html";
					}
					break;
				}
				case HEAD_BLACKSMITH_KUSTO:
				{
					if (qs.isMemoState(4))
					{
						htmltext = "head_blacksmith_kusto_q0189_01.html";
					}
					break;
				}
				case RESEARCHER_LORAIN:
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "researcher_lorain_q0189_01.html";
							break;
						}
						case 2:
						{
							htmltext = "researcher_lorain_q0189_03.html";
							break;
						}
						case 3:
						{
							qs.setMemoState(4);
							qs.setCond(4, true);
							htmltext = "researcher_lorain_q0189_04.html";
							break;
						}
						case 4:
						{
							htmltext = "researcher_lorain_q0189_05.html";
							break;
						}
					}
					break;
				}
				case SHEGFIELD:
				{
					switch (qs.getCond())
					{
						case 2:
						{
							htmltext = "shegfield_q0189_01.html";
							break;
						}
						case 3:
						{
							htmltext = "shegfield_q0189_04.html";
							break;
						}
					}
					break;
				}
			}
		}
		else if (qs.isCompleted() && (npc.getId() == BLUEPRINT_SELLER_LUKA))
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
