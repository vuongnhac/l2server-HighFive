#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00008_AnAdventureBegins : Quest
{
	
	private const int JASMINE = 30134;
	private const int ROSELYN = 30355;
	private const int HARNE = 30144;
	
	
	private const int ROSELYNS_NOTE = 7573;
	private const int SCROLL_OF_ESCAPE_GIRAN = 7559;
	private const int MARK_OF_TRAVELER = 7570;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00008_AnAdventureBegins()
	{
		Id=8;
		addStartNpc(JASMINE);
		addTalkId(JASMINE, ROSELYN, HARNE);
		registerQuestItems(ROSELYNS_NOTE);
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
			case "30134-03.htm":
			{
				if (!qs.isCreated() || (player.getRace() != Race.DARK_ELF) || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "30134-06.html":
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
			case "30355-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				giveItems(player, ROSELYNS_NOTE, 1);
				break;
			}
			case "30144-02.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				if (!hasQuestItems(player, ROSELYNS_NOTE))
				{
					return "30144-03.html";
				}
				
				takeItems(player, ROSELYNS_NOTE, -1);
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
			case JASMINE:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = ((player.getRace() == Race.DARK_ELF) && (player.getLevel() >= MIN_LEVEL)) ? "30134-02.htm" : "30134-01.html";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "30134-04.html";
						}
						else if (qs.isCond(3))
						{
							htmltext = "30134-05.html";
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
			case ROSELYN:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						htmltext = "30355-01.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "30355-03.html";
					}
				}
				break;
			}
			case HARNE:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(2) && hasQuestItems(player, ROSELYNS_NOTE))
					{
						htmltext = "30144-01.html";
					}
					else if (qs.isCond(3))
					{
						htmltext = "30144-04.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
