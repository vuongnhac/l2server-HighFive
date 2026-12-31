#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the AI logic for the {@code Orfen} grand boss.<br>
 * It manages spawn cycles, minion behavior, and teleport mechanics based on health thresholds.
 * @author BazookaRpm
 */
internal class Orfen : WorldScript
{
	// Logging.

	// NPC identifiers.
	private const int ORFEN_NPC_ID = 29014;
	// private static final int RAIKEL_NPC_ID = 29015;
	private const int RAIKEL_LEOS_NPC_ID = 29016;
	// private static final int RIBA_NPC_ID = 29017;
	private const int RIBA_IREN_NPC_ID = 29018;

	// Boss status flags.
	private const byte STATUS_ALIVE = 0;
	private const byte STATUS_DEAD = 1;

	// Event identifiers.
	private const string EVENT_ORFEN_UNLOCK = "orfen_unlock";
	private const string EVENT_CHECK_ORFEN_POSITION = "check_orfen_pos";
	private const string EVENT_CHECK_MINION_LOCATION = "check_minion_loc";
	private const string EVENT_DESPAWN_MINIONS = "despawn_minions";
	private const string EVENT_SPAWN_MINION = "spawn_minion";

	// Timing configuration.
	private const long MILLIS_PER_HOUR = 3600000L;
	private const int CHECK_POSITION_INTERVAL_MS = 10000;
	private const int CHECK_MINION_INTERVAL_MS = 10000;
	private const int MINION_DESPAWN_DELAY_MS = 20000;
	private const int MINION_RESPAWN_DELAY_MS = 360000;

	// Distance thresholds.
	private const int MINION_FOLLOW_RADIUS = 3000;
	private const int TELEPORT_SKILL_MAX_RANGE = 1000;
	private const int TELEPORT_SKILL_MIN_RANGE = 300;

	// HP thresholds (fractions).
	private const double ORFEN_TELEPORT_HP_FRACTION = 0.5;
	private const double ORFEN_RETURN_HP_FRACTION = 0.95;
	private const double RIBA_IREN_HEAL_HP_FRACTION = 0.5;

	// Probabilities (1 / N).
	private const int SKILL_SEE_REACTION_CHANCE = 5; // 1 / 5.
	private const int ORFEN_ATTACK_TELEPORT_CHANCE = 10; // 1 / 10.
	private const int RAIKEL_FACTION_SKILL_CHANCE = 20; // 1 / 20.
	private const int RIBA_IREN_BASE_HEAL_CHANCE = 10; // getRandom(10) < chance.
	private const int RIBA_IREN_ORFEN_HEAL_CHANCE = 9;

	// Skill holders.
	private static readonly SkillHolder PARALYSIS = new SkillHolder(4063, 1);
	private static readonly SkillHolder BLOW = new SkillHolder(4067, 4);
	private static readonly SkillHolder ORFEN_HEAL = new SkillHolder(4516, 1);

	// Spawn locations (nest and roaming positions).
	private static readonly Location[] ORFEN_SPAWN_LOCATIONS = new Location[] {
		new Location(43728, 17220, -4342),
		new Location(55024, 17368, -5412),
		new Location(53504, 21248, -5486),
		new Location(53248, 24576, -5262)
	};

	// Dialog lines.
	private static readonly NpcStringId[] ORFEN_MESSAGES = new NpcStringId[] {
		NpcStringId.S1_STOP_KIDDING_YOURSELF_ABOUT_YOUR_OWN_POWERLESSNESS,
		NpcStringId.S1_I_LL_MAKE_YOU_FEEL_WHAT_TRUE_FEAR_IS,
		NpcStringId.YOU_RE_REALLY_STUPID_TO_HAVE_CHALLENGED_ME_S1_GET_READY,
		NpcStringId.S1_DO_YOU_THINK_THAT_S_GOING_TO_WORK
	};

	// Runtime flags and collections.
	private readonly Set<Npc> MINIONS = new();
	private bool _hasTeleported;
	private BossZone ZONE;

	/**
	 * Private constructor for the {@code Orfen} class.<br>
	 * Initializes boss IDs and faction relations.<br>
	 * Sets up the initial spawn state based on current status.<br>
	 * Handles immediate respawn or timer initialization.
	 */
	private Orfen()
	{
		addSkillSeeId(ORFEN_NPC_ID);
		addFactionCallId(ORFEN_NPC_ID, RAIKEL_LEOS_NPC_ID, RIBA_IREN_NPC_ID);
		addAttackId(ORFEN_NPC_ID, RAIKEL_LEOS_NPC_ID, RIBA_IREN_NPC_ID);
		addKillId(ORFEN_NPC_ID);

		_hasTeleported = false;
		ZONE = GrandBossManager.getInstance().getZone(ORFEN_SPAWN_LOCATIONS[0]);

		GrandBossManager bossManager = GrandBossManager.getInstance();
		StatSet info = bossManager.getStatSet(ORFEN_NPC_ID);
		if (bossManager.getStatus(ORFEN_NPC_ID) == STATUS_DEAD)
		{
			// Load the unlock date and time for Orfen from DB.
			long remainingMillis = info.getLong("respawn_time") - JSystem.currentTimeMillis();

			// If Orfen is locked until a certain time, start unlock timer if time has not yet expired.
			if (remainingMillis > 0)
			{
				startScriptTimer(EVENT_ORFEN_UNLOCK, remainingMillis);
			}
			else
			{
				// Respawn time has already elapsed while the server was offline. Spawn Orfen immediately.
				int randomIndex = getRandom(10);
				Location spawnLocation;
				if (randomIndex < 4)
				{
					spawnLocation = ORFEN_SPAWN_LOCATIONS[1];
				}
				else if (randomIndex < 7)
				{
					spawnLocation = ORFEN_SPAWN_LOCATIONS[2];
				}
				else
				{
					spawnLocation = ORFEN_SPAWN_LOCATIONS[3];
				}

				Npc orfen = (Npc) addSpawn(ORFEN_NPC_ID, spawnLocation, false, 0);
				bossManager.setStatus(ORFEN_NPC_ID, STATUS_ALIVE);
				spawnBoss(orfen);
			}
		}
		else
		{
			int locX = info.getInt("loc_x");
			int locY = info.getInt("loc_y");
			int locZ = info.getInt("loc_z");
			int heading = info.getInt("heading");
			double hp = info.getDouble("currentHP");
			double mp = info.getDouble("currentMP");

			Npc orfen = (Npc) addSpawn(ORFEN_NPC_ID, locX, locY, locZ, heading, false, 0);
			orfen.setCurrentHpMp(hp, mp);
			spawnBoss(orfen);
		}
	}

	/**
	 * Handles specific logic for various boss events.<br>
	 * This method processes actions like spawning the boss, checking positions, and managing minions.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case EVENT_ORFEN_UNLOCK:
			{
				int randomIndex = getRandom(10);
				Location spawnLocation;
				if (randomIndex < 4)
				{
					spawnLocation = ORFEN_SPAWN_LOCATIONS[1];
				}
				else if (randomIndex < 7)
				{
					spawnLocation = ORFEN_SPAWN_LOCATIONS[2];
				}
				else
				{
					spawnLocation = ORFEN_SPAWN_LOCATIONS[3];
				}

				Npc orfen = (Npc) addSpawn(ORFEN_NPC_ID, spawnLocation, false, 0);
				GrandBossManager.getInstance().setStatus(ORFEN_NPC_ID, STATUS_ALIVE);
				spawnBoss(orfen);
				break;
			}
			case EVENT_CHECK_ORFEN_POSITION:
			{
				if ((_hasTeleported && (npc.getCurrentHp() > (npc.getMaxHp() * ORFEN_RETURN_HP_FRACTION))) || (!ZONE.isInsideZone(npc) && !_hasTeleported))
				{
					setSpawnPoint(npc, getRandom(3) + 1);
					_hasTeleported = false;
				}
				else if (_hasTeleported && !ZONE.isInsideZone(npc))
				{
					setSpawnPoint(npc, 0);
				}
				break;
			}
			case EVENT_CHECK_MINION_LOCATION:
			{
				foreach (Npc minion in Each(MINIONS))
				{
					if (!npc.isInsideRadius2D(minion, MINION_FOLLOW_RADIUS))
					{
						minion.teleToLocation(npc.getLocation());
						minion.clearAggroList();
					}
				}
				break;
			}
			case EVENT_DESPAWN_MINIONS:
			{
				foreach (Npc minion in Each(MINIONS))
				{
					if (minion != null)
					{
						minion.decayMe();
					}
				}

				MINIONS.clear();
				break;
			}
			case EVENT_SPAWN_MINION:
			{
				Npc minion = addSpawn(RAIKEL_LEOS_NPC_ID, npc.getX(), npc.getY(), npc.getZ(), 0, false, 0).asAttackable();
				minion.setIsRaidMinion(true);
				MINIONS.add(minion);
				break;
			}
		}
	}

	/**
	 * Sets the spawn location for a specific {@code Npc}.<br>
	 * This method updates the {@code Spawn} location and teleports the entity.<br>
	 * It also resets the aggro list and sets the AI to idle.
	 * @param npc The {@code Npc} instance to move.
	 * @param index The index of the spawn location in the internal array.
	 */
	public void setSpawnPoint(Npc npc, int index)
	{
		npc.asAttackable().clearAggroList();
		npc.getAI().setIntentionIdle();

		SpawnPoint spawn = npc.getSpawn();
		spawn.setLocation(ORFEN_SPAWN_LOCATIONS[index]);
		npc.teleToLocation(ORFEN_SPAWN_LOCATIONS[index], false);
	}

	/**
	 * Spawns the boss into the game world.<br>
	 * Registers the {@code GrandBoss} with the manager and plays a sound.<br>
	 * This method also spawns four minions around the boss location.<br>
	 * It starts timers to monitor both the boss and minion positions.
	 * @param npc The {@code GrandBoss} instance to spawn.
	 */
	public void spawnBoss(Npc npc)
	{
		GrandBossManager.getInstance().addBoss(npc);
		int x = npc.getX();
		int y = npc.getY();
		int z = npc.getZ();
		npc.broadcastPacket(new PlaySound(1, "BS01_A", 1, npc.getObjectId(), x, y, z));

		startScriptTimer(EVENT_CHECK_ORFEN_POSITION, CHECK_POSITION_INTERVAL_MS, npc, true);

		// Spawn minions.
		int bossX = x;
		int bossY = y;
		int bossZ = z;

		Npc minion;

		minion = addSpawn(RAIKEL_LEOS_NPC_ID, bossX + 100, bossY + 100, bossZ, 0, false, 0).asAttackable();
		minion.setIsRaidMinion(true);
		MINIONS.add(minion);

		minion = addSpawn(RAIKEL_LEOS_NPC_ID, bossX + 100, bossY - 100, bossZ, 0, false, 0).asAttackable();
		minion.setIsRaidMinion(true);
		MINIONS.add(minion);

		minion = addSpawn(RAIKEL_LEOS_NPC_ID, bossX - 100, bossY + 100, bossZ, 0, false, 0).asAttackable();
		minion.setIsRaidMinion(true);
		MINIONS.add(minion);

		minion = addSpawn(RAIKEL_LEOS_NPC_ID, bossX - 100, bossY - 100, bossZ, 0, false, 0).asAttackable();
		minion.setIsRaidMinion(true);
		MINIONS.add(minion);

		startScriptTimer(EVENT_CHECK_MINION_LOCATION, CHECK_MINION_INTERVAL_MS, npc, true);
	}

	/**
	 * Handles the reaction of the NPC when it sees a specific skill being used.<br>
	 * This method checks if the NPC should teleport to and attack the caster.<br>
	 * It triggers a voice message and casts a paralysis skill on the target.
	 * @param npc The {@code Npc} instance reacting to the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} object being used by the player.
	 * @param targets A list of {@code WorldObject} instances targeted by the skill.
	 * @param isSummon A boolean indicating if the skill was cast by a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (npc.isDead())
		{
			return;
		}

		Creature originalCaster = isSummon ? caster.getSummon() : caster;
		if ((skill.getEffectPoint() > 0) && (getRandom(SKILL_SEE_REACTION_CHANCE) == 0) && npc.isInsideRadius2D(originalCaster, TELEPORT_SKILL_MAX_RANGE))
		{
			int messageIndex = getRandom(4);
			NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npc.getId(), ORFEN_MESSAGES[messageIndex]);
			packet.addStringParameter(caster.getName());
			npc.broadcastPacket(packet);

			originalCaster.teleToLocation(npc.getLocation());
			npc.setTarget(originalCaster);
			npc.doCast(PARALYSIS.getSkill());
		}
	}

	/**
	 * Handles specific faction-based interactions between NPCs.<br>
	 * This method triggers special skills or behaviors based on which NPC calls another.<br>
	 * It checks for specific IDs to perform healing or attacking actions.
	 * @param npc The {@code Npc} that will perform the action.
	 * @param caller The {@code Npc} that initiated the call.
	 * @param attacker The {@code Player} who is currently attacking.
	 * @param isSummon A boolean indicating if the action involves a summon.
	 */
	public override void onFactionCall(Npc npc, Npc caller, Player attacker, bool isSummon)
	{
		if ((caller == null) || (npc == null) || npc.isCastingNow())
		{
			return;
		}

		int npcId = npc.getId();
		int callerId = caller.getId();
		if ((npcId == RAIKEL_LEOS_NPC_ID) && (getRandom(RAIKEL_FACTION_SKILL_CHANCE) == 0))
		{
			npc.setTarget(attacker);
			npc.doCast(BLOW.getSkill());
		}
		else if (npcId == RIBA_IREN_NPC_ID)
		{
			int healChance = 1;
			if (callerId == ORFEN_NPC_ID)
			{
				healChance = RIBA_IREN_ORFEN_HEAL_CHANCE;
			}

			if ((callerId != RIBA_IREN_NPC_ID) && (caller.getCurrentHp() < (caller.getMaxHp() / 2.0)) && (getRandom(RIBA_IREN_BASE_HEAL_CHANCE) < healChance))
			{
				npc.getAI().setIntentionIdle();
				npc.setTarget(caller);
				npc.doCast(ORFEN_HEAL.getSkill());
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * It checks health thresholds to trigger teleportation or healing skills.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt in the attack.
	 * @param isSummon Whether the attack was performed by a summoned unit.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isDead())
		{
			return;
		}

		int npcId = npc.getId();
		if (npcId == ORFEN_NPC_ID)
		{
			if (!_hasTeleported && ((npc.getCurrentHp() - damage) < (npc.getMaxHp() * ORFEN_TELEPORT_HP_FRACTION)))
			{
				_hasTeleported = true;
				setSpawnPoint(npc, 0);
			}
			else if (npc.isInsideRadius2D(attacker, TELEPORT_SKILL_MAX_RANGE) && !npc.isInsideRadius2D(attacker, TELEPORT_SKILL_MIN_RANGE) && (getRandom(ORFEN_ATTACK_TELEPORT_CHANCE) == 0))
			{
				int messageIndex = getRandom(3);
				NpcSay packet = new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npcId, ORFEN_MESSAGES[messageIndex]);
				packet.addStringParameter(attacker.getName());
				npc.broadcastPacket(packet);

				attacker.teleToLocation(npc.getLocation());
				npc.setTarget(attacker);
				npc.doCast(PARALYSIS.getSkill());
			}
		}
		else if ((npcId == RIBA_IREN_NPC_ID) && !npc.isCastingNow() && ((npc.getCurrentHp() - damage) < (npc.getMaxHp() * RIBA_IREN_HEAL_HP_FRACTION)))
		{
			npc.setTarget(attacker);
			npc.doCast(ORFEN_HEAL.getSkill());
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is killed.<br>
	 * This method updates the boss status and schedules the next respawn time.<br>
	 * It also manages quest timers and minion spawning states.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		if (npcId == ORFEN_NPC_ID)
		{
			npc.broadcastPacket(new PlaySound(1, "BS02_D", 1, npc.getObjectId(), npc.getX(), npc.getY(), npc.getZ()));
			GrandBossManager.getInstance().setStatus(ORFEN_NPC_ID, STATUS_DEAD);

			long baseIntervalMillis = GrandBossConfig.ORFEN_SPAWN_INTERVAL * MILLIS_PER_HOUR;
			long randomRangeMillis = GrandBossConfig.ORFEN_SPAWN_RANDOM * MILLIS_PER_HOUR;
			long respawnTime = baseIntervalMillis + getRandom((int) -randomRangeMillis, (int) randomRangeMillis);

			// Next respawn time.
			long nextRespawnTime = JSystem.currentTimeMillis() + respawnTime;
			LOGGER.info("Orfen will respawn at: " + TimeUtil.getDateTimeString(nextRespawnTime));

			startScriptTimer(EVENT_ORFEN_UNLOCK, respawnTime);

			// Save respawn time so that the info is maintained past reboots.
			StatSet info = GrandBossManager.getInstance().getStatSet(ORFEN_NPC_ID);
			info.set("respawn_time", nextRespawnTime);
			GrandBossManager.getInstance().setStatSet(ORFEN_NPC_ID, info);

			cancelScriptTimer(EVENT_CHECK_MINION_LOCATION, npc);
			cancelScriptTimer(EVENT_CHECK_ORFEN_POSITION, npc);
			startScriptTimer(EVENT_DESPAWN_MINIONS, MINION_DESPAWN_DELAY_MS);
			cancelScriptTimers(EVENT_SPAWN_MINION);
		}
		else if ((GrandBossManager.getInstance().getStatus(ORFEN_NPC_ID) == STATUS_ALIVE) && (npcId == RAIKEL_LEOS_NPC_ID))
		{
			MINIONS.remove(npc.asAttackable());
			startScriptTimer(EVENT_SPAWN_MINION, MINION_RESPAWN_DELAY_MS, npc);
		}
	}

	/**
	 * This method serves as the entry point for the {@code Orfen} class.<br>
	 * It initializes a new instance of the {@code Orfen} handler.
	 * @param args The command line arguments passed to the application.
	 */

}
