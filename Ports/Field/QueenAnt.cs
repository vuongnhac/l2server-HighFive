#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code QueenAnt} grand boss.<br>
 * It manages the boss lifecycle, minion healing mechanics, raid curses, and nest constraints.
 * @author BazookaRpm, Mobius
 */
internal class QueenAnt : WorldScript
{

	// Boss and minion identifiers.
	private const int QUEEN_ANT_ID = 29001;
	private const int LARVA_ID = 29002;
	private const int NURSE_ID = 29003;
	private const int GUARD_ID = 29004;
	private const int ROYAL_ID = 29005;

	// NPC identifiers array for event registration.
	private static readonly int[] MONITORED_NPC_IDS = new int[] {
		QUEEN_ANT_ID,
		LARVA_ID,
		NURSE_ID,
		GUARD_ID,
		ROYAL_ID
	};

	// Nest and spawn coordinates.
	private const int QUEEN_NEST_X = -21610;
	private const int QUEEN_NEST_Y = 181594;
	private const int QUEEN_NEST_Z = -5734;

	private const int LARVA_SPAWN_X = -21600;
	private const int LARVA_SPAWN_Y = 179482;
	private const int LARVA_SPAWN_Z = -5846;

	// Teleport destinations when the boss spawns.
	private static readonly Location TELEPORT_LOCATION_ONE = new Location(-19480, 187344, -5600);
	private static readonly Location TELEPORT_LOCATION_TWO = new Location(-17928, 180912, -5520);
	private static readonly Location TELEPORT_LOCATION_THREE = new Location(-23808, 182368, -5600);

	// Boss status flags.
	private const byte STATUS_ALIVE = 0;
	private const byte STATUS_DEAD = 1;

	// Timed event identifiers.
	private const string EVENT_HEAL = "heal";
	private const string EVENT_ACTION = "action";
	private const string EVENT_QUEEN_UNLOCK = "queen_unlock";
	private const string EVENT_DISTANCE_CHECK = "DISTANCE_CHECK";
	private const string EVENT_GUARD_CHECK = "GUARD_CHECK";

	// Timers and behavior thresholds.
	private const int HEAL_INTERVAL_MILLIS = 1000;
	private const int ACTION_INTERVAL_MILLIS = 10000;
	private const int DISTANCE_CHECK_INTERVAL_MILLIS = 5000;
	private const int GUARD_CHECK_INTERVAL_MILLIS = 10000;
	private const int RAID_CURSE_LEVEL_DIFFERENCE = 8;
	private const int RAID_CURSE_CAST_TIME_MILLIS = 300;

	// Respawn related constants.
	private const long MILLIS_PER_HOUR = 3600000L;
	private const int ROYAL_RESPAWN_SECONDS = 360;
	private const int NURSE_RESPAWN_DELAY_MILLIS = 10000;

	// Skill holders.
	private static readonly SkillHolder NURSE_HEAL_SKILL_ONE = new SkillHolder(4020, 1);
	private static readonly SkillHolder NURSE_HEAL_SKILL_TWO = new SkillHolder(4024, 1);

	// Sound identifiers.
	private const string SOUND_SPAWN = "BS01_A";
	private const string SOUND_DEATH = "BS02_D";

	// Database field keys.
	private const string VAR_RESPAWN_TIME = "respawn_time";
	private const string VAR_HEADING = "heading";
	private const string VAR_CURRENT_HP = "currentHP";
	private const string VAR_CURRENT_MP = "currentMP";

	// Boss zone.
	private BossZone _queenNestZone;

	// Runtime references.
	private Npc _queenInstance;
	private Npc _larvaInstance;
	private readonly Set<Npc> _activeNurses = new();

	/**
	 * Private constructor for the {@code QueenAnt} class.<br>
	 * This constructor initializes the boss state and handles spawning logic.<br>
	 * It checks if the boss is alive or needs to be respawned based on its status.
	 */
	private QueenAnt()
	{
		addSpawnId(MONITORED_NPC_IDS);
		addKillId(MONITORED_NPC_IDS);
		addAggroRangeEnterId(MONITORED_NPC_IDS);
		addFactionCallId(NURSE_ID);

		_queenNestZone = ZoneManager.getInstance().getZoneById<BossZone>(12012);

		GrandBossManager bossManager = GrandBossManager.getInstance();
		StatSet bossInfo = bossManager.getStatSet(QUEEN_ANT_ID);
		int currentStatus = bossManager.getStatus(QUEEN_ANT_ID);

		if (currentStatus == STATUS_DEAD)
		{
			long respawnTime = bossInfo.getLong(VAR_RESPAWN_TIME);
			long remainingDelay = respawnTime - JSystem.currentTimeMillis();
			if (remainingDelay > 0)
			{
				startScriptTimer(EVENT_QUEEN_UNLOCK, remainingDelay);
			}
			else
			{
				Npc queen = (Npc) addSpawn(QUEEN_ANT_ID, QUEEN_NEST_X, QUEEN_NEST_Y, QUEEN_NEST_Z, 0, false, 0);
				bossManager.setStatus(QUEEN_ANT_ID, STATUS_ALIVE);
				spawnBoss(queen);
			}
		}
		else
		{
			int heading = bossInfo.getInt(VAR_HEADING);
			double storedHp = bossInfo.getDouble(VAR_CURRENT_HP);
			double storedMp = bossInfo.getDouble(VAR_CURRENT_MP);

			int locX = bossInfo.getInt("loc_x");
			int locY = bossInfo.getInt("loc_y");
			int locZ = bossInfo.getInt("loc_z");
			if (!_queenNestZone.isInsideZone(locX, locY, locZ))
			{
				locX = QUEEN_NEST_X;
				locY = QUEEN_NEST_Y;
				locZ = QUEEN_NEST_Z;
			}

			Npc queen = (Npc) addSpawn(QUEEN_ANT_ID, locX, locY, locZ, heading, false, 0);
			queen.setCurrentHpMp(storedHp, storedMp);
			spawnBoss(queen);
		}
	}

	/**
	 * Handles specific events for the Queen Ant boss logic.<br>
	 * This method processes healing actions, social behaviors, and distance checks.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} instance involved in the timer.
	 * @param player The {@code Player} instance involved in the timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case EVENT_HEAL:
			{
				bool larvaNeedsHeal = (_larvaInstance != null) && (_larvaInstance.getCurrentHp() < _larvaInstance.getMaxHp());
				bool queenNeedsHeal = (_queenInstance != null) && (_queenInstance.getCurrentHp() < _queenInstance.getMaxHp());

				foreach (Npc nurse in Each(_activeNurses))
				{
					if ((nurse == null) || nurse.isDead() || nurse.isCastingNow())
					{
						continue;
					}

					bool nurseNotCasting = nurse.getAI().getIntention() != Intention.CAST;
					WorldObject nurseTarget = nurse.getTarget();

					// The queen comes first, her nurses only tend the larva when she is at full health.
					if (queenNeedsHeal && (nurse.getLeader() != _larvaInstance))
					{
						if ((_queenInstance != null) && ((nurseTarget != _queenInstance) || nurseNotCasting))
						{
							nurse.setTarget(_queenInstance);

							Skill healSkill = NURSE_HEAL_SKILL_ONE.getSkill();
							if (healSkill != null)
							{
								nurse.doCast(healSkill);
							}
						}
						continue;
					}

					if (larvaNeedsHeal)
					{
						if ((nurseTarget != _larvaInstance) || nurseNotCasting)
						{
							nurse.setTarget(_larvaInstance);

							Skill healSkill = getRandomBoolean() ? NURSE_HEAL_SKILL_ONE.getSkill() : NURSE_HEAL_SKILL_TWO.getSkill();
							if (healSkill != null)
							{
								nurse.doCast(healSkill);
							}
						}
						continue;
					}

					if (nurseNotCasting && (nurseTarget != null))
					{
						nurse.setTarget(null);
					}
				}
				break;
			}
			case EVENT_ACTION:
			{
				if ((npc != null) && (getRandom(3) == 0))
				{
					if (getRandom(2) == 0)
					{
						npc.broadcastSocialAction(3);
					}
					else
					{
						npc.broadcastSocialAction(4);
					}
				}
				break;
			}
			case EVENT_QUEEN_UNLOCK:
			{
				Npc queen = (Npc) addSpawn(QUEEN_ANT_ID, QUEEN_NEST_X, QUEEN_NEST_Y, QUEEN_NEST_Z, 0, false, 0);
				GrandBossManager.getInstance().setStatus(QUEEN_ANT_ID, STATUS_ALIVE);
				spawnBoss(queen);
				break;
			}
			case EVENT_DISTANCE_CHECK:
			{
				if ((_queenInstance == null) || _queenInstance.isDead())
				{
					cancelScriptTimers(EVENT_DISTANCE_CHECK);
				}
				else if ((_queenNestZone != null) && !_queenNestZone.isInsideZone(_queenInstance))
				{
					_queenInstance.clearAggroList();
					_queenInstance.getAI().setIntentionMoveTo(new Location(QUEEN_NEST_X, QUEEN_NEST_Y, QUEEN_NEST_Z));
				}
				break;
			}
			case EVENT_GUARD_CHECK:
			{
				if ((npc == null) || npc.isDead())
				{
					cancelScriptTimer(EVENT_GUARD_CHECK, npc);
				}
				else if ((_queenNestZone != null) && !_queenNestZone.isInsideZone(npc) && (npc.getSpawn() != null))
				{
					// A Guard Ant that left the nest returns to its spawn point and forgets its targets.
					npc.asMonster().clearAggroList();
					npc.teleToLocation(npc.getSpawn(), false);
				}
				break;
			}
		}
	}

	/**
	 * Initializes and spawns a new {@code GrandBoss} instance.<br>
	 * This method registers the boss with the manager and sets up initial script timers.<br>
	 * It also handles player teleportation logic and spawns the initial larva.
	 * @param boss The {@code GrandBoss} entity to be spawned.
	 */
	private void spawnBoss(Npc boss)
	{
		GrandBossManager.getInstance().addBoss(boss);

		if (_queenNestZone != null)
		{
			int initialRoll = getRandom(100);
			if (initialRoll < 33)
			{
				_queenNestZone.movePlayersTo(TELEPORT_LOCATION_ONE);
			}
			else if (getRandom(100) < 50)
			{
				_queenNestZone.movePlayersTo(TELEPORT_LOCATION_TWO);
			}
			else
			{
				_queenNestZone.movePlayersTo(TELEPORT_LOCATION_THREE);
			}
		}

		GrandBossManager.getInstance().addBoss(boss);

		startScriptTimer(EVENT_ACTION, ACTION_INTERVAL_MILLIS, boss, true);
		startScriptTimer(EVENT_HEAL, HEAL_INTERVAL_MILLIS, true);

		boss.broadcastPacket(new PlaySound(1, SOUND_SPAWN, 1, boss.getObjectId(), boss.getX(), boss.getY(), boss.getZ()));

		_queenInstance = boss;
		_larvaInstance = addSpawn(LARVA_ID, LARVA_SPAWN_X, LARVA_SPAWN_Y, LARVA_SPAWN_Z, getRandom(360), false, 0).asMonster();
	}

	/**
	 * Handles the initial setup for an {@code Npc} when it enters the world.<br>
	 * This method configures specific behaviors based on the NPC's unique ID.<br>
	 * It sets properties like immobilization, undying status, and raid minion flags.<br>
	 * It also triggers minion spawning or timer initialization for specific boss types.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		Npc monster = npc.asMonster();

		switch (npc.getId())
		{
			case LARVA_ID:
			{
				monster.setImmobilized(true);
				monster.setUndying(true);
				monster.setIsRaidMinion(true);
				break;
			}
			case NURSE_ID:
			{
				monster.disableCoreAI(true);
				monster.setIsRaidMinion(true);
				_activeNurses.add(monster);
				break;
			}
			case ROYAL_ID:
			{
				monster.setIsRaidMinion(true);
				break;
			}
			case GUARD_ID:
			{
				monster.setIsRaidMinion(true);
				startScriptTimer(EVENT_GUARD_CHECK, GUARD_CHECK_INTERVAL_MILLIS, npc, true);
				break;
			}
			case QUEEN_ANT_ID:
			{
				startScriptTimer(EVENT_DISTANCE_CHECK, DISTANCE_CHECK_INTERVAL_MILLIS, npc, true);
				break;
			}
		}
	}

	/**
	 * Handles logic when an {@code Npc} receives a faction call.<br>
	 * This method checks if the caller needs healing and triggers a skill if applicable.
	 * @param npc The {@code Npc} receiving the call.
	 * @param caller The {@code Npc} making the call.
	 * @param attacker The {@code Player} who initiated the attack.
	 * @param isSummon A boolean indicating if the action was a summon.
	 */
	public override void onFactionCall(Npc npc, Npc caller, Player attacker, bool isSummon)
	{
		if ((caller == null) || (npc == null))
		{
			return;
		}

		// Nurses only tend the queen and her larva.
		int callerId = caller.getId();
		if ((callerId != QUEEN_ANT_ID) && (callerId != LARVA_ID))
		{
			return;
		}

		if (!npc.isCastingNow() && (npc.getAI().getIntention() != Intention.CAST) && (caller.getCurrentHp() < caller.getMaxHp()))
		{
			npc.setTarget(caller);

			Skill healSkill = NURSE_HEAL_SKILL_ONE.getSkill();
			if (healSkill != null)
			{
				npc.asAttackable().doCast(healSkill);
			}
		}
	}

	/**
	 * Handles logic when an entity enters the {@code Npc} aggro range.<br>
	 * This method checks if a raid curse should be applied based on level differences.<br>
	 * It also handles specific logic for mages and summoned pets.
	 * @param npc The {@code Npc} that is being attacked.
	 * @param player The {@code Player} who triggered the aggro.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (npc == null)
		{
			return;
		}

		if (player.isGM() && player.isInvisible())
		{
			return;
		}

		bool attackerIsMage;
		Creature attackerCharacter;

		if (isSummon)
		{
			attackerIsMage = false;
			attackerCharacter = player.getSummon();
		}
		else
		{
			attackerIsMage = player.isMageClass();
			attackerCharacter = player;
		}

		if (attackerCharacter == null)
		{
			return;
		}

		if (!NpcConfig.RAID_DISABLE_CURSE && ((attackerCharacter.getLevel() - npc.getLevel()) > RAID_CURSE_LEVEL_DIFFERENCE))
		{
			Skill curse = null;

			if (attackerIsMage)
			{
				if (!attackerCharacter.isMuted() && (getRandom(4) == 0))
				{
					curse = SkillData.getInstance().getSkill(4215, 1);
				}
			}
			else if (!attackerCharacter.isParalyzed() && (getRandom(4) == 0))
			{
				curse = SkillData.getInstance().getSkill(4515, 1);
			}

			if (curse != null)
			{
				npc.broadcastPacket(new MagicSkillUse(npc, attackerCharacter, curse.getId(), curse.getLevel(), RAID_CURSE_CAST_TIME_MILLIS, 0));
				curse.applyEffects(npc, attackerCharacter);
			}

			npc.asAttackable().stopHating(attackerCharacter);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is killed.<br>
	 * This method manages respawn timers and cleans up active instances for specific boss entities.<br>
	 * It also handles minion death logic for royal and nurse types.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon A boolean indicating if the kill was a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		if (npcId == QUEEN_ANT_ID)
		{
			npc.broadcastPacket(new PlaySound(1, SOUND_DEATH, 1, npc.getObjectId(), npc.getX(), npc.getY(), npc.getZ()));
			GrandBossManager.getInstance().setStatus(QUEEN_ANT_ID, STATUS_DEAD);

			long baseIntervalMillis = GrandBossConfig.QUEEN_ANT_SPAWN_INTERVAL * MILLIS_PER_HOUR;
			long randomRangeMillis = GrandBossConfig.QUEEN_ANT_SPAWN_RANDOM * MILLIS_PER_HOUR;
			long respawnDelay = baseIntervalMillis + getRandom((int) -randomRangeMillis, (int) randomRangeMillis);

			long nextRespawnTime = JSystem.currentTimeMillis() + respawnDelay;
			LOGGER.info("Queen Ant will respawn at: " + TimeUtil.getDateTimeString(nextRespawnTime));

			startScriptTimer(EVENT_QUEEN_UNLOCK, respawnDelay);
			cancelScriptTimer(EVENT_ACTION, npc);
			cancelScriptTimer(EVENT_HEAL);

			StatSet bossInfo = GrandBossManager.getInstance().getStatSet(QUEEN_ANT_ID);
			bossInfo.set(VAR_RESPAWN_TIME, nextRespawnTime);
			GrandBossManager.getInstance().setStatSet(QUEEN_ANT_ID, bossInfo);

			_activeNurses.clear();

			if (_larvaInstance != null)
			{
				_larvaInstance.deleteMe();
			}

			_larvaInstance = null;
			_queenInstance = null;

			cancelScriptTimers(EVENT_DISTANCE_CHECK);
		}
		else if ((_queenInstance != null) && !_queenInstance.isDead())
		{
			if (npcId == ROYAL_ID)
			{
				Npc royal = npc.asMonster();
				Npc leader = royal.getLeader();
				if (leader != null)
				{
					int respawnDelay = ROYAL_RESPAWN_SECONDS * 1000;
					leader.getMinionList().onMinionDie(royal, respawnDelay);
				}
			}
			else if (npcId == NURSE_ID)
			{
				Npc nurse = npc.asMonster();
				_activeNurses.remove(nurse);

				Npc leader = nurse.getLeader();
				if (leader != null)
				{
					leader.getMinionList().onMinionDie(nurse, NURSE_RESPAWN_DELAY_MILLIS);
				}
			}
		}
	}

	/**
	 * This is the entry point for the {@code QueenAnt} class.<br>
	 * It initializes a new instance of the boss AI handler.
	 * @param args The command line arguments passed to the application.
	 */

}
