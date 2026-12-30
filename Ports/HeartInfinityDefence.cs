#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

internal class HeartInfinityDefence : WorldScript
{
	private const string qn = "HeartInfinityDefence";
	private const int INSTANCEID = 122;

	private const int ABYSSGAZE = 32539;
	private const int ALIVETUMOR = 18708;
	private const int DEADTUMOR = 32535;
	private const int SOULWAGON = 22523;
	private const int REGENERATION_COFFIN = 18709;
	private const int maxCoffins = 20;

	/// <summary>Progress of one run. Java keeps it in the script, so a second instance inherits the outcome of the first.</summary>
	private sealed class RunState
	{
		public Npc preawakenedEchmus;
		public long wagonRespawnTime = 60 * 1000;
		public int coffinsCreated;
		public bool conquestBegun;
		public bool conquestEnded;
		public long tumorRespawnTime = 180 * 1000;
	}

	private static RunState Run(WorldInstance world)
	{
		RunState state = world.getParameters().getObject<RunState>("runState");
		if (state == null)
		{
			state = new RunState();
			world.setParameter("runState", state);
		}
		return state;
	}

	private static readonly int[] ENTER_TELEPORT = new int[] {
		-179284,
		205990,
		-15520
	};

	private int[] NOTMOVE = new int[] {
		18668,
		18711,
		ALIVETUMOR,
		DEADTUMOR
	};

	private static readonly int[] MONSTERS = new int[] {
		22516,
		22520,
		22522,
		22524
	};

	protected static readonly int[][] ROOMS_MOBS = new int[][] {
		// @formatter:off
		new int[] {22520, -179949, 206751, -15521, 0, 60, 1},
		new int[] {22522, -179949, 206505, -15522, 0, 60, 1},
		new int[] {22532, -180207, 206362, -15512, 0, 60, 1},
		new int[] {22520, -180046, 206109, -15511, 0, 60, 1},
		new int[] {22526, -179843, 205686, -15511, 0, 60, 1},
		new int[] {22522, -179658, 206002, -15518, 0, 60, 1},
		new int[] {22526, -179465, 205648, -15498, 0, 60, 1},
		new int[] {22520, -179262, 205896, -15536, 0, 60, 1},
		new int[] {22526, -178907, 205950, -15509, 0, 60, 1},
		new int[] {22532, -179128, 206423, -15528, 0, 60, 1},
		new int[] {22522, -179262, 206890, -15524, 0, 60, 1},
		new int[] {22516, -177238, 208020, -15521, 0, 60, 1},
		new int[] {22522, -177202, 207533, -15516, 0, 60, 1},
		new int[] {22532, -176900, 207515, -15511, 0, 60, 1},
		new int[] {22524, -176847, 208022, -15523, 0, 60, 1},
		new int[] {22516, -176187, 207648, -15499, 0, 60, 1},
		new int[] {22522, -176044, 208039, -15524, 0, 60, 1},
		new int[] {22532, -176346, 208233, -15533, 0, 60, 1},
		new int[] {22524, -176440, 208594, -15527, 0, 60, 1},
		new int[] {22516, -176938, 208543, -15529, 0, 60, 1},
		new int[] {22524, -176763, 208108, -15523, 0, 60, 1},
		new int[] {22522, -176483, 207762, -15520, 0, 60, 1},
		new int[] {22526, -177125, 210766, -15517, 0, 60, 1},
		new int[] {22520, -176810, 210587, -15515, 0, 60, 1},
		new int[] {22522, -176820, 210975, -15528, 0, 60, 1},
		new int[] {22524, -176412, 210873, -15510, 0, 60, 1},
		new int[] {22526, -176261, 211197, -15511, 0, 60, 1},
		new int[] {22520, -176241, 211649, -15503, 0, 60, 1},
		new int[] {22522, -176656, 211884, -15516, 0, 60, 1},
		new int[] {22524, -176798, 211540, -15541, 0, 60, 1},
		new int[] {22526, -177130, 211694, -15533, 0, 60, 1},
		new int[] {22520, -177436, 211384, -15519, 0, 60, 1},
		new int[] {22522, -177138, 211159, -15524, 0, 60, 1},
		new int[] {22526, -179311, 212338, -15521, 0, 60, 1},
		new int[] {22522, -178985, 212502, -15513, 0, 60, 1},
		new int[] {22516, -179313, 212730, -15522, 0, 60, 1},
		new int[] {22520, -178966, 213036, -15510, 0, 60, 1},
		new int[] {22526, -179352, 213172, -15511, 0, 60, 1},
		new int[] {22522, -179696, 213427, -15514, 0, 60, 1},
		new int[] {22516, -180096, 213140, -15519, 0, 60, 1},
		new int[] {22520, -179957, 212724, -15530, 0, 60, 1},
		new int[] {22522, -180240, 212578, -15518, 0, 60, 1},
		new int[] {22520, -179891, 212271, -15520, 0, 60, 1},
		new int[] {22516, -179593, 212488, -15523, 0, 60, 1},
		new int[] {22516, -181746, 211163, -15515, 0, 60, 1},
		new int[] {22522, -182002, 211394, -15522, 0, 60, 1},
		new int[] {22526, -181796, 211647, -15511, 0, 60, 1},
		new int[] {22516, -182160, 211615, -15518, 0, 60, 1},
		new int[] {22520, -182322, 211843, -15510, 0, 60, 1},
		new int[] {22522, -182720, 211686, -15519, 0, 60, 1},
		new int[] {22520, -182721, 211231, -15535, 0, 60, 1},
		new int[] {22516, -182957, 210874, -15515, 0, 60, 1},
		new int[] {22526, -182705, 210606, -15526, 0, 60, 1},
		new int[] {22520, -182359, 210871, -15526, 0, 60, 1},
		new int[] {22522, -182051, 210644, -15521, 0, 60, 1},
		new int[] {22524, -181994, 208452, -15514, 0, 60, 1},
		new int[] {22516, -182342, 208661, -15510, 0, 60, 1},
		new int[] {22526, -182471, 208349, -15519, 0, 60, 1},
		new int[] {22520, -182960, 208335, -15504, 0, 60, 1},
		new int[] {22524, -182751, 207925, -15514, 0, 60, 1},
		new int[] {22516, -182671, 207442, -15531, 0, 60, 1},
		new int[] {22520, -182276, 207438, -15527, 0, 60, 1},
		new int[] {22526, -181975, 207353, -15520, 0, 60, 1},
		new int[] {22524, -181989, 207795, -15527, 0, 60, 1},
		new int[] {22516, -181744, 207997, -15520, 0, 60, 1},
		new int[] {22520, -182318, 208070, -15523, 0, 60, 1},
		new int[] {18667, -178430, 211520, -15504, 28672, 120, 1},
		new int[] {18668, -177341, 209129, -15504, 16384, 120, 1},
		new int[] {18711, -178067, 207862, -15504, 8192, 120, 1},
		new int[] {18667, -180679, 207614, -15520, 61439, 120, 1},
		new int[] {18668, -181761, 209949, -15520, 49151, 120, 1},
		new int[] {18711, -180328, 211686, -15504, 36863, 120, 1}
	};

	protected static readonly int[][] ROOMS_TUMORS = new int[][] {
		new int[] {32535, -179779, 212540, -15520, 49151, 0, 1},
		new int[] {32535, -177028, 211135, -15520, 36863, 0, 1},
		new int[] {32535, -176355, 208043, -15520, 28672, 0, 1},
		new int[] {32535, -179284, 205990, -15520, 16384, 0, 1},
		new int[] {32535, -182268, 208218, -15520, 4096, 0, 1},
		new int[] {32535, -182069, 211140, -15520, 61439, 0, 1}
	};

	protected static readonly int[][] ROOMS_ALIVE_TUMORS = new int[][] {
		new int[] {18708, -179779, 212540, -15520, 49151, 0, 1},
		new int[] {18708, -177028, 211135, -15520, 36863, 0, 1},
		new int[] {18708, -176355, 208043, -15520, 28672, 0, 1},
		new int[] {18708, -179284, 205990, -15520, 16384, 0, 1},
		new int[] {18708, -182268, 208218, -15520, 4096, 0, 1},
		new int[] {18708, -182069, 211140, -15520, 61439, 0, 1}
	};

	protected static readonly int[][] ROOMS_BOSSES = new int[][] {
		new int[] {25637, -179303, 213090, -15504, 49151, 0, 1},
		new int[] {25638, -176426, 211219, -15504, 36863, 0, 1},
		new int[] {25639, -177040, 207870, -15504, 28672, 0, 1},
		new int[] {25640, -179762, 206479, -15504, 16384, 0, 1},
		new int[] {25641, -182388, 207599, -15504, 4096, 0, 1},
		new int[] {25642, -182733, 211096, -15504, 61439, 0, 1}
	};

	protected int[][] SOULWAGON_SPAWN = new int[][] {
		new int[] {SOULWAGON, -180003, 206703, -15520, 0, 0, -1},
		new int[] {SOULWAGON, -180056, 216162, -15511, 0, 0, -1},
		new int[] {SOULWAGON, -179586, 205657, -15499, 0, 0, -1},
		new int[] {SOULWAGON, -179029, 205991, -15518, 0, 0, -1},
		new int[] {SOULWAGON, -178960, 206658, -15526, 0, 0, -1},
		new int[] {SOULWAGON, -179350, 206484, -15524, 0, 0, -1},
		new int[] {SOULWAGON, -179526, 206900, -15520, 0, 0, -1},
		new int[] {SOULWAGON, -179329, 205916, -15532, 0, 0, -1}
		// @formatter:on
	};

	/**
	 * Initializes the {@code HeartInfinityDefence} instance.<br>
	 * This constructor registers all necessary NPCs, spawn IDs, and event handlers.<br>
	 * It also sets the default respawn times for tumors and wagons.
	 */
	public HeartInfinityDefence()
	{
		addStartNpc(ABYSSGAZE);
		addTalkId(ABYSSGAZE);
		addStartNpc(DEADTUMOR);
		addTalkId(DEADTUMOR);
		addStartNpc(32536);
		addTalkId(32536);

		foreach (int id in Each(NOTMOVE))
		{
			addSpawnId(id);
		}

		addSpawnId(SOULWAGON);

		addAggroRangeEnterId(18668);

		addKillId(ALIVETUMOR);
		addKillId(18711);


		addEnterZoneId(200032);
	}

	/**
	 * Moves a {@code Player} to a specific location.<br>
	 * This method updates the player's instance and coordinates.
	 * @param player The {@code Player} object to move.
	 * @param coords An array containing the X, Y, and Z coordinates.
	 * @param world The target {@code Instance}.
	 */
	private void teleportPlayer(Player player, int[] coords, WorldInstance world)
	{
		player.teleToLocation(coords[0], coords[1], coords[2], world);
	}

	/**
	 * Verifies if a {@code Player} meets the requirements to enter the instance.<br>
	 * Checks for GM status, party leadership, and group size limits.<br>
	 * Validates that all members are within the correct level range and physical distance.<br>
	 * Ensures no member is currently under a re-entry cooldown.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @return {@code true} if all conditions are met, otherwise {@code false}.
	 */
	private bool checkConditions(Player player)
	{
		if (player.isGM())
		{
			return true;
		}

		Party party = player.getParty();
		if (party == null)
		{
			player.sendPacket(SystemMessageId.YOU_ARE_NOT_CURRENTLY_IN_A_PARTY_SO_YOU_CANNOT_ENTER);
			return false;
		}

		if (party.getLeader() != player)
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return false;
		}

		CommandChannel commandChannel = party.getCommandChannel();
		if ((commandChannel == null) || (commandChannel.getLeader() != player))
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return false;
		}

		int memberSize = commandChannel.getMembers().size();
		if ((memberSize < GraciaSeedsConfig.HEART_DEFENCE_MIN_PLAYERS) || (memberSize > GraciaSeedsConfig.HEART_DEFENCE_MAX_PLAYERS)) // 18 27
		{
			commandChannel.broadcastPacket(new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY));
			return false;
		}

		foreach (Player partyMember in Each(commandChannel.getMembers()))
		{
			int memberLevel = partyMember.getLevel();
			if ((memberLevel < 75) || (memberLevel > 85))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(partyMember);
				commandChannel.broadcastPacket(sm);
				return false;
			}

			if (!LocationUtil.checkIfInRange(1000, player, partyMember, true))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(partyMember);
				commandChannel.broadcastPacket(sm);
				return false;
			}

			if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(partyMember, INSTANCEID))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
				sm.addPcName(partyMember);
				commandChannel.broadcastPacket(sm);
				return false;
			}
		}

		return true;
	}

	/**
	 * Moves a {@code Player} into the instance at the specified coordinates.<br>
	 * This method checks if the player is already in an instance before proceeding.<br>
	 * If conditions are met, it creates a new {@code Instance} and teleports all relevant members.
	 * @param player The {@code Player} entering the instance.
	 * @param coords The destination coordinates for teleportation.
	 */
	protected void enterInstance(Player player, int[] coords)
	{
		WorldInstance world = InstanceManager.getInstance().getPlayerInstance(player, false);

		if (world != null)
		{
			if (world.getTemplateId() != INSTANCEID)
			{
				player.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON);
				return;
			}

			teleportPlayer(player, coords, world);
			return;
		}

		if (checkConditions(player))
		{
			world = InstanceManager.getInstance().createInstance(InstanceManager.getInstance().getInstanceTemplate(INSTANCEID), player);
			world.setParameter("npcList", new List<Npc>());
			world.setParameter("deadTumors", new List<Npc>());
			LOGGER.info("Heart Infinity Defence started " + INSTANCEID + " Instance: " + world.getId() + " created by player: " + player.getName());

			if (player.isGM())
			{
				teleportPlayer(player, coords, world);
				world.addAllowed(player);
			}

			Party party = player.getParty();
			if ((party == null) || (party.getCommandChannel() == null))
			{
				teleportPlayer(player, coords, world);
				world.addAllowed(player);
			}
			else
			{
				foreach (Player partyMember in Each(party.getCommandChannel().getMembers()))
				{
					teleportPlayer(partyMember, coords, world);
					world.addAllowed(partyMember);
					if (partyMember.getQuestState(qn) == null)
					{
						newQuestState(partyMember);
					}
				}
			}

			world.setParameter("startTime", JSystem.currentTimeMillis());
			StatSet @params = new StatSet();
			@params.set("world", world);
			startScriptTimer("FINISH_TASK_" + world.getId(), @params, 30 * 60000, null, player);
			startScriptTimer("TIMER_TASK_" + world.getId(), @params, 298 * 1000, 5 * 60 * 1000, null, player);
			conquestBegins(world, player);
		}
	}

	/**
	 * This method initiates the conquest sequence within the instance.<br>
	 * It schedules a series of events including mob spawning and door opening.<br>
	 * It also sets up periodic tasks for tumor respawns and wagon spawns.
	 * @param world The {@code Instance} object representing the current instance environment.
	 * @param player The {@code Player} the timers are bound to.
	 */
	private void conquestBegins(WorldInstance world, Player player)
	{
		StatSet @params = new StatSet();
		@params.set("world", world);
		startScriptTimer("CONQUEST_BEGINS_" + world.getId(), @params, 20000, null, player);
	}

	/**
	 * Spawns a regeneration coffin at the location of an {@code Npc}.<br>
	 * This method adds the coffin to the current {@code Instance}.
	 * @param npc The {@code Npc} used to determine the spawn location.
	 * @param world The {@code Instance} where the coffin will be spawned.
	 */
	internal void spawnCoffin(Npc npc, WorldInstance world)
	{
		addSpawn(REGENERATION_COFFIN, npc.getLocation(), world.getId());
	}

	/**
	 * Handles specific events triggered within the instance.<br>
	 * This method processes warping logic and item consumption based on the event name.
	 * @param event The unique identifier for the event to be processed.
	 * @param npc The {@code Npc} entity associated with the event.
	 * @param player The {@code Player} who triggered the event.
	 * @return A {@code String} value, which is always an empty string.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = InstanceManager.getInstance().getPlayerInstance(player, false);
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			if (@event.startsWith("warpechmus"))
			{
				broadCastPacket(world, new ExShowScreenMessage(NpcStringId.S1_S_PARTY_HAS_MOVED_TO_A_DIFFERENT_LOCATION_THROUGH_THE_CRACK_IN_THE_TUMOR, 2, 8000));
				foreach (Player partyMember in Each(player.getParty().getMembers()))
				{
					if (partyMember.isInsideRadius3D(player, 800))
					{
						partyMember.teleToLocation(-179548, 209584, -15504, 0, true);
					}
				}
			}
			else if (@event.startsWith("reenterechmus"))
			{
				player.destroyItemByItemId(ItemProcessType.FEE, 13797, 3, player, true);
				foreach (Player partyMember in Each(player.getParty().getMembers()))
				{
					if (partyMember.isInsideRadius3D(player, 400))
					{
						partyMember.teleToLocation(-179548, 209584, -15504, 0, true);
					}
				}
			}
			else if (@event.startsWith("warp"))
			{
				StatSet @params = world.getParameters();
				List<Npc> deadTumors = @params.getList<Npc>("deadTumors");
				Npc victim = @params.getObject<Npc>("deadTumor");
				if (victim != null)
				{
					deadTumors.add(victim);
				}

				player.destroyItemByItemId(ItemProcessType.FEE, 13797, 1, player, true);
				Location loc = deadTumors.get(getRandom(deadTumors.size())).getLocation();
				if (loc != null)
				{
					broadCastPacket(world, new ExShowScreenMessage(NpcStringId.S1_S_PARTY_HAS_MOVED_TO_A_DIFFERENT_LOCATION_THROUGH_THE_CRACK_IN_THE_TUMOR, 2, 8000));
					foreach (Player partyMember in Each(player.getParty().getMembers()))
					{
						if (partyMember.isInsideRadius3D(player, 500))
						{
							partyMember.teleToLocation(loc, true);
						}
					}
				}
			}
		}

		return "";
	}

	public override void onTimerEvent(string @event, StatSet @params, Npc npc, Player player)
	{
		if (@event.startsWith("CONQUEST_BEGINS_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			broadCastPacket(world, new ExShowScreenMessage(NpcStringId.YOU_CAN_HEAR_THE_UNDEAD_OF_EKIMUS_RUSHING_TOWARD_YOU_S1_S2_IT_HAS_NOW_BEGUN, 2, 8000));
			int worldId = world.getId();
			foreach (int[] spawn1 in Each(ROOMS_MOBS))
			{
				for (int i1 = 0; i1 < spawn1[6]; i1++)
				{
					SpawnPoint npcSpawn = addSpawn(spawn1[0], spawn1[1], spawn1[2], spawn1[3], spawn1[4], false, 0, false, worldId).getSpawn();
					npcSpawn.setRespawnDelay(spawn1[5]);
					npcSpawn.setAmount(1);
					if (spawn1[5] > 0)
					{
						npcSpawn.startRespawn();
					}
					else
					{
						npcSpawn.stopRespawn();
					}
				}
			}

			List<Npc> deadTumors = world.getParameters().getList<Npc>("deadTumors");
			foreach (int[] spawn2 in Each(ROOMS_TUMORS))
			{
				for (int i2 = 0; i2 < spawn2[6]; i2++)
				{
					deadTumors.add(addSpawn(spawn2[0], spawn2[1], spawn2[2], spawn2[3], spawn2[4], false, 0, false, worldId));
				}
			}

			world.getDoor(14240102).openMe();
			Run(world).preawakenedEchmus = addSpawn(29161, -179534, 208510, -15496, 16342, false, 0, false, worldId);

			StatSet timerParams = new StatSet();
			timerParams.set("world", world);
			startScriptTimer("SPAWN_COFFINS_" + worldId, timerParams, 60000, null, player);
			startScriptTimer("ALIVE_TUMORS_" + worldId, timerParams, Run(world).tumorRespawnTime, null, player);
			startScriptTimer("WAGON_SPAWN_" + worldId, timerParams, 1000, Run(world).wagonRespawnTime, null, player);
		}
		else if (@event.startsWith("SPAWN_COFFINS_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			List<Npc> deadTumors = world.getParameters().getList<Npc>("deadTumors");
			if (!Run(world).conquestEnded && !deadTumors.isEmpty())
			{
				foreach (Npc deadTumor in Each(deadTumors))
				{
					if (deadTumor != null)
					{
						spawnCoffin(deadTumor, world);
					}
				}
			}
		}
		else if (@event.startsWith("ALIVE_TUMORS_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			if (!Run(world).conquestEnded)
			{
				List<Npc> deadTumors = world.getParameters().getList<Npc>("deadTumors");
				if (!deadTumors.isEmpty())
				{
					foreach (Npc npc3 in Each(deadTumors))
					{
						if (npc3 != null)
						{
							npc3.deleteMe();
						}
					}

					deadTumors.clear();
				}

				int worldId = world.getId();
				foreach (int[] spawn in Each(ROOMS_ALIVE_TUMORS))
				{
					for (int i = 0; i < spawn[6]; i++)
					{
						Npc npc4 = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, worldId);
						npc4.setCurrentHp(npc4.getMaxHp() * .5);
						deadTumors.add(npc4);
					}
				}

				broadCastPacket(world, new ExShowScreenMessage(NpcStringId.THE_TUMOR_INSIDE_S1_HAS_COMPLETELY_REVIVED_NEKIMUS_STARTED_TO_REGAIN_HIS_ENERGY_AND_IS_DESPERATELY_LOOKING_FOR_HIS_PREY, 2, 8000));
			}
		}
		else if (@event.startsWith("WAGON_SPAWN_"))
		{
			addSpawn(SOULWAGON, -179544, 207400, -15496, 0, false, 0, false, @params.getObject<WorldInstance>("world").getId());
		}
		else if (@event.startsWith("TUMOR_REVIVAL_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			StatSet worldParams = world.getParameters();
			worldParams.getObject<Npc>("deadTumor").deleteMe();
			Npc alivetumor = addSpawn(ALIVETUMOR, @params.getObject<Location>("loc"), world.getId());
			alivetumor.setCurrentHp(alivetumor.getMaxHp() * .25);
			worldParams.getList<Npc>("npcList").add(alivetumor);
			Run(world).wagonRespawnTime -= 10000;
			broadCastPacket(world, new ExShowScreenMessage(NpcStringId.THE_TUMOR_INSIDE_S1_HAS_COMPLETELY_REVIVED_NEKIMUS_STARTED_TO_REGAIN_HIS_ENERGY_AND_IS_DESPERATELY_LOOKING_FOR_HIS_PREY, 2, 8000));
		}
		else if (@event.startsWith("TIMER_TASK_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			long time = ((world.getParameters().getLong("startTime", 0) + (25 * 60 * 1000)) - JSystem.currentTimeMillis()) / 60000;
			if (time == 0)
			{
				conquestConclusion(world);
			}
			else
			{
				if (time == 15)
				{
					foreach (int[] spawn in Each(ROOMS_BOSSES))
					{
						for (int i = 0; i < spawn[6]; i++)
						{
							addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, world.getId());
						}
					}
				}
			}
		}
		else if (@event.startsWith("FINISH_TASK_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			Run(world).conquestEnded = true;
			WorldInstance inst = InstanceManager.getInstance().getInstance(world.getId());
			if (inst != null)
			{
				foreach (Player member in Each(world.getAllowed()))
				{
					QuestState qs = member.getQuestState("Q00697_DefendTheHallOfErosion");
					if ((qs != null) && qs.isCond(1))
					{
						qs.set("defenceDone", 1);
					}
				}

				broadCastPacket(world, new ExShowScreenMessage(NpcStringId.CONGRATULATIONS_YOU_HAVE_SUCCEEDED_AT_S1_S2_THE_INSTANCE_WILL_SHORTLY_EXPIRE, 2, 8000));
				inst.removeNpcs();
				inst.setDuration(5);
			}
		}
	}

	/**
	 * Handles the logic when a {@code Player} interacts with an {@code Npc}.<br>
	 * This method checks if the player has started the quest and teleports them if they talk to specific NPCs.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the interaction.
	 * @return An empty {@code String}.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		QuestState qs = player.getQuestState(qn);
		if (qs == null)
		{
			qs = newQuestState(player);
		}

		if (npcId == ABYSSGAZE)
		{
			enterInstance(player, ENTER_TELEPORT);
		}

		return "";
	}

	/**
	 * This method is called when a {@code Player} enters the aggro range of an {@code Npc}.<br>
	 * It handles specific logic for spawning monsters and killing the NPC if certain conditions are met.
	 * @param npc The {@code Npc} that was entered by the player.
	 * @param player The {@code Player} who entered the aggro range.
	 * @param isSummon A boolean indicating if the action involves a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			if (npc.getId() == 18668)
			{
				for (int i = 0; i < getRandom(1, 4); i++)
				{
					addSpawn(getRandomEntry(MONSTERS), npc.getLocation(), world.getId());
				}

				npc.doDie(npc);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It configures the movement and AI behavior of the spawned entity.<br>
	 * Specific logic is applied to non-moving NPCs and the soul wagon.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		int npcId = npc.getId();
		if (ArrayUtil.contains(NOTMOVE, npcId))
		{
			npc.setRandomWalking(false);
			npc.setImmobilized(true);
		}

		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID) && (npcId == SOULWAGON))
		{
			// npc.asMonster().setPassive(true);
			npc.asMonster().getAI().setIntentionIdle();
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It handles specific logic for unique NPCs like the tumor.<br>
	 * It manages item drops, world state updates, and scheduled respawns.
	 * @param npc The {@code Npc} that was defeated.
	 * @param player The {@code Player} who killed the NPC.
	 * @param isSummon Indicates if the NPC was a summoned entity.
	 */
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			Location loc = npc.getLocation();
			int npcId = npc.getId();
			if (npcId == ALIVETUMOR)
			{
				npc.dropItem(player, 13797, getRandom(2, 5));
				npc.deleteMe();
				Npc deadTumor = addSpawn(DEADTUMOR, loc, world.getId());
				world.setParameter("deadTumor", deadTumor);
				world.getParameters().getList<Npc>("deadTumors").add(deadTumor);
				Run(world).wagonRespawnTime += 10000;
				broadCastPacket(world, new ExShowScreenMessage(NpcStringId.THE_TUMOR_INSIDE_S1_HAS_BEEN_DESTROYED_NTHE_SPEED_THAT_EKIMUS_CALLS_OUT_HIS_PREY_HAS_SLOWED_DOWN, 2, 8000));

				StatSet timerParams = new StatSet();
				timerParams.set("world", world);
				timerParams.set("loc", loc);
				startScriptTimer("TUMOR_REVIVAL_" + deadTumor.getObjectId(), timerParams, Run(world).tumorRespawnTime, null, player);
			}

			if (npcId == 18711)
			{
				Run(world).tumorRespawnTime += 5 * 1000;
			}
		}
	}

	/**
	 * This method is called when a wagon arrives at its destination.<br>
	 * It checks if the required number of coffins have been created.<br>
	 * If the goal is met, it triggers the conquest conclusion.<br>
	 * Otherwise, it broadcasts a message to all players regarding the remaining count.
	 * @param npc The {@code Npc} that triggered the arrival event.
	 * @param world The {@code Instance} where the action occurs.
	 */
	protected void notifyWagonArrived(Npc npc, WorldInstance world)
	{
		Run(world).coffinsCreated++;
		if (Run(world).coffinsCreated == 20)
		{
			conquestConclusion(world);
		}
		else
		{
			Run(world).preawakenedEchmus.broadcastPacket(new NpcSay(Run(world).preawakenedEchmus.getObjectId(), ChatType.SHOUT, Run(world).preawakenedEchmus.getId(), NpcStringId.BRING_MORE_MORE_SOULS));
			ExShowScreenMessage message = new ExShowScreenMessage(NpcStringId.THE_SOUL_COFFIN_HAS_AWAKENED_EKIMUS_IF_S1_MORE_SOUL_COFFIN_S_ARE_CREATED_THE_DEFENSE_OF_THE_HEART_OF_IMMORTALITY_WILL_FAIL, 2, 8000);
			message.addStringParameter(JInteger.toString(maxCoffins - Run(world).coffinsCreated));
			broadCastPacket(world, message);
		}
	}

	/**
	 * Handles the logic for ending a conquest.<br>
	 * This method cancels all active timer tasks in the world.<br>
	 * It broadcasts a failure message to all players.<br>
	 * Finally, it cleans up NPCs and resets the instance duration.
	 * @param world The {@code Instance} object containing the current instance data.
	 */
	protected void conquestConclusion(WorldInstance world)
	{
		int instanceId = world.getId();
		cancelScriptTimers("TIMER_TASK_" + instanceId);
		cancelScriptTimers("FINISH_TASK_" + instanceId);
		cancelScriptTimers("WAGON_SPAWN_" + instanceId);

		broadCastPacket(world, new ExShowScreenMessage(NpcStringId.YOU_HAVE_FAILED_AT_S1_S2_THE_INSTANCE_WILL_SHORTLY_EXPIRE, 2, 8000));

		Run(world).conquestEnded = true;
		WorldInstance inst = InstanceManager.getInstance().getInstance(world.getId());
		if (inst != null)
		{
			inst.removeNpcs();
			inst.setDuration(5);
		}
	}

	/**
	 * Handles logic when a {@code Creature} enters a specific {@code ZoneType}.<br>
	 * This method checks if the creature is an attackable entity.<br>
	 * It specifically handles the arrival of the soul wagon in the world.
	 * @param creature The {@code Creature} that entered the zone.
	 * @param zone The type of the zone entered.
	 */
	public override void onEnterZone(Creature creature, ZoneType zone)
	{
		if (creature.isAttackable())
		{
			Npc npc = creature.asAttackable();
			WorldInstance world = npc.getWorldInstance();
			if ((world != null) && (world.getTemplateId() == INSTANCEID))
			{
				if (npc.getId() == SOULWAGON)
				{
					notifyWagonArrived(npc, world);
					npc.deleteMe();
				}
			}
		}
	}

	/**
	 * Sends a {@code ServerPacket} to all online players in the instance.<br>
	 * It checks if the player is currently inside the correct {@code Instance}.
	 * @param world The {@code Instance} containing the players.
	 * @param packet The {@code ServerPacket} to be sent to each player.
	 */
	protected void broadCastPacket(WorldInstance world, ServerPacket packet)
	{
		foreach (Player player in Each(world.getAllowed()))
		{
			if ((player != null) && player.isOnline() && (player.getInstanceId() == world.getId()))
			{
				player.sendPacket(packet);
			}
		}
	}
}
