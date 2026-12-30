#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DelusionTeleport : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		32484, 
		32658, 
		32659, 
		32660, 
		32661, 
		32662, 
		32663, 
	};
	
	
	private static readonly Location[] HALL_LOCATIONS =
	{
		new Location(-114597, -152501, -6750),
		new Location(-114589, -154162, -6750)
	};
	
	
	private const string DELUSION_RETURN = "DELUSION_RETURN";
	
	private static readonly Dictionary<int, Location> RETURN_LOCATIONS = new();
	static DelusionTeleport()
 {
		RETURN_LOCATIONS.Add(0, new Location(43835, -47749, -792)); 
		RETURN_LOCATIONS.Add(7, new Location(-14023, 123677, -3112)); 
		RETURN_LOCATIONS.Add(8, new Location(18101, 145936, -3088)); 
		RETURN_LOCATIONS.Add(10, new Location(80905, 56361, -1552)); 
		RETURN_LOCATIONS.Add(14, new Location(42772, -48062, -792)); 
		RETURN_LOCATIONS.Add(15, new Location(108469, 221690, -3592)); 
		RETURN_LOCATIONS.Add(17, new Location(85991, -142234, -1336)); 
	}
	
	
	private DelusionTeleport()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (npc.getId() == NPCS[0]) 
		{
			int townId = ZoneMap.TownAt(npc.getLocation());
            player.getVariables().set(DELUSION_RETURN, townId);
			player.teleToLocation(getRandomEntry(HALL_LOCATIONS), false);
		}
		else
		{
			int townId = player.getVariables().getInt(DELUSION_RETURN, 0);
			player.teleToLocation(RETURN_LOCATIONS.GetValueOrDefault(townId,RETURN_LOCATIONS[0]), true);
			player.getVariables().remove(DELUSION_RETURN);
		}
		
		return base.onTalk(npc, player);
	}
	
	
	
}
