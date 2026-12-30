#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00190_LostDream : Quest
{
	
	private const int JURIS = 30113;
	private const int HEAD_BLACKSMITH_KUSTO = 30512;
	private const int MAESTRO_NIKOLA = 30621;
	private const int RESEARCHER_LORAIN = 30673;
	
	
	private const int MIN_LEVEL = 42;
	private const int MAX_LEVEL_FOR_EXP_SP = 48;
	
	public Q00190_LostDream()
	{
		Id=190;
		addStartNpc(HEAD_BLACKSMITH_KUSTO);
		addTalkId(HEAD_BLACKSMITH_KUSTO, RESEARCHER_LORAIN, MAESTRO_NIKOLA, JURIS);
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
			case "head_blacksmith_kusto_q0190_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "head_blacksmith_kusto_q0190_06.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "juria_q0190_02.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "juria_q0190_03.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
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
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == HEAD_BLACKSMITH_KUSTO)
			{
				QuestState q187 = player.getQuestState("Q00187_NikolasHeart");
				if ((q187 != null) && q187.isCompleted())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "head_blacksmith_kusto_q0190_01.htm" : "head_blacksmith_kusto_q0190_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case HEAD_BLACKSMITH_KUSTO:
				{
					if (memoState == 1)
					{
						htmltext = "head_blacksmith_kusto_q0190_04.html";
					}
					else if (memoState == 2)
					{
						htmltext = "head_blacksmith_kusto_q0190_05.html";
					}
					else if ((memoState >= 3) && (memoState <= 4))
					{
						htmltext = "head_blacksmith_kusto_q0190_07.html";
					}
					else if (memoState == 5)
					{
						htmltext = "head_blacksmith_kusto_q0190_08.html";
						giveAdena(player, 109427, true);
						if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
						{
							addExpAndSp(player, 309467, 20614);
						}
						
						qs.exitQuest(false, true);
					}
					break;
				}
				case JURIS:
				{
					if (memoState == 1)
					{
						htmltext = "juria_q0190_01.html";
					}
					else if (memoState == 2)
					{
						htmltext = "juria_q0190_04.html";
					}
					break;
				}
				case MAESTRO_NIKOLA:
				{
					if (memoState == 4)
					{
						qs.setMemoState(5);
						qs.setCond(5, true);
						htmltext = "maestro_nikola_q0190_01.html";
					}
					else if (memoState == 5)
					{
						htmltext = "maestro_nikola_q0190_02.html";
					}
					break;
				}
				case RESEARCHER_LORAIN:
				{
					if (memoState == 3)
					{
						qs.setMemoState(4);
						qs.setCond(4, true);
						htmltext = "researcher_lorain_q0190_01.html";
					}
					else if (memoState == 4)
					{
						htmltext = "researcher_lorain_q0190_02.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted() && (npc.getId() == HEAD_BLACKSMITH_KUSTO))
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
