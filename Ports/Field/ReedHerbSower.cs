#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code Reed Herb Sower} within the {@code Field of Silence} and {@code Field of Whispers} areas.<br>
 * The sower is an unseen npc that stands in the swamp and, when it is born and every four minutes after, leaves an Ancient Herb on the ground at its feet.<br>
 * A sower that stands above the water level never sows.
 * @author Altur
 */
internal class ReedHerbSower : WorldScript
{
	// NPCs
	private const int REED_HERB_SOWER = 18936;

	// Items
	private const int ANCIENT_HERB_SLAYER = 14824;
	private const int ANCIENT_HERB_IMMORTAL = 14825;
	private const int ANCIENT_HERB_TERMINATOR = 14826;
	private const int ANCIENT_HERB_GUIDE = 14827;

	// Misc
	private const int SWAMP_MIN_Z = -3800;
	private const int SWAMP_MAX_Z = -3750;
	private const int SOWING_PERIOD = 240000; // 4 minutes.
	private const int ROLL = 100;
	private const int SLAYER_ROLL = 10;
	private const int TERMINATOR_ROLL = 25;
	private const int IMMORTAL_ROLL = 5;
	private const int GUIDE_ROLL = 50;

	/**
	 * Private constructor for the {@code ReedHerbSower} class.<br>
	 * This constructor initializes the script by registering the {@code Reed Herb Sower} NPC trigger.<br>
	 */
	private ReedHerbSower()
	{
		addSpawnId(REED_HERB_SOWER);
	}

	/**
	 * Sows again every four minutes.
	 * @param event the timer name
	 * @param npc the sower
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("SOW") && (npc != null))
		{
			sow(npc);
		}
	}

	/**
	 * Sows once at birth and starts the four minute cycle.
	 * @param npc The {@code Npc} that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		sow(npc);
		startScriptTimer("SOW", SOWING_PERIOD, npc, true);
	}

	/**
	 * Rolls the four herbs the way the retail sower does: each roll only runs when the one before it failed, and a roll passes when its value is at most its rate.
	 * @param npc the sower
	 */
	private void sow(Npc npc)
	{
		int z = npc.getZ();
		if ((z < SWAMP_MIN_Z) || (z > SWAMP_MAX_Z))
		{
			return;
		}

		if (Rnd.get(ROLL) <= SLAYER_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_SLAYER);
		}
		else if (Rnd.get(ROLL) <= TERMINATOR_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_TERMINATOR);
		}
		else if (Rnd.get(ROLL) <= IMMORTAL_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_IMMORTAL);
		}
		else if (Rnd.get(ROLL) <= GUIDE_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_GUIDE);
		}
	}

	/**
	 * Leaves a herb on the ground at the feet of the sower, free for anyone: nobody killed anything, so there is no owner to protect it for.
	 * @param npc the sower
	 * @param itemId the herb
	 */
	private void leaveHerb(Npc npc, int itemId)
	{
		npc.dropItem(npc, itemId, 1);
	}

	/**
	 * Main entry point for the ReedHerbSower script.
	 * @param args Command line arguments (unused).
	 */

}
