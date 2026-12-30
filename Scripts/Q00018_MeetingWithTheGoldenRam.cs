#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00018_MeetingWithTheGoldenRam : Quest
{
	
	private const int DONAL = 31314;
	private const int DAISY = 31315;
	private const int ABERCROMBIE = 31555;
	
	
	private const int BOX = 7245;
	
	public Q00018_MeetingWithTheGoldenRam()
	{
		Id=18;
		addStartNpc(DONAL);
		addTalkId(DONAL, DAISY, ABERCROMBIE);
		registerQuestItems(BOX);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "31314-03.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				if (player.getLevel() >= 66)
				{
					qs.startQuest();
				}
				else
				{
					htmltext = "31314-02.html";
				}
				break;
			}
			case "31315-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				giveItems(player, BOX, 1);
				break;
			}
			case "31555-02.html":
			{
				if (!qs.isCond(2) || !hasQuestItems(player, BOX))
				{
					return null;
				}
				
				giveAdena(player, 40000, true);
				addExpAndSp(player, 126668, 11731);
				qs.exitQuest(false, true);
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		int npcId = npc.getId();
		
		switch (qs.getState())
		{
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
			case Phase.CREATED:
			{
				if (npcId == DONAL)
				{
					htmltext = "31314-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				if ((npcId == DONAL) && qs.isCond(1))
				{
					htmltext = "31314-04.html";
				}
				else if (npcId == DAISY)
				{
					htmltext = (qs.getCond() < 2) ? "31315-01.html" : "31315-03.html";
				}
				else if ((npcId == ABERCROMBIE) && qs.isCond(2) && hasQuestItems(player, BOX))
				{
					htmltext = "31555-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
