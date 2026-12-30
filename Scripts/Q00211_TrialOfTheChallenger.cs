#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00211_TrialOfTheChallenger : Quest
{
	
	private const int FILAUR = 30535;
	private const int KASH = 30644;
	private const int MARTIAN = 30645;
	private const int RALDO = 30646;
	private const int CHEST_OF_SHYSLASSYS = 30647;
	
	
	private const int LETTER_OF_KASH = 2628;
	private const int WATCHERS_EYE1 = 2629;
	private const int WATCHERS_EYE2 = 2630;
	private const int SCROLL_OF_SHYSLASSYS = 2631;
	private const int BROKEN_KEY = 2632;
	
	
	private const int SHYSLASSYS = 27110;
	private const int GORR = 27112;
	private const int BARAHAM = 27113;
	private const int QUEEN_OF_SUCCUBUS = 27114;
	
	
	private const int ELVEN_NECKLACE_BEADS = 1904;
	private const int WHITE_TUNIC_PATTERN = 1936;
	private const int IRON_BOOTS_DESIGN = 1940;
	private const int MANTICOR_SKIN_GAITERS_PATTERN = 1943;
	private const int GAUNTLET_OF_REPOSE_PATTERN = 1946;
	private const int MITHRIL_SCALE_GAITERS_MATERIAL = 2918;
	private const int BRIGAMDINE_GAUNTLET_PATTERN = 2927;
	private const int TOME_OF_BLOOD_PAGE = 2030;
	private const int MARK_OF_CHALLENGER = 2627;
	private static readonly ItemHolder DIMENSIONAL_DIAMONDS = new ItemHolder(7562, 61);
	
	
	private const int MIN_LEVEL = 35;
	
	public Q00211_TrialOfTheChallenger()
	{
		Id=211;
		addStartNpc(KASH);
		addTalkId(FILAUR, KASH, MARTIAN, RALDO, CHEST_OF_SHYSLASSYS);
		addKillId(SHYSLASSYS, GORR, BARAHAM, QUEEN_OF_SUCCUBUS);
		registerQuestItems(LETTER_OF_KASH, WATCHERS_EYE1, WATCHERS_EYE2, SCROLL_OF_SHYSLASSYS, BROKEN_KEY);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "30644-04.htm":
			{
				htmltext = evt;
				break;
			}
			case "30645-07.html":
			case "30645-08.html":
			case "30646-02.html":
			case "30646-03.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
			case "30644-06.htm":
			{
				if (qs.isCreated())
				{
					Player vars = player.getVariables();
					if (vars.getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						giveItems(player, DIMENSIONAL_DIAMONDS);
						vars.set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = evt;
					}
					else
					{
						htmltext = "30644-05.htm";
					}
					
					qs.startQuest();
				}
				break;
			}
			case "30647-02.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, BROKEN_KEY))
				{
					takeItems(player, BROKEN_KEY, -1);
					if (getRandom(10) < 2)
					{
						player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
						int random = getRandom(100);
						if (random > 90)
						{
							rewardItems(player, MITHRIL_SCALE_GAITERS_MATERIAL, 1);
							rewardItems(player, BRIGAMDINE_GAUNTLET_PATTERN, 1);
							rewardItems(player, MANTICOR_SKIN_GAITERS_PATTERN, 1);
							rewardItems(player, GAUNTLET_OF_REPOSE_PATTERN, 1);
							rewardItems(player, IRON_BOOTS_DESIGN, 1);
						}
						else if (random > 70)
						{
							rewardItems(player, TOME_OF_BLOOD_PAGE, 1);
							rewardItems(player, ELVEN_NECKLACE_BEADS, 1);
						}
						else if (random > 40)
						{
							rewardItems(player, WHITE_TUNIC_PATTERN, 1);
						}
						else
						{
							rewardItems(player, IRON_BOOTS_DESIGN, 1);
						}
						
						htmltext = "30647-03.html";
					}
					else
					{
						giveAdena(player, getRandom(1000) + 1, true);
						htmltext = evt;
					}
				}
				else
				{
					htmltext = "30647-04.html";
				}
				break;
			}
			case "30645-02.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, LETTER_OF_KASH))
				{
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "30646-04.html":
			case "30646-05.html":
			{
				if (qs.isCond(7) && hasQuestItems(player, WATCHERS_EYE2))
				{
					takeItems(player, WATCHERS_EYE2, -1);
					qs.setCond(8, true);
					htmltext = evt;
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
			case KASH:
			{
				if (qs.isCreated())
				{
					if (!talker.isInCategory("WARRIOR_GROUP"))
					{
						htmltext = "30644-02.html";
					}
					else if (talker.getLevel() < MIN_LEVEL)
					{
						htmltext = "30644-01.html";
					}
					else
					{
						htmltext = "30644-03.htm";
					}
				}
				else if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30644-07.html";
							break;
						}
						case 2:
						{
							if (hasQuestItems(talker, SCROLL_OF_SHYSLASSYS))
							{
								takeItems(talker, SCROLL_OF_SHYSLASSYS, -1);
								giveItems(talker, LETTER_OF_KASH, 1);
								qs.setCond(3, true);
								htmltext = "30644-08.html";
							}
							break;
						}
						case 3:
						{
							if (hasQuestItems(talker, LETTER_OF_KASH))
							{
								htmltext = "30644-09.html";
							}
							break;
						}
						case 8:
						case 9:
						case 10:
						{
							htmltext = "30644-10.html";
							break;
						}
					}
				}
				else if (qs.isCompleted())
				{
					htmltext = getAlreadyCompletedMsg(talker);
				}
				break;
			}
			case MARTIAN:
			{
				switch (qs.getCond())
				{
					case 3:
					{
						if (hasQuestItems(talker, LETTER_OF_KASH))
						{
							htmltext = "30645-01.html";
						}
						break;
					}
					case 4:
					{
						htmltext = "30645-03.html";
						break;
					}
					case 5:
					{
						if (hasQuestItems(talker, WATCHERS_EYE1))
						{
							takeItems(talker, WATCHERS_EYE1, -1);
							qs.setCond(6, true);
							htmltext = "30645-04.html";
						}
						break;
					}
					case 6:
					{
						htmltext = "30645-05.html";
						break;
					}
					case 7:
					{
						htmltext = "30645-06.html";
						break;
					}
					case 8:
					case 9:
					{
						htmltext = "30645-09.html";
						break;
					}
				}
				break;
			}
			case CHEST_OF_SHYSLASSYS:
			{
				if (qs.isStarted())
				{
					htmltext = "30647-01.html";
				}
				break;
			}
			case RALDO:
			{
				switch (qs.getCond())
				{
					case 7:
					{
						if (hasQuestItems(talker, WATCHERS_EYE2))
						{
							htmltext = "30646-01.html";
						}
						break;
					}
					case 8:
					{
						htmltext = "30646-06.html";
						break;
					}
					case 10:
					{
						addExpAndSp(talker, 1067606, 69242);
						giveAdena(talker, 194556, true);
						giveItems(talker, MARK_OF_CHALLENGER, 1);
						
						
						Player vars = talker.getVariables();
						if (vars.getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
						{
							giveItems(talker, DIMENSIONAL_DIAMONDS);
							vars.set("2ND_CLASS_DIAMOND_REWARD", 1);
						}
						
						talker.sendPacket(new SocialAction(talker.getObjectId(), 3));
						qs.exitQuest(false, true);
						htmltext = "30646-07.html";
						break;
					}
				}
				break;
			}
			case FILAUR:
			{
				switch (qs.getCond())
				{
					case 8:
					{
						htmltext = "30535-01.html";
						qs.setCond(9, true);
						break;
					}
					case 9:
					{
						talker.sendPacket(new RadarControl(0, 2, 151589, -174823, -1776));
						htmltext = "30535-02.html";
						break;
					}
					case 10:
					{
						htmltext = "30535-03.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		switch (npc.getId())
		{
			case SHYSLASSYS:
			{
				if (qs.isCond(1))
				{
					if ((Zone.SpawnCount(npc.Id)+Scene.Units.Values.Count(n=>n.Body?.Temporary==true&&n.Id==npc.Id&&!n.isDead())) < 10)
					{
						addSpawn(CHEST_OF_SHYSLASSYS, npc, false, 200000);
					}
					
					giveItems(killer, SCROLL_OF_SHYSLASSYS, 1);
					giveItems(killer, BROKEN_KEY, 1);
					qs.setCond(2, true);
				}
				break;
			}
			case GORR:
			{
				if (qs.isCond(4))
				{
					giveItems(killer, WATCHERS_EYE1, 1);
					qs.setCond(5, true);
				}
				break;
			}
			case BARAHAM:
			{
				if (qs.isCond(6))
				{
					if ((Zone.SpawnCount(npc.Id)+Scene.Units.Values.Count(n=>n.Body?.Temporary==true&&n.Id==npc.Id&&!n.isDead())) < 10)
					{
						addSpawn(RALDO, npc, false, 100000);
					}
					
					giveItems(killer, WATCHERS_EYE2, 1);
					qs.setCond(7, true);
				}
				break;
			}
			case QUEEN_OF_SUCCUBUS:
			{
				if (qs.isCond(9))
				{
					if ((Zone.SpawnCount(npc.Id)+Scene.Units.Values.Count(n=>n.Body?.Temporary==true&&n.Id==npc.Id&&!n.isDead())) < 10)
					{
						addSpawn(RALDO, npc, false, 100000);
					}
					
					qs.setCond(10, true);
				}
				break;
			}
		}
	}
}
