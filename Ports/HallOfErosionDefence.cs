#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

internal class HallOfErosionDefence : WorldScript
{
	private const int INSTANCEID = 120;
	private const int MOUTHOFEKIMUS = 32537;
	private const int TUMOR_ALIVE = 18708;
	private const int TUMOR_DEAD = 32535;
	private const int SEED = 32541;

	/// <summary>Progress of one run. Java keeps it in the script, so a second instance inherits the outcome of the first.</summary>
	private sealed class RunState
	{
		public int tumorKillCount;
		public bool conquestEnded;
		public bool soulwagonSpawned;
		public int seedKills;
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
		-179659,
		211061,
		-12784
	};

	private int[] NOTMOVE = new int[] {
		18667,
		18668,
		18708,
		18709,
		18711,
		TUMOR_DEAD
	};

	private static readonly int[] MONSTERS = new int[] {
		22516,
		22520,
		22522,
		22524,
		22526,
		22532
	};

	private static readonly int[][] SEEDS_SPAWN = new int[][] {
		// @formatter:off
		new int[] {SEED, -178418, 211653, -12029, 49151, 0, 1},
		new int[] {SEED, -178417, 206558, -12029, 16384, 0, 1},
		new int[] {SEED, -180911, 206551, -12029, 16384, 0, 1},
		new int[] {SEED, -180911, 211652, -12029, 49151, 0, 1}
	};

	private static readonly int[][] TUMOR_DEAD_SPAWN = new int[][] {
		new int[] {TUMOR_DEAD, -176036, 210002, -11948, 36863, 0, 1},
		new int[] {TUMOR_DEAD, -176039, 208203, -11948, 28672, 0, 1},
		new int[] {TUMOR_DEAD, -183288, 208205, -11948, 4096, 0, 1},
		new int[] {TUMOR_DEAD, -183290, 210004, -11948, 61439, 0, 1}
	};

	protected static readonly int[][] TUMOR_ALIVE_SPAWN = new int[][] {
		new int[] {TUMOR_ALIVE, -176036, 210002, -11948, 36863, 0, 1},
		new int[] {TUMOR_ALIVE, -176039, 208203, -11948, 28672, 0, 1},
		new int[] {TUMOR_ALIVE, -183288, 208205, -11948, 4096, 0, 1},
		new int[] {TUMOR_ALIVE, -183290, 210004, -11948, 61439, 0, 1}
	};

	private static readonly int[][] ROOMS_MOBS = new int[][] {
		new int[] {22516, -180364, 211944, -12019, 0, 60, 1},
		new int[] {22516, -181616, 211413, -12015, 0, 60, 1},
		new int[] {22520, -181404, 211042, -12023, 0, 60, 1},
		new int[] {22522, -181558, 212227, -12035, 0, 60, 1},
		new int[] {22522, -180459, 212322, -12018, 0, 60, 1},
		new int[] {22524, -180428, 211180, -12014, 0, 60, 1},
		new int[] {22524, -180718, 212162, -12028, 0, 60, 1},

		new int[] {22532, -183114, 209397, -11923, 0, 60, 1},
		new int[] {22532, -182917, 210495, -11925, 0, 60, 1},
		new int[] {22516, -183918, 210225, -11934, 0, 60, 1},
		new int[] {22532, -183862, 209909, -11932, 0, 60, 1},
		new int[] {22532, -183246, 210631, -11923, 0, 60, 1},
		new int[] {22522, -182971, 210522, -11924, 0, 60, 1},
		new int[] {22522, -183485, 209406, -11921, 0, 60, 1},

		new int[] {22516, -183032, 208822, -11923, 0, 60, 1},
		new int[] {22516, -182709, 207817, -11929, 0, 60, 1},
		new int[] {22520, -182964, 207746, -11924, 0, 60, 1},
		new int[] {22520, -183385, 208847, -11922, 0, 60, 1},
		new int[] {22526, -183684, 208847, -11926, 0, 60, 1},
		new int[] {22526, -183530, 208725, -11926, 0, 60, 1},
		new int[] {22532, -183968, 207603, -11928, 0, 60, 1},
		new int[] {22532, -183608, 208567, -11926, 0, 60, 1},

		new int[] {22526, -181471, 207159, -12020, 0, 60, 1},
		new int[] {22526, -180213, 207042, -12013, 0, 60, 1},
		new int[] {22532, -180213, 206506, -12010, 0, 60, 1},
		new int[] {22532, -181720, 206643, -12016, 0, 60, 1},
		new int[] {22516, -181743, 206643, -12018, 0, 60, 1},
		new int[] {22516, -181028, 205739, -12030, 0, 60, 1},
		new int[] {22520, -181431, 205980, -12040, 0, 60, 1},

		new int[] {22524, -178964, 207168, -12014, 0, 60, 1},
		new int[] {22524, -177658, 207037, -12019, 0, 60, 1},
		new int[] {22522, -177730, 206558, -12016, 0, 60, 1},
		new int[] {22522, -179132, 206650, -12011, 0, 60, 1},
		new int[] {22526, -179132, 206155, -12017, 0, 60, 1},
		new int[] {22526, -178277, 205754, -12031, 0, 60, 1},
		new int[] {22516, -178716, 205802, -12020, 0, 60, 1},

		new int[] {22532, -176565, 207839, -11929, 0, 60, 1},
		new int[] {22532, -176281, 208822, -11923, 0, 60, 1},
		new int[] {22520, -175791, 208804, -11923, 0, 60, 1},
		new int[] {22520, -176259, 207689, -11923, 0, 60, 1},
		new int[] {22526, -175849, 207508, -11929, 0, 60, 1},
		new int[] {22526, -175453, 208250, -11930, 0, 60, 1},
		new int[] {22524, -175738, 207914, -11946, 0, 60, 1},

		new int[] {22526, -176339, 209425, -11923, 0, 60, 1},
		new int[] {22526, -176586, 210424, -11928, 0, 60, 1},
		new int[] {22516, -176586, 210546, -11923, 0, 60, 1},
		new int[] {22516, -175847, 209365, -11922, 0, 60, 1},
		new int[] {22520, -175496, 209498, -11924, 0, 60, 1},
		new int[] {22520, -175538, 210252, -11940, 0, 60, 1},
		new int[] {22524, -175527, 209744, -11928, 0, 60, 1},

		new int[] {22520, -177940, 210876, -12005, 0, 60, 1},
		new int[] {22520, -178935, 210903, -12018, 0, 60, 1},
		new int[] {22522, -179331, 211365, -12013, 0, 60, 1},
		new int[] {22522, -177637, 211579, -12015, 0, 60, 1},
		new int[] {22526, -177837, 212356, -12037, 0, 60, 1},
		new int[] {22526, -179030, 212261, -12018, 0, 60, 1},
		new int[] {22532, -178367, 212328, -12031, 0, 60, 1},
		new int[] {18667, -179664, 209443, -12476, 16384, 120, 1},
		new int[] {18711, -179093, 209738, -12480, 40279, 120, 1},
		new int[] {18667, -178248, 209688, -12479, 24320, 120, 1},
		new int[] {18668, -177998, 209100, -12480, 16304, 120, 1},
		new int[] {18711, -178246, 208493, -12480, 8968, 120, 1},
		new int[] {18668, -178808, 208339, -12480, -1540, 120, 1},
		new int[] {18711, -179663, 208738, -12480, 0, 120, 1},
		new int[] {18711, -180498, 208330, -12467, 3208, 120, 1},
		new int[] {18667, -181070, 208502, -12467, -7552, 120, 1},
		new int[] {18668, -181310, 209097, -12467, -16408, 120, 1},
		new int[] {18711, -181069, 209698, -12467, -24792, 120, 1},
		new int[] {18668, -180228, 209744, -12467, 25920, 120, 1}
		// @formatter:on
	};

	/**
	 * Initializes the default settings for the {@code HallOfErosionDefence} instance.<br>
	 * This constructor registers the required NPCs, talk IDs, and spawn behaviors.<br>
	 * It also sets the initial respawn time for tumors.
	 */
	public HallOfErosionDefence()
	{
		addStartNpc(MOUTHOFEKIMUS);
		addTalkId(MOUTHOFEKIMUS);
		addStartNpc(TUMOR_DEAD);
		addTalkId(TUMOR_DEAD);

		addSpawnId(NOTMOVE);
		addSpawnId(SEED);

		addAggroRangeEnterId(18668);

		addKillId(TUMOR_ALIVE);
		addKillId(SEED);
		addKillId(18711);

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
	 * Verifies if the {@code Player} meets all requirements to enter the instance.<br>
	 * This method checks for GM status, party leadership, and group size limits.<br>
	 * It also validates that every member is within the correct level range and location.<br>
	 * Finally, it ensures all members have completed the required quest conditions.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @return {@code true} if all conditions are met; {@code false} otherwise.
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

		CommandChannel channel = party.getCommandChannel();
		if (channel == null)
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_BECAUSE_YOU_ARE_NOT_ASSOCIATED_WITH_THE_CURRENT_COMMAND_CHANNEL);
			return false;
		}

		if (channel.getLeader() != player)
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return false;
		}

		int memberSize = channel.getMembers().size();
		if ((memberSize < GraciaSeedsConfig.EROSION_DEFENCE_MIN_PLAYERS) || (memberSize > GraciaSeedsConfig.EROSION_DEFENCE_MAX_PLAYERS))// 18 27
		{
			channel.broadcastPacket(new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY));
			return false;
		}

		foreach (Player partyMember in Each(channel.getMembers()))
		{
			int memberLevel = partyMember.getLevel();
			if ((memberLevel < 75) || (memberLevel > 85))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(partyMember);
				channel.broadcastPacket(sm);
				return false;
			}

			if (!LocationUtil.checkIfInRange(1000, player, partyMember, true))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(partyMember);
				channel.broadcastPacket(sm);
				return false;
			}

			if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(partyMember, INSTANCEID))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
				sm.addPcName(partyMember);
				channel.broadcastPacket(sm);
				return false;
			}

			QuestState qs = partyMember.getQuestState("Q00697_DefendTheHallOfErosion");
			if ((qs == null) || !qs.isCond(1))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_QUEST_REQUIREMENT_IS_NOT_SUFFICIENT_AND_CANNOT_BE_ENTERED);
				sm.addPcName(partyMember);
				channel.broadcastPacket(sm);
				return false;
			}
		}

		return true;
	}

	/**
	 * Moves a {@code Player} into the instance at the specified coordinates.<br>
	 * This method checks if the player meets the requirements to start the dungeon.<br>
	 * It creates a new {@code Instance} and teleports all party members if applicable.<br>
	 * The instance logic is initialized and tumors are spawned upon entry.
	 * @param player The {@code Player} who is entering the instance.
	 * @param coords The {@code int[]} array containing the target coordinates.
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
			world.setParameter("alivetumor", new List<Npc>());
			world.setParameter("deadTumors", new List<Npc>());
			world.setParameter("startTime", JSystem.currentTimeMillis());
			LOGGER.info("Hall Of Erosion Defence started " + INSTANCEID + " Instance: " + world.getId() + " created by player: " + player.getName());
			Party party = player.getParty();
			if (party != null)
			{
				foreach (Player partyMember in Each(party.isInCommandChannel() ? party.getCommandChannel().getMembers() : party.getMembers()))
				{
					teleportPlayer(partyMember, coords, world);
					world.addAllowed(partyMember);
				}
			}
			else
			{
				teleportPlayer(player, coords, world);
				world.addAllowed(player);
			}

			StatSet @params = new StatSet();
			@params.set("world", world);
			startScriptTimer("FINISH_TASK_" + world.getId(), @params, 20 * 60000, null, player);
			runTumors(world, player);
		}
	}

	/**
	 * This method initializes and spawns various entities within the instance.<br>
	 * It populates the {@code npcList}, {@code deadTumors}, and {@code alivetumor} parameters.<br>
	 * It also schedules delayed events for tumor regeneration and revival.
	 * @param world The {@code Instance} object containing the instance data.
	 * @param player The {@code Player} the instance timers are bound to.
	 */
	protected void runTumors(WorldInstance world, Player player)
	{
		int instanceId = world.getId();
		foreach (int[] spawn in Each(ROOMS_MOBS))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				List<Npc> npcList = new();
				world.setParameter("npcList", npcList);
				Npc npc = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, instanceId).asAttackable();
				SpawnPoint npcSpawn = npc.getSpawn();
				npcSpawn.setRespawnDelay(spawn[5]);
				npcSpawn.setAmount(1);
				if (spawn[5] > 0)
				{
					npcSpawn.startRespawn();
				}
				else
				{
					npcSpawn.stopRespawn();
				}

				npcList.add(npc);
			}
		}

		List<Npc> deadTumors = world.getParameters().getList<Npc>("deadTumors");
		foreach (int[] spawn in Each(TUMOR_DEAD_SPAWN))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				Npc npc = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, instanceId);
				deadTumors.add(npc);
				startScriptTimer("COFFIN_SPAWN_" + npc.getObjectId(), 1000, npc, player);
			}
		}

		foreach (int[] spawn in Each(SEEDS_SPAWN))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, instanceId);
			}
		}

		StatSet @params = new StatSet();
		@params.set("world", world);
		startScriptTimer("ALIVE_TUMORS_" + instanceId, @params, 180 * 1000, null, player);
		broadCastPacket(world, new ExShowScreenMessage(NpcStringId.YOU_CAN_HEAR_THE_UNDEAD_OF_EKIMUS_RUSHING_TOWARD_YOU_S1_S2_IT_HAS_NOW_BEGUN, 2, 8000));
	}

	/**
	 * Removes all dead tumors from the world.<br>
	 * This method iterates through the {@code deadTumors} list in the {@code Instance} object.<br>
	 * It deletes each {@code Npc} and then clears the list.
	 * @param world The {@code Instance} containing the tumors to be removed.
	 */
	protected void stopDeadTumors(WorldInstance world)
	{
		List<Npc> deadTumors = world.getParameters().getList<Npc>("deadTumors");
		if (!deadTumors.isEmpty())
		{
			foreach (Npc npc in Each(deadTumors))
			{
				if (npc != null)
				{
					npc.deleteMe();
				}
			}
		}

		deadTumors.clear();
	}

	/**
	 * Handles specific events triggered within the instance.<br>
	 * This method processes logic such as warping players through tumors.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} involved in the event.
	 * @param player The {@code Player} involved in the event.
	 * @return A {@code String} representing the result of the event.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = InstanceManager.getInstance().getPlayerInstance(player, false);
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			if (@event.startsWith("warp"))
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
		// The coffin timers carry only their tumor: Java looks for the instance in missing parameters and fails there.
		WorldInstance world = @params?.getObject<WorldInstance>("world") ?? npc?.getWorldInstance();
		if (world == null)
		{
			return;
		}

		if (@event.startsWith("FINISH_TASK_"))
		{
			if (world != null)
			{
				Run(world).conquestEnded = true;
				WorldInstance inst = InstanceManager.getInstance().getInstance(world.getId());
				if (inst != null)
				{
					foreach (Player member in Each(world.getAllowed()))
					{
						if (member != null)
						{
							QuestState qs = member.getQuestState("Q00697_DefendTheHallOfErosion");
							if ((qs != null) && qs.isCond(1))
							{
								qs.set("defenceDone", 1);
							}
						}
					}

					broadCastPacket(world, new ExShowScreenMessage(NpcStringId.CONGRATULATIONS_YOU_HAVE_SUCCEEDED_AT_S1_S2_THE_INSTANCE_WILL_SHORTLY_EXPIRE, 2, 8000));
					inst.removeNpcs();
					inst.setDuration(5);
				}
			}
		}
		else if (@event.startsWith("COFFIN_SPAWN_"))
		{
			if (Run(world).conquestEnded)
			{
				return;
			}

			List<Npc> deadTumors = npc.getWorldInstance().getParameters().getList<Npc>("deadTumors");
			for (int i = 0; i < 4; i++)
			{
				deadTumors.add(addSpawn(18709, npc.getLocation(), npc.getInstanceId()));
			}
		}
		else if (@event.startsWith("ALIVE_TUMORS_"))
		{
			if (!Run(world).conquestEnded)
			{
				stopDeadTumors(world);
				int instanceId = world.getId();
				List<Npc> alivetumor = world.getParameters().getList<Npc>("alivetumor");
				foreach (int[] spawn in Each(TUMOR_ALIVE_SPAWN))
				{
					for (int i = 0; i < spawn[6]; i++)
					{
						alivetumor.add(addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, instanceId));
					}
				}

				broadCastPacket(world, new ExShowScreenMessage(NpcStringId.THE_TUMOR_INSIDE_S1_HAS_COMPLETELY_REVIVED_NRECOVERED_NEARBY_UNDEAD_ARE_SWARMING_TOWARD_SEED_OF_LIFE, 2, 8000));
			}
		}
		else if (@event.startsWith("TUMOR_REVIVAL_"))
		{
			StatSet worldParams = world.getParameters();
			Npc currentTumor = worldParams.getObject<Npc>("deadTumor");
			currentTumor.deleteMe();
			worldParams.getList<Npc>("alivetumor").add(addSpawn(TUMOR_ALIVE, currentTumor.getLocation(), world.getId()));
			broadCastPacket(world, new ExShowScreenMessage(NpcStringId.THE_TUMOR_INSIDE_S1_HAS_COMPLETELY_REVIVED_NRECOVERED_NEARBY_UNDEAD_ARE_SWARMING_TOWARD_SEED_OF_LIFE, 2, 8000));
		}
	}

	/**
	 * Handles the logic when a {@code Player} interacts with an {@code Npc}.<br>
	 * This method checks if the NPC is specific to trigger instance entry.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the interaction.
	 * @return A {@code String} representing the result of the action.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		if (npc.getId() == MOUTHOFEKIMUS)
		{
			enterInstance(player, ENTER_TELEPORT);
			return "";
		}

		return "";
	}

	/**
	 * This method is called when a {@code Player} enters the aggro range of an {@code Npc}.<br>
	 * It handles specific logic for spawning monsters and deleting the source NPC.
	 * @param npc The {@code Npc} that was entered by the player.
	 * @param player The {@code Player} who entered the aggro range.
	 * @param isSummon A boolean indicating if the action was triggered by a summon.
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

				npc.deleteMe();
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It configures the movement and behavior of specific NPCs based on their IDs.<br>
	 * It also updates world parameters for certain NPC types.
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

		if (npcId == SEED)
		{
			npc.disableCoreAI(true);
		}

		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			if (npcId == TUMOR_DEAD)
			{
				world.setParameter("tag", world.getParameters().getInt("tag", -1) + 1);
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is killed by a {@code Player}.<br>
	 * This method manages item drops and tumor respawn mechanics.<br>
	 * It also broadcasts messages to the instance world.
	 * @param npc The {@code Npc} that was defeated.
	 * @param player The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			int npcId = npc.getId();
			if (npcId == TUMOR_ALIVE)
			{
				npc.dropItem(player, 13797, getRandom(2, 5));
				npc.deleteMe();
				notifyTumorDeath(npc, world);
				Npc deadTumor = addSpawn(TUMOR_DEAD, npc.getLocation(), world.getId());
				world.setParameter("deadTumor", deadTumor);
				world.getParameters().getList<Npc>("deadTumors").add(deadTumor);
				broadCastPacket(world, new ExShowScreenMessage(NpcStringId.THE_TUMOR_INSIDE_S1_HAS_BEEN_DESTROYED_NTHE_NEARBY_UNDEAD_THAT_WERE_ATTACKING_SEED_OF_LIFE_START_LOSING_THEIR_ENERGY_AND_RUN_AWAY, 2, 8000));
				StatSet @params = new StatSet();
				@params.set("world", world);
				startScriptTimer("TUMOR_REVIVAL_" + deadTumor.getObjectId(), @params, Run(world).tumorRespawnTime, null, player);
			}

			if (npcId == 18711)
			{
				Run(world).tumorRespawnTime += 5 * 1000;
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is killed by another {@code Npc}.<br>
	 * This method increments the seed kill count and checks for conquest completion.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Npc} that performed the kill.
	 */
	public override void onKillByMob(Npc npc, Npc killer)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			Run(world).seedKills++;
			if (Run(world).seedKills >= 1)
			{
				conquestConclusion(world);
			}
		}
	}

	/**
	 * Updates the kill count for tumors.<br>
	 * Spawns a special NPC if four tumors are defeated.<br>
	 * Sends a shout message to all players when the new NPC appears.
	 * @param npc The {@code Npc} that was just killed.
	 * @param world The {@code Instance} where the event occurs.
	 */
	private void notifyTumorDeath(Npc npc, WorldInstance world)
	{
		Run(world).tumorKillCount++;
		if ((Run(world).tumorKillCount == 4) && !Run(world).soulwagonSpawned)
		{
			Run(world).soulwagonSpawned = true;
			Npc soul = addSpawn(25636, npc.getLocation(), world.getId());
			soul.broadcastPacket(new NpcSay(soul.getObjectId(), ChatType.SHOUT, soul.getId(), NpcStringId.HA_HA_HA));
		}
	}

	/**
	 * Handles the logic for ending a conquest.<br>
	 * It cancels any active tasks and notifies players of the failure.<br>
	 * The method also updates the instance duration and removes NPCs.
	 * @param world The {@code Instance} object containing the current instance data.
	 */
	private void conquestConclusion(WorldInstance world)
	{
		int instanceId = world.getId();
		cancelScriptTimers("FINISH_TASK_" + instanceId);

		broadCastPacket(world, new ExShowScreenMessage(NpcStringId.YOU_HAVE_FAILED_AT_S1_S2_THE_INSTANCE_WILL_SHORTLY_EXPIRE, 2, 8000));
		Run(world).conquestEnded = true;
		WorldInstance inst = InstanceManager.getInstance().getInstance(instanceId);
		if (inst != null)
		{
			inst.removeNpcs();
			inst.setDuration(5);
		}
	}

	/**
	 * Sends a specific packet to all valid players in the instance.<br>
	 * It checks if the player is online and belongs to the correct {@code Instance}.
	 * @param world The current {@code Instance} context.
	 * @param packet The {@code ServerPacket} to be sent to the players.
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
