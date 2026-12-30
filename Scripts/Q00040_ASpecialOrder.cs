#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00040_ASpecialOrder : Quest
{
	
	private const int HELVETIA = 30081;
	private const int OFULLE = 31572;
	private const int GESTO = 30511;
	
	
	private const int ORANGE_SWIFT_FISH = 6450;
	private const int ORANGE_UGLY_FISH = 6451;
	private const int ORANGE_WIDE_FISH = 6452;
	private const int GOLDEN_COBOL = 5079;
	private const int BUR_COBOL = 5082;
	private const int GREAT_COBOL = 5084;
	private const int WONDROUS_CUBIC = 10632;
	private const int BOX_OF_FISH = 12764;
	private const int BOX_OF_SEED = 12765;
	
	
	private const int MIN_LEVEL = 40;
	
	public Q00040_ASpecialOrder()
	{
		Id=40;
		addStartNpc(HELVETIA);
		addTalkId(HELVETIA, OFULLE, GESTO);
		registerQuestItems(BOX_OF_FISH, BOX_OF_SEED);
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
			case "accept":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.setState(Phase.STARTED);
					player.Sounds.Add("ITEMSOUND_QUEST_ACCEPT");
					if (getRandomBoolean())
					{
						qs.setCond(2);
						htmltext = "30081-03.html";
					}
					else
					{
						qs.setCond(5);
						htmltext = "30081-04.html";
					}
				}
				break;
			}
			case "30081-07.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, BOX_OF_FISH))
				{
					rewardItems(player, WONDROUS_CUBIC, 1);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "30081-10.html":
			{
				if (qs.isCond(7) && hasQuestItems(player, BOX_OF_SEED))
				{
					rewardItems(player, WONDROUS_CUBIC, 1);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "31572-02.html":
			case "30511-02.html":
			{
				htmltext = evt;
				break;
			}
			case "31572-03.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30511-03.html":
			{
				if (qs.isCond(5))
				{
					qs.setCond(6, true);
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
			case HELVETIA:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30081-01.htm" : "30081-02.htm";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 2:
							case 3:
							{
								htmltext = "30081-05.html";
								break;
							}
							case 4:
							{
								if (hasQuestItems(player, BOX_OF_FISH))
								{
									htmltext = "30081-06.html";
								}
								break;
							}
							case 5:
							case 6:
							{
								htmltext = "30081-08.html";
								break;
							}
							case 7:
							{
								if (hasQuestItems(player, BOX_OF_SEED))
								{
									htmltext = "30081-09.html";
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
			case OFULLE:
			{
				switch (qs.getCond())
				{
					case 2:
					{
						htmltext = "31572-01.html";
						break;
					}
					case 3:
					{
						if ((getQuestItemsCount(player, ORANGE_SWIFT_FISH) >= 10) && (getQuestItemsCount(player, ORANGE_UGLY_FISH) >= 10) && (getQuestItemsCount(player, ORANGE_WIDE_FISH) >= 10))
						{
							qs.setCond(4, true);
							giveItems(player, BOX_OF_FISH, 1);
							takeItems(player, 10, ORANGE_SWIFT_FISH, ORANGE_UGLY_FISH, ORANGE_WIDE_FISH);
							htmltext = "31572-05.html";
						}
						else
						{
							htmltext = "31572-04.html";
						}
						break;
					}
					case 4:
					{
						htmltext = "31572-06.html";
						break;
					}
				}
				break;
			}
			case GESTO:
			{
				switch (qs.getCond())
				{
					case 5:
					{
						htmltext = "30511-01.html";
						break;
					}
					case 6:
					{
						if ((getQuestItemsCount(player, GOLDEN_COBOL) >= 40) && (getQuestItemsCount(player, BUR_COBOL) >= 40) && (getQuestItemsCount(player, GREAT_COBOL) >= 40))
						{
							qs.setCond(7, true);
							giveItems(player, BOX_OF_SEED, 1);
							takeItems(player, 40, GOLDEN_COBOL, BUR_COBOL, GREAT_COBOL);
							htmltext = "30511-05.html";
						}
						else
						{
							htmltext = "30511-04.html";
						}
						break;
					}
					case 7:
					{
						htmltext = "30511-06.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
