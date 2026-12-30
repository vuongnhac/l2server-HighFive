#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00191_VainConclusion : Quest
{
	
	private const int SHEGFIELD = 30068;
	private const int HEAD_BLACKSMITH_KUSTO = 30512;
	private const int RESEARCHER_LORAIN = 30673;
	private const int DOROTHY_LOCKSMITH = 30970;
	
	
	private const int REPAIRED_METALLOGRAPH = 10371;
	
	
	private const int MIN_LEVEL = 42;
	private const int MAX_LEVEL_FOR_EXP_SP = 48;
	
	public Q00191_VainConclusion()
	{
		Id=191;
		addStartNpc(DOROTHY_LOCKSMITH);
		addTalkId(DOROTHY_LOCKSMITH, HEAD_BLACKSMITH_KUSTO, RESEARCHER_LORAIN, SHEGFIELD);
		registerQuestItems(REPAIRED_METALLOGRAPH);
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
			case "dorothy_the_locksmith_q0191_03.htm":
			{
				htmltext = evt;
				break;
			}
			case "dorothy_the_locksmith_q0191_04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, REPAIRED_METALLOGRAPH, 1);
					htmltext = evt;
				}
				break;
			}
			case "shegfield_q0191_02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "shegfield_q0191_03.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "head_blacksmith_kusto_q0191_02.html":
			{
				if (qs.isMemoState(4))
				{
					giveAdena(player, 117327, true);
					if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
					{
						addExpAndSp(player, 309467, 20614);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0191_02.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					takeItems(player, REPAIRED_METALLOGRAPH, -1);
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
			if (npc.getId() == DOROTHY_LOCKSMITH)
			{
				QuestState q188 = player.getQuestState("Q00188_SealRemoval");
				if ((q188 != null) && q188.isCompleted())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "dorothy_the_locksmith_q0191_01.htm" : "dorothy_the_locksmith_q0191_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case DOROTHY_LOCKSMITH:
				{
					if (qs.getMemoState() >= 1)
					{
						htmltext = "dorothy_the_locksmith_q0191_05.html";
					}
					break;
				}
				case SHEGFIELD:
				{
					switch (qs.getCond())
					{
						case 2:
						{
							htmltext = "shegfield_q0191_01.html";
							break;
						}
						case 3:
						{
							htmltext = "shegfield_q0191_04.html";
							break;
						}
					}
					break;
				}
				case HEAD_BLACKSMITH_KUSTO:
				{
					if (qs.isMemoState(4))
					{
						htmltext = "head_blacksmith_kusto_q0191_01.html";
					}
					break;
				}
				case RESEARCHER_LORAIN:
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "researcher_lorain_q0191_01.html";
							break;
						}
						case 2:
						{
							htmltext = "researcher_lorain_q0191_03.html";
							break;
						}
						case 3:
						{
							qs.setMemoState(4);
							qs.setCond(4, true);
							htmltext = "researcher_lorain_q0191_04.html";
							break;
						}
						case 4:
						{
							htmltext = "researcher_lorain_q0191_05.html";
							break;
						}
					}
					break;
				}
			}
		}
		else if (qs.isCompleted() && (npc.getId() == DOROTHY_LOCKSMITH))
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
