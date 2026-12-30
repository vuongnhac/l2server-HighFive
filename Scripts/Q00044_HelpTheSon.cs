#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00044_HelpTheSon : Quest
{
	
	private const int LUNDY = 30827;
	private const int DRIKUS = 30505;
	
	
	private const int MAILLE_GUARD = 20921;
	private const int MAILLE_SCOUT = 20920;
	private const int MAILLE_LIZARDMAN = 20919;
	
	
	private const int WORK_HAMMER = 168;
	private const int GEMSTONE_FRAGMENT = 7552;
	private const int GEMSTONE = 7553;
	private const int PET_TICKET = 7585;
	
	public Q00044_HelpTheSon()
	{
		Id=44;
		addStartNpc(LUNDY);
		addTalkId(LUNDY, DRIKUS);
		addKillId(MAILLE_GUARD, MAILLE_LIZARDMAN, MAILLE_SCOUT);
		registerQuestItems(GEMSTONE, GEMSTONE_FRAGMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "30827-01.htm":
			{
				qs.startQuest();
				break;
			}
			case "30827-03.html":
			{
				if (!qs.isCond(1))
				{
					htmltext = null;
				}
				else if (hasQuestItems(player, WORK_HAMMER))
				{
					takeItems(player, WORK_HAMMER, 1);
					qs.setCond(2, true);
				}
				else
				{
					htmltext = "30827-03a.html";
				}
				break;
			}
			case "30827-06.html":
			{
				if (!qs.isCond(3))
				{
					htmltext = null;
				}
				else if (getQuestItemsCount(player, GEMSTONE_FRAGMENT) >= 30)
				{
					takeItems(player, GEMSTONE_FRAGMENT, 30);
					giveItems(player, GEMSTONE, 1);
					qs.setCond(4, true);
				}
				else
				{
					htmltext = "30827-06a.html";
				}
				break;
			}
			case "30505-02.html":
			{
				if (!qs.isCond(4))
				{
					htmltext = null;
				}
				else if (hasQuestItems(player, GEMSTONE))
				{
					takeItems(player, GEMSTONE, -1);
					qs.setCond(5, true);
				}
				else
				{
					htmltext = "30505-02a.html";
				}
				break;
			}
			case "30827-09.html":
			{
				if (!qs.isCond(5))
				{
					htmltext = null;
					break;
				}
				
				giveItems(player, PET_TICKET, 1);
				qs.exitQuest(false, true);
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
			case LUNDY:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= 24) ? "30827-00.htm" : "30827-00a.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = hasQuestItems(player, WORK_HAMMER) ? "30827-02.html" : "30827-02a.html";
								break;
							}
							case 2:
							{
								htmltext = "30827-04.html";
								break;
							}
							case 3:
							{
								htmltext = (getQuestItemsCount(player, GEMSTONE_FRAGMENT) >= 30) ? "30827-05.html" : "30827-04.html";
								break;
							}
							case 4:
							{
								htmltext = "30827-07.html";
								break;
							}
							case 5:
							{
								htmltext = "30827-08.html";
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
			case DRIKUS:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				switch (qs.getCond())
				{
					case 4:
					{
						if (hasQuestItems(player, GEMSTONE))
						{
							htmltext = "30505-01.html";
						}
						break;
					}
					case 5:
					{
						htmltext = "30505-03.html";
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, 2, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		Player looter = qs.getPlayer();
		giveItems(looter, GEMSTONE_FRAGMENT, 1);
		if (getQuestItemsCount(looter, GEMSTONE_FRAGMENT) >= 30)
		{
			qs.setCond(3, true);
		}
		else
		{
			looter.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
