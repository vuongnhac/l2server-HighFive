#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00136_MoreThanMeetsTheEye : Quest
{
	
	private const int HARDIN = 30832;
	private const int ERRICKIN = 30701;
	private const int CLAYTON = 30464;
	
	
	private const int GLASS_JAGUAR = 20250;
	private const int GHOST1 = 20636;
	private const int GHOST2 = 20637;
	private const int GHOST3 = 20638;
	private const int MIRROR = 20639;
	
	
	private const int ECTOPLASM = 9787;
	private const int STABILIZED_ECTOPLASM = 9786;
	private const int ORDER = 9788;
	private const int GLASS_JAGUAR_CRYSTAL = 9789;
	private const int BOOK_OF_SEAL = 9790;
	private const int TRANSFORM_BOOK = 9648;
	
	
	private const int MIN_LEVEL = 50;
	private const int ECTOPLASM_COUNT = 35;
	private const int CRYSTAL_COUNT = 5;
	private static readonly int[] CHANCES =
	{
		0,
		40,
		90,
		290
	};
	
	public Q00136_MoreThanMeetsTheEye()
	{
		Id=136;
		addStartNpc(HARDIN);
		addTalkId(HARDIN, ERRICKIN, CLAYTON);
		addKillId(GHOST1, GHOST2, GHOST3, GLASS_JAGUAR, MIRROR);
		registerQuestItems(ECTOPLASM, STABILIZED_ECTOPLASM, ORDER, GLASS_JAGUAR_CRYSTAL, BOOK_OF_SEAL);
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
			case "30832-05.html":
			case "30832-06.html":
			case "30832-12.html":
			case "30832-13.html":
			case "30832-18.html":
			{
				htmltext = evt;
				break;
			}
			case "30832-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30832-07.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30832-11.html":
			{
				if (qs.isCond(5))
				{
					qs.set("talked", "2");
					htmltext = evt;
				}
				break;
			}
			case "30832-14.html":
			{
				if (qs.isCond(5))
				{
					qs.unset("talked");
					giveItems(player, ORDER, 1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "30832-17.html":
			{
				if (qs.isCond(9))
				{
					qs.set("talked", "2");
					htmltext = evt;
				}
				break;
			}
			case "30832-19.html":
			{
				if (qs.isCond(9))
				{
					giveItems(player, TRANSFORM_BOOK, 1);
					giveAdena(player, 67550, true);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "30701-03.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30464-03.html":
			{
				if (qs.isCond(6))
				{
					takeItems(player, ORDER, -1);
					qs.setCond(7, true);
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
			case HARDIN:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30832-01.htm" : "30832-02.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30832-04.html";
								break;
							}
							case 2:
							case 3:
							case 4:
							{
								htmltext = "30832-08.html";
								break;
							}
							case 5:
							{
								int talked = qs.getInt("talked");
								if (talked == 1)
								{
									htmltext = "30832-10.html";
								}
								else if (talked == 2)
								{
									htmltext = "30832-12.html";
								}
								else if (hasQuestItems(player, STABILIZED_ECTOPLASM))
								{
									takeItems(player, STABILIZED_ECTOPLASM, -1);
									qs.set("talked", "1");
									htmltext = "30832-09.html";
								}
								else
								{
									htmltext = "30832-08.html";
								}
								break;
							}
							case 6:
							case 7:
							case 8:
							{
								htmltext = "30832-15.html";
								break;
							}
							case 9:
							{
								int talked = qs.getInt("talked");
								if (talked == 1)
								{
									qs.set("talked", "2");
									htmltext = "30832-17.html";
								}
								else if (talked == 2)
								{
									htmltext = "30832-18.html";
								}
								else
								{
									takeItems(player, BOOK_OF_SEAL, -1);
									qs.set("talked", "1");
									htmltext = "30832-16.html";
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
			case ERRICKIN:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "30701-01.html";
							break;
						}
						case 2:
						{
							htmltext = "30701-02.html";
							break;
						}
						case 3:
						{
							htmltext = "30701-04.html";
							break;
						}
						case 4:
						{
							if (getQuestItemsCount(player, ECTOPLASM) < ECTOPLASM_COUNT)
							{
								giveItems(player, STABILIZED_ECTOPLASM, 1);
								qs.setCond(5, true);
								htmltext = "30701-06.html";
							}
							else
							{
								takeItems(player, ECTOPLASM, -1);
								htmltext = "30701-05.html";
							}
							break;
						}
						default:
						{
							htmltext = "30701-07.html";
							break;
						}
					}
				}
				break;
			}
			case CLAYTON:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						{
							htmltext = "30464-01.html";
							break;
						}
						case 6:
						{
							htmltext = "30464-02.html";
							break;
						}
						case 7:
						{
							htmltext = "30464-04.html";
							break;
						}
						case 8:
						{
							giveItems(player, BOOK_OF_SEAL, 1);
							takeItems(player, GLASS_JAGUAR_CRYSTAL, -1);
							qs.setCond(9, true);
							htmltext = "30464-05.html";
							break;
						}
						default:
						{
							htmltext = "30464-06.html";
							break;
						}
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
		if (qs == null)
		{
			return;
		}
		
		int npcId = npc.getId();
		if ((npcId != GLASS_JAGUAR) && qs.isCond(3))
		{
			long ectoplasmCount = getQuestItemsCount(killer, ECTOPLASM);
			int count = ((npcId == MIRROR) && ((ectoplasmCount + 2) < ECTOPLASM_COUNT)) ? 2 : 1;
			if ((getRandom(1000) < CHANCES[npcId - GHOST1]) && ((ectoplasmCount + count) < ECTOPLASM_COUNT))
			{
				giveItems(killer, ECTOPLASM, 1);
			}
			
			giveItem(qs, ECTOPLASM, count, ECTOPLASM_COUNT, 4);
		}
		else if ((npcId == GLASS_JAGUAR) && qs.isCond(7))
		{
			giveItem(qs, GLASS_JAGUAR_CRYSTAL, 1, CRYSTAL_COUNT, 8);
		}
	}
	
	private void giveItem(QuestState qs, int itemId, int count, int maxCount, int cond)
	{
		Player player = qs.getPlayer();
		giveItems(player, itemId, count);
		if (getQuestItemsCount(player, itemId) >= maxCount)
		{
			qs.setCond(cond, true);
		}
		else
		{
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
