#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class manages the spawning and despawning logic for Darion's Enforcer and Darion's Executioner.<br>
 * It handles the lifecycle of these specific entities within the {@code Hellbound} area.
 * @author GKR
 */
internal class Keltas : WorldScript
{
	// NPCs
	private const int KELTAS = 22341;
	private const int ENFORCER = 22342;
	private const int EXECUTIONER = 22343;

	// Locations
	private static readonly Location[] ENFORCER_SPAWN_POINTS = new Location[] {
		new Location(-24540, 251404, -3320),
		new Location(-24100, 252578, -3060),
		new Location(-24607, 252443, -3074),
		new Location(-23962, 252041, -3275),
		new Location(-24381, 252132, -3090),
		new Location(-23652, 251838, -3370),
		new Location(-23838, 252603, -3095),
		new Location(-23257, 251671, -3360),
		new Location(-27127, 251106, -3523),
		new Location(-27118, 251203, -3523),
		new Location(-27052, 251205, -3523),
		new Location(-26999, 250818, -3523),
		new Location(-29613, 252888, -3523),
		new Location(-29765, 253009, -3523),
		new Location(-29594, 252570, -3523),
		new Location(-29770, 252658, -3523),
		new Location(-27816, 252008, -3527),
		new Location(-27930, 252011, -3523),
		new Location(-28702, 251986, -3523),
		new Location(-27357, 251987, -3527),
		new Location(-28859, 251081, -3527),
		new Location(-28607, 250397, -3523),
		new Location(-28801, 250462, -3523),
		new Location(-29123, 250387, -3472),
		new Location(-25376, 252368, -3257),
		new Location(-25376, 252208, -3257)
	};
	private static readonly Location[] EXECUTIONER_SPAWN_POINTS = new Location[] {
		new Location(-24419, 251395, -3340),
		new Location(-24912, 252160, -3310),
		new Location(-25027, 251941, -3300),
		new Location(-24127, 252657, -3058),
		new Location(-25120, 252372, -3270),
		new Location(-24456, 252651, -3060),
		new Location(-24844, 251614, -3295),
		new Location(-28675, 252008, -3523),
		new Location(-27943, 251238, -3523),
		new Location(-27827, 251984, -3523),
		new Location(-27276, 251995, -3523),
		new Location(-28769, 251955, -3523),
		new Location(-27969, 251073, -3523),
		new Location(-27233, 250938, -3523),
		new Location(-26835, 250914, -3523),
		new Location(-26802, 251276, -3523),
		new Location(-29671, 252781, -3527),
		new Location(-29536, 252831, -3523),
		new Location(-29419, 253214, -3523),
		new Location(-27923, 251965, -3523),
		new Location(-28499, 251882, -3527),
		new Location(-28194, 251915, -3523),
		new Location(-28358, 251078, -3527),
		new Location(-28580, 251071, -3527),
		new Location(-28492, 250704, -3523)
	};

	// Misc
	private Npc _spawnedKeltas = null;
	private readonly Set<SpawnPoint> _spawnedMonsters = new();

	/**
	 * Initializes the {@code Keltas} script.<br>
	 * Registers the required spawn and kill IDs for this entity.
	 */
	public Keltas()
	{
		addKillId(KELTAS);
		addSpawnId(KELTAS);
	}

	/**
	 * Handles specific script events for the {@code Keltas} entity.<br>
	 * This method checks if the {@code event} is "despawn".<br>
	 * If it is, it removes the spawned {@code Npc} and its minions.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("despawn"))
		{
			Npc keltas = _spawnedKeltas;
			if ((keltas != null) && !keltas.isDead())
			{
				keltas.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.THAT_IS_IT_FOR_TODAY_LET_S_RETREAT_EVERYONE_PULL_BACK);
				keltas.deleteMe();
				keltas.getSpawn().decreaseCount(keltas);
				despawnMinions();
			}
		}
	}

	/**
	 * Creates the minions at their designated locations.<br>
	 * This method initializes both Enforcer and Executioner spawns.<br>
	 * It sets the respawn delay, amount, and starts the respawn cycle for each.
	 */
	private void spawnMinions()
	{
		foreach (Location loc in Each(ENFORCER_SPAWN_POINTS))
		{
			Npc minion = addSpawn(ENFORCER, loc, false, 0, false).asMonster();
			SpawnPoint spawn = minion.getSpawn();
			spawn.setRespawnDelay(60);
			spawn.setAmount(1);
			spawn.startRespawn();
			_spawnedMonsters.add(spawn);
		}

		foreach (Location loc in Each(EXECUTIONER_SPAWN_POINTS))
		{
			Npc minion = addSpawn(EXECUTIONER, loc, false, 0, false).asMonster();
			SpawnPoint spawn = minion.getSpawn();
			spawn.setRespawnDelay(80);
			spawn.setAmount(1);
			spawn.startRespawn();
			_spawnedMonsters.add(spawn);
		}
	}

	/**
	 * Removes all currently active minions from the world.<br>
	 * This method stops respawning for each {@code Spawn} and deletes any living {@code Npc}.<br>
	 * It then clears the internal list of spawned monsters.
	 */
	private void despawnMinions()
	{
		if (_spawnedMonsters.isEmpty())
		{
			return;
		}

		foreach (SpawnPoint spawn in Each(_spawnedMonsters))
		{
			spawn.stopRespawn();
			Npc minion = spawn.getLastSpawn();
			if ((minion != null) && !minion.isDead())
			{
				minion.deleteMe();
			}
		}

		_spawnedMonsters.clear();
	}

	/**
	 * Handles the logic when an {@code Npc} is killed.<br>
	 * This method cancels script timers and removes minions.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the entity.
	 * @param isSummon Whether the killed entity was a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		cancelScriptTimers("despawn");
		despawnMinions();
	}

	/**
	 * This method is called when a new {@code Npc} spawns.<br>
	 * It initializes the monster and broadcasts a shout message.<br>
	 * It also triggers the spawning of minions and starts a despawn timer.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		_spawnedKeltas = npc.asMonster();
		_spawnedKeltas.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.GUYS_SHOW_THEM_OUR_POWER);
		spawnMinions();
		startScriptTimer("despawn", 1800000);
	}
}
