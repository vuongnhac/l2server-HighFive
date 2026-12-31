#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the door-state announcement for the Pagan Temple altar on the 3rd floor ({@code 32051}).<br>
 * It ensures that only one instance of the {@code AltarGatekeeper} shouts the retail message to prevent chat spam.<br>
 * When the doors open, four instances spawn simultaneously but only the first one triggers the announcement.
 * @author Altur
 */
internal class AltarGatekeeper : WorldScript
{
	private const int ALTAR_GATEKEEPER = 32051;
	private const long SHOUT_COOLDOWN = 30_000L;

	private long _lastShoutAt;

	/**
	 * Private constructor for the {@code AltarGatekeeper} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private AltarGatekeeper()
	{
		addSpawnId(ALTAR_GATEKEEPER);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It checks if enough time has passed since the last shout.<br>
	 * If the cooldown has expired, it broadcasts a message to all players.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		long now = JSystem.currentTimeMillis();
		if ((now - _lastShoutAt) < SHOUT_COOLDOWN)
		{
			return;
		}

		_lastShoutAt = now;
		npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THE_DOOR_TO_THE_3RD_FLOOR_OF_THE_ALTAR_IS_NOW_OPEN);
	}

	/**
	 * This is the entry point for the {@code AltarGatekeeper} script.<br>
	 * It initializes a new instance of the {@code AltarGatekeeper} class.
	 * @param args Command line arguments passed to the application.
	 */

}
