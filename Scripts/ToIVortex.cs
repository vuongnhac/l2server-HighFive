#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ToIVortex : NpcScript
{
	
	private const int KEPLON = 30949;
	private const int EUCLIE = 30950;
	private const int PITHGON = 30951;
	private const int DIMENSION_VORTEX_1 = 30952;
	private const int DIMENSION_VORTEX_2 = 30953;
	private const int DIMENSION_VORTEX_3 = 30954;
	
	
	private const int GREEN_DIMENSION_STONE = 4401;
	private const int BLUE_DIMENSION_STONE = 4402;
	private const int RED_DIMENSION_STONE = 4403;
	private static readonly Dictionary<string, int> TOI_FLOOR_ITEMS = new();
	
	
	private static readonly Dictionary<string, Location> TOI_FLOORS = new();
	
	
	private static readonly Dictionary<string, int> DIMENSION_TRADE = new();
	static ToIVortex()
 {
		TOI_FLOORS.Add("1", new Location(114356, 13423, -5096));
		TOI_FLOORS.Add("2", new Location(114666, 13380, -3608));
		TOI_FLOORS.Add("3", new Location(111982, 16028, -2120));
		TOI_FLOORS.Add("4", new Location(114636, 13413, -640));
		TOI_FLOORS.Add("5", new Location(114152, 19902, 928));
		TOI_FLOORS.Add("6", new Location(117131, 16044, 1944));
		TOI_FLOORS.Add("7", new Location(113026, 17687, 2952));
		TOI_FLOORS.Add("8", new Location(115571, 13723, 3960));
		TOI_FLOORS.Add("9", new Location(114649, 14144, 4976));
		TOI_FLOORS.Add("10", new Location(118507, 16605, 5984));
		
		TOI_FLOOR_ITEMS.Add("1", GREEN_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("2", GREEN_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("3", GREEN_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("4", BLUE_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("5", BLUE_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("6", BLUE_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("7", RED_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("8", RED_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("9", RED_DIMENSION_STONE);
		TOI_FLOOR_ITEMS.Add("10", RED_DIMENSION_STONE);
		
		DIMENSION_TRADE.Add("GREEN", GREEN_DIMENSION_STONE);
		DIMENSION_TRADE.Add("BLUE", BLUE_DIMENSION_STONE);
		DIMENSION_TRADE.Add("RED", RED_DIMENSION_STONE);
	}
	
	
	private ToIVortex()
	{
		addStartNpc(KEPLON, EUCLIE, PITHGON, DIMENSION_VORTEX_1, DIMENSION_VORTEX_2, DIMENSION_VORTEX_3);
		addTalkId(KEPLON, EUCLIE, PITHGON, DIMENSION_VORTEX_1, DIMENSION_VORTEX_2, DIMENSION_VORTEX_3);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		int npcId = npc.getId();
		
		switch (evt)
		{
			case "1":
			case "2":
			case "3":
			case "4":
			case "5":
			case "6":
			case "7":
			case "8":
			case "9":
			case "10":
			{
				Location loc = TOI_FLOORS[evt];
				int itemId = TOI_FLOOR_ITEMS[evt];
				if (hasQuestItems(player, itemId))
				{
					takeItems(player, itemId, 1);
					player.teleToLocation(loc, true);
				}
				else
				{
					return "no-stones.htm";
				}
				break;
			}
			case "GREEN":
			case "BLUE":
			case "RED":
			{
				if (player.getAdena() >= 10000)
				{
					takeItems(player, Inventory.ADENA_ID, 10000);
					giveItems(player, DIMENSION_TRADE[evt], 1);
				}
				else
				{
					return npcId + "no-adena.htm";
				}
				break;
			}
		}
		
		return null;
	}
	
	
	
}
