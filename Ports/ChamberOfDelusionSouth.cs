#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Represents the south section of the {@code ChambersOfDelusion} instance.<br>
 * This class defines the layout and specific properties for this area.
 * @author GKR
 */
internal class ChamberOfDelusionSouth : Chamber
{
	// NPCs
	private const int ENTRANCE_GATEKEEPER = 32660;
	private const int ROOM_GATEKEEPER_FIRST = 32674;
	private const int ROOM_GATEKEEPER_LAST = 32678;
	private const int AENKINEL = 25692;
	private const int BOX = 18838;

	// Misc
	private static readonly Location[] ENTER_POINTS = new Location[] {
		new Location(-122368, -207820, -6720),
		new Location(-122368, -206940, -6720),
		new Location(-122368, -209116, -6720),
		new Location(-121456, -207356, -6720),
		new Location(-121440, -209004, -6720), // Raid room
	};
	private const int INSTANCEID = 129; // this is the client number

	/**
	 * Private constructor for the {@code ChamberOfDelusionSouth} class.<br>
	 * It initializes the instance with specific NPC IDs and entry points.<br>
	 * This constructor is used to set up the internal state of the chamber.
	 */
	private ChamberOfDelusionSouth() : base(INSTANCEID, ENTRANCE_GATEKEEPER, ROOM_GATEKEEPER_FIRST, ROOM_GATEKEEPER_LAST, AENKINEL, BOX)
	{

		ROOM_ENTER_POINTS = ENTER_POINTS;
	}

	/**
	 * This is the main entry point for the {@code ChamberOfDelusionSouth} class.<br>
	 * It initializes a new instance of the chamber.
	 * @param args Command line arguments passed to the program.
	 */

}
