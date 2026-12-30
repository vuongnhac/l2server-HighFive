#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00011_SecretMeetingWithKetraOrcs : Quest
{
	
	private const int CADMON = 31296;
	private const int LEON = 31256;
	private const int WAHKAN = 31371;
	
	
	private const int BOX = 7231;
	
	public Q00011_SecretMeetingWithKetraOrcs()
	{
		Id=11;
		addStartNpc(CADMON);
		addTalkId(CADMON, LEON, WAHKAN);
		registerQuestItems(BOX);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "31296-03.html":
			{
				if (!qs.isCreated() || (player.getLevel() < 74))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "31256-02.html":
			{
				if (!qs.isStarted() || !qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				giveItems(player, BOX, 1);
				break;
			}
			case "31371-02.html":
			{
				if (!qs.isStarted() || !qs.isCond(2))
				{
					return null;
				}
				
				if (!hasQuestItems(player, BOX))
				{
					return "31371-03.html";
				}
				
				addExpAndSp(player, 82045, 6047);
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
				if (npcId == CADMON)
				{
					htmltext = (player.getLevel() >= 74) ? "31296-01.htm" : "31296-02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				if ((npcId == CADMON) && qs.isCond(1))
				{
					htmltext = "31296-04.html";
				}
				else if (npcId == LEON)
				{
					if (qs.isCond(1))
					{
						htmltext = "31256-01.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "31256-03.html";
					}
				}
				else if ((npcId == WAHKAN) && qs.isCond(2))
				{
					htmltext = "31371-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
