#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00002_WhatWomenWant : Quest
{
	
	private const int ARUJIEN = 30223;
	private const int MIRABEL = 30146;
	private const int HERBIEL = 30150;
	private const int GREENIS = 30157;
	
	
	private const int ARUJIENS_LETTER1 = 1092;
	private const int ARUJIENS_LETTER2 = 1093;
	private const int ARUJIENS_LETTER3 = 1094;
	private const int POETRY_BOOK = 689;
	private const int GREENIS_LETTER = 693;
	private const int EARRING = 113;
	
	
	private const int MIN_LEVEL = 2;
	private const int GUIDE_MISSION = 41;
	
	public Q00002_WhatWomenWant()
	{
		Id=2;
		addStartNpc(ARUJIEN);
		addTalkId(ARUJIEN, MIRABEL, HERBIEL, GREENIS);
		registerQuestItems(ARUJIENS_LETTER1, ARUJIENS_LETTER2, ARUJIENS_LETTER3, POETRY_BOOK, GREENIS_LETTER);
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
			case "30223-04.htm":
			{
				if (!qs.isCreated())
				{
					htmltext = null;
					break;
				}
				
				qs.startQuest();
				giveItems(player, ARUJIENS_LETTER1, 1);
				break;
			}
			case "30223-08.html":
			{
				if (!qs.isCond(3))
				{
					htmltext = null;
					break;
				}
				
				takeItems(player, ARUJIENS_LETTER3, -1);
				giveItems(player, POETRY_BOOK, 1);
				qs.setCond(4, true);
				break;
			}
			case "30223-09.html":
			{
				if (!qs.isCond(3))
				{
					htmltext = null;
					break;
				}
				
				giveAdena(player, 450, true);
				rewardNewbieGuide(player);
				addExpAndSp(player, 4254, 335);
				giveAdena(player, 1850, true);
				qs.exitQuest(false, true);
				break;
			}
			case "30223-03.html":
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
			case ARUJIEN:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						Race race = player.getRace();
						htmltext = ((race != Race.ELF) && (race != Race.HUMAN)) ? "30223-00.htm" : (player.getLevel() >= MIN_LEVEL) ? "30223-02.htm" : "30223-01.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30223-05.html";
								break;
							}
							case 2:
							{
								htmltext = "30223-06.html";
								break;
							}
							case 3:
							{
								htmltext = "30223-07.html";
								break;
							}
							case 4:
							{
								htmltext = "30223-11.html";
								break;
							}
							case 5:
							{
								rewardNewbieGuide(player);
								giveItems(player, EARRING, 1);
								addExpAndSp(player, 4254, 335);
								giveAdena(player, 1850, true);
								qs.exitQuest(false, true);
								htmltext = "30223-10.html";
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
			case MIRABEL:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						qs.setCond(2, true);
						takeItems(player, ARUJIENS_LETTER1, -1);
						giveItems(player, ARUJIENS_LETTER2, 1);
						htmltext = "30146-01.html";
					}
					else
					{
						htmltext = "30146-02.html";
					}
				}
				break;
			}
			case HERBIEL:
			{
				if (qs.isStarted() && (qs.getCond() > 1))
				{
					if (qs.isCond(2))
					{
						qs.setCond(3, true);
						takeItems(player, ARUJIENS_LETTER2, -1);
						giveItems(player, ARUJIENS_LETTER3, 1);
						htmltext = "30150-01.html";
					}
					else
					{
						htmltext = "30150-02.html";
					}
				}
				break;
			}
			case GREENIS:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(4))
					{
						qs.setCond(5, true);
						takeItems(player, POETRY_BOOK, -1);
						giveItems(player, GREENIS_LETTER, 1);
						htmltext = "30157-02.html";
					}
					else if (qs.isCond(5))
					{
						htmltext = "30157-03.html";
					}
					else
					{
						htmltext = "30157-01.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	private void rewardNewbieGuide(Player player)
	{
		Quest newbieGuide = Guide;
		if (newbieGuide == null)
		{
			return;
		}
		
		QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
		if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
		{
			setNRMemo(newbieGuideQs, GUIDE_MISSION);
			setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1);
			showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
			return;
		}
		
		int memoState = getNRMemoState(newbieGuideQs, GUIDE_MISSION);
		if ((memoState % 10) != 1)
		{
			setNRMemo(newbieGuideQs, GUIDE_MISSION);
			setNRMemoState(newbieGuideQs, GUIDE_MISSION, memoState + 1);
			showOnScreenMsg(player, NpcStringId.DELIVERY_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
		}
	}
}
