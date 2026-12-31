#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for town pets.<br>
 * It defines the behaviors and logic for these entities within the game world.
 * @author Mobius
 */
internal class TownPets : WorldScript
{
	// NPCs
	private static readonly int[] PETS = new int[] {
		31202, // Maximus
		31203, // Moon Dancer
		31204, // Georgio
		31205, // Katz
		31206, // Ten Ten
		31207, // Sardinia
		31208, // La Grange
		31209, // Misty Rain
		31266, // Kaiser
		31593, // Dorothy
		31758, // Rafi
		31955, // Ruby
	};

	// Misc
	private const int MOVE_INTERVAL = 5000;

	/**
	 * Private constructor for the {@code TownPets} class.<br>
	 * This constructor initializes the script by registering spawn IDs.<br>
	 * It ensures that all required pets are loaded into the system.
	 */
	private TownPets()
	{
		addSpawnId(PETS);
	}

	/**
	 * Handles specific events for town pets.<br>
	 * This method manages the movement logic when a {@code move} event occurs.<br>
	 * It calculates a new random location and updates the NPC's intention.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} associated with the action.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc != null) && npc.isSpawned() && @event.equals("move"))
		{
			if (World.getVisibleObjectsInRange<Player>(npc, 4000).Count > 0)
			{
				SpawnPoint spawn = npc.getSpawn();
				int locX = spawn.getX() + getRandom(-50, 50);
				int locY = spawn.getY() + getRandom(-50, 50);
				int npcZ = npc.getZ();
				Location moveLocation = GeoEngine.getInstance().getValidLocation(npc.getX(), npc.getY(), npcZ, locX, locY, npcZ, npc.getWorldInstance());
				if (npc.calculateDistance3D(moveLocation) > 20)
				{
					npc.getAI().setIntentionMoveTo(moveLocation);
				}

				startScriptTimer("move", MOVE_INTERVAL, npc);
			}
			else
			{
				startScriptTimer("move", MOVE_INTERVAL * 3, npc);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is first created.<br>
	 * It sets the NPC to a running state.<br>
	 * It starts a movement timer for the NPC.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setRunning();
		startScriptTimer("move", MOVE_INTERVAL, npc);
	}

	/**
	 * This is the main entry point for the {@code TownPets} class.<br>
	 * It initializes a new instance of the {@code TownPets} script.
	 * @param args Command line arguments passed to the application.
	 */

}
