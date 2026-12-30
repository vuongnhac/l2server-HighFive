#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00347_GoGetTheCalculator : Quest
{
	
	private const int BRUNON = 30526;
	private const int SILVERA = 30527;
	private const int SPIRON = 30532;
	private const int BALANKI = 30533;
	
	
	private const int STOLEN_CALCULATOR = 4285;
	private const int GEMSTONE = 4286;
	
	
	private const int GEMSTONE_BEAST = 20540;
	
	
	private const int CALCULATOR = 4393;
	private const int ADENA = 1500;
	
	
	private const int MIN_LEVEL = 12;
	private const int REQUIRED_GEMSTONES = 10;
	private const int INFORMATION_PRICE = 100;
	
	
	private const int STARTED = 100;
	private const int BALANKI_WEIGHT = 100;
	private const int SPIRON_WEIGHT = 200;
	private const int BOTH_ELDERS = 400;
	private const int GEMSTONES_WANTED = 500;
	private const int CALCULATOR_TAKEN = 600;
	private const int CALCULATOR_DELIVERED = 700;
	
	public Q00347_GoGetTheCalculator()
	{
		Id=347;
		addStartNpc(BRUNON);
		addTalkId(BRUNON, SILVERA, SPIRON, BALANKI);
		addKillId(GEMSTONE_BEAST);
		registerQuestItems(STOLEN_CALCULATOR, GEMSTONE);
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
			case "30526-03.htm":
			case "30526-04.htm":
			case "30526-05.htm":
			case "30526-06.htm":
			case "30526-07.htm":
			case "30532-03.html":
			case "30532-04.html":
			{
				htmltext = evt;
				break;
			}
			case "30526-08.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(STARTED);
					htmltext = evt;
				}
				break;
			}
			case "30526-10.html":
			{
				if (qs.getMemoState() >= CALCULATOR_DELIVERED)
				{
					rewardItems(player, CALCULATOR, 1);
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "30526-11.html":
			{
				if (qs.getMemoState() >= CALCULATOR_DELIVERED)
				{
					giveAdena(player, ADENA, true);
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
			case "30532-02.html":
			{
				int memoState = qs.getMemoState();
				if ((memoState != STARTED) && (memoState != (STARTED + BALANKI_WEIGHT)))
				{
					break;
				}
				
				qs.setMemoState(memoState + SPIRON_WEIGHT);
				qs.setCond((memoState == STARTED) ? 3 : 4, true);
				htmltext = evt;
				break;
			}
			case "30533-02.html":
			{
				int memoState = qs.getMemoState();
				if ((memoState != STARTED) && (memoState != (STARTED + SPIRON_WEIGHT)))
				{
					break;
				}
				
				if (player.getAdena() < INFORMATION_PRICE)
				{
					htmltext = "30533-03.html";
					break;
				}
				
				takeItems(player, Inventory.ADENA_ID, INFORMATION_PRICE);
				qs.setMemoState(memoState + BALANKI_WEIGHT);
				qs.setCond((memoState == STARTED) ? 2 : 4, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if (npc.getId() == BRUNON)
				{
					htmltext = (talker.getLevel() >= MIN_LEVEL) ? "30526-01.htm" : "30526-02.html";
				}
				break;
			}
			case Phase.STARTED:
			{
				int memoState = qs.getMemoState();
				switch (npc.getId())
				{
					case BRUNON:
					{
						
						if (hasQuestItems(talker, STOLEN_CALCULATOR))
						{
							takeItems(talker, STOLEN_CALCULATOR, -1);
							qs.setMemoState(CALCULATOR_DELIVERED);
							htmltext = "30526-09.html";
						}
						else if (memoState >= CALCULATOR_DELIVERED)
						{
							htmltext = "30526-12.html";
						}
						else if (memoState >= BOTH_ELDERS)
						{
							htmltext = "30526-15.html";
						}
						else if (memoState > STARTED)
						{
							htmltext = "30526-14.html";
						}
						else
						{
							htmltext = "30526-13.html";
						}
						break;
					}
					case SPIRON:
					{
						htmltext = ((memoState == STARTED) || (memoState == (STARTED + BALANKI_WEIGHT))) ? "30532-01.html" : "30532-05.html";
						break;
					}
					case BALANKI:
					{
						htmltext = ((memoState == STARTED) || (memoState == (STARTED + SPIRON_WEIGHT))) ? "30533-01.html" : "30533-04.html";
						break;
					}
					case SILVERA:
					{
						if (memoState < BOTH_ELDERS)
						{
							htmltext = "30527-01.html";
						}
						else if (memoState == BOTH_ELDERS)
						{
							qs.setMemoState(GEMSTONES_WANTED);
							qs.setCond(5, true);
							htmltext = "30527-02.html";
						}
						else if (memoState == GEMSTONES_WANTED)
						{
							if (getQuestItemsCount(talker, GEMSTONE) >= REQUIRED_GEMSTONES)
							{
								takeItems(talker, GEMSTONE, -1);
								giveItems(talker, STOLEN_CALCULATOR, 1);
								qs.setMemoState(CALCULATOR_TAKEN);
								qs.setCond(6, true);
								htmltext = "30527-03.html";
							}
							else
							{
								htmltext = "30527-04.html";
							}
						}
						else
						{
							htmltext = "30527-05.html";
						}
						break;
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(talker);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isMemoState(GEMSTONES_WANTED) || !LocationUtil.checkIfInRange(1500, npc, killer, false))
		{
			return;
		}
		
		long gemstones = getQuestItemsCount(killer, GEMSTONE);
		if ((gemstones < REQUIRED_GEMSTONES) && (getRandom(10) <= 4))
		{
			giveItems(killer, GEMSTONE, 1);
			killer.Sounds.Add(((++gemstones) < REQUIRED_GEMSTONES) ? "ITEMSOUND_QUEST_ITEMGET" : "ITEMSOUND_QUEST_MIDDLE");
		}
	}
}
