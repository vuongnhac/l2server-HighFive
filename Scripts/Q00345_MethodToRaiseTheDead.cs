#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00345_MethodToRaiseTheDead : Quest
{
	
	private const int XENOVIA = 30912;
	private const int DOROTHY = 30970;
	private const int ORPHEUS = 30971;
	private const int MEDIUM_JAR = 30973;
	
	
	private const int IMPERIAL_DIAMOND = 3456;
	private const int VICTIMS_ARM_BONE = 4274;
	private const int VICTIMS_THIGH_BONE = 4275;
	private const int VICTIMS_SKULL = 4276;
	private const int VICTIMS_RIB_BONE = 4277;
	private const int VICTIMS_SPINE = 4278;
	private const int USELESS_BONE_PIECES = 4280;
	private const int POWDER_TO_SUMMON_DEAD_SOULS = 4281;
	private const int BILL_OF_IASON_HEINE = 4407;
	
	
	private const int MIN_LEVEL = 35;
	
	
	private const int CROKIAN = 20789;
	private const int CROKIAN_WARRIOR = 20791;
	
	
	private static readonly int[][] BONE_DROPS =
	{
		
		new int[] { 5, VICTIMS_ARM_BONE },
		new int[] { 11, VICTIMS_THIGH_BONE },
		new int[] { 17, VICTIMS_SKULL },
		new int[] { 23, VICTIMS_RIB_BONE },
		new int[] { 29, VICTIMS_SPINE }
		
	};
	
	public Q00345_MethodToRaiseTheDead()
	{
		Id=345;
		addStartNpc(DOROTHY);
		addTalkId(DOROTHY, ORPHEUS, MEDIUM_JAR, XENOVIA);
		addKillId(CROKIAN, CROKIAN_WARRIOR);
		registerQuestItems(VICTIMS_ARM_BONE, VICTIMS_THIGH_BONE, VICTIMS_SKULL, VICTIMS_RIB_BONE, VICTIMS_SPINE, USELESS_BONE_PIECES, POWDER_TO_SUMMON_DEAD_SOULS);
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
			case "30970-02.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "30970-03.html":
			{
				if (qs.isMemoState(0))
				{
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "30970-07.html":
			{
				if (qs.isMemoState(1) && hasQuestItems(player, VICTIMS_ARM_BONE, VICTIMS_THIGH_BONE, VICTIMS_SKULL, VICTIMS_RIB_BONE, VICTIMS_SPINE))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30971-02.html":
			case "30912-05.html":
			{
				htmltext = evt;
				break;
			}
			case "30971-03.html":
			{
				long uselessBonePiecesCount = getQuestItemsCount(player, USELESS_BONE_PIECES);
				if (uselessBonePiecesCount > 0)
				{
					giveAdena(player, uselessBonePiecesCount * 104, true);
					takeItems(player, USELESS_BONE_PIECES, -1);
					htmltext = evt;
				}
				break;
			}
			case "30973-02.html":
			{
				switch (qs.getMemoStateEx(1))
				{
					case 1:
					{
						htmltext = evt;
						break;
					}
					case 2:
					{
						htmltext = "30973-04.html";
						break;
					}
					case 3:
					{
						htmltext = "30973-06.html";
						break;
					}
				}
				break;
			}
			case "30973-03.html":
			{
				if (qs.isMemoState(7) && (qs.getMemoStateEx(1) == 1))
				{
					qs.setMemoState(8);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "30973-05.html":
			{
				if (qs.isMemoState(7) && (qs.getMemoStateEx(1) == 2))
				{
					qs.setMemoState(8);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "30973-07.html":
			{
				if (qs.isMemoState(7) && (qs.getMemoStateEx(1) == 3))
				{
					qs.setMemoState(8);
					qs.setCond(7, true);
					htmltext = evt;
				}
				break;
			}
			case "30912-02.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "30912-03.html":
			{
				if (qs.isMemoState(2))
				{
					if (player.getAdena() >= 1000)
					{
						giveItems(player, POWDER_TO_SUMMON_DEAD_SOULS, 1);
						takeItems(player, Inventory.ADENA_ID, 1000);
						qs.setMemoState(3);
						qs.setCond(3, true);
						htmltext = evt;
					}
					else
					{
						htmltext = "30912-04.html";
					}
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
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "30970-01.htm" : "30970-04.htm";
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case DOROTHY:
				{
					switch (qs.getMemoState())
					{
						case 0:
						{
							htmltext = "30970-03.html";
							qs.setMemoState(1);
							break;
						}
						case 1:
						{
							htmltext = (!hasQuestItems(player, VICTIMS_ARM_BONE, VICTIMS_THIGH_BONE, VICTIMS_SKULL, VICTIMS_RIB_BONE, VICTIMS_SPINE)) ? "30970-05.html" : "30970-06.html";
							break;
						}
						case 2:
						{
							htmltext = "30970-08.html";
							break;
						}
						case 3:
						{
							htmltext = "30970-09.html";
							break;
						}
						case 7:
						{
							htmltext = "30970-10.html";
							break;
						}
						case 8:
						{
							int memoStateEx = qs.getMemoStateEx(1);
							long uselessBonePiecesCount = getQuestItemsCount(player, USELESS_BONE_PIECES);
							if ((memoStateEx == 1) || (memoStateEx == 2))
							{
								giveItems(player, BILL_OF_IASON_HEINE, 3);
								giveAdena(player, 5390 + (70 * uselessBonePiecesCount), true);
								htmltext = "30970-11.html";
							}
							else if (memoStateEx == 3)
							{
								if (getRandom(100) <= 92)
								{
									giveItems(player, BILL_OF_IASON_HEINE, 5);
								}
								else
								{
									giveItems(player, IMPERIAL_DIAMOND, 1);
								}
								
								giveAdena(player, 3040 + (70 * uselessBonePiecesCount), true);
								htmltext = "30970-12.html";
							}
							
							qs.exitQuest(true, true);
							break;
						}
					}
					break;
				}
				case ORPHEUS:
				{
					if (hasQuestItems(player, USELESS_BONE_PIECES))
					{
						htmltext = "30971-01.html";
					}
					break;
				}
				case MEDIUM_JAR:
				{
					switch (qs.getMemoState())
					{
						case 3:
						{
							takeItems(player, -1, POWDER_TO_SUMMON_DEAD_SOULS, VICTIMS_ARM_BONE, VICTIMS_THIGH_BONE, VICTIMS_SKULL, VICTIMS_RIB_BONE, VICTIMS_SPINE);
							qs.setMemoState(7);
							
							int random = getRandom(100);
							if (random <= 39)
							{
								qs.setMemoStateEx(1, 1);
							}
							else if (random <= 79)
							{
								qs.setMemoStateEx(1, 2);
							}
							else
							{
								qs.setMemoStateEx(1, 3);
							}
							
							htmltext = "30973-01.html";
							break;
						}
						case 7:
						{
							switch (qs.getMemoStateEx(1))
							{
								case 1:
								{
									htmltext = "30973-08.html";
									break;
								}
								case 2:
								{
									htmltext = "30973-09.html";
									break;
								}
								case 3:
								{
									htmltext = "30973-10.html";
									break;
								}
							}
							break;
						}
						case 8:
						{
							htmltext = "30973-11.html";
							break;
						}
					}
					break;
				}
				case XENOVIA:
				{
					if (qs.isMemoState(2))
					{
						htmltext = "30912-01.html";
					}
					else if (qs.isMemoState(7) || qs.isMemoState(8) || hasQuestItems(player, POWDER_TO_SUMMON_DEAD_SOULS))
					{
						htmltext = "30912-06.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isMemoState(1) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int random = getRandom(100);
		foreach (int[] drop in BONE_DROPS)
		{
			if (random > drop[0])
			{
				continue;
			}
			
			giveItems(killer, hasQuestItems(killer, drop[1]) ? USELESS_BONE_PIECES : drop[1], 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			return;
		}
		
		if (random <= 60)
		{
			giveItems(killer, USELESS_BONE_PIECES, 1);
		}
	}
}
