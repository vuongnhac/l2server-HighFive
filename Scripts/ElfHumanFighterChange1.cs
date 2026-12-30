#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ElfHumanFighterChange1 : NpcScript
{
	
	private static int[] NPCS =
	{
		30066, 
		30288, 
		30373, 
		32094, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE = 8869;
	private const int MEDALLION_OF_WARRIOR = 1145;
	private const int SWORD_OF_RITUAL = 1161;
	private const int BEZIQUES_RECOMMENDATION = 1190;
	private const int ELVEN_KNIGHT_BROOCH = 1204;
	private const int REISAS_RECOMMENDATION = 1217;
	
	
	private const int WARRIOR = 1;
	private const int KNIGHT = 4;
	private const int ROGUE = 7;
	private const int ELVEN_KNIGHT = 19;
	private const int ELVEN_SCOUT = 22;
	
	
	private ElfHumanFighterChange1()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30066-01.htm": 
			case "30066-02.htm": 
			case "30066-03.htm": 
			case "30066-04.htm": 
			case "30066-05.htm": 
			case "30066-06.htm": 
			case "30066-07.htm": 
			case "30066-08.htm": 
			case "30066-09.htm": 
			case "30066-10.htm": 
			case "30066-11.htm": 
			case "30066-12.htm": 
			case "30066-13.htm": 
			case "30066-14.htm": 
			case "30066-15.htm": 
			case "30066-16.htm": 
			case "30066-17.htm": 
			case "30288-01.htm": 
			case "30288-02.htm": 
			case "30288-03.htm": 
			case "30288-04.htm": 
			case "30288-05.htm": 
			case "30288-06.htm": 
			case "30288-07.htm": 
			case "30288-08.htm": 
			case "30288-09.htm": 
			case "30288-10.htm": 
			case "30288-11.htm": 
			case "30288-12.htm": 
			case "30288-13.htm": 
			case "30288-14.htm": 
			case "30288-15.htm": 
			case "30288-16.htm": 
			case "30288-17.htm": 
			case "30373-01.htm": 
			case "30373-02.htm": 
			case "30373-03.htm": 
			case "30373-04.htm": 
			case "30373-05.htm": 
			case "30373-06.htm": 
			case "30373-07.htm": 
			case "30373-08.htm": 
			case "30373-09.htm": 
			case "30373-10.htm": 
			case "30373-11.htm": 
			case "30373-12.htm": 
			case "30373-13.htm": 
			case "30373-14.htm": 
			case "30373-15.htm": 
			case "30373-16.htm": 
			case "30373-17.htm": 
			case "32094-01.htm": 
			case "32094-02.htm": 
			case "32094-03.htm": 
			case "32094-04.htm": 
			case "32094-05.htm": 
			case "32094-06.htm": 
			case "32094-07.htm": 
			case "32094-08.htm": 
			case "32094-09.htm": 
			case "32094-10.htm": 
			case "32094-11.htm": 
			case "32094-12.htm": 
			case "32094-13.htm": 
			case "32094-14.htm": 
			case "32094-15.htm": 
			case "32094-16.htm": 
			case "32094-17.htm": 
			{
				htmltext = evt;
				break;
			}
			case "1":
			case "4":
			case "7":
			case "19":
			case "22":
			{
				htmltext = ClassChangeRequested(player, npc, int.Parse(evt));
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private string ClassChangeRequested(Player player, Npc npc, int classId)
	{
		string htmltext = null;
		if (player.isInCategory("SECOND_CLASS_GROUP"))
		{
			htmltext = npc.getId() + "-19.htm"; 
		}
		else if (player.isInCategory("THIRD_CLASS_GROUP"))
		{
			htmltext = npc.getId() + "-20.htm"; 
		}
		else if (player.isInCategory("FOURTH_CLASS_GROUP"))
		{
			htmltext = "30066-41.htm"; 
		}
		else if ((classId == WARRIOR) && (player.getPlayerClass() == PlayerClass.FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, MEDALLION_OF_WARRIOR))
				{
					htmltext = npc.getId() + "-21.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-22.htm"; 
				}
			}
			else if (hasQuestItems(player, MEDALLION_OF_WARRIOR))
			{
				takeItems(player, MEDALLION_OF_WARRIOR, -1);
				player.setPlayerClass(WARRIOR);
				player.setBaseClass(WARRIOR);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-23.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-24.htm"; 
			}
		}
		else if ((classId == KNIGHT) && (player.getPlayerClass() == PlayerClass.FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, SWORD_OF_RITUAL))
				{
					htmltext = npc.getId() + "-25.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-26.htm"; 
				}
			}
			else if (hasQuestItems(player, SWORD_OF_RITUAL))
			{
				takeItems(player, SWORD_OF_RITUAL, -1);
				player.setPlayerClass(KNIGHT);
				player.setBaseClass(KNIGHT);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-27.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-28.htm"; 
			}
		}
		else if ((classId == ROGUE) && (player.getPlayerClass() == PlayerClass.FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, BEZIQUES_RECOMMENDATION))
				{
					htmltext = npc.getId() + "-29.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-30.htm"; 
				}
			}
			else if (hasQuestItems(player, BEZIQUES_RECOMMENDATION))
			{
				takeItems(player, BEZIQUES_RECOMMENDATION, -1);
				player.setPlayerClass(ROGUE);
				player.setBaseClass(ROGUE);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-31.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-32.htm"; 
			}
		}
		else if ((classId == ELVEN_KNIGHT) && (player.getPlayerClass() == PlayerClass.ELVEN_FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, ELVEN_KNIGHT_BROOCH))
				{
					htmltext = npc.getId() + "-33.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-34.htm"; 
				}
			}
			else if (hasQuestItems(player, ELVEN_KNIGHT_BROOCH))
			{
				takeItems(player, ELVEN_KNIGHT_BROOCH, -1);
				player.setPlayerClass(ELVEN_KNIGHT);
				player.setBaseClass(ELVEN_KNIGHT);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-35.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-36.htm"; 
			}
		}
		else if ((classId == ELVEN_SCOUT) && (player.getPlayerClass() == PlayerClass.ELVEN_FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, REISAS_RECOMMENDATION))
				{
					htmltext = npc.getId() + "-37.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-38.htm"; 
				}
			}
			else if (hasQuestItems(player, REISAS_RECOMMENDATION))
			{
				takeItems(player, REISAS_RECOMMENDATION, -1);
				player.setPlayerClass(ELVEN_SCOUT);
				player.setBaseClass(ELVEN_SCOUT);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-39.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-40.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		Race playerRace = player.getRace();
		if (player.isInCategory("FIGHTER_GROUP") && ((playerRace == Race.HUMAN) || (playerRace == Race.ELF)))
		{
			int npcId = npc.getId();
			if (playerRace == Race.HUMAN)
			{
				htmltext = npcId + "-01.htm"; 
			}
			else
			{
				htmltext = npcId + "-11.htm"; 
			}
		}
		else
		{
			htmltext = npc.getId() + "-18.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
