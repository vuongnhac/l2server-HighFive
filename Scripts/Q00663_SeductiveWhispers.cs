#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00663_SeductiveWhispers : Quest
{
	
	private const int WILBERT = 30846;
	
	
	private const int MIN_LEVEL = 50;
	
	
	private const int SPIRIT_BEAD = 8766;
	
	
	private static readonly ItemHolder SCROLL_ENCHANT_WEAPON_A_GRADE = new ItemHolder(729, 1);
	private static readonly ItemHolder SCROLL_ENCHANT_ARMOR_A_GRADE = new ItemHolder(730, 2);
	private static readonly ItemHolder SCROLL_ENCHANT_WEAPON_B_GRADE = new ItemHolder(947, 2);
	private static readonly ItemHolder SCROLL_ENCHANT_ARMOR_B_GRADE = new ItemHolder(948, 2);
	private static readonly ItemHolder SCROLL_ENCHANT_WEAPON_C_GRADE = new ItemHolder(951, 1);
	private static readonly ItemHolder SCROLL_ENCHANT_WEAPON_D_GRADE = new ItemHolder(955, 1);
	private static readonly ItemHolder RECIPE_GREAT_SWORD_60 = new ItemHolder(4963, 1);
	private static readonly ItemHolder RECIPE_HEAVY_WAR_AXE_60 = new ItemHolder(4964, 1);
	private static readonly ItemHolder RECIPE_SPRITES_STAFF_60 = new ItemHolder(4965, 1);
	private static readonly ItemHolder RECIPE_KESHANBERK_60 = new ItemHolder(4966, 1);
	private static readonly ItemHolder RECIPE_SWORD_OF_VALHALLA_60 = new ItemHolder(4967, 1);
	private static readonly ItemHolder RECIPE_KRIS_60 = new ItemHolder(4968, 1);
	private static readonly ItemHolder RECIPE_HELL_KNIFE_60 = new ItemHolder(4969, 1);
	private static readonly ItemHolder RECIPE_ARTHRO_NAIL_60 = new ItemHolder(4970, 1);
	private static readonly ItemHolder RECIPE_DARK_ELVEN_LONG_BOW_60 = new ItemHolder(4971, 1);
	private static readonly ItemHolder RECIPE_GREAT_AXE_60 = new ItemHolder(4972, 1);
	private static readonly ItemHolder RECIPE_SWORD_OF_DAMASCUS_60 = new ItemHolder(5000, 1);
	private static readonly ItemHolder RECIPE_LANCE_60 = new ItemHolder(5001, 1);
	private static readonly ItemHolder RECIPE_DEADMANS_GLORY_60 = new ItemHolder(5002, 1);
	private static readonly ItemHolder RECIPE_ART_OF_BATTLE_AXE_60 = new ItemHolder(5003, 1);
	private static readonly ItemHolder RECIPE_TAFF_OF_EVIL_SPIRITS_60 = new ItemHolder(5004, 1);
	private static readonly ItemHolder RECIPE_DEMONS_DAGGER_60 = new ItemHolder(5005, 1);
	private static readonly ItemHolder RECIPE_BELLION_CESTUS_60 = new ItemHolder(5006, 1);
	private static readonly ItemHolder RECIPE_BOW_OF_PERIL_60 = new ItemHolder(5007, 1);
	private static readonly ItemHolder GREAT_SWORD_BLADE = new ItemHolder(4104, 12);
	private static readonly ItemHolder GREAT_AXE_HEAD = new ItemHolder(4113, 12);
	private static readonly ItemHolder DARK_ELVEN_LONGBOW_SHAFT = new ItemHolder(4112, 12);
	private static readonly ItemHolder SWORD_OF_VALHALLA_BLADE = new ItemHolder(4108, 12);
	private static readonly ItemHolder ARTHRO_NAIL_BLADE = new ItemHolder(4111, 12);
	private static readonly ItemHolder SPRITES_STAFF_HEAD = new ItemHolder(4104, 12);
	private static readonly ItemHolder KRIS_EDGE = new ItemHolder(4109, 12);
	private static readonly ItemHolder KESHANBERK_BLADE = new ItemHolder(4107, 12);
	private static readonly ItemHolder HEAVY_WAR_AXE_HEAD = new ItemHolder(4105, 12);
	private static readonly ItemHolder HELL_KNIFE_EDGE = new ItemHolder(4110, 12);
	private static readonly ItemHolder SWORD_OF_DAMASCUS_BLADE = new ItemHolder(4114, 13);
	private static readonly ItemHolder LANCE_BLADE = new ItemHolder(4115, 13);
	private static readonly ItemHolder BELLION_CESTUS_EDGE = new ItemHolder(4120, 13);
	private static readonly ItemHolder EVIL_SPIRIT_HEAD = new ItemHolder(4118, 13);
	private static readonly ItemHolder DEADMANS_GLORY_STONE = new ItemHolder(4116, 13);
	private static readonly ItemHolder ART_OF_BATTLE_AXE_BLADE = new ItemHolder(4117, 13);
	private static readonly ItemHolder DEMONS_DAGGER_EDGE = new ItemHolder(4119, 13);
	private static readonly ItemHolder BOW_OF_PERIL_SHAFT = new ItemHolder(4121, 13);
	
	
	private const int SPITEFUL_SOUL_LEADER = 20974;
	private const int SPITEFUL_SOUL_LEADER_CHANCE = 100;
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00663_SeductiveWhispers()
 {
		MONSTERS.Add(20674, 807); 
		MONSTERS.Add(20678, 372); 
		MONSTERS.Add(20954, 460); 
		MONSTERS.Add(20955, 537); 
		MONSTERS.Add(20956, 540); 
		MONSTERS.Add(20957, 565);
		MONSTERS.Add(20958, 425);
		MONSTERS.Add(20959, 682);
		MONSTERS.Add(20960, 372);
		MONSTERS.Add(20961, 547);
		MONSTERS.Add(20962, 522);
		MONSTERS.Add(20963, 498);
		MONSTERS.Add(20975, 975);
		MONSTERS.Add(20976, 825);
		MONSTERS.Add(20996, 385);
		MONSTERS.Add(20997, 342);
		MONSTERS.Add(20998, 377);
		MONSTERS.Add(20999, 450);
		MONSTERS.Add(21000, 395);
		MONSTERS.Add(21001, 535);
		MONSTERS.Add(21002, 472);
		MONSTERS.Add(21006, 502);
		MONSTERS.Add(21007, 540);
		MONSTERS.Add(21008, 692);
		MONSTERS.Add(21009, 740);
		MONSTERS.Add(21010, 595);
	}
	
	public Q00663_SeductiveWhispers()
	{
		Id=663;
		addStartNpc(WILBERT);
		addTalkId(WILBERT);
		addKillId(MONSTERS.Keys.ToArray());
		addKillId(SPITEFUL_SOUL_LEADER);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = player.getLevel() < MIN_LEVEL ? "30846-02.html" : "30846-01.htm";
				break;
			}
			case Phase.STARTED:
			{
				if ((qs.getMemoState() < 4) && (qs.getMemoState() >= 1))
				{
					if (hasQuestItems(player, SPIRIT_BEAD))
					{
						htmltext = "30846-05.html";
					}
					else
					{
						htmltext = "30846-04.html";
					}
				}
				
				if ((qs.getMemoState() / 1000) == 0)
				{
					switch (qs.getMemoState() % 10)
					{
						case 4:
						{
							htmltext = "30846-05a.html";
							break;
						}
						case 5:
						{
							htmltext = "30846-11.html";
							break;
						}
						case 6:
						{
							htmltext = "30846-15.html";
							break;
						}
						case 7:
						{
							if (((qs.getMemoState() % 100) / 10) >= 7)
							{
								qs.setMemoState(1);
								giveAdena(player, 2384000, true);
								giveItems(player, SCROLL_ENCHANT_WEAPON_A_GRADE);
								giveItems(player, SCROLL_ENCHANT_ARMOR_A_GRADE);
								htmltext = "30846-17.html";
							}
							else
							{
								int winCount = (qs.getMemoState() / 10) + 1;
								htmltext = getHtml(player, "30846-16.html", 0, 0, winCount, 0);
							}
							break;
						}
					}
				}
				else if (qs.isMemoState(1005))
				{
					htmltext = "30846-23.html";
				}
				else if (qs.isMemoState(1006))
				{
					htmltext = "30846-26.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = getNoQuestMsg(player);
		switch (evt)
		{
			case "30846-01a.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					htmltext = evt;
				}
				break;
			}
			case "30846-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "30846-06.html":
			case "30846-07.html":
			case "30846-08.html":
			{
				htmltext = evt;
				break;
			}
			case "30846-09.html":
			{
				if (qs.isStarted() && ((qs.getMemoState() % 10) <= 4))
				{
					int memoState = qs.getMemoState() / 10;
					if (memoState < 1)
					{
						if (getQuestItemsCount(player, SPIRIT_BEAD) >= 50)
						{
							takeItems(player, SPIRIT_BEAD, 50);
							qs.setMemoState(5);
							qs.setMemoStateEx(1, 0);
							htmltext = evt;
						}
						else
						{
							htmltext = "30846-10.html";
						}
					}
					else
					{
						qs.setMemoState((memoState * 10) + 5);
						qs.setMemoStateEx(1, 0);
						htmltext = "30846-09a.html";
					}
				}
				break;
			}
			case "30846-14.html":
			{
				if (qs.isStarted() && ((qs.getMemoState() % 10) == 5) && ((qs.getMemoState() / 1000) == 0))
				{
					int card1pic = Math.Max(qs.getMemoStateEx(1), 0);
					int i1 = card1pic % 10;
					int i2 = (card1pic - i1) / 10;
					int rdn1 = getRandom(2) + 1;
					int rdn2 = getRandom(5) + 1;
					int winCount = (qs.getMemoState() / 10) + 1;
					int card2pic = (rdn1 * 10) + rdn2;
					if (rdn1 == i2)
					{
						int i3 = rdn2 + i1;
						if (((i3 % 5) == 0) && (i3 != 10))
						{
							if (((qs.getMemoState() % 100) / 10) >= 7)
							{
								giveAdena(player, 2384000, true);
								giveItems(player, SCROLL_ENCHANT_WEAPON_A_GRADE);
								giveItems(player, SCROLL_ENCHANT_ARMOR_A_GRADE);
								qs.setMemoState(4);
								htmltext = getHtml(player, "30846-14.html", card1pic, card2pic, winCount, -1);
							}
							else
							{
								qs.setMemoState(((qs.getMemoState() / 10) * 10) + 7);
								htmltext = getHtml(player, "30846-13.html", card1pic, card2pic, winCount, -1);
							}
						}
						else
						{
							qs.setMemoState(((qs.getMemoState() / 10) * 10) + 6);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-12.html", card1pic, card2pic, winCount, -1);
						}
					}
					else if (rdn1 != i2)
					{
						if ((rdn2 == 5) || (i1 == 5))
						{
							if (((qs.getMemoState() % 100) / 10) >= 7)
							{
								giveAdena(player, 2384000, true);
								giveItems(player, SCROLL_ENCHANT_WEAPON_A_GRADE);
								giveItems(player, SCROLL_ENCHANT_ARMOR_A_GRADE);
								qs.setMemoState(4);
								htmltext = getHtml(player, "30846-14.html", card1pic, card2pic, winCount, -1);
							}
							else
							{
								qs.setMemoState(((qs.getMemoState() / 10) * 10) + 7);
								htmltext = getHtml(player, "30846-13.html", card1pic, card2pic, winCount, -1);
							}
						}
						else
						{
							qs.setMemoState(((qs.getMemoState() / 10) * 10) + 6);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-12.html", card1pic, card2pic, winCount, -1);
						}
					}
				}
				break;
			}
			case "30846-19.html":
			{
				if (qs.isStarted() && ((qs.getMemoState() % 10) == 6) && ((qs.getMemoState() / 1000) == 0))
				{
					int card1pic = Math.Max(qs.getMemoStateEx(1), 0);
					int i1 = card1pic % 10;
					int i2 = (card1pic - i1) / 10;
					int rnd1 = getRandom(2) + 1;
					int rnd2 = getRandom(5) + 1;
					int card2pic = (rnd1 * 10) + rnd2;
					if (rnd1 == i2)
					{
						int i3 = rnd2 + i1;
						if (((i3 % 5) == 0) && (i3 != 10))
						{
							qs.setMemoState(1);
							qs.setMemoStateEx(1, 0);
							htmltext = getHtml(player, "30846-19.html", card1pic, card2pic, -1, -1);
						}
						else
						{
							qs.setMemoState(((qs.getMemoState() / 10) * 10) + 5);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-18.html", card1pic, card2pic, -1, -1);
						}
					}
					else if (rnd1 != i2)
					{
						if ((rnd2 == 5) || (i1 == 5))
						{
							qs.setMemoState(1);
							htmltext = getHtml(player, "30846-19.html", card1pic, card2pic, -1, -1);
						}
						else
						{
							qs.setMemoState(((qs.getMemoState() / 10) * 10) + 5);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-18.html", card1pic, card2pic, -1, -1);
						}
					}
				}
				break;
			}
			case "30846-20.html":
			{
				if (qs.isStarted() && ((qs.getMemoState() % 10) == 7) && ((qs.getMemoState() / 1000) == 0))
				{
					qs.setMemoState((((qs.getMemoState() / 10) + 1) * 10) + 4);
					qs.setMemoStateEx(1, 0);
					htmltext = evt;
				}
				break;
			}
			case "30846-21.html":
			{
				if (qs.isStarted() && ((qs.getMemoState() % 10) == 7) && ((qs.getMemoState() / 1000) == 0))
				{
					int i0 = qs.getMemoState() / 10;
					if (i0 == 0)
					{
						giveAdena(player, 40000, true);
					}
					else if (i0 == 1)
					{
						giveAdena(player, 80000, true);
					}
					else if (i0 == 2)
					{
						giveAdena(player, 110000, true);
						giveItems(player, SCROLL_ENCHANT_WEAPON_D_GRADE);
					}
					else if (i0 == 3)
					{
						giveAdena(player, 199000, true);
						giveItems(player, SCROLL_ENCHANT_WEAPON_C_GRADE);
					}
					else if (i0 == 4)
					{
						giveAdena(player, 388000, true);
						int rdn = getRandom(18) + 1;
						if (rdn == 1)
						{
							giveItems(player, RECIPE_GREAT_SWORD_60);
						}
						else if (rdn == 2)
						{
							giveItems(player, RECIPE_HEAVY_WAR_AXE_60);
						}
						else if (rdn == 3)
						{
							giveItems(player, RECIPE_SPRITES_STAFF_60);
						}
						else if (rdn == 4)
						{
							giveItems(player, RECIPE_KESHANBERK_60);
						}
						else if (rdn == 5)
						{
							giveItems(player, RECIPE_SWORD_OF_VALHALLA_60);
						}
						else if (rdn == 6)
						{
							giveItems(player, RECIPE_KRIS_60);
						}
						else if (rdn == 7)
						{
							giveItems(player, RECIPE_HELL_KNIFE_60);
						}
						else if (rdn == 8)
						{
							giveItems(player, RECIPE_ARTHRO_NAIL_60);
						}
						else if (rdn == 9)
						{
							giveItems(player, RECIPE_DARK_ELVEN_LONG_BOW_60);
						}
						else if (rdn == 10)
						{
							giveItems(player, RECIPE_GREAT_AXE_60);
						}
						else if (rdn == 11)
						{
							giveItems(player, RECIPE_SWORD_OF_DAMASCUS_60);
						}
						else if (rdn == 12)
						{
							giveItems(player, RECIPE_LANCE_60);
						}
						else if (rdn == 13)
						{
							giveItems(player, RECIPE_DEADMANS_GLORY_60);
						}
						else if (rdn == 14)
						{
							giveItems(player, RECIPE_ART_OF_BATTLE_AXE_60);
						}
						else if (rdn == 15)
						{
							giveItems(player, RECIPE_TAFF_OF_EVIL_SPIRITS_60);
						}
						else if (rdn == 16)
						{
							giveItems(player, RECIPE_DEMONS_DAGGER_60);
						}
						else if (rdn == 17)
						{
							giveItems(player, RECIPE_BELLION_CESTUS_60);
						}
						else if (rdn == 18)
						{
							giveItems(player, RECIPE_BOW_OF_PERIL_60);
						}
					}
					else if (i0 == 5)
					{
						giveAdena(player, 675000, true);
						int rnd = getRandom(18) + 1;
						if (rnd == 1)
						{
							giveItems(player, GREAT_SWORD_BLADE);
						}
						else if (rnd == 2)
						{
							giveItems(player, GREAT_AXE_HEAD);
						}
						else if (rnd == 3)
						{
							giveItems(player, DARK_ELVEN_LONGBOW_SHAFT);
						}
						else if (rnd == 4)
						{
							giveItems(player, SWORD_OF_VALHALLA_BLADE);
						}
						else if (rnd == 5)
						{
							giveItems(player, ARTHRO_NAIL_BLADE);
						}
						else if (rnd == 6)
						{
							giveItems(player, SPRITES_STAFF_HEAD);
						}
						else if (rnd == 7)
						{
							giveItems(player, KRIS_EDGE);
						}
						else if (rnd == 8)
						{
							giveItems(player, KESHANBERK_BLADE);
						}
						else if (rnd == 9)
						{
							giveItems(player, HEAVY_WAR_AXE_HEAD);
						}
						else if (rnd == 10)
						{
							giveItems(player, HELL_KNIFE_EDGE);
						}
						else if (rnd == 11)
						{
							giveItems(player, SWORD_OF_DAMASCUS_BLADE);
						}
						else if (rnd == 12)
						{
							giveItems(player, LANCE_BLADE);
						}
						else if (rnd == 13)
						{
							giveItems(player, BELLION_CESTUS_EDGE);
						}
						else if (rnd == 14)
						{
							giveItems(player, EVIL_SPIRIT_HEAD);
						}
						else if (rnd == 15)
						{
							giveItems(player, DEADMANS_GLORY_STONE);
						}
						else if (rnd == 16)
						{
							giveItems(player, ART_OF_BATTLE_AXE_BLADE);
						}
						else if (rnd == 17)
						{
							giveItems(player, DEMONS_DAGGER_EDGE);
						}
						else if (rnd == 18)
						{
							giveItems(player, BOW_OF_PERIL_SHAFT);
						}
					}
					else if (i0 == 6)
					{
						giveAdena(player, 1284000, true);
						giveItems(player, SCROLL_ENCHANT_WEAPON_B_GRADE);
						giveItems(player, SCROLL_ENCHANT_ARMOR_B_GRADE);
					}
					
					qs.setMemoState(1);
					qs.setMemoStateEx(1, 0);
					htmltext = evt;
				}
				break;
			}
			case "30846-21a.html":
			{
				if (qs.isStarted() && qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "30846-22.html":
			{
				if (qs.isStarted() && ((qs.getMemoState() % 10) == 1))
				{
					if (getQuestItemsCount(player, SPIRIT_BEAD) >= 1)
					{
						takeItems(player, SPIRIT_BEAD, 1);
						qs.setMemoState(1005);
						htmltext = evt;
					}
					else
					{
						htmltext = "30846-22a.html";
					}
				}
				break;
			}
			case "30846-25.html":
			{
				if (qs.isStarted() && qs.isMemoState(1005))
				{
					int card1pic = qs.getMemoStateEx(1);
					if (card1pic < 0)
					{
						card1pic = 0;
					}
					
					int card1 = card1pic % 10;
					int i2 = (card1pic - card1) / 10;
					int rnd1 = getRandom(2) + 1;
					int rnd2 = getRandom(5) + 1;
					int card2pic = (rnd1 * 10) + rnd2;
					if (rnd1 == i2)
					{
						int i3 = rnd2 + card1;
						if (((i3 % 5) == 0) && (i3 != 10))
						{
							qs.setMemoState(1);
							qs.setMemoStateEx(1, 0);
							giveAdena(player, 800, true);
							htmltext = getHtml(player, "30846-25.html", card1pic, card2pic, -1, card1);
						}
						else
						{
							qs.setMemoState(1006);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-24.html", card1pic, card2pic, -1, -1);
						}
					}
					else if (rnd1 != i2)
					{
						if ((rnd2 == 5) || (card1 == 5))
						{
							qs.setMemoState(1);
							qs.setMemoStateEx(1, 0);
							giveAdena(player, 800, true);
							htmltext = getHtml(player, "30846-25.html", card1pic, card2pic, -1, -1);
						}
						else
						{
							qs.setMemoState(1006);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-24.html", card1pic, card2pic, -1, -1);
						}
					}
				}
				break;
			}
			case "30846-29.html":
			{
				if (qs.isStarted() && qs.isMemoState(1006))
				{
					int card1pic = Math.Max(qs.getMemoStateEx(1), 0);
					int i1 = card1pic % 10;
					int i2 = (card1pic - i1) / 10;
					int rnd1 = getRandom(2) + 1;
					int rnd2 = getRandom(5) + 1;
					int card2pic = (rnd1 * 10) + rnd2;
					if (rnd1 == i2)
					{
						int i3 = rnd2 + i1;
						if (((i3 % 5) == 0) && (i3 != 10))
						{
							qs.setMemoState(1);
							qs.setMemoStateEx(1, 0);
							htmltext = getHtml(player, "30846-29.html", card1pic, card2pic, 0, -1);
						}
						else
						{
							qs.setMemoState(1005);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-28.html", card1pic, card2pic, 0, -1);
						}
					}
					else if (rnd1 != i2)
					{
						if ((rnd2 == 5) || (i1 == 5))
						{
							qs.setMemoState(1);
							qs.setMemoStateEx(1, 0);
							htmltext = getHtml(player, "30846-29.html", card1pic, card2pic, 0, -1);
						}
						else
						{
							qs.setMemoState(1005);
							qs.setMemoStateEx(1, card2pic);
							htmltext = getHtml(player, "30846-28.html", card1pic, card2pic, 0, -1);
						}
					}
				}
				break;
			}
			case "30846-30.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true);
					htmltext = evt;
				}
				break;
			}
			case "30846-31.html":
			case "30846-32.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		List<Player> players = new();
		if (isCollecting(killer))
		{
			players.Add(killer);
			players.Add(killer);
		}
		
		if (killer.isInParty())
		{
			foreach (Player partyMember in killer.getParty().getMembers())
			{
				if (isCollecting(partyMember))
				{
					players.Add(partyMember);
				}
			}
		}
		
		if (players.Count==0)
		{
			return;
		}
		
		Player rewardedPlayer = getRandomEntry(players);
		if (!LocationUtil.checkIfInRange(1500, npc, rewardedPlayer, false))
		{
			return;
		}
		
		int rnd = getRandom(1000);
		int npcId = npc.getId();
		
		
		if (npcId == SPITEFUL_SOUL_LEADER)
		{
			giveItems(rewardedPlayer, SPIRIT_BEAD, rnd < SPITEFUL_SOUL_LEADER_CHANCE ? 2 : 1);
			rewardedPlayer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			return;
		}
		
		if (rnd < MONSTERS[npcId])
		{
			giveItems(rewardedPlayer, SPIRIT_BEAD, 1);
			rewardedPlayer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private bool isCollecting(Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted())
		{
			return false;
		}
		
		int memoState = qs.getMemoState();
		return (memoState >= 1) && (memoState <= 4);
	}
	
	private string getHtml(Player player, string htmlName, int card1pic, int card2pic, int winCount, int card1)
	{
		string html = getHtm(player, htmlName);
		html = html.Replace("<?card1pic?>", Convert.ToString(card1pic));
		html = html.Replace("<?card2pic?>", Convert.ToString(card2pic));
		html = html.Replace("<?name?>", player.getName());
		if (winCount >= 0)
		{
			html = html.Replace("<?wincount?>", Convert.ToString(winCount));
		}
		
		if (card1 >= 0)
		{
			html = html.Replace("<?card1?>", Convert.ToString(card1));
		}
		
		return html;
	}
}
