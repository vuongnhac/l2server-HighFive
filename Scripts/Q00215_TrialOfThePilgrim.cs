#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00215_TrialOfThePilgrim : Quest
{
	
	private const int PRIEST_PETRON = 30036;
	private const int PRIEST_PRIMOS = 30117;
	private const int ANDELLIA = 30362;
	private const int GAURI_TWINKLEROCK = 30550;
	private const int SEER_TANAPI = 30571;
	private const int ELDER_CASIAN = 30612;
	private const int HERMIT_SANTIAGO = 30648;
	private const int ANCESTOR_MARTANKUS = 30649;
	private const int PRIEST_OF_THE_EARTH_GERALD = 30650;
	private const int WANDERER_DORF = 30651;
	private const int URUHA = 30652;
	
	
	private const int ADENA = 57;
	private const int BOOK_OF_SAGE = 2722;
	private const int VOUCHER_OF_TRIAL = 2723;
	private const int SPIRIT_OF_FLAME = 2724;
	private const int ESSENSE_OF_FLAME = 2725;
	private const int BOOK_OF_GERALD = 2726;
	private const int GREY_BADGE = 2727;
	private const int PICTURE_OF_NAHIR = 2728;
	private const int HAIR_OF_NAHIR = 2729;
	private const int STATUE_OF_EINHASAD = 2730;
	private const int BOOK_OF_DARKNESS = 2731;
	private const int DEBRIS_OF_WILLOW = 2732;
	private const int TAG_OF_RUMOR = 2733;
	
	
	private const int MARK_OF_PILGRIM = 2721;
	private const int DIMENSIONAL_DIAMOND = 7562;
	
	
	private const int LAVA_SALAMANDER = 27116;
	private const int NAHIR = 27117;
	private const int BLACK_WILLOW = 27118;
	
	
	private const int MIN_LEVEL = 35;
	
	public Q00215_TrialOfThePilgrim()
	{
		Id=215;
		addStartNpc(HERMIT_SANTIAGO);
		addTalkId(HERMIT_SANTIAGO, PRIEST_PETRON, PRIEST_PRIMOS, ANDELLIA, GAURI_TWINKLEROCK, SEER_TANAPI, ELDER_CASIAN, ANCESTOR_MARTANKUS, PRIEST_OF_THE_EARTH_GERALD, WANDERER_DORF, URUHA);
		addKillId(LAVA_SALAMANDER, NAHIR, BLACK_WILLOW);
		registerQuestItems(BOOK_OF_SAGE, VOUCHER_OF_TRIAL, SPIRIT_OF_FLAME, ESSENSE_OF_FLAME, BOOK_OF_GERALD, GREY_BADGE, PICTURE_OF_NAHIR, HAIR_OF_NAHIR, STATUE_OF_EINHASAD, BOOK_OF_DARKNESS, DEBRIS_OF_WILLOW, TAG_OF_RUMOR);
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
			case "ACCEPT":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, VOUCHER_OF_TRIAL, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					if (player.getVariables().getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						giveItems(player, DIMENSIONAL_DIAMOND, 49);
						player.getVariables().set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = "30648-04a.htm";
					}
					else
					{
						htmltext = "30648-04.htm";
					}
				}
				break;
			}
			case "30648-05.html":
			case "30648-06.html":
			case "30648-07.html":
			case "30648-08.html":
			{
				htmltext = evt;
				break;
			}
			case "30362-05.html":
			{
				if (qs.isMemoState(15) && hasQuestItems(player, BOOK_OF_DARKNESS))
				{
					takeItems(player, BOOK_OF_DARKNESS, -1);
					qs.setMemoState(16);
					qs.setCond(16, true);
					htmltext = evt;
				}
				break;
			}
			case "30362-04.html":
			{
				if (qs.isMemoState(15) && hasQuestItems(player, BOOK_OF_DARKNESS))
				{
					qs.setMemoState(16);
					qs.setCond(16, true);
					htmltext = evt;
				}
				break;
			}
			case "30649-04.html":
			{
				if (qs.isMemoState(4) && hasQuestItems(player, ESSENSE_OF_FLAME))
				{
					giveItems(player, SPIRIT_OF_FLAME, 1);
					takeItems(player, ESSENSE_OF_FLAME, -1);
					qs.setMemoState(5);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "30650-02.html":
			{
				if (qs.isMemoState(6) && hasQuestItems(player, TAG_OF_RUMOR))
				{
					if (getQuestItemsCount(player, ADENA) >= 100000)
					{
						giveItems(player, BOOK_OF_GERALD, 1);
						takeItems(player, ADENA, 100000);
						qs.setMemoState(7);
						htmltext = evt;
					}
					else
					{
						htmltext = "30650-03.html";
					}
				}
				break;
			}
			case "30650-03.html":
			{
				if (qs.isMemoState(6) && hasQuestItems(player, TAG_OF_RUMOR))
				{
					htmltext = evt;
				}
				break;
			}
			case "30652-02.html":
			{
				if (qs.isMemoState(14) && hasQuestItems(player, DEBRIS_OF_WILLOW))
				{
					giveItems(player, BOOK_OF_DARKNESS, 1);
					takeItems(player, DEBRIS_OF_WILLOW, -1);
					qs.setMemoState(15);
					qs.setCond(15, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			switch (npc.getId())
			{
				case LAVA_SALAMANDER:
				{
					if (qs.isMemoState(3) && !hasQuestItems(killer, ESSENSE_OF_FLAME))
					{
						qs.setMemoState(4);
						qs.setCond(4, true);
						giveItems(killer, ESSENSE_OF_FLAME, 1);
					}
					break;
				}
				case NAHIR:
				{
					if (qs.isMemoState(10) && !hasQuestItems(killer, HAIR_OF_NAHIR))
					{
						qs.setMemoState(11);
						qs.setCond(11, true);
						giveItems(killer, HAIR_OF_NAHIR, 1);
					}
					break;
				}
				case BLACK_WILLOW:
				{
					if (qs.isMemoState(13) && !hasQuestItems(killer, DEBRIS_OF_WILLOW))
					{
						qs.setMemoState(14);
						qs.setCond(14, true);
						giveItems(killer, DEBRIS_OF_WILLOW, 1);
					}
					break;
				}
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == HERMIT_SANTIAGO)
			{
				if (!player.isInCategory("HEAL_GROUP"))
				{
					htmltext = "30648-02.html";
				}
				else if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "30648-01.html";
				}
				else
				{
					htmltext = "30648-03.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case HERMIT_SANTIAGO:
				{
					if (memoState >= 1)
					{
						if (!hasQuestItems(player, BOOK_OF_SAGE))
						{
							htmltext = "30648-09.html";
						}
						else
						{
							giveAdena(player, 229298, true);
							giveItems(player, MARK_OF_PILGRIM, 1);
							addExpAndSp(player, 1258250, 81606);
							qs.exitQuest(false, true);
							player.sendPacket(new SocialAction(player.getObjectId(), 3));
							htmltext = "30648-10.html";
						}
					}
					break;
				}
				case PRIEST_PETRON:
				{
					if (memoState == 9)
					{
						giveItems(player, PICTURE_OF_NAHIR, 1);
						qs.setMemoState(10);
						qs.setCond(10, true);
						htmltext = "30036-01.html";
					}
					else if (memoState == 10)
					{
						htmltext = "30036-02.html";
					}
					else if (memoState == 11)
					{
						takeItems(player, PICTURE_OF_NAHIR, -1);
						takeItems(player, HAIR_OF_NAHIR, -1);
						giveItems(player, STATUE_OF_EINHASAD, 1);
						qs.setMemoState(12);
						qs.setCond(12, true);
						htmltext = "30036-03.html";
					}
					else if (memoState == 12)
					{
						if (hasQuestItems(player, STATUE_OF_EINHASAD))
						{
							htmltext = "30036-04.html";
						}
					}
					break;
				}
				case PRIEST_PRIMOS:
				{
					if (memoState == 8)
					{
						qs.setMemoState(9);
						qs.setCond(9, true);
						htmltext = "30117-01.html";
					}
					else if (memoState == 9)
					{
						qs.setMemoState(9);
						qs.setCond(9, true);
						htmltext = "30117-02.html";
					}
					break;
				}
				case ANDELLIA:
				{
					if (memoState == 12)
					{
						if (player.getLevel() >= 0)
						{
							qs.setMemoState(13);
							qs.setCond(13, true);
							htmltext = "30362-01.html";
						}
						else
						{
							htmltext = "30362-01a.html";
						}
					}
					else if (memoState == 13)
					{
						htmltext = "30362-02.html";
					}
					else if (memoState == 14)
					{
						htmltext = "30362-02a.html";
					}
					else if (memoState == 15)
					{
						if (hasQuestItems(player, BOOK_OF_DARKNESS))
						{
							htmltext = "30362-03.html";
						}
						else
						{
							htmltext = "30362-07.html";
						}
					}
					else if (memoState == 16)
					{
						htmltext = "30362-06.html";
					}
					break;
				}
				case GAURI_TWINKLEROCK:
				{
					if (memoState == 5)
					{
						if (hasQuestItems(player, SPIRIT_OF_FLAME))
						{
							takeItems(player, SPIRIT_OF_FLAME, -1);
							giveItems(player, TAG_OF_RUMOR, 1);
							qs.setMemoState(6);
							qs.setCond(7, true);
							htmltext = "30550-01.html";
						}
					}
					else if (memoState == 6)
					{
						htmltext = "30550-02.html";
					}
					break;
				}
				case SEER_TANAPI:
				{
					if (memoState == 1)
					{
						if (hasQuestItems(player, VOUCHER_OF_TRIAL))
						{
							takeItems(player, VOUCHER_OF_TRIAL, -1);
							qs.setMemoState(2);
							qs.setCond(2, true);
							htmltext = "30571-01.html";
						}
					}
					else if (memoState == 2)
					{
						htmltext = "30571-02.html";
					}
					else if (memoState == 5)
					{
						if (hasQuestItems(player, SPIRIT_OF_FLAME))
						{
							qs.setCond(6, true);
							htmltext = "30571-03.html";
						}
					}
					break;
				}
				case ELDER_CASIAN:
				{
					if (memoState == 16)
					{
						qs.setMemoState(17);
						if (!hasQuestItems(player, BOOK_OF_SAGE))
						{
							giveItems(player, BOOK_OF_SAGE, 1);
						}
						
						takeItems(player, GREY_BADGE, -1);
						takeItems(player, SPIRIT_OF_FLAME, -1);
						takeItems(player, STATUE_OF_EINHASAD, -1);
						if (hasQuestItems(player, BOOK_OF_DARKNESS))
						{
							addExpAndSp(player, 5000, 500);
							takeItems(player, BOOK_OF_DARKNESS, -1);
						}
						
						htmltext = "30612-01.html";
					}
					else if (memoState == 17)
					{
						qs.setCond(17, true);
						htmltext = "30612-02.html";
					}
					break;
				}
				case ANCESTOR_MARTANKUS:
				{
					if (memoState == 2)
					{
						qs.setMemoState(3);
						qs.setCond(3, true);
						htmltext = "30649-01.html";
					}
					else if (memoState == 3)
					{
						htmltext = "30649-02.html";
					}
					else if (memoState == 4)
					{
						if (hasQuestItems(player, ESSENSE_OF_FLAME))
						{
							htmltext = "30649-03.html";
						}
					}
					break;
				}
				case PRIEST_OF_THE_EARTH_GERALD:
				{
					if (memoState == 6)
					{
						if (hasQuestItems(player, TAG_OF_RUMOR))
						{
							htmltext = "30650-01.html";
						}
					}
					else if (hasQuestItems(player, GREY_BADGE, BOOK_OF_GERALD))
					{
						giveAdena(player, 100000, true);
						takeItems(player, BOOK_OF_GERALD, -1);
						htmltext = "30650-04.html";
					}
					break;
				}
				case WANDERER_DORF:
				{
					if (memoState == 6)
					{
						if (hasQuestItems(player, TAG_OF_RUMOR))
						{
							giveItems(player, GREY_BADGE, 1);
							takeItems(player, TAG_OF_RUMOR, -1);
							qs.setMemoState(8);
							htmltext = "30651-01.html";
						}
					}
					else if (memoState == 7)
					{
						if (hasQuestItems(player, TAG_OF_RUMOR))
						{
							giveItems(player, GREY_BADGE, 1);
							takeItems(player, TAG_OF_RUMOR, -1);
							qs.setMemoState(8);
							htmltext = "30651-02.html";
						}
					}
					else if (memoState == 8)
					{
						qs.setCond(8, true);
						htmltext = "30651-03.html";
					}
					break;
				}
				case URUHA:
				{
					if (memoState == 14)
					{
						if (hasQuestItems(player, DEBRIS_OF_WILLOW))
						{
							htmltext = "30652-01.html";
						}
					}
					else if (memoState == 15)
					{
						if (hasQuestItems(player, BOOK_OF_DARKNESS))
						{
							htmltext = "30652-03.html";
						}
					}
					break;
				}
			}
		}
		else if (qs.isCompleted())
		{
			if (npc.getId() == HERMIT_SANTIAGO)
			{
				htmltext = getAlreadyCompletedMsg(player);
			}
		}
		
		return htmltext;
	}
}
