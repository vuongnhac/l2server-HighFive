#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00142_FallenAngelRequestOfDawn : Quest
{
	
	private const int RAYMOND = 30289;
	private const int CASIAN = 30612;
	private const int NATOOLS = 30894;
	private const int ROCK = 32368;
	
	
	private const int FALLEN_ANGEL = 27338;
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00142_FallenAngelRequestOfDawn()
 {
		MOBS.Add(20079, 338); 
		MOBS.Add(20080, 363); 
		MOBS.Add(20081, 611); 
		MOBS.Add(20082, 371); 
		MOBS.Add(20084, 421); 
		MOBS.Add(20086, 371); 
		MOBS.Add(20087, 900); 
		MOBS.Add(20088, 1000); 
		MOBS.Add(20089, 431); 
		MOBS.Add(20090, 917); 
	}
	
	
	private const int CRYPTOGRAM_OF_THE_ANGEL_SEARCH = 10351;
	private const int PROPHECY_FRAGMENT = 10352;
	private const int FALLEN_ANGEL_BLOOD = 10353;
	
	
	private const int MAX_REWARD_LEVEL = 43;
	private const int FRAGMENT_COUNT = 30;
	private bool isAngelSpawned = false;
	
	public Q00142_FallenAngelRequestOfDawn()
	{
		Id=142;
		addTalkId(NATOOLS, RAYMOND, CASIAN, ROCK);
		addKillId(MOBS.Keys.ToArray());
		addKillId(FALLEN_ANGEL);
		registerQuestItems(CRYPTOGRAM_OF_THE_ANGEL_SEARCH, PROPHECY_FRAGMENT, FALLEN_ANGEL_BLOOD);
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
			case "30894-02.html":
			case "30289-03.html":
			case "30289-04.html":
			case "30612-03.html":
			case "30612-04.html":
			case "30612-06.html":
			case "30612-07.html":
			{
				htmltext = evt;
				break;
			}
			case "30894-01.html":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30894-03.html":
			{
				if (qs.isCond(1))
				{
					giveItems(player, CRYPTOGRAM_OF_THE_ANGEL_SEARCH, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30289-05.html":
			{
				if (qs.isCond(2))
				{
					qs.unset("talk");
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30612-05.html":
			{
				if (qs.isCond(3))
				{
					qs.set("talk", "2");
					htmltext = evt;
				}
				break;
			}
			case "30612-08.html":
			{
				if (qs.isCond(3))
				{
					qs.unset("talk");
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "32368-04.html":
			{
				if (qs.isCond(5))
				{
					if (isAngelSpawned)
					{
						htmltext = "32368-03.html";
						break;
					}
					
					addSpawn(FALLEN_ANGEL, npc.getX() + 100, npc.getY() + 100, npc.getZ(), 0, false, 120000);
					isAngelSpawned = true;
					startScriptTimer("despawn", 120000, player);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "despawn":
			{
				if (isAngelSpawned)
				{
					isAngelSpawned = false;
				}
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case NATOOLS:
			{
				switch (qs.getState())
				{
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30894-01.html";
								break;
							}
							default:
							{
								htmltext = "30894-04.html";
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
			case RAYMOND:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30289-01.html";
							break;
						}
						case 2:
						{
							if (qs.isSet("talk"))
							{
								htmltext = "30289-03.html";
							}
							else
							{
								takeItems(player, CRYPTOGRAM_OF_THE_ANGEL_SEARCH, -1);
								qs.set("talk", "1");
								htmltext = "30289-02.html";
							}
							break;
						}
						case 3:
						case 4:
						case 5:
						{
							htmltext = "30289-06.html";
							break;
						}
						case 6:
						{
							giveAdena(player, 92676, true);
							if (player.getLevel() <= MAX_REWARD_LEVEL)
							{
								addExpAndSp(player, 223036, 13901);
							}
							
							qs.exitQuest(false, true);
							htmltext = "30289-07.html";
							break;
						}
					}
				}
				break;
			}
			case CASIAN:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						{
							htmltext = "30612-01.html";
							break;
						}
						case 3:
						{
							int talk = qs.getInt("talk");
							if (talk == 1)
							{
								htmltext = "30612-03.html";
							}
							else if (talk == 2)
							{
								htmltext = "30612-06.html";
							}
							else
							{
								htmltext = "30612-02.html";
								qs.set("talk", "1");
							}
							break;
						}
						case 4:
						case 5:
						case 6:
						{
							htmltext = "30612-09.html";
							break;
						}
					}
				}
				break;
			}
			case ROCK:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 5:
						{
							htmltext = "32368-02.html";
							break;
						}
						case 6:
						{
							htmltext = "32368-05.html";
							break;
						}
						default:
						{
							htmltext = "32368-01.html";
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
		int npcId = npc.getId();
		QuestState qs;
		if (npcId == FALLEN_ANGEL)
		{
			qs = getQuestState(player, false);
			if (qs.isCond(5))
			{
				giveItems(player, FALLEN_ANGEL_BLOOD, 1);
				qs.setCond(6, true);
				isAngelSpawned = false;
			}
		}
		else
		{
			Player member = getRandomPartyMember(player, 4);
			if (member != null)
			{
				qs = getQuestState(member, false);
				if (getRandom(1000) < MOBS[npcId])
				{
					giveItems(member, PROPHECY_FRAGMENT, 1);
					if (getQuestItemsCount(member, PROPHECY_FRAGMENT) >= FRAGMENT_COUNT)
					{
						takeItems(member, PROPHECY_FRAGMENT, -1);
						qs.setCond(5, true);
					}
					else
					{
						member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
					}
				}
			}
		}
	}
}
