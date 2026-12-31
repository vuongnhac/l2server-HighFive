#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code RagnaOrcSeer} NPC.<br>
 * It handles the specific actions and logic for this entity within the {@code DenOfEvil} area.
 * @author Zealar, Mobius
 */
internal class RagnaOrcSeer : WorldScript
{
	private const int RAGNA_ORC_SEER = 22697;

	/**
	 * Private constructor for the {@code RagnaOrcSeer} class.<br>
	 * It initializes the spawn ID for this NPC script.
	 */
	private RagnaOrcSeer()
	{
		addSpawnId(RAGNA_ORC_SEER);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It initializes the minions for the spawned entity.<br>
	 * It selects a random group of minions based on the NPC's parameters.
	 * @param npc The {@code Npc} instance that was just created.
	 */
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in Each(npc.getTemplate().getParameters().getMinionList("Privates" + getRandom(1, 2))))
		{
			addMinion(npc.asMonster(), minionHolder.getId());
		}
	}

	/**
	 * This is the entry point for the {@code RagnaOrcSeer} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
