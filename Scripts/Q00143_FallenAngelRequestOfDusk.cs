#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00143_FallenAngelRequestOfDusk : Quest
{
	
	private const int TOBIAS = 30297;
	private const int CASIAN = 30612;
	private const int NATOOLS = 30894;
	private const int ROCK = 32368;
	private const int ANGEL = 32369;
	
	
	private const int SEALED_PROPHECY_PATH_OF_THE_GOD = 10354;
	private const int PROPHECY_PATH_OF_THE_GOD = 10355;
	private const int EMPTY_SOUND_CRYSTAL = 10356;
	private const int ANGEL_MEDICINE = 10357;
	private const int ANGELS_MESSAGE = 10358;
	
	
	private const int MAX_REWARD_LEVEL = 43;
	private bool isAngelSpawned = false;
	
	public Q00143_FallenAngelRequestOfDusk()
	{
		Id=143;
		addTalkId(NATOOLS, TOBIAS, CASIAN, ROCK, ANGEL);
		registerQuestItems(SEALED_PROPHECY_PATH_OF_THE_GOD, PROPHECY_PATH_OF_THE_GOD, EMPTY_SOUND_CRYSTAL, ANGEL_MEDICINE, ANGELS_MESSAGE);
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
			case "30297-04.html":
			case "30612-05.html":
			case "30612-06.html":
			case "30612-07.html":
			case "30612-08.html":
			case "32369-04.html":
			case "32369-05.html":
			case "32369-07.html":
			case "32369-08.html":
			case "32369-09.html":
			case "32369-10.html":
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
					qs.setCond(2, true);
					giveItems(player, SEALED_PROPHECY_PATH_OF_THE_GOD, 1);
					htmltext = evt;
				}
				break;
			}
			case "30297-03.html":
			{
				if (qs.isCond(2))
				{
					takeItems(player, SEALED_PROPHECY_PATH_OF_THE_GOD, -1);
					qs.set("talk", "1");
					htmltext = evt;
				}
				break;
			}
			case "30297-05.html":
			{
				if (qs.isCond(2))
				{
					qs.unset("talk");
					qs.setCond(3, true);
					giveItems(player, PROPHECY_PATH_OF_THE_GOD, 1);
					giveItems(player, EMPTY_SOUND_CRYSTAL, 1);
					htmltext = evt;
				}
				break;
			}
			case "30612-03.html":
			{
				if (qs.isCond(3))
				{
					takeItems(player, PROPHECY_PATH_OF_THE_GOD, -1);
					qs.set("talk", "1");
					htmltext = evt;
				}
				break;
			}
			case "30612-09.html":
			{
				if (qs.isCond(3))
				{
					qs.unset("talk");
					qs.setCond(4, true);
					giveItems(player, ANGEL_MEDICINE, 1);
					htmltext = evt;
				}
				break;
			}
			case "32368-04.html":
			{
				if (qs.isCond(4))
				{
					if (isAngelSpawned)
					{
						htmltext = "32368-03.html";
						break;
					}
					
					addSpawn(ANGEL, npc.getX() + 100, npc.getY() + 100, npc.getZ(), 0, false, 120000);
					startScriptTimer("despawn", 120000, player);
					isAngelSpawned = true;
					htmltext = evt;
				}
				break;
			}
			case "32369-03.html":
			{
				if (qs.isCond(4))
				{
					takeItems(player, ANGEL_MEDICINE, -1);
					qs.set("talk", "1");
					htmltext = evt;
				}
				break;
			}
			case "32369-06.html":
			{
				if (qs.isCond(4) && (qs.getInt("talk") == 1))
				{
					qs.set("talk", "2");
					htmltext = evt;
				}
				break;
			}
			case "32369-11.html":
			{
				if (qs.isCond(4) && (qs.getInt("talk") == 2))
				{
					qs.unset("talk");
					takeItems(player, EMPTY_SOUND_CRYSTAL, -1);
					giveItems(player, ANGELS_MESSAGE, 1);
					qs.setCond(5, true);
					npc.deleteMe();
					isAngelSpawned = false;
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
			case TOBIAS:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30297-01.html";
							break;
						}
						case 2:
						{
							htmltext = qs.isSet("talk") ? "30297-04.html" : "30297-02.html";
							break;
						}
						case 3:
						case 4:
						{
							htmltext = "30297-06.html";
							break;
						}
						case 5:
						{
							giveAdena(player, 89046, true);
							if (player.getLevel() <= MAX_REWARD_LEVEL)
							{
								addExpAndSp(player, 223036, 13901);
							}
							
							qs.exitQuest(false, true);
							htmltext = "30297-07.html";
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
							htmltext = qs.isSet("talk") ? "30612-04.html" : "30612-02.html";
							break;
						}
						default:
						{
							htmltext = "30612-10.html";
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
						case 1:
						case 2:
						case 3:
						{
							htmltext = "32368-01.html";
							break;
						}
						case 4:
						{
							htmltext = "32368-02.html";
							break;
						}
						case 5:
						{
							htmltext = "32368-05.html";
							break;
						}
					}
				}
				break;
			}
			case ANGEL:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						case 3:
						{
							htmltext = "32369-01.html";
							break;
						}
						case 4:
						{
							int talk = qs.getInt("talk");
							if (talk == 1)
							{
								htmltext = "32369-04.html";
							}
							else if (talk == 2)
							{
								htmltext = "32369-07.html";
							}
							else
							{
								htmltext = "32369-02.html";
							}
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
