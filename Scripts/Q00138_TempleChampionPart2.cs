#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00138_TempleChampionPart2 : Quest
{
	
	private const int SYLVAIN = 30070;
	private const int PUPINA = 30118;
	private const int ANGUS = 30474;
	private const int SLA = 30666;
	private static readonly int[] MOBS =
	{
		20176, 
		20550, 
		20551, 
		20552, 
	};
	
	
	private const int TEMPLE_MANIFESTO = 10341;
	private const int RELICS_OF_THE_DARK_ELF_TRAINEE = 10342;
	private const int ANGUS_RECOMMENDATION = 10343;
	private const int PUPINAS_RECOMMENDATION = 10344;
	
	public Q00138_TempleChampionPart2()
	{
		Id=138;
		addStartNpc(SYLVAIN);
		addTalkId(SYLVAIN, PUPINA, ANGUS, SLA);
		addKillId(MOBS);
		registerQuestItems(TEMPLE_MANIFESTO, RELICS_OF_THE_DARK_ELF_TRAINEE, ANGUS_RECOMMENDATION, PUPINAS_RECOMMENDATION);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "30118-02.html":
			case "30118-03.html":
			case "30118-04.html":
			case "30118-05.html":
			case "30666-04.html":
			case "30666-05.html":
			case "30666-06.html":
			case "30666-07.html":
			{
				htmltext = evt;
				break;
			}
			case "30070-02.htm":
			{
				QuestState qst = player.getQuestState("Q00137_TempleChampionPart1");
				if (qs.isCreated() && (player.getLevel() >= 36) && (qst != null) && qst.isCompleted())
				{
					qs.startQuest();
					giveItems(player, TEMPLE_MANIFESTO, 1);
					htmltext = evt;
				}
				break;
			}
			case "30070-05.html":
			{
				if (qs.isCond(7))
				{
					giveAdena(player, 84593, true);
					if (player.getLevel() < 42)
					{
						addExpAndSp(player, 187062, 11307);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "30070-03.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30118-06.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30118-09.html":
			{
				if (qs.isCond(5))
				{
					qs.setCond(6, true);
					giveItems(player, PUPINAS_RECOMMENDATION, 1);
					htmltext = evt;
				}
				break;
			}
			case "30474-02.html":
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "30666-02.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, PUPINAS_RECOMMENDATION))
				{
					qs.set("talk", "1");
					takeItems(player, PUPINAS_RECOMMENDATION, -1);
					htmltext = evt;
				}
				break;
			}
			case "30666-03.html":
			{
				if (qs.isCond(6) && (qs.getInt("talk") == 1) && hasQuestItems(player, TEMPLE_MANIFESTO))
				{
					qs.set("talk", "2");
					takeItems(player, TEMPLE_MANIFESTO, -1);
					htmltext = evt;
				}
				break;
			}
			case "30666-08.html":
			{
				if (qs.isCond(6) && (qs.getInt("talk") == 2))
				{
					qs.setCond(7, true);
					qs.unset("talk");
					htmltext = evt;
				}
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
			case SYLVAIN:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "30070-02.htm";
						break;
					}
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					{
						htmltext = "30070-03.html";
						break;
					}
					case 7:
					{
						htmltext = "30070-04.html";
						break;
					}
					default:
					{
						if (qs.isCompleted())
						{
							return getAlreadyCompletedMsg(player);
						}
						
						QuestState qst = player.getQuestState("Q00137_TempleChampionPart1");
						htmltext = (player.getLevel() >= 36) ? ((qst != null) && qst.isCompleted()) ? "30070-01.htm" : "30070-00a.htm" : "30070-00.htm";
						break;
					}
				}
				break;
			}
			case PUPINA:
			{
				switch (qs.getCond())
				{
					case 2:
					{
						htmltext = "30118-01.html";
						break;
					}
					case 3:
					case 4:
					{
						htmltext = "30118-07.html";
						break;
					}
					case 5:
					{
						htmltext = "30118-08.html";
						if (hasQuestItems(player, ANGUS_RECOMMENDATION))
						{
							takeItems(player, ANGUS_RECOMMENDATION, -1);
						}
						break;
					}
					case 6:
					{
						htmltext = "30118-10.html";
						break;
					}
				}
				break;
			}
			case ANGUS:
			{
				switch (qs.getCond())
				{
					case 3:
					{
						htmltext = "30474-01.html";
						break;
					}
					case 4:
					{
						if (getQuestItemsCount(player, RELICS_OF_THE_DARK_ELF_TRAINEE) >= 10)
						{
							takeItems(player, RELICS_OF_THE_DARK_ELF_TRAINEE, -1);
							giveItems(player, ANGUS_RECOMMENDATION, 1);
							qs.setCond(5, true);
							htmltext = "30474-04.html";
						}
						else
						{
							htmltext = "30474-03.html";
						}
						break;
					}
					case 5:
					{
						htmltext = "30474-05.html";
						break;
					}
				}
				break;
			}
			case SLA:
			{
				switch (qs.getCond())
				{
					case 6:
					{
						switch (qs.getInt("talk"))
						{
							case 1:
							{
								htmltext = "30666-02.html";
								break;
							}
							case 2:
							{
								htmltext = "30666-03.html";
								break;
							}
							default:
							{
								htmltext = "30666-01.html";
								break;
							}
						}
						break;
					}
					case 7:
					{
						htmltext = "30666-09.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isStarted() && qs.isCond(4) && (getQuestItemsCount(player, RELICS_OF_THE_DARK_ELF_TRAINEE) < 10))
		{
			giveItems(player, RELICS_OF_THE_DARK_ELF_TRAINEE, 1);
			if (getQuestItemsCount(player, RELICS_OF_THE_DARK_ELF_TRAINEE) >= 10)
			{
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
			}
			else
			{
				player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
