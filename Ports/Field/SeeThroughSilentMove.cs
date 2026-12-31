#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class implements an AI script for NPCs that can see through silent moves.<br>
 * It allows entities to detect and react to players moving while using the {@code SilentMove} skill.
 * @author Gigiikun
 */
internal class SeeThroughSilentMove : WorldScript
{
	// @formatter:off
	private static readonly int[] MONSTERS = new int[] {
		18001, 18002, 22199, 22215, 22216, 22217, 22327, 22746, 22747, 22748,
		22749, 22750, 22751, 22752, 22753, 22754, 22755, 22756, 22757, 22758,
		22759, 22760, 22761, 22762, 22763, 22764, 22765, 22794, 22795, 22796,
		22797, 22798, 22799, 22800, 22843, 22857, 25725, 25726, 25727, 29009,
		29010, 29011, 29012, 29013
	};
	// @formatter:on

	/**
	 * Initializes the script with specific monster IDs.<br>
	 * This method registers the {@code MONSTERS} array to the spawn system.
	 */
	private SeeThroughSilentMove()
	{
		addSpawnId(MONSTERS);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It checks if the {@code Npc} can be attacked.<br>
	 * If it is attackable, it enables the see through silent move property.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		if (npc.isAttackable())
		{
			npc.asAttackable().setSeeThroughSilentMove(true);
		}
	}

	/**
	 * This is the entry point for the {@code SeeThroughSilentMove} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
