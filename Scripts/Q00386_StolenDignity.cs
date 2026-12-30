#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00386_StolenDignity : Quest
{
	
	private const int WAREHOUSE_KEEPER_ROMP = 30843;
	
	
	private const int CRIMSON_DRAKE = 20670;
	private const int KADIOS = 20671;
	private const int HUNGRY_CORPSE = 20954;
	private const int PAST_KNIGHT = 20956;
	private const int BLADE_DEATH = 20958;
	private const int DARK_GUARD = 20959;
	private const int BLOODY_GHOST = 20960;
	private const int BLOODY_LORD = 20963;
	private const int PAST_CREATURE = 20967;
	private const int GIANT_SHADOW = 20969;
	private const int ANCIENTS_SOLDIER = 20970;
	private const int ANCIENTS_WARRIOR = 20971;
	private const int SPITE_SOUL_LEADER = 20974;
	private const int SPITE_SOUL_WIZARD = 20975;
	private const int WRECKED_ARCHER = 21001;
	private const int FLOAT_OF_GRAVE = 21003;
	private const int GRAVE_PREDATOR = 21005;
	private const int FALLEN_ORC_SHAMAN = 21020;
	private const int SHARP_TALON_TIGER = 21021;
	private const int GLOW_WISP = 21108;
	private const int MARSH_PREDATOR = 21110;
	private const int HAMES_ORC_SNIPER = 21113;
	private const int CURSED_GUARDIAN = 21114;
	private const int HAMES_ORC_CHIEFTAIN = 21116;
	private const int FALLEN_ORC_SHAMAN_TRANS = 21258;
	private const int SHARP_TALON_TIGER_TRANS = 21259;
	
	
	private const int Q_STOLEN_INF_ORE = 6363;
	
	
	private const int DRAGON_SLAYER_EDGE = 5529;
	private const int METEOR_SHOWER_HEAD = 5532;
	private const int ELYSIAN_HEAD = 5533;
	private const int SOUL_BOW_SHAFT = 5534;
	private const int CARNIUM_BOW_SHAFT = 5535;
	private const int BLOODY_ORCHID_HEAD = 5536;
	private const int SOUL_SEPARATOR_HEAD = 5537;
	private const int DRAGON_GRINDER_EDGE = 5538;
	private const int BLOOD_TORNADO_EDGE = 5539;
	private const int TALLUM_GLAIVE_EDGE = 5541;
	private const int HALBARD_EDGE = 5542;
	private const int DASPARIONS_STAFF_HEAD = 5543;
	private const int WORLDTREES_BRANCH_HEAD = 5544;
	private const int DARK_LEGIONS_EDGE_EDGE = 5545;
	private const int SWORD_OF_MIRACLE_EDGE = 5546;
	private const int ELEMENTAL_SWORD_EDGE = 5547;
	private const int TALLUM_BLADE_EDGE = 5548;
	private const int INFERNO_MASTER_BLADE = 8331;
	private const int EYE_OF_SOUL_PIECE = 8341;
	private const int DRAGON_FLAME_HEAD_PIECE = 8342;
	private const int DOOM_CRUSHER_HEAD = 8349;
	private const int HAMMER_OF_DESTROYER_PIECE = 8346;
	private const int SIRR_BLADE_BLADE = 8712;
	private const int SWORD_OF_IPOS_BLADE = 8713;
	private const int BARAKIEL_AXE_PIECE = 8714;
	private const int TUNING_FORK_OF_BEHEMOTH_PIECE = 8715;
	private const int NAGA_STORM_PIECE = 8716;
	private const int TIPHON_SPEAR_EDGE = 8717;
	private const int SHYID_BOW_SHAFT = 8718;
	private const int SOBEKK_HURRICANE_EDGE = 8719;
	private const int TONGUE_OF_THEMIS_PIECE = 8720;
	private const int HAND_OF_CABRIO_HEAD = 8721;
	private const int CRYSTAL_OF_DEAMON_PIECE = 8722;
	
	public Q00386_StolenDignity()
	{
		Id=386;
		addStartNpc(WAREHOUSE_KEEPER_ROMP);
		addTalkId(WAREHOUSE_KEEPER_ROMP);
		addKillId(CRIMSON_DRAKE, KADIOS, HUNGRY_CORPSE, PAST_KNIGHT, BLADE_DEATH, DARK_GUARD, BLOODY_GHOST, BLOODY_LORD, PAST_CREATURE, GIANT_SHADOW, ANCIENTS_SOLDIER, ANCIENTS_WARRIOR, SPITE_SOUL_LEADER, SPITE_SOUL_WIZARD, WRECKED_ARCHER, FLOAT_OF_GRAVE, GRAVE_PREDATOR, FALLEN_ORC_SHAMAN, SHARP_TALON_TIGER, GLOW_WISP, MARSH_PREDATOR, HAMES_ORC_SNIPER, CURSED_GUARDIAN, HAMES_ORC_CHIEFTAIN, FALLEN_ORC_SHAMAN_TRANS, SHARP_TALON_TIGER_TRANS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && (npc.getId() == WAREHOUSE_KEEPER_ROMP))
		{
			if (evt.Equals("QUEST_ACCEPTED"))
			{
				player.Sounds.Add("ITEMSOUND_QUEST_ACCEPT");
				qs.setMemoState(336);
				qs.startQuest();
				qs.showQuestionMark(336);
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				return "warehouse_keeper_romp_q0386_05.htm";
			}
			
			if (evt.Contains(".html"))
			{
				return evt;
			}
			
			int ask = int.Parse(evt);
			switch (ask)
			{
				case 3:
				{
					return "warehouse_keeper_romp_q0386_09a.htm";
				}
				case 5:
				{
					return "warehouse_keeper_romp_q0386_03.html";
				}
				case 6:
				{
					qs.exitQuest(true);
					return "warehouse_keeper_romp_q0386_08.html";
				}
				case 9:
				{
					return "warehouse_keeper_romp_q0386_09.html";
				}
				case 8:
				{
					if (getQuestItemsCount(player, Q_STOLEN_INF_ORE) >= 100)
					{
						takeItems(player, Q_STOLEN_INF_ORE, 100);
						createBingoBoard(qs);
						return "warehouse_keeper_romp_q0386_12.html";
					}
					
					return "warehouse_keeper_romp_q0386_11.html";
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
					return fillBoard(qs, getHtm(player, "warehouse_keeper_romp_q0386_13.html"));
				}
				case 19:
				{
					return takeHtml(player, qs, 1);
				}
				case 20:
				{
					return takeHtml(player, qs, 2);
				}
				case 21:
				{
					return takeHtml(player, qs, 3);
				}
				case 22:
				{
					return takeHtml(player, qs, 4);
				}
				case 23:
				{
					return takeHtml(player, qs, 5);
				}
				case 24:
				{
					return takeHtml(player, qs, 6);
				}
				case 25:
				{
					return takeHtml(player, qs, 7);
				}
				case 26:
				{
					return takeHtml(player, qs, 8);
				}
				case 27:
				{
					return takeHtml(player, qs, 9);
				}
				case 55:
				{
					return beforeReward(player, qs, 1);
				}
				case 56:
				{
					return beforeReward(player, qs, 2);
				}
				case 57:
				{
					return beforeReward(player, qs, 3);
				}
				case 58:
				{
					return beforeReward(player, qs, 4);
				}
				case 59:
				{
					return beforeReward(player, qs, 5);
				}
				case 60:
				{
					return beforeReward(player, qs, 6);
				}
				case 61:
				{
					return beforeReward(player, qs, 7);
				}
				case 62:
				{
					return beforeReward(player, qs, 8);
				}
				case 63:
				{
					return beforeReward(player, qs, 9);
				}
			}
		}
		
		return null;
	}
	
	private string takeHtml(Player player, QuestState qs, int num)
	{
		string html = null;
		int i3;
		if (!isSelectedBingoNumber(qs, num))
		{
			selectBingoNumber(qs, num);
			i3 = getBingoSelectCount(qs);
			if (i3 == 2)
			{
				html = getHtm(player, "warehouse_keeper_romp_q0386_14.html");
			}
			else if (i3 == 3)
			{
				html = getHtm(player, "warehouse_keeper_romp_q0386_16.html");
			}
			else if (i3 == 4)
			{
				html = getHtm(player, "warehouse_keeper_romp_q0386_18.html");
			}
			else if (i3 == 5)
			{
				html = getHtm(player, "warehouse_keeper_romp_q0386_20.html");
			}
			
			return fillBoard(qs, html);
		}
		
		i3 = getBingoSelectCount(qs);
		if (i3 == 1)
		{
			html = getHtm(player, "warehouse_keeper_romp_q0386_15.html");
		}
		else if (i3 == 2)
		{
			html = getHtm(player, "warehouse_keeper_romp_q0386_17.html");
		}
		else if (i3 == 3)
		{
			html = getHtm(player, "warehouse_keeper_romp_q0386_19.html");
		}
		else if (i3 == 4)
		{
			html = getHtm(player, "warehouse_keeper_romp_q0386_21.html");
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
			result = result.Replace("<?FontColor" + (i0 + 1) + "?>", isSelectedBingoNumber(qs, i1) ? "ff0000" : "ffffff");
			result = result.Replace("<?Cell" + (i0 + 1) + "?>", Convert.ToString(i1));
		}
		
		return result;
	}
	
	private string beforeReward(Player player, QuestState qs, int num)
	{
		if (!isSelectedBingoNumber(qs, num))
		{
			selectBingoNumber(qs, num);
			int i3 = getMatchedBingoLineCount(qs);
			string html;
			if ((i3 == 3) && (getBingoSelectCount(qs) == 6))
			{
				reward(player, qs, 4);
				html = getHtm(player, "warehouse_keeper_romp_q0386_22.html");
			}
			else if ((i3 == 0) && (getBingoSelectCount(qs) == 6))
			{
				reward(player, qs, 10);
				html = getHtm(player, "warehouse_keeper_romp_q0386_24.html");
			}
			else
			{
				html = getHtm(player, "warehouse_keeper_romp_q0386_23.html");
			}
			
			return colorBoard(qs, html);
		}
		
		return fillBoard(qs, getHtm(player, "warehouse_keeper_romp_q0386_25.html"));
	}
	
	private void reward(Player player, QuestState qs, int count)
	{
		switch (getRandom(33))
		{
			case 0:
			{
				giveItems(player, DRAGON_SLAYER_EDGE, count);
				break;
			}
			case 1:
			{
				giveItems(player, METEOR_SHOWER_HEAD, count);
				break;
			}
			case 2:
			{
				giveItems(player, ELYSIAN_HEAD, count);
				break;
			}
			case 3:
			{
				giveItems(player, SOUL_BOW_SHAFT, count);
				break;
			}
			case 4:
			{
				giveItems(player, CARNIUM_BOW_SHAFT, count);
				break;
			}
			case 5:
			{
				giveItems(player, BLOODY_ORCHID_HEAD, count);
				break;
			}
			case 6:
			{
				giveItems(player, SOUL_SEPARATOR_HEAD, count);
				break;
			}
			case 7:
			{
				giveItems(player, DRAGON_GRINDER_EDGE, count);
				break;
			}
			case 8:
			{
				giveItems(player, BLOOD_TORNADO_EDGE, count);
				break;
			}
			case 9:
			{
				giveItems(player, TALLUM_GLAIVE_EDGE, count);
				break;
			}
			case 10:
			{
				giveItems(player, HALBARD_EDGE, count);
				break;
			}
			case 11:
			{
				giveItems(player, DASPARIONS_STAFF_HEAD, count);
				break;
			}
			case 12:
			{
				giveItems(player, WORLDTREES_BRANCH_HEAD, count);
				break;
			}
			case 13:
			{
				giveItems(player, DARK_LEGIONS_EDGE_EDGE, count);
				break;
			}
			case 14:
			{
				giveItems(player, SWORD_OF_MIRACLE_EDGE, count);
				break;
			}
			case 15:
			{
				giveItems(player, ELEMENTAL_SWORD_EDGE, count);
				break;
			}
			case 16:
			{
				giveItems(player, TALLUM_BLADE_EDGE, count);
				break;
			}
			case 17:
			{
				giveItems(player, INFERNO_MASTER_BLADE, count);
				break;
			}
			case 18:
			{
				giveItems(player, EYE_OF_SOUL_PIECE, count);
				break;
			}
			case 19:
			{
				giveItems(player, DRAGON_FLAME_HEAD_PIECE, count);
				break;
			}
			case 20:
			{
				giveItems(player, DOOM_CRUSHER_HEAD, count);
				break;
			}
			case 21:
			{
				giveItems(player, HAMMER_OF_DESTROYER_PIECE, count);
				break;
			}
			case 22:
			{
				giveItems(player, SIRR_BLADE_BLADE, count);
				break;
			}
			case 23:
			{
				giveItems(player, SWORD_OF_IPOS_BLADE, count);
				break;
			}
			case 24:
			{
				giveItems(player, BARAKIEL_AXE_PIECE, count);
				break;
			}
			case 25:
			{
				giveItems(player, TUNING_FORK_OF_BEHEMOTH_PIECE, count);
				break;
			}
			case 26:
			{
				giveItems(player, NAGA_STORM_PIECE, count);
				break;
			}
			case 27:
			{
				giveItems(player, TIPHON_SPEAR_EDGE, count);
				break;
			}
			case 28:
			{
				giveItems(player, SHYID_BOW_SHAFT, count);
				break;
			}
			case 29:
			{
				giveItems(player, SOBEKK_HURRICANE_EDGE, count);
				break;
			}
			case 30:
			{
				giveItems(player, TONGUE_OF_THEMIS_PIECE, count);
				break;
			}
			case 31:
			{
				giveItems(player, HAND_OF_CABRIO_HEAD, count);
				break;
			}
			case 32:
			{
				giveItems(player, CRYSTAL_OF_DEAMON_PIECE, count);
				break;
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
		return new string(qs.get("selected").Where(char.IsDigit).ToArray()).Length;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (npc.getId() == WAREHOUSE_KEEPER_ROMP)
		{
			if (qs.isCreated())
			{
				if (player.getLevel() >= 58)
				{
					return "warehouse_keeper_romp_q0386_01.htm";
				}
				
				return "warehouse_keeper_romp_q0386_04.html";
			}
			
			if (getQuestItemsCount(player, Q_STOLEN_INF_ORE) < 100)
			{
				return "warehouse_keeper_romp_q0386_06.html";
			}
			
			return "warehouse_keeper_romp_q0386_07.html";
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
				case CRIMSON_DRAKE:
				{
					if (getRandom(1000) < 20.200001)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case KADIOS:
				{
					if (getRandom(1000) < 211)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case HUNGRY_CORPSE:
				{
					if (getRandom(1000) < 184)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case PAST_KNIGHT:
				{
					if (getRandom(1000) < 216)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case BLADE_DEATH:
				{
					if (getRandom(100) < 17)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case DARK_GUARD:
				{
					if (getRandom(1000) < 273)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case BLOODY_GHOST:
				{
					if (getRandom(1000) < 149)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case BLOODY_LORD:
				{
					if (getRandom(1000) < 199)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case PAST_CREATURE:
				{
					if (getRandom(1000) < 257)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case GIANT_SHADOW:
				{
					if (getRandom(1000) < 205)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case ANCIENTS_SOLDIER:
				{
					if (getRandom(1000) < 208)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case ANCIENTS_WARRIOR:
				{
					if (getRandom(1000) < 299)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case SPITE_SOUL_LEADER:
				{
					if (getRandom(100) < 44)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case SPITE_SOUL_WIZARD:
				{
					if (getRandom(100) < 39)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case WRECKED_ARCHER:
				{
					if (getRandom(1000) < 214)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case FLOAT_OF_GRAVE:
				{
					if (getRandom(1000) < 173)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case GRAVE_PREDATOR:
				{
					if (getRandom(1000) < 211)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case FALLEN_ORC_SHAMAN:
				{
					if (getRandom(1000) < 478)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case SHARP_TALON_TIGER:
				{
					if (getRandom(1000) < 234)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case GLOW_WISP:
				{
					if (getRandom(1000) < 245)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case MARSH_PREDATOR:
				{
					if (getRandom(100) < 26)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case HAMES_ORC_SNIPER:
				{
					if (getRandom(100) < 37)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case CURSED_GUARDIAN:
				{
					if (getRandom(1000) < 352)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
					}
					break;
				}
				case HAMES_ORC_CHIEFTAIN:
				case FALLEN_ORC_SHAMAN_TRANS:
				case SHARP_TALON_TIGER_TRANS:
				{
					if (getRandom(1000) < 487)
					{
						giveItemRandomly(qs.getPlayer(), npc, Q_STOLEN_INF_ORE, 1, 0, 1, true);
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
