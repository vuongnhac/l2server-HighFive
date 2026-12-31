#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Dragon Tracker of the Valley} encounter within the {@code Dragon Valley} area.<br>
 * @author Trevor The Third
 */
internal class DragonTrackerOfTheValley : WorldScript
{
	// NPC
	private const int DRAGON_TRACKER_OF_THE_VALLEY = 22831;

	// Skills
	private const int DECREASE_SPEED = 6757;

	// Misc
	private const int CAST_DECREASE_SPEED_CHANCE_PERCENT = 20;

	/**
	 * Private constructor for the {@code DragonTrackerOfTheValley} class.<br>
	 * This constructor initializes the script by registering the {@code Dragon Tracker of the Valley} NPC trigger.<br>
	 */
	private DragonTrackerOfTheValley()
	{
		addAggroRangeEnterId(DRAGON_TRACKER_OF_THE_VALLEY);
	}

	/**
	 * This method is called when a player enters the aggro range of an {@code Npc}.<br>
	 * It handles script logic for Dragon Tracker Of The Valley.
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
	 * This is the main entry point for the {@code DragonTrackerOfTheValley} class.<br>
	 * It initializes a new instance of the {@code DragonTrackerOfTheValley} script.
	 * @param args Command line arguments passed to the application.
	 */

}
