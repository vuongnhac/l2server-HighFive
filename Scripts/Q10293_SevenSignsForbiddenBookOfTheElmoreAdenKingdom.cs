#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10293_SevenSignsForbiddenBookOfTheElmoreAdenKingdom : Quest
{
	
	private const int SOPHIA1 = 32596;
	private const int ELCADIA = 32784;
	private const int ELCADIA_INSTANCE = 32785;
	private const int PILE_OF_BOOKS1 = 32809;
	private const int PILE_OF_BOOKS2 = 32810;
	private const int PILE_OF_BOOKS3 = 32811;
	private const int PILE_OF_BOOKS4 = 32812;
	private const int PILE_OF_BOOKS5 = 32813;
	private const int SOPHIA2 = 32861;
	private const int SOPHIA3 = 32863;
	
	
	private const int SOLINAS_BIOGRAPHY = 17213;
	
	
	private const int MIN_LEVEL = 81;
	
	public Q10293_SevenSignsForbiddenBookOfTheElmoreAdenKingdom()
	{
		Id=10293;
		addFirstTalkId(SOPHIA3);
		addStartNpc(ELCADIA);
		addTalkId(ELCADIA, ELCADIA_INSTANCE, SOPHIA1, SOPHIA2, SOPHIA3, PILE_OF_BOOKS1, PILE_OF_BOOKS2, PILE_OF_BOOKS3, PILE_OF_BOOKS4, PILE_OF_BOOKS5);
		registerQuestItems(SOLINAS_BIOGRAPHY);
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
			case "32784-03.htm":
			{
				if (qs.isCreated() && canStart(player))
				{
					htmltext = evt;
				}
				break;
			}
			case "32784-04.html":
			{
				if (qs.isCreated() && canStart(player))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "32784-05.html":
			case "32863-02.html":
			case "32863-03.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
			case "32861-13.html":
			{
				if (qs.isCond(7))
				{
					htmltext = evt;
				}
				break;
			}
			case "32784-07.html":
			case "32784-08.html":
			{
				if (qs.isCond(8))
				{
					htmltext = evt;
				}
				break;
			}
			case "REWARD":
			{
				if (!qs.isCond(8) || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				if (player.isSubClassActive())
				{
					htmltext = "32784-10.html";
				}
				else
				{
					addExpAndSp(player, 15000000, 1500000);
					qs.exitQuest(false, true);
					htmltext = "32784-09.html";
				}
				break;
			}
			case "32785-02.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32785-07.html":
			{
				if (qs.isCond(4))
				{
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "32596-03.html":
			case "32596-04.html":
			{
				int cond = qs.getCond();
				if ((cond >= 1) && (cond < 8))
				{
					htmltext = evt;
				}
				break;
			}
			case "32861-02.html":
			case "32861-03.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "32861-04.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "32861-07.html":
			{
				if (qs.isCond(3))
				{
					htmltext = evt;
				}
				break;
			}
			case "32861-08.html":
			{
				if (qs.isCond(3))
				{
					qs.setCond(4, true);
					htmltext = evt;
				}
				break;
			}
			case "32861-11.html":
			{
				if (qs.isCond(5))
				{
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "32809-02.html":
			{
				if (qs.isCond(6))
				{
					qs.setCond(7, true);
					giveItems(player, SOLINAS_BIOGRAPHY, 1);
					htmltext = evt;
				}
				break;
			}
			case "32810-02.html":
			case "32811-02.html":
			case "32812-02.html":
			case "32813-02.html":
			{
				if (qs.isCond(6))
				{
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int cond = qs.getCond();
		return ((cond >= 1) && (cond < 8)) ? "32863-01.html" : "32863-04.html";
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case ELCADIA:
			{
				if (qs.isCompleted())
				{
					htmltext = "32784-02.html";
				}
				else if (qs.isCreated())
				{
					htmltext = canStart(player) ? "32784-01.htm" : "32784-11.htm";
				}
				else if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						htmltext = "32784-06.html";
					}
					else if (qs.isCond(8))
					{
						htmltext = "32784-07.html";
					}
				}
				break;
			}
			case ELCADIA_INSTANCE:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "32785-01.html";
						break;
					}
					case 2:
					{
						htmltext = "32785-04.html";
						qs.setCond(3, true);
						break;
					}
					case 3:
					{
						htmltext = "32785-05.html";
						break;
					}
					case 4:
					{
						htmltext = "32785-06.html";
						break;
					}
					case 5:
					{
						htmltext = "32785-08.html";
						break;
					}
					case 6:
					{
						htmltext = "32785-09.html";
						break;
					}
					case 7:
					{
						qs.setCond(8, true);
						htmltext = "32785-11.html";
						break;
					}
					case 8:
					{
						htmltext = "32785-12.html";
						break;
					}
				}
				break;
			}
			case SOPHIA1:
			{
				if (qs.isStarted())
				{
					int cond = qs.getCond();
					if ((cond >= 1) && (cond < 8))
					{
						htmltext = "32596-01.html";
					}
					else
					{
						htmltext = "32596-05.html";
					}
				}
				break;
			}
			case SOPHIA2:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "32861-01.html";
						break;
					}
					case 2:
					{
						htmltext = "32861-05.html";
						break;
					}
					case 3:
					{
						htmltext = "32861-06.html";
						break;
					}
					case 4:
					{
						htmltext = "32861-09.html";
						break;
					}
					case 5:
					{
						htmltext = "32861-10.html";
						break;
					}
					case 6:
					case 7:
					{
						htmltext = "32861-12.html";
						break;
					}
					case 8:
					{
						htmltext = "32861-14.html";
						break;
					}
				}
				break;
			}
			case PILE_OF_BOOKS1:
			{
				if (qs.isCond(6))
				{
					htmltext = "32809-01.html";
				}
				break;
			}
			case PILE_OF_BOOKS2:
			{
				if (qs.isCond(6))
				{
					htmltext = "32810-01.html";
				}
				break;
			}
			case PILE_OF_BOOKS3:
			{
				if (qs.isCond(6))
				{
					htmltext = "32811-01.html";
				}
				break;
			}
			case PILE_OF_BOOKS4:
			{
				if (qs.isCond(6))
				{
					htmltext = "32812-01.html";
				}
				break;
			}
			case PILE_OF_BOOKS5:
			{
				if (qs.isCond(6))
				{
					htmltext = "32813-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	private static bool canStart(Player player)
	{
		QuestState previous = player.getQuestState("Q10292_SevenSignsGirlOfDoubt");
		return (player.getLevel() >= MIN_LEVEL) && (previous != null) && previous.isCompleted();
	}
}
