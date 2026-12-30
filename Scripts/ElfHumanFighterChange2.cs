#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ElfHumanFighterChange2 : NpcScript
{
	
	private static int[] NPCS =
	{
		30109, 
		30187, 
		30689, 
		30849, 
		30900, 
		31276, 
		31321, 
		31965, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private const int MARK_OF_CHALLENGER = 2627; 
	private const int MARK_OF_DUTY = 2633; 
	private const int MARK_OF_SEEKER = 2673; 
	private const int MARK_OF_TRUST = 2734; 
	private const int MARK_OF_DUELIST = 2762; 
	private const int MARK_OF_SEARCHER = 2809; 
	private const int MARK_OF_HEALER = 2820; 
	private const int MARK_OF_LIFE = 3140; 
	private const int MARK_OF_CHAMPION = 3276; 
	private const int MARK_OF_SAGITTARIUS = 3293; 
	private const int MARK_OF_WITCHCRAFT = 3307; 
	
	
	private const int GLADIATOR = 2;
	private const int WARLORD = 3;
	private const int PALADIN = 5;
	private const int DARK_AVENGER = 6;
	private const int TREASURE_HUNTER = 8;
	private const int HAWKEYE = 9;
	private const int TEMPLE_KNIGHT = 20;
	private const int SWORDSINGER = 21;
	private const int PLAINS_WALKER = 23;
	private const int SILVER_RANGER = 24;
	
	
	private ElfHumanFighterChange2()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30109-02.htm": 
			case "30109-03.htm": 
			case "30109-04.htm": 
			case "30109-05.htm": 
			case "30109-06.htm": 
			case "30109-07.htm": 
			case "30109-08.htm": 
			case "30109-09.htm": 
			case "30109-10.htm": 
			case "30109-11.htm": 
			case "30109-12.htm": 
			case "30109-13.htm": 
			case "30109-14.htm": 
			case "30109-15.htm": 
			case "30109-16.htm": 
			case "30109-17.htm": 
			case "30109-18.htm": 
			case "30109-19.htm": 
			case "30109-20.htm": 
			case "30109-21.htm": 
			case "30109-22.htm": 
			case "30109-23.htm": 
			case "30109-24.htm": 
			case "30109-25.htm": 
			case "30109-26.htm": 
			case "30109-27.htm": 
			case "30109-28.htm": 
			case "30109-29.htm": 
			case "30109-30.htm": 
			case "30109-31.htm": 
			case "30109-32.htm": 
			case "30109-33.htm": 
			case "30109-34.htm": 
			case "30109-35.htm": 
			case "30109-36.htm": 
			{
				htmltext = evt;
				break;
			}
			case "2":
			case "3":
			case "5":
			case "6":
			case "8":
			case "9":
			case "20":
			case "21":
			case "23":
			case "24":
			{
				htmltext = ClassChangeRequested(player, int.Parse(evt));
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private string ClassChangeRequested(Player player, int classId)
	{
		string htmltext = null;
		if (player.isInCategory("THIRD_CLASS_GROUP"))
		{
			htmltext = "30109-39.htm"; 
		}
		else if ((classId == GLADIATOR) && (player.getPlayerClass() == PlayerClass.WARRIOR))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_TRUST, MARK_OF_DUELIST))
				{
					htmltext = "30109-40.htm"; 
				}
				else
				{
					htmltext = "30109-41.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_TRUST, MARK_OF_DUELIST))
			{
				takeItems(player, -1, MARK_OF_CHALLENGER, MARK_OF_TRUST, MARK_OF_DUELIST);
				player.setPlayerClass(GLADIATOR);
				player.setBaseClass(GLADIATOR);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-42.htm"; 
			}
			else
			{
				htmltext = "30109-43.htm"; 
			}
		}
		else if ((classId == WARLORD) && (player.getPlayerClass() == PlayerClass.WARRIOR))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_TRUST, MARK_OF_CHAMPION))
				{
					htmltext = "30109-44.htm"; 
				}
				else
				{
					htmltext = "30109-45.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_TRUST, MARK_OF_CHAMPION))
			{
				takeItems(player, -1, MARK_OF_CHALLENGER, MARK_OF_TRUST, MARK_OF_CHAMPION);
				player.setPlayerClass(WARLORD);
				player.setBaseClass(WARLORD);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-46.htm"; 
			}
			else
			{
				htmltext = "30109-47.htm"; 
			}
		}
		else if ((classId == PALADIN) && (player.getPlayerClass() == PlayerClass.KNIGHT))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_DUTY, MARK_OF_TRUST, MARK_OF_HEALER))
				{
					htmltext = "30109-48.htm"; 
				}
				else
				{
					htmltext = "30109-49.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_DUTY, MARK_OF_TRUST, MARK_OF_HEALER))
			{
				takeItems(player, -1, MARK_OF_DUTY, MARK_OF_TRUST, MARK_OF_HEALER);
				player.setPlayerClass(PALADIN);
				player.setBaseClass(PALADIN);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-50.htm"; 
			}
			else
			{
				htmltext = "30109-51.htm"; 
			}
		}
		else if ((classId == DARK_AVENGER) && (player.getPlayerClass() == PlayerClass.KNIGHT))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_DUTY, MARK_OF_TRUST, MARK_OF_WITCHCRAFT))
				{
					htmltext = "30109-52.htm"; 
				}
				else
				{
					htmltext = "30109-53.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_DUTY, MARK_OF_TRUST, MARK_OF_WITCHCRAFT))
			{
				takeItems(player, -1, MARK_OF_DUTY, MARK_OF_TRUST, MARK_OF_WITCHCRAFT);
				player.setPlayerClass(DARK_AVENGER);
				player.setBaseClass(DARK_AVENGER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-54.htm"; 
			}
			else
			{
				htmltext = "30109-55.htm"; 
			}
		}
		else if ((classId == TREASURE_HUNTER) && (player.getPlayerClass() == PlayerClass.ROGUE))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_TRUST, MARK_OF_SEARCHER))
				{
					htmltext = "30109-56.htm"; 
				}
				else
				{
					htmltext = "30109-57.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_TRUST, MARK_OF_SEARCHER))
			{
				takeItems(player, -1, MARK_OF_SEEKER, MARK_OF_TRUST, MARK_OF_SEARCHER);
				player.setPlayerClass(TREASURE_HUNTER);
				player.setBaseClass(TREASURE_HUNTER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-58.htm"; 
			}
			else
			{
				htmltext = "30109-59.htm"; 
			}
		}
		else if ((classId == HAWKEYE) && (player.getPlayerClass() == PlayerClass.ROGUE))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_TRUST, MARK_OF_SAGITTARIUS))
				{
					htmltext = "30109-60.htm"; 
				}
				else
				{
					htmltext = "30109-61.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_TRUST, MARK_OF_SAGITTARIUS))
			{
				takeItems(player, -1, MARK_OF_SEEKER, MARK_OF_TRUST, MARK_OF_SAGITTARIUS);
				player.setPlayerClass(HAWKEYE);
				player.setBaseClass(HAWKEYE);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-62.htm"; 
			}
			else
			{
				htmltext = "30109-63.htm"; 
			}
		}
		else if ((classId == TEMPLE_KNIGHT) && (player.getPlayerClass() == PlayerClass.ELVEN_KNIGHT))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_DUTY, MARK_OF_LIFE, MARK_OF_HEALER))
				{
					htmltext = "30109-64.htm"; 
				}
				else
				{
					htmltext = "30109-65.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_DUTY, MARK_OF_LIFE, MARK_OF_HEALER))
			{
				takeItems(player, -1, MARK_OF_DUTY, MARK_OF_LIFE, MARK_OF_HEALER);
				player.setPlayerClass(TEMPLE_KNIGHT);
				player.setBaseClass(TEMPLE_KNIGHT);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-66.htm"; 
			}
			else
			{
				htmltext = "30109-67.htm"; 
			}
		}
		else if ((classId == SWORDSINGER) && (player.getPlayerClass() == PlayerClass.ELVEN_KNIGHT))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_LIFE, MARK_OF_DUELIST))
				{
					htmltext = "30109-68.htm"; 
				}
				else
				{
					htmltext = "30109-69.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_LIFE, MARK_OF_DUELIST))
			{
				takeItems(player, -1, MARK_OF_CHALLENGER, MARK_OF_LIFE, MARK_OF_DUELIST);
				player.setPlayerClass(SWORDSINGER);
				player.setBaseClass(SWORDSINGER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-70.htm"; 
			}
			else
			{
				htmltext = "30109-71.htm"; 
			}
		}
		else if ((classId == PLAINS_WALKER) && (player.getPlayerClass() == PlayerClass.ELVEN_SCOUT))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_LIFE, MARK_OF_SEARCHER))
				{
					htmltext = "30109-72.htm"; 
				}
				else
				{
					htmltext = "30109-73.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_LIFE, MARK_OF_SEARCHER))
			{
				takeItems(player, -1, MARK_OF_SEEKER, MARK_OF_LIFE, MARK_OF_SEARCHER);
				player.setPlayerClass(PLAINS_WALKER);
				player.setBaseClass(PLAINS_WALKER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-74.htm"; 
			}
			else
			{
				htmltext = "30109-75.htm"; 
			}
		}
		else if ((classId == SILVER_RANGER) && (player.getPlayerClass() == PlayerClass.ELVEN_SCOUT))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_LIFE, MARK_OF_SAGITTARIUS))
				{
					htmltext = "30109-76.htm"; 
				}
				else
				{
					htmltext = "30109-77.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SEEKER, MARK_OF_LIFE, MARK_OF_SAGITTARIUS))
			{
				takeItems(player, -1, MARK_OF_SEEKER, MARK_OF_LIFE, MARK_OF_SAGITTARIUS);
				player.setPlayerClass(SILVER_RANGER);
				player.setBaseClass(SILVER_RANGER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30109-78.htm"; 
			}
			else
			{
				htmltext = "30109-79.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("FIGHTER_GROUP") && player.isInCategory("FOURTH_CLASS_GROUP") && (player.isInCategory("HUMAN_FALL_CLASS") || player.isInCategory("ELF_FALL_CLASS")))
		{
			htmltext = "30109-01.htm"; 
		}
		else if (player.isInCategory("FIGHTER_GROUP") && (player.isInCategory("HUMAN_FALL_CLASS") || player.isInCategory("ELF_FALL_CLASS")))
		{
			PlayerClass playerClass = player.getPlayerClass();
			switch (playerClass)
			{
				case PlayerClass.WARRIOR:
				case PlayerClass.GLADIATOR:
				case PlayerClass.WARLORD:
				{
					htmltext = "30109-02.htm"; 
					break;
				}
				case PlayerClass.KNIGHT:
				case PlayerClass.PALADIN:
				case PlayerClass.DARK_AVENGER:
				{
					htmltext = "30109-09.htm"; 
					break;
				}
				case PlayerClass.ROGUE:
				case PlayerClass.TREASURE_HUNTER:
				case PlayerClass.HAWKEYE:
				{
					htmltext = "30109-16.htm"; 
					break;
				}
				case PlayerClass.ELVEN_KNIGHT:
				case PlayerClass.TEMPLE_KNIGHT:
				case PlayerClass.SWORDSINGER:
				{
					htmltext = "30109-23.htm"; 
					break;
				}
				case PlayerClass.ELVEN_SCOUT:
				case PlayerClass.PLAINS_WALKER:
				case PlayerClass.SILVER_RANGER:
				{
					htmltext = "30109-30.htm"; 
					break;
				}
				default:
				{
					htmltext = "30109-37.htm"; 
					break;
				}
			}
		}
		else
		{
			htmltext = "30109-38.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
