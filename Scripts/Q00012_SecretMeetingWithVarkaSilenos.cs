#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00012_SecretMeetingWithVarkaSilenos : Quest
{
	
	private const int CADMON = 31296;
	private const int HELMUT = 31258;
	private const int NARAN = 31378;
	
	
	private const int BOX = 7232;
	
	public Q00012_SecretMeetingWithVarkaSilenos()
	{
		Id=12;
		addStartNpc(CADMON);
		addTalkId(CADMON, HELMUT, NARAN);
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
			case "31296-03.html":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "31258-02.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					giveItems(player, BOX, 1);
				}
				break;
			}
			case "31378-02.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, BOX))
				{
					addExpAndSp(player, 233125, 18142);
					qs.exitQuest(false, true);
				}
				else
				{
					htmltext = "31378-03.html";
				}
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
				if (npcId == CADMON)
				{
					htmltext = (player.getLevel() >= 74) ? "31296-01.htm" : "31296-02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				int cond = qs.getCond();
				if ((npcId == CADMON) && (cond == 1))
				{
					htmltext = "31296-04.html";
				}
				else if (npcId == HELMUT)
				{
					if (cond == 1)
					{
						htmltext = "31258-01.html";
					}
					else if (cond == 2)
					{
						htmltext = "31258-03.html";
					}
				}
				else if ((npcId == NARAN) && (cond == 2))
				{
					htmltext = "31378-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
