#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the logic and behavior for Tully's Workshop.<br>
 * This class handles the specific mechanics and scripts associated with this zone.
 * @author GKR, Mobius
 */
internal class TullyWorkshop : WorldScript
{
	// NPCs
	private const int AGENT = 32372;
	private const int CUBE_68 = 32467;
	private const int DORIAN = 32373;
	private const int DARION = 25603;
	private const int TULLY = 25544;
	private const int DWARVEN_GHOST = 32370;
	private const int TOMBSTONE = 32344;
	private const int INGENIOUS_CONTRAPTION = 32371;
	private const int PILLAR = 18506;
	// private static final int BRIDGE_CONTROLLER = 32468;
	private const int TIMETWISTER_GOLEM = 22392;
	private static readonly int[] SIN_WARDENS = new int[] {
		22423,
		22431
	};
	private const int SERVANT_FIRST = 22405;
	private const int SERVANT_LAST = 22410;
	private const int TEMENIR = 25600;
	private const int DRAXIUS = 25601;
	private const int KIRETCENAH = 25602;

	// Items
	private static readonly int[] REWARDS = new int[] {
		10427,
		10428,
		10429,
		10430,
		10431
	};

	// 7 for 6th floor and 10 for 8th floor
	private static readonly int[] DEATH_COUNTS = new int[] {
		7,
		10
	};

	private const byte STATE_OPEN = 0;
	private const byte STATE_CLOSE = 1;

	// Zone
	private readonly ZoneType DAMAGE_ZONE = ZoneManager.getInstance().getZoneById(200011);

	// They teleport players to Master Zelos (22377), Zelos' Minions (22378, 22379), and Tully's Toy (22383).
	private static readonly int[] TELEPORTING_MONSTERS = new int[] {
		22377,
		22378,
		22379,
		22383
	};

	private static readonly Map<int, int[]> TULLY_DOORLIST = new();
	private static readonly Map<int, Location[]> TELE_COORDS = new();

	protected int countdownTime;
	private int nextServantIdx = 0;
	private int killedFollowersCount = 0;
	private bool allowServantSpawn = true;
	private bool allowAgentSpawn = true;
	private bool allowAgentSpawn_7th = true;
	private bool is7thFloorAttackBegan = false;

	// NPCs, spawned after Tully's death are stored here
	protected List<Npc> postMortemSpawn = new();
	protected Set<int> brokenContraptions = new Set<int>();
	protected Set<int> rewardedContraptions = new();
	protected Set<int> talkedContraptions = new();

	private readonly List<Npc> spawnedFollowers = new();
	private readonly List<Npc> spawnedFollowerMinions = new();
	private Npc spawnedAgent = null;
	private SpawnPoint pillarSpawn = null;

	private readonly int[][] deathCount = new int[][] {new int[4], new int[4]};

	// They are spawned after Tully's Death. Format: npcId, x, y, z, heading, despawn_time
	// @formatter:off
	private static readonly int[][] POST_MORTEM_SPAWNLIST = new int[][] {
		// Ingenious Contraption
		new int[] {
			32371, -12524, 273932, -9014, 49151, 0
		},
		// Ingenious Contraption
		new int[] {
			32371, -10831, 273890, -9040, 81895, 0
		},
		// Ingenious Contraption
		new int[] {
			32371, -10817, 273986, -9040, -16452, 0
		},
		// Ingenious Contraption
		new int[] {
			32371, -13773, 275119, -9040, 8428, 49151, 0
		},
		// Ingenious Contraption
		new int[] {
			32371, -11547, 271772, -9040, -19124, 0
		},
		// Failed Experimental Timetwister Golem
		new int[] {
			 22392, -10832, 273808, -9040, 0, 0
		},
		// Failed Experimental Timetwister Golem
		new int[] {
			22392, -10816, 274096, -9040, 14964, 0
		},
		// Failed Experimental Timetwister Golem
		new int[] {
			22392, -13824, 275072, -9040, -24644, 0
		},
		// Failed Experimental Timetwister Golem
		new int[] {
			22392, -11504, 271952, -9040, 9328, 0
		},
		// Failed Experimental Timetwister Golem
		new int[] {
			22392, -11680, 275353, -9040, 0, 0
		},
		// Failed Experimental Timetwister Golem
		new int[] {
			22392, -12388, 271668, -9040, 0, 0
		},
		// Old Dwarven Ghost
		new int[] {
			32370, -11984, 272928, -9040, 23644, 900000
		},
		// Old Dwarven Ghost
		new int[] {
			32370, -14643, 274588, -9040, 49152, 0
		},
		// Spooky Tombstone
		new int[] {
			32344, -14756, 274788, -9040, -13868, 0
		}
	};

	// Format: npcId, x, y, z, heading
	private static readonly int[][] SPAWNLIST_7TH_FLOOR = new int[][] {
		new int[] {
			25602, -12528, 279488, -11622, 16384
		},
		new int[] {
			25600, -12736, 279681, -11622, 0
		},
		new int[] {
			25601, -12324, 279681, -11622, 32768
		},
		new int[] {
			25599, -12281, 281497, -11935, 49151
		},
		new int[] {
			25599, -11903, 281488, -11934, 49151
		},
		new int[] {
			25599, -11966, 277935, -11936, 16384
		},
		new int[] {
			25599, -12334, 277935, -11936, 16384
		},
		new int[] {
			25599, -12739, 277935, -11936, 16384
		},
		new int[] {
			25599, -13063, 277934, -11936, 16384
		},
		new int[] {
			25599, -13077, 281506, -11935, 49151
		},
		new int[] {
			25599, -12738, 281503, -11935, 49151
		},
		new int[] {
			25597, -11599, 281323, -11933, -23808
		},
		new int[] {
			25597, -11381, 281114, -11934, -23808
		},
		new int[] {
			25597, -11089, 280819, -11934, -23808
		},
		new int[] {
			25597, -10818, 280556, -11934, -23808
		},
		new int[] {
			25597, -10903, 278798, -11934, 25680
		},
		new int[] {
			25597, -11134, 278558, -11934, 25680
		},
		new int[] {
			25597, -11413, 278265, -11934, 25680
		},
		new int[] {
			25597, -11588, 278072, -11935, 25680
		},
		new int[] {
			25597, -13357, 278058, -11935, 9068
		},
		new int[] {
			25597, -13617, 278289, -11935, 9068
		},
		new int[] {
			25597, -13920, 278567, -11935, 9068
		},
		new int[] {
			25597, -14131, 278778, -11936, 9068
		},
		new int[] {
			25597, -14184, 280545, -11936, -7548
		},
		new int[] {
			25597, -13946, 280792, -11936, -7548
		},
		new int[] {
			25597, -13626, 281105, -11936, -7548
		},
		new int[] {
			25597, -13386, 281360, -11935, -7548
		},
		new int[] {
			25598, -10697, 280244, -11936, 32768
		},
		new int[] {
			25598, -10702, 279926, -11936, 32768
		},
		new int[] {
			25598, -10722, 279470, -11936, 32768
		},
		new int[] {
			25598, -10731, 279126, -11936, 32768
		},
		new int[] {
			25598, -14284, 279140, -11936, 0
		},
		new int[] {
			25598, -14286, 279464, -11936, 0
		},
		new int[] {
			25598, -14290, 279909, -11935, 0
		},
		new int[] {
			25598, -14281, 280229, -11936, 0
		}
	};

	// Zone ID's for rooms
	private static readonly int[][] SPAWN_ZONE_DEF = new int[][] {
		// 6th floor
		new int[] {
			200012, 200013, 200014, 200015
		},
		// 8th floor
		new int[] {
			200016, 200017, 200018, 200019
		}
	};

	private static readonly int[][] AGENT_COORDINATES = new int[][] {
		// 6th floor room 1
		new int[] {
			-13312, 279172, -13599, -20300
		},
		// 6th floor room 2
		new int[] {
			-11696, 280208, -13599, 13244
		},
		// 6th floor room 3
		new int[] {
			-13008, 280496, -13599, 27480
		},
		// 6th floor room 4
		new int[] {
			-11984, 278880, -13599, -4472
		},
		// 8th floor room 1
		new int[] {
			-13312, 279172, -10492, -20300
		},
		// 8th floor room 2
		new int[] {
			-11696, 280208, -10492, 13244
		},
		// 8th floor room 3
		new int[] {
			-13008, 280496, -10492, 27480
		},
		// 8th floor room 4
		new int[] {
			-11984, 278880, -10492, -4472
		}
	};

	private static readonly int[][] SERVANT_COORDINATES = new int[][] {
		// 6th floor room 1
		new int[] {
			-13214, 278493, -13601, 0
		},
		// 6th floor room 2
		new int[] {
			-11727, 280711, -13601, 0
		},
		// 6th floor room 3
		new int[] {
			-13562, 280175, -13601, 0
		},
		// 6th floor room 4
		new int[] {
			-11514, 278592, -13601, 0
		},
		// 8th floor room 1
		new int[] {
			-13370, 278459, -10497, 0
		},
		// 8th floor room 2
		new int[] {
			-11984, 280894, -10497, 0
		},
		// 8th floor room 3
		new int[] {
			-14050, 280312, -10497, 0
		},
		// 8th floor room 4
		new int[] {
			-11559, 278725, -10495, 0
		}
	};

	private static readonly int[][] CUBE_68_TELEPORTS = new int[][] {
		// to 6th floor
		new int[] {
			-12176, 279696, -13596
		},
		// to 8th floor
		new int[] {
			-12176, 279696, -10492
		},
		// to roof
		new int[] {
			21935, 243923, 11088
		}
	};

	static TullyWorkshop()
	{
		TULLY_DOORLIST.put(18445, new int[] { 19260001, 19260002 });
		TULLY_DOORLIST.put(18446, new int[] { 19260003 });
		TULLY_DOORLIST.put(18447, new int[] { 19260003, 19260004, 19260005 });
		TULLY_DOORLIST.put(18448, new int[] { 19260006, 19260007 });
		TULLY_DOORLIST.put(18449, new int[] { 19260007, 19260008 });
		TULLY_DOORLIST.put(18450, new int[] { 19260010 });
		TULLY_DOORLIST.put(18451, new int[] { 19260011, 19260012 });
		TULLY_DOORLIST.put(18452, new int[] { 19260009, 19260011 });
		TULLY_DOORLIST.put(18453, new int[] { 19260014, 19260023, 19260013 });
		TULLY_DOORLIST.put(18454, new int[] { 19260015, 19260023 });
		TULLY_DOORLIST.put(18455, new int[] { 19260016 });
		TULLY_DOORLIST.put(18456, new int[] { 19260017, 19260018 });
		TULLY_DOORLIST.put(18457, new int[] { 19260021, 19260020 });
		TULLY_DOORLIST.put(18458, new int[] { 19260022 });
		TULLY_DOORLIST.put(18459, new int[] { 19260018 });
		TULLY_DOORLIST.put(18460, new int[] { 19260051 });
		TULLY_DOORLIST.put(18461, new int[] { 19260052 });
		// 18455, second instance with x == -14610
		TULLY_DOORLIST.put(99999, new int[] { 19260019 });

		TELE_COORDS.put(32753, new Location[] {
			new Location(-12700, 273340, -13600),
			new Location(0, 0, 0)
		});
		TELE_COORDS.put(32754, new Location[] {
			new Location(-13246, 275740, -11936),
			new Location(-12894, 273900, -15296)
		});
		TELE_COORDS.put(32755, new Location[] {
			new Location(-12798, 273458, -10496),
			new Location(-12718, 273490, -13600)
		});
		TELE_COORDS.put(32756, new Location[] {
			new Location(-13500, 275912, -9032),
			new Location(-13246, 275740, -11936)
		});
	}
	// @formatter:on

	/**
	 * Initializes the {@code TullyWorkshop} script.<br>
	 * This constructor registers all necessary NPCs, talk IDs, and kill IDs.<br>
	 * It also sets up initial spawn data and death counters.
	 */
	public TullyWorkshop()
	{
		addStartNpc(DORIAN);
		addTalkId(DORIAN);

		foreach (int npcId in Each(TULLY_DOORLIST.keySet()))
		{
			if (npcId != 99999)
			{
				addFirstTalkId(npcId);
				addStartNpc(npcId);
				addTalkId(npcId);
			}
		}

		foreach (int npcId in Each(TELE_COORDS.keySet()))
		{
			addStartNpc(npcId);
			addTalkId(npcId);
		}

		foreach (int monsterId in Each(TELEPORTING_MONSTERS))
		{
			addAttackId(monsterId);
		}

		foreach (int monsterId in Each(SIN_WARDENS))
		{
			addKillId(monsterId);
		}

		addStartNpc(AGENT);
		addStartNpc(CUBE_68);
		addStartNpc(INGENIOUS_CONTRAPTION);
		addStartNpc(DWARVEN_GHOST);
		addStartNpc(TOMBSTONE);
		addTalkId(AGENT);
		addTalkId(CUBE_68);
		addTalkId(INGENIOUS_CONTRAPTION);
		addTalkId(DWARVEN_GHOST);
		addTalkId(DWARVEN_GHOST);
		addTalkId(TOMBSTONE);
		addFirstTalkId(AGENT);
		addFirstTalkId(CUBE_68);
		addFirstTalkId(INGENIOUS_CONTRAPTION);
		addFirstTalkId(DWARVEN_GHOST);
		addFirstTalkId(TOMBSTONE);
		addKillId(TULLY);
		addKillId(TIMETWISTER_GOLEM);
		addKillId(TEMENIR);
		addKillId(DRAXIUS);
		addKillId(KIRETCENAH);
		addKillId(DARION);
		addKillId(PILLAR);
		addFactionCallId(TEMENIR);
		addFactionCallId(DRAXIUS);
		addFactionCallId(KIRETCENAH);

		addSpawnId(CUBE_68);
		addSpawnId(DARION);
		addSpawnId(TULLY);
		addSpawnId(PILLAR);
		addSpellFinishedId(AGENT);
		addSpellFinishedId(TEMENIR);

		for (int i = SERVANT_FIRST; i <= SERVANT_LAST; i++)
		{
			addKillId(i);
		}

		for (int i = SERVANT_FIRST; i <= SERVANT_LAST; i++)
		{
			addSpellFinishedId(i);
		}

		initDeathCounter(0);
		initDeathCounter(1);
		do7thFloorSpawn();
		doOnLoadSpawn();
	}

	/**
	 * Handles various events for the Tully Workshop script.<br>
	 * It manages zone states, NPC spawning, door interactions, and player teleportation.<br>
	 * This method processes specific logic based on the provided event string.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} involved in the event.
	 * @param player The {@code Player} interacting with the NPC.
	 * @return A {@code String} containing HTML text or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = @event;

		if (npc == null)
		{
			return null;
		}

		int npcId = npc.getId();

		if (@event.equalsIgnoreCase("despawn_agent"))
		{
			despawnAgent(npc);
		}

		if (player == null)
		{
			return null;
		}

		if (@event.equalsIgnoreCase("enter") && (npcId == DORIAN))
		{
			Party party = player.getParty();
			if ((party != null) && (party.getLeaderObjectId() == player.getObjectId()))
			{
				foreach (Player partyMember in Each(party.getMembers()))
				{
					if (!LocationUtil.checkIfInRange(300, partyMember, npc, true))
					{
						return "32373-02.htm";
					}
				}

				foreach (Player partyMember in Each(party.getMembers()))
				{
					partyMember.teleToLocation(-13400, 272827, -15300, 0, true);
				}

				htmltext = null;
			}
			else
			{
				htmltext = "32373-02a.htm";
			}
		}
		else if (@event.equalsIgnoreCase("open") && TULLY_DOORLIST.containsKey(npcId))
		{
			// Second instance of 18455
			if ((npcId == 18455) && (npc.getX() == -14610))
			{
				npcId = 99999;
			}

			int[] doors = TULLY_DOORLIST.get(npcId);
			foreach (int doorId in Each(doors))
			{
				DoorData.getInstance().getDoor(doorId).openMe();
			}

			startScriptTimer("close", 120000, npc);
			htmltext = null;
		}
		else if ((@event.equalsIgnoreCase("up") || @event.equalsIgnoreCase("down")) && TELE_COORDS.containsKey(npcId))
		{
			int direction = @event.equalsIgnoreCase("up") ? 0 : 1;
			Party party = player.getParty();
			if (party == null)
			{
				player.sendPacket(SystemMessageId.YOU_ARE_NOT_CURRENTLY_IN_A_PARTY_SO_YOU_CANNOT_ENTER);
			}
			else if (party.getLeaderObjectId() != player.getObjectId())
			{
				player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			}
			else if (!LocationUtil.checkIfInRange(4000, player, npc, true))
			{
				player.sendPacket(SystemMessageId.YOU_ARE_TOO_FAR_FROM_THE_NPC_FOR_THAT_TO_WORK);
			}
			else
			{
				Location loc = TELE_COORDS.get(npcId)[direction];
				foreach (Player partyMember in Each(party.getMembers()))
				{
					if (LocationUtil.checkIfInRange(4000, partyMember, npc, true))
					{
						partyMember.teleToLocation(loc, true);
					}
				}
			}

			htmltext = null;
		}
		else if (npcId == INGENIOUS_CONTRAPTION)
		{
			if (@event.equalsIgnoreCase("touch_device"))
			{
				int i0 = talkedContraptions.contains(npc.getObjectId()) ? 0 : 1;
				int i1 = player.getPlayerClass().equalsOrChildOf(PlayerClass.MAESTRO) ? 6 : 3;
				if (getRandom(1000) < ((i1 - i0) * 100))
				{
					talkedContraptions.add(npc.getObjectId());
					htmltext = player.getPlayerClass().equalsOrChildOf(PlayerClass.MAESTRO) ? "32371-03a.htm" : "32371-03.htm";
				}
				else
				{
					brokenContraptions.add(npc.getObjectId());
					startScriptTimer("repair_device", 60000, npc);
					htmltext = "32371-04.htm";
				}
			}
			else if (@event.equalsIgnoreCase("take_reward"))
			{
				bool alreadyHaveItem = false;
				foreach (int itemId in Each(REWARDS))
				{
					if (player.getInventory().getInventoryItemCount(itemId, -1, false) > 0)
					{
						alreadyHaveItem = true;
						break;
					}
				}

				if (!alreadyHaveItem && !rewardedContraptions.contains(npc.getObjectId()))
				{
					int idx = postMortemSpawn.indexOf(npc);
					if ((idx > -1) && (idx < 5))
					{
						player.addItem(ItemProcessType.QUEST, REWARDS[idx], 1, npc, true);
						rewardedContraptions.add(npc.getObjectId());
						if (idx != 0)
						{
							npc.deleteMe();
						}
					}

					htmltext = null;
				}
				else
				{
					htmltext = "32371-05.htm";
				}
			}
		}
		else if (npcId == AGENT)
		{
			if (@event.equalsIgnoreCase("tele_to_7th_floor") && !allowAgentSpawn)
			{
				htmltext = null;
				Party party = player.getParty();
				if (party == null)
				{
					player.teleToLocation(-12501, 281397, -11936);
					if (allowAgentSpawn_7th)
					{
						if (spawnedAgent != null)
						{
							spawnedAgent.deleteMe();
						}

						spawnedAgent = addSpawn(AGENT, -12527, 279714, -11622, 16384, false, 0, false);
						allowAgentSpawn_7th = false;
					}
				}
				else
				{
					if (party.getLeaderObjectId() != player.getObjectId())
					{
						player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
					}
					else
					{
						foreach (Player partyMember in Each(party.getMembers()))
						{
							if (LocationUtil.checkIfInRange(6000, partyMember, npc, true))
							{
								partyMember.teleToLocation(-12501, 281397, -11936, 0, true);
							}
						}

						if (allowAgentSpawn_7th)
						{
							if (spawnedAgent != null)
							{
								spawnedAgent.deleteMe();
							}

							spawnedAgent = addSpawn(AGENT, -12527, 279714, -11622, 16384, false, 0, false);
							allowAgentSpawn_7th = false;
						}
					}
				}
			}
			else if (@event.equalsIgnoreCase("buff") && !allowAgentSpawn_7th)
			{
				htmltext = null;
				Party party = player.getParty();
				if (party == null)
				{
					if (!LocationUtil.checkIfInRange(400, player, npc, true))
					{
						htmltext = "32372-01b.htm";
					}
					else
					{
						npc.setTarget(player);
					}

					npc.doCast(SkillData.getInstance().getSkill(5526, 1));
				}
				else
				{
					foreach (Player partyMember in Each(party.getMembers()))
					{
						if (!LocationUtil.checkIfInRange(400, partyMember, npc, true))
						{
							return "32372-01b.htm";
						}
					}

					foreach (Player partyMember in Each(party.getMembers()))
					{
						npc.setTarget(partyMember);
						npc.doCast(SkillData.getInstance().getSkill(5526, 1));
					}

					startScriptTimer("despawn_agent_7", 60000, npc);
				}
			}
			else if (@event.equalsIgnoreCase("refuse") && !allowAgentSpawn_7th)
			{
				allowAgentSpawn_7th = true;
				spawnedAgent = null;
				foreach (Npc monster in Each(spawnedFollowers))
				{
					if ((monster != null) && !monster.isDead())
					{
						if (!monster.hasMinions())
						{
							MinionList.spawnMinion(monster, 25596);
							MinionList.spawnMinion(monster, 25596);
						}

						Player target = player.getParty() == null ? player : getRandomEntry(player.getParty().getMembers());
						if ((target != null) && !target.isDead())
						{
							monster.addDamageHate(target, 0, 999);
							monster.getAI().setIntentionAttack(target);
						}
					}
				}

				if (!is7thFloorAttackBegan)
				{
					is7thFloorAttackBegan = true;
					startScriptTimer("end_7th_floor_attack", 1200000);
				}

				npc.deleteMe();
			}
		}
		else if (@event.equalsIgnoreCase("teleport") && (npcId == DWARVEN_GHOST))
		{
			htmltext = null;
			Party party = player.getParty();
			if (party == null)
			{
				player.teleToLocation(-12176, 279696, -13596);
			}
			else
			{
				if (party.getLeaderObjectId() != player.getObjectId())
				{
					player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
					return null;
				}

				foreach (Player partyMember in Each(party.getMembers()))
				{
					if (!LocationUtil.checkIfInRange(3000, partyMember, npc, true))
					{
						return "32370-01f.htm";
					}
				}

				foreach (Player partyMember in Each(party.getMembers()))
				{
					if (LocationUtil.checkIfInRange(6000, partyMember, npc, true))
					{
						partyMember.teleToLocation(-12176, 279696, -13596, 0, true);
					}
				}
			}
		}
		else if ((npcId == CUBE_68) && @event.startsWith("cube68_tp"))
		{
			htmltext = null;
			int tpId = JInteger.parseInt(@event.substring(10));
			Party party = player.getParty();
			if (party != null)
			{
				if (!party.isLeader(player))
				{
					player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
				}
				else if (!LocationUtil.checkIfInRange(3000, player, npc, true))
				{
					htmltext = "32467-04.htm";
				}
				else
				{
					foreach (Player partyMember in Each(party.getMembers()))
					{
						if (LocationUtil.checkIfInRange(6000, partyMember, npc, true))
						{
							partyMember.teleToLocation(CUBE_68_TELEPORTS[tpId][0], CUBE_68_TELEPORTS[tpId][1], CUBE_68_TELEPORTS[tpId][2], 0, true);
						}
					}
				}
			}
			else
			{
				player.teleToLocation(CUBE_68_TELEPORTS[tpId][0], CUBE_68_TELEPORTS[tpId][1], CUBE_68_TELEPORTS[tpId][2]);
			}
		}

		return htmltext;
	}

	/**
	 * Handles the timer events for the Tully Workshop script.<br>
	 * It manages zone states, NPC spawning, door closing, and despawning of timed entities.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} involved in the event.
	 * @param player The {@code Player} interacting with the script.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "COUNTDOWN":
			{
				countdownTime -= 10000;
				Npc npcSpawn = null;
				if ((postMortemSpawn != null) && !postMortemSpawn.isEmpty())
				{
					npcSpawn = postMortemSpawn.get(0);
				}

				if (countdownTime > 60000)
				{
					if (((countdownTime % 60000) == 0) && (npcSpawn != null) && (npcSpawn.getId() == INGENIOUS_CONTRAPTION))
					{
						npcSpawn.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.S1_MINUTE_S_ARE_REMAINING, JInteger.toString((countdownTime / 60000)));
					}
				}
				else if (countdownTime <= 0)
				{
					cancelScriptTimer("COUNTDOWN");

					foreach (Npc spawnedNpc in Each(postMortemSpawn))
					{
						int spawnedNpcId = (spawnedNpc != null) ? spawnedNpc.getId() : -1;
						if ((spawnedNpc != null) && ((spawnedNpcId == INGENIOUS_CONTRAPTION) || (spawnedNpcId == TIMETWISTER_GOLEM)))
						{
							spawnedNpc.deleteMe();
						}
					}

					brokenContraptions.clear();
					rewardedContraptions.clear();
					talkedContraptions.clear();
					if (DAMAGE_ZONE != null)
					{
						DAMAGE_ZONE.setEnabled(true);
					}

					startScriptTimer("disable_zone", 300000);
				}
				else
				{
					if ((npcSpawn != null) && (npcSpawn.getId() == INGENIOUS_CONTRAPTION))
					{
						npcSpawn.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.S1_SECOND_S_REMAINING, JInteger.toString((countdownTime / 1000)));
					}
				}
				break;
			}
			case "DEATH_DOOR_1":
			{
				new DoorTask(new int[] {
					20250006,
					20250007
				}, STATE_OPEN).run();
				break;
			}
			case "DEATH_DOOR_2":
			{
				new DoorTask(new int[] {
					20250778
				}, STATE_CLOSE).run();
				break;
			}
			case "DEATH_DOOR_3":
			{
				new DoorTask(new int[] {
					20250777
				}, STATE_CLOSE).run();
				break;
			}
			case "DEATH_DOOR_4":
			{
				new DoorTask(new int[] {
					20250009,
					20250008
				}, STATE_OPEN).run();
				break;
			}
			case "RESPAWN_DOOR_1":
			{
				new DoorTask(new int[] {
					20250777,
					20250778
				}, STATE_OPEN).run();
				break;
			}
			case "RESPAWN_DOOR_2":
			{
				new DoorTask(new int[] {
					20250005,
					20250004,
					20250006,
					20250007
				}, STATE_CLOSE).run();
				break;
			}
		}

		if (@event.equalsIgnoreCase("disable_zone"))
		{
			if (DAMAGE_ZONE != null)
			{
				DAMAGE_ZONE.setEnabled(false);
			}
		}
		else if (@event.equalsIgnoreCase("cube_68_spawn"))
		{
			Npc spawnedNpc = addSpawn(CUBE_68, 12527, 279714, -11622, 16384, false, 0, false);
			startScriptTimer("cube_68_despawn", 600000, spawnedNpc);
		}
		else if (@event.equalsIgnoreCase("end_7th_floor_attack"))
		{
			do7thFloorDespawn();
		}
		else if (@event.equalsIgnoreCase("start_7th_floor_spawn"))
		{
			do7thFloorSpawn();
		}

		if (npc == null)
		{
			return;
		}

		int npcId = npc.getId();
		if (@event.equalsIgnoreCase("close") && TULLY_DOORLIST.containsKey(npcId))
		{
			// Second instance of 18455
			if ((npcId == 18455) && (npc.getX() == -14610))
			{
				npcId = 99999;
			}

			int[] doors = TULLY_DOORLIST.get(npcId);
			foreach (int doorId in Each(doors))
			{
				DoorData.getInstance().getDoor(doorId).closeMe();
			}
		}

		if (@event.equalsIgnoreCase("repair_device"))
		{
			npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.DE_ACTIVATE_THE_ALARM);
			brokenContraptions.remove(npc.getObjectId());
		}
		else if (@event.equalsIgnoreCase("despawn_servant") && !npc.isDead())
		{
			if ((npc.getAI().getIntention() != Intention.ATTACK) && (npc.getAI().getIntention() != Intention.CAST) && (npc.getCurrentHp() == npc.getMaxHp()))
			{
				allowServantSpawn = true;
				npc.deleteMe();
			}
			else
			{
				startScriptTimer("despawn_servant", 180000, npc);
			}
		}
		else if (@event.equalsIgnoreCase("despawn_agent"))
		{
			despawnAgent(npc);
		}
		else if (@event.equalsIgnoreCase("despawn_agent_7"))
		{
			World.forEachVisibleObjectInRange<Player>(npc, 300, pl => {
				if (pl != null)
				{
					pl.teleToLocation(-12176, 279696, -10492, 0, true);
				}
			});

			allowAgentSpawn_7th = true;
			spawnedAgent = null;
			npc.deleteMe();
		}
		else if (@event.equalsIgnoreCase("cube_68_despawn"))
		{
			World.forEachVisibleObjectInRange<Player>(npc, 500, pl => {
				if (pl != null)
				{
					pl.teleToLocation(-12176, 279696, -10492, 0, true);
				}
			});

			startScriptTimer("start_7th_floor_spawn", 120000);
			npc.deleteMe();
		}
	}

	/**
	 * Determines the initial dialogue for a player interacting with an {@code Npc}.<br>
	 * It checks the {@code Npc} ID and the {@code PlayerClass} of the {@code Player}.<br>
	 * The method returns different HTML files based on specific conditions like location or party status.
	 * @param npc The {@code Npc} being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return The name of the HTML file to display, or {@code null} if no dialogue is available.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		PlayerClass playerClass = player.getPlayerClass();
		int npcId = npc.getId();
		if (TULLY_DOORLIST.containsKey(npcId))
		{
			if (playerClass.equalsOrChildOf(PlayerClass.MAESTRO))
			{
				return "doorman-01c.htm";
			}

			return "doorman-01.htm";
		}
		else if (npcId == INGENIOUS_CONTRAPTION)
		{
			int objectId = npc.getObjectId();
			if (talkedContraptions.contains(objectId))
			{
				return "32371-02.htm";
			}
			else if (!brokenContraptions.contains(objectId))
			{
				if (playerClass.equalsOrChildOf(PlayerClass.MAESTRO))
				{
					return "32371-01a.htm";
				}

				return "32371-01.htm";
			}

			return "32371-04.htm";
		}
		else if (npcId == DWARVEN_GHOST)
		{
			if (postMortemSpawn.indexOf(npc) == 11)
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.HA_HA_YOU_WERE_SO_AFRAID_OF_DEATH_LET_ME_SEE_IF_YOU_FIND_ME_IN_TIME_MAYBE_YOU_CAN_FIND_A_WAY);
				npc.deleteMe();
				return null;
			}
			else if (postMortemSpawn.indexOf(npc) == 12)
			{
				return "32370-01.htm";
			}
			else if (npc.isInsideRadius3D(-45531, 245872, -14192, 100)) // Hello from Tower of Naia! :) Due to onFirstTalk limitation it should be here
			{
				return "32370-03.htm";
			}
			else
			{
				return "32370-02.htm";
			}
		}
		else if (npcId == AGENT)
		{
			Party party = player.getParty();
			if ((party == null) || (party.getLeaderObjectId() != player.getObjectId()))
			{
				return "32372-01a.htm";
			}

			int[] roomData = getRoomData(npc);
			if ((roomData[0] < 0) || (roomData[1] < 0))
			{
				return "32372-02.htm";
			}

			return "32372-01.htm";
		}
		else if (npcId == CUBE_68)
		{
			if (npc.isInsideRadius3D(-12752, 279696, -13596, 100))
			{
				return "32467-01.htm";
			}
			else if (npc.isInsideRadius3D(-12752, 279696, -10492, 100))
			{
				return "32467-02.htm";
			}

			return "32467-03.htm";
		}
		else if (npcId == TOMBSTONE)
		{
			foreach (int itemId in Each(REWARDS))
			{
				if (hasAtLeastOneQuestItem(player, itemId))
				{
					return "32344-01.htm";
				}
			}

			return "32344-01a.htm";
		}

		return null;
	}

	/**
	 * Handles the interaction when a {@code Player} talks to an {@code Npc}.<br>
	 * This method checks if the party has the required medals for teleportation.<br>
	 * It returns different HTML files based on the number of medals collected.<br>
	 * If all five medals are present, it teleports the party to a new location.
	 * @param npc The {@code Npc} being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return A {@code String} representing the HTML file to display or the result of the super method.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		if (npc.getId() == TOMBSTONE)
		{
			Party party = player.getParty();
			if (party == null)
			{
				return "32344-03.htm";
			}

			bool[] haveItems = new bool[] {
				false,
				false,
				false,
				false,
				false
			};

			// For teleportation party should have all 5 medals
			foreach (Player pl in Each(party.getMembers()))
			{
				if (pl == null)
				{
					continue;
				}

				for (int i = 0; i < REWARDS.Length; i++)
				{
					if ((pl.getInventory().getInventoryItemCount(REWARDS[i], -1, false) > 0) && LocationUtil.checkIfInRange(300, pl, npc, true))
					{
						haveItems[i] = true;
						break;
					}
				}
			}

			int medalsCount = 0;
			foreach (bool haveItem in Each(haveItems))
			{
				if (haveItem)
				{
					medalsCount++;
				}
			}

			if (medalsCount == 0)
			{
				return "32344-03.htm";
			}
			else if (medalsCount < 5)
			{
				return "32344-02.htm";
			}

			foreach (Player pl in Each(party.getMembers()))
			{
				if ((pl != null) && LocationUtil.checkIfInRange(6000, pl, npc, false))
				{
					pl.teleToLocation(26612, 248567, -2856);
				}
			}
		}

		return base.onTalk(npc, player);
	}

	/**
	 * Handles logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * It manages teleportation for specific monsters and health transfers between followers.<br>
	 * It also triggers special interactions like casting skills between certain entities.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt.
	 * @param isSummon Whether the attack was performed by a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		int npcId = npc.getId();
		if (Arrays.binarySearch(TELEPORTING_MONSTERS, npcId) >= 0)
		{
			int npcZ = npc.getZ();
			if (JMath.abs(npcZ - attacker.getZ()) > 150)
			{
				npc.asMonster().clearAggroList();
				attacker.teleToLocation(npc.getX() + 50, npc.getY() - 50, npcZ);
			}
		}
		else if (((npcId == TEMENIR) || (npcId == KIRETCENAH)) && spawnedFollowers.contains(npc))
		{
			Npc victim1 = spawnedFollowers.get(1); // TEMENIR
			Npc victim2 = spawnedFollowers.get(0); // KIRETCENAH
			Npc actor = spawnedFollowers.get(2); // DRAXIUS
			if ((actor != null) && !actor.isDead())
			{
				double transferringHp = actor.getMaxHp() * 0.0001;
				if ((getRandom(10000) > 1500) && (victim1 != null) && !victim1.isDead() && ((actor.getCurrentHp() - transferringHp) > 1))
				{
					actor.setCurrentHp(actor.getCurrentHp() - transferringHp);
					victim1.setCurrentHp(victim1.getCurrentHp() + transferringHp);
				}

				if ((getRandom(10000) > 3000) && (victim2 != null) && !victim2.isDead() && ((actor.getCurrentHp() - transferringHp) > 1))
				{
					actor.setCurrentHp(actor.getCurrentHp() - transferringHp);
					victim2.setCurrentHp(victim2.getCurrentHp() + transferringHp);
				}
			}
		}

		if (((npcId == TEMENIR) || (npcId == DRAXIUS)) && spawnedFollowers.contains(npc))
		{
			Npc victim = npcId == TEMENIR ? spawnedFollowers.get(1) : spawnedFollowers.get(2);
			Npc actor = spawnedFollowers.get(0);
			if ((actor != null) && (victim != null) && !actor.isDead() && !victim.isDead() && (getRandom(1000) > 333))
			{
				actor.clearAggroList();
				actor.getAI().setIntentionActive();
				actor.setTarget(victim);
				actor.doCast(SkillData.getInstance().getSkill(4065, 11));
				victim.setCurrentHp(victim.getCurrentHp() + (victim.getMaxHp() * 0.03)); // FIXME: not retail, it should be done after spell is finished, but it cannot be tracked now
			}
		}
	}

	/**
	 * Handles logic when a faction call is triggered by an NPC.<br>
	 * This method checks if specific bosses are involved and spawns minions if necessary.<br>
	 * It also manages the start of the 7th floor attack sequence.
	 * @param npc The {@code Npc} that receives the call.
	 * @param caller The {@code Npc} who initiated the call.
	 * @param attacker The {@code Player} currently attacking.
	 * @param isSummon Whether the action was triggered by a summon.
	 */
	public override void onFactionCall(Npc npc, Npc caller, Player attacker, bool isSummon)
	{
		int npcId = npc.getId();
		if ((npcId == TEMENIR) || (npcId == DRAXIUS) || (npcId == KIRETCENAH))
		{
			if (!npc.asMonster().hasMinions())
			{
				MinionList.spawnMinion(npc.asMonster(), 25596);
				MinionList.spawnMinion(npc.asMonster(), 25596);
			}

			if (!is7thFloorAttackBegan)
			{
				is7thFloorAttackBegan = true;
				startScriptTimer("end_7th_floor_attack", 1200000);
				if (spawnedAgent != null)
				{
					spawnedAgent.deleteMe();
					spawnedAgent = null;
					allowAgentSpawn_7th = true;
				}
			}
		}
	}

	/**
	 * Handles logic triggered when an {@code Npc} is killed by a {@code Player}.<br>
	 * This method manages specific events like spawning new entities, opening doors, and updating timers.<br>
	 * It also handles unique dialogue for certain NPCs based on their ID.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates whether the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		if ((npcId == TULLY) && npc.isInsideRadius2D(-12557, 273901, -9000, 1000))
		{
			foreach (int[] i in Each(POST_MORTEM_SPAWNLIST))
			{
				Npc spawnedNpc = addSpawn(i[0], i[1], i[2], i[3], i[4], false, i[5], false);
				postMortemSpawn.add(spawnedNpc);
			}

			DoorData.getInstance().getDoor(19260051).openMe();
			DoorData.getInstance().getDoor(19260052).openMe();

			countdownTime = 600000;
			startScriptTimer("COUNTDOWN", 60000, 10000);
			postMortemSpawn.get(0).broadcastSay(ChatType.NPC_SHOUT, NpcStringId.DETONATOR_INITIALIZATION_TIME_SET_FOR_S1_MINUTE_S_FROM_NOW, JInteger.toString((countdownTime / 60000)));
		}
		else if ((npcId == TIMETWISTER_GOLEM) && hasScriptTimer("COUNTDOWN"))
		{
			if (getRandom(1000) >= 700)
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.A_FATAL_ERROR_HAS_OCCURRED);
				if (countdownTime > 180000)
				{
					countdownTime = JMath.max(countdownTime - 180000, 60000);
					if ((postMortemSpawn != null) && !postMortemSpawn.isEmpty() && (postMortemSpawn.get(0) != null))
					{
						if (postMortemSpawn.get(0).getId() == INGENIOUS_CONTRAPTION)
						{
							postMortemSpawn.get(0).broadcastSay(ChatType.NPC_SHOUT, NpcStringId.ZZZZ_CITY_INTERFERENCE_ERROR_FORWARD_EFFECT_CREATED);
						}
					}
				}
			}
			else
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.TIME_RIFT_DEVICE_ACTIVATION_SUCCESSFUL);
				if ((countdownTime > 0) && (countdownTime <= 420000))
				{
					countdownTime += 180000;
					if ((postMortemSpawn != null) && !postMortemSpawn.isEmpty() && (postMortemSpawn.get(0) != null))
					{
						if (postMortemSpawn.get(0).getId() == INGENIOUS_CONTRAPTION)
						{
							postMortemSpawn.get(0).broadcastSay(ChatType.NPC_SHOUT, NpcStringId.ZZZZ_CITY_INTERFERENCE_ERROR_RECURRENCE_EFFECT_CREATED);
						}
					}
				}
			}
		}
		else if (Arrays.binarySearch(SIN_WARDENS, npcId) >= 0)
		{
			int[] roomData = getRoomData(npc);
			if ((roomData[0] >= 0) && (roomData[1] >= 0))
			{
				deathCount[roomData[0]][roomData[1]]++;

				if (allowServantSpawn)
				{
					int max = 0;
					int floor = roomData[0];
					int room = -1;
					for (int i = 0; i < 4; i++)
					{
						if (deathCount[floor][i] > max)
						{
							max = deathCount[floor][i];
							room = i;
						}
					}

					if ((room >= 0) && (max >= DEATH_COUNTS[floor]))
					{
						int cf = floor == 1 ? 3 : 0;
						int servantId = SERVANT_FIRST + nextServantIdx + cf;
						int[] coords = SERVANT_COORDINATES[(room + cf)];
						Npc spawnedNpc = addSpawn(servantId, coords[0], coords[1], coords[2], 0, false, 0, false);
						allowServantSpawn = false;
						startScriptTimer("despawn_servant", 180000, spawnedNpc);
					}
				}
			}
		}
		else if ((npcId >= SERVANT_FIRST) && (npcId <= SERVANT_LAST))
		{
			int[] roomData = getRoomData(npc);
			if ((roomData[0] >= 0) && (roomData[1] >= 0) && allowAgentSpawn)
			{
				allowServantSpawn = true;
				if (nextServantIdx == 2)
				{
					nextServantIdx = 0;
					initDeathCounter(roomData[0]);
					if (DatabaseSpawnManager.getInstance().getStatus(DARION) == RaidBossStatus.ALIVE)
					{
						allowAgentSpawn = false;
						allowServantSpawn = false;
						int cf = roomData[0] == 1 ? 3 : 0;
						int[] coords = AGENT_COORDINATES[(roomData[1] + cf)];
						Npc spawnedNpc = addSpawn(AGENT, coords[0], coords[1], coords[2], 0, false, 0, false);
						startScriptTimer("despawn_agent", 180000, spawnedNpc);
					}
				}
				else
				{
					for (int i = 0; i < 4; i++)
					{
						if (i == roomData[1])
						{
							deathCount[roomData[0]][i] = 0;
						}
						else
						{
							deathCount[roomData[0]][i] = (deathCount[roomData[0]][i] + 1) * getRandom(3);
						}
					}

					if (getRandom(1000) > 500)
					{
						nextServantIdx++;
					}
				}
			}

			int currentNpcId = npc.getId();
			if (((currentNpcId - 22404) == 3) || ((currentNpcId - 22404) == 6))
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.I_FAILED_PLEASE_FORGIVE_ME_DARION);
			}
			else
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.S1_I_LL_BE_BACK_DON_T_GET_COMFORTABLE, killer.getName());
			}
		}
		else if (((npcId == TEMENIR) || (npcId == DRAXIUS) || (npcId == KIRETCENAH)) && spawnedFollowers.contains(npc))
		{
			killedFollowersCount++;
			if (killedFollowersCount >= 3)
			{
				do7thFloorDespawn();
			}
		}
		else if (npcId == DARION)
		{
			if (pillarSpawn != null)
			{
				pillarSpawn.getLastSpawn().setInvul(false);
			}

			handleDoorsOnDeath();
		}
		else if (npcId == PILLAR)
		{
			addSpawn(DWARVEN_GHOST, npc.getX() + 30, npc.getY() - 30, npc.getZ(), 0, false, 900000, false);
		}
	}

	/**
	 * Handles logic when an {@code Npc} is spawned.<br>
	 * This method manages specific behaviors for different NPC IDs.<br>
	 * It handles post-mortem cleanup, invulnerability states, and door updates.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		int npcId = npc.getId();
		if ((npcId == TULLY) && npc.isInsideRadius3D(-12557, 273901, -9000, 1000))
		{
			foreach (Npc spawnedNpc in Each(postMortemSpawn))
			{
				if (spawnedNpc != null)
				{
					spawnedNpc.deleteMe();
				}
			}

			postMortemSpawn.clear();
		}
		else if (npcId == DARION)
		{
			if (pillarSpawn != null)
			{
				pillarSpawn.getLastSpawn().setInvul(true);
			}

			handleDoorsOnRespawn();
		}
		else if (npcId == PILLAR)
		{
			npc.setInvul(DatabaseSpawnManager.getInstance().getStatus(DARION) == RaidBossStatus.ALIVE);
		}
	}

	/**
	 * Handles logic that occurs after an {@code Npc} finishes casting a {@code Skill} on a {@code Player}.<br>
	 * This method checks specific NPC and skill IDs to trigger unique effects like teleportation or healing.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who was targeted by the action.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		int npcId = npc.getId();
		int skillId = skill.getId();
		if ((npcId == AGENT) && (skillId == 5526))
		{
			player.teleToLocation(21935, 243923, 11088, 0, true); // to the roof
		}
		else if ((npcId == TEMENIR) && (skillId == 5331))
		{
			if (!npc.isDead())
			{
				npc.setCurrentHp(npc.getCurrentHp() + (npc.getMaxHp() * 0.005));
			}
		}
		else if ((npcId >= SERVANT_FIRST) && (npcId <= SERVANT_LAST) && (skillId == 5392))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.S1_THANK_YOU_FOR_GIVING_ME_YOUR_LIFE, player.getName());
			int dmg = (int) (player.getCurrentHp() / (npcId - 22404));
			player.reduceCurrentHp(dmg, null, null);
			npc.setCurrentHp((npc.getCurrentHp() + 10) - (npcId - 22404));
		}
	}

	/**
	 * Despawns the agent and allows servants and agents to spawn again.
	 * @param npc The {@code Npc} agent to despawn.
	 */
	private void despawnAgent(Npc npc)
	{
		allowServantSpawn = true;
		allowAgentSpawn = true;
		npc.deleteMe();
	}

	/**
	 * Retrieves the floor and room index for a specific {@code Npc}.<br>
	 * It checks the {@code Spawn} location against known zone IDs.<br>
	 * Returns an array where the first value is the floor and the second is the room number.
	 * @param npc The {@code Npc} to check for location data.
	 * @return An {@code int[]} containing the floor index and room index, or {-1, -1} if not found.
	 */
	private int[] getRoomData(Npc npc)
	{
		int[] ret = new int[] {
			-1,
			-1
		};
		if (npc != null)
		{
			SpawnPoint spawn = npc.getSpawn();
			int x = spawn.getX();
			int y = spawn.getY();
			int z = spawn.getZ();
			foreach (ZoneType zone in Each(ZoneManager.getInstance().getZones(x, y, z)))
			{
				for (int i = 0; i < 2; i++)
				{
					for (int j = 0; j < 4; j++)
					{
						if (SPAWN_ZONE_DEF[i][j] == zone.getId())
						{
							ret[0] = i; // 0 - 6th floor, 1 - 8th floor
							ret[1] = j; // room number: 0 == 1'st and so on
							return ret;
						}
					}
				}
			}
		}

		return ret;
	}

	/**
	 * Initializes the death counters for a specific floor.<br>
	 * This method populates the {@code deathCount} array with random values.<br>
	 * It uses the data provided in {@code DEATH_COUNTS}.
	 * @param floor The floor number to initialize.
	 */
	private void initDeathCounter(int floor)
	{
		for (int i = 0; i < 4; i++)
		{
			deathCount[floor][i] = getRandom(DEATH_COUNTS[floor]);
		}
	}

	/**
	 * Handles the spawning of monsters for the 7th floor.<br>
	 * It resets the follower count and attack status.<br>
	 * It iterates through {@code SPAWNLIST_7TH_FLOOR} to create each monster.<br>
	 * Monsters are added to either {@code spawnedFollowers} or {@code spawnedFollowerMinions} based on their type.
	 */
	private void do7thFloorSpawn()
	{
		killedFollowersCount = 0;
		is7thFloorAttackBegan = false;
		foreach (int[] data in Each(SPAWNLIST_7TH_FLOOR))
		{
			Npc monster = addSpawn(data[0], data[1], data[2], data[3], data[4], false, 0, false).asMonster();
			if ((data[0] == TEMENIR) || (data[0] == DRAXIUS) || (data[0] == KIRETCENAH))
			{
				spawnedFollowers.add(monster);
			}
			else
			{
				spawnedFollowerMinions.add(monster);
			}
		}
	}

	/**
	 * Removes all active followers and minions from the 7th floor.<br>
	 * This method clears the {@code spawnedFollowers} and {@code spawnedFollowerMinions} lists.<br>
	 * It also restarts the quest timer for the cube spawn.
	 */
	private void do7thFloorDespawn()
	{
		cancelScriptTimers("end_7th_floor_attack");
		foreach (Npc monster in Each(spawnedFollowers))
		{
			if ((monster != null) && !monster.isDead())
			{
				monster.deleteMe();
			}
		}

		foreach (Npc monster in Each(spawnedFollowerMinions))
		{
			if ((monster != null) && !monster.isDead())
			{
				monster.deleteMe();
			}
		}

		spawnedFollowers.clear();
		spawnedFollowerMinions.clear();
		startScriptTimer("cube_68_spawn", 60000);
	}

	/**
	 * Handles the initial spawning logic when the zone loads.<br>
	 * It checks if {@code TULLY} is dead to spawn specific post-mortem NPCs.<br>
	 * This method also initializes the {@code PILLAR} spawn and manages door states based on {@code DARION} status.
	 */
	private void doOnLoadSpawn()
	{
		// Ghost of Tully and Spooky Tombstone should be spawned, if Tully isn't alive
		if (DatabaseSpawnManager.getInstance().getStatus(TULLY) != RaidBossStatus.ALIVE)
		{
			for (int i = 12; i <= 13; i++)
			{
				int[] data = POST_MORTEM_SPAWNLIST[i];
				Npc spawnedNpc = addSpawn(data[0], data[1], data[2], data[3], data[4], false, 0, false);
				postMortemSpawn.add(spawnedNpc);
			}
		}

		// Pillar related
		pillarSpawn = addSpawn(PILLAR, 21008, 244000, 11087, 0, false, 0, false).getSpawn();
		pillarSpawn.setAmount(1);
		pillarSpawn.setRespawnDelay(1200);
		pillarSpawn.startRespawn();

		// Doors related
		if (DatabaseSpawnManager.getInstance().getStatus(DARION) != RaidBossStatus.ALIVE)
		{
			handleDoorsOnDeath();
		}

		// addSpawn(BRIDGE_CONTROLLER, 12527, 279714, -11622, 16384, false, 0, false);
	}

	/**
	 * Manages the opening and closing of doors when a death occurs.<br>
	 * It triggers immediate actions for specific door IDs.<br>
	 * It schedules delayed door state changes using script timers.
	 */
	private void handleDoorsOnDeath()
	{
		DoorData.getInstance().getDoor(20250005).openMe();
		DoorData.getInstance().getDoor(20250004).openMe();
		startScriptTimer("DEATH_DOOR_1", 2000);
		startScriptTimer("DEATH_DOOR_2", 3000);
		startScriptTimer("DEATH_DOOR_3", 6000);
		startScriptTimer("DEATH_DOOR_4", 11000);
	}

	/**
	 * Resets the door states when a respawn occurs.<br>
	 * Closes specific doors immediately.<br>
	 * Schedules other doors to open or close after a delay.
	 */
	private void handleDoorsOnRespawn()
	{
		DoorData.getInstance().getDoor(20250009).closeMe();
		DoorData.getInstance().getDoor(20250008).closeMe();
		startScriptTimer("RESPAWN_DOOR_1", 1000);
		startScriptTimer("RESPAWN_DOOR_2", 4000);
	}

	public class DoorTask
	{
		public readonly int[] _doorIds;
		public readonly byte _state;

		public DoorTask(int[] doorIds, byte state)
		{
			_doorIds = doorIds;
			_state = state;
		}

		public void run()
		{
			Door door;
			foreach (int doorId in Each(_doorIds))
			{
				door = DoorData.getInstance().getDoor(doorId);
				if (door != null)
				{
					switch (_state)
					{
						case STATE_OPEN:
						{
							door.openMe();
							break;
						}
						case STATE_CLOSE:
						{
							door.closeMe();
							break;
						}
					}
				}
			}
		}
	}
}
