#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the configuration for the {@code ChamberOfDelusionWest} instance.<br>
 * This class handles the layout and specific data for the western chamber of the Delusion area.
 * @author GKR
 */
internal class ChamberOfDelusionWest : Chamber
{
	// NPCs
	private const int ENTRANCE_GATEKEEPER = 32659;
	private const int ROOM_GATEKEEPER_FIRST = 32669;
	private const int ROOM_GATEKEEPER_LAST = 32673;
	private const int AENKINEL = 25691;
	private const int BOX = 18838;

	// Misc
	private static readonly Location[] ENTER_POINTS = new Location[] {
		new Location(-108960, -218892, -6720),
		new Location(-108976, -218028, -6720),
		new Location(-108960, -220204, -6720),
		new Location(-108032, -218428, -6720),
		new Location(-108032, -220140, -6720), // Raid room
	};
	private const int INSTANCEID = 128; // this is the client number

	/**
	 * Initializes the {@code ChamberOfDelusionWest} instance.<br>
	 * Sets up the required NPCs and entry points for this area.
	 */
	private ChamberOfDelusionWest() : base(INSTANCEID, ENTRANCE_GATEKEEPER, ROOM_GATEKEEPER_FIRST, ROOM_GATEKEEPER_LAST, AENKINEL, BOX)
	{

		ROOM_ENTER_POINTS = ENTER_POINTS;
	}

	/**
	 * This is the entry point for the {@code ChamberOfDelusionWest} class.<br>
	 * It initializes a new instance of the chamber.
	 * @param args Command line arguments passed to the program.
	 */

}
