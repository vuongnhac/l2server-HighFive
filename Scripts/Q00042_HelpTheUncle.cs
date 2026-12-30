#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00042_HelpTheUncle : Quest
{
	
	private const int WATERS = 30828;
	private const int SOPHYA = 30735;
	
	
	private const int MONSTER_EYE_DESTROYER = 20068;
	private const int MONSTER_EYE_GAZER = 20266;
	
	
	private const int TRIDENT = 291;
	private const int MAP_PIECE = 7548;
	private const int MAP = 7549;
	private const int PET_TICKET = 7583;
	
	public Q00042_HelpTheUncle()
	{
		Id=42;
		addStartNpc(WATERS);
		addTalkId(WATERS, SOPHYA);
		addKillId(MONSTER_EYE_DESTROYER, MONSTER_EYE_GAZER);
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
			case "30828-01.htm":
			{
				qs.startQuest();
				break;
			}
			case "30828-03.html":
			{
				if (!qs.isCond(1))
				{
					htmltext = null;
				}
				else if (hasQuestItems(player, TRIDENT))
				{
					takeItems(player, TRIDENT, 1);
					qs.setCond(2, true);
				}
				else
				{
					htmltext = "30828-03a.html";
				}
				break;
			}
			case "30828-06.html":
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
					htmltext = "30828-06a.html";
				}
				break;
			}
			case "30735-02.html":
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
					htmltext = "30735-02a.html";
				}
				break;
			}
			case "30828-09.html":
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
			case WATERS:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= 25) ? "30828-00.htm" : "30828-00a.html";
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = hasQuestItems(player, TRIDENT) ? "30828-02.html" : "30828-02a.html";
								break;
							}
							case 2:
							{
								htmltext = "30828-04.html";
								break;
							}
							case 3:
							{
								htmltext = (getQuestItemsCount(player, MAP_PIECE) >= 30) ? "30828-05.html" : "30828-04.html";
								break;
							}
							case 4:
							{
								htmltext = "30828-07.html";
								break;
							}
							case 5:
							{
								htmltext = "30828-08.html";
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
			case SOPHYA:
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
							htmltext = "30735-01.html";
						}
						break;
					}
					case 5:
					{
						htmltext = "30735-03.html";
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
