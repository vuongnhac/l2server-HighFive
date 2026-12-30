#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00662_AGameOfCards : Quest
{
	
	private const int KLUMP = 30845;
	
	
	private const int RED_GEM = 8765;
	private const int ZIGGOS_GEMSTONE = 8868;
	
	
	private const int MIN_LEVEL = 61;
	private const int REQUIRED_CHIP_COUNT = 50;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00662_AGameOfCards()
 {
		MONSTERS.Add(20672, 357); 
		MONSTERS.Add(20673, 357); 
		MONSTERS.Add(20674, 583); 
		MONSTERS.Add(20677, 435); 
		MONSTERS.Add(20955, 358); 
		MONSTERS.Add(20958, 283); 
		MONSTERS.Add(20959, 455); 
		MONSTERS.Add(20961, 365); 
		MONSTERS.Add(20962, 348); 
		MONSTERS.Add(20965, 457); 
		MONSTERS.Add(20966, 493); 
		MONSTERS.Add(20968, 418); 
		MONSTERS.Add(20972, 350); 
		MONSTERS.Add(20973, 453); 
		MONSTERS.Add(21002, 315); 
		MONSTERS.Add(21004, 320); 
		MONSTERS.Add(21006, 335); 
		MONSTERS.Add(21008, 462); 
		MONSTERS.Add(21010, 397); 
		MONSTERS.Add(21109, 507); 
		MONSTERS.Add(21112, 552); 
		MONSTERS.Add(21114, 587); 
		MONSTERS.Add(21116, 812); 
		MONSTERS.Add(21278, 483); 
		MONSTERS.Add(21279, 483); 
		MONSTERS.Add(21280, 483); 
		MONSTERS.Add(21286, 515); 
		MONSTERS.Add(21287, 515); 
		MONSTERS.Add(21288, 515); 
		MONSTERS.Add(21508, 493); 
		MONSTERS.Add(21510, 527); 
		MONSTERS.Add(21513, 562); 
		MONSTERS.Add(21515, 598); 
		MONSTERS.Add(21520, 458); 
		MONSTERS.Add(21526, 552); 
		MONSTERS.Add(21530, 488); 
		MONSTERS.Add(21535, 573); 
		MONSTERS.Add(18001, 232); 
	}
	
	public Q00662_AGameOfCards()
	{
		Id=662;
		addStartNpc(KLUMP);
		addTalkId(KLUMP);
		addKillId(MONSTERS.Keys.ToArray());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (!evt.Equals("30845-03.htm") && !qs.isStarted())
		{
			return null;
		}
		
		string htmltext = null;
		
		switch (evt)
		{
			case "30845-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "30845-06.html":
			case "30845-08.html":
			case "30845-09.html":
			case "30845-09a.html":
			case "30845-09b.html":
			case "30845-10.html":
			{
				htmltext = evt;
				break;
			}
			case "30845-07.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "return":
			{
				htmltext = getQuestItemsCount(player, RED_GEM) < REQUIRED_CHIP_COUNT ? "30845-04.html" : "30845-05.html";
				break;
			}
			case "30845-11.html":
			{
				if (getQuestItemsCount(player, RED_GEM) >= REQUIRED_CHIP_COUNT)
				{
					int i1 = 0;
					int i2 = 0;
					int i3 = 0;
					int i4 = 0;
					int i5 = 0;
					for(int attempts=0;attempts<1024 && ((i1 == i2) || (i1 == i3) || (i1 == i4) || (i1 == i5) || (i2 == i3) || (i2 == i4) || (i2 == i5) || (i3 == i4) || (i3 == i5) || (i4 == i5));attempts++)
					{
						i1 = getRandom(70) + 1;
						i2 = getRandom(70) + 1;
						i3 = getRandom(70) + 1;
						i4 = getRandom(70) + 1;
						i5 = getRandom(70) + 1;
					}
					
					if (i1 >= 57)
					{
						i1 -= 56;
					}
					else if (i1 >= 43)
					{
						i1 -= 42;
					}
					else if (i1 >= 29)
					{
						i1 -= 28;
					}
					else if (i1 >= 15)
					{
						i1 -= 14;
					}
					
					if (i2 >= 57)
					{
						i2 -= 56;
					}
					else if (i2 >= 43)
					{
						i2 -= 42;
					}
					else if (i2 >= 29)
					{
						i2 -= 28;
					}
					else if (i2 >= 15)
					{
						i2 -= 14;
					}
					
					if (i3 >= 57)
					{
						i3 -= 56;
					}
					else if (i3 >= 43)
					{
						i3 -= 42;
					}
					else if (i3 >= 29)
					{
						i3 -= 28;
					}
					else if (i3 >= 15)
					{
						i3 -= 14;
					}
					
					if (i4 >= 57)
					{
						i4 -= 56;
					}
					else if (i4 >= 43)
					{
						i4 -= 42;
					}
					else if (i4 >= 29)
					{
						i4 -= 28;
					}
					else if (i4 >= 15)
					{
						i4 -= 14;
					}
					
					if (i5 >= 57)
					{
						i5 -= 56;
					}
					else if (i5 >= 43)
					{
						i5 -= 42;
					}
					else if (i5 >= 29)
					{
						i5 -= 28;
					}
					else if (i5 >= 15)
					{
						i5 -= 14;
					}
					
					qs.set("v1", (i4 * 1000000) + (i3 * 10000) + (i2 * 100) + i1);
					qs.set("ExMemoState", i5);
					takeItems(player, RED_GEM, REQUIRED_CHIP_COUNT);
					htmltext = evt;
				}
				break;
			}
			case "turncard1":
			case "turncard2":
			case "turncard3":
			case "turncard4":
			case "turncard5":
			{
				int cond = qs.getInt("v1");
				int i1 = qs.getInt("ExMemoState");
				int i5 = i1 % 100;
				int i9 = i1 / 100;
				i1 = cond % 100;
				int i2 = (cond % 10000) / 100;
				int i3 = (cond % 1000000) / 10000;
				int i4 = (cond % 100000000) / 1000000;
				switch (evt)
				{
					case "turncard1":
					{
						if ((i9 % 2) < 1)
						{
							i9 += 1;
						}
						
						if ((i9 % 32) < 31)
						{
							qs.set("ExMemoState", (i9 * 100) + i5);
						}
						break;
					}
					case "turncard2":
					{
						if ((i9 % 4) < 2)
						{
							i9 += 2;
						}
						
						if ((i9 % 32) < 31)
						{
							qs.set("ExMemoState", (i9 * 100) + i5);
						}
						break;
					}
					case "turncard3":
					{
						if ((i9 % 8) < 4)
						{
							i9 += 4;
						}
						
						if ((i9 % 32) < 31)
						{
							qs.set("ExMemoState", (i9 * 100) + i5);
						}
						break;
					}
					case "turncard4":
					{
						if ((i9 % 16) < 8)
						{
							i9 += 8;
						}
						
						if ((i9 % 32) < 31)
						{
							qs.set("ExMemoState", (i9 * 100) + i5);
						}
						break;
					}
					case "turncard5":
					{
						if ((i9 % 32) < 16)
						{
							i9 += 16;
						}
						
						if ((i9 % 32) < 31)
						{
							qs.set("ExMemoState", (i9 * 100) + i5);
						}
						break;
					}
				}
				
				if ((i9 % 32) < 31)
				{
					htmltext = getHtm(player, "30845-12.html");
				}
				else if ((i9 % 32) == 31)
				{
					int i6 = 0;
					int i8 = 0;
					if ((i1 >= 1) && (i1 <= 14) && (i2 >= 1) && (i2 <= 14) && (i3 >= 1) && (i3 <= 14) && (i4 >= 1) && (i4 <= 14) && (i5 >= 1) && (i5 <= 14))
					{
						if (i1 == i2)
						{
							i6 += 10;
							i8 += 8;
						}
						
						if (i1 == i3)
						{
							i6 += 10;
							i8 += 4;
						}
						
						if (i1 == i4)
						{
							i6 += 10;
							i8 += 2;
						}
						
						if (i1 == i5)
						{
							i6 += 10;
							i8 += 1;
						}
						
						if ((i6 % 100) < 10)
						{
							if ((i8 % 16) < 8)
							{
								if (((i8 % 8) < 4) && (i2 == i3))
								{
									i6 += 10;
									i8 += 4;
								}
								
								if (((i8 % 4) < 2) && (i2 == i4))
								{
									i6 += 10;
									i8 += 2;
								}
								
								if (((i8 % 2) < 1) && (i2 == i5))
								{
									i6 += 10;
									i8 += 1;
								}
							}
						}
						else if (((i6 % 10) == 0) && ((i8 % 16) < 8))
						{
							if (((i8 % 8) < 4) && (i2 == i3))
							{
								i6 += 1;
								i8 += 4;
							}
							
							if (((i8 % 4) < 2) && (i2 == i4))
							{
								i6 += 1;
								i8 += 2;
							}
							
							if (((i8 % 2) < 1) && (i2 == i5))
							{
								i6 += 1;
								i8 += 1;
							}
						}
						
						if ((i6 % 100) < 10)
						{
							if ((i8 % 8) < 4)
							{
								if (((i8 % 4) < 2) && (i3 == i4))
								{
									i6 += 10;
									i8 += 2;
								}
								
								if (((i8 % 2) < 1) && (i3 == i5))
								{
									i6 += 10;
									i8 += 1;
								}
							}
						}
						else if (((i6 % 10) == 0) && ((i8 % 8) < 4))
						{
							if (((i8 % 4) < 2) && (i3 == i4))
							{
								i6 += 1;
								i8 += 2;
							}
							
							if (((i8 % 2) < 1) && (i3 == i5))
							{
								i6 += 1;
								i8 += 1;
							}
						}
						
						if ((i6 % 100) < 10)
						{
							if (((i8 % 4) < 2) && ((i8 % 2) < 1) && (i4 == i5))
							{
								i6 += 10;
								i8 += 1;
							}
						}
						else if (((i6 % 10) == 0) && ((i8 % 4) < 2) && ((i8 % 2) < 1) && (i4 == i5))
						{
							i6 += 1;
							i8 += 1;
						}
					}
					
					if (i6 == 40)
					{
						giveItems(player, ZIGGOS_GEMSTONE, 43);
						giveItems(player, 959, 3);
						giveItems(player, 729, 1);
						qs.set("ExMemoState", 0);
						qs.set("v1", 0);
						htmltext = getHtm(player, "30845-13.html");
					}
					else if (i6 == 30)
					{
						giveItems(player, 959, 2);
						giveItems(player, 951, 2);
						qs.set("ExMemoState", 0);
						qs.set("v1", 0);
						htmltext = getHtm(player, "30845-14.html");
					}
					else if ((i6 == 21) || (i6 == 12))
					{
						giveItems(player, 729, 1);
						giveItems(player, 947, 2);
						giveItems(player, 955, 1);
						qs.set("ExMemoState", 0);
						qs.set("v1", 0);
						htmltext = getHtm(player, "30845-15.html");
					}
					else if (i6 == 20)
					{
						giveItems(player, 951, 2);
						qs.set("ExMemoState", 0);
						qs.set("v1", 0);
						htmltext = getHtm(player, "30845-16.html");
					}
					else if (i6 == 11)
					{
						giveItems(player, 951, 1);
						qs.set("ExMemoState", 0);
						qs.set("v1", 0);
						htmltext = getHtm(player, "30845-17.html");
					}
					else if (i6 == 10)
					{
						giveItems(player, 956, 2);
						qs.set("ExMemoState", 0);
						qs.set("v1", 0);
						htmltext = getHtm(player, "30845-18.html");
					}
					else if (i6 == 0)
					{
						qs.set("ExMemoState", 0);
						qs.set("v1", 0);
						htmltext = getHtm(player, "30845-19.html");
					}
				}
				
				if (htmltext != null)
				{
					if ((i9 % 2) < 1)
					{
						htmltext = htmltext.Replace("FontColor1", "FFFF00");
						htmltext = htmltext.Replace("Cell1", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor1", "FF6F6F");
						htmltext = setHtml(htmltext, i1, "Cell1");
					}
					
					if ((i9 % 4) < 2)
					{
						htmltext = htmltext.Replace("FontColor2", "FFFF00");
						htmltext = htmltext.Replace("Cell2", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor2", "FF6F6F");
						htmltext = setHtml(htmltext, i2, "Cell2");
					}
					
					if ((i9 % 8) < 4)
					{
						htmltext = htmltext.Replace("FontColor3", "FFFF00");
						htmltext = htmltext.Replace("Cell3", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor3", "FF6F6F");
						htmltext = setHtml(htmltext, i3, "Cell3");
					}
					
					if ((i9 % 16) < 8)
					{
						htmltext = htmltext.Replace("FontColor4", "FFFF00");
						htmltext = htmltext.Replace("Cell4", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor4", "FF6F6F");
						htmltext = setHtml(htmltext, i4, "Cell4");
					}
					
					if ((i9 % 32) < 16)
					{
						htmltext = htmltext.Replace("FontColor5", "FFFF00");
						htmltext = htmltext.Replace("Cell5", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor5", "FF6F6F");
						htmltext = setHtml(htmltext, i5, "Cell5");
					}
				}
				break;
			}
			case "playagain":
			{
				htmltext = getQuestItemsCount(player, RED_GEM) < REQUIRED_CHIP_COUNT ? "30845-21.html" : "30845-20.html";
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
				htmltext = player.getLevel() < MIN_LEVEL ? "30845-02.html" : "30845-01.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (qs.isCond(1))
				{
					htmltext = getQuestItemsCount(player, RED_GEM) < REQUIRED_CHIP_COUNT ? "30845-04.html" : "30845-05.html";
				}
				else if (qs.getInt("ExMemoState") != 0)
				{
					int i0 = qs.getInt("v1");
					int i1 = qs.getInt("ExMemoState");
					int i5 = i1 % 100;
					int i9 = i1 / 100;
					i1 = i0 % 100;
					int i2 = (i0 % 10000) / 100;
					int i3 = (i0 % 1000000) / 10000;
					int i4 = (i0 % 100000000) / 1000000;
					htmltext = getHtm(player, "30845-11a.html");
					if ((i9 % 2) < 1)
					{
						htmltext = htmltext.Replace("FontColor1", "FFFF00");
						htmltext = htmltext.Replace("Cell1", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor1", "FF6F6F");
						htmltext = setHtml(htmltext, i1, "Cell1");
					}
					
					if ((i9 % 4) < 2)
					{
						htmltext = htmltext.Replace("FontColor2", "FFFF00");
						htmltext = htmltext.Replace("Cell2", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor2", "FF6F6F");
						htmltext = setHtml(htmltext, i2, "Cell2");
					}
					
					if ((i9 % 8) < 4)
					{
						htmltext = htmltext.Replace("FontColor3", "FFFF00");
						htmltext = htmltext.Replace("Cell3", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor3", "FF6F6F");
						htmltext = setHtml(htmltext, i3, "Cell3");
					}
					
					if ((i9 % 16) < 8)
					{
						htmltext = htmltext.Replace("FontColor4", "FFFF00");
						htmltext = htmltext.Replace("Cell4", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor4", "FF6F6F");
						htmltext = setHtml(htmltext, i4, "Cell4");
					}
					
					if ((i9 % 32) < 16)
					{
						htmltext = htmltext.Replace("FontColor5", "FFFF00");
						htmltext = htmltext.Replace("Cell5", "?");
					}
					else
					{
						htmltext = htmltext.Replace("FontColor5", "FF6F6F");
						htmltext = setHtml(htmltext, i5, "Cell5");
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
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		if (getRandom(1000) >= MONSTERS[npc.getId()])
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, RED_GEM, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private static string setHtml(string htmltext, int var, string regex)
	{
		string replacement = null;
		switch (var)
		{
			case 1:
			{
				replacement = "!";
				break;
			}
			case 2:
			{
				replacement = "=";
				break;
			}
			case 3:
			{
				replacement = "T";
				break;
			}
			case 4:
			{
				replacement = "V";
				break;
			}
			case 5:
			{
				replacement = "O";
				break;
			}
			case 6:
			{
				replacement = "P";
				break;
			}
			case 7:
			{
				replacement = "S";
				break;
			}
			case 8:
			{
				replacement = "E";
				break;
			}
			case 9:
			{
				replacement = "H";
				break;
			}
			case 10:
			{
				replacement = "A";
				break;
			}
			case 11:
			{
				replacement = "R";
				break;
			}
			case 12:
			{
				replacement = "D";
				break;
			}
			case 13:
			{
				replacement = "I";
				break;
			}
			case 14:
			{
				replacement = "N";
				break;
			}
			default:
			{
				replacement = "ERROR";
				break;
			}
		}
		
		return htmltext.Replace(regex, replacement);
	}
}
