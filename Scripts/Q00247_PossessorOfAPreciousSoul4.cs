#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00247_PossessorOfAPreciousSoul4 : Quest
{
	
	private const int CARADINE = 31740;
	private const int LADY_OF_LAKE = 31745;
	
	
	private const int CARADINE_LETTER_LAST = 7679;
	private const int NOBLESS_TIARA = 7694;
	
	
	private static readonly Location CARADINE_LOC = new Location(143209, 43968, -3038);
	
	
	private const int MIN_LEVEL = 75;
	
	
	private static readonly SkillHolder MIMIRS_ELIXIR = new SkillHolder(4339, 1);
	
	public Q00247_PossessorOfAPreciousSoul4()
	{
		Id=247;
		addStartNpc(CARADINE);
		addTalkId(CARADINE, LADY_OF_LAKE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState st = getQuestState(player, false);
		
		if (st == null)
		{
			return null;
		}
		
		if (!player.isSubClassActive())
		{
			return "no_sub.html";
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "caradine_q0247_03.html":
			{
				QuestState q246 = player.getQuestState("Q00246_PossessorOfAPreciousSoul3");
				if (st.isCreated() && (player.getLevel() >= MIN_LEVEL) && (q246 != null) && q246.isCompleted() && hasQuestItems(player, CARADINE_LETTER_LAST))
				{
					st.startQuest();
					takeItems(player, CARADINE_LETTER_LAST, -1);
					htmltext = evt;
				}
				break;
			}
			case "lady_of_the_lake_q0247_02.html":
			case "lady_of_the_lake_q0247_03.html":
			case "lady_of_the_lake_q0247_04.html":
			{
				htmltext = evt;
				break;
			}
			case "TELEPORT":
			{
				if (st.isStarted())
				{
					st.setCond(2, true);
					player.teleToLocation(CARADINE_LOC, 0);
					htmltext = "caradine_q0247_05.html";
				}
				break;
			}
			case "lady_of_the_lake_q0247_05.html":
			{
				if (!st.isStarted() || !st.isCond(2))
				{
					break;
				}
				
				
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "lady_of_the_lake_q0247_06.html";
					break;
				}
				
				player.setNoble(true);
				addExpAndSp(player, 93836, 0);
				giveItems(player, NOBLESS_TIARA, 1);
				npc.setTarget(player);
				npc.doCast(MIMIRS_ELIXIR.getSkill());
				player.broadcastSocialAction(3);
				st.exitQuest(false, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState st = getQuestState(player, true);
		if (st.isStarted() && !player.isSubClassActive())
		{
			return "no_sub.html";
		}
		
		string htmltext = getNoQuestMsg(player);
		
		if (npc.getId() == CARADINE)
		{
			switch (st.getState())
			{
				case Phase.CREATED:
				{
					QuestState qs = player.getQuestState("Q00246_PossessorOfAPreciousSoul3");
					if ((qs != null) && qs.isCompleted())
					{
						htmltext = ((player.getLevel() >= MIN_LEVEL) ? "caradine_q0247_01.htm" : "caradine_q0247_02.html");
					}
					break;
				}
				case Phase.STARTED:
				{
					htmltext = st.isCond(1) ? "caradine_q0247_04.html" : "caradine_q0247_06.html";
					break;
				}
				case Phase.COMPLETED:
				{
					htmltext = getAlreadyCompletedMsg(player);
					break;
				}
			}
		}
		else if (st.isStarted() && st.isCond(2))
		{
			htmltext = "lady_of_the_lake_q0247_01.html";
		}
		else if (st.isCompleted() && !hasQuestItems(player, NOBLESS_TIARA))
		{
			giveItems(player, NOBLESS_TIARA, 1);
			htmltext = "lady_of_the_lake_q0247_07.html";
		}
		
		return htmltext;
	}
}
