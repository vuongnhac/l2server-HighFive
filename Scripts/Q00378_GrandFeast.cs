#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00378_GrandFeast : Quest
{
	
	private const int RANSPO = 30594;
	
	
	private const int JONAS_SALAD_RECIPE = 1455;
	private const int JONAS_SAUCE_RECIPE = 1456;
	private const int JONAS_STEAK_RECIPE = 1457;
	private const int THEME_OF_THE_FEAST = 4421;
	private const int OLD_WINE_15_YEAR = 5956;
	private const int OLD_WINE_30_YEAR = 5957;
	private const int OLD_WINE_60_YEAR = 5958;
	private const int RITRONS_DESSERT_RECIPE = 5959;
	
	
	private const int CORAL_EARRING = 846;
	private const int RED_CRESCENT_EARRING = 847;
	private const int ENCHANTED_EARRING = 848;
	private const int ENCHANTED_RING = 879;
	private const int RING_OF_DEVOTION = 890;
	private const int BLUE_DIAMOND_NECKLACE = 909;
	private const int NECKLACE_OF_DEVOTION = 910;
	
	
	private const int MIN_LEVEL = 20;
	
	public Q00378_GrandFeast()
	{
		Id=378;
		addStartNpc(RANSPO);
		addTalkId(RANSPO);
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
			case "warehouse_chief_ranspo_q0378_03.htm":
			{
				qs.setMemoStateEx(1, 0);
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "warehouse_chief_ranspo_q0378_05.html":
			{
				int i0 = qs.getMemoStateEx(1);
				if (hasQuestItems(player, OLD_WINE_15_YEAR))
				{
					takeItems(player, OLD_WINE_15_YEAR, 1);
					qs.setMemoStateEx(1, i0 + 10);
					qs.setCond(2, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "warehouse_chief_ranspo_q0378_08.html";
				}
				break;
			}
			case "warehouse_chief_ranspo_q0378_06.html":
			{
				int i0 = qs.getMemoStateEx(1);
				if (hasQuestItems(player, OLD_WINE_30_YEAR))
				{
					takeItems(player, OLD_WINE_30_YEAR, 1);
					qs.setMemoStateEx(1, i0 + 20);
					qs.setCond(2, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "warehouse_chief_ranspo_q0378_08.html";
				}
				break;
			}
			case "warehouse_chief_ranspo_q0378_07.html":
			{
				int i0 = qs.getMemoStateEx(1);
				if (hasQuestItems(player, OLD_WINE_60_YEAR))
				{
					takeItems(player, OLD_WINE_60_YEAR, 1);
					qs.setMemoStateEx(1, i0 + 30);
					qs.setCond(2, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "warehouse_chief_ranspo_q0378_08.html";
				}
				break;
			}
			case "warehouse_chief_ranspo_q0378_09.html":
			case "warehouse_chief_ranspo_q0378_18.html":
			{
				htmltext = evt;
				break;
			}
			case "warehouse_chief_ranspo_q0378_12.html":
			{
				if (hasQuestItems(player, THEME_OF_THE_FEAST))
				{
					takeItems(player, THEME_OF_THE_FEAST, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "warehouse_chief_ranspo_q0378_08.html";
				}
				break;
			}
			case "warehouse_chief_ranspo_q0378_14.html":
			{
				int i0 = qs.getMemoStateEx(1);
				if (hasQuestItems(player, JONAS_SALAD_RECIPE))
				{
					takeItems(player, JONAS_SALAD_RECIPE, 1);
					qs.setMemoStateEx(1, i0 + 1);
					qs.setCond(4, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "warehouse_chief_ranspo_q0378_17.html";
				}
				break;
			}
			case "warehouse_chief_ranspo_q0378_15.html":
			{
				int i0 = qs.getMemoStateEx(1);
				if (hasQuestItems(player, JONAS_SAUCE_RECIPE))
				{
					takeItems(player, JONAS_SAUCE_RECIPE, 1);
					qs.setMemoStateEx(1, i0 + 2);
					qs.setCond(4, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "warehouse_chief_ranspo_q0378_17.html";
				}
				break;
			}
			case "warehouse_chief_ranspo_q0378_16.html":
			{
				int i0 = qs.getMemoStateEx(1);
				if (hasQuestItems(player, JONAS_STEAK_RECIPE))
				{
					takeItems(player, JONAS_STEAK_RECIPE, 1);
					qs.setMemoStateEx(1, i0 + 3);
					qs.setCond(4, true);
					htmltext = evt;
				}
				else
				{
					htmltext = "warehouse_chief_ranspo_q0378_17.html";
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
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "warehouse_chief_ranspo_q0378_02.htm" : "warehouse_chief_ranspo_q0378_01.html";
		}
		else if (qs.isStarted())
		{
			switch (qs.getCond())
			{
				case 1:
				{
					htmltext = "warehouse_chief_ranspo_q0378_04.html";
					break;
				}
				case 2:
				{
					htmltext = (hasQuestItems(player, THEME_OF_THE_FEAST)) ? "warehouse_chief_ranspo_q0378_11.html" : "warehouse_chief_ranspo_q0378_10.html";
					break;
				}
				case 3:
				{
					htmltext = "warehouse_chief_ranspo_q0378_13.html";
					break;
				}
				case 4:
				{
					if (hasQuestItems(player, RITRONS_DESSERT_RECIPE))
					{
						takeItems(player, RITRONS_DESSERT_RECIPE, 1);
						int item = 0;
						int adena = 0;
						long quantity = 0;
						switch (qs.getMemoStateEx(1))
						{
							case 11:
							{
								item = RED_CRESCENT_EARRING;
								quantity = 1;
								adena = 5700;
								break;
							}
							case 12:
							{
								item = CORAL_EARRING;
								quantity = 2;
								adena = 1200;
								break;
							}
							case 13:
							{
								item = ENCHANTED_RING;
								quantity = 1;
								adena = 8100;
								break;
							}
							case 21:
							{
								item = CORAL_EARRING;
								quantity = 2;
								break;
							}
							case 22:
							{
								item = ENCHANTED_RING;
								quantity = 1;
								adena = 6900;
								break;
							}
							case 23:
							{
								item = NECKLACE_OF_DEVOTION;
								quantity = 1;
								break;
							}
							case 31:
							{
								item = BLUE_DIAMOND_NECKLACE;
								quantity = 1;
								adena = 25400;
								break;
							}
							case 32:
							{
								item = RING_OF_DEVOTION;
								quantity = 2;
								adena = 8500;
								break;
							}
							case 33:
							{
								item = ENCHANTED_EARRING;
								quantity = 1;
								adena = 2200;
								break;
							}
						}
						
						giveItems(player, item, quantity);
						giveAdena(player, adena, true);
						qs.exitQuest(true, true);
						htmltext = "warehouse_chief_ranspo_q0378_20.html";
					}
					else
					{
						htmltext = "warehouse_chief_ranspo_q0378_19.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
}
