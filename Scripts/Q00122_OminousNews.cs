#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00122_OminousNews : Quest
{
	
	private const int MOIRA = 31979;
	private const int KARUDA = 32017;
	
	public Q00122_OminousNews()
	{
		Id=122;
		addStartNpc(MOIRA);
		addTalkId(MOIRA, KARUDA);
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
			case "seer_moirase_q0122_0104.htm":
			{
				qs.startQuest();
				break;
			}
			case "karuda_q0122_0201.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				giveAdena(player, 8923, true);
				addExpAndSp(player, 45151, 2310);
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
			case MOIRA:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= 20) ? "seer_moirase_q0122_0101.htm" : "seer_moirase_q0122_0103.htm";
						break;
					}
					case Phase.STARTED:
					{
						htmltext = "seer_moirase_q0122_0105.html";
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
			case KARUDA:
			{
				if (qs.isStarted())
				{
					htmltext = "karuda_q0122_0101.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
