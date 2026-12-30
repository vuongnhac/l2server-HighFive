#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00006_StepIntoTheFuture : Quest
{
	
	private const int ROXXY = 30006;
	private const int BAULRO = 30033;
	private const int SIR_COLLIN = 30311;
	
	
	private const int BAULRO_LETTER = 7571;
	private const int SCROLL_OF_ESCAPE_GIRAN = 7559;
	private const int MARK_OF_TRAVELER = 7570;
	
	
	private const int MIN_LEVEL = 3;
	
	public Q00006_StepIntoTheFuture()
	{
		Id=6;
		addStartNpc(ROXXY);
		addTalkId(ROXXY, BAULRO, SIR_COLLIN);
		registerQuestItems(BAULRO_LETTER);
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
			case "30006-03.htm":
			{
				if (!qs.isCreated() || (player.getRace() != Race.HUMAN) || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "30006-06.html":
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
			case "30033-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				giveItems(player, BAULRO_LETTER, 1);
				break;
			}
			case "30311-02.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				if (!hasQuestItems(player, BAULRO_LETTER))
				{
					return "30311-03.html";
				}
				
				takeItems(player, BAULRO_LETTER, -1);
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
			case ROXXY:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = ((player.getRace() == Race.HUMAN) && (player.getLevel() >= MIN_LEVEL)) ? "30006-02.htm" : "30006-01.html";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "30006-04.html";
						}
						else if (qs.isCond(3))
						{
							htmltext = "30006-05.html";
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
			case BAULRO:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						htmltext = "30033-01.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "30033-03.html";
					}
				}
				break;
			}
			case SIR_COLLIN:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(2))
					{
						htmltext = "30311-01.html";
					}
					else if (qs.isCond(3))
					{
						htmltext = "30311-04.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
