#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00188_SealRemoval : Quest
{
	
	private const int MAESTRO_NIKOLA = 30621;
	private const int RESEARCHER_LORAIN = 30673;
	private const int DOROTHY_LOCKSMITH = 30970;
	
	
	private const int LORAINES_CERTIFICATE = 10362;
	private const int BROKEN_METAL_PIECES = 10369;
	
	
	private const int MIN_LEVEL = 41;
	private const int MAX_LEVEL_FOR_EXP_SP = 47;
	
	public Q00188_SealRemoval()
	{
		Id=188;
		addStartNpc(RESEARCHER_LORAIN);
		addTalkId(RESEARCHER_LORAIN, MAESTRO_NIKOLA, DOROTHY_LOCKSMITH);
		registerQuestItems(BROKEN_METAL_PIECES);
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
			case "researcher_lorain_q0188_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, BROKEN_METAL_PIECES, 1);
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0188_02.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0188_03.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0188_04.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "dorothy_the_locksmith_q0188_02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "dorothy_the_locksmith_q0188_03.html":
			{
				if (qs.isMemoState(2))
				{
					giveAdena(player, 98583, true);
					if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
					{
						addExpAndSp(player, 285935, 18711);
					}
					
					qs.exitQuest(false, true);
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
			if ((npc.getId() == RESEARCHER_LORAIN) && !hasQuestItems(player, LORAINES_CERTIFICATE))
			{
				QuestState q184 = player.getQuestState("Q00184_ArtOfPersuasion");
				QuestState q185 = player.getQuestState("Q00185_NikolasCooperation");
				QuestState q186 = player.getQuestState("Q00186_ContractExecution");
				QuestState q187 = player.getQuestState("Q00187_NikolasHeart");
				if (((q184 != null) && q184.isCompleted()) || ((q185 != null) && q185.isCompleted() && (q186 == null) && (q187 == null)))
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "researcher_lorain_q0188_01.htm" : "researcher_lorain_q0188_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case RESEARCHER_LORAIN:
				{
					htmltext = "researcher_lorain_q0188_04.html";
					break;
				}
				case MAESTRO_NIKOLA:
				{
					if (qs.isMemoState(1))
					{
						htmltext = "maestro_nikola_q0188_01.html";
					}
					else if (qs.isMemoState(2))
					{
						htmltext = "maestro_nikola_q0188_05.html";
					}
					break;
				}
				case DOROTHY_LOCKSMITH:
				{
					if (qs.isMemoState(2))
					{
						htmltext = "dorothy_the_locksmith_q0188_01.html";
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
