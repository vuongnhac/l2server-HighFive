#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the logic for the {@code AltarsOfSacrifice} interactive script.<br>
 * This class manages how players interact with sacrifice altars in the game world.
 * @author HorridoJoho, Janiko, FinalDestination, lion
 */
internal class AltarsOfSacrifice : WorldScript
{
	public class Altar
	{
		public readonly IPositionable _middlePoint;
		public readonly int[] _bossNpcIds;
		public Npc _spawnedBoss;

		internal Altar(IPositionable middlePoint, params int[] bossNpcIds)
		{
			_middlePoint = middlePoint;
			_bossNpcIds = bossNpcIds;
			_spawnedBoss = null;
		}

		internal void spawnBoss()
		{
			if (!hasBosses() || (_spawnedBoss != null))
			{
				throw new InvalidOperationException();
			}

			SpawnPoint spawn = new SpawnPoint(getRandomEntry(_bossNpcIds));
			spawn.setAmount(1);
			spawn.setHeading(getRandom(65536));

			int radius = getRandom(BOSS_MIN_SPAWN_RADIUS, BOSS_MAX_SPAWN_RADIUS);
			double angleRadians = Rnd.nextDouble() * 2 * JMath.PI;
			int spawnX = (int) (radius * JMath.cos(angleRadians)) + _middlePoint.getX();
			int spawnY = (int) (radius * JMath.sin(angleRadians)) + _middlePoint.getY();
			spawn.setXYZ(spawnX, spawnY, GeoEngine.getInstance().getHeight(spawnX, spawnY, _middlePoint.getZ()));
			spawn.stopRespawn();
			_spawnedBoss = spawn.doSpawn(false);
		}

		internal void despawnBoss()
		{
			if (_spawnedBoss != null)
			{
				_spawnedBoss.deleteMe();
				_spawnedBoss = null;
			}
		}

		internal void unload()
		{
			despawnBoss();
		}

		internal bool hasBosses()
		{
			return _bossNpcIds.Length > 0;
		}

		internal bool isBossFighting()
		{
			return (_spawnedBoss != null) && _spawnedBoss.isInCombat();
		}
	}

	private const string EVT_SPAWN_BOSS_PRE = "spawnboss";
	private const string EVT_DESPAWN_BOSS_PRE = "despawnboss";
	private const int BOSS_MIN_SPAWN_RADIUS = 250;
	private const int BOSS_MAX_SPAWN_RADIUS = 500;

	// every 240 minutes/4 hours, altars change
	private const long ALTAR_STATE_CHANGE_DELAY = 240 * 60 * 1000;

	// disabling formatter here to make this easily readable
	// @formatter:off
	private readonly Altar[] _altars = new Altar[] {
		// TalkingIsland
		new Altar(
			new Location(-92481, 244812, -3505)
		),

		// Elven
		new Altar(
			new Location(40241, 53974, -3262)
		),

		// DarkElven
		new Altar(
			new Location(1851, 21697, -3305),
			25750
		),

		// Dwarven
		new Altar(
			new Location(130133, -180968, -3271),
			25800, 25782
		),

		// Orc
		new Altar(
			new Location(-45329, -118327, -166),
			25779
		),

		// Kamael
		new Altar(
			new Location(-104031, 45059, -1417)
		),

		// Oren
		new Altar(
			new Location(80188, 47037, -3109),
			25767, 25770
		),

		// Gludin
		new Altar(
			new Location(-86620, 151536, -3018),
			25735, 25738, 25741
		),

		// Gludio
		new Altar(
			new Location(-14152, 120674, -2935),
			25744, 25747
		),

		// Dion
		new Altar(
			new Location(16715, 148320, -3210),
			25753, 25754, 25757
		),

		// Heine
		new Altar(
			new Location(120123, 219164, -3319),
			25773, 25776
		),

		// Giran
		new Altar(
			new Location(80712, 142538, -3487),
			25760, 25763, 25766
		),

		// Aden
		new Altar(
			new Location(152720, 24714, -2083),
			25793, 25794, 25797
		),

		// Rune
		new Altar(
			new Location(28010, -49175, -1278)
		),

		// Goddard
		new Altar(
			new Location(152274, -57706, -3383),
			25787, 25790
		),

		// Schutgart
		new Altar(
			new Location(82066, -139418, -2220),
			25784
		),

		// Primeval
		new Altar(
			new Location(10998, -24068, -3603)
		),

		// Dragon Valley
		new Altar(
			new Location(69592, 118694, -3417)
		)
	};
	// @formatter:on

	/**
	 * This is the main entry point for the {@code AltarsOfSacrifice} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

	/**
	 * Initializes the {@code AltarsOfSacrifice} script.<br>
	 * This constructor sets up the initial state of the altar system.
	 */
	private AltarsOfSacrifice()
	{
		for (int i = 0; i < _altars.Length; ++i)
		{
			if (_altars[i].hasBosses())
			{
				startScriptTimer(makeSpawnBossEvt(i), ALTAR_STATE_CHANGE_DELAY);
			}
		}
	}

	/**
	 * Handles specific events for the sacrifice altars.<br>
	 * This method manages spawning and despawning boss NPCs based on the provided event string.<br>
	 * It also handles retry logic if a spawn fails or if a boss is still fighting.
	 * @param event The name of the timer to process.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (isSpawnBossEvt(@event))
		{
			int altarIndex = getSpawnBossIndex(@event);
			Altar altar = _altars[altarIndex];
			try
			{
				altar.spawnBoss();
				startScriptTimer(makeDespawnBossEvt(altarIndex), ALTAR_STATE_CHANGE_DELAY);
			}
			catch (Exception e)
			{
				LOGGER.log(Level.WARNING, GetType().Name + ": Failed to spawn altar boss.", e);

				// let's try again to spawn it in 5 seconds
				startScriptTimer(@event, 5000);
			}
		}
		else if (isDespawnBossEvt(@event))
		{
			int altarIndex = getDespawnBossIndex(@event);
			Altar altar = _altars[altarIndex];
			if (altar.isBossFighting())
			{
				// periodically check if the altar boss is fighting, only despawn when not fighting anymore
				startScriptTimer(@event, 5000);
			}
			else
			{
				altar.despawnBoss();
				startScriptTimer(makeSpawnBossEvt(altarIndex), ALTAR_STATE_CHANGE_DELAY);
			}
		}
	}

	/**
	 * Creates a unique event string for spawning a boss.<br>
	 * It combines the base spawn prefix with the specific altar index.
	 * @param altarIndex The index of the altar to use for the event.
	 * @return A formatted string identifying the spawn event.
	 */
	private string makeSpawnBossEvt(int altarIndex)
	{
		return EVT_SPAWN_BOSS_PRE + altarIndex;
	}

	/**
	 * Creates a unique event string for despawning a boss.<br>
	 * This method combines the prefix with the provided index.
	 * @param altarIndex The index of the altar to target.
	 * @return A {@code String} representing the despawn event.
	 */
	private string makeDespawnBossEvt(int altarIndex)
	{
		return EVT_DESPAWN_BOSS_PRE + altarIndex;
	}

	/**
	 * Checks if the given event is a boss spawn event.<br>
	 * It returns {@code true} if the string starts with the prefix defined in {@code EVT_SPAWN_BOSS_PRE}.
	 * @param event The event name to check.
	 * @return {@code true} if it is a spawn event, {@code false} otherwise.
	 */
	private bool isSpawnBossEvt(string @event)
	{
		return @event.startsWith(EVT_SPAWN_BOSS_PRE);
	}

	/**
	 * Checks if the provided event string is a despawn boss event.<br>
	 * It returns {@code true} if the event starts with the prefix {@code EVT_DESPAWN_BOSS_PRE}.<br>
	 * Otherwise, it returns {@code false}.
	 * @param event The event string to check.
	 * @return {@code true} if the event is a despawn boss event, {@code false} otherwise.
	 */
	private bool isDespawnBossEvt(string @event)
	{
		return @event.startsWith(EVT_DESPAWN_BOSS_PRE);
	}

	/**
	 * Extracts the altar index from a spawn boss event string.<br>
	 * This method parses the numeric value following the {@code EVT_SPAWN_BOSS_PRE} prefix.
	 * @param event The raw event string containing the prefix and the index.
	 * @return The parsed integer representing the altar index.
	 */
	private int getSpawnBossIndex(string @event)
	{
		return JInteger.parseInt(@event.substring(EVT_SPAWN_BOSS_PRE.length()));
	}

	/**
	 * Retrieves the altar index from a despawn event string.<br>
	 * This method parses the numeric value following the {@code EVT_DESPAWN_BOSS_PRE} prefix.
	 * @param event The raw event string containing the prefix and the index.
	 * @return The parsed integer representing the altar index.
	 */
	private int getDespawnBossIndex(string @event)
	{
		return JInteger.parseInt(@event.substring(EVT_DESPAWN_BOSS_PRE.length()));
	}

	/**
	 * Unloads all active altars when the script is stopped.<br>
	 * This method ensures that any spawned bosses are cleaned up properly.
	 * @param removeFromList Determines whether to remove this instance from the internal list.
	 */
	public override void unload(bool removeFromList)
	{
		LOGGER.info(GetType().Name + ": Unloading altars due to script unloading.");
		foreach (Altar altar in Each(_altars))
		{
			altar.unload();
		}

		base.unload(removeFromList);
	}
}
