#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class RandomSpawn : NpcScript
{
	private static readonly Dictionary<int, Location[]> SPAWN_POINTS = new();
	static RandomSpawn()
 {
		
		SPAWN_POINTS.Add(22341, new Location[]
		{
			new Location(-27136, 250938, -3523),
			new Location(-29658, 252897, -3523),
			new Location(-27237, 251943, -3527),
			new Location(-28868, 250113, -3479)
		});
		
		SPAWN_POINTS.Add(22361, new Location[]
		{
			new Location(14091, 250533, -1940, 0),
			new Location(15762, 252440, -2015, 0),
			new Location(19836, 256212, -2090, 0),
			new Location(21940, 254107, -2010, 0),
			new Location(17299, 252943, -2015, 0),
		});
		
		SPAWN_POINTS.Add(25539, new Location[]
		{
			new Location(-20641, 255370, -3235),
			new Location(-16157, 250993, -3058),
			new Location(-18269, 250721, -3151),
			new Location(-16532, 254864, -3223),
			new Location(-19055, 253489, -3440),
			new Location(-9684, 254256, -3148),
			new Location(-6209, 251924, -3189),
			new Location(-10547, 251359, -2929),
			new Location(-7254, 254997, -3261),
			new Location(-4883, 253171, -3322)
		});
		
		SPAWN_POINTS.Add(25604, new Location[]
		{
			new Location(-46080, 246368, -14183),
			new Location(-44816, 246368, -14183),
			new Location(-44224, 247440, -14184),
			new Location(-44896, 248464, -14183),
			new Location(-46064, 248544, -14183),
			new Location(-46720, 247424, -14183)
		});
	}
	
	
	public RandomSpawn()
	{
		addSpawnId(SPAWN_POINTS.Keys.ToArray());
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "TELEPORT":
			{
				npc.teleToLocation(npc.getSpawn(), false);
				break;
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		Location[] spawnlist = SPAWN_POINTS[npc.getId()];
		Location loc = getRandomEntry(spawnlist);
		if (!npc.isInsideRadius2D(loc, 200))
		{
			npc.getSpawn().setLocation(loc);
			startScriptTimer("TELEPORT", 100, npc);
		}
	}
	
	
	
}
