#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the logic and behavior for the {@code AnomicFoundry} zone.<br>
 * This class handles specific script mechanics related to this area in the Hellbound region.
 * @author GKR, Mobius
 */
internal class AnomicFoundry : WorldScript
{
	// NPCs
	private int LABORER = 22396;
	private int FOREMAN = 22397;
	private const int LESSER_EVIL = 22398;
	private const int GREATER_EVIL = 22399;
	private int OVERSEER_WIZARD = 22403;

	// Misc
	private readonly Map<int, int> _atkIndex = new();

	// npcId, x, y, z, heading, max count
	private int[][] SPAWNS = new int[][] {
		// @formatter:off
		new int[] {LESSER_EVIL, 27883, 248613, -3209, -13248, 5},
		new int[] {LESSER_EVIL, 26142, 246442, -3216, 7064, 5},
		new int[] {LESSER_EVIL, 27335, 246217, -3668, -7992, 5},
		new int[] {LESSER_EVIL, 28486, 245913, -3698, 0, 10},
		new int[] {GREATER_EVIL, 28684, 244118, -3700, -22560, 10},
		// @formatter:on
	};

	private int respawnTime = 60000;
	private const int respawnMin = 20000;
	private const int respawnMax = 300000;

	private readonly int[] _spawned = new int[] {
		0,
		0,
		0,
		0,
		0
	};

	/**
	 * Initializes the {@code AnomicFoundry} script.<br>
	 * This constructor registers all necessary event IDs for NPCs.<br>
	 * It also starts the initial quest timer for spawning.
	 */
	public AnomicFoundry()
	{
		addAggroRangeEnterId(LABORER);
		addAttackId(LABORER);
		addKillId(LABORER, LESSER_EVIL, GREATER_EVIL);
		addSpawnId(LABORER, LESSER_EVIL, GREATER_EVIL);
		addTeleportId(LABORER, LESSER_EVIL, GREATER_EVIL);
		startScriptTimer("make_spawn_1", respawnTime);
	}

	/**
	 * Handles specific script events for the Anomic Foundry area.<br>
	 * This method manages spawning logic and NPC behaviors based on triggered events.
	 * @param event The name of the timer that fired.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("make_spawn_1"))
		{
			if (HellboundEngine.getInstance().getLevel() >= 10)
			{
				int idx = getRandom(3);
				if (_spawned[idx] < SPAWNS[idx][5])
				{
					addSpawn(SPAWNS[idx][0], SPAWNS[idx][1], SPAWNS[idx][2], SPAWNS[idx][3], SPAWNS[idx][4], false, 0, false);
					respawnTime += 10000;
				}

				startScriptTimer("make_spawn_1", respawnTime);
			}
		}
		else if (@event.equalsIgnoreCase("make_spawn_2"))
		{
			if (_spawned[4] < SPAWNS[4][5])
			{
				addSpawn(SPAWNS[4][0], SPAWNS[4][1], SPAWNS[4][2], SPAWNS[4][3], SPAWNS[4][4], false, 0, false);
			}
		}
		else if (@event.equalsIgnoreCase("return_laborer"))
		{
			if ((npc != null) && !npc.isDead())
			{
				npc.asAttackable().returnHome();
			}
		}
		else if (@event.equalsIgnoreCase("reset_respawn_time"))
		{
			respawnTime = 60000;
		}
	}

	/**
	 * This method is called when an {@code Npc} enters the aggro range of a {@code Player}.<br>
	 * It has a small chance to trigger a request for help from other NPCs.
	 * @param npc The {@code Npc} that entered the aggro range.
	 * @param player The {@code Player} who triggered the aggro.
	 * @param isSummon Indicates if the action was initiated by a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (getRandom(10000) < 2000)
		{
			requestHelp(npc, player, 500, FOREMAN);
			requestHelp(npc, player, 500, LESSER_EVIL);
			requestHelp(npc, player, 500, GREATER_EVIL);
			requestHelp(npc, player, 500, OVERSEER_WIZARD);
		}
	}

	/**
	 * Handles logic when an {@code Npc} attacks a {@code Player}.<br>
	 * It triggers quest timers and manages enemy reinforcements.
	 * @param npc The {@code Npc} performing the attack.
	 * @param attacker The {@code Player} being attacked.
	 * @param damage The amount of damage dealt.
	 * @param isSummon Whether the attack comes from a summoned entity.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		int objectId = npc.getObjectId();
		int atkIndex = _atkIndex.getOrDefault(objectId, 0);
		if (atkIndex == 0)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.ENEMY_INVASION_HURRY_UP);
			startScriptTimer("return_laborer", 60000, npc);
			if (respawnTime > respawnMin)
			{
				respawnTime -= 5000;
			}
			else if ((respawnTime <= respawnMin) && (!hasScriptTimer("reset_respawn_time")))
			{
				startScriptTimer("reset_respawn_time", 600000);
			}
		}

		if (getRandom(10000) < 2000)
		{
			atkIndex++;
			_atkIndex.put(objectId, atkIndex);
			requestHelp(npc, attacker, 1000 * atkIndex, FOREMAN);
			requestHelp(npc, attacker, 1000 * atkIndex, LESSER_EVIL);
			requestHelp(npc, attacker, 1000 * atkIndex, GREATER_EVIL);
			requestHelp(npc, attacker, 1000 * atkIndex, OVERSEER_WIZARD);
			if (getRandom(10) < 1)
			{
				npc.getAI().setIntentionMoveTo(new Location((npc.getX() + getRandom(-800, 800)), (npc.getY() + getRandom(-800, 800)), npc.getZ(), npc.getHeading()));
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It updates the spawn count and handles specific logic for laborers.<br>
	 * If the {@code npc} is a laborer, it may trigger a dialogue and increase respawn times.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (getSpawnGroup(npc) >= 0)
		{
			_spawned[getSpawnGroup(npc)]--;
			SpawnTable.getInstance().removeSpawn(npc.getSpawn());
		}
		else if (npc.getId() == LABORER)
		{
			if (getRandom(10000) < 8000)
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.PROCESS_SHOULDN_T_BE_DELAYED_BECAUSE_OF_ME);
				if (respawnTime < respawnMax)
				{
					respawnTime += 10000;
				}
				else if ((respawnTime >= respawnMax) && (!hasScriptTimer("reset_respawn_time")))
				{
					startScriptTimer("reset_respawn_time", 600000);
				}
			}

			_atkIndex.remove(npc.getObjectId());
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It registers the spawn in the {@code SpawnTable}.<br>
	 * It updates the count of spawned NPCs for their specific group.<br>
	 * If the NPC is a {@code LABORER}, it disables random walking.
	 * @param npc The {@code Npc} instance that just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		SpawnTable.getInstance().addSpawn(npc.getSpawn());
		if (getSpawnGroup(npc) >= 0)
		{
			_spawned[getSpawnGroup(npc)]++;
		}

		if (npc.getId() == LABORER)
		{
			npc.setRandomWalking(false);
		}
	}

	/**
	 * Handles logic when an {@code Npc} is teleported.<br>
	 * Updates the spawn count for specific groups.<br>
	 * Removes the current spawn from the {@code SpawnTable}.<br>
	 * Schedules a despawn for the {@code Npc}.
	 * @param npc The {@code Npc} that was teleported.
	 */
	public override void onTeleport(Npc npc)
	{
		int spawnGroup = getSpawnGroup(npc);
		if ((spawnGroup >= 0) && (spawnGroup <= 2))
		{
			_spawned[spawnGroup]--;
			SpawnTable.getInstance().removeSpawn(npc.getSpawn());
			npc.scheduleDespawn(100);
			if (_spawned[3] < SPAWNS[3][5])
			{
				addSpawn(SPAWNS[3][0], SPAWNS[3][1], SPAWNS[3][2], SPAWNS[3][3], SPAWNS[3][4], false, 0, false);
			}
		}
		else if (spawnGroup == 3)
		{
			startScriptTimer("make_spawn_2", respawnTime * 2);
			_spawned[3]--;
			SpawnTable.getInstance().removeSpawn(npc.getSpawn());
			npc.scheduleDespawn(100);
		}
	}

	/**
	 * Determines which spawn group an {@code Npc} belongs to.<br>
	 * It checks the {@code Npc} ID and its current coordinates against the {@code SPAWNS} array.
	 * @param npc The {@code Npc} to check for a spawn group.
	 * @return The index of the spawn group, or -1 if no match is found.
	 */
	private int getSpawnGroup(Npc npc)
	{
		int coordX = npc.getSpawn().getX();
		int coordY = npc.getSpawn().getY();
		int npcId = npc.getId();
		for (int i = 0; i < 5; i++)
		{
			if ((SPAWNS[i][0] == npcId) && (SPAWNS[i][1] == coordX) && (SPAWNS[i][2] == coordY))
			{
				return i;
			}
		}

		return -1;
	}

	// Zoey76: TODO: This should be done with onFactionCall(..)
	/**
	 * This method handles requests for help from an {@code Npc}.<br>
	 * It identifies nearby monsters based on the provided {@code helperId}.<br>
	 * These monsters will then target the {@code agressor} to assist the requester.
	 * @param requester The {@code Npc} asking for assistance.
	 * @param agressor The {@code Player} who is attacking the requester.
	 * @param range The distance used to check for nearby helpers.
	 * @param helperId The ID used to find specific spawn groups.
	 */
	private void requestHelp(Npc requester, Player agressor, int range, int helperId)
	{
		foreach (SpawnPoint spawn in Each(SpawnTable.getInstance().getSpawns(helperId)))
		{
			Npc lastSpawn = spawn.getLastSpawn();
			if (lastSpawn == null)
			{
				continue;
			}

			Npc monster = lastSpawn.asMonster();
			if ((monster != null) && (agressor != null) && !monster.isDead() && monster.isInsideRadius3D(requester, range) && !agressor.isDead())
			{
				monster.addDamageHate(agressor, 0, 1000);
			}
		}
	}
}
