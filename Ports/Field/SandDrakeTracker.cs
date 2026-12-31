#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Sand Drake Tracker} encounter within the {@code DragonValley} area.<br>
 * @author Trevor The Third
 */
internal class SandDrakeTracker : WorldScript
{
	// NPC
	private const int SAND_DRAKE_TRACKER = 22833;

	// Skills
	private const int DECREASE_SPEED = 6757;

	// Misc
	private const int CAST_DECREASE_SPEED_CHANCE_PERCENT = 20;

	/**
	 * Private constructor for the {@code SandDrakeTracker} class.<br>
	 * This constructor initializes the script by registering the {@code Sand Drake Tracker} NPC trigger.<br>
	 */
	private SandDrakeTracker()
	{
		addAggroRangeEnterId(SAND_DRAKE_TRACKER);
	}

	/**
	 * This method is called when a player enters the aggro range of an {@code Npc}.<br>
	 * It handles script logic for Sand Drake Tracker.
	 * @param npc The {@code Npc} that has been entered by the player.
	 * @param player The {@code Player} who triggered the aggro.
	 * @param isSummon A boolean indicating if the action was a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (getRandom(100) <= CAST_DECREASE_SPEED_CHANCE_PERCENT)
		{
			npc.doCast(SkillData.getInstance().getSkill(DECREASE_SPEED, 1));
		}
	}

	/**
	 * This is the main entry point for the {@code SandDrakeTracker} class.<br>
	 * It initializes a new instance of the {@code SandDrakeTracker} script.
	 * @param args Command line arguments passed to the application.
	 */

}
