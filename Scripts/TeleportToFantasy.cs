#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TeleportToFantasy : NpcScript
{
	
	private const int PADDIES = 32378;
	
	
	private static readonly Location[] ISLE_LOCATIONS =
	{
		new Location(-58752, -56898, -2032),
		new Location(-59716, -57868, -2032),
		new Location(-60691, -56893, -2032),
		new Location(-59720, -55921, -2032)
	};
	private static readonly Dictionary<int, Location> TELEPORTER_LOCATIONS = new();
	static TeleportToFantasy()
 {
		TELEPORTER_LOCATIONS.Add(30320, new Location(-80826, 149775, -3043)); 
		TELEPORTER_LOCATIONS.Add(30256, new Location(-12672, 122776, -3116)); 
		TELEPORTER_LOCATIONS.Add(30059, new Location(15670, 142983, -2705)); 
		TELEPORTER_LOCATIONS.Add(30080, new Location(83400, 147943, -3404)); 
		TELEPORTER_LOCATIONS.Add(30899, new Location(111409, 219364, -3545)); 
		TELEPORTER_LOCATIONS.Add(30177, new Location(82956, 53162, -1495)); 
		TELEPORTER_LOCATIONS.Add(30848, new Location(146331, 25762, -2018)); 
		TELEPORTER_LOCATIONS.Add(30233, new Location(116819, 76994, -2714)); 
		TELEPORTER_LOCATIONS.Add(31320, new Location(43835, -47749, -792)); 
		TELEPORTER_LOCATIONS.Add(31275, new Location(147930, -55281, -2728)); 
		TELEPORTER_LOCATIONS.Add(31964, new Location(87386, -143246, -1293)); 
	}
	
	
	private const string FANTASY_RETURN = "FANTASY_RETURN";
	
	
	private TeleportToFantasy()
	{
		addStartNpc(PADDIES);
		addStartNpc(TELEPORTER_LOCATIONS.Keys.ToArray());
		addTalkId(PADDIES);
		addTalkId(TELEPORTER_LOCATIONS.Keys.ToArray());
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("TELEPORT"))
		{
			int npcId = npc.getId();
			if (npcId == PADDIES)
			{
				int returnId = player.getVariables().getInt(FANTASY_RETURN, -1);
				if (returnId > 30000)
				{
					player.teleToLocation(TELEPORTER_LOCATIONS[returnId]);
					player.getVariables().remove(FANTASY_RETURN);
				}
				else
				{
					npc.broadcastSay(ChatType.GENERAL, "If your means of arrival was a bit unconventional, then I'll be sending you back to Rune Township, which is the nearest town.");
					player.teleToLocation(TELEPORTER_LOCATIONS[31320]); 
				}
			}
			else
			{
				player.teleToLocation(getRandomEntry(ISLE_LOCATIONS));
				player.getVariables().set(FANTASY_RETURN, npcId);
			}
		}
		
		return null;
	}
	
	
	
}
