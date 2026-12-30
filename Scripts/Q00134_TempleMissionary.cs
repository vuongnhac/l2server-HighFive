#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00134_TempleMissionary : Quest
{
	
	private const int GLYVKA = 30067;
	private const int ROUKE = 31418;
	
	
	private const int GIANTS_EXPERIMENTAL_TOOL_FRAGMENT = 10335;
	private const int GIANTS_EXPERIMENTAL_TOOL = 10336;
	private const int GIANTS_TECHNOLOGY_REPORT = 10337;
	private const int ROUKES_REPOT = 10338;
	private const int BADGE_TEMPLE_MISSIONARY = 10339;
	
	
	private const int CRUMA_MARSHLANDS_TRAITOR = 27339;
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00134_TempleMissionary()
 {
		MOBS.Add(20157, 78); 
		MOBS.Add(20229, 75); 
		MOBS.Add(20230, 86); 
		MOBS.Add(20231, 83); 
		MOBS.Add(20232, 81); 
		MOBS.Add(20233, 95); 
		MOBS.Add(20234, 96); 
	}
	
	
	private const int MIN_LEVEL = 35;
	private const int MAX_REWARD_LEVEL = 41;
	private const int FRAGMENT_COUNT = 10;
	private const int REPORT_COUNT = 3;
	
	public Q00134_TempleMissionary()
	{
		Id=134;
		addStartNpc(GLYVKA);
		addTalkId(GLYVKA, ROUKE);
		addKillId(CRUMA_MARSHLANDS_TRAITOR);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(GIANTS_EXPERIMENTAL_TOOL_FRAGMENT, GIANTS_EXPERIMENTAL_TOOL, GIANTS_TECHNOLOGY_REPORT, ROUKES_REPOT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "30067-05.html":
			case "30067-09.html":
			case "31418-07.html":
			{
				htmltext = evt;
				break;
			}
			case "30067-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30067-06.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "31418-03.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "31418-08.html":
			{
				if (qs.isCond(4))
				{
					qs.setCond(5, true);
					giveItems(player, ROUKES_REPOT, 1);
					qs.unset("talk");
					htmltext = evt;
				}
				break;
			}
			case "30067-10.html":
			{
				if (qs.isCond(5))
				{
					giveItems(player, BADGE_TEMPLE_MISSIONARY, 1);
					giveAdena(player, 15100, true);
					if (player.getLevel() < MAX_REWARD_LEVEL)
					{
						addExpAndSp(player, 30000, 2000);
					}
					
					qs.exitQuest(false, true);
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
			case GLYVKA:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30067-01.htm" : "30067-02.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30067-04.html";
								break;
							}
							case 2:
							case 3:
							case 4:
							{
								htmltext = "30067-07.html";
								break;
							}
							case 5:
							{
								if (qs.isSet("talk"))
								{
									htmltext = "30067-09.html";
								}
								else
								{
									takeItems(player, ROUKES_REPOT, -1);
									qs.set("talk", "1");
									htmltext = "30067-08.html";
								}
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
			case ROUKE:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "31418-01.html";
							break;
						}
						case 2:
						{
							htmltext = "31418-02.html";
							break;
						}
						case 3:
						{
							long fragmentCount = getQuestItemsCount(player, GIANTS_EXPERIMENTAL_TOOL_FRAGMENT);
							if ((fragmentCount < FRAGMENT_COUNT) && (getQuestItemsCount(player, GIANTS_TECHNOLOGY_REPORT) < REPORT_COUNT))
							{
								htmltext = "31418-04.html";
							}
							else if (fragmentCount >= FRAGMENT_COUNT)
							{
								int count = (int) (fragmentCount / 10);
								takeItems(player, GIANTS_EXPERIMENTAL_TOOL_FRAGMENT, count * 10);
								giveItems(player, GIANTS_EXPERIMENTAL_TOOL, count);
								htmltext = "31418-05.html";
							}
							break;
						}
						case 4:
						{
							if (qs.isSet("talk"))
							{
								htmltext = "31418-07.html";
							}
							else if (getQuestItemsCount(player, GIANTS_TECHNOLOGY_REPORT) >= REPORT_COUNT)
							{
								takeItems(player, GIANTS_EXPERIMENTAL_TOOL_FRAGMENT, -1);
								takeItems(player, GIANTS_EXPERIMENTAL_TOOL, -1);
								takeItems(player, GIANTS_TECHNOLOGY_REPORT, -1);
								qs.set("talk", "1");
								htmltext = "31418-06.html";
							}
							break;
						}
						case 5:
						{
							htmltext = "31418-09.html";
							break;
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 3);
		if (member == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		if (npcId == CRUMA_MARSHLANDS_TRAITOR)
		{
			giveItems(member, GIANTS_TECHNOLOGY_REPORT, 1);
			if (getQuestItemsCount(member, GIANTS_TECHNOLOGY_REPORT) >= REPORT_COUNT)
			{
				getQuestState(member, false).setCond(4, true);
			}
			else
			{
				member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
		else if (hasQuestItems(member, GIANTS_EXPERIMENTAL_TOOL))
		{
			takeItems(member, GIANTS_EXPERIMENTAL_TOOL, 1);
			if (getRandom(100) != 0)
			{
				addSpawn(CRUMA_MARSHLANDS_TRAITOR, npc.getX() + 20, npc.getY() + 20, npc.getZ(), npc.getHeading(), false, 60000);
			}
		}
		else if (getRandom(100) < MOBS[npcId])
		{
			giveItems(member, GIANTS_EXPERIMENTAL_TOOL_FRAGMENT, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
