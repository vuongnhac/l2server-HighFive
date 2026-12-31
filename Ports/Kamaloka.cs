#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

internal class Kamaloka : InstanceScript
{
	/*
	 * Reset time for all kamaloka Default: 6:30AM on server time
	 */
	private const int RESET_HOUR = 6;
	private const int RESET_MIN = 30;

	/*
	 * Maximum level difference between players level and kamaloka level Default: 5
	 */
	private const int MAX_LEVEL_DIFFERENCE = 5;

	/*
	 * If true shaman in the first room will have same npcId as other mobs, making radar useless Default: true (but not retail like)
	 */
	private const bool STEALTH_SHAMAN = true;

	// Template IDs for Kamaloka
	// @formatter:off
	private static readonly int[] TEMPLATE_IDS = new int[] {
		57, 58, 73, 60, 61, 74, 63, 64, 75, 66, 67, 76, 69, 70, 77, 72, 78, 79, 134
	};

	// Level of the Kamaloka
	private static readonly int[] LEVEL = new int[] {
		23, 26, 29, 33, 36, 39, 43, 46, 49, 53, 56, 59, 63, 66, 69, 73, 78, 81, 83
	};

	// Duration of the instance, minutes
	private static readonly int[] DURATION = new int[] {
		30, 30, 45, 30, 30, 45, 30, 30, 45, 30, 30, 45, 30, 30, 45, 30, 45, 45, 45
	};

	// Maximum party size for the instance
	private static readonly int[] MAX_PARTY_SIZE = new int[] {
		6, 6, 9, 6, 6, 9, 6, 6, 9, 6, 6, 9, 6, 6, 9, 6, 9, 9, 9
	};

	/**
	 * List of buffs NOT removed on enter from player and pet<br>
	 * On retail only newbie guide buffs not removed<br>
	 * CAUTION: array must be sorted in ascension order!
	 */
	protected static readonly int[] BUFFS_WHITELIST = new int[] {
		4322, 4323, 4324, 4325, 4326, 4327, 4328, 4329, 4330, 4331, 5632, 5637, 5950
	};

	// Teleport points into instances x, y, z
	private static readonly Location[] TELEPORTS = new Location[] {
		new Location(-88429, -220629, -7903),
		new Location(-82464, -219532, -7899),
		new Location(-10700, -174882, -10936), // -76280, -185540, -10936
		new Location(-89683, -213573, -8106),
		new Location(-81413, -213568, -8104),
		new Location(-10700, -174882, -10936), // -76280, -174905, -10936
		new Location(-89759, -206143, -8120),
		new Location(-81415, -206078, -8107),
		new Location(-10700, -174882, -10936),
		new Location(-56999, -219856, -8117),
		new Location(-48794, -220261, -8075),
		new Location(-10700, -174882, -10936),
		new Location(-56940, -212939, -8072),
		new Location(-55566, -206139, -8120),
		new Location(-10700, -174882, -10936),
		new Location(-49805, -206139, -8117),
		new Location(-10700, -174882, -10936),
		new Location(-10700, -174882, -10936),
		new Location(22003, -174886, -10900),
	};

	// Respawn delay for the mobs in the first room, seconds Default: 25
	private const int FIRST_ROOM_RESPAWN_DELAY = 25;

	/**
	 * First room information, null if room not spawned.<br>
	 * Skill is casted on the boss when shaman is defeated and mobs respawn stopped<br>
	 * Default: 5699 (decrease pdef)<br>
	 * shaman npcId, minions npcId, skillId, skillLevel
	 */
	private static readonly int[][] FIRST_ROOM = new int[][] {
		null, null, new int[] {22485, 22486, 5699, 1},
		null, null, new int[] {22488, 22489, 5699, 2},
		null, null, new int[] {22491, 22492, 5699, 3},
		null, null, new int[] {22494, 22495, 5699, 4},
		null, null, new int[] {22497, 22498, 5699, 5},
		null, new int[] {22500 ,22501, 5699, 6}, new int[] {22503, 22504, 5699, 7}, new int[] {25706, 25707, 5699, 7}
	};

	/*
	 * First room spawns, null if room not spawned x, y, z
	 */
	private static readonly int[][][] FIRST_ROOM_SPAWNS = new int[][][] {
		null, null, new int[][] {
			new int[] {-12381, -174973, -10955},
			new int[] {-12413, -174905, -10955},
			new int[] {-12377, -174838, -10953},
			new int[] {-12316, -174903, -10953},
			new int[] {-12326, -174786, -10953},
			new int[] {-12330, -175024, -10953},
			new int[] {-12211, -174900, -10955},
			new int[] {-12238, -174849, -10953},
			new int[] {-12233, -174954, -10953}},
		null, null, new int[][] {
			new int[] {-12381, -174973, -10955},
			new int[] {-12413, -174905, -10955},
			new int[] {-12377, -174838, -10953},
			new int[] {-12316, -174903, -10953},
			new int[] {-12326, -174786, -10953},
			new int[] {-12330, -175024, -10953},
			new int[] {-12211, -174900, -10955},
			new int[] {-12238, -174849, -10953},
			new int[] {-12233, -174954, -10953}},
		null, null, new int[][] {
			new int[] {-12381, -174973, -10955},
			new int[] {-12413, -174905, -10955},
			new int[] {-12377, -174838, -10953},
			new int[] {-12316, -174903, -10953},
			new int[] {-12326, -174786, -10953},
			new int[] {-12330, -175024, -10953},
			new int[] {-12211, -174900, -10955},
			new int[] {-12238, -174849, -10953},
			new int[] {-12233, -174954, -10953}},
		null, null, new int[][] {
			new int[] {-12381, -174973, -10955},
			new int[] {-12413, -174905, -10955},
			new int[] {-12377, -174838, -10953},
			new int[] {-12316, -174903, -10953},
			new int[] {-12326, -174786, -10953},
			new int[] {-12330, -175024, -10953},
			new int[] {-12211, -174900, -10955},
			new int[] {-12238, -174849, -10953},
			new int[] {-12233, -174954, -10953}},
		null, null, new int[][] {
			new int[] {-12381, -174973, -10955},
			new int[] {-12413, -174905, -10955},
			new int[] {-12377, -174838, -10953},
			new int[] {-12316, -174903, -10953},
			new int[] {-12326, -174786, -10953},
			new int[] {-12330, -175024, -10953},
			new int[] {-12211, -174900, -10955},
			new int[] {-12238, -174849, -10953},
			new int[] {-12233, -174954, -10953}},
		null, new int[][] {
			new int[] {-12381, -174973, -10955},
			new int[] {-12413, -174905, -10955},
			new int[] {-12377, -174838, -10953},
			new int[] {-12316, -174903, -10953},
			new int[] {-12326, -174786, -10953},
			new int[] {-12330, -175024, -10953},
			new int[] {-12211, -174900, -10955},
			new int[] {-12238, -174849, -10953},
			new int[] {-12233, -174954, -10953}},
			new int[][] {
			new int[] {-12381, -174973, -10955},
			new int[] {-12413, -174905, -10955},
			new int[] {-12377, -174838, -10953},
			new int[] {-12316, -174903, -10953},
			new int[] {-12326, -174786, -10953},
			new int[] {-12330, -175024, -10953},
			new int[] {-12211, -174900, -10955},
			new int[] {-12238, -174849, -10953},
			new int[] {-12233, -174954, -10953}},
			new int[][] {
			new int[] {20409, -174827, -10912},
			new int[] {20409, -174947, -10912},
			new int[] {20494, -174887, -10912},
			new int[] {20494, -174767, -10912},
			new int[] {20614, -174887, -10912},
			new int[] {20579, -174827, -10912},
			new int[] {20579, -174947, -10912},
			new int[] {20494, -175007, -10912},
			new int[] {20374, -174887, -10912}}
	};

	/*
	 * Second room information, null if room not spawned Skill is casted on the boss when all mobs are defeated Default: 5700 (decrease mdef) npcId, skillId, skillLevel
	 */
	private static readonly int[][] SECOND_ROOM = new int[][] {
		null, null, new int[] {22487, 5700, 1},
		null, null, new int[] {22490, 5700, 2},
		null, null, new int[] {22493, 5700, 3},
		null, null, new int[] {22496, 5700, 4},
		null, null, new int[] {22499, 5700, 5},
		null, new int[] {22502, 5700, 6}, new int[] {22505, 5700, 7}, new int[] {25708, 5700, 7}
	};

	/*
	 * Spawns for second room, null if room not spawned x, y, z
	 */
	private static readonly int[][][] SECOND_ROOM_SPAWNS = new int[][][] {
		null, null, new int[][] {
			new int[] {-14547, -174901, -10690},
			new int[] {-14543, -175030, -10690},
			new int[] {-14668, -174900, -10690},
			new int[] {-14538, -174774, -10690},
			new int[] {-14410, -174904, -10690}},
		null, null, new int[][] {
			new int[] {-14547, -174901, -10690},
			new int[] {-14543, -175030, -10690},
			new int[] {-14668, -174900, -10690},
			new int[] {-14538, -174774, -10690},
			new int[] {-14410, -174904, -10690}},
		null, null, new int[][] {
			new int[] {-14547, -174901, -10690},
			new int[] {-14543, -175030, -10690},
			new int[] {-14668, -174900, -10690},
			new int[] {-14538, -174774, -10690},
			new int[] {-14410, -174904, -10690}},
		null, null, new int[][] {
			new int[] {-14547, -174901, -10690},
			new int[] {-14543, -175030, -10690},
			new int[] {-14668, -174900, -10690},
			new int[] {-14538, -174774, -10690},
			new int[] {-14410, -174904, -10690}},
		null, null, new int[][] {
			new int[] {-14547, -174901, -10690},
			new int[] {-14543, -175030, -10690},
			new int[] {-14668, -174900, -10690},
			new int[] {-14538, -174774, -10690},
			new int[] {-14410, -174904, -10690}},
		null, new int[][] {
			new int[] {-14547, -174901, -10690},
			new int[] {-14543, -175030, -10690},
			new int[] {-14668, -174900, -10690},
			new int[] {-14538, -174774, -10690},
			new int[] {-14410, -174904, -10690}},
			new int[][] {
			new int[] {-14547, -174901, -10690},
			new int[] {-14543, -175030, -10690},
			new int[] {-14668, -174900, -10690},
			new int[] {-14538, -174774, -10690},
			new int[] {-14410, -174904, -10690}},
			new int[][] {
			new int[] {18175, -174991, -10653},
			new int[] {18070, -174890, -10655},
			new int[] {18157, -174886, -10655},
			new int[] {18249, -174885, -10653},
			new int[] {18144, -174821, -10648}}
	};

	// Cast the miniboss's info skill on the boss when the miniboss is defeated using the provided NPC ID, coordinates, skill ID, and skill level.
	/*
	 * Miniboss information, null if miniboss not spawned Skill is casted on the boss when miniboss is defeated Default: 5701 (decrease patk) npcId, x, y, z, skillId, skillLevel
	 */
	private static readonly int[][] MINIBOSS = new int[][] {
		null, null, new int[] {25616, -16874, -174900, -10427, 5701, 1},
		null, null, new int[] {25617, -16874, -174900, -10427, 5701, 2},
		null, null, new int[] {25618, -16874, -174900, -10427, 5701, 3},
		null, null, new int[] {25619, -16874, -174900, -10427, 5701, 4},
		null, null, new int[] {25620, -16874, -174900, -10427, 5701, 5},
		null, new int[] {25621, -16874, -174900, -10427, 5701, 6}, new int[] {25622, -16874, -174900, -10427, 5701, 7}, new int[] {25709, 15828, -174885, -10384, 5701, 7}
	};

	/*
	 * Bosses of the kamaloka Instance ends when boss is defeated npcId, x, y, z
	 */
	private static readonly int[][] BOSS = new int[][] {
		new int[] {18554, -88998, -220077, -7892},
		new int[] {18555, -81891, -220078, -7893},
		new int[] {29129, -20659, -174903, -9983},
		new int[] {18558, -89183, -213564, -8100},
		new int[] {18559, -81937, -213566, -8100},
		new int[] {29132, -20659, -174903, -9983},
		new int[] {18562, -89054, -206144, -8115},
		new int[] {18564, -81937, -206077, -8100},
		new int[] {29135, -20659, -174903, -9983},
		new int[] {18566, -56281, -219859, -8115},
		new int[] {18568, -49336, -220260, -8068},
		new int[] {29138, -20659, -174903, -9983},
		new int[] {18571, -56415, -212939, -8068},
		new int[] {18573, -56281, -206140, -8115},
		new int[] {29141, -20659, -174903, -9983},
		new int[] {18577, -49084, -206140, -8115},
		new int[] {29144, -20659, -174903, -9983},
		new int[] {29147, -20659, -174903, -9983},
		new int[] {25710, 12047, -174887, -9944}
	};

	/*
	 * Escape telepoters spawns, null if not spawned x, y, z
	 */
	private static readonly int[][] TELEPORTERS = new int[][] {
		null, null, new int[] {-10865, -174905, -10944},
		null, null, new int[] {-10865, -174905, -10944},
		null, null, new int[] {-10865, -174905, -10944},
		null, null, new int[] {-10865, -174905, -10944},
		null, null, new int[] {-10865, -174905, -10944},
		null, new int[] {-10865, -174905, -10944}, new int[] {-10865, -174905, -10944}, new int[] {21837, -174885, -10904}
	};
	// @formatter:on

	/*
	 * Escape teleporter npcId
	 */
	private const int TELEPORTER = 32496;

	/** Kamaloka captains (start NPCs) npcIds. */
	private static readonly int[] CAPTAINS = new int[] {
		30332,
		30071,
		30916,
		30196,
		31981,
		31340
	};

	/**
	 * Initializes the {@code Kamaloka} instance script.<br>
	 * Sets up required NPCs and talk IDs for the instance.<br>
	 * Configures kill events for various rooms and bosses.
	 */
	public Kamaloka() : base(TEMPLATE_IDS)
	{

		addFirstTalkId(TELEPORTER);
		addTalkId(TELEPORTER);
		foreach (int cap in Each(CAPTAINS))
		{
			addStartNpc(cap);
			addTalkId(cap);
		}

		foreach (int[] mob in Each(FIRST_ROOM))
		{
			if (mob != null)
			{
				if (STEALTH_SHAMAN)
				{
					addKillId(mob[1]);
				}
				else
				{
					addKillId(mob[0]);
				}
			}
		}

		foreach (int[] mob in Each(SECOND_ROOM))
		{
			if (mob != null)
			{
				addKillId(mob[0]);
			}
		}

		foreach (int[] mob in Each(MINIBOSS))
		{
			if (mob != null)
			{
				addKillId(mob[0]);
			}
		}

		foreach (int[] mob in Each(BOSS))
		{
			addKillId(mob[0]);
		}
	}

	/**
	 * Validates if a party meets the requirements to enter a specific instance.<br>
	 * It checks if the player is the leader and if all members are nearby.<br>
	 * The method also verifies level differences and cooldown timers.
	 * @param player The {@code Player} requesting entry.
	 * @param index The index of the instance being accessed.
	 * @return {@code true} if all conditions are met, otherwise {@code false}.
	 */
	private bool checkPartyConditions(Player player, int index)
	{
		Party party = player.getParty();

		// player must be in party
		if (party == null)
		{
			player.sendPacket(SystemMessageId.YOU_ARE_NOT_CURRENTLY_IN_A_PARTY_SO_YOU_CANNOT_ENTER);
			return false;
		}

		// ...and be party leader
		if (party.getLeader() != player)
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return false;
		}

		// party must not exceed max size for selected instance
		if (party.getMemberCount() > MAX_PARTY_SIZE[index])
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_DUE_TO_THE_PARTY_HAVING_EXCEEDED_THE_LIMIT);
			return false;
		}

		// get level of the instance
		int level = LEVEL[index];

		// and client name
		string instanceName = InstanceManager.getInstance().getInstanceName(TEMPLATE_IDS[index]);
		Map<int, long> instanceTimes;

		// for each party member
		foreach (Player partyMember in Each(party.getMembers()))
		{
			// player level must be in range
			if (JMath.abs(partyMember.getLevel() - level) > MAX_LEVEL_DIFFERENCE)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(partyMember);
				player.sendPacket(sm);
				return false;
			}

			// player must be near party leader
			if (!partyMember.isInsideRadius3D(player, 1000))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(partyMember);
				player.sendPacket(sm);
				return false;
			}

			// get instances reenter times for player
			instanceTimes = InstanceManager.getInstance().getAllInstanceTimes(partyMember);
			if (instanceTimes != null)
			{
				foreach (Entry<int, long> entry in Each(instanceTimes.entrySet()))
				{
					// find instance with same name (kamaloka or labyrinth)
					if (!instanceName.equals(InstanceManager.getInstance().getInstanceName(entry.getKey())))
					{
						continue;
					}

					// if found instance still can't be reentered - exit
					if (JSystem.currentTimeMillis() < entry.getValue())
					{
						SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
						sm.addPcName(partyMember);
						player.sendPacket(sm);
						return false;
					}
				}
			}
		}

		return true;
	}

	/**
	 * Removes specific buffs from a {@code Creature}.<br>
	 * It checks if the buff is not on the whitelist and does not stay after death.<br>
	 * This method also removes buffs from a player's summon if one exists.
	 * @param creature The {@code Creature} to clear buffs from.
	 */
	private void removeBuffs(Creature creature)
	{
		Func<BuffInfo, bool> removeBuffs = info => (info != null) && !info.getSkill().isStayAfterDeath() && (Arrays.binarySearch(BUFFS_WHITELIST, info.getSkill().getId()) < 0);
		creature.getEffectList().stopEffects(removeBuffs, true, true);
		if (creature.isPlayer())
		{
			Player player = creature.asPlayer();
			if (player.hasSummon())
			{
				player.getSummon().getEffectList().stopEffects(removeBuffs, true, true);
			}
		}
	}

	/**
	 * Handles the logic for a player entering a Kamaloka instance.<br>
	 * It validates entry conditions and manages instance creation or teleportation.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @param index The specific instance index used to retrieve configuration data.
	 */
	private void enterInstance(Player player, int index)
	{
		int templateId;
		try
		{
			templateId = TEMPLATE_IDS[index];
		}
		catch (IndexOutOfRangeException e)
		{
			LOGGER.warning("Problem with Kamaloka: " + e.getMessage());
			return;
		}

		// check for existing instances for this player
		WorldInstance world = player.getWorldInstance();

		// player already in the instance
		if (world != null)
		{
			// but not in kamaloka
			if ((player.getInstanceId() == 0) || (world.getTemplateId() != templateId))
			{
				player.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON);
				return;
			}

			// check for level difference again on reenter
			if (JMath.abs(player.getLevel() - LEVEL[world.getParameters().getInt("index", 0)]) > MAX_LEVEL_DIFFERENCE)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(player);
				player.sendPacket(sm);
				return;
			}

			// check what instance still exist
			WorldInstance inst = InstanceManager.getInstance().getInstance(world.getId());
			if (inst != null)
			{
				removeBuffs(player);
				player.teleToLocation(TELEPORTS[index], world);
			}
			return;
		}

		// Creating new kamaloka instance
		if (!checkPartyConditions(player, index))
		{
			return;
		}

		// Creating instance
		world = InstanceManager.getInstance().createInstance(templateId, player);

		// set duration and empty destroy time
		world.setDuration(DURATION[index]);

		// set index for easy access to the arrays
		world.setParameter("index", index);
		world.setStatus(0);

		// spawn npcs
		spawnKama(world);

		// and finally teleport party into instance
		Party party = player.getParty();
		foreach (Player partyMember in Each(party.getMembers()))
		{
			world.addAllowed(partyMember);
			removeBuffs(partyMember);
			partyMember.teleToLocation(TELEPORTS[index], world);
		}
	}

	/**
	 * Spawns all necessary NPCs and entities for the Kamaloka instance.<br>
	 * This method populates the first room, second room, miniboss, and boss based on the instance index.<br>
	 * It also handles the placement of the escape teleporter.
	 * @param world The {@code Instance} where the mobs will be spawned.
	 */
	private void spawnKama(WorldInstance world)
	{
		int[] npcs;
		int[][] spawns;
		Npc npc;
		int index = world.getParameters().getInt("index");

		// first room
		npcs = FIRST_ROOM[index];
		spawns = FIRST_ROOM_SPAWNS[index];
		if (npcs != null)
		{
			List<SpawnPoint> firstRoom = new(spawns.Length - 1);
			int shaman = getRandom(spawns.Length); // random position for shaman
			for (int i = 0; i < spawns.Length; i++)
			{
				if (i == shaman)
				{
					// stealth shaman use same npcId as other mobs
					npc = addSpawn(STEALTH_SHAMAN ? npcs[1] : npcs[0], spawns[i][0], spawns[i][1], spawns[i][2], 0, false, 0, false, world.getId());
					world.setParameter("shaman", npc.getObjectId());
				}
				else
				{
					npc = addSpawn(npcs[1], spawns[i][0], spawns[i][1], spawns[i][2], 0, false, 0, false, world.getId());
					SpawnPoint spawn = npc.getSpawn();
					spawn.setRespawnDelay(FIRST_ROOM_RESPAWN_DELAY);
					spawn.setAmount(1);
					spawn.startRespawn();
					firstRoom.add(spawn); // store mobs spawns
				}

				world.setParameter("firstRoom", firstRoom);
				npc.setRandomWalking(true);
			}
		}

		// second room
		npcs = SECOND_ROOM[index];
		spawns = SECOND_ROOM_SPAWNS[index];
		if (npcs != null)
		{
			List<int> secondRoom = new(spawns.Length);
			foreach (int[] spawn in Each(spawns))
			{
				npc = addSpawn(npcs[0], spawn[0], spawn[1], spawn[2], 0, false, 0, false, world.getId());
				npc.setRandomWalking(true);
				secondRoom.add(npc.getObjectId());
			}

			world.setParameter("secondRoom", secondRoom);
		}

		// miniboss
		if (MINIBOSS[index] != null)
		{
			npc = addSpawn(MINIBOSS[index][0], MINIBOSS[index][1], MINIBOSS[index][2], MINIBOSS[index][3], 0, false, 0, false, world.getId());
			npc.setRandomWalking(true);
			world.setParameter("miniBoss", npc.getObjectId());
		}

		// escape teleporter
		if (TELEPORTERS[index] != null)
		{
			addSpawn(TELEPORTER, TELEPORTERS[index][0], TELEPORTERS[index][1], TELEPORTERS[index][2], 0, false, 0, false, world.getId());
		}

		// boss
		npc = addSpawn(BOSS[index][0], BOSS[index][1], BOSS[index][2], BOSS[index][3], 0, false, 0, false, world.getId());
		world.setParameter("boss", npc);
	}

	/**
	 * Handles specific events triggered within the instance.<br>
	 * This method parses an event ID to enter a specific room.<br>
	 * It ensures that the {@code npc} object is not {@code null}.
	 * @param event The unique identifier for the event, such as a room index.
	 * @param npc The {@code Npc} entity triggering the event.
	 * @param player The {@code Player} interacting with the instance.
	 * @return Always returns {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if (npc != null)
		{
			try
			{
				enterInstance(player, JInteger.parseInt(@event));
			}
			catch (Exception e)
			{
				LOGGER.log(Level.WARNING, "", e);
			}
		}

		return null;
	}

	/**
	 * Handles the interaction when a {@code Player} talks to an {@code Npc}.<br>
	 * If the NPC is the teleporter, it checks if the player is the party leader.<br>
	 * It then ejects all valid party members from the current instance world.<br>
	 * Otherwise, it returns the dialogue file for the specific NPC.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the talk.
	 * @return A string representing the dialogue file or {@code null}.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		if (npcId == TELEPORTER)
		{
			WorldInstance world = npc.getWorldInstance();
			if (world != null)
			{
				Party party = player.getParty();

				// only party leader can talk with escape teleporter
				if ((party != null) && party.isLeader(player))
				{
					// party members must be in the instance
					if (world.isAllowed(player))
					{
						// teleports entire party away
						foreach (Player partyMember in Each(party.getMembers()))
						{
							if ((partyMember != null) && (partyMember.getInstanceId() == world.getId()))
							{
								partyMember.getWorldInstance().ejectPlayer(partyMember);
							}
						}
					}
				}
			}
		}
		else
		{
			return npcId + ".htm";
		}

		return null;
	}

	/**
	 * Handles the dialogue for a player's first interaction with an {@code Npc}.<br>
	 * This method checks if the {@code Npc} is a teleporter.<br>
	 * It returns different HTML files based on whether the {@code Player} is the party leader.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the talk.
	 * @return A {@code String} containing the path to the dialogue file, or {@code null}.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (npc.getId() == TELEPORTER)
		{
			if (player.isInParty() && player.getParty().isLeader(player))
			{
				return "32496.htm";
			}

			return "32496-no.htm";
		}

		return null;
	}

	/**
	 * Handles logic triggered when an {@code Npc} is killed.<br>
	 * This method checks if the killed entity was a shaman, mini-boss, or main boss.<br>
	 * It updates instance parameters and applies specific skills to the boss based on progress.<br>
	 * If the main boss is defeated, it finishes the instance and sets the re-entry penalty.
	 * @param npc The {@code Npc} that was killed.
	 * @param player The {@code Player} who performed the kill.
	 * @param isSummon Whether the killed entity was a summoned unit.
	 */
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			int objectId = npc.getObjectId();

			// first room was spawned ?
			if (world.getParameters().getList<SpawnPoint>("firstRoom") != null)
			{
				// is shaman killed ?
				int shamanVal = world.getParameters().getInt("shaman", 0);
				if ((shamanVal != 0) && (shamanVal == objectId))
				{
					world.setParameter("shaman", 0);

					// stop respawn of the minions
					foreach (SpawnPoint spawn in Each(world.getParameters().getList<SpawnPoint>("firstRoom")))
					{
						if (spawn != null)
						{
							spawn.stopRespawn();
						}
					}

					world.getParameters().remove("firstRoom");

					Npc bossObj = world.getParameters().getObject<Npc>("boss");
					if (bossObj != null)
					{
						int index = world.getParameters().getInt("index");
						int skillId = FIRST_ROOM[index][2];
						int skillLevel = FIRST_ROOM[index][3];
						if ((skillId != 0) && (skillLevel != 0))
						{
							Skill skill = SkillData.getInstance().getSkill(skillId, skillLevel);
							if (skill != null)
							{
								skill.applyEffects(bossObj, bossObj);
							}
						}
					}

					return;
				}
			}

			// second room was spawned ?
			List<int> secondRoomList = world.getParameters().getList<int>("secondRoom");
			if (secondRoomList != null)
			{
				bool all = true;

				// check for all mobs in the second room
				for (int i = 0; i < secondRoomList.size(); i++)
				{
					// found killed now mob
					if (secondRoomList.get(i) == objectId)
					{
						secondRoomList.set(i, 0);
					}
					else if (secondRoomList.get(i) != 0)
					{
						all = false;
					}
				}

				// all mobs killed ?
				if (all)
				{
					world.getParameters().remove("secondRoom");

					Npc bossObj2 = world.getParameters().getObject<Npc>("boss");
					if (bossObj2 != null)
					{
						int index2 = world.getParameters().getInt("index");
						int skillId2 = SECOND_ROOM[index2][1];
						int skillLevel2 = SECOND_ROOM[index2][2];
						if ((skillId2 != 0) && (skillLevel2 != 0))
						{
							Skill skill2 = SkillData.getInstance().getSkill(skillId2, skillLevel2);
							if (skill2 != null)
							{
								skill2.applyEffects(bossObj2, bossObj2);
							}
						}
					}

					return;
				}
			}

			// miniboss spawned ?
			int miniBossVal = world.getParameters().getInt("miniBoss", 0);
			if ((miniBossVal != 0) && (miniBossVal == objectId))
			{
				world.setParameter("miniBoss", 0);
				Npc bossObj3 = world.getParameters().getObject<Npc>("boss");
				if (bossObj3 != null)
				{
					int index3 = world.getParameters().getInt("index");
					int skillId3 = MINIBOSS[index3][4];
					int skillLevel3 = MINIBOSS[index3][5];
					if ((skillId3 != 0) && (skillLevel3 != 0))
					{
						Skill skill3 = SkillData.getInstance().getSkill(skillId3, skillLevel3);
						if (skill3 != null)
						{
							skill3.applyEffects(bossObj3, bossObj3);
						}
					}
				}

				return;
			}

			// boss was killed, finish instance
			object bossObj4 = world.getParameters().getObject<Npc>("boss");
			if ((bossObj4 != null) && (bossObj4 == npc))
			{
				world.getParameters().remove("boss");

				Calendar reenter = Calendar.getInstance();
				reenter.set(Calendar.MINUTE, RESET_MIN);

				// if time is >= RESET_HOUR - roll to the next day
				if (reenter.get(Calendar.HOUR_OF_DAY) >= RESET_HOUR)
				{
					reenter.add(Calendar.DATE, 1);
				}

				reenter.set(Calendar.HOUR_OF_DAY, RESET_HOUR);

				SystemMessage sm = new SystemMessage(SystemMessageId.INSTANT_ZONE_S1_S_ENTRY_HAS_BEEN_RESTRICTED_YOU_CAN_CHECK_THE_NEXT_POSSIBLE_ENTRY_TIME_BY_USING_THE_COMMAND_INSTANCEZONE);
				sm.addInstanceName(world.getTemplateId());

				// set instance reenter time for all allowed players
				foreach (Player plr in Each(world.getAllowed()))
				{
					if (plr != null)
					{
						InstanceManager.getInstance().setReenterPenalty(plr.getObjectId(), world.getTemplateId(), reenter.getTimeInMillis());
						if (plr.isOnline())
						{
							plr.sendPacket(sm);
						}
					}
				}

				world.finishInstance();
			}
		}
	}

	/**
	 * This method serves as the entry point for the {@code Kamaloka} script.<br>
	 * It initializes a new instance of the {@code Kamaloka} class.
	 * @param args The command line arguments passed to the application.
	 */

}
