#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00043_HelpTheSister : Quest
{
	
	private const int COOPER = 30829;
	private const int GALLADUCCI = 30097;
	
	
	private const int SPECTER = 20171;
	private const int SORROW_MAIDEN = 20197;
	
	
	private const int CRAFTED_DAGGER = 220;
	private const int MAP_PIECE = 7550;
	private const int MAP = 7551;
	private const int PET_TICKET = 7584;
	
	public Q00043_HelpTheSister()
	{
		Id=43;
		addStartNpc(COOPER);
		addTalkId(COOPER, GALLADUCCI);
		addKillId(SORROW_MAIDEN, SPECTER);
		registerQuestItems(MAP, MAP_PIECE);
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
			case "30829-01.htm":
			{
				qs.startQuest();
				break;
			}
			case "30829-03.html":
			{
				if (!qs.isCond(1))
				{
					htmltext = null;
				}
				else if (hasQuestItems(player, CRAFTED_DAGGER))
				{
					takeItems(player, CRAFTED_DAGGER, 1);
					qs.setCond(2, true);
				}
				else
				{
					htmltext = getNoQuestMsg(player);
				}
				break;
			}
			case "30829-06.html":
			{
				if (!qs.isCond(3))
				{
					htmltext = null;
				}
				else if (getQuestItemsCount(player, MAP_PIECE) >= 30)
				{
					takeItems(player, MAP_PIECE, 30);
					giveItems(player, MAP, 1);
					qs.setCond(4, true);
				}
				else
				{
					htmltext = "30829-06a.html";
				}
				break;
			}
			case "30097-02.html":
			{
				if (!qs.isCond(4))
				{
					htmltext = null;
				}
				else if (hasQuestItems(player, MAP))
				{
					takeItems(player, MAP, -1);
					qs.setCond(5, true);
				}
				else
				{
					htmltext = "30097-02a.html";
				}
				break;
			}
			case "30829-09.html":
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
			case COOPER:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= 26) ? "30829-00.htm" : "30829-00a.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = hasQuestItems(player, CRAFTED_DAGGER) ? "30829-02.html" : "30829-02a.html";
								break;
							}
							case 2:
							{
								htmltext = "30829-04.html";
								break;
							}
							case 3:
							{
								htmltext = (getQuestItemsCount(player, MAP_PIECE) >= 30) ? "30829-05.html" : "30829-04.html";
								break;
							}
							case 4:
							{
								htmltext = "30829-07.html";
								break;
							}
							case 5:
							{
								htmltext = "30829-08.html";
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
			case GALLADUCCI:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				switch (qs.getCond())
				{
					case 4:
					{
						if (hasQuestItems(player, MAP))
						{
							htmltext = "30097-01.html";
						}
						break;
					}
					case 5:
					{
						htmltext = "30097-03.html";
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
		giveItems(looter, MAP_PIECE, 1);
		if (getQuestItemsCount(looter, MAP_PIECE) >= 30)
		{
			qs.setCond(3, true);
		}
		else
		{
			looter.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
