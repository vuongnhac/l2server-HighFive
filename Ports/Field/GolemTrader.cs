#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence for the {@code GolemTrader} NPC.<br>
 * It handles the specific behaviors and logic required for a trader type servitor.
 * @author Zoey76
 */
internal class GolemTrader : WorldScript
{
	// NPC
	private const int GOLEM_TRADER = 13128;

	/**
	 * Private constructor for the {@code GolemTrader} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private GolemTrader()
	{
		addSpawnId(GOLEM_TRADER);
	}

	/**
	 * This method is called when a new {@code Npc} enters the world.<br>
	 * It sets a timer to remove the NPC after 180000 milliseconds.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.scheduleDespawn(180000);
	}

	/**
	 * This is the entry point for the {@code GolemTrader} class.<br>
	 * It initializes a new instance of the {@code GolemTrader}.
	 * @param args Command line arguments passed to the program.
	 */

}
