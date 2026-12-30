#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00383_TreasureHunt : Quest
{
	
	private const int ESPEN = 30890;
	private const int PIRATES_CHEST = 31148;
	
	
	private const int THIEF_KEY = 1661;
	private const int PIRATES_TREASURE_MAP = 5915;
	
	
	private const int MIN_LEVEL = 42;
	
	
	private static readonly ItemHolder SCROLL_ENCHANT_ARMOR_C = new ItemHolder(952, 1);
	private static readonly ItemHolder SCROLL_ENCHANT_ARMOR_D = new ItemHolder(956, 1);
	private static readonly ItemHolder EMERALD = new ItemHolder(1337, 1);
	private static readonly ItemHolder BLUE_ONYX = new ItemHolder(1338, 2);
	private static readonly ItemHolder ONYX = new ItemHolder(1339, 2);
	private static readonly ItemHolder MITHRIL_GLOVES = new ItemHolder(2450, 1);
	private static readonly ItemHolder SAGES_WORN_GLOVES = new ItemHolder(2451, 1);
	private static readonly ItemHolder MOONSTONE = new ItemHolder(3447, 2);
	private static readonly ItemHolder ALEXANDRITE = new ItemHolder(3450, 1);
	private static readonly ItemHolder FIRE_EMERALD = new ItemHolder(3453, 1);
	private static readonly ItemHolder IMPERIAL_DIAMOND = new ItemHolder(3456, 1);
	private static readonly ItemHolder MUSICAL_SCORE_THEME_OF_LOVE = new ItemHolder(4408, 1);
	private static readonly ItemHolder MUSICAL_SCORE_THEME_OF_BATTLE = new ItemHolder(4409, 1);
	private static readonly ItemHolder MUSICAL_SCORE_THEME_OF_CELEBRATION = new ItemHolder(4418, 1);
	private static readonly ItemHolder MUSICAL_SCORE_THEME_OF_COMEDY = new ItemHolder(4419, 1);
	private static readonly ItemHolder DYE_S1C3_C = new ItemHolder(4481, 1); 
	private static readonly ItemHolder DYE_S1D3_C = new ItemHolder(4482, 1); 
	private static readonly ItemHolder DYE_C1S3_C = new ItemHolder(4483, 1); 
	private static readonly ItemHolder DYE_C1C3_C = new ItemHolder(4484, 1); 
	private static readonly ItemHolder DYE_D1S3_C = new ItemHolder(4485, 1); 
	private static readonly ItemHolder DYE_D1C3_C = new ItemHolder(4486, 1); 
	private static readonly ItemHolder DYE_I1M3_C = new ItemHolder(4487, 1); 
	private static readonly ItemHolder DYE_I1W3_C = new ItemHolder(4488, 1); 
	private static readonly ItemHolder DYE_M1I3_C = new ItemHolder(4489, 1); 
	private static readonly ItemHolder DYE_M1W3_C = new ItemHolder(4490, 1); 
	private static readonly ItemHolder DYE_W1I3_C = new ItemHolder(4491, 1); 
	private static readonly ItemHolder DYE_W1M3_C = new ItemHolder(4492, 1); 
	
	public Q00383_TreasureHunt()
	{
		Id=383;
		addStartNpc(ESPEN);
		addTalkId(ESPEN, PIRATES_CHEST);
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
			case "trader_espen_q0383_04.htm":
			{
				htmltext = evt;
				break;
			}
			case "trader_espen_q0383_05.htm":
			{
				if (hasQuestItems(player, PIRATES_TREASURE_MAP))
				{
					giveAdena(player, 1000, false);
					takeItems(player, PIRATES_TREASURE_MAP, 1);
					htmltext = evt;
				}
				break;
			}
			case "trader_espen_q0383_06.htm":
			{
				htmltext = (hasQuestItems(player, PIRATES_TREASURE_MAP)) ? evt : "trader_espen_q0383_07.html";
				break;
			}
			case "trader_espen_q0383_08.htm":
			{
				if (hasQuestItems(player, PIRATES_TREASURE_MAP))
				{
					qs.startQuest();
					takeItems(player, PIRATES_TREASURE_MAP, 1);
					htmltext = evt;
				}
				break;
			}
			case "trader_espen_q0383_09.html":
			case "trader_espen_q0383_10.html":
			case "trader_espen_q0383_11.html":
			{
				if (qs.isCond(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "trader_espen_q0383_12.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "pirates_t_chest_q0383_03.html":
			{
				if (qs.isCond(2))
				{
					if (hasQuestItems(player, THIEF_KEY))
					{
						takeItems(player, THIEF_KEY, 1);
						qs.exitQuest(true, true);
						htmltext = evt;
						int bonus = 0;
						int random = getRandom(100);
						if (random < 5)
						{
							rewardItems(player, MITHRIL_GLOVES);
						}
						else if (random < 6)
						{
							rewardItems(player, SAGES_WORN_GLOVES);
						}
						else if (random < 18)
						{
							rewardItems(player, SCROLL_ENCHANT_ARMOR_D);
						}
						else if (random < 28)
						{
							rewardItems(player, SCROLL_ENCHANT_ARMOR_C);
						}
						else
						{
							bonus += 500;
						}
						
						random = getRandom(1000);
						if (random < 25)
						{
							rewardItems(player, DYE_S1C3_C);
						}
						else if (random < 50)
						{
							rewardItems(player, DYE_S1D3_C);
						}
						else if (random < 75)
						{
							rewardItems(player, DYE_C1S3_C);
						}
						else if (random < 100)
						{
							rewardItems(player, DYE_C1C3_C);
						}
						else if (random < 125)
						{
							rewardItems(player, DYE_D1S3_C);
						}
						else if (random < 150)
						{
							rewardItems(player, DYE_D1C3_C);
						}
						else if (random < 175)
						{
							rewardItems(player, DYE_I1M3_C);
						}
						else if (random < 200)
						{
							rewardItems(player, DYE_I1W3_C);
						}
						else if (random < 225)
						{
							rewardItems(player, DYE_M1I3_C);
						}
						else if (random < 250)
						{
							rewardItems(player, DYE_M1W3_C);
						}
						else if (random < 275)
						{
							rewardItems(player, DYE_W1I3_C);
						}
						else if (random < 300)
						{
							rewardItems(player, DYE_W1M3_C);
						}
						else
						{
							bonus += 300;
						}
						
						random = getRandom(100);
						if (random < 4)
						{
							rewardItems(player, EMERALD);
						}
						else if (random < 8)
						{
							rewardItems(player, BLUE_ONYX);
						}
						else if (random < 12)
						{
							rewardItems(player, ONYX);
						}
						else if (random < 16)
						{
							rewardItems(player, MOONSTONE);
						}
						else if (random < 20)
						{
							rewardItems(player, ALEXANDRITE);
						}
						else if (random < 25)
						{
							rewardItems(player, FIRE_EMERALD);
						}
						else if (random < 27)
						{
							rewardItems(player, IMPERIAL_DIAMOND);
						}
						else
						{
							bonus += 500;
						}
						
						random = getRandom(100);
						if (random < 20)
						{
							rewardItems(player, MUSICAL_SCORE_THEME_OF_LOVE);
						}
						else if (random < 40)
						{
							rewardItems(player, MUSICAL_SCORE_THEME_OF_BATTLE);
						}
						else if (random < 60)
						{
							rewardItems(player, MUSICAL_SCORE_THEME_OF_CELEBRATION);
						}
						else if (random < 80)
						{
							rewardItems(player, MUSICAL_SCORE_THEME_OF_COMEDY);
						}
						else
						{
							bonus += 500;
						}
						
						giveAdena(player, bonus, true);
					}
					else
					{
						htmltext = "pirates_t_chest_q0383_02.html";
					}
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
			if (player.getLevel() < MIN_LEVEL)
			{
				htmltext = "trader_espen_q0383_01.html";
			}
			else if (!hasQuestItems(player, PIRATES_TREASURE_MAP))
			{
				htmltext = "trader_espen_q0383_02.html";
			}
			else
			{
				htmltext = "trader_espen_q0383_03.htm";
			}
		}
		else if (qs.isStarted())
		{
			if (npc.getId() == ESPEN)
			{
				if (qs.isCond(1))
				{
					htmltext = "trader_espen_q0383_13.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "trader_espen_q0383_14.html";
				}
			}
			else
			{
				if (qs.isCond(2))
				{
					htmltext = "pirates_t_chest_q0383_01.html";
				}
			}
		}
		
		return htmltext;
	}
}
