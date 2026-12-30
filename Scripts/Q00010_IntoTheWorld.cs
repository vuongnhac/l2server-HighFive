#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00010_IntoTheWorld : Quest
{
	
	private const int REED = 30520;
	private const int BALANKI = 30533;
	private const int GERALD = 30650;
	
	
	private const int VERY_EXPENSIVE_NECKLACE = 7574;
	private const int SCROLL_OF_ESCAPE_GIRAN = 7559;
	private const int MARK_OF_TRAVELER = 7570;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00010_IntoTheWorld()
	{
		Id=10;
		addStartNpc(BALANKI);
		addTalkId(BALANKI, REED, GERALD);
		registerQuestItems(VERY_EXPENSIVE_NECKLACE);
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
			case "30533-03.htm":
			{
				qs.startQuest();
				break;
			}
			case "30533-06.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				giveItems(player, MARK_OF_TRAVELER, 1);
				giveItems(player, SCROLL_OF_ESCAPE_GIRAN, 1);
				qs.exitQuest(false, true);
				break;
			}
			case "30520-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				giveItems(player, VERY_EXPENSIVE_NECKLACE, 1);
				qs.setCond(2, true);
				break;
			}
			case "30520-05.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				qs.setCond(4, true);
				break;
			}
			case "30650-02.html":
			{
				if (!qs.isCond(2) || !hasQuestItems(player, VERY_EXPENSIVE_NECKLACE))
				{
					return "30650-03.html";
				}
				
				takeItems(player, VERY_EXPENSIVE_NECKLACE, -1);
				qs.setCond(3, true);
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
		switch (npc.getId())
		{
			case BALANKI:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = ((player.getLevel() >= MIN_LEVEL) && (player.getRace() == Race.DWARF)) ? "30533-01.htm" : "30533-02.html";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "30533-04.html";
						}
						else if (qs.isCond(4))
						{
							htmltext = "30533-05.html";
						}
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
			case REED:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30520-01.html";
							break;
						}
						case 2:
						{
							htmltext = "30520-03.html";
							break;
						}
						case 3:
						{
							htmltext = "30520-04.html";
							break;
						}
						case 4:
						{
							htmltext = "30520-06.html";
							break;
						}
					}
				}
				break;
			}
			case GERALD:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(2) && hasQuestItems(player, VERY_EXPENSIVE_NECKLACE))
					{
						htmltext = "30650-01.html";
					}
					else if (qs.isCond(3))
					{
						htmltext = "30650-04.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
