#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DwarfWarehouseChange1 : NpcScript
{
	
	private static int[] NPCS =
	{
		30498, 
		30503, 
		30594, 
		32092, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE = 8869;
	private const int RING_OF_RAVEN = 1642;
	
	
	private const int SCAVENGER = 54;
	
	
	private DwarfWarehouseChange1()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30498-01.htm": 
			case "30498-02.htm": 
			case "30498-03.htm": 
			case "30498-04.htm": 
			case "30503-01.htm": 
			case "30503-02.htm": 
			case "30503-03.htm": 
			case "30503-04.htm": 
			case "30594-01.htm": 
			case "30594-02.htm": 
			case "30594-03.htm": 
			case "30594-04.htm": 
			case "32092-01.htm": 
			case "32092-02.htm": 
			case "32092-03.htm": 
			case "32092-04.htm": 
			{
				htmltext = evt;
				break;
			}
			case "54":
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
			htmltext = npc.getId() + "-06.htm"; 
		}
		else if (player.isInCategory("THIRD_CLASS_GROUP"))
		{
			htmltext = npc.getId() + "-07.htm"; 
		}
		else if (player.isInCategory("FOURTH_CLASS_GROUP"))
		{
			htmltext = "30498-12.htm"; 
		}
		else if ((classId == SCAVENGER) && (player.getPlayerClass() == PlayerClass.DWARVEN_FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, RING_OF_RAVEN))
				{
					htmltext = npc.getId() + "-08.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-09.htm"; 
				}
			}
			else if (hasQuestItems(player, RING_OF_RAVEN))
			{
				takeItems(player, RING_OF_RAVEN, -1);
				player.setPlayerClass(SCAVENGER);
				player.setBaseClass(SCAVENGER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-10.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-11.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("BOUNTY_HUNTER_GROUP"))
		{
			htmltext = npc.getId() + "-01.htm"; 
		}
		else
		{
			htmltext = npc.getId() + "-05.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
