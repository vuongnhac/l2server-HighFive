#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Represents the territory of the Aerial Cleft.<br>
 * The zone carries the locations both teams are teleported to when they enter and leave the battlefield, which the Aerial Cleft manager reads on startup.
 * @author Altur
 */
internal class CleftZone : ZoneRespawn
{
	private readonly List<Location> _blueStartPoints = new();
	private readonly List<Location> _redStartPoints = new();
	private readonly List<Location> _blueBanishPoints = new();
	private readonly List<Location> _redBanishPoints = new();

	/**
	 * Creates a new instance of a {@code CleftZone}.
	 * @param id The unique identification number for this zone.
	 */
	public CleftZone(int id, string name, Shape shape) : base(id, name, shape)
	{

	}

	/**
	 * Parses the locations of the battlefield.<br>
	 * The four types of the Aerial Cleft are handled here and everything else is left to {@code ZoneRespawn}.
	 * @param x The X coordinate of the location.
	 * @param y The Y coordinate of the location.
	 * @param z The Z coordinate of the location.
	 * @param type The category of the location.
	 */
	public override void parseLoc(int x, int y, int z, string type)
	{
		if (type == null)
		{
			base.parseLoc(x, y, z, type);
			return;
		}

		switch (type)
		{
			case "blueStartPoint":
			{
				_blueStartPoints.add(new Location(x, y, z));
				break;
			}
			case "redStartPoint":
			{
				_redStartPoints.add(new Location(x, y, z));
				break;
			}
			case "blueBanishPoint":
			{
				_blueBanishPoints.add(new Location(x, y, z));
				break;
			}
			case "redBanishPoint":
			{
				_redBanishPoints.add(new Location(x, y, z));
				break;
			}
			default:
			{
				base.parseLoc(x, y, z, type);
				break;
			}
		}
	}

	/**
	 * Gets the locations a team is teleported to when the battle starts.
	 * @param teamId {@code 0} for the blue team, {@code 1} for the red team.
	 * @return A {@code List} of {@code Location} objects.
	 */
	public List<Location> getStartPoints(int teamId)
	{
		return teamId == 0 ? _blueStartPoints : _redStartPoints;
	}

	/**
	 * Gets the locations a team is teleported to when it leaves the battlefield.
	 * @param teamId {@code 0} for the blue team, {@code 1} for the red team.
	 * @return A {@code List} of {@code Location} objects.
	 */
	public List<Location> getBanishPoints(int teamId)
	{
		return teamId == 0 ? _blueBanishPoints : _redBanishPoints;
	}

	/**
	 * The battlefield itself is covered by the arena and the no restart zones, so entering the territory has no effect of its own.
	 * @param creature The {@code Creature} entering the zone.
	 */
	public override void onEnter(Creature creature)
	{
	}

	/**
	 * The battlefield itself is covered by the arena and the no restart zones, so leaving the territory has no effect of its own.
	 * @param creature The {@code Creature} leaving the zone.
	 */
	public override void onExit(Creature creature)
	{
	}
}
