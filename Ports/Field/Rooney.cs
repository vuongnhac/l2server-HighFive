#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the artificial intelligence behavior for the {@code Rooney} NPC.<br>
 * This class handles how the entity interacts with players and other creatures within its area.
 * @author malyelfik, Mobius
 */
internal class Rooney : WorldScript
{
	// NPC
	private const int ROONEY = 32049;

	// Locations
	private static readonly Location SPAWN_LOCATION = new Location(179680, -115472, -3613);
	private static readonly Location[] LOCATIONS = new Location[] {
		new Location(175937, -112167, -5550),
		new Location(178896, -112425, -5860),
		new Location(180628, -115992, -6135),
		new Location(183010, -114753, -6135),
		new Location(184496, -116773, -6135),
		new Location(181857, -109491, -5865),
		new Location(178917, -107633, -5853),
		new Location(178804, -110080, -5853),
		new Location(182221, -106806, -6025),
		new Location(186488, -109715, -5915),
		new Location(183847, -119231, -3113),
		new Location(185193, -120342, -3113),
		new Location(188047, -120867, -3113),
		new Location(189734, -120471, -3113),
		new Location(188754, -118940, -3313),
		new Location(190022, -116803, -3313),
		new Location(188443, -115814, -3313),
		new Location(186421, -114614, -3313),
		new Location(185188, -113307, -3313),
		new Location(187378, -112946, -3313),
		new Location(189815, -113425, -3313),
		new Location(189301, -111327, -3313),
		new Location(190289, -109176, -3313),
		new Location(187783, -110478, -3313),
		new Location(185889, -109990, -3313),
		new Location(181881, -109060, -3695),
		new Location(183570, -111344, -3675),
		new Location(182077, -112567, -3695),
		new Location(180127, -112776, -3698),
		new Location(179155, -108629, -3695),
		new Location(176282, -109510, -3698),
		new Location(176071, -113163, -3515),
		new Location(179376, -117056, -3640),
		new Location(179760, -115385, -3640),
		new Location(177950, -119691, -4140),
		new Location(177037, -120820, -4340),
		new Location(181125, -120148, -3702),
		new Location(182212, -117969, -3352),
		new Location(186074, -118154, -3312)
	};

	// Misc
	private const int TELEPORT_DELAY = 10 * 60 * 1000; // Teleports 10 minutes after first seeing a player.
	private const int SPEECH_DELAY = 60 * 1000;

	/**
	 * Initializes the {@code Rooney} script.<br>
	 * Registers the creature ID and sets up spawn locations.
	 */
	private Rooney()
	{
		addCreatureSeeId(ROONEY);
		addSpawn(ROONEY, SPAWN_LOCATION, false, 0);
	}

	/**
	 * Handles specific events for the {@code Rooney} NPC.<br>
	 * This method processes teleport logic and dialogue based on script values.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("TELEPORT") && !npc.isDecayed())
		{
			int aiVal = npc.getScriptValue();
			switch (aiVal)
			{
				case 1:
				{
					npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.HURRY_HURRY);
					break;
				}
				case 2:
				{
					npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.I_AM_NOT_THAT_TYPE_OF_PERSON_WHO_STAYS_IN_ONE_PLACE_FOR_A_LONG_TIME);
					break;
				}
				case 3:
				{
					npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.IT_S_HARD_FOR_ME_TO_KEEP_STANDING_LIKE_THIS);
					break;
				}
				case 4:
				{
					npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.WHY_DON_T_I_GO_THAT_WAY_THIS_TIME);
					break;
				}
				default:
				{
					npc.teleToLocation(getRandomEntry(LOCATIONS), false);
					npc.setScriptValue(0);
					return;
				}
			}

			npc.setScriptValue(aiVal + 1);

			// Four speeches one minute apart, then the teleport at the 10th minute.
			startScriptTimer("TELEPORT", aiVal < 4 ? SPEECH_DELAY : TELEPORT_DELAY - (4 * SPEECH_DELAY), npc);
		}
	}

	/**
	 * This method is called when the {@code Npc} sees a {@code Creature}.<br>
	 * It checks if the creature is a {@code Player} and if the NPC has a specific script value.<br>
	 * If both conditions are met, it welcomes the player and starts a teleport timer.
	 * @param npc The {@code Npc} instance that sees the creature.
	 * @param creature The {@code Creature} instance that was seen.
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (creature.isPlayer() && npc.isScriptValue(0))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.WELCOME);
			startScriptTimer("TELEPORT", SPEECH_DELAY, npc);
			npc.setScriptValue(1);
		}
	}

	/**
	 * This is the entry point for the {@code Rooney} class.<br>
	 * It initializes a new instance of the {@code Rooney} script.
	 * @param args The command line arguments passed to the application.
	 */

}
