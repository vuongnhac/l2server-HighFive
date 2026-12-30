#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00033_MakeAPairOfDressShoes : Quest
{
	
	private const int IAN = 30164;
	private const int WOODLEY = 30838;
	private const int LEIKAR = 31520;
	
	
	private const int LEATHER = 1882;
	private const int THREAD = 1868;
	private const int DRESS_SHOES_BOX = 7113;
	
	
	private const int MIN_LEVEL = 60;
	private const int LEATHER_COUNT = 200;
	private const int THREAD_COUNT = 600;
	private const int ADENA_COUNT = 500000;
	private const int ADENA_COUNT2 = 200000;
	private const int ADENA_COUNT3 = 300000;
	
	public Q00033_MakeAPairOfDressShoes()
	{
		Id=33;
		addStartNpc(WOODLEY);
		addTalkId(WOODLEY, IAN, LEIKAR);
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
			case "30838-03.htm":
			{
				qs.startQuest();
				break;
			}
			case "30838-06.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				qs.setCond(3, true);
				break;
			}
			case "30838-09.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				if ((getQuestItemsCount(player, LEATHER) >= LEATHER_COUNT) && (getQuestItemsCount(player, THREAD) >= THREAD_COUNT) && (player.getAdena() >= ADENA_COUNT2))
				{
					takeItems(player, LEATHER, LEATHER_COUNT);
					takeItems(player, THREAD, THREAD_COUNT);
					takeItems(player, Inventory.ADENA_ID, ADENA_COUNT2);
					qs.setCond(4, true);
				}
				else
				{
					htmltext = "30838-10.html";
				}
				break;
			}
			case "30838-13.html":
			{
				if (!qs.isCond(5))
				{
					return null;
				}
				
				giveItems(player, DRESS_SHOES_BOX, 1);
				qs.exitQuest(false, true);
				break;
			}
			case "31520-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				qs.setCond(2, true);
				break;
			}
			case "30164-02.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				if (player.getAdena() < ADENA_COUNT3)
				{
					return "30164-03.html";
				}
				
				takeItems(player, Inventory.ADENA_ID, ADENA_COUNT3);
				qs.setCond(5, true);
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
			case WOODLEY:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30838-01.htm" : "30838-02.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "30838-04.html";
								break;
							}
							case 2:
							{
								htmltext = "30838-05.html";
								break;
							}
							case 3:
							{
								htmltext = ((getQuestItemsCount(player, LEATHER) >= LEATHER_COUNT) && (getQuestItemsCount(player, THREAD) >= THREAD_COUNT) && (player.getAdena() >= ADENA_COUNT)) ? "30838-07.html" : "30838-08.html";
								break;
							}
							case 4:
							{
								htmltext = "30838-11.html";
								break;
							}
							case 5:
							{
								htmltext = "30838-12.html";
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
			case LEIKAR:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(1))
					{
						htmltext = "31520-01.html";
					}
					else if (qs.isCond(2))
					{
						htmltext = "31520-03.html";
					}
				}
				break;
			}
			case IAN:
			{
				if (qs.isStarted())
				{
					if (qs.isCond(4))
					{
						htmltext = "30164-01.html";
					}
					else if (qs.isCond(5))
					{
						htmltext = "30164-04.html";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
