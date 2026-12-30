#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00183_RelicExploration : Quest
{
	
	private const int HEAD_BLACKSMITH_KUSTO = 30512;
	private const int MAESTRO_NIKOLA = 30621;
	private const int RESEARCHER_LORAIN = 30673;
	
	
	private const int MIN_LEVEL = 40;
	private const int MAX_LEVEL_FOR_EXP_SP = 46;
	
	public Q00183_RelicExploration()
	{
		Id=183;
		addStartNpc(HEAD_BLACKSMITH_KUSTO);
		addTalkId(HEAD_BLACKSMITH_KUSTO, RESEARCHER_LORAIN, MAESTRO_NIKOLA);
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
			case "head_blacksmith_kusto_q0183_04.htm":
			{
				qs.startQuest();
				qs.setMemoState(1);
				htmltext = evt;
				break;
			}
			case "head_blacksmith_kusto_q0183_02.htm":
			{
				htmltext = evt;
				break;
			}
			case "maestro_nikola_q0183_02.html":
			{
				if (qs.isMemoState(2))
				{
					giveAdena(player, 18100, true);
					if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
					{
						addExpAndSp(player, 60000, 3000);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0183_02.html":
			case "researcher_lorain_q0183_03.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "researcher_lorain_q0183_04.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "Contract":
			{
				QuestState qs184 = player.getQuestState("Q00184_ArtOfPersuasion");
				QuestState qs185 = player.getQuestState("Q00185_NikolasCooperation");
				Quest quest = Quest.All.FirstOrDefault(script=>script.Name=="Q00184_ArtOfPersuasion");
				if ((quest != null) && (qs184 == null) && (qs185 == null))
				{
					quest.onEvent("maestro_nikola_q0184_03.htm", npc, player);
				}
				break;
			}
			case "Consideration":
			{
				QuestState qs184 = player.getQuestState("Q00184_ArtOfPersuasion");
				QuestState qs185 = player.getQuestState("Q00185_NikolasCooperation");
				Quest quest = Quest.All.FirstOrDefault(script=>script.Name=="Q00185_NikolasCooperation");
				if ((quest != null) && (qs184 == null) && (qs185 == null))
				{
					quest.onEvent("maestro_nikola_q0185_03.htm", npc, player);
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
			if (npc.getId() == HEAD_BLACKSMITH_KUSTO)
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "head_blacksmith_kusto_q0183_01.htm" : "head_blacksmith_kusto_q0183_03.html";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case HEAD_BLACKSMITH_KUSTO:
				{
					htmltext = "head_blacksmith_kusto_q0183_05.html";
					break;
				}
				case MAESTRO_NIKOLA:
				{
					if (qs.isMemoState(2))
					{
						htmltext = "maestro_nikola_q0183_01.html";
					}
					break;
				}
				case RESEARCHER_LORAIN:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "researcher_lorain_q0183_01.html";
					}
					else if (qs.isMemoState(2))
					{
						htmltext = "researcher_lorain_q0183_05.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
