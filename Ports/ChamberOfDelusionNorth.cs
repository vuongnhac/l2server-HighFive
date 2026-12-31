#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Represents the northern section of the {@code ChambersOfDelusion} instance.<br>
 * This class defines the layout and specific properties for this area.
 * @author GKR
 */
internal class ChamberOfDelusionNorth : Chamber
{
	// NPCs
	private const int ENTRANCE_GATEKEEPER = 32661;
	private const int ROOM_GATEKEEPER_FIRST = 32679;
	private const int ROOM_GATEKEEPER_LAST = 32683;
	private const int AENKINEL = 25693;
	private const int BOX = 18838;

	// Misc
	private static readonly Location[] ENTER_POINTS = new Location[] {
		new Location(-108976, -207772, -6720),
		new Location(-108976, -206972, -6720),
		new Location(-108960, -209164, -6720),
		new Location(-108048, -207340, -6720),
		new Location(-108048, -209020, -6720), // Raid room
	};
	private const int INSTANCEID = 130; // this is the client number

	/**
	 * Initializes the {@code ChamberOfDelusionNorth} instance.<br>
	 * Sets up the required NPCs and entry points for this specific area.
	 */
	private ChamberOfDelusionNorth() : base(INSTANCEID, ENTRANCE_GATEKEEPER, ROOM_GATEKEEPER_FIRST, ROOM_GATEKEEPER_LAST, AENKINEL, BOX)
	{

		ROOM_ENTER_POINTS = ENTER_POINTS;
	}

	/**
	 * This method serves as the entry point for the application.<br>
	 * It initializes a new instance of {@code ChamberOfDelusionNorth}.
	 * @param args Command line arguments passed to the program.
	 */

}
