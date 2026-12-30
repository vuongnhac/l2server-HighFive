#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00344_1000YearsTheEndOfLamentation : Quest
{
	
	private const int KAIEN = 30623;
	private const int GARVARENTZ = 30704;
	private const int GILMORE = 30754;
	private const int RODEMAI = 30756;
	private const int ORVEN = 30857;
	
	
	private const int ARTICLES = 4269;
	private static readonly ItemHolder OLD_KEY = new ItemHolder(4270, 1);
	private static readonly ItemHolder OLD_HILT = new ItemHolder(4271, 1);
	private static readonly ItemHolder TOTEM_NECKLACE = new ItemHolder(4272, 1);
	private static readonly ItemHolder CRUCIFIX = new ItemHolder(4273, 1);
	
	
	private static readonly Dictionary<int, Double> MONSTER_CHANCES = new();
	static Q00344_1000YearsTheEndOfLamentation()
 {
		MONSTER_CHANCES.Add(20236, 0.58); 
		MONSTER_CHANCES.Add(20238, 0.75); 
		MONSTER_CHANCES.Add(20237, 0.78); 
		MONSTER_CHANCES.Add(20239, 0.79); 
		MONSTER_CHANCES.Add(20240, 0.85); 
		MONSTER_CHANCES.Add(20272, 0.58); 
		MONSTER_CHANCES.Add(20273, 0.78); 
		MONSTER_CHANCES.Add(20274, 0.75); 
		MONSTER_CHANCES.Add(20275, 0.79); 
		MONSTER_CHANCES.Add(20276, 0.85); 
	}
	
	
	private static readonly ItemHolder ORIHARUKON_ORE = new ItemHolder(1874, 25);
	private static readonly ItemHolder VARNISH_OF_PURITY = new ItemHolder(1887, 10);
	private static readonly ItemHolder SCROLL_EWC = new ItemHolder(951, 1);
	private static readonly ItemHolder RAID_SWORD = new ItemHolder(133, 1);
	private static readonly ItemHolder COKES = new ItemHolder(1879, 55);
	private static readonly ItemHolder RING_OF_AGES = new ItemHolder(885, 1);
	private static readonly ItemHolder LEATHER = new ItemHolder(1882, 70);
	private static readonly ItemHolder COARSE_BONE_POWDER = new ItemHolder(1881, 50);
	private static readonly ItemHolder HEAVY_DOOM_HAMMER = new ItemHolder(191, 1);
	private static readonly ItemHolder STONE_OF_PURITY = new ItemHolder(1875, 19);
	private static readonly ItemHolder SCROLL_EAC = new ItemHolder(952, 5);
	private static readonly ItemHolder DRAKE_LEATHER_BOOTS = new ItemHolder(2437, 1);
	private static readonly ItemHolder ENRIA = new ItemHolder(4042, 1);
	private static readonly ItemHolder ASOFE = new ItemHolder(4043, 1);
	private static readonly ItemHolder THONS = new ItemHolder(4044, 1);
	
	
	private const int MIN_LEVEL = 48;
	
	public Q00344_1000YearsTheEndOfLamentation()
	{
		Id=344;
		addStartNpc(GILMORE);
		addTalkId(KAIEN, GARVARENTZ, GILMORE, RODEMAI, ORVEN);
		addKillId(MONSTER_CHANCES.Keys.ToArray());
		registerQuestItems(ARTICLES, OLD_KEY.getId(), OLD_HILT.getId(), TOTEM_NECKLACE.getId(), CRUCIFIX.getId());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "30754-03.htm":
			case "30754-16.html":
			{
				htmltext = evt;
				break;
			}
			case "30754-04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30754-08.html":
			{
				if (qs.isCond(1))
				{
					long count = getQuestItemsCount(player, ARTICLES);
					if (count < 1)
					{
						htmltext = "30754-07.html";
					}
					else
					{
						takeItems(player, ARTICLES, -1);
						if (getRandom(1000) >= count)
						{
							giveAdena(player, count * 60, true);
							htmltext = evt;
						}
						else
						{
							qs.setCond(2, true);
							
							
							qs.setMemoStateEx(1, (int) count);
							switch (getRandom(4))
							{
								case 0:
								{
									qs.setMemoState(1);
									giveItems(player, OLD_HILT);
									break;
								}
								case 1:
								{
									qs.setMemoState(2);
									giveItems(player, OLD_KEY);
									break;
								}
								case 2:
								{
									qs.setMemoState(3);
									giveItems(player, TOTEM_NECKLACE);
									break;
								}
								case 3:
								{
									qs.setMemoState(4);
									giveItems(player, CRUCIFIX);
									break;
								}
							}
							
							htmltext = "30754-09.html";
						}
					}
				}
				break;
			}
			case "30754-17.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
					qs.exitQuest(true, true);
				}
				break;
			}
			case "relic_info":
			{
				switch (qs.getMemoState())
				{
					case 1:
					{
						htmltext = "30754-10.html";
						break;
					}
					case 2:
					{
						htmltext = "30754-11.html";
						break;
					}
					case 3:
					{
						htmltext = "30754-12.html";
						break;
					}
					case 4:
					{
						htmltext = "30754-13.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		switch (npc.getId())
		{
			case GILMORE:
			{
				if (qs.isCreated())
				{
					htmltext = (talker.getLevel() >= MIN_LEVEL) ? "30754-02.htm" : "30754-01.htm";
				}
				else if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						htmltext = (hasQuestItems(talker, ARTICLES)) ? "30754-06.html" : "30754-05.html";
					}
					else if (hasItem(talker, OLD_KEY) || hasItem(talker, OLD_HILT) || hasItem(talker, TOTEM_NECKLACE) || hasItem(talker, CRUCIFIX))
					{
						htmltext = "30754-14.html";
					}
					else
					{
						
						int articles = qs.getMemoStateEx(1);
						switch (qs.getMemoState())
						{
							case 5:
							{
								giveAdena(talker, (articles * 50) + 1500, true);
								break;
							}
							case 6:
							{
								giveAdena(talker, articles * 50, true);
								rewardItems(talker, THONS);
								break;
							}
							case 7:
							{
								giveAdena(talker, articles * 50, true);
								rewardItems(talker, ASOFE);
								break;
							}
							case 8:
							{
								giveAdena(talker, articles * 50, true);
								rewardItems(talker, ENRIA);
								break;
							}
						}
						
						qs.setMemoStateEx(1, 0);
						qs.setMemoState(0);
						qs.setCond(1);
						htmltext = "30754-15.html";
					}
				}
				else
				{
					htmltext = getAlreadyCompletedMsg(talker);
				}
				break;
			}
			case KAIEN:
			{
				int memoState = qs.getMemoState();
				
				if ((memoState == 1) && hasItem(talker, OLD_HILT))
				{
					takeItems(talker, OLD_HILT.getId(), -1);
					int rand = getRandom(100);
					if (rand <= 52)
					{
						rewardItems(talker, ORIHARUKON_ORE);
					}
					else if (rand <= 76)
					{
						rewardItems(talker, VARNISH_OF_PURITY);
					}
					else if (rand <= 98)
					{
						rewardItems(talker, SCROLL_EWC);
					}
					else
					{
						rewardItems(talker, RAID_SWORD);
					}
					
					qs.setMemoState(6);
					htmltext = "30623-01.html";
				}
				else if (memoState == 6)
				{
					htmltext = "30623-02.html";
				}
				break;
			}
			case RODEMAI:
			{
				int memoState = qs.getMemoState();
				
				if ((memoState == 2) && hasItem(talker, OLD_KEY))
				{
					takeItems(talker, OLD_KEY.getId(), -1);
					int rand = getRandom(100);
					if (rand <= 39)
					{
						rewardItems(talker, COKES);
					}
					else if (rand <= 89)
					{
						rewardItems(talker, SCROLL_EWC);
					}
					else
					{
						rewardItems(talker, RING_OF_AGES);
					}
					
					qs.setMemoState(5);
					htmltext = "30756-01.html";
				}
				else if (memoState == 5)
				{
					htmltext = "30756-02.html";
				}
				break;
			}
			case GARVARENTZ:
			{
				int memoState = qs.getMemoState();
				
				if ((memoState == 3) && hasItem(talker, TOTEM_NECKLACE))
				{
					takeItems(talker, TOTEM_NECKLACE.getId(), -1);
					int rand = getRandom(100);
					if (rand <= 47)
					{
						rewardItems(talker, LEATHER);
					}
					else if (rand <= 97)
					{
						rewardItems(talker, COARSE_BONE_POWDER);
					}
					else
					{
						rewardItems(talker, HEAVY_DOOM_HAMMER);
					}
					
					qs.setMemoState(7);
					htmltext = "30704-01.html";
				}
				else if (memoState == 7)
				{
					htmltext = "30704-02.html";
				}
				break;
			}
			case ORVEN:
			{
				int memoState = qs.getMemoState();
				
				if ((memoState == 4) && hasItem(talker, CRUCIFIX))
				{
					takeItems(talker, CRUCIFIX.getId(), -1);
					int rand = getRandom(100);
					if (rand <= 49)
					{
						rewardItems(talker, STONE_OF_PURITY);
					}
					else if (rand <= 69)
					{
						rewardItems(talker, SCROLL_EAC);
					}
					else
					{
						rewardItems(talker, DRAKE_LEATHER_BOOTS);
					}
					
					qs.setMemoState(8);
					htmltext = "30857-01.html";
				}
				else if (memoState == 8)
				{
					htmltext = "30857-02.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isCond(1) && LocationUtil.checkIfInRange(1500, npc, killer, false))
		{
			giveItemRandomly(killer, npc, ARTICLES, 1, 0, MONSTER_CHANCES[npc.getId()], true);
		}
	}
}
