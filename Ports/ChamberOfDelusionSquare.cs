#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Represents the square area within the Chambers of Delusion instance.<br>
 * This class defines the layout and properties for this specific zone.
 * @author GKR
 */
internal class ChamberOfDelusionSquare : Chamber
{
	// NPCs
	private const int ENTRANCE_GATEKEEPER = 32662;
	private const int ROOM_GATEKEEPER_FIRST = 32684;
	private const int ROOM_GATEKEEPER_LAST = 32692;
	private const int AENKINEL = 25694;
	private const int BOX = 18820;

	// Misc
	private static readonly Location[] ENTER_POINTS = new Location[] {
		new Location(-122368, -153388, -6688),
		new Location(-122368, -152524, -6688),
		new Location(-120480, -155116, -6688),
		new Location(-120480, -154236, -6688),
		new Location(-121440, -151212, -6688),
		new Location(-120464, -152908, -6688),
		new Location(-122368, -154700, -6688),
		new Location(-121440, -152908, -6688),
		new Location(-121440, -154572, -6688), // Raid room
	};
	private const int INSTANCEID = 131;

	/**
	 * This is the private constructor for {@code ChamberOfDelusionSquare}.<br>
	 * It initializes the instance with required IDs and entry points.<br>
	 * It calls the superclass constructor to set up the environment.
	 */
	private ChamberOfDelusionSquare() : base(INSTANCEID, ENTRANCE_GATEKEEPER, ROOM_GATEKEEPER_FIRST, ROOM_GATEKEEPER_LAST, AENKINEL, BOX)
	{

		ROOM_ENTER_POINTS = ENTER_POINTS;
	}

	/**
	 * This is the entry point for the {@code ChamberOfDelusionSquare} class.<br>
	 * It initializes a new instance of the chamber.
	 * @param args Command line arguments passed to the program.
	 */

}
