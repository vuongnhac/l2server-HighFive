#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Dust Dragon Tracker} encounter within the {@code DragonValley} area.<br>
 * @author Trevor The Third
 */
internal class DustDragonTracker : WorldScript
{
	// NPC
	private const int DUST_DRAGON_TRACKER = 22834;

	// Skills
	private const int DECREASE_SPEED = 6757;

	// Misc
	private const int CAST_DECREASE_SPEED_CHANCE_PERCENT = 20;

	/**
	 * Private constructor for the {@code DustDragonTracker} class.<br>
	 * This constructor initializes the script by registering the {@code Dust Dragon Tracker} NPC trigger.<br>
	 */
	private DustDragonTracker()
	{
		addAggroRangeEnterId(DUST_DRAGON_TRACKER);
	}

	/**
	 * This method is called when a player enters the aggro range of an {@code Npc}.<br>
	 * It handles script logic for Dust Dragon Tracker.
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
	 * This is the main entry point for the {@code DustDragonTracker} class.<br>
	 * It initializes a new instance of the {@code DustDragonTracker} script.
	 * @param args Command line arguments passed to the application.
	 */

}
