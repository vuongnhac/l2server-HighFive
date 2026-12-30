#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00007_ATripBegins : Quest
{
	
	private const int MIRABEL = 30146;
	private const int ARIEL = 30148;
	private const int ASTERIOS = 30154;
	
	
	private const int ARIELS_RECOMMENDATION = 7572;
	private const int SCROLL_OF_ESCAPE_GIRAN = 7559;
	private const int MARK_OF_TRAVELER = 7570;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00007_ATripBegins()
	{
		Id=7;
		addStartNpc(MIRABEL);
		addTalkId(MIRABEL, ARIEL, ASTERIOS);
		registerQuestItems(ARIELS_RECOMMENDATION);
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
			case "30146-03.htm":
			{
				if (!qs.isCreated() || (player.getRace() != Race.ELF) || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "30146-06.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				giveItems(player, SCROLL_OF_ESCAPE_GIRAN, 1);
				giveItems(player, MARK_OF_TRAVELER, 1);
				qs.exitQuest(false, true);
				break;
			}
			case "30148-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				giveItems(player, ARIELS_RECOMMENDATION, 1);
				break;
			}
			case "30154-02.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				if (!hasQuestItems(player, ARIELS_RECOMMENDATION))
				{
					return "30154-03.html";
				}
				
				takeItems(player, ARIELS_RECOMMENDATION, -1);
				qs.setCond(3, true);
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
			case MIRABEL:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = ((player.getRace() == Race.ELF) && (player.getLevel() >= MIN_LEVEL)) ? "30146-01.htm" : "30146-02.html";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "30146-04.html";
						}
						else if (qs.isCond(3))
						{
							htmltext = "30146-05.html";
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
			case ARIEL:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (qs.isCond(1))
				{
					htmltext = "30148-01.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "30148-03.html";
				}
				break;
			}
			case ASTERIOS:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (qs.isCond(2) && hasQuestItems(player, ARIELS_RECOMMENDATION))
				{
					htmltext = "30154-01.html";
				}
				else if (qs.isCond(3))
				{
					htmltext = "30154-04.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
