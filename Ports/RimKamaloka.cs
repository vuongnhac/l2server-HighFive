#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the logic for the {@code RimKamaloka} instance.<br>
 * It manages specific behaviors, spawns, and interactions within this unique zone.
 * @author Mobius
 */
internal class RimKamaloka : WorldScript
{
	// NPCs.
	private const int START_NPC = 32484;
	private const int REWARDER = 32485;

	// Reset time for all Kamaloka Default: 6:30AM on server time.
	private const int RESET_HOUR = 6;
	private const int RESET_MIN = 30;

	private const int LOCK_TIME = 10;

	// Duration of the instance, minutes.
	private const int DURATION = 20;

	// Time after which instance without players will be destroyed Default: 5 minutes.
	private const int EMPTY_DESTROY_TIME = 5;

	// Time to destroy instance (and eject player away) Default: 10 minutes.
	private const int EXIT_TIME = 10;

	// Maximum level difference between players level and Kamaloka level Default: 5
	private const int MAX_LEVEL_DIFFERENCE = 5;
	private const int RESPAWN_DELAY = 30;
	private const int DESPAWN_DELAY = 10000;

	// Hardcoded instance ids for Kamaloka.
	// @formatter:off
	private static readonly int[] INSTANCE_IDS = new int[] {
		46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56
	};

	// Level of the Kamaloka.
	private static readonly int[] LEVEL = new int[] {
		25, 30, 35, 40, 45, 50, 55, 60, 65, 70, 75
	};

	// Teleport points into instances x, y, z.
	private static readonly Location[] TELEPORTS = new Location[] {
		new Location(10025, -219868, -8021),
		new Location(15617, -219883, -8021),
		new Location(22742, -220079, -7802),
		new Location(8559, -212987, -7802),
		new Location(15867, -212994, -7802),
		new Location(23038, -213052, -8007),
		new Location(9139, -205132, -8007),
		new Location(15943, -205740, -8008),
		new Location(22343, -206237, -7991),
		new Location(41496, -219694, -8759),
		new Location(48137, -219716, -8759)
	};

	private static readonly int[][] KANABIONS = new int[][] {
		new int[] {22452, 22453, 22454},
		new int[] {22455, 22456, 22457},
		new int[] {22458, 22459, 22460},
		new int[] {22461, 22462, 22463},
		new int[] {22464, 22465, 22466},
		new int[] {22467, 22468, 22469},
		new int[] {22470, 22471, 22472},
		new int[] {22473, 22474, 22475},
		new int[] {22476, 22477, 22478},
		new int[] {22479, 22480, 22481},
		new int[] {22482, 22483, 22484}
	};

	private static readonly int[][][] SPAWNLIST = new int[][][] {
		new int[][] {
			new int[] {8971, -219546, -8021},
			new int[] {9318, -219644, -8021},
			new int[] {9266, -220208, -8021},
			new int[] {9497, -220054,-8024}
		},
		new int[][] {
			new int[] {16107, -219574, -8021},
			new int[] {16769, -219885, -8021},
			new int[] {16363, -220219, -8021},
			new int[] {16610, -219523, -8021}
		},
		new int[][] {
			new int[] {23019, -219730, -7803},
			new int[] {23351, -220455, -7803},
			new int[] {23900, -219864, -7803},
			new int[] {23851, -220294, -7803}
		},
		new int[][] {
			new int[] {9514, -212478, -7803},
			new int[] {9236, -213348, -7803},
			new int[] {8868, -212683, -7803},
			new int[] {9719, -213042, -7803}
		},
		new int[][] {
			new int[] {16925, -212811, -7803},
			new int[] {16885, -213199, -7802},
			new int[] {16487, -213339, -7803},
			new int[] {16337, -212529, -7803}
		},
		new int[][] {
			new int[] {23958, -213282, -8009},
			new int[] {23292, -212782, -8012},
			new int[] {23844, -212781, -8009},
			new int[] {23533, -213301, -8009}
		},
		new int[][] {
			new int[] {8828, -205518, -8009},
			new int[] {8895, -205989, -8009},
			new int[] {9398, -205967, -8009},
			new int[] {9393, -205409, -8009}
		},
		new int[][] {
			new int[] {16185, -205472, -8009},
			new int[] {16808, -205929, -8009},
			new int[] {16324, -206042, -8009},
			new int[] {16782, -205454, -8009}
		},
		new int[][] {
			new int[] {23476, -206310, -7991},
			new int[] {23230, -205861, -7991},
			new int[] {22644, -205888, -7994},
			new int[] {23078, -206714, -7991}
		},
		new int[][] {
			new int[] {42981, -219308, -8759},
			new int[] {42320, -220160, -8759},
			new int[] {42434, -219181, -8759},
			new int[] {42101, -219550, -8759},
			new int[] {41859, -220236, -8759},
			new int[] {42881, -219942, -8759}
		},
		new int[][] {
			new int[] {48770, -219304, -8759},
			new int[] {49036, -220190, -8759},
			new int[] {49363, -219814, -8759},
			new int[] {49393, -219102, -8759},
			new int[] {49618, -220490, -8759},
			new int[] {48526, -220493, -8759}
		}
	};

	public static readonly int[][] REWARDERS = new int[][] {
		new int[] {9261, -219862, -8021},
		new int[] {16301, -219806, -8021},
		new int[] {23478, -220079, -7799},
		new int[] {9290, -212993, -7799},
		new int[] {16598, -212997, -7802},
		new int[] {23650, -213051, -8007},
		new int[] {9136, -205733, -8007},
		new int[] {16508, -205737, -8007},
		new int[] {23229, -206316, -7991},
		new int[] {42638, -219781, -8759},
		new int[] {49014, -219737, -8759}
	};

	private static readonly int[][][] REWARDS = new int[][][] {
		new int[][] { // 20-30
			null, // Grade F
			new int[] {13002, 2, 10839, 1}, // Grade D
			new int[] {13002, 2, 10838, 1}, // Grade C
			new int[] {13002, 2, 10837, 1}, // Grade B
			new int[] {13002, 2, 10836, 1}, // Grade A
			new int[] {13002, 2, 12824, 1}, // Grade S
		},
		new int[][] { // 25-35
			null,
			new int[] {13002, 3, 10838, 1},
			new int[] {13002, 3, 10837, 1},
			new int[] {13002, 3, 10836, 1},
			new int[] {13002, 3, 10840, 1},
			new int[] {13002, 3, 12825, 1}
		},
		new int[][] { // 30-40
			null,
			new int[] {13002, 3, 10841, 1},
			new int[] {13002, 3, 10842, 1},
			new int[] {13002, 3, 10843, 1},
			new int[] {13002, 3, 10844, 1},
			new int[] {13002, 3, 12826, 1}
		},
		new int[][] { // 35-45
			null,
			new int[] {13002, 5, 10842, 1},
			new int[] {13002, 5, 10843, 1},
			new int[] {13002, 5, 10844, 1},
			new int[] {13002, 5, 10845, 1},
			new int[] {13002, 5, 12827, 1}
		},
		new int[][] { // 40-50
			null,
			new int[] {13002, 7, 10846, 1},
			new int[] {13002, 7, 10847, 1},
			new int[] {13002, 7, 10848, 1},
			new int[] {13002, 7, 10849, 1},
			new int[] {13002, 7, 12828, 1}
		},
		new int[][] { // 45-55
			null,
			new int[] {13002, 8, 10847, 1},
			new int[] {13002, 8, 10848, 1},
			new int[] {13002, 8, 10849, 1},
			new int[] {13002, 8, 10850, 1},
			new int[] {13002, 8, 12829, 1}
		},
		new int[][] { // 50-60
			null,
			new int[] {13002, 10, 10851, 1},
			new int[] {13002, 10, 10852, 1},
			new int[] {13002, 10, 10853, 1},
			new int[] {13002, 10, 10854, 1},
			new int[] {13002, 10, 12830, 1}
		},
		new int[][] { // 55-65
			null,
			new int[] {13002, 12, 10852, 1},
			new int[] {13002, 12, 10853, 1},
			new int[] {13002, 12, 10854, 1},
			new int[] {13002, 12, 10855, 1},
			new int[] {13002, 12, 12831, 1}
		},
		new int[][] { // 60-70
			null,
			new int[] {13002, 13, 10856, 1},
			new int[] {13002, 13, 10857, 1},
			new int[] {13002, 13, 10858, 1},
			new int[] {13002, 13, 10859, 1},
			new int[] {13002, 13, 12832, 1}
		},
		new int[][] { // 65-75
			null,
			new int[] {13002, 15, 10857, 1},
			new int[] {13002, 15, 10858, 1},
			new int[] {13002, 15, 10859, 1},
			new int[] {13002, 15, 10860, 1},
			new int[] {13002, 15, 12833, 1}
		},
		new int[][] { // 70-80
			null,
			new int[] {13002, 17, 10861, 1},
			new int[] {13002, 17, 12834, 1},
			new int[] {13002, 17, 10862, 1},
			new int[] {13002, 17, 10863, 1},
			new int[] {13002, 17, 10864, 1}
		}
	};
	// @formatter:on

	/**
	 * Private constructor for the {@code RimKamaloka} class.<br>
	 * This constructor initializes the required NPCs and event IDs.<br>
	 * It sets up starting points, talk IDs, and faction interactions.
	 */
	private RimKamaloka()
	{
		addStartNpc(START_NPC);
		addFirstTalkId(START_NPC, REWARDER);
		addTalkId(START_NPC);
		addTalkId(REWARDER);

		foreach (int[] list in Each(KANABIONS))
		{
			addFactionCallId(list[0]);
			addAttackId(list);
			addKillId(list);
		}
	}

	/**
	 * Handles specific events triggered by an {@code Npc} involving a {@code Player}.<br>
	 * This method processes actions like teleporting, rewarding players, and sending HTML messages.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} interacting with the NPC.
	 * @return The HTML message to display or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if ((npc == null) || (player == null))
		{
			return null;
		}

		switch (@event)
		{
			case "npc_rim_maker001.htm":
			case "npc_rim_maker001a.htm":
			case "npc_rim_maker001b.htm":
			case "npc_rim_maker001ba.htm":
			case "npc_rim_maker007.htm":
			case "npc_rim_maker010.htm":
			case "npc_rim_maker011.htm":
			{
				return @event;
			}
			case "Exit":
			{
				try
				{
					WorldInstance world = npc.getWorldInstance();
					if ((world != null) && ArrayUtil.contains(INSTANCE_IDS, world.getTemplateId()) && world.isAllowed(player))
					{
						world.ejectPlayer(player);
					}
				}
				catch (Exception e)
				{
					LOGGER.warning("RimKamaloka: problem with exit: " + e.getMessage());
				}
				break;
			}
			case "Reward":
			{
				try
				{
					WorldInstance world = npc.getWorldInstance();
					if ((world != null) && ArrayUtil.contains(INSTANCE_IDS, world.getTemplateId()) && world.isAllowed(player))
					{
						rewardPlayer(world, npc);
					}
				}
				catch (Exception e)
				{
					LOGGER.warning("RimKamaloka: problem with reward: " + e.getMessage());
				}

				return "npc_rim_gift_giver003.htm";
			}
			case "challenge":
			{
				NpcHtmlMessage htmlPacket = new NpcHtmlMessage(npc.getObjectId());
				string htmltext = getHtm(player, "npc_rim_maker002_" + npc.getCastle().getResidenceId() + ".htm");
				if (!PremiumSystemConfig.PC_CAFE_ENABLED) htmltext = htmltext.replace("; <font color=\"LEVEL\">1000 PC Cafe points</font> are required", "");

				htmlPacket.setHtml(htmltext);
				player.sendPacket(htmlPacket);
				break;
			}
			case "0":
			case "1":
			case "2":
			case "3":
			case "4":
			case "5":
			case "6":
			case "7":
			case "8":
			case "9":
			case "10":
			{
				enterInstance(player, npc, JInteger.parseInt(@event));
				break;
			}
		}

		return null;
	}

	/**
	 * Handles the lock, finish and despawn timers of a Rim Kamaloka world.
	 * @param event The name of the timer event.
	 * @param params The {@code StatSet} holding the instance world.
	 * @param npc The {@code Npc} bound to the timer.
	 * @param player The {@code Player} bound to the timer.
	 */
	public override void onTimerEvent(string @event, StatSet @params, Npc npc, Player player)
	{
		WorldInstance world = @params.getObject<WorldInstance>("world");
		if (@event.startsWith("LOCK_TASK_"))
		{
			if (world != null)
			{
				Calendar reenter = Calendar.getInstance();
				reenter.set(Calendar.MINUTE, RESET_MIN);

				// If time is >= RESET_HOUR - roll to the next day.
				if (reenter.get(Calendar.HOUR_OF_DAY) >= RESET_HOUR)
				{
					reenter.roll(Calendar.DATE, true);
				}

				reenter.set(Calendar.HOUR_OF_DAY, RESET_HOUR);

				SystemMessage sm = new SystemMessage(SystemMessageId.INSTANT_ZONE_S1_S_ENTRY_HAS_BEEN_RESTRICTED_YOU_CAN_CHECK_THE_NEXT_POSSIBLE_ENTRY_TIME_BY_USING_THE_COMMAND_INSTANCEZONE);
				sm.addString(InstanceManager.getInstance().getInstanceName(world.getTemplateId()));

				// Set instance reenter time for all allowed players.
				bool found = false;
				foreach (Player member in Each(world.getAllowed()))
				{
					if ((member != null) && member.isOnline())
					{
						found = true;
						InstanceManager.getInstance().setReenterPenalty(member.getObjectId(), world.getTemplateId(), reenter.getTimeInMillis());
						member.sendPacket(sm);
					}
				}

				if (!found)
				{
					world.setParameter("isFinished", true);
					getSpawnedMobs(world).clear();
					getLastAttack(world).clear();
					cancelScriptTimers("FINISH_TASK_" + world.getId());

					cancelScriptTimers("DESPAWN_TASK_" + world.getId());

					world.destroy();
				}
			}
		}
		else if (@event.startsWith("FINISH_TASK_"))
		{
			if (world != null)
			{
				world.setParameter("isFinished", true);
				cancelScriptTimers("DESPAWN_TASK_" + world.getId());

				getSpawnedMobs(world).clear();
				getLastAttack(world).clear();

				// Destroy instance after EXIT_TIME.
				WorldInstance inst = InstanceManager.getInstance().getInstance(world.getId());
				if (inst != null)
				{
					inst.removeNpcs();
					if (inst.getPlayers().isEmpty())
					{
						inst.setDuration(EMPTY_DESTROY_TIME);
					}
					else
					{
						inst.setDuration(EXIT_TIME);
					}
				}

				// Calculate reward.
				StatSet worldParams = world.getParameters();
				int kanabionsCount = worldParams.getInt("kanabionsCount", 0);
				if (kanabionsCount < 10)
				{
					world.setParameter("grade", 0);
				}
				else
				{
					world.setParameter("grade", JMath.min(((worldParams.getInt("dopplersCount", 0) + (2 * worldParams.getInt("voidersCount", 0))) / kanabionsCount) + 1, 5));
				}

				int index = worldParams.getInt("index", 0);

				// Spawn rewarder NPC.
				addSpawn(REWARDER, REWARDERS[index][0], REWARDERS[index][1], REWARDERS[index][2], 0, false, 0, false, world.getId());
			}
		}
		else if (@event.startsWith("DESPAWN_TASK_"))
		{
			if ((world != null) && !world.getParameters().getBoolean("isFinished", false) && !getLastAttack(world).isEmpty() && !getSpawnedMobs(world).isEmpty())
			{
				long time = JSystem.currentTimeMillis();
				Map<int, long> lastAttack = getLastAttack(world);
				foreach (Npc mob in Each(getSpawnedMobs(world)))
				{
					if ((mob == null) || mob.isDead() || mob.isInvisible())
					{
						continue;
					}

					if (lastAttack.containsKey(mob.getObjectId()) && ((time - lastAttack.get(mob.getObjectId())) > DESPAWN_DELAY))
					{
						mob.deleteMe();
						lock (lastAttack)
						{
							lastAttack.remove(mob.getObjectId());
						}
					}
				}
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} calls another faction.<br>
	 * This method is triggered during interactions between different groups.
	 * @param npc The {@code Npc} receiving the call.
	 * @param caller The {@code Npc} initiating the call.
	 * @param attacker The {@code Player} who attacked, if applicable.
	 * @param isPet Whether the action was performed by a pet.
	 */
	public override void onFactionCall(Npc npc, Npc caller, Player attacker, bool isPet)
	{
		// if ((npc == null) || (caller == null))
		// {
		// return;
		// }

		// if (npc.getId() == caller.getId())
		// {
		// return;
		// }

		// super.onFactionCall(npc, caller, attacker, isPet);
	}

	/**
	 * Handles the interaction when a {@code Player} talks to an {@code Npc}.<br>
	 * It returns the appropriate HTML file based on the NPC type and world status.
	 * @param npc The {@code Npc} that is being interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} representing the path to the HTML file, or {@code null} if no interaction occurs.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		if (npc == null)
		{
			return null;
		}

		int npcId = npc.getId();
		if (npcId == START_NPC)
		{
			return npc.getCastle().getName() + ".htm";
		}
		else if (npcId == REWARDER)
		{
			WorldInstance world = npc.getWorldInstance();
			if ((world != null) && ArrayUtil.contains(INSTANCE_IDS, world.getTemplateId()))
			{
				if (!world.getParameters().getBoolean("isFinished", false))
				{
					return "";
				}

				switch (world.getParameters().getInt("grade", 0))
				{
					case 0:
					{
						return "GradeF.htm";
					}
					case 1:
					{
						return "GradeD.htm";
					}
					case 2:
					{
						return "GradeC.htm";
					}
					case 3:
					{
						return "GradeB.htm";
					}
					case 4:
					{
						return "GradeA.htm";
					}
					case 5:
					{
						return "GradeS.htm";
					}
				}
			}
		}

		return null;
	}

	/**
	 * Determines the HTML file to display when a player talks to an {@code Npc} for the first time.<br>
	 * It checks the unique ID of the {@code Npc} to return specific dialogue files.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} representing the path to the HTML file.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		switch (npcId)
		{
			case START_NPC:
			{
				return "npc_rim_maker001.htm";
			}
			case REWARDER:
			{
				return "npc_rim_gift_giver001.htm";
			}
			default:
			{
				return npcId + ".htm";
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method updates the last attack time and handles special spawning conditions.<br>
	 * It checks if the damage dealt is significant enough to trigger new mob spawns.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt in the current hit.
	 * @param isPet Whether the attack was performed by a pet.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isPet)
	{
		if ((npc == null) || (attacker == null))
		{
			return;
		}

		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && ArrayUtil.contains(INSTANCE_IDS, world.getTemplateId()))
		{
			Map<int, long> lastAttack = getLastAttack(world);
			lock (lastAttack)
			{
				lastAttack.put(npc.getObjectId(), JSystem.currentTimeMillis());
			}

			int maxHp = npc.getMaxHp();
			if (npc.getCurrentHp() == maxHp)
			{
				if (((damage * 100) / maxHp) > 40)
				{
					StatSet @params = world.getParameters();
					int npcId = npc.getId();
					int chance = Rnd.get(100);
					int nextId = 0;

					if (npcId == @params.getInt("KANABION", 0))
					{
						if (chance < 5)
						{
							nextId = @params.getInt("DOPPLER", 0);
						}
					}
					else if (npcId == @params.getInt("DOPPLER", 0))
					{
						if (chance < 5)
						{
							nextId = @params.getInt("DOPPLER", 0);
						}
						else if (chance < 10)
						{
							nextId = @params.getInt("VOIDER", 0);
						}
					}
					else if (npcId == @params.getInt("VOIDER", 0))
					{
						if (chance < 5)
						{
							nextId = @params.getInt("VOIDER", 0);
						}
					}

					if (nextId > 0)
					{
						spawnNextMob(world, npc, nextId, attacker);
					}
				}
			}
		}
	}

	/**
	 * Handles the logic triggered when an {@code Npc} is killed by a {@code Player}.<br>
	 * This method updates kill counts and determines if a new mob should spawn.<br>
	 * It checks specific conditions for bosses like Kanabion, Doppler, and Voider.
	 * @param npc The {@code Npc} that was defeated.
	 * @param player The {@code Player} who dealt the killing blow.
	 * @param isPet Whether the kill was performed by a pet.
	 */
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		if ((npc == null) || (player == null))
		{
			return;
		}

		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && ArrayUtil.contains(INSTANCE_IDS, world.getTemplateId()))
		{
			Map<int, long> lastAttack = getLastAttack(world);
			lock (lastAttack)
			{
				lastAttack.remove(npc.getObjectId());
			}

			StatSet @params = world.getParameters();
			int npcId = npc.getId();
			int chance = Rnd.get(100);
			int nextId = 0;

			if (npcId == @params.getInt("KANABION", 0))
			{
				world.setParameter("kanabionsCount", @params.getInt("kanabionsCount", 0) + 1);
				if (npc.Overhit > 0)
				{
					if (chance < 30)
					{
						nextId = @params.getInt("DOPPLER", 0);
					}
					else if (chance < 40)
					{
						nextId = @params.getInt("VOIDER", 0);
					}
				}
				else if (chance < 15)
				{
					nextId = @params.getInt("DOPPLER", 0);
				}
			}
			else if (npcId == @params.getInt("DOPPLER", 0))
			{
				world.setParameter("dopplersCount", @params.getInt("dopplersCount", 0) + 1);
				if (npc.Overhit > 0)
				{
					if (chance < 30)
					{
						nextId = @params.getInt("DOPPLER", 0);
					}
					else if (chance < 60)
					{
						nextId = @params.getInt("VOIDER", 0);
					}
				}
				else
				{
					if (chance < 10)
					{
						nextId = @params.getInt("DOPPLER", 0);
					}
					else if (chance < 20)
					{
						nextId = @params.getInt("VOIDER", 0);
					}
				}
			}
			else if (npcId == @params.getInt("VOIDER", 0))
			{
				world.setParameter("voidersCount", @params.getInt("voidersCount", 0) + 1);
				if (npc.Overhit > 0)
				{
					if (chance < 50)
					{
						nextId = @params.getInt("VOIDER", 0);
					}
				}
				else if (chance < 20)
				{
					nextId = @params.getInt("VOIDER", 0);
				}
			}

			if (nextId > 0)
			{
				spawnNextMob(world, npc, nextId, player);
			}
		}
	}

	/**
	 * Validates if a {@code Player} meets the requirements to enter an instance.<br>
	 * This method checks for party restrictions, level differences, and re-entry cooldowns.<br>
	 * It also handles {@code PremiumSystemConfig} point deductions if enabled.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @param npc The {@code Npc} interacting with the player.
	 * @param index The specific instance index being requested.
	 * @return {@code true} if all conditions are met, otherwise {@code false}.
	 */
	private bool checkConditions(Player player, Npc npc, int index)
	{
		Party party = player.getParty();
		if (party != null)
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_DUE_TO_THE_PARTY_HAVING_EXCEEDED_THE_LIMIT);
			return false;
		}

		// Get level of the instance.
		int level = LEVEL[index];

		// and client name
		string instanceName = InstanceManager.getInstance().getInstanceName(INSTANCE_IDS[index]);

		// Player level must be in range.
		if (JMath.abs(player.getLevel() - level) > MAX_LEVEL_DIFFERENCE)
		{
			SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
			sm.addPcName(player);
			player.sendPacket(sm);

			NpcHtmlMessage htmlPacket = new NpcHtmlMessage(npc.getObjectId());
			htmlPacket.setHtml(getHtm(player, "npc_rim_maker004.htm"));
			player.sendPacket(htmlPacket);
			return false;
		}

		// Get instances reenter times for player.
		Map<int, long> instanceTimes = InstanceManager.getInstance().getAllInstanceTimes(player);
		if (instanceTimes != null)
		{
			foreach (int id in Each(instanceTimes.keySet()))
			{
				// Find instance with same name (Kamaloka or labyrinth).
				if (!instanceName.equals(InstanceManager.getInstance().getInstanceName(id)))
				{
					continue;
				}

				// If found instance still can't be reentered - exit.
				if (JSystem.currentTimeMillis() < instanceTimes.get(id))
				{
					SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
					sm.addPcName(player);
					player.sendPacket(sm);
					return false;
				}
			}
		}

		if (PremiumSystemConfig.PC_CAFE_ENABLED)
		{
			if (player.P.CafePoints < 1000)
			{
				NpcHtmlMessage htmlPacket = new NpcHtmlMessage(npc.getObjectId());
				htmlPacket.setHtml(getHtm(player, "npc_rim_maker003.htm"));
				player.sendPacket(htmlPacket);
				return false;
			}
			CafePoints.Change(player, -1000);
		}

		return true;
	}

	/**
	 * Handles the logic for a player entering a new instance or re-entering an existing one.<br>
	 * It validates level requirements and checks if the player is already in another zone.<br>
	 * If conditions are met, it creates a new {@code Instance} and teleports the player.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @param npc The {@code Npc} that triggered the entry.
	 * @param index The specific instance index used to determine the template and teleport location.
	 */
	protected void enterInstance(Player player, Npc npc, int index)
	{
		int templateId;
		try
		{
			templateId = INSTANCE_IDS[index];
		}
		catch (IndexOutOfRangeException e)
		{
			return;
		}

		// Check for existing instances for this player.
		WorldInstance tmpWorld = InstanceManager.getInstance().getPlayerInstance(player, false);
		if (tmpWorld != null) // Player already in the instance.
		{
			// But not in kamaloka.
			if (tmpWorld.getTemplateId() != templateId)
			{
				player.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON);
				return;
			}

			// Check for level difference again on reenter.
			if (JMath.abs(player.getLevel() - LEVEL[tmpWorld.getParameters().getInt("index", 0)]) > MAX_LEVEL_DIFFERENCE)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(player);
				player.sendPacket(sm);
				return;
			}

			// Check what instance still exist.
			int worldInstanceId = tmpWorld.getId();
			WorldInstance inst = InstanceManager.getInstance().getInstance(worldInstanceId);
			if (inst != null)
			{
				teleportPlayer(player, TELEPORTS[index], worldInstanceId);
			}
		}
		else // Creating new kamaloka instance.
		{
			if (!checkConditions(player, npc, index))
			{
				return;
			}

			// Creating new instance world, using our instanceId and templateId.
			WorldInstance world = InstanceManager.getInstance().createInstance(InstanceManager.getInstance().getInstanceTemplate(templateId), player);

			// Set index for easy access to the arrays.
			world.setParameter("index", index);
			world.setParameter("spawnedMobs", new Set<Npc>());
			world.setParameter("lastAttack", new Map<int, long>());

			// Spawn NPCs.
			spawnKama(world);
			int worldId = world.getId();
			StatSet @params = new StatSet();
			@params.set("world", world);
			startScriptTimer("FINISH_TASK_" + worldId, @params, DURATION * 60000, null, player);
			startScriptTimer("DESPAWN_TASK_" + worldId, @params, 1000, 1000, null, player);
			startScriptTimer("LOCK_TASK_" + worldId, @params, LOCK_TIME * 60000, null, player);

			world.addAllowed(player);

			teleportPlayer(player, TELEPORTS[index], world.getId());
		}
	}

	/**
	 * This method handles the spawning of monsters in the instance.<br>
	 * It initializes specific monster data based on the current world index.<br>
	 * It iterates through a spawn list to create and start new {@code Spawn} objects.
	 * @param world The {@code Instance} object containing the instance data.
	 */
	private void spawnKama(WorldInstance world)
	{
		int[][] spawnlist;
		int index = world.getParameters().getInt("index", 0);
		world.setParameter("KANABION", KANABIONS[index][0]);
		world.setParameter("DOPPLER", KANABIONS[index][1]);
		world.setParameter("VOIDER", KANABIONS[index][2]);

		try
		{
			Species mob1 = NpcData.getInstance().getTemplate(KANABIONS[index][0]);
			spawnlist = SPAWNLIST[index];

			SpawnPoint spawn;
			foreach (int[] loc in Each(spawnlist))
			{
				spawn = new SpawnPoint(mob1);
				spawn.setInstanceId(world.getId());
				spawn.setXYZ(loc[0], loc[1], loc[2]);
				spawn.setHeading(-1);
				spawn.setRespawnDelay(RESPAWN_DELAY);
				spawn.setAmount(1);
				spawn.startRespawn();
				spawn.doSpawn();
			}
		}
		catch (Exception e)
		{
			LOGGER.warning("RimKamaloka: problem with spawnKama: " + e.getMessage());
		}
	}

	/**
	 * Spawns the next monster in the instance sequence.<br>
	 * It checks if a decayed monster with the correct {@code npcId} already exists to reuse it.<br>
	 * If no such monster is found, it creates a new {@code Monster} from the template.<br>
	 * The new monster is positioned near the {@code oldNpc} and set to attack the {@code player}.
	 * @param world The current instance world context.
	 * @param oldNpc The previous NPC used to determine spawn location and heading.
	 * @param npcId The unique identifier for the monster template to spawn.
	 * @param player The player who triggered the spawn or is being targeted.
	 */
	private void spawnNextMob(WorldInstance world, Npc oldNpc, int npcId, Player player)
	{
		if (world.getParameters().getBoolean("isFinished", false))
		{
			return;
		}

		Npc monster = null;
		Set<Npc> spawnedMobs = getSpawnedMobs(world);
		// The Java server revives a decayed unit of the same kind under a new id; a new one is the same to everybody.
		if (monster == null)
		{
			Species template = NpcData.getInstance().getTemplate(npcId);
			monster = new Npc(template);
			spawnedMobs.add(monster);
		}

		Map<int, long> lastAttack = getLastAttack(world);
		lock (lastAttack)
		{
			lastAttack.put(monster.getObjectId(), JSystem.currentTimeMillis());
		}

		monster.setCurrentHpMp(monster.getMaxHp(), monster.getMaxMp());
		monster.setHeading(oldNpc.getHeading());
		monster.setInstanceById(oldNpc.getInstanceId());
		monster.spawnMe(oldNpc.getX(), oldNpc.getY(), oldNpc.getZ() + 20);
		monster.setRunning();
		monster.addDamageHate(player, 0, 9999);
		monster.getAI().setIntentionAttack(player);
	}

	/**
	 * Grants rewards to all eligible players in the instance.<br>
	 * This method checks if the world is finished and not already rewarded.<br>
	 * It distributes items based on the current grade of the {@code Instance}.
	 * @param world The {@code Instance} instance where rewards are distributed.
	 * @param npc The {@code Npc} associated with the reward distribution.
	 */
	private void rewardPlayer(WorldInstance world, Npc npc)
	{
		StatSet @params = world.getParameters();
		if (!@params.getBoolean("isFinished", false) || @params.getBoolean("isRewarded", false))
		{
			return;
		}

		world.setParameter("isRewarded", true);

		int[][] allRewards = REWARDS[@params.getInt("index", 0)];
		int grade = JMath.min(@params.getInt("grade", 0), allRewards.Length);
		world.setParameter("grade", grade);
		int[] reward = allRewards[grade];
		if (reward == null)
		{
			return;
		}

		foreach (Player player in Each(world.getAllowed()))
		{
			if ((player != null) && player.isOnline())
			{
				player.sendMessage("Grade:" + grade);
				for (int i = 0; i < reward.Length; i += 2)
				{
					player.addItem(ItemProcessType.REWARD, reward[i], reward[i + 1], npc, true);
				}
			}
		}
	}

	/**
	 * Retrieves the spawned mob set stored in the world parameters.
	 * @param world The {@code Instance} holding the parameter.
	 * @return The set of spawned monsters.
	 */
	private Set<Npc> getSpawnedMobs(WorldInstance world)
	{
		return world.getParameters().getObject<Set<Npc>>("spawnedMobs");
	}

	/**
	 * Retrieves the last attack time map stored in the world parameters.
	 * @param world The {@code Instance} holding the parameter.
	 * @return The map of npc object ids to last attack times.
	 */
	private Map<int, long> getLastAttack(WorldInstance world)
	{
		return world.getParameters().getObject<Map<int, long>>("lastAttack");
	}

	/**
	 * This is the entry point for the {@code RimKamaloka} instance.<br>
	 * It initializes a new instance of the class to start the logic.
	 * @param args The command line arguments passed to the application.
	 */

}
