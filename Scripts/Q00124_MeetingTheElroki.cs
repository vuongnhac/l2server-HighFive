#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00124_MeetingTheElroki : Quest
{
	
	private const int MARQUEZ = 32113;
	private const int MUSHIKA = 32114;
	private const int ASAMAH = 32115;
	private const int KARAKAWEI = 32117;
	private const int MANTARASA = 32118;
	
	
	private const int MANTARASA_EGG = 8778;
	
	public Q00124_MeetingTheElroki()
	{
		Id=124;
		addStartNpc(MARQUEZ);
		addTalkId(MARQUEZ, MUSHIKA, ASAMAH, KARAKAWEI, MANTARASA);
		registerQuestItems(MANTARASA_EGG);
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
			case "32113-02.htm":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				break;
			}
			case "32113-03.html":
			{
				if (!qs.isCreated() || (player.getLevel() < 75))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "32113-04.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				break;
			}
			case "32114-04.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				qs.setCond(3, true);
				break;
			}
			case "32115-03.html":
			case "32115-04.html":
			case "32115-05.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				break;
			}
			case "32115-06.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				qs.setCond(4, true);
				break;
			}
			case "32117-03.html":
			case "32117-04.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				break;
			}
			case "32117-05.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				qs.setCond(5, true);
				break;
			}
			case "32118-04.html":
			{
				if (!qs.isCond(5))
				{
					return null;
				}
				
				giveItems(player, MANTARASA_EGG, 1);
				qs.setCond(6, true);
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
			case MARQUEZ:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() < 75) ? "32113-01a.htm" : "32113-01.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "32113-05.html";
								break;
							}
							case 2:
							{
								htmltext = "32113-06.html";
								break;
							}
							case 3:
							case 4:
							case 5:
							{
								htmltext = "32113-07.html";
								break;
							}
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
			case MUSHIKA:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "32114-01.html";
							break;
						}
						case 2:
						{
							htmltext = "32114-02.html";
							break;
						}
						default:
						{
							htmltext = "32114-03.html";
							break;
						}
					}
					break;
				}
				break;
			}
			case ASAMAH:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						{
							htmltext = "32115-01.html";
							break;
						}
						case 3:
						{
							htmltext = "32115-02.html";
							break;
						}
						case 4:
						{
							htmltext = "32115-07.html";
							break;
						}
						case 5:
						{
							htmltext = "32115-08.html";
							break;
						}
						case 6:
						{
							if (hasQuestItems(player, MANTARASA_EGG))
							{
								htmltext = "32115-09.html";
								giveAdena(player, 100013, true);
								addExpAndSp(player, 301922, 30294);
								qs.exitQuest(false, true);
							}
							break;
						}
					}
				}
				break;
			}
			case KARAKAWEI:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						case 3:
						{
							htmltext = "32117-01.html";
							break;
						}
						case 4:
						{
							htmltext = "32117-02.html";
							break;
						}
						case 5:
						{
							htmltext = "32117-07.html";
							break;
						}
						case 6:
						{
							htmltext = "32117-06.html";
							break;
						}
					}
				}
				break;
			}
			case MANTARASA:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						case 3:
						case 4:
						{
							htmltext = "32118-01.html";
							break;
						}
						case 5:
						{
							htmltext = "32118-03.html";
							break;
						}
						case 6:
						{
							htmltext = "32118-02.html";
							break;
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
