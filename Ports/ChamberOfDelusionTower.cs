#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Represents the tower structure within the Chambers of Delusion instance.<br>
 * This class handles the specific logic and layout for this tower area.
 * @author GKR
 */
internal class ChamberOfDelusionTower : Chamber
{
	// NPCs
	private const int ENTRANCE_GATEKEEPER = 32663;
	private const int ROOM_GATEKEEPER_FIRST = 32693;
	private const int ROOM_GATEKEEPER_LAST = 32701;
	private const int AENKINEL = 25695;
	private const int BOX = 18823;

	// Misc
	private static readonly Location[] ENTER_POINTS = new Location[] {
		new Location(-108976, -153372, -6688),
		new Location(-108960, -152524, -6688),
		new Location(-107088, -155052, -6688),
		new Location(-107104, -154236, -6688),
		new Location(-108048, -151244, -6688),
		new Location(-107088, -152956, -6688),
		new Location(-108992, -154604, -6688),
		new Location(-108032, -152892, -6688),
		new Location(-108048, -154572, -6688), // Raid room
	};
	private const int INSTANCEID = 132; // this is the client number

	/**
	 * This is the private constructor for {@code ChamberOfDelusionTower}.<br>
	 * It initializes the instance with required IDs and entry points.<br>
	 * It calls the superclass constructor to set up the tower data.
	 */
	private ChamberOfDelusionTower() : base(INSTANCEID, ENTRANCE_GATEKEEPER, ROOM_GATEKEEPER_FIRST, ROOM_GATEKEEPER_LAST, AENKINEL, BOX)
	{

		ROOM_ENTER_POINTS = ENTER_POINTS;
	}

	/**
	 * This method serves as the entry point for the application.<br>
	 * It initializes a new instance of {@code ChamberOfDelusionTower}.
	 * @param args The command line arguments passed to the program.
	 */

}
