#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00037_MakeFormalWear : Quest
{
	
	private const int ALEXIS = 30842;
	private const int LEIKAR = 31520;
	private const int JEREMY = 31521;
	private const int MIST = 31627;
	
	
	private const int FORMAL_WEAR = 6408;
	private const int MYSTERIOUS_CLOTH = 7076;
	private const int JEWEL_BOX = 7077;
	private const int SEWING_KIT = 7078;
	private const int DRESS_SHOES_BOX = 7113;
	private const int BOX_OF_COOKIES = 7159;
	private const int ICE_WINE = 7160;
	private const int SIGNET_RING = 7164;
	
	
	private const int MIN_LEVEL = 60;
	
	public Q00037_MakeFormalWear()
	{
		Id=37;
		addStartNpc(ALEXIS);
		addTalkId(ALEXIS, JEREMY, LEIKAR, MIST);
		registerQuestItems(SIGNET_RING, ICE_WINE, BOX_OF_COOKIES);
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
			case "30842-03.htm":
			{
				qs.startQuest();
				break;
			}
			case "31520-02.html":
			{
				if (!qs.isCond(1))
				{
					return null;
				}
				
				giveItems(player, SIGNET_RING, 1);
				qs.setCond(2, true);
				break;
			}
			case "31521-02.html":
			{
				if (!qs.isCond(2))
				{
					return null;
				}
				
				giveItems(player, ICE_WINE, 1);
				qs.setCond(3, true);
				break;
			}
			case "31627-02.html":
			{
				if (!qs.isCond(3))
				{
					return null;
				}
				
				if (!hasQuestItems(player, ICE_WINE))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, ICE_WINE, -1);
				qs.setCond(4, true);
				break;
			}
			case "31521-05.html":
			{
				if (!qs.isCond(4))
				{
					return null;
				}
				
				giveItems(player, BOX_OF_COOKIES, 1);
				qs.setCond(5, true);
				break;
			}
			case "31520-05.html":
			{
				if (!qs.isCond(5))
				{
					return null;
				}
				
				if (!hasQuestItems(player, BOX_OF_COOKIES))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, BOX_OF_COOKIES, -1);
				qs.setCond(6, true);
				break;
			}
			case "31520-08.html":
			{
				if (!qs.isCond(6))
				{
					return null;
				}
				
				if (!hasQuestItems(player, SEWING_KIT, JEWEL_BOX, MYSTERIOUS_CLOTH))
				{
					return "31520-09.html";
				}
				
				takeItems(player, SEWING_KIT, 1);
				takeItems(player, JEWEL_BOX, 1);
				takeItems(player, MYSTERIOUS_CLOTH, 1);
				qs.setCond(7, true);
				break;
			}
			case "31520-12.html":
			{
				if (!qs.isCond(7))
				{
					return null;
				}
				
				if (!hasQuestItems(player, DRESS_SHOES_BOX, SIGNET_RING))
				{
					return "31520-13.html";
				}
				
				takeItems(player, DRESS_SHOES_BOX, 1);
				takeItems(player, SIGNET_RING, -1);
				giveItems(player, FORMAL_WEAR, 1);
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
			case ALEXIS:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (player.getLevel() >= MIN_LEVEL) ? "30842-01.htm" : "30842-02.html";
						break;
					}
					case Phase.STARTED:
					{
						if (qs.isCond(1))
						{
							htmltext = "30842-04.html";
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
					switch (qs.getCond())
					{
						case 1:
						{
							htmltext = "31520-01.html";
							break;
						}
						case 2:
						{
							htmltext = "31520-03.html";
							break;
						}
						case 5:
						{
							if (hasQuestItems(player, BOX_OF_COOKIES))
							{
								htmltext = "31520-04.html";
							}
							break;
						}
						case 6:
						{
							htmltext = hasQuestItems(player, SEWING_KIT, JEWEL_BOX, MYSTERIOUS_CLOTH) ? "31520-06.html" : "31520-07.html";
							break;
						}
						case 7:
						{
							htmltext = hasQuestItems(player, DRESS_SHOES_BOX) ? "31520-10.html" : "31520-11.html";
							break;
						}
					}
				}
				break;
			}
			case JEREMY:
			{
				if (qs.isStarted())
				{
					switch (qs.getCond())
					{
						case 2:
						{
							if (hasQuestItems(player, SIGNET_RING))
							{
								htmltext = "31521-01.html";
							}
							break;
						}
						case 3:
						{
							htmltext = "31521-03.html";
							break;
						}
						case 4:
						{
							htmltext = "31521-04.html";
							break;
						}
						case 5:
						{
							htmltext = "31521-06.html";
							break;
						}
					}
				}
				break;
			}
			case MIST:
			{
				if (qs.isCond(3))
				{
					if (hasQuestItems(player, ICE_WINE))
					{
						htmltext = "31627-01.html";
					}
				}
				else if (qs.isCond(4))
				{
					htmltext = "31627-03.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
}
