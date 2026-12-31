#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Represents the {@code ChamberOfDelusionEast} instance.<br>
 * This class defines the layout and properties for the eastern section of the Chambers of Delusion dungeon.
 * @author GKR
 */
internal class ChamberOfDelusionEast : Chamber
{
	// NPCs
	private const int ENTRANCE_GATEKEEPER = 32658;
	private const int ROOM_GATEKEEPER_FIRST = 32664;
	private const int ROOM_GATEKEEPER_LAST = 32668;
	private const int AENKINEL = 25690;
	private const int BOX = 18838;

	// Misc
	private static readonly Location[] ENTER_POINTS = new Location[] {
		new Location(-122368, -218972, -6720),
		new Location(-122352, -218044, -6720),
		new Location(-122368, -220220, -6720),
		new Location(-121440, -218444, -6720),
		new Location(-121424, -220124, -6720), // Raid room
	};
	private const int INSTANCEID = 127;

	/**
	 * Private constructor for the {@code ChamberOfDelusionEast} class.<br>
	 * It initializes the instance with specific IDs and locations.<br>
	 * This method sets up the required room entry points.
	 */
	private ChamberOfDelusionEast() : base(INSTANCEID, ENTRANCE_GATEKEEPER, ROOM_GATEKEEPER_FIRST, ROOM_GATEKEEPER_LAST, AENKINEL, BOX)
	{

		ROOM_ENTER_POINTS = ENTER_POINTS;
	}

	/**
	 * This is the main entry point for the {@code ChamberOfDelusionEast} class.<br>
	 * It initializes a new instance of the chamber.
	 * @param args Command line arguments passed to the program.
	 */

}
