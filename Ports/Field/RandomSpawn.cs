#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Manages the spawning of {@code Npc} entities that have multiple possible locations.<br>
 * It selects a random point from a predefined list to determine where an NPC appears.
 * @author GKR
 */
internal class RandomSpawn : WorldScript
{
	private static readonly Map<int, Location[]> SPAWN_POINTS = new();
	static RandomSpawn()
	{
		// Keltas
		SPAWN_POINTS.put(22341, new Location[] {
			new Location(-27136, 250938, -3523),
			new Location(-29658, 252897, -3523),
			new Location(-27237, 251943, -3527),
			new Location(-28868, 250113, -3479)
		});
		// Keymaster
		SPAWN_POINTS.put(22361, new Location[] {
			new Location(14091, 250533, -1940, 0),
			new Location(15762, 252440, -2015, 0),
			new Location(19836, 256212, -2090, 0),
			new Location(21940, 254107, -2010, 0),
			new Location(17299, 252943, -2015, 0),
		});
		// Typhoon
		SPAWN_POINTS.put(25539, new Location[] {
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
		// Mutated Elpy
		SPAWN_POINTS.put(25604, new Location[] {
			new Location(-46080, 246368, -14183),
			new Location(-44816, 246368, -14183),
			new Location(-44224, 247440, -14184),
			new Location(-44896, 248464, -14183),
			new Location(-46064, 248544, -14183),
			new Location(-46720, 247424, -14183)
		});
	}

	/**
	 * Initializes the {@code RandomSpawn} script.<br>
	 * This method registers all available spawn IDs from the {@code SPAWN_POINTS} map.
	 */
	public RandomSpawn()
	{
		addSpawnId(SPAWN_POINTS.keySet());
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "TELEPORT":
			{
				npc.teleToLocation(npc.getSpawn(), false);
				break;
			}
		}
	}

	/**
	 * This method handles the initial spawning logic for an {@code Npc}.<br>
	 * It selects a random location from the predefined spawn points.<br>
	 * If the NPC is too far away, it moves the NPC to the new location.<br>
	 * A teleport task is scheduled to ensure the NPC appears correctly.
	 * @param npc The {@code Npc} instance that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		Location[] spawnlist = SPAWN_POINTS.get(npc.getId());
		Location loc = getRandomEntry(spawnlist);
		if (!npc.isInsideRadius2D(loc, 200))
		{
			npc.getSpawn().setLocation(loc);
			startScriptTimer("TELEPORT", 100, npc);
		}
	}

	/**
	 * This is the entry point for the {@code RandomSpawn} class.<br>
	 * It initializes a new instance of the script.
	 * @param args The command line arguments.
	 */

}
