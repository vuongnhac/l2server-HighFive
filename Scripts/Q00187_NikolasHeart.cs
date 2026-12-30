#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00187_NikolasHeart : Quest
{
	
	private const int HEAD_BLACKSMITH_KUSTO = 30512;
	private const int MAESTRO_NIKOLA = 30621;
	private const int RESEARCHER_LORAIN = 30673;
	
	
	private const int LORAINES_CERTIFICATE = 10362;
	private const int METALLOGRAPH = 10368;
	
	
	private const int MIN_LEVEL = 41;
	private const int MAX_LEVEL_FOR_EXP_SP = 47;
	
	public Q00187_NikolasHeart()
	{
		Id=187;
		addStartNpc(RESEARCHER_LORAIN);
		addTalkId(HEAD_BLACKSMITH_KUSTO, RESEARCHER_LORAIN, MAESTRO_NIKOLA);
		registerQuestItems(METALLOGRAPH);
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
			case "researcher_lorain_q0187_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, METALLOGRAPH, 1);
					takeItems(player, LORAINES_CERTIFICATE, -1);
					htmltext = evt;
				}
				break;
			}
			case "head_blacksmith_kusto_q0187_02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "head_blacksmith_kusto_q0187_03.html":
			{
				if (qs.isMemoState(2))
				{
					giveAdena(player, 93383, true);
					if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
					{
						addExpAndSp(player, 285935, 18711);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0187_02.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0187_03.html":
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
			if (npc.getId() == RESEARCHER_LORAIN)
			{
				QuestState q185 = player.getQuestState("Q00185_NikolasCooperation");
				if ((q185 != null) && q185.isCompleted() && hasQuestItems(player, LORAINES_CERTIFICATE))
				{
					htmltext = player.getLevel() >= MIN_LEVEL ? "researcher_lorain_q0187_01.htm" : "researcher_lorain_q0187_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case RESEARCHER_LORAIN:
				{
					if (memoState >= 1)
					{
						htmltext = "researcher_lorain_q0187_04.html";
					}
					break;
				}
				case HEAD_BLACKSMITH_KUSTO:
				{
					if (memoState == 2)
					{
						htmltext = "head_blacksmith_kusto_q0187_01.html";
					}
					break;
				}
				case MAESTRO_NIKOLA:
				{
					if (memoState == 1)
					{
						htmltext = "maestro_nikola_q0187_01.html";
					}
					else if (memoState == 2)
					{
						htmltext = "maestro_nikola_q0187_04.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted() && (npc.getId() == RESEARCHER_LORAIN))
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
