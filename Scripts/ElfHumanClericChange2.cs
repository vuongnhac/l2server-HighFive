#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ElfHumanClericChange2 : NpcScript
{
	
	private static int[] NPCS =
	{
		30120, 
		30191, 
		30857, 
		30905, 
		31279, 
		31328, 
		31968, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private const int MARK_OF_PILGRIM = 2721; 
	private const int MARK_OF_TRUST = 2734; 
	private const int MARK_OF_HEALER = 2820; 
	private const int MARK_OF_REFORMER = 2821; 
	private const int MARK_OF_LIFE = 3140; 
	
	
	private const int BISHOP = 16;
	private const int PROPHET = 17;
	private const int ELDER = 30;
	
	
	private ElfHumanClericChange2()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30120-02.htm": 
			case "30120-03.htm": 
			case "30120-04.htm": 
			case "30120-05.htm": 
			case "30120-06.htm": 
			case "30120-07.htm": 
			case "30120-08.htm": 
			case "30120-10.htm": 
			case "30120-11.htm": 
			case "30120-12.htm": 
			{
				htmltext = evt;
				break;
			}
			case "16":
			case "17":
			case "30":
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
			htmltext = "30120-15.htm"; 
		}
		else if ((classId == BISHOP) && (player.getPlayerClass() == PlayerClass.CLERIC))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_TRUST, MARK_OF_HEALER))
				{
					htmltext = "30120-16.htm"; 
				}
				else
				{
					htmltext = "30120-17.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_TRUST, MARK_OF_HEALER))
			{
				takeItems(player, -1, MARK_OF_PILGRIM, MARK_OF_TRUST, MARK_OF_HEALER);
				player.setPlayerClass(BISHOP);
				player.setBaseClass(BISHOP);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30120-18.htm"; 
			}
			else
			{
				htmltext = "30120-19.htm"; 
			}
		}
		else if ((classId == PROPHET) && (player.getPlayerClass() == PlayerClass.CLERIC))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_TRUST, MARK_OF_REFORMER))
				{
					htmltext = "30120-20.htm"; 
				}
				else
				{
					htmltext = "30120-21.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_TRUST, MARK_OF_REFORMER))
			{
				takeItems(player, -1, MARK_OF_PILGRIM, MARK_OF_TRUST, MARK_OF_REFORMER);
				player.setPlayerClass(PROPHET);
				player.setBaseClass(PROPHET);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30120-22.htm"; 
			}
			else
			{
				htmltext = "30120-23.htm"; 
			}
		}
		else if ((classId == ELDER) && (player.getPlayerClass() == PlayerClass.ORACLE))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_LIFE, MARK_OF_HEALER))
				{
					htmltext = "30120-24.htm"; 
				}
				else
				{
					htmltext = "30120-25.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_PILGRIM, MARK_OF_LIFE, MARK_OF_HEALER))
			{
				takeItems(player, -1, MARK_OF_PILGRIM, MARK_OF_LIFE, MARK_OF_HEALER);
				player.setPlayerClass(ELDER);
				player.setBaseClass(ELDER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30120-26.htm"; 
			}
			else
			{
				htmltext = "30120-27.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("CLERIC_GROUP") && player.isInCategory("FOURTH_CLASS_GROUP") && (player.isInCategory("HUMAN_CALL_CLASS") || player.isInCategory("ELF_CALL_CLASS")))
		{
			htmltext = "30120-01.htm"; 
		}
		else if (player.isInCategory("CLERIC_GROUP") && (player.isInCategory("HUMAN_CALL_CLASS") || player.isInCategory("ELF_CALL_CLASS")))
		{
			PlayerClass playerClass = player.getPlayerClass();
			switch (playerClass)
			{
				case PlayerClass.CLERIC:
				case PlayerClass.BISHOP:
				case PlayerClass.PROPHET:
				{
					htmltext = "30120-02.htm"; 
					break;
				}
				case PlayerClass.ORACLE:
				case PlayerClass.ELDER:
				{
					htmltext = "30120-09.htm"; 
					break;
				}
				default:
				{
					htmltext = "30120-13.htm"; 
					break;
				}
			}
		}
		else
		{
			htmltext = "30120-14.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
