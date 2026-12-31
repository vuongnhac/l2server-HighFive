#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles {@code Npc} entities that cannot be killed by players.<br>
 * It ensures these NPCs remain active and persistent within the game world.
 * @author UnAfraid
 */
internal class NonLethalableNpcs : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		35062, // Headquarters
		// Conquerable Hall bosses.
		35410, // Gustav
		35375, // Nurka
		35629, // Lidia
		35630, // Alfred
		35631, // Giselle
	};

	/**
	 * Initializes a new instance of the {@code NonLethalableNpcs} class.<br>
	 * This constructor registers specific NPC IDs that cannot be killed.
	 */
	public NonLethalableNpcs()
	{
		addSpawnId(NPCS);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It prevents the NPC from being killed by players.<br>
	 * The {@code lethalable} property of the {@code npc} is set to {@code false}.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setLethalable(false);
	}

	/**
	 * This is the entry point for the {@code NonLethalableNpcs} class.<br>
	 * It initializes a new instance of the script to start the program.
	 * @param args Command line arguments passed to the application.
	 */

}
