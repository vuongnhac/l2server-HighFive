#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class serves as the primary AI handler for the {@code Core} grand boss.<br>
 * It manages the boss lifecycle, including state restoration from the database; the minions are the Privates of the NPC template.<br>
 * It also handles specific mechanics such as voice lines and teleport cubes upon death.
 * @author BazookaRpm
 */
internal class Core : WorldScript
{
	// Logging.

	// NPC identifiers.
	private const int CORE_NPC_ID = 29006;
	private const int TELEPORT_CUBE_NPC_ID = 899099;

	// Boss status flags.
	private const byte STATUS_ALIVE = 0;
	private const byte STATUS_DEAD = 1;

	// Event identifiers.
	private const string EVENT_CORE_UNLOCK = "core_unlock";
	private const string EVENT_TELEPORT_PREFIX = "TELEPORT";
	private const string EVENT_MINION_CHECK = "MINION_CHECK";

	// Timing constants.
	private const long MILLIS_PER_HOUR = 3600000L;
	private const int TELEPORT_CUBE_DESPAWN_MS = 900000;
	private const int MINION_CHECK_INTERVAL_MS = 10000;

	// Teleport destinations.
	private static readonly Location LOCATION_CRUMA_ENTRANCE = new Location(17253, 114232, -3440); // Cruma Tower entrance.
	private static readonly Location LOCATION_CRUMA_CORE_FLOOR3 = new Location(17719, 115590, -6584); // Cruma Core (3rd floor).

	// Core spawn position.
	private static readonly Location CORE_DEFAULT_SPAWN = new Location(17726, 108915, -6480);

	// Retail core_cube territory that holds Core and its minions.
	private static readonly Polygon CORE_ROOM = new Polygon(new int[] {
		17066,
		18357,
		19223,
		19232,
		16203,
		16203
	}, new int[] {
		108039,
		108039,
		108832,
		110389,
		110401,
		108861
	}, 6);
	private const int CORE_ROOM_MIN_Z = -6688;
	private const int CORE_ROOM_MAX_Z = -6188;

	// Attack state.
	private bool _firstAttacked;

	/**
	 * Private constructor for the {@code Core} class.<br>
	 * Initializes boss IDs and handles initial spawning logic.<br>
	 * It checks if the boss is dead to manage respawn timers or restores its state from data.
	 */
	private Core()
	{
		addKillId(CORE_NPC_ID);
		addAttackId(CORE_NPC_ID);
		addSpawnId(CORE_NPC_ID);
		addStartNpc(TELEPORT_CUBE_NPC_ID);
		addFirstTalkId(TELEPORT_CUBE_NPC_ID);
		addTalkId(TELEPORT_CUBE_NPC_ID);

		_firstAttacked = false;

		GrandBossManager bossManager = GrandBossManager.getInstance();
		StatSet info = bossManager.getStatSet(CORE_NPC_ID);
		int status = bossManager.getStatus(CORE_NPC_ID);
		if (status == STATUS_DEAD)
		{
			long remaining = info.getLong("respawn_time") - JSystem.currentTimeMillis();
			if (remaining > 0)
			{
				startScriptTimer(EVENT_CORE_UNLOCK, remaining);
			}
			else
			{
				Npc core = (Npc) addSpawn(CORE_NPC_ID, CORE_DEFAULT_SPAWN, false, 0);
				bossManager.setStatus(CORE_NPC_ID, STATUS_ALIVE);
				spawnBoss(core);
			}
		}
		else
		{
			bool attacked = GlobalVariablesManager.getInstance().getBoolean("Core_Attacked", false);
			if (attacked)
			{
				_firstAttacked = true;
			}

			int locX = info.getInt("loc_x");
			int locY = info.getInt("loc_y");
			int locZ = info.getInt("loc_z");
			int heading = info.getInt("heading");
			double hp = info.getDouble("currentHP");
			double mp = info.getDouble("currentMP");

			Npc core = (Npc) addSpawn(CORE_NPC_ID, locX, locY, locZ, heading, false, 0);
			core.setCurrentHpMp(hp, mp);
			spawnBoss(core);
		}
	}

	/**
	 * Handles specific game events for the boss logic.<br>
	 * This method processes boss unlocking and teleportation requests.
	 * @param event The name or identifier of the event to process.
	 * @param npc The {@code Npc} entity associated with the event.
	 * @param player The {@code Player} entity involved in the event.
	 * @return The result of the superclass {@code onEvent} method.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if (@event == null)
		{
			return base.onEvent(null, npc, player);
		}

		if (@event.startsWith(EVENT_TELEPORT_PREFIX))
		{
			if (player != null)
			{
				string[] split = @event.split(" ");
				if (split.Length >= 2)
				{
					string destination = split[1];
					switch (destination)
					{
						case "floor3":
						{
							player.teleToLocation(LOCATION_CRUMA_CORE_FLOOR3);
							break;
						}
						case "ground":
						{
							player.teleToLocation(LOCATION_CRUMA_ENTRANCE);
							break;
						}
						default:
						{
							LOGGER.warning("Core" + ": Unknown teleport destination '" + destination + "' in event '" + @event + "'.");
							break;
						}
					}
				}
				else
				{
					LOGGER.warning("Core" + ": TELEPORT event missing destination token: '" + @event + "'.");
				}
			}
		}

		return null;
	}

	/**
	 * Handles the timed events of the Core boss.<br>
	 * This method processes boss unlocking and minion return checks.
	 * @param event The name of the timer event to process.
	 * @param npc The {@code Npc} entity associated with the timer.
	 * @param player The {@code Player} entity involved in the timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (EVENT_CORE_UNLOCK.equals(@event))
		{
			Npc core = (Npc) addSpawn(CORE_NPC_ID, CORE_DEFAULT_SPAWN, false, 0);
			GrandBossManager.getInstance().setStatus(CORE_NPC_ID, STATUS_ALIVE);
			spawnBoss(core);
		}
		else if (EVENT_MINION_CHECK.equals(@event) && (npc != null))
		{
			returnMinions(npc);
		}
	}

	/**
	 * Saves the current state of the boss to the global variables.<br>
	 * This method updates the {@code Core_Attacked} key in {@code GlobalVariablesManager}.
	 */
	public override void onSave()
	{
		GlobalVariablesManager.getInstance().set("Core_Attacked", _firstAttacked);
	}

	/**
	 * Registers a newly spawned boss with the manager and plays its spawn sound.<br>
	 * Its minions come with it from the Privates of the NPC template.
	 * @param npc The {@code GrandBoss} instance to spawn.
	 */
	public void spawnBoss(Npc npc)
	{
		if (npc == null)
		{
			return;
		}

		GrandBossManager.getInstance().addBoss(npc);
		npc.broadcastPacket(new PlaySound(1, "BS01_A", 1, npc.getObjectId(), npc.getX(), npc.getY(), npc.getZ()));
		startScriptTimer(EVENT_MINION_CHECK, MINION_CHECK_INTERVAL_MS, npc, true);
	}

	/**
	 * Brings back Core's minions that left its room and makes them forget their targets.
	 * @param core The Core instance.
	 */
	private void returnMinions(Npc core)
	{
		if (core.isDead())
		{
			cancelScriptTimer(EVENT_MINION_CHECK, core);
			return;
		}

		foreach (Npc minion in Each(core.asMonster().getMinionList().getSpawnedMinions()))
		{
			int z = minion.getZ();
			if (minion.isDead() || (CORE_ROOM.contains(minion.getX(), minion.getY()) && (z >= CORE_ROOM_MIN_Z) && (z <= CORE_ROOM_MAX_Z)))
			{
				continue;
			}

			minion.clearAggroList();
			minion.teleToLocation(core.getX() + getRandom(-100, 100), core.getY() + getRandom(-100, 100), core.getZ());
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * It triggers specific dialogue based on whether it is the first time the boss is hit.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc == null)
		{
			return;
		}

		if (_firstAttacked)
		{
			if (getRandom(100) == 0)
			{
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), NpcStringId.REMOVING_INTRUDERS));
			}
		}
		else
		{
			_firstAttacked = true;
			int objectId = npc.getObjectId();
			int npcId = npc.getId();
			npc.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, npcId, NpcStringId.A_NON_PERMITTED_TARGET_HAS_BEEN_DISCOVERED));
			npc.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, npcId, NpcStringId.INTRUDER_REMOVAL_SYSTEM_INITIATED));
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is killed.<br>
	 * It triggers specific actions for the core boss; its template minions are removed with it by the minion list.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc == null)
		{
			return;
		}

		int npcId = npc.getId();
		if (npcId == CORE_NPC_ID)
		{
			int objectId = npc.getObjectId();
			npc.broadcastPacket(new PlaySound(1, "BS02_D", 1, objectId, npc.getX(), npc.getY(), npc.getZ()));
			npc.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, npcId, NpcStringId.A_FATAL_ERROR_HAS_OCCURRED));
			npc.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, npcId, NpcStringId.SYSTEM_IS_BEING_SHUT_DOWN));
			npc.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, npcId, NpcStringId.EMPTY));

			_firstAttacked = false;

			addSpawn(TELEPORT_CUBE_NPC_ID, 16502, 110165, -6394, 0, false, TELEPORT_CUBE_DESPAWN_MS);
			addSpawn(TELEPORT_CUBE_NPC_ID, 18948, 110166, -6397, 0, false, TELEPORT_CUBE_DESPAWN_MS);

			GrandBossManager bossManager = GrandBossManager.getInstance();
			bossManager.setStatus(CORE_NPC_ID, STATUS_DEAD);

			long baseIntervalMillis = GrandBossConfig.CORE_SPAWN_INTERVAL * MILLIS_PER_HOUR;
			long randomRangeMillis = GrandBossConfig.CORE_SPAWN_RANDOM * MILLIS_PER_HOUR;
			long respawnTime = baseIntervalMillis + getRandom((int) -randomRangeMillis, (int) randomRangeMillis);

			long nextRespawnTime = JSystem.currentTimeMillis() + respawnTime;
			LOGGER.info("Core will respawn at: " + TimeUtil.getDateTimeString(nextRespawnTime));

			startScriptTimer(EVENT_CORE_UNLOCK, respawnTime);

			StatSet info = bossManager.getStatSet(CORE_NPC_ID);
			info.set("respawn_time", nextRespawnTime);
			bossManager.setStatSet(CORE_NPC_ID, info);
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It sets the {@code immobilized} state of the {@code npc} to {@code true}.
	 * @param npc The {@code Npc} instance that was spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setImmobilized(true);
	}

	/**
	 * Determines the dialogue file to display when a {@code Player} talks to an {@code Npc} for the first time.<br>
	 * This method constructs a filename based on the unique identifier of the {@code Npc}.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return A {@code String} representing the path to the HTML dialogue file.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}

	/**
	 * This is the entry point for the {@code Core} class.<br>
	 * It initializes a new instance of {@code Core}.
	 * @param args The command line arguments.
	 */

}
