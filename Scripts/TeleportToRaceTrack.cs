#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TeleportToRaceTrack : NpcScript
{
	
	private const int RACE_MANAGER = 30995;
	
	
	private static readonly Location RACE_TRACK_TELEPORT = new Location(12661, 181687, -3540);
	private static readonly Dictionary<int, Location> TELEPORTER_LOCATIONS = new();
	static TeleportToRaceTrack()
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
		TELEPORTER_LOCATIONS.Add(31210, new Location(12882, 181053, -3560)); 
	}
	
	
	private const string MONSTER_RETURN = "MONSTER_RETURN";
	
	
	private TeleportToRaceTrack()
	{
		addStartNpc(RACE_MANAGER);
		int[] teleporterLocations = TELEPORTER_LOCATIONS.Keys.ToArray();
		addStartNpc(teleporterLocations);
		addTalkId(RACE_MANAGER);
		addTalkId(teleporterLocations);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("TELEPORT"))
		{
			int npcId = npc.getId();
			if (npcId == RACE_MANAGER)
			{
				int returnId = player.getVariables().getInt(MONSTER_RETURN, -1);
				if (returnId > 30000)
				{
					player.teleToLocation(TELEPORTER_LOCATIONS[returnId]);
					player.getVariables().remove(MONSTER_RETURN);
				}
				else
				{
					player.teleToLocation(TELEPORTER_LOCATIONS[30059]); 
				}
			}
			else
			{
				player.teleToLocation(RACE_TRACK_TELEPORT);
				player.getVariables().set(MONSTER_RETURN, npcId);
			}
			
			return null;
		}
		
		return null;
	}
	
	
	
}
