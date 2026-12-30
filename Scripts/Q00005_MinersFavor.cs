#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00005_MinersFavor : Quest
{
	
	private const int BOLTER = 30554;
	private const int SHARI = 30517;
	private const int GARITA = 30518;
	private const int REED = 30520;
	private const int BRUNON = 30526;
	
	
	private const int BOLTERS_LIST = 1547;
	private const int MINING_BOOTS = 1548;
	private const int MINERS_PICK = 1549;
	private const int BOOMBOOM_POWDER = 1550;
	private const int REDSTONE_BEER = 1551;
	private const int BOLTERS_SMELLY_SOCKS = 1552;
	private const int NECKLACE = 906;
	private static readonly int[] SUPPLIES =
	{
		MINING_BOOTS,
		MINERS_PICK,
		BOOMBOOM_POWDER,
		REDSTONE_BEER
	};
	
	
	private const int MIN_LEVEL = 2;
	private const int GUIDE_MISSION = 41;
	
	public Q00005_MinersFavor()
	{
		Id=5;
		addStartNpc(BOLTER);
		addTalkId(BOLTER, SHARI, GARITA, REED, BRUNON);
		registerQuestItems(BOLTERS_LIST, MINING_BOOTS, MINERS_PICK, BOOMBOOM_POWDER, REDSTONE_BEER, BOLTERS_SMELLY_SOCKS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "30554-03.htm":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				qs.startQuest();
				giveItems(player, BOLTERS_LIST, 1);
				giveItems(player, BOLTERS_SMELLY_SOCKS, 1);
				break;
			}
			case "30526-02.html":
			{
				if (!hasQuestItems(player, BOLTERS_SMELLY_SOCKS))
				{
					return "30526-04.html";
				}
				
				takeItems(player, BOLTERS_SMELLY_SOCKS, -1);
				giveItems(player, MINERS_PICK, 1);
				checkProgress(player, qs);
				break;
			}
			case "30554-05.html":
			{
				break;
			}
			default:
			{
				htmltext = null;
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
			case BOLTER:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30554-02.htm" : "30554-01.html";
						break;
					}
					case Phase.STARTED:
					{
						if (!hasQuestItems(player, BOLTERS_LIST, MINING_BOOTS, MINERS_PICK, BOOMBOOM_POWDER, REDSTONE_BEER))
						{
							htmltext = "30554-04.html";
						}
						else
						{
							giveItems(player, NECKLACE, 1);
							addExpAndSp(player, 5672, 446);
							giveAdena(player, 2466, true);
							qs.exitQuest(false, true);
							
							
							Quest newbieGuide = Guide;
							if (newbieGuide != null)
							{
								QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
								if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
								{
									setNRMemo(newbieGuideQs, GUIDE_MISSION);
									setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1);
									showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
								}
								else if ((getNRMemoState(newbieGuideQs, GUIDE_MISSION) % 10) != 1)
								{
									setNRMemo(newbieGuideQs, GUIDE_MISSION);
									setNRMemoState(newbieGuideQs, GUIDE_MISSION, getNRMemoState(newbieGuideQs, GUIDE_MISSION) + 1);
									showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
								}
							}
							
							htmltext = "30554-06.html";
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
			case BRUNON:
			{
				if (qs.isStarted())
				{
					htmltext = (hasQuestItems(player, MINERS_PICK)) ? "30526-03.html" : "30526-01.html";
				}
				break;
			}
			case REED:
			{
				htmltext = giveItem(player, qs, npc.getId(), REDSTONE_BEER);
				break;
			}
			case SHARI:
			{
				htmltext = giveItem(player, qs, npc.getId(), BOOMBOOM_POWDER);
				break;
			}
			case GARITA:
			{
				htmltext = giveItem(player, qs, npc.getId(), MINING_BOOTS);
				break;
			}
		}
		
		return htmltext;
	}
	
	private static void checkProgress(Player player, QuestState qs)
	{
		int count = 0;
		foreach (int itemId in SUPPLIES)
		{
			if (hasQuestItems(player, itemId))
			{
				count++;
			}
		}
		
		if (count >= 3)
		{
			qs.setCond(2, true);
		}
	}
	
	private static string giveItem(Player player, QuestState qs, int npcId, int itemId)
	{
		if (!qs.isStarted())
		{
			return getNoQuestMsg(qs.getPlayer());
		}
		else if (hasQuestItems(player, itemId))
		{
			return npcId + "-02.html";
		}
		
		giveItems(player, itemId, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		checkProgress(player, qs);
		return npcId + "-01.html";
	}
}
