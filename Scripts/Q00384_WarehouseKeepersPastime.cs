#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00384_WarehouseKeepersPastime : Quest
{
	
	private const int CLIFF = 30182;
	private const int WAREHOUSE_CHIEF_BAXT = 30685;
	
	
	private const int DUST_WIND = 20242;
	private const int INNERSEN = 20950;
	private const int CONGERER = 20774;
	private const int CARINKAIN = 20635;
	private const int CONNABI = 20947;
	private const int HUNTER_GARGOYLE = 20241;
	private const int NIGHTMARE_GUIDE = 20942;
	private const int DRAGON_BEARER_WARRIOR = 20759;
	private const int DRAGON_BEARER_CHIEF = 20758;
	private const int DUST_WIND_HOLD = 20281;
	private const int WEIRD_DRAKE = 20605;
	private const int THUNDER_WYRM_HOLD = 20282;
	private const int CADEINE = 20945;
	private const int CONGERER_LORD = 20773;
	private const int DRAGON_BEARER_ARCHER = 20760;
	private const int NIGHTMARE_LORD = 20944;
	private const int SANHIDRO = 20946;
	private const int GIANT_MONSTEREYE = 20556;
	private const int BARTAL = 20948;
	private const int HUNTER_GARGOYLE_HOLD = 20286;
	private const int ROT_GOLEM = 20559;
	private const int GRAVE_GUARD = 20668;
	private const int TULBEN = 20677;
	private const int NIGHTMARE_KEEPER = 20943;
	private const int LUMINUN = 20949;
	private const int THUNDER_WYRM = 20243;
	
	
	private const int Q_IRONGATE_MEDAL = 5964;
	
	
	private const int MOONSTONE_EARING = 852;
	private const int DRAKE_LEATHER_BOOTS = 2437;
	private const int DRAKE_LEATHER_MAIL = 401;
	private const int MOLD_HARDENER = 4041;
	private const int NECKLACE_OF_MERMAID = 917;
	private const int SCRL_OF_ENCH_AM_C = 952;
	private const int BLACKSMITH_S_FRAME = 1892;
	private const int SCRL_OF_ENCH_WP_C = 951;
	private const int ORIHARUKON = 1893;
	private const int SAMURAI_LONGSWORD = 135;
	private const int AQUASTONE_RING = 883;
	private const int SYNTHESIS_COKES = 1888;
	private const int MITHIRL_ALLOY = 1890;
	private const int GREAT_HELMET = 500;
	private const int VARNISH_OF_PURITY = 1887;
	private const int BLESSED_GLOVES = 2463;
	private const int CRAFTED_LEATHER = 1894;
	
	public Q00384_WarehouseKeepersPastime()
	{
		Id=384;
		addStartNpc(CLIFF);
		addTalkId(CLIFF, WAREHOUSE_CHIEF_BAXT);
		addKillId(DUST_WIND, INNERSEN, CONGERER, CARINKAIN, CONNABI, HUNTER_GARGOYLE, NIGHTMARE_GUIDE, DRAGON_BEARER_WARRIOR, DRAGON_BEARER_CHIEF, DUST_WIND_HOLD, WEIRD_DRAKE, THUNDER_WYRM_HOLD, CADEINE, CONGERER_LORD, DRAGON_BEARER_ARCHER, NIGHTMARE_LORD, SANHIDRO, GIANT_MONSTEREYE, BARTAL, HUNTER_GARGOYLE_HOLD, ROT_GOLEM, GRAVE_GUARD, TULBEN, NIGHTMARE_KEEPER, LUMINUN, THUNDER_WYRM);
		registerQuestItems(Q_IRONGATE_MEDAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs != null)
		{
			if (evt.Contains(".htm"))
			{
				return evt;
			}
			
			switch (npc.getId())
			{
				case CLIFF:
				{
					if (evt.Equals("QUEST_ACCEPTED"))
					{
						player.Sounds.Add("ITEMSOUND_QUEST_ACCEPT");
						qs.setMemoState(384);
						qs.startQuest();
						qs.showQuestionMark(384);
						player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
						return "30182-05.htm";
					}
					
					int ask = int.Parse(evt);
					switch (ask)
					{
						case 3:
						{
							return "30182-09a.htm";
						}
						case 4:
						{
							return "30182-02.htm";
						}
						case 5:
						{
							if (npc.getId() != CLIFF)
							{
								return getNoQuestMsg(player);
							}
							
							return "30182-03.htm";
						}
						case 6:
						{
							qs.exitQuest(true);
							return "30182-08.html";
						}
						case 9:
						{
							return "30182-09.html";
						}
						case 7:
						{
							if (getQuestItemsCount(player, Q_IRONGATE_MEDAL) >= 10)
							{
								takeItems(player, Q_IRONGATE_MEDAL, 10);
								qs.setMemoState(10);
								createBingoBoard(qs);
								return "30182-10.html";
							}
							
							return "30182-11.html";
						}
						case 8:
						{
							if (getQuestItemsCount(player, Q_IRONGATE_MEDAL) >= 100)
							{
								takeItems(player, Q_IRONGATE_MEDAL, 100);
								qs.setMemoState(20);
								createBingoBoard(qs);
								return "30182-12.html";
							}
							
							return "30182-11.html";
						}
						case 10:
						case 11:
						case 12:
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
						{
							selectBingoNumber(qs, (ask - 10) + 1);
							return fillBoard(qs, getHtm(player, "30182-13.html"));
						}
						case 19:
						case 20:
						case 21:
						case 22:
						case 23:
						case 24:
						case 25:
						case 26:
						case 27:
						{
							return takeHtml(player, qs, (ask - 18), CLIFF);
						}
						case 55:
						case 56:
						case 57:
						case 58:
						case 59:
						case 60:
						case 61:
						case 62:
						case 63:
						{
							return beforeReward(player, qs, (ask - 54), CLIFF);
						}
					}
					break;
				}
				case WAREHOUSE_CHIEF_BAXT:
				{
					int ask = int.Parse(evt);
					switch (ask)
					{
						case 3:
						{
							return "30685-09a.html";
						}
						case 6:
						{
							qs.exitQuest(true);
							return "30685-08.html";
						}
						case 9:
						{
							return "30685-09.html";
						}
						case 7:
						{
							if (getQuestItemsCount(player, Q_IRONGATE_MEDAL) >= 10)
							{
								takeItems(player, Q_IRONGATE_MEDAL, 10);
								qs.setMemoState(10);
								createBingoBoard(qs);
								return "30685-10.html";
							}
							
							return "30685-11.html";
						}
						case 8:
						{
							if (getQuestItemsCount(player, Q_IRONGATE_MEDAL) >= 100)
							{
								takeItems(player, Q_IRONGATE_MEDAL, 100);
								qs.setMemoState(20);
								createBingoBoard(qs);
								return "30685-12.html";
							}
							
							return "30685-11.html";
						}
						case 10:
						case 11:
						case 12:
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
						{
							selectBingoNumber(qs, (ask - 9));
							return fillBoard(qs, getHtm(player, "30685-13.html"));
						}
						case 19:
						case 20:
						case 21:
						case 22:
						case 23:
						case 24:
						case 25:
						case 26:
						case 27:
						{
							return takeHtml(player, qs, (ask - 18), WAREHOUSE_CHIEF_BAXT);
						}
						case 55:
						case 56:
						case 57:
						case 58:
						case 59:
						case 60:
						case 61:
						case 62:
						case 63:
						{
							return beforeReward(player, qs, (ask - 54), WAREHOUSE_CHIEF_BAXT);
						}
					}
					break;
				}
			}
		}
		
		return null;
	}
	
	private string takeHtml(Player player, QuestState qs, int num, int npcId)
	{
		string html = null;
		int i3;
		if (!isSelectedBingoNumber(qs, num))
		{
			selectBingoNumber(qs, num);
			i3 = getBingoSelectCount(qs);
			if (i3 == 2)
			{
				html = getHtm(player, npcId + "-14.html");
			}
			else if (i3 == 3)
			{
				html = getHtm(player, npcId + "-16.html");
			}
			else if (i3 == 4)
			{
				html = getHtm(player, npcId + "-18.html");
			}
			else if (i3 == 5)
			{
				html = getHtm(player, npcId + "-20.html");
			}
			
			return fillBoard(qs, html);
		}
		
		i3 = getBingoSelectCount(qs);
		if (i3 == 1)
		{
			html = getHtm(player, npcId + "-15.html");
		}
		else if (i3 == 2)
		{
			html = getHtm(player, npcId + "-17.html");
		}
		else if (i3 == 3)
		{
			html = getHtm(player, npcId + "-19.html");
		}
		else if (i3 == 4)
		{
			html = getHtm(player, npcId + "-21.html");
		}
		
		return fillBoard(qs, html);
	}
	
	private string fillBoard(QuestState qs, string html)
	{
		string result = html;
		for (int i0 = 0; i0 < 9; i0 += 1)
		{
			int i1 = getNumberFromBingoBoard(qs, i0);
			if (isSelectedBingoNumber(qs, i1))
			{
				result = result.Replace("<?Cell" + (i0 + 1) + "?>", Convert.ToString(i1));
			}
			else
			{
				result = result.Replace("<?Cell" + (i0 + 1) + "?>", "?");
			}
		}
		
		return result;
	}
	
	private string colorBoard(QuestState qs, string html)
	{
		string result = html;
		for (int i0 = 0; i0 < 9; i0 += 1)
		{
			int i1 = getNumberFromBingoBoard(qs, i0);
			result = result.Replace("<?FontColor" + (i0 + 1) + "?>", (isSelectedBingoNumber(qs, i1)) ? "ff0000" : "ffffff");
			result = result.Replace("<?Cell" + (i0 + 1) + "?>", Convert.ToString(i1));
		}
		
		return result;
	}
	
	private string beforeReward(Player player, QuestState qs, int num, int npcId)
	{
		if (!isSelectedBingoNumber(qs, num))
		{
			selectBingoNumber(qs, num);
			int i3 = getMatchedBingoLineCount(qs);
			string html;
			if ((i3 == 3) && ((getBingoSelectCount(qs)) == 6))
			{
				reward(player, qs, i3);
				html = getHtm(player, npcId + "-22.html");
			}
			else if ((i3 == 0) && (getBingoSelectCount(qs) == 6))
			{
				reward(player, qs, i3);
				html = getHtm(player, npcId + "-24.html");
			}
			else
			{
				html = getHtm(player, npcId + "-23.html");
			}
			
			return colorBoard(qs, html);
		}
		
		return fillBoard(qs, getHtm(player, npcId + "-25.html"));
	}
	
	private void reward(Player player, QuestState qs, int i3)
	{
		if (i3 == 3)
		{
			if (qs.getMemoState() == 10)
			{
				int random = getRandom(100);
				if (random < 16)
				{
					giveItems(player, SYNTHESIS_COKES, 1);
				}
				else if (random < 32)
				{
					giveItems(player, VARNISH_OF_PURITY, 1);
				}
				else if (random < 50)
				{
					giveItems(player, CRAFTED_LEATHER, 1);
				}
				else if (random < 80)
				{
					giveItems(player, SCRL_OF_ENCH_AM_C, 1);
				}
				else if (random < 89)
				{
					giveItems(player, MITHIRL_ALLOY, 1);
				}
				else if (random < 98)
				{
					giveItems(player, ORIHARUKON, 1);
				}
				else
				{
					giveItems(player, SCRL_OF_ENCH_WP_C, 1);
				}
			}
			else if (qs.getMemoState() == 20)
			{
				int random = getRandom(100);
				if (random < 50)
				{
					giveItems(player, AQUASTONE_RING, 1);
				}
				else if (random < 80)
				{
					giveItems(player, SCRL_OF_ENCH_WP_C, 1);
				}
				else if (random < 98)
				{
					giveItems(player, MOONSTONE_EARING, 1);
				}
				else
				{
					giveItems(player, DRAKE_LEATHER_MAIL, 1);
				}
			}
		}
		else if (i3 == 0)
		{
			if (qs.getMemoState() == 10)
			{
				int random = getRandom(100);
				if (random < 50)
				{
					giveItems(player, MOLD_HARDENER, 1);
				}
				else if (random < 80)
				{
					giveItems(player, SCRL_OF_ENCH_AM_C, 1);
				}
				else if (random < 98)
				{
					giveItems(player, BLACKSMITH_S_FRAME, 1);
				}
				else
				{
					giveItems(player, NECKLACE_OF_MERMAID, 1);
				}
			}
			else if (qs.getMemoState() == 20)
			{
				int random = getRandom(100);
				if (random < 50)
				{
					giveItems(player, SCRL_OF_ENCH_WP_C, 1);
				}
				else if (random < 80)
				{
					giveItems(player, GREAT_HELMET, 1);
				}
				else if (random < 98)
				{
					giveItems(player, DRAKE_LEATHER_BOOTS, 1);
					giveItems(player, BLESSED_GLOVES, 1);
				}
				else
				{
					giveItems(player, SAMURAI_LONGSWORD, 1);
				}
			}
		}
	}
	
	
	private void createBingoBoard(QuestState qs)
	{
		
		int[] arr = {1,2,3,4,5,6,7,8,9};
		
		Random.Shared.Shuffle(arr);
		qs.set("numbers", string.Join(" ",arr));
		qs.set("selected", "? ? ? ? ? ? ? ? ?");
	}
	
	
	private int getMatchedBingoLineCount(QuestState qs)
	{
		string[] q = qs.get("selected").Split(' ');
		int found = 0;
		
		
		if (StringUtil.isNumeric(q[0] + q[1] + q[2]))
		{
			found++;
		}
		
		if (StringUtil.isNumeric(q[3] + q[4] + q[5]))
		{
			found++;
		}
		
		if (StringUtil.isNumeric(q[6] + q[7] + q[8]))
		{
			found++;
		}
		
		
		if (StringUtil.isNumeric(q[0] + q[3] + q[6]))
		{
			found++;
		}
		
		if (StringUtil.isNumeric(q[1] + q[4] + q[7]))
		{
			found++;
		}
		
		if (StringUtil.isNumeric(q[2] + q[5] + q[8]))
		{
			found++;
		}
		
		
		if (StringUtil.isNumeric(q[0] + q[4] + q[8]))
		{
			found++;
		}
		
		if (StringUtil.isNumeric(q[2] + q[4] + q[6]))
		{
			found++;
		}
		
		return found;
	}
	
	
	private void selectBingoNumber(QuestState qs, int num)
	{
		string[] numbers = qs.get("numbers").Split(' ');
		int pos = 0;
		for (int i = 0; i < numbers.Length; i++)
		{
			if (int.Parse(numbers[i]) == num)
			{
				pos = i;
				break;
			}
		}
		
		string[] selected = qs.get("selected").Split(' ');
		for (int i = 0; i < selected.Length; i++)
		{
			if (i == pos)
			{
				selected[i] = Convert.ToString(num);
			}
		}
		
		string result = selected[0];
		for (int i = 1; i < selected.Length; i++)
		{
			result += " " + selected[i];
		}
		
		qs.set("selected", result);
	}
	
	
	private bool isSelectedBingoNumber(QuestState qs, int num)
	{
		return qs.get("selected").Contains(Convert.ToString(num));
	}
	
	
	private int getNumberFromBingoBoard(QuestState qs, int num)
	{
		return int.Parse(qs.get("numbers").Split(' ')[num]);
	}
	
	
	private int getBingoSelectCount(QuestState qs)
	{
		string current = qs.get("selected");
		return new string(current.Where(char.IsDigit).ToArray()).Length;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case CLIFF:
			{
				if (qs.isCreated())
				{
					if (player.getLevel() >= 40)
					{
						return "30182-01.htm";
					}
					
					return "30182-04.html";
				}
				
				if (getQuestItemsCount(player, Q_IRONGATE_MEDAL) < 10)
				{
					return "30182-06.html";
				}
				
				return "30182-07.html";
			}
			case WAREHOUSE_CHIEF_BAXT:
			{
				if (qs.getMemoState() > 0)
				{
					if (getQuestItemsCount(player, Q_IRONGATE_MEDAL) < 10)
					{
						return "30685-06.html";
					}
					
					return "30685-07.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPlayerFromParty(killer, npc);
		if (qs != null)
		{
			switch (npc.getId())
			{
				case HUNTER_GARGOYLE:
				{
					if (getRandom(1000) < 328)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case DUST_WIND:
				{
					if (getRandom(100) < 35)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case THUNDER_WYRM:
				{
					if (getRandom(1000) < 312)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case DUST_WIND_HOLD:
				{
					if (getRandom(100) < 35)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case THUNDER_WYRM_HOLD:
				{
					if (getRandom(1000) < 312)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case HUNTER_GARGOYLE_HOLD:
				{
					if (getRandom(1000) < 328)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case GIANT_MONSTEREYE:
				{
					if (getRandom(1000) < 176)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case ROT_GOLEM:
				{
					if (getRandom(1000) < 226)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case WEIRD_DRAKE:
				{
					if (getRandom(1000) < 218)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case CARINKAIN:
				{
					if (getRandom(1000) < 216)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case GRAVE_GUARD:
				{
					if (getRandom(1000) < 312)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case TULBEN:
				{
					if (getRandom(1000) < 522)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case DRAGON_BEARER_CHIEF:
				{
					if (getRandom(100) < 38)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case DRAGON_BEARER_WARRIOR:
				{
					if (getRandom(1000) < 358)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case DRAGON_BEARER_ARCHER:
				{
					if (getRandom(1000) < 372)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case CONGERER_LORD:
				{
					
					giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					break;
				}
				case CONGERER:
				{
					if (getRandom(1000) < 844)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case NIGHTMARE_GUIDE:
				{
					if (getRandom(1000) < 118)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case NIGHTMARE_KEEPER:
				{
					if (getRandom(100) < 17)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case NIGHTMARE_LORD:
				{
					if (getRandom(1000) < 144)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case CADEINE:
				{
					if (getRandom(1000) < 162)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case SANHIDRO:
				{
					if (getRandom(100) < 25)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case CONNABI:
				{
					if (getRandom(1000) < 272)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case BARTAL:
				{
					if (getRandom(100) < 27)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case LUMINUN:
				{
					if (getRandom(100) < 32)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
				case INNERSEN:
				{
					if (getRandom(1000) < 346)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_IRONGATE_MEDAL, 1, 0, 1, true);
					}
					break;
				}
			}
		}
	}
	
	private QuestState getRandomPlayerFromParty(Player player, Npc npc)
	{
		QuestState qs = getQuestState(player, false);
		List<QuestState> candidates = new();
		if ((qs != null) && qs.isStarted())
		{
			candidates.Add(qs);
			candidates.Add(qs);
		}
		
		if (player.isInParty())
		{
			foreach (Player member in player.getParty().getMembers())
			{
				QuestState memberQuestState = getQuestState(member, false);
				if ((memberQuestState != null) && memberQuestState.isStarted() && LocationUtil.checkIfInRange(1500, npc, member, true))
				{
					candidates.Add(memberQuestState);
				}
			}
		}
		
		return getRandomEntry(candidates);
	}
}
