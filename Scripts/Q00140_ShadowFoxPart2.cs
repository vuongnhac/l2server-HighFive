#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00140_ShadowFoxPart2 : Quest
{
	
	private const int KLUCK = 30895;
	private const int XENOVIA = 30912;
	
	
	private const int DARK_CRYSTAL = 10347;
	private const int DARK_OXYDE = 10348;
	private const int CRYPTOGRAM_OF_THE_GODDESS_SWORD = 10349;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00140_ShadowFoxPart2()
 {
		MOBS.Add(20789, 45); 
		MOBS.Add(20790, 58); 
		MOBS.Add(20791, 100); 
		MOBS.Add(20792, 92); 
	}
	
	
	private const int MIN_LEVEL = 37;
	private const int MAX_REWARD_LEVEL = 42;
	private const int CHANCE = 8;
	private const int CRYSTAL_COUNT = 5;
	private const int OXYDE_COUNT = 2;
	
	public Q00140_ShadowFoxPart2()
	{
		Id=140;
		addStartNpc(KLUCK);
		addTalkId(KLUCK, XENOVIA);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(DARK_CRYSTAL, DARK_OXYDE, CRYPTOGRAM_OF_THE_GODDESS_SWORD);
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
			case "30895-05.html":
			case "30895-06.html":
			case "30912-03.html":
			case "30912-04.html":
			case "30912-05.html":
			case "30912-08.html":
			case "30895-10.html":
			{
				htmltext = evt;
				break;
			}
			case "30895-03.htm":
			{
				QuestState qst = player.getQuestState("Q00139_ShadowFoxPart1");
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (qst != null) && qst.isCompleted())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30895-07.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30912-06.html":
			{
				if (qs.isCond(2))
				{
					qs.set("talk", "1");
					htmltext = evt;
				}
				break;
			}
			case "30912-09.html":
			{
				if (qs.isCond(2))
				{
					qs.unset("talk");
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30912-14.html":
			{
				if (qs.isCond(3) && (getQuestItemsCount(player, DARK_CRYSTAL) >= CRYSTAL_COUNT))
				{
					if (getRandom(10) <= CHANCE)
					{
						if (getQuestItemsCount(player, DARK_OXYDE) < OXYDE_COUNT)
						{
							giveItems(player, DARK_OXYDE, 1);
							takeItems(player, DARK_CRYSTAL, 5);
							htmltext = "30912-12.html";
							break;
						}
						
						giveItems(player, CRYPTOGRAM_OF_THE_GODDESS_SWORD, 1);
						takeItems(player, DARK_CRYSTAL, -1);
						takeItems(player, DARK_OXYDE, -1);
						qs.setCond(4, true);
						htmltext = "30912-13.html";
						break;
					}
					
					takeItems(player, DARK_CRYSTAL, 5);
					htmltext = evt;
				}
				break;
			}
			case "30895-11.html":
			{
				if (qs.isCond(4) && qs.isSet("talk"))
				{
					giveAdena(player, 18775, true);
					if (player.getLevel() <= MAX_REWARD_LEVEL)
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
			case KLUCK:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						QuestState qst = player.getQuestState("Q00139_ShadowFoxPart1");
						htmltext = (player.getLevel() >= MIN_LEVEL) ? ((qst != null) && qst.isCompleted()) ? "30895-01.htm" : "30895-00.htm" : "30895-02.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30895-04.html";
								break;
							}
							case 2:
							case 3:
							{
								htmltext = "30895-08.html";
								break;
							}
							case 4:
							{
								if (qs.isSet("talk"))
								{
									htmltext = "30895-10.html";
								}
								else
								{
									takeItems(player, CRYPTOGRAM_OF_THE_GODDESS_SWORD, -1);
									qs.set("talk", "1");
									htmltext = "30895-09.html";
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
			case XENOVIA:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30912-01.html";
							break;
						}
						case 2:
						{
							htmltext = qs.isSet("talk") ? "30912-07.html" : "30912-02.html";
							break;
						}
						case 3:
						{
							htmltext = (getQuestItemsCount(player, DARK_CRYSTAL) >= CRYSTAL_COUNT) ? "30912-11.html" : "30912-10.html";
							break;
						}
						case 4:
						{
							htmltext = "30912-15.html";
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
		
		if (getRandom(100) < MOBS[npc.getId()])
		{
			giveItems(member, DARK_CRYSTAL, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
