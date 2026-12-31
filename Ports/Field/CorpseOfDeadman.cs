#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Corpse of Deadman (18119) AI.<br>
 * Mirrors the retail {@code wasted_corpse} AI, which commits suicide on creation.<br>
 * The NPC dies the instant it spawns, leaving a decorative corpse on the ground instead of a live, wandering monster.
 * @author Skache
 */
internal class CorpseOfDeadman : WorldScript
{
	private const int CORPSE_OF_DEADMAN = 18119;

	/**
	 * Initializes a new instance of the {@code CorpseOfDeadman} class.<br>
	 * This constructor registers the Corpse of Deadman NPC so its spawns are handled.
	 */
	public CorpseOfDeadman()
	{
		addSpawnId(CORPSE_OF_DEADMAN);
	}

	/**
	 * This method is called when the {@code Npc} spawns.<br>
	 * It immediately kills the NPC so it stays a decorative corpse on the ground,<br>
	 * mirroring the retail {@code wasted_corpse} suicide-on-creation behavior.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.disableCoreAI(true);
		npc.doDie(null);
	}

	/**
	 * This is the entry point for the {@code CorpseOfDeadman} class.<br>
	 * It initializes a new instance of the script to start the program.
	 * @param args Command line arguments passed to the application.
	 */

}
