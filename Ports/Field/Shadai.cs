#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code Shadai} NPC.<br>
 * It handles the logic and actions performed by this entity within the game world.
 * @author GKR
 */
internal class Shadai : WorldScript
{
	// NPCs
	private const int SHADAI = 32347;

	// Locations
	private static readonly Location DAY_COORDS = new Location(16882, 238952, 9776);
	private static readonly Location NIGHT_COORDS = new Location(9064, 253037, -1928);

	/**
	 * Initializes a new instance of the {@code Shadai} class.<br>
	 * This constructor registers the NPC spawn ID for this script.
	 */
	public Shadai()
	{
		addSpawnId(SHADAI);
	}

	/**
	 * Handles specific events for the {@code Shadai} NPC.<br>
	 * This method checks if the NPC needs to move based on the current time of day.<br>
	 * It validates the position and teleports the NPC if it is out of bounds.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("VALIDATE_POS") && (npc != null))
		{
			Location coords = DAY_COORDS;
			bool mustRevalidate = false;
			int npcX = npc.getX();
			if ((npcX != NIGHT_COORDS.getX()) && GameTimeTaskManager.getInstance().isNight())
			{
				coords = NIGHT_COORDS;
				mustRevalidate = true;
			}
			else if ((npcX != DAY_COORDS.getX()) && !GameTimeTaskManager.getInstance().isNight())
			{
				mustRevalidate = true;
			}

			if (mustRevalidate)
			{
				npc.getSpawn().setLocation(coords);
				npc.teleToLocation(coords);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is first created.<br>
	 * It initializes the quest timer for the NPC.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("VALIDATE_POS", 60000, npc, true);
	}
}
