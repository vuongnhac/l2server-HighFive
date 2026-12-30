#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00121_PavelTheGiant : Quest
{
	
	private const int NEWYEAR = 31961;
	private const int YUMI = 32041;
	
	public Q00121_PavelTheGiant()
	{
		Id=121;
		addStartNpc(NEWYEAR);
		addTalkId(NEWYEAR, YUMI);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		switch (evt)
		{
			case "head_blacksmith_newyear_q0121_0104.htm":
			{
				qs.startQuest();
				break;
			}
			case "collecter_yumi_q0121_0201.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				addExpAndSp(player, 346320, 26069);
				qs.exitQuest(false, true);
				break;
			}
			default:
			{
				return null;
			}
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case NEWYEAR:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= 70) ? "head_blacksmith_newyear_q0121_0101.htm" : "head_blacksmith_newyear_q0121_0103.htm";
						break;
					}
					case Phase.STARTED:
					{
						htmltext = "head_blacksmith_newyear_q0121_0105.html";
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case YUMI:
			{
				if (qs.isStarted())
				{
					htmltext = "collecter_yumi_q0121_0101.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
