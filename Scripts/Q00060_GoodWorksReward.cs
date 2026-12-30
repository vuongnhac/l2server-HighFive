#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00060_GoodWorksReward : Quest
{
	
	private const int GROCER_HELVERIA = 30081;
	private const int BLACK_MARKETEER_OF_MAMMON = 31092;
	private const int BLUEPRINT_SELLER_DAEGER = 31435;
	private const int MARK = 32487;
	
	
	private const int BLOODY_CLOTH_FRAGMENT = 10867;
	private const int HELVETIAS_ANTIDOTE = 10868;
	
	
	private const int MARK_OF_CHALLENGER = 2627;
	private const int MARK_OF_DUTY = 2633;
	private const int MARK_OF_SEEKER = 2673;
	private const int MARK_OF_SCHOLAR = 2674;
	private const int MARK_OF_PILGRIM = 2721;
	private const int MARK_OF_TRUST = 2734;
	private const int MARK_OF_DUELIST = 2762;
	private const int MARK_OF_SEARCHER = 2809;
	private const int MARK_OF_HEALER = 2820;
	private const int MARK_OF_REFORMER = 2821;
	private const int MARK_OF_MAGUS = 2840;
	private const int MARK_OF_MAESTRO = 2867;
	private const int MARK_OF_WARSPIRIT = 2879;
	private const int MARK_OF_GUILDSMAN = 3119;
	private const int MARK_OF_LIFE = 3140;
	private const int MARK_OF_FATE = 3172;
	private const int MARK_OF_GLORY = 3203;
	private const int MARK_OF_PROSPERITY = 3238;
	private const int MARK_OF_CHAMPION = 3276;
	private const int MARK_OF_SAGITTARIUS = 3293;
	private const int MARK_OF_WITCHCRAFT = 3307;
	private const int MARK_OF_SUMMONER = 3336;
	private const int MARK_OF_LORD = 3390;
	
	
	private const int PURSUER = 27340;
	
	
	private const int MIN_LEVEL = 39;
	private const int ONE_MILLION = 1000000;
	private const int TWO_MILLION = 2000000;
	private const int THREE_MILLION = 3000000;
	
	public Q00060_GoodWorksReward()
	{
		Id=60;
		addStartNpc(BLUEPRINT_SELLER_DAEGER);
		addTalkId(BLUEPRINT_SELLER_DAEGER, GROCER_HELVERIA, BLACK_MARKETEER_OF_MAMMON, MARK);
		addKillId(PURSUER);
		addSpawnId(PURSUER);
		registerQuestItems(BLOODY_CLOTH_FRAGMENT, HELVETIAS_ANTIDOTE);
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
			case "31435-07.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && (player.getRace() != Race.KAMAEL) && player.isInCategory("SECOND_CLASS_GROUP"))
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "31435-02.htm":
			{
				htmltext = evt;
				break;
			}
			case "31435-10.html":
			{
				if (qs.isMemoState(3))
				{
					qs.setMemoState(4);
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "31435-14.html":
			{
				if (qs.isMemoState(8))
				{
					qs.setMemoState(9);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "30081-02.html":
			{
				if (qs.isMemoState(4))
				{
					htmltext = evt;
				}
				break;
			}
			case "30081-03.html":
			{
				if (qs.isMemoState(4))
				{
					takeItems(player, BLOODY_CLOTH_FRAGMENT, -1);
					qs.setMemoState(5);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "30081-05.html":
			{
				int memoState = qs.getMemoState();
				if ((memoState >= 5) && (memoState <= 6))
				{
					if (getQuestItemsCount(player, Inventory.ADENA_ID) >= THREE_MILLION)
					{
						giveItems(player, HELVETIAS_ANTIDOTE, 1);
						takeItems(player, Inventory.ADENA_ID, THREE_MILLION);
						qs.setMemoState(7);
						qs.setCond(7, true);
						htmltext = evt;
					}
					else
					{
						qs.setMemoState(6);
						qs.setCond(6, true);
						htmltext = "30081-06.html";
					}
				}
				break;
			}
			case "30081-07.html":
			{
				if (qs.isMemoState(5))
				{
					qs.setMemoState(6);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "REPLY_1":
			{
				if (qs.isMemoState(10))
				{
					QuestState q211 = player.getQuestState("Q00211_TrialOfTheChallenger");
					QuestState q212 = player.getQuestState("Q00212_TrialOfDuty");
					QuestState q213 = player.getQuestState("Q00213_TrialOfTheSeeker");
					QuestState q214 = player.getQuestState("Q00214_TrialOfTheScholar");
					QuestState q215 = player.getQuestState("Q00215_TrialOfThePilgrim");
					QuestState q216 = player.getQuestState("Q00216_TrialOfTheGuildsman");
					QuestState q217 = player.getQuestState("Q00217_TestimonyOfTrust");
					QuestState q218 = player.getQuestState("Q00218_TestimonyOfLife");
					QuestState q219 = player.getQuestState("Q00219_TestimonyOfFate");
					QuestState q220 = player.getQuestState("Q00220_TestimonyOfGlory");
					QuestState q221 = player.getQuestState("Q00221_TestimonyOfProsperity");
					QuestState q222 = player.getQuestState("Q00222_TestOfTheDuelist");
					QuestState q223 = player.getQuestState("Q00223_TestOfTheChampion");
					QuestState q224 = player.getQuestState("Q00224_TestOfSagittarius");
					QuestState q225 = player.getQuestState("Q00225_TestOfTheSearcher");
					QuestState q226 = player.getQuestState("Q00226_TestOfTheHealer");
					QuestState q227 = player.getQuestState("Q00227_TestOfTheReformer");
					QuestState q228 = player.getQuestState("Q00228_TestOfMagus");
					QuestState q229 = player.getQuestState("Q00229_TestOfWitchcraft");
					QuestState q230 = player.getQuestState("Q00230_TestOfTheSummoner");
					QuestState q231 = player.getQuestState("Q00231_TestOfTheMaestro");
					QuestState q232 = player.getQuestState("Q00232_TestOfTheLord");
					QuestState q233 = player.getQuestState("Q00233_TestOfTheWarSpirit");
					if (((q211 != null) && q211.isCompleted()) || ((q212 != null) && q212.isCompleted()) || ((q213 != null) && q213.isCompleted()) || ((q214 != null) && q214.isCompleted()) || ((q215 != null) && q215.isCompleted()) || ((q216 != null) && q216.isCompleted()))
					{
						if (((q217 != null) && q217.isCompleted()) || ((q218 != null) && q218.isCompleted()) || ((q219 != null) && q219.isCompleted()) || ((q220 != null) && q220.isCompleted()) || ((q221 != null) && q221.isCompleted()))
						{
							if (((q222 != null) && q222.isCompleted()) || ((q223 != null) && q223.isCompleted()) || ((q224 != null) && q224.isCompleted()) || ((q225 != null) && q225.isCompleted()) || ((q226 != null) && q226.isCompleted()) || ((q227 != null) && q227.isCompleted()) || ((q228 != null) && q228.isCompleted()) || ((q229 != null) && q229.isCompleted()) || ((q230 != null) && q230.isCompleted()) || ((q231 != null) && q231.isCompleted()) || ((q232 != null) && q232.isCompleted()) || ((q233 != null) && q233.isCompleted()))
							{
								qs.setMemoStateEx(1, 3);
							}
							else
							{
								qs.setMemoStateEx(1, 2);
							}
						}
						else if (((q222 != null) && q222.isCompleted()) || ((q223 != null) && q223.isCompleted()) || ((q224 != null) && q224.isCompleted()) || ((q225 != null) && q225.isCompleted()) || ((q226 != null) && q226.isCompleted()) || ((q227 != null) && q227.isCompleted()) || ((q228 != null) && q228.isCompleted()) || ((q229 != null) && q229.isCompleted()) || ((q230 != null) && q230.isCompleted()) || ((q231 != null) && q231.isCompleted()) || ((q232 != null) && q232.isCompleted()) || ((q233 != null) && q233.isCompleted()))
						{
							qs.setMemoStateEx(1, 2);
						}
						else
						{
							qs.setMemoStateEx(1, 1);
						}
					}
					else if (((q217 != null) && q217.isCompleted()) || ((q218 != null) && q218.isCompleted()) || ((q219 != null) && q219.isCompleted()) || ((q220 != null) && q220.isCompleted()) || ((q221 != null) && q221.isCompleted()))
					{
						if (((q222 != null) && q222.isCompleted()) || ((q223 != null) && q223.isCompleted()) || ((q224 != null) && q224.isCompleted()) || ((q225 != null) && q225.isCompleted()) || ((q226 != null) && q226.isCompleted()) || ((q227 != null) && q227.isCompleted()) || ((q228 != null) && q228.isCompleted()) || ((q229 != null) && q229.isCompleted()) || ((q230 != null) && q230.isCompleted()) || ((q231 != null) && q231.isCompleted()) || ((q232 != null) && q232.isCompleted()) || ((q233 != null) && q233.isCompleted()))
						{
							qs.setMemoStateEx(1, 2);
						}
						else
						{
							qs.setMemoStateEx(1, 1);
						}
					}
					else if (((q222 != null) && q222.isCompleted()) || ((q223 != null) && q223.isCompleted()) || ((q224 != null) && q224.isCompleted()) || ((q225 != null) && q225.isCompleted()) || ((q226 != null) && q226.isCompleted()) || ((q227 != null) && q227.isCompleted()) || ((q228 != null) && q228.isCompleted()) || ((q229 != null) && q229.isCompleted()) || ((q230 != null) && q230.isCompleted()) || ((q231 != null) && q231.isCompleted()) || ((q232 != null) && q232.isCompleted()) || ((q233 != null) && q233.isCompleted()))
					{
						qs.setMemoStateEx(1, 1);
					}
					
					htmltext = "31092-02.html";
				}
				break;
			}
			case "REPLY_2":
			{
				if (qs.isMemoState(10))
				{
					if (qs.getMemoStateEx(1) >= 3)
					{
						htmltext = "31092-03b.html";
					}
					else if (qs.getMemoStateEx(1) >= 1)
					{
						htmltext = "31092-03.html";
					}
					else
					{
						htmltext = "31092-03a.html";
					}
				}
				break;
			}
			case "REPLY_3":
			{
				if (qs.isMemoState(10))
				{
					if (qs.getMemoStateEx(1) >= 3)
					{
						giveItems(player, Inventory.ADENA_ID, THREE_MILLION);
						htmltext = "31092-04a.html";
					}
					else if (qs.getMemoStateEx(1) == 2)
					{
						giveItems(player, Inventory.ADENA_ID, TWO_MILLION);
						htmltext = "31092-04b.html";
					}
					else if (qs.getMemoStateEx(1) == 1)
					{
						giveItems(player, Inventory.ADENA_ID, ONE_MILLION);
						htmltext = "31092-04b.html";
					}
					
					qs.exitQuest(false, true);
				}
				break;
			}
			case "REPLY_4":
			{
				if (qs.isMemoState(10))
				{
					PlayerClass playerClass = player.getPlayerClass();
					switch (playerClass)
					{
						case PlayerClass.WARRIOR:
						{
							htmltext = "31092-05.html";
							break;
						}
						case PlayerClass.KNIGHT:
						{
							htmltext = "31092-06.html";
							break;
						}
						case PlayerClass.ROGUE:
						{
							htmltext = "31092-07.html";
							break;
						}
						case PlayerClass.WIZARD:
						{
							htmltext = "31092-08.html";
							break;
						}
						case PlayerClass.CLERIC:
						{
							htmltext = "31092-09.html";
							break;
						}
						case PlayerClass.ELVEN_KNIGHT:
						{
							htmltext = "31092-10.html";
							break;
						}
						case PlayerClass.ELVEN_SCOUT:
						{
							htmltext = "31092-11.html";
							break;
						}
						case PlayerClass.ELVEN_WIZARD:
						{
							htmltext = "31092-12.html";
							break;
						}
						case PlayerClass.ORACLE:
						{
							htmltext = "31092-13.html";
							break;
						}
						case PlayerClass.PALUS_KNIGHT:
						{
							htmltext = "31092-14.html";
							break;
						}
						case PlayerClass.ASSASSIN:
						{
							htmltext = "31092-15.html";
							break;
						}
						case PlayerClass.DARK_WIZARD:
						{
							htmltext = "31092-16.html";
							break;
						}
						case PlayerClass.SHILLIEN_ORACLE:
						{
							htmltext = "31092-17.html";
							break;
						}
						case PlayerClass.ORC_RAIDER:
						{
							htmltext = "31092-18.html";
							break;
						}
						case PlayerClass.ORC_MONK:
						{
							htmltext = "31092-19.html";
							break;
						}
						case PlayerClass.ORC_SHAMAN:
						{
							htmltext = "31092-20.html";
							break;
						}
						case PlayerClass.SCAVENGER:
						{
							htmltext = "31092-21.html";
							break;
						}
						case PlayerClass.ARTISAN:
						{
							htmltext = "31092-22.html";
							break;
						}
					}
					
					qs.exitQuest(false, true);
				}
				break; 
			}
			case "REPLY_5":
			{
				if (qs.isCompleted() && player.isInCategory("SECOND_CLASS_GROUP"))
				{
					PlayerClass playerClass = player.getPlayerClass();
					switch (playerClass)
					{
						case PlayerClass.WARRIOR:
						{
							htmltext = "31092-05a.html";
							break;
						}
						case PlayerClass.KNIGHT:
						{
							htmltext = "31092-06a.html";
							break;
						}
						case PlayerClass.ROGUE:
						{
							htmltext = "31092-07a.html";
							break;
						}
						case PlayerClass.WIZARD:
						{
							htmltext = "31092-08a.html";
							break;
						}
						case PlayerClass.CLERIC:
						{
							htmltext = "31092-09a.html";
							break;
						}
						case PlayerClass.ELVEN_KNIGHT:
						{
							htmltext = "31092-10a.html";
							break;
						}
						case PlayerClass.ELVEN_SCOUT:
						{
							htmltext = "31092-11a.html";
							break;
						}
						case PlayerClass.ELVEN_WIZARD:
						{
							htmltext = "31092-12a.html";
							break;
						}
						case PlayerClass.ORACLE:
						{
							htmltext = "31092-13a.html";
							break;
						}
						case PlayerClass.PALUS_KNIGHT:
						{
							htmltext = "31092-14a.html";
							break;
						}
						case PlayerClass.ASSASSIN:
						{
							htmltext = "31092-15a.html";
							break;
						}
						case PlayerClass.DARK_WIZARD:
						{
							htmltext = "31092-16a.html";
							break;
						}
						case PlayerClass.SHILLIEN_ORACLE:
						{
							htmltext = "31092-17a.html";
							break;
						}
						case PlayerClass.ORC_RAIDER:
						{
							htmltext = "31092-18a.html";
							break;
						}
						case PlayerClass.ORC_MONK:
						{
							htmltext = "31092-19a.html";
							break;
						}
						case PlayerClass.ORC_SHAMAN:
						{
							htmltext = "31092-20a.html";
							break;
						}
						case PlayerClass.SCAVENGER:
						{
							htmltext = "31092-21a.html";
							break;
						}
						case PlayerClass.ARTISAN:
						{
							htmltext = "31092-22a.html";
							break;
						}
					}
				}
				break; 
			}
			case "REPLY_6":
			{
				if ((player.getPlayerClass() == PlayerClass.WARRIOR))
				{
					if (!hasQuestItems(player, MARK_OF_CHALLENGER))
					{
						giveItems(player, MARK_OF_CHALLENGER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_DUELIST))
					{
						giveItems(player, MARK_OF_DUELIST, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_7":
			{
				if ((player.getPlayerClass() == PlayerClass.WARRIOR))
				{
					if (!hasQuestItems(player, MARK_OF_CHALLENGER))
					{
						giveItems(player, MARK_OF_CHALLENGER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_CHAMPION))
					{
						giveItems(player, MARK_OF_CHAMPION, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_8":
			{
				if ((player.getPlayerClass() == PlayerClass.KNIGHT))
				{
					if (!hasQuestItems(player, MARK_OF_DUTY))
					{
						giveItems(player, MARK_OF_DUTY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_HEALER))
					{
						giveItems(player, MARK_OF_HEALER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_9":
			{
				if ((player.getPlayerClass() == PlayerClass.KNIGHT))
				{
					if (!hasQuestItems(player, MARK_OF_DUTY))
					{
						giveItems(player, MARK_OF_DUTY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_WITCHCRAFT))
					{
						giveItems(player, MARK_OF_WITCHCRAFT, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_10":
			{
				if ((player.getPlayerClass() == PlayerClass.ROGUE))
				{
					if (!hasQuestItems(player, MARK_OF_SEEKER))
					{
						giveItems(player, MARK_OF_SEEKER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SEARCHER))
					{
						giveItems(player, MARK_OF_SEARCHER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_11":
			{
				if ((player.getPlayerClass() == PlayerClass.ROGUE))
				{
					if (!hasQuestItems(player, MARK_OF_SEEKER))
					{
						giveItems(player, MARK_OF_SEEKER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SAGITTARIUS))
					{
						giveItems(player, MARK_OF_SAGITTARIUS, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_12":
			{
				if ((player.getPlayerClass() == PlayerClass.WIZARD))
				{
					if (!hasQuestItems(player, MARK_OF_SCHOLAR))
					{
						giveItems(player, MARK_OF_SCHOLAR, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_MAGUS))
					{
						giveItems(player, MARK_OF_MAGUS, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_13":
			{
				if ((player.getPlayerClass() == PlayerClass.WIZARD))
				{
					if (!hasQuestItems(player, MARK_OF_SCHOLAR))
					{
						giveItems(player, MARK_OF_SCHOLAR, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_WITCHCRAFT))
					{
						giveItems(player, MARK_OF_WITCHCRAFT, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_14":
			{
				if ((player.getPlayerClass() == PlayerClass.WIZARD))
				{
					if (!hasQuestItems(player, MARK_OF_SCHOLAR))
					{
						giveItems(player, MARK_OF_SCHOLAR, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SUMMONER))
					{
						giveItems(player, MARK_OF_SUMMONER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_15":
			{
				if ((player.getPlayerClass() == PlayerClass.CLERIC))
				{
					if (!hasQuestItems(player, MARK_OF_PILGRIM))
					{
						giveItems(player, MARK_OF_PILGRIM, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_HEALER))
					{
						giveItems(player, MARK_OF_HEALER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_16":
			{
				if ((player.getPlayerClass() == PlayerClass.CLERIC))
				{
					if (!hasQuestItems(player, MARK_OF_PILGRIM))
					{
						giveItems(player, MARK_OF_PILGRIM, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_TRUST))
					{
						giveItems(player, MARK_OF_TRUST, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_REFORMER))
					{
						giveItems(player, MARK_OF_REFORMER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_17":
			{
				if ((player.getPlayerClass() == PlayerClass.ELVEN_KNIGHT))
				{
					if (!hasQuestItems(player, MARK_OF_DUTY))
					{
						giveItems(player, MARK_OF_DUTY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LIFE))
					{
						giveItems(player, MARK_OF_LIFE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_HEALER))
					{
						giveItems(player, MARK_OF_HEALER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_18":
			{
				if ((player.getPlayerClass() == PlayerClass.ELVEN_KNIGHT))
				{
					if (!hasQuestItems(player, MARK_OF_CHALLENGER))
					{
						giveItems(player, MARK_OF_CHALLENGER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LIFE))
					{
						giveItems(player, MARK_OF_LIFE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_DUELIST))
					{
						giveItems(player, MARK_OF_DUELIST, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_19":
			{
				if ((player.getPlayerClass() == PlayerClass.ELVEN_SCOUT))
				{
					if (!hasQuestItems(player, MARK_OF_SEEKER))
					{
						giveItems(player, MARK_OF_SEEKER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LIFE))
					{
						giveItems(player, MARK_OF_LIFE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SEARCHER))
					{
						giveItems(player, MARK_OF_SEARCHER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_20":
			{
				if ((player.getPlayerClass() == PlayerClass.ELVEN_SCOUT))
				{
					if (!hasQuestItems(player, MARK_OF_SEEKER))
					{
						giveItems(player, MARK_OF_SEEKER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LIFE))
					{
						giveItems(player, MARK_OF_LIFE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SAGITTARIUS))
					{
						giveItems(player, MARK_OF_SAGITTARIUS, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_21":
			{
				if ((player.getPlayerClass() == PlayerClass.ELVEN_WIZARD))
				{
					if (!hasQuestItems(player, MARK_OF_SCHOLAR))
					{
						giveItems(player, MARK_OF_SCHOLAR, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LIFE))
					{
						giveItems(player, MARK_OF_LIFE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_MAGUS))
					{
						giveItems(player, MARK_OF_MAGUS, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_22":
			{
				if ((player.getPlayerClass() == PlayerClass.ELVEN_WIZARD))
				{
					if (!hasQuestItems(player, MARK_OF_SCHOLAR))
					{
						giveItems(player, MARK_OF_SCHOLAR, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LIFE))
					{
						giveItems(player, MARK_OF_LIFE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SUMMONER))
					{
						giveItems(player, MARK_OF_SUMMONER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_23":
			{
				if ((player.getPlayerClass() == PlayerClass.ORACLE))
				{
					if (!hasQuestItems(player, MARK_OF_PILGRIM))
					{
						giveItems(player, MARK_OF_PILGRIM, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LIFE))
					{
						giveItems(player, MARK_OF_LIFE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_HEALER))
					{
						giveItems(player, MARK_OF_HEALER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_24":
			{
				if ((player.getPlayerClass() == PlayerClass.PALUS_KNIGHT))
				{
					if (!hasQuestItems(player, MARK_OF_DUTY))
					{
						giveItems(player, MARK_OF_DUTY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_FATE))
					{
						giveItems(player, MARK_OF_FATE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_WITCHCRAFT))
					{
						giveItems(player, MARK_OF_WITCHCRAFT, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_25":
			{
				if ((player.getPlayerClass() == PlayerClass.PALUS_KNIGHT))
				{
					if (!hasQuestItems(player, MARK_OF_CHALLENGER))
					{
						giveItems(player, MARK_OF_CHALLENGER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_FATE))
					{
						giveItems(player, MARK_OF_FATE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_DUELIST))
					{
						giveItems(player, MARK_OF_DUELIST, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_26":
			{
				if ((player.getPlayerClass() == PlayerClass.ASSASSIN))
				{
					if (!hasQuestItems(player, MARK_OF_SEEKER))
					{
						giveItems(player, MARK_OF_SEEKER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_FATE))
					{
						giveItems(player, MARK_OF_FATE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SEARCHER))
					{
						giveItems(player, MARK_OF_SEARCHER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_27":
			{
				if ((player.getPlayerClass() == PlayerClass.ASSASSIN))
				{
					if (!hasQuestItems(player, MARK_OF_SEEKER))
					{
						giveItems(player, MARK_OF_SEEKER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_FATE))
					{
						giveItems(player, MARK_OF_FATE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SAGITTARIUS))
					{
						giveItems(player, MARK_OF_SAGITTARIUS, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_28":
			{
				if ((player.getPlayerClass() == PlayerClass.DARK_WIZARD))
				{
					if (!hasQuestItems(player, MARK_OF_SCHOLAR))
					{
						giveItems(player, MARK_OF_SCHOLAR, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_FATE))
					{
						giveItems(player, MARK_OF_FATE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_MAGUS))
					{
						giveItems(player, MARK_OF_MAGUS, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_29":
			{
				if ((player.getPlayerClass() == PlayerClass.DARK_WIZARD))
				{
					if (!hasQuestItems(player, MARK_OF_SCHOLAR))
					{
						giveItems(player, MARK_OF_SCHOLAR, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_FATE))
					{
						giveItems(player, MARK_OF_FATE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SUMMONER))
					{
						giveItems(player, MARK_OF_SUMMONER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_30":
			{
				if ((player.getPlayerClass() == PlayerClass.SHILLIEN_ORACLE))
				{
					if (!hasQuestItems(player, MARK_OF_PILGRIM))
					{
						giveItems(player, MARK_OF_PILGRIM, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_FATE))
					{
						giveItems(player, MARK_OF_FATE, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_REFORMER))
					{
						giveItems(player, MARK_OF_REFORMER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_31":
			{
				if ((player.getPlayerClass() == PlayerClass.ORC_RAIDER))
				{
					if (!hasQuestItems(player, MARK_OF_CHALLENGER))
					{
						giveItems(player, MARK_OF_CHALLENGER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_GLORY))
					{
						giveItems(player, MARK_OF_GLORY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_CHAMPION))
					{
						giveItems(player, MARK_OF_CHAMPION, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_32":
			{
				if ((player.getPlayerClass() == PlayerClass.ORC_MONK))
				{
					if (!hasQuestItems(player, MARK_OF_CHALLENGER))
					{
						giveItems(player, MARK_OF_CHALLENGER, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_GLORY))
					{
						giveItems(player, MARK_OF_GLORY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_DUELIST))
					{
						giveItems(player, MARK_OF_DUELIST, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_33":
			{
				if ((player.getPlayerClass() == PlayerClass.ORC_SHAMAN))
				{
					if (!hasQuestItems(player, MARK_OF_PILGRIM))
					{
						giveItems(player, MARK_OF_PILGRIM, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_GLORY))
					{
						giveItems(player, MARK_OF_GLORY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_LORD))
					{
						giveItems(player, MARK_OF_LORD, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_34":
			{
				if ((player.getPlayerClass() == PlayerClass.ORC_SHAMAN))
				{
					if (!hasQuestItems(player, MARK_OF_PILGRIM))
					{
						giveItems(player, MARK_OF_PILGRIM, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_GLORY))
					{
						giveItems(player, MARK_OF_GLORY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_WARSPIRIT))
					{
						giveItems(player, MARK_OF_WARSPIRIT, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_35":
			{
				if ((player.getPlayerClass() == PlayerClass.SCAVENGER))
				{
					if (!hasQuestItems(player, MARK_OF_GUILDSMAN))
					{
						giveItems(player, MARK_OF_GUILDSMAN, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_PROSPERITY))
					{
						giveItems(player, MARK_OF_PROSPERITY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_SEARCHER))
					{
						giveItems(player, MARK_OF_SEARCHER, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "REPLY_36":
			{
				if ((player.getPlayerClass() == PlayerClass.ARTISAN))
				{
					if (!hasQuestItems(player, MARK_OF_GUILDSMAN))
					{
						giveItems(player, MARK_OF_GUILDSMAN, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_PROSPERITY))
					{
						giveItems(player, MARK_OF_PROSPERITY, 1);
					}
					
					if (!hasQuestItems(player, MARK_OF_MAESTRO))
					{
						giveItems(player, MARK_OF_MAESTRO, 1);
					}
					
					htmltext = "31092-25.html";
				}
				break;
			}
			case "32487-04.html":
			{
				if (qs.isMemoState(1))
				{
					Npc variables = npc.getVariables();
					if (variables.getBoolean("SPAWNED", false))
					{
						htmltext = "32487-05.html";
					}
					else
					{
						variables.set("SPAWNED", true);
						variables.set("PLAYER_ID", player.getObjectId());
						Npc pursuer = addSpawn(PURSUER, player.getX() + 50, player.getY() + 50, player.getZ(), 0, false, 0);
						Npc pursuerVariables = pursuer.getVariables();
						pursuerVariables.set("PLAYER_ID", player.getObjectId());
						pursuerVariables.set("npc0", npc);
						pursuerVariables.set("player0", player);
						addAttackDesire(pursuer, player);
						htmltext = evt;
					}
				}
				break;
			}
			case "32487-10.html":
			{
				if (qs.isMemoState(7))
				{
					takeItems(player, HELVETIAS_ANTIDOTE, -1);
					qs.setMemoState(8);
					qs.setCond(8, true);
					Npc variables = npc.getVariables();
					if (variables.getBoolean("SPAWNED", true))
					{
						variables.set("SPAWNED", false);
					}
					
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ("DESPAWN".Equals(evt))
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.YOU_HAVE_GOOD_LUCK_I_SHALL_RETURN));
			Npc npc0 = npc.getVariables().ObjectValue<Npc>("npc0");
			if (npc0 != null)
			{
				npc0.getVariables().set("SPAWNED", false);
			}
			
			npc.deleteMe();
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == BLUEPRINT_SELLER_DAEGER)
			{
				if (player.getRace() != Race.KAMAEL)
				{
					if (player.isInCategory("SECOND_CLASS_GROUP"))
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "31435-01.htm" : "31435-03.htm";
					}
					else
					{
						htmltext = "31435-04.htm";
					}
				}
				else
				{
					htmltext = "31435-06.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case BLUEPRINT_SELLER_DAEGER:
				{
					if (memoState <= 2)
					{
						htmltext = "31435-08.html";
					}
					else if (memoState == 3)
					{
						htmltext = "31435-09.html";
					}
					else if (memoState == 4)
					{
						htmltext = "31435-11.html";
					}
					else if ((memoState > 4) && (memoState < 8))
					{
						htmltext = "31435-12.html";
					}
					else if (memoState == 8)
					{
						htmltext = "31435-13.html";
					}
					else if (memoState == 9)
					{
						qs.setMemoState(10);
						qs.setCond(10, true);
						htmltext = "31435-15.html";
					}
					else if (memoState == 10)
					{
						htmltext = "31435-16.html";
					}
					break;
				}
				case GROCER_HELVERIA:
				{
					switch (memoState)
					{
						case 4:
						{
							htmltext = "30081-01.html";
							break;
						}
						case 5:
						{
							htmltext = "30081-04.html";
							break;
						}
						case 6:
						{
							htmltext = "30081-08.html";
							break;
						}
						case 7:
						{
							if (hasQuestItems(player, HELVETIAS_ANTIDOTE))
							{
								htmltext = "30081-10.html";
							}
							else
							{
								giveItems(player, HELVETIAS_ANTIDOTE, 1);
								htmltext = "30081-09.html";
							}
							break;
						}
					}
					break;
				}
				case BLACK_MARKETEER_OF_MAMMON:
				{
					if (memoState == 10)
					{
						if (player.isInCategory("SECOND_CLASS_GROUP"))
						{
							qs.setMemoStateEx(1, 0);
							htmltext = "31092-01.html";
						}
						else
						{
							giveItems(player, Inventory.ADENA_ID, THREE_MILLION);
							qs.exitQuest(false, true);
							htmltext = "31092-01a.html";
						}
					}
					break;
				}
				case MARK:
				{
					if (memoState == 1)
					{
						Npc variables = npc.getVariables();
						if (!variables.getBoolean("SPAWNED", false))
						{
							htmltext = "32487-01.html";
						}
						else if (variables.getInt("PLAYER_ID", 0) == player.getObjectId())
						{
							htmltext = "32487-03.html";
						}
						else
						{
							htmltext = "32487-02.html";
						}
					}
					else if (memoState == 2)
					{
						giveItems(player, BLOODY_CLOTH_FRAGMENT, 1);
						qs.setMemoState(3);
						qs.setCond(3, true);
						htmltext = "32487-06.html";
					}
					else if ((memoState >= 3) && (memoState < 7))
					{
						htmltext = "32487-07.html";
					}
					else if (memoState == 7)
					{
						htmltext = "32487-09.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == BLUEPRINT_SELLER_DAEGER)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
			else if (npc.getId() == BLACK_MARKETEER_OF_MAMMON)
			{
				if (player.isInCategory("SECOND_CLASS_GROUP"))
				{
					htmltext = "31092-23.html";
				}
				else
				{
					htmltext = "31092-24.html";
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("DESPAWN", 60000, npc);
		Player player = npc.getVariables().ObjectValue<Player>("player0");
		if ((player != null) && player.isPlayer())
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.S1_I_MUST_KILL_YOU_BLAME_YOUR_OWN_CURIOSITY).addStringParameter(player.getName()));
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			if (qs.isMemoState(1) && killer.isPlayer())
			{
				if (killer.getObjectId() == npc.getVariables().getInt("PLAYER_ID", 0))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.YOU_ARE_STRONG_THIS_WAS_A_MISTAKE));
				}
				else
				{
					npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.WHO_ARE_YOU_TO_JOIN_IN_THE_BATTLE_HOW_UPSETTING));
				}
			}
		}
		
		
		Npc npc0 = npc.getVariables().ObjectValue<Npc>("npc0");
		if (npc0 != null)
		{
			npc0.getVariables().set("SPAWNED", false);
		}
	}
}
