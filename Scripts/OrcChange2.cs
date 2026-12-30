#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class OrcChange2 : NpcScript
{
	
	private static int[] NPCS =
	{
		30513, 
		30681, 
		30704, 
		30865, 
		30913, 
		31288, 
		31326, 
		31336, 
		31977, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private const int MARK_OF_CHALLENGER = 2627; 
	private const int MARK_OF_PILGRIM = 2721; 
	private const int MARK_OF_DUELIST = 2762; 
	private const int MARK_OF_WARSPIRIT = 2879; 
	private const int MARK_OF_GLORY = 3203; 
	private const int MARK_OF_CHAMPION = 3276; 
	private const int MARK_OF_LORD = 3390; 
	
	
	private const int DESTROYER = 46;
	private const int TYRANT = 48;
	private const int OVERLORD = 51;
	private const int WARCRYER = 52;
	
	
	private OrcChange2()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30513-03.htm": 
			case "30513-04.htm": 
			case "30513-05.htm": 
			case "30513-07.htm": 
			case "30513-08.htm": 
			case "30513-09.htm": 
			case "30513-10.htm": 
			case "30513-11.htm": 
			case "30513-12.htm": 
			case "30513-13.htm": 
			case "30513-14.htm": 
			case "30513-15.htm": 
			case "30513-16.htm": 
			{
				htmltext = evt;
				break;
			}
			case "46":
			case "48":
			case "51":
			case "52":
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
			htmltext = "30513-19.htm"; 
		}
		else if ((classId == DESTROYER) && (player.getPlayerClass() == PlayerClass.ORC_RAIDER))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_GLORY, MARK_OF_CHAMPION))
				{
					htmltext = "30513-20.htm"; 
				}
				else
				{
					htmltext = "30513-21.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_GLORY, MARK_OF_CHAMPION))
			{
				takeItems(player, -1, MARK_OF_CHALLENGER, MARK_OF_GLORY, MARK_OF_CHAMPION);
				player.setPlayerClass(DESTROYER);
				player.setBaseClass(DESTROYER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30513-22.htm"; 
			}
			else
			{
				htmltext = "30513-23.htm"; 
			}
		}
		else if ((classId == TYRANT) && (player.getPlayerClass() == PlayerClass.ORC_MONK))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_GLORY, MARK_OF_DUELIST))
				{
					htmltext = "30513-24.htm"; 
				}
				else
				{
					htmltext = "30513-25.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_CHALLENGER, MARK_OF_GLORY, MARK_OF_DUELIST))
			{
				takeItems(player, -1, MARK_OF_CHALLENGER, MARK_OF_GLORY, MARK_OF_DUELIST);
				player.setPlayerClass(TYRANT);
				player.setBaseClass(TYRANT);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30513-26.htm"; 
			}
			else
			{
				htmltext = "30513-27.htm"; 
			}
		}
		else if ((classId == OVERLORD) && (player.getPlayerClass() == PlayerClass.ORC_SHAMAN))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_GLORY, MARK_OF_LORD))
				{
					htmltext = "30513-28.htm"; 
				}
				else
				{
					htmltext = "30513-29.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_GLORY, MARK_OF_LORD))
			{
				takeItems(player, -1, MARK_OF_PILGRIM, MARK_OF_GLORY, MARK_OF_LORD);
				player.setPlayerClass(OVERLORD);
				player.setBaseClass(OVERLORD);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30513-30.htm"; 
			}
			else
			{
				htmltext = "30513-31.htm"; 
			}
		}
		else if ((classId == WARCRYER) && (player.getPlayerClass() == PlayerClass.ORC_SHAMAN))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_GLORY, MARK_OF_WARSPIRIT))
				{
					htmltext = "30513-32.htm"; 
				}
				else
				{
					htmltext = "30513-33.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_GLORY, MARK_OF_WARSPIRIT))
			{
				takeItems(player, -1, MARK_OF_PILGRIM, MARK_OF_GLORY, MARK_OF_WARSPIRIT);
				player.setPlayerClass(WARCRYER);
				player.setBaseClass(WARCRYER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30513-34.htm"; 
			}
			else
			{
				htmltext = "30513-35.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("FOURTH_CLASS_GROUP") && (player.isInCategory("ORC_MALL_CLASS") || player.isInCategory("ORC_FALL_CLASS")))
		{
			htmltext = "30513-01.htm"; 
		}
		else if (player.isInCategory("ORC_MALL_CLASS") || player.isInCategory("ORC_FALL_CLASS"))
		{
			PlayerClass playerClass = player.getPlayerClass();
			switch (playerClass)
			{
				case PlayerClass.ORC_RAIDER:
				case PlayerClass.DESTROYER:
				{
					htmltext = "30513-02.htm"; 
					break;
				}
				case PlayerClass.ORC_MONK:
				case PlayerClass.TYRANT:
				{
					htmltext = "30513-06.htm"; 
					break;
				}
				case PlayerClass.ORC_SHAMAN:
				case PlayerClass.OVERLORD:
				case PlayerClass.WARCRYER:
				{
					htmltext = "30513-10.htm"; 
					break;
				}
				default:
				{
					htmltext = "30513-17.htm"; 
					break;
				}
			}
		}
		else
		{
			htmltext = "30513-18.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
