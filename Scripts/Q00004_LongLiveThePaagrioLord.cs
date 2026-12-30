#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00004_LongLiveThePaagrioLord : Quest
{
	
	private const int KUNAI = 30559;
	private const int USKA = 30560;
	private const int GROOKIN = 30562;
	private const int VARKEES = 30566;
	private const int NAKUSIN = 30578;
	private const int HESTUI = 30585;
	private const int URUTU = 30587;
	
	
	private const int CLUB = 4;
	private const int HONEY_KHANDAR = 1541;
	private const int BEAR_FUR_CLOAK = 1542;
	private const int BLOODY_AXE = 1543;
	private const int ANCESTOR_SKULL = 1544;
	private const int SPIDER_DUST = 1545;
	private const int DEEP_SEA_ORB = 1546;
	
	
	private const int MIN_LEVEL = 2;
	private const int MIN_GIFTS = 5;
	private const int GUIDE_MISSION = 41;
	
	public Q00004_LongLiveThePaagrioLord()
	{
		Id=4;
		addStartNpc(NAKUSIN);
		addTalkId(NAKUSIN, VARKEES, URUTU, HESTUI, KUNAI, USKA, GROOKIN);
		registerQuestItems(HONEY_KHANDAR, BEAR_FUR_CLOAK, BLOODY_AXE, ANCESTOR_SKULL, SPIDER_DUST, DEEP_SEA_ORB);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("30578-05.html"))
		{
			return evt;
		}
		
		if (!evt.Equals("30578-03.htm"))
		{
			return null;
		}
		
		if (!qs.isCreated() || (player.getRace() != Race.ORC) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case NAKUSIN:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getRace() != Race.ORC) ? "30578-00.htm" : (player.getLevel() >= MIN_LEVEL) ? "30578-02.htm" : "30578-01.htm";
						break;
					}
					case Phase.STARTED:
					{
						if (!hasQuestItems(player, getRegisteredItemIds()))
						{
							htmltext = "30578-04.html";
							break;
						}
						
						giveItems(player, CLUB, 1);
						addExpAndSp(player, 4254, 335);
						giveAdena(player, 1850, true);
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
						
						htmltext = "30578-06.html";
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
			case VARKEES:
			{
				htmltext = giveItem(player, qs, npc.getId(), HONEY_KHANDAR);
				break;
			}
			case URUTU:
			{
				htmltext = giveItem(player, qs, npc.getId(), DEEP_SEA_ORB);
				break;
			}
			case HESTUI:
			{
				htmltext = giveItem(player, qs, npc.getId(), BEAR_FUR_CLOAK);
				break;
			}
			case KUNAI:
			{
				htmltext = giveItem(player, qs, npc.getId(), SPIDER_DUST);
				break;
			}
			case USKA:
			{
				htmltext = giveItem(player, qs, npc.getId(), ANCESTOR_SKULL);
				break;
			}
			case GROOKIN:
			{
				htmltext = giveItem(player, qs, npc.getId(), BLOODY_AXE);
				break;
			}
		}
		
		return htmltext;
	}
	
	private string giveItem(Player player, QuestState qs, int npcId, int itemId)
	{
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		else if (hasQuestItems(player, itemId))
		{
			return npcId + "-02.html";
		}
		
		giveItems(player, itemId, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		if (getQuestItemsCount(player, getRegisteredItemIds()) >= MIN_GIFTS)
		{
			qs.setCond(2, true);
		}
		
		return npcId + "-01.html";
	}
}
