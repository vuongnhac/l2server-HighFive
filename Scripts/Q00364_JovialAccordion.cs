#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00364_JovialAccordion : Quest
{
	
	private const int SABRIN = 30060;
	private const int XABER = 30075;
	private const int SWAN = 30957;
	private const int BARBADO = 30959;
	private const int BEER_CHEST = 30960;
	private const int CLOTH_CHEST = 30961;
	
	
	private const int STOLEN_BLACK_BEER = 4321;
	private const int STOLEN_EVENT_CLOTHES = 4322;
	private const int CLOTHES_CHEST_KEY = 4323;
	private const int BEER_CHEST_KEY = 4324;
	private const int THEME_OF_THE_FEAST = 4421;
	
	
	private const int MIN_LEVEL = 15;
	
	public Q00364_JovialAccordion()
	{
		Id=364;
		addStartNpc(BARBADO);
		addTalkId(BARBADO, BEER_CHEST, CLOTH_CHEST, SABRIN, XABER, SWAN);
		registerQuestItems(STOLEN_BLACK_BEER, STOLEN_EVENT_CLOTHES, CLOTHES_CHEST_KEY, BEER_CHEST_KEY);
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
			case "START":
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = "barbado_q0364_02.htm";
				}
				else
				{
					htmltext = "barbado_q0364_03.htm";
				}
				break;
			}
			case "OPEN_CHEST":
			{
				if (hasQuestItems(player, BEER_CHEST_KEY))
				{
					if (getRandomBoolean())
					{
						giveItems(player, STOLEN_BLACK_BEER, 1);
						htmltext = "beer_chest_q0364_02.html";
					}
					else
					{
						htmltext = "beer_chest_q0364_04.html";
					}
					
					takeItems(player, BEER_CHEST_KEY, -1);
				}
				else
				{
					htmltext = "beer_chest_q0364_03.html";
				}
				break;
			}
			case "OPEN_CLOTH_CHEST":
			{
				if (hasQuestItems(player, CLOTHES_CHEST_KEY))
				{
					if (getRandomBoolean())
					{
						giveItems(player, STOLEN_EVENT_CLOTHES, 1);
						htmltext = "cloth_chest_q0364_02.html";
					}
					else
					{
						htmltext = "cloth_chest_q0364_04.html";
					}
					
					takeItems(player, CLOTHES_CHEST_KEY, -1);
				}
				else
				{
					htmltext = "cloth_chest_q0364_03.html";
				}
				break;
			}
			case "swan_q0364_02.html":
			{
				giveItems(player, CLOTHES_CHEST_KEY, 1);
				giveItems(player, BEER_CHEST_KEY, 1);
				qs.setMemoState(2);
				qs.setCond(2, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if (npc.getId() == BARBADO)
				{
					htmltext = "barbado_q0364_01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (npc.getId())
				{
					case BARBADO:
					{
						switch (qs.getMemoState())
						{
							case 1:
							case 2:
							case 3:
							case 4:
							{
								htmltext = "barbado_q0364_04.html";
								break;
							}
							case 5:
							{
								rewardItems(player, THEME_OF_THE_FEAST, 1);
								qs.exitQuest(true, true);
								htmltext = "barbado_q0364_05.html";
								break;
							}
						}
						break;
					}
					case BEER_CHEST:
					{
						htmltext = "beer_chest_q0364_01.html";
						break;
					}
					case CLOTH_CHEST:
					{
						htmltext = "cloth_chest_q0364_01.html";
						break;
					}
					case SABRIN:
					{
						if (hasQuestItems(player, STOLEN_BLACK_BEER))
						{
							takeItems(player, STOLEN_BLACK_BEER, -1);
							htmltext = "sabrin_q0364_01.html";
							if (qs.isMemoState(2))
							{
								qs.setMemoState(3);
							}
							else if (qs.isMemoState(3))
							{
								qs.setMemoState(4);
							}
						}
						else
						{
							htmltext = "sabrin_q0364_02.html";
						}
						break;
					}
					case XABER:
					{
						if (hasQuestItems(player, STOLEN_EVENT_CLOTHES))
						{
							takeItems(player, STOLEN_EVENT_CLOTHES, -1);
							htmltext = "xaber_q0364_01.html";
							if (qs.isMemoState(2))
							{
								qs.setMemoState(3);
							}
							else if (qs.isMemoState(3))
							{
								qs.setMemoState(4);
							}
						}
						else
						{
							htmltext = "xaber_q0364_02.html";
						}
						break;
					}
					case SWAN:
					{
						switch (qs.getMemoState())
						{
							case 1:
							{
								htmltext = "swan_q0364_01.html";
								break;
							}
							case 2:
							case 3:
							{
								if (hasAtLeastOneQuestItem(player, BEER_CHEST_KEY, CLOTHES_CHEST_KEY, STOLEN_BLACK_BEER, STOLEN_EVENT_CLOTHES))
								{
									htmltext = "swan_q0364_03.html";
								}
								else if (!hasQuestItems(player, BEER_CHEST_KEY, CLOTHES_CHEST_KEY, STOLEN_BLACK_BEER, STOLEN_EVENT_CLOTHES))
								{
									if (qs.isMemoState(2))
									{
										player.Sounds.Add("ITEMSOUND_QUEST_GIVEUP");
										qs.exitQuest(true, true);
										htmltext = "swan_q0364_06.html";
									}
									else
									{
										qs.setMemoState(5);
										qs.setCond(3, true);
										htmltext = "swan_q0364_05.html";
									}
								}
								break;
							}
							case 4:
							{
								if (!hasQuestItems(player, BEER_CHEST_KEY, CLOTHES_CHEST_KEY, STOLEN_BLACK_BEER, STOLEN_EVENT_CLOTHES))
								{
									qs.setMemoState(5);
									qs.setCond(3, true);
									giveAdena(player, 100, true);
									htmltext = "swan_q0364_04.html";
								}
								break;
							}
							case 5:
							{
								htmltext = "swan_q0364_07.html";
								break;
							}
						}
						break;
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
}
