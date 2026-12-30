#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00045_ToTalkingIsland : Quest
{
	
	private const int GALLADUCCI = 30097;
	private const int GENTLER = 30094;
	private const int SANDRA = 30090;
	private const int DUSTIN = 30116;
	
	
	private const int MARK_OF_TRAVELER = 7570;
	private const int GALLADUCCIS_ORDER_1 = 7563;
	private const int GALLADUCCIS_ORDER_2 = 7564;
	private const int GALLADUCCIS_ORDER_3 = 7565;
	private const int PURIFIED_MAGIC_NECKLACE = 7566;
	private const int GEMSTONE_POWDER = 7567;
	private const int MAGIC_SWORD_HILT = 7568;
	
	
	private const int MIN_LEVEL = 3;
	
	
	private const int SCROLL_OF_ESCAPE_TALKING_ISLAND_VILLAGE = 7554;
	
	public Q00045_ToTalkingIsland()
	{
		Id=45;
		addStartNpc(GALLADUCCI);
		addTalkId(GALLADUCCI, GENTLER, SANDRA, DUSTIN);
		registerQuestItems(GALLADUCCIS_ORDER_1, GALLADUCCIS_ORDER_2, GALLADUCCIS_ORDER_3, PURIFIED_MAGIC_NECKLACE, GEMSTONE_POWDER, MAGIC_SWORD_HILT);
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
			case "30097-04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					giveItems(player, GALLADUCCIS_ORDER_1, 1);
					htmltext = evt;
				}
				break;
			}
			case "30094-02.html":
			{
				if (qs.isCond(1) && hasQuestItems(player, GALLADUCCIS_ORDER_1))
				{
					takeItems(player, GALLADUCCIS_ORDER_1, -1);
					giveItems(player, MAGIC_SWORD_HILT, 1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "30094-03.html";
				}
				break;
			}
			case "30097-07.html":
			{
				if (qs.isCond(2) && hasQuestItems(player, MAGIC_SWORD_HILT))
				{
					takeItems(player, MAGIC_SWORD_HILT, -1);
					giveItems(player, GALLADUCCIS_ORDER_2, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "30097-08.html";
				}
				break;
			}
			case "30090-02.html":
			{
				if (qs.isCond(3) && hasQuestItems(player, GALLADUCCIS_ORDER_2))
				{
					takeItems(player, GALLADUCCIS_ORDER_2, -1);
					giveItems(player, GEMSTONE_POWDER, 1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "30090-03.html";
				}
				break;
			}
			case "30097-11.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, GEMSTONE_POWDER))
				{
					takeItems(player, GEMSTONE_POWDER, -1);
					giveItems(player, GALLADUCCIS_ORDER_3, 1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "30097-12.html";
				}
				break;
			}
			case "30116-02.html":
			{
				if (qs.isCond(5) && hasQuestItems(player, GALLADUCCIS_ORDER_3))
				{
					takeItems(player, GALLADUCCIS_ORDER_3, -1);
					giveItems(player, PURIFIED_MAGIC_NECKLACE, 1);
					qs.setCond(6, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "30116-03.html";
				}
				break;
			}
			case "30097-15.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, PURIFIED_MAGIC_NECKLACE))
				{
					giveItems(player, SCROLL_OF_ESCAPE_TALKING_ISLAND_VILLAGE, 1);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "30097-16.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		
		switch (npc.getId())
		{
			case GALLADUCCI:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						if (talker.getLevel() < MIN_LEVEL)
						{
							htmltext = "30097-03.html";
						}
						else
						{
							qs = talker.getQuestState("Q00006_StepIntoTheFuture");
							if ((qs != null) && qs.isCompleted() && hasQuestItems(talker, MARK_OF_TRAVELER))
							{
								htmltext = "30097-01.htm";
							}
							else
							{
								htmltext = "30097-02.html";
							}
						}
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30097-05.html";
								break;
							}
							case 2:
							{
								if (hasQuestItems(talker, MAGIC_SWORD_HILT))
								{
									htmltext = "30097-06.html";
								}
								break;
							}
							case 3:
							{
								htmltext = "30097-09.html";
								break;
							}
							case 4:
							{
								if (hasQuestItems(talker, GEMSTONE_POWDER))
								{
									htmltext = "30097-10.html";
								}
								break;
							}
							case 5:
							{
								htmltext = "30097-13.html";
								break;
							}
							case 6:
							{
								if (hasQuestItems(talker, PURIFIED_MAGIC_NECKLACE))
								{
									htmltext = "30097-14.html";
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
				break;
			}
			case GENTLER:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (qs.isCond(1) && hasQuestItems(talker, GALLADUCCIS_ORDER_1))
				{
					htmltext = "30094-01.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "30094-04.html";
				}
				break;
			}
			case SANDRA:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (qs.isCond(3) && hasQuestItems(talker, GALLADUCCIS_ORDER_2))
				{
					htmltext = "30090-01.html";
				}
				else if (qs.isCond(4))
				{
					htmltext = "30090-04.html";
				}
				break;
			}
			case DUSTIN:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (qs.isCond(5) && hasQuestItems(talker, GALLADUCCIS_ORDER_3))
				{
					htmltext = "30116-01.html";
				}
				else if (qs.isCond(6))
				{
					htmltext = "30116-04.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
