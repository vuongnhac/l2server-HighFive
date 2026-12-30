#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00135_TempleExecutor : Quest
{
	
	private const int SHEGFIELD = 30068;
	private const int PANO = 30078;
	private const int ALEX = 30291;
	private const int SONIN = 31773;
	
	
	private const int STOLEN_CARGO = 10328;
	private const int HATE_CRYSTAL = 10329;
	private const int OLD_TREASURE_MAP = 10330;
	private const int SONINS_CREDENTIALS = 10331;
	private const int PANOS_CREDENTIALS = 10332;
	private const int ALEXS_CREDENTIALS = 10333;
	private const int BADGE_TEMPLE_EXECUTOR = 10334;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00135_TempleExecutor()
 {
		MOBS.Add(20781, 439); 
		MOBS.Add(21104, 439); 
		MOBS.Add(21105, 504); 
		MOBS.Add(21106, 423); 
		MOBS.Add(21107, 902); 
	}
	
	
	private const int MIN_LEVEL = 35;
	private const int ITEM_COUNT = 10;
	private const int MAX_REWARD_LEVEL = 41;
	
	public Q00135_TempleExecutor()
	{
		Id=135;
		addStartNpc(SHEGFIELD);
		addTalkId(SHEGFIELD, ALEX, SONIN, PANO);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(STOLEN_CARGO, HATE_CRYSTAL, OLD_TREASURE_MAP, SONINS_CREDENTIALS, PANOS_CREDENTIALS, ALEXS_CREDENTIALS);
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
			case "30291-02a.html":
			case "30291-04.html":
			case "30291-05.html":
			case "30291-06.html":
			case "30068-08.html":
			case "30068-09.html":
			case "30068-10.html":
			{
				htmltext = evt;
				break;
			}
			case "30068-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30068-04.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30291-07.html":
			{
				if (qs.isCond(2))
				{
					qs.unset("talk");
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30068-11.html":
			{
				if (qs.isCond(5))
				{
					giveItems(player, BADGE_TEMPLE_EXECUTOR, 1);
					giveAdena(player, 16924, true);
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
			case SHEGFIELD:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30068-01.htm" : "30068-02.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1: 
							{
								qs.setCond(2, true);
								htmltext = "30068-04.html";
								break;
							}
							case 2: 
							case 3: 
							{
								htmltext = "30068-05.html";
								break;
							}
							case 4: 
							{
								htmltext = "30068-06.html";
								break;
							}
							case 5:
							{
								if (qs.isSet("talk"))
								{
									htmltext = "30068-08.html";
								}
								else if (hasQuestItems(player, PANOS_CREDENTIALS, SONINS_CREDENTIALS, ALEXS_CREDENTIALS))
								{
									takeItems(player, SONINS_CREDENTIALS, -1);
									takeItems(player, PANOS_CREDENTIALS, -1);
									takeItems(player, ALEXS_CREDENTIALS, -1);
									qs.set("talk", "1");
									htmltext = "30068-07.html";
								}
								else
								{
									htmltext = "30068-06.html";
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
			case ALEX:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30291-01.html";
							break;
						}
						case 2:
						{
							if (qs.isSet("talk"))
							{
								htmltext = "30291-03.html";
							}
							else
							{
								qs.set("talk", "1");
								htmltext = "30291-02.html";
							}
							break;
						}
						case 3:
						{
							htmltext = "30291-08.html"; 
							break;
						}
						case 4:
						{
							if (hasQuestItems(player, PANOS_CREDENTIALS, SONINS_CREDENTIALS))
							{
								if (getQuestItemsCount(player, OLD_TREASURE_MAP) < ITEM_COUNT)
								{
									return htmltext;
								}
								
								qs.setCond(5, true);
								takeItems(player, OLD_TREASURE_MAP, -1);
								giveItems(player, ALEXS_CREDENTIALS, 1);
								htmltext = "30291-10.html";
							}
							else
							{
								htmltext = "30291-09.html";
							}
							break;
						}
						case 5:
						{
							htmltext = "30291-11.html";
							break;
						}
					}
				}
				break;
			}
			case PANO:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30078-01.html";
							break;
						}
						case 2:
						{
							htmltext = "30078-02.html";
							break;
						}
						case 3:
						{
							htmltext = "30078-03.html";
							break;
						}
						case 4:
						{
							if (!qs.isSet("Pano"))
							{
								if (getQuestItemsCount(player, HATE_CRYSTAL) < ITEM_COUNT)
								{
									return htmltext;
								}
								
								takeItems(player, HATE_CRYSTAL, -1);
								giveItems(player, PANOS_CREDENTIALS, 1);
								qs.set("Pano", "1");
								htmltext = "30078-04.html";
							}
							break;
						}
						case 5:
						{
							htmltext = "30078-05.html";
							break;
						}
					}
				}
				break;
			}
			case SONIN:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "31773-01.html";
							break;
						}
						case 2:
						{
							htmltext = "31773-02.html";
							break;
						}
						case 3:
						{
							htmltext = "31773-03.html";
							break;
						}
						case 4:
						{
							if (!qs.isSet("Sonin"))
							{
								if (getQuestItemsCount(player, STOLEN_CARGO) < ITEM_COUNT)
								{
									return htmltext;
								}
								
								takeItems(player, STOLEN_CARGO, -1);
								giveItems(player, SONINS_CREDENTIALS, 1);
								qs.set("Sonin", "1");
								htmltext = "31773-04.html";
							}
							break;
						}
						case 5:
						{
							htmltext = "31773-05.html";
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
		
		if (getRandom(1000) < MOBS[npc.getId()])
		{
			if (getQuestItemsCount(player, STOLEN_CARGO) < ITEM_COUNT)
			{
				giveItems(player, STOLEN_CARGO, 1);
			}
			else if (getQuestItemsCount(player, HATE_CRYSTAL) < ITEM_COUNT)
			{
				giveItems(player, HATE_CRYSTAL, 1);
			}
			else
			{
				giveItems(player, OLD_TREASURE_MAP, 1);
			}
			
			if ((getQuestItemsCount(player, STOLEN_CARGO) >= ITEM_COUNT) && (getQuestItemsCount(player, HATE_CRYSTAL) >= ITEM_COUNT) && (getQuestItemsCount(player, OLD_TREASURE_MAP) >= ITEM_COUNT))
			{
				getQuestState(member, false).setCond(4, true);
			}
		}
	}
}
