#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00141_ShadowFoxPart3 : Quest
{
	
	private const int NATOOLS = 30894;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00141_ShadowFoxPart3()
 {
		MOBS.Add(20135, 53); 
		MOBS.Add(20791, 100); 
		MOBS.Add(20792, 92); 
	}
	
	
	private const int PREDECESSORS_REPORT = 10350;
	
	
	private const int MIN_LEVEL = 37;
	private const int MAX_REWARD_LEVEL = 42;
	private const int REPORT_COUNT = 30;
	
	public Q00141_ShadowFoxPart3()
	{
		Id=141;
		addStartNpc(NATOOLS);
		addTalkId(NATOOLS);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(PREDECESSORS_REPORT);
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
			case "30894-05.html":
			case "30894-10.html":
			case "30894-11.html":
			case "30894-12.html":
			case "30894-13.html":
			case "30894-14.html":
			case "30894-16.html":
			case "30894-17.html":
			case "30894-19.html":
			case "30894-20.html":
			{
				htmltext = evt;
				break;
			}
			case "30894-03.htm":
			{
				QuestState qst = player.getQuestState("Q00140_ShadowFoxPart2");
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (qst != null) && qst.isCompleted())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30894-06.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30894-15.html":
			{
				if (qs.isCond(3))
				{
					qs.set("talk", "2");
					htmltext = evt;
				}
				break;
			}
			case "30894-18.html":
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
					qs.unset("talk");
					htmltext = evt;
				}
				break;
			}
			case "30894-21.html":
			{
				if (qs.isCond(4))
				{
					giveAdena(player, 88888, true);
					if (player.getLevel() <= MAX_REWARD_LEVEL)
					{
						addExpAndSp(player, 278005, 17058);
					}
					
					qs.exitQuest(false, true);
					
					Quest q = Quest.All.FirstOrDefault(script=>script.Name=="Q00998_FallenAngelSelect");
					if (q != null)
					{
						q.getQuestState(player,true).setState(Phase.STARTED);
					}
					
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
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				QuestState qst = player.getQuestState("Q00140_ShadowFoxPart2");
				htmltext = (player.getLevel() >= MIN_LEVEL) ? ((qst != null) && qst.isCompleted()) ? "30894-01.htm" : "30894-00.html" : "30894-02.htm";
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "30894-04.html";
						break;
					}
					case 2:
					{
						htmltext = "30894-07.html";
						break;
					}
					case 3:
					{
						int talk = qs.getInt("talk");
						if (talk == 1)
						{
							htmltext = "30894-09.html";
						}
						else if (talk == 2)
						{
							htmltext = "30894-16.html";
						}
						else
						{
							htmltext = "30894-08.html";
							takeItems(player, PREDECESSORS_REPORT, -1);
							qs.set("talk", "1");
						}
						break;
					}
					case 4:
					{
						htmltext = "30894-19.html";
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
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Player member = getRandomPartyMember(player, 2);
		if (member == null)
		{
			return;
		}
		
		if (getRandom(100) < MOBS[npc.getId()])
		{
			giveItems(member, PREDECESSORS_REPORT, 1);
			if (getQuestItemsCount(member, PREDECESSORS_REPORT) >= REPORT_COUNT)
			{
				getQuestState(member, false).setCond(3, true);
			}
			else
			{
				member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
