#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for {@code EnergySeeds} entities.<br>
 * This class defines the behaviors and logic for these specific NPCs in the game world.
 * @author Gigiikun, Mobius
 */
internal class EnergySeeds : WorldScript
{
	private const int HOW_TO_OPPOSE_EVIL_CHANCE = 60;
	private const int RATE = 1;
	private const int RESPAWN = 480000;
	private const int RANDOM_RESPAWN_OFFSET = 180000;
	private readonly Map<int, ESSpawn> SPAWNS = new();
	protected readonly Map<Npc, int> _spawnedNpcs = new();

	private List<Npc> soiList = new();
	private List<Npc> soiclosemouthList = new();
	private List<Npc> soimouthList = new();
	private List<Npc> soiabyssgaze1List = new();
	private List<Npc> soiabyssgaze2List = new();

	private const int TEMPORARY_TELEPORTER = 32602;
	// @formatter:off
	private static readonly int[] SEED_IDS = new int[] {
		18678, 18679, 18680, 18681, 18682, 18683
	};

	private static readonly int[][] ANNIHILATION_SUPRISE_MOB_IDS = new int[][] {
		new int[] { 22746, 22747, 22748, 22749 },
		new int[] { 22754, 22755, 22756 },
		new int[] { 22760, 22761, 22762 }
	};

	private int[] SEED_OF_DESTRUCTION_DOORS = new int[] {
		12240003, 12240004, 12240005, 12240006, 12240007, 12240008, 12240009,
		12240010, 12240011, 12240012, 12240013, 12240014, 12240015, 12240016,
		12240017, 12240018, 12240019, 12240020, 12240021, 12240022, 12240023,
		12240024, 12240025, 12240026, 12240027, 12240028, 12240029, 12240030,
		12240031
	};
	private static readonly Location SOI_EXIT_POINT = new Location(-183285, 205996, -12896);
	private static readonly Location SOD_EXIT_POINT = new Location(-248717, 250260, 4337);

	private const int SOD_ZONE = 60009;
	private const int SOI_ZONE = 60010;
	private readonly ZoneType SEED_OF_DESTRUCTION_ZONE = ZoneManager.getInstance().getZoneById(SOD_ZONE);

	private static readonly int[][] SOI_MIDDLE_SEEDS = new int[][] {
		new int[] {18678, -187638, 205392, -9529, 0, 480, 1},
		new int[] {18683, -188101, 205699, -9537, 0, 480, 1},
		new int[] {18679, -187772, 206175, -9526, 0, 480, 1},
		new int[] {18682, -187476, 205709, -9559, 0, 480, 1},
		new int[] {18679, -186050, 207995, -9531, 0, 480, 1},
		new int[] {18680, -186044, 208588, -9533, 0, 480, 1},
		new int[] {18681, -186591, 208589, -9532, 0, 480, 1},
		new int[] {18678, -186599, 207999, -9536, 0, 480, 1},
		new int[] {18678, -184759, 210865, -9535, 0, 480, 1},
		new int[] {18679, -184211, 210865, -9534, 0, 480, 1},
		new int[] {18681, -184756, 211451, -9534, 0, 480, 1},
		new int[] {18682, -184220, 211499, -9532, 0, 480, 1},
		new int[] {18679, -182534, 213608, -9533, 0, 480, 1},
		new int[] {18680, -182518, 214193, -9533, 0, 480, 1},
		new int[] {18683, -183063, 214198, -9533, 0, 480, 1},
		new int[] {18678, -183070, 213607, -9533, 0, 480, 1},
		new int[] {18678, -181200, 216482, -9538, 0, 480, 1},
		new int[] {18679, -180655, 216483, -9536, 0, 480, 1},
		new int[] {18682, -180653, 217068, -9532, 0, 480, 1},
		new int[] {18681, -181203, 217070, -9533, 0, 480, 1},
		new int[] {18678, -177531, 217535, -9533, 0, 480, 1},
		new int[] {18679, -176860, 217587, -9529, 0, 480, 1},
		new int[] {18683, -176926, 218172, -9537, 0, 480, 1},
		new int[] {18681, -177509, 218147, -9529, 0, 480, 1},
		new int[] {18680, -173094, 218073, -9556, 0, 480, 1},
		new int[] {18679, -173833, 218766, -9555, 0, 480, 1},
		new int[] {18678, -174296, 217729, -9554, 0, 480, 1},
		new int[] {18681, -173316, 217530, -9555, 0, 480, 1},
		new int[] {18678, -179381, 211049, -12786, 0, 480, 1},
		new int[] {18679, -179680, 211343, -12781, 0, 480, 1},
		new int[] {18680, -179935, 211032, -12793, 0, 480, 1},
		new int[] {18682, -179663, 210831, -12789, 0, 480, 1},
		new int[] {18679, -180336, 211106, -12015, 0, 480, 1},
		new int[] {18681, -180340, 212228, -12018, 0, 480, 1},
		new int[] {18680, -181535, 212193, -12036, 0, 480, 1},
		new int[] {18683, -181507, 211062, -12022, 0, 480, 1},
		new int[] {18681, -182732, 210369, -11931, 0, 480, 1},
		new int[] {18678, -182597, 210577, -11944, 0, 480, 1},
		new int[] {18679, -183806, 209503, -11926, 0, 480, 1},
		new int[] {18682, -182987, 209357, -11924, 0, 480, 1},
		new int[] {18681, -183026, 208807, -11924, 0, 480, 1},
		new int[] {18680, -183814, 208634, -11926, 0, 480, 1},
		new int[] {18683, -183358, 207535, -11926, 0, 480, 1},
		new int[] {18679, -182666, 207913, -11926, 0, 480, 1},
		new int[] {18679, -181471, 207142, -12026, 0, 480, 1},
		new int[] {18682, -181565, 206024, -12034, 0, 480, 1},
		new int[] {18678, -180190, 206064, -12016, 0, 480, 1},
		new int[] {18681, -180409, 207224, -12016, 0, 480, 1},
		new int[] {18681, -178914, 207242, -12017, 0, 480, 1},
		new int[] {18679, -179088, 206126, -12018, 0, 480, 1},
		new int[] {18680, -177889, 205872, -12040, 0, 480, 1},
		new int[] {18683, -177954, 207216, -12020, 0, 480, 1},
		new int[] {18682, -176648, 207886, -11927, 0, 480, 1},
		new int[] {18678, -175711, 207706, -11948, 0, 480, 1},
		new int[] {18679, -175508, 208532, -11927, 0, 480, 1},
		new int[] {18683, -176270, 208731, -11924, 0, 480, 1},
		new int[] {18680, -176335, 209415, -11924, 0, 480, 1},
		new int[] {18681, -175503, 209561, -11925, 0, 480, 1},
		new int[] {18683, -175739, 210510, -11944, 0, 480, 1},
		new int[] {18679, -176550, 210282, -11933, 0, 480, 1},
		new int[] {18679, -177945, 211022, -12024, 0, 480, 1},
		new int[] {18680, -177736, 212120, -12031, 0, 480, 1},
		new int[] {18678, -178846, 212402, -12018, 0, 480, 1},
		new int[] {18682, -178867, 211039, -12015, 0, 480, 1},
		new int[] {18678, -180053, 206969, -15506, 0, 480, 1},
		new int[] {18679, -180294, 206535, -15507, 0, 480, 1},
		new int[] {18680, -180112, 205799, -15502, 0, 480, 1},
		new int[] {18681, -179111, 205646, -15513, 0, 480, 1},
		new int[] {18682, -178725, 206281, -15510, 0, 480, 1},
		new int[] {18683, -178964, 206894, -15509, 0, 480, 1},
		new int[] {18683, -177503, 207795, -15505, 0, 480, 1},
		new int[] {18678, -176984, 207217, -15502, 0, 480, 1},
		new int[] {18679, -176416, 207201, -15501, 0, 480, 1},
		new int[] {18680, -175937, 207745, -15496, 0, 480, 1},
		new int[] {18681, -176109, 208489, -15505, 0, 480, 1},
		new int[] {18682, -176851, 208739, -15513, 0, 480, 1},
		new int[] {18682, -177001, 210471, -15505, 0, 480, 1},
		new int[] {18683, -176442, 210489, -15506, 0, 480, 1},
		new int[] {18678, -175932, 211228, -15508, 0, 480, 1},
		new int[] {18679, -176404, 211988, -15508, 0, 480, 1},
		new int[] {18680, -177045, 212000, -15506, 0, 480, 1},
		new int[] {18681, -177512, 211467, -15509, 0, 480, 1},
		new int[] {18681, -178948, 212336, -15504, 0, 480, 1},
		new int[] {18682, -178783, 213093, -15501, 0, 480, 1},
		new int[] {18683, -179283, 213641, -15497, 0, 480, 1},
		new int[] {18678, -180081, 213455, -15507, 0, 480, 1},
		new int[] {18679, -180391, 212881, -15514, 0, 480, 1},
		new int[] {18680, -180143, 212307, -15509, 0, 480, 1},
		new int[] {18680, -181572, 211397, -15503, 0, 480, 1},
		new int[] {18681, -182013, 212002, -15504, 0, 480, 1},
		new int[] {18682, -182870, 211897, -15502, 0, 480, 1},
		new int[] {18683, -183238, 211211, -15511, 0, 480, 1},
		new int[] {18678, -182902, 210620, -15506, 0, 480, 1},
		new int[] {18679, -182269, 210427, -15509, 0, 480, 1},
		new int[] {18679, -182019, 208741, -15502, 0, 480, 1},
		new int[] {18680, -182640, 208738, -15503, 0, 480, 1},
		new int[] {18681, -183145, 208180, -15499, 0, 480, 1},
		new int[] {18682, -183012, 207450, -15495, 0, 480, 1},
		new int[] {18683, -182279, 207179, -15504, 0, 480, 1},
		new int[] {18678, -181645, 207654, -15508, 0, 480, 1},
		new int[] {18682, -179790, 208689, -15502, 0, 480, 1},
		new int[] {18679, -179285, 208714, -15502, 0, 480, 1},
		new int[] {18680, -178606, 208915, -15502, 0, 480, 1},
		new int[] {18683, -178360, 209580, -15502, 0, 480, 1},
		new int[] {18678, -178524, 210196, -15502, 0, 480, 1},
		new int[] {18679, -178967, 210642, -15502, 0, 480, 1},
		new int[] {18682, -179564, 210792, -15502, 0, 480, 1},
		new int[] {18680, -180130, 210598, -15502, 0, 480, 1},
		new int[] {18678, -180568, 210139, -15502, 0, 480, 1},
		new int[] {18683, -180692, 209540, -15502, 0, 480, 1},
		new int[] {18681, -180518, 208941, -15502, 0, 480, 1},
		new int[] {18682, -179801, 208651, -15502, 0, 480, 1},
		new int[] {18678, -179538, 209983, -15502, 0, 480, 1},
		new int[] {18679, -179535, 209146, -15502, 0, 480, 1},
		new int[] {18680, -179964, 209581, -15502, 0, 480, 1},
		new int[] {18681, -179099, 209573, -15502, 0, 480, 1},
		new int[] {32542, -179779, 212540, -15520, 49151, 0, 1},
		new int[] {32542, -177028, 211135, -15520, 36863, 0, 1},
		new int[] {32542, -176355, 208043, -15520, 28672, 0, 1},
		new int[] {32542, -179284, 205990, -15520, 16384, 0, 1},
		new int[] {32542, -182268, 208218, -15520, 4096, 0, 1},
		new int[] {32542, -182069, 211140, -15520, 61439, 0, 1},
		new int[] {32542, -179659, 211061, -12784, 49151, 0, 1},
		new int[] {32542, -178418, 211653, -12029, 49151, 0, 1},
		new int[] {32542, -178417, 206558, -12032, 16384, 0, 1},
		new int[] {32542, -180911, 206551, -12028, 16384, 0, 1},
		new int[] {32542, -180911, 211652, -12028, 49151, 0, 1},
		new int[] {32542, -176036, 210002, -11948, 36863, 0, 1},
		new int[] {32542, -176039, 208203, -11948, 28672, 0, 1},
		new int[] {32542, -183288, 208205, -11939, 4096, 0, 1},
		new int[] {32542, -183290, 210004, -11939, 61439, 0, 1},
		new int[] {32542, -186327, 208286, -9536, -16096, 0, 1},
		new int[] {32542, -184429, 211155, -9536, -27768, 0, 1},
		new int[] {32542, -182811, 213871, -9504, -16376, 0, 1},
		new int[] {32542, -180921, 216789, -9536, -28008, 0, 1},
		new int[] {32542, -177264, 217760, -9536, 0, 0, 1},
		new int[] {32542, -173727, 218169, -9536, -16384, 0, 1},
		new int[] {32542, -187776, 205696, -9536, 0, 0, 1},
		new int[] {32547, -179538, 211313, -15488, 16384, 0, 1}
	};

	private static readonly int[][] SOI_WORLD_CLOSEMOUTHS = new int[][] {
		new int[] {32538, -182996, 206510, -12896, 40959, 0, 1},
		new int[] {32538, -183002, 205944, -12896, 24576, 0, 1},
		new int[] {32538, -183589, 206510, -12896, 57343, 0, 1},
		new int[] {32538, -183586, 205947, -12896, 8192, 0, 1}
	};

	private static readonly int[][] SOI_WORLD_MOUTHS = new int[][] {
		new int[] {32537, -182996, 206510, -12896, 40959, 0, 1},
		new int[] {32537, -183002, 205944, -12896, 24576, 0, 1},
		new int[] {32537, -183589, 206510, -12896, 57343, 0, 1},
		new int[] {32537, -183586, 205947, -12896, 8192, 0, 1}
	};

	private static readonly int[][] SOI_WORLD_ABYSSGAZE2 = new int[][] {
		new int[] {32539, -183295, 205861, -12896, 16384, 0, 1}
	};

	private static readonly int[][] SOI_WORLD_ABYSSGAZE1 = new int[][] {
		new int[] {32540, -183295, 205861, -12896, 16384, 0, 1}
	};
	// @formatter:on

	public enum GraciaSeeds { INFINITY, DESTRUCTION, ANNIHILATION_BISTAKON, ANNIHILATION_REPTILIKON, ANNIHILATION_COKRAKON }

	/**
	 * Initializes the {@code EnergySeeds} AI logic.<br>
	 * Registers all necessary event IDs and triggers.<br>
	 * Populates the spawn list and starts the AI system.
	 */
	public EnergySeeds()
	{
		addKillId(SEED_IDS);
		addSkillSeeId(SEED_IDS);
		addFirstTalkId(SEED_IDS);
		addFirstTalkId(TEMPORARY_TELEPORTER);
		addEnterZoneId(SOD_ZONE);
		addEnterZoneId(SOI_ZONE);
		addSpawnsToList();
		startAI();
	}

	/**
	 * Handles specific game events for the {@code GraciaSeeds} AI.<br>
	 * It manages starting and stopping the Seed of Destruction AI.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 * @return Always returns {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("StartSoDAi"))
		{
			foreach (int doorId in Each(SEED_OF_DESTRUCTION_DOORS))
			{
				Door doorInstance = DoorData.getInstance().getDoor(doorId);
				if (doorInstance != null)
				{
					doorInstance.openMe();
				}
			}

			startAI(GraciaSeeds.DESTRUCTION);
		}
		else if (@event.equalsIgnoreCase("StopSoDAi"))
		{
			foreach (int doorId in Each(SEED_OF_DESTRUCTION_DOORS))
			{
				Door doorInstance = DoorData.getInstance().getDoor(doorId);
				if (doorInstance != null)
				{
					doorInstance.closeMe();
				}
			}

			foreach (Player ch in Each(SEED_OF_DESTRUCTION_ZONE.getPlayersInside()))
			{
				if (ch != null)
				{
					ch.teleToLocation(SOD_EXIT_POINT);
				}
			}

			stopAI(GraciaSeeds.DESTRUCTION);
		}

		return null;
	}

	/**
	 * Handles the timer events for the {@code GraciaSeeds} AI.<br>
	 * It despawns the surprise {@code Monster} once it is no longer in combat.<br>
	 * It also respawns a seed NPC at its {@code ESSpawn} location.
	 * @param event The name of the timer event.
	 * @param params The parameters of the timer event.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, StatSet @params, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("DeSpawnTask"))
		{
			if (npc.isInCombat())
			{
				startScriptTimer("DeSpawnTask", 30000, npc);
			}
			else
			{
				npc.deleteMe();
			}
		}
		else if (@event.startsWith("RESPAWN_"))
		{
			ESSpawn spawn = @params.getObject<ESSpawn>("spawn");
			// if the AI is inactive, do not spawn the NPC
			if (isSeedActive(spawn._seedId))
			{
				// get a random NPC that should spawn at this location
				int spawnId = spawn._spawnId;
				_spawnedNpcs.put(addSpawn(spawn._npcIds[getRandom(spawn._npcIds.Length)], spawn._loc, false, 0), spawnId);
			}
		}
	}

	/**
	 * Handles the logic when a {@code Player} speaks to an {@code Npc} for the first time.<br>
	 * This method checks if the {@code Npc} is a temporary teleporter and moves the player accordingly.<br>
	 * It then sends a failure packet to the player.
	 * @param npc The {@code Npc} being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return Always returns {@code null}.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (npc.getId() == TEMPORARY_TELEPORTER)
		{
			player.teleToLocation(SOD_EXIT_POINT);
		}

		player.sendPacket(ActionFailed.STATIC_PACKET);
		return null;
	}

	/**
	 * Handles the logic when an {@code Npc} is targeted by a specific skill.<br>
	 * This method checks if the target is valid and deletes it if necessary.<br>
	 * It also manages rewards and respawn timers for special seed events.
	 * @param npc The {@code Npc} being targeted or acted upon.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} object used in the action.
	 * @param targets A {@code List} of {@code WorldObject} entities hit by the skill.
	 * @param isSummon A {@code boolean} indicating if the action was a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (!targets.contains(npc) || (skill.getId() != 5780))
		{
			return;
		}

		npc.deleteMe();

		if (_spawnedNpcs.containsKey(npc) && SPAWNS.containsKey(_spawnedNpcs.getOrDefault(npc, 0)))
		{
			ESSpawn spawn = SPAWNS.get(_spawnedNpcs.getOrDefault(npc, 0));
			spawn.scheduleRespawn(RESPAWN + getRandom(RANDOM_RESPAWN_OFFSET));
			_spawnedNpcs.remove(npc);
			if (isSeedActive(spawn._seedId))
			{
				int itemId = 0;

				switch (npc.getId())
				{
					case 18678: // Water
					{
						itemId = 14016;
						break;
					}
					case 18679: // Fire
					{
						itemId = 14015;
						break;
					}
					case 18680: // Wind
					{
						itemId = 14017;
						break;
					}
					case 18681: // Earth
					{
						itemId = 14018;
						break;
					}
					case 18682: // Divinity
					{
						itemId = 14020;
						break;
					}
					case 18683: // Darkness
					{
						itemId = 14019;
						break;
					}
					default:
					{
						return;
					}
				}

				if (getRandom(100) < 33)
				{
					caster.sendPacket(SystemMessageId.YOUR_COLLECTION_HAS_SUCCEEDED);
					caster.addItem(ItemProcessType.REWARD, itemId, getRandom(RATE + 1, 2 * RATE), null, true);
				}
				else
				{
					caster.sendPacket(SystemMessageId.YOUR_COLLECTION_HAS_SUCCEEDED);
					caster.addItem(ItemProcessType.REWARD, itemId, getRandom(1, RATE), null, true);
				}

				seedCollectEvent(caster, npc, spawn._seedId);
			}
		}
	}

	/**
	 * This method handles logic when a {@code Creature} enters a specific {@code ZoneType}.<br>
	 * It checks if the creature is a player and validates their access to special zones.<br>
	 * If the requirements for a zone are not met, the player is teleported out.
	 * @param creature The {@code Creature} entering the zone.
	 * @param zone The {@code ZoneType} being entered.
	 */
	public override void onEnterZone(Creature creature, ZoneType zone)
	{
		if (creature.getInstanceId() != 0)
		{
			return;
		}

		if (creature.isPlayer())
		{
			switch (zone.getId())
			{
				case SOD_ZONE:
				{
					if (!isSeedActive(GraciaSeeds.DESTRUCTION) && !creature.isGM())
					{
						creature.teleToLocation(SOD_EXIT_POINT);
					}
					break;
				}
				case SOI_ZONE:
				{
					if ((SeedOfInfinityManager.getCurrentStage() != 3) && !SeedOfInfinityManager.isSeedOpen())
					{
						creature.teleToLocation(SOI_EXIT_POINT);
					}
					break;
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It handles the logic for respawning specific NPCs.
	 * @param npc The {@code Npc} that was just killed.
	 * @param player The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		if (_spawnedNpcs.containsKey(npc) && SPAWNS.containsKey(_spawnedNpcs.getOrDefault(npc, 0)))
		{
			SPAWNS.get(_spawnedNpcs.getOrDefault(npc, 0)).scheduleRespawn(RESPAWN + getRandom(RANDOM_RESPAWN_OFFSET));
			_spawnedNpcs.remove(npc);
		}
	}

	/**
	 * Initializes the AI behavior for all active seeds.<br>
	 * This method iterates through all spawns and schedules them if they are currently active.
	 */
	public void startAI()
	{
		// spawn all NPCs
		foreach (ESSpawn spawn in Each(SPAWNS.values()))
		{
			if (isSeedActive(spawn._seedId))
			{
				spawn.scheduleRespawn(0);
			}
		}
	}

	/**
	 * Initializes the AI behavior for a specific seed type.<br>
	 * This method schedules the respawn of all NPCs associated with the provided {@code GraciaSeeds}.
	 * @param type The {@code GraciaSeeds} type to activate.
	 */
	public void startAI(GraciaSeeds type)
	{
		// spawn all NPCs
		foreach (ESSpawn spawn in Each(SPAWNS.values()))
		{
			if (spawn._seedId == type)
			{
				spawn.scheduleRespawn(0);
			}
		}
	}

	/**
	 * Stops the AI behavior for a specific seed type.<br>
	 * This method removes all NPCs associated with the provided {@code GraciaSeeds} type.
	 * @param type The {@code GraciaSeeds} type to stop.
	 */
	public void stopAI(GraciaSeeds type)
	{
		foreach (Entry<Npc, int> entry in Each(_spawnedNpcs.entrySet()))
		{
			if (type == SPAWNS.get(entry.getValue())._seedId)
			{
				entry.getKey().deleteMe();
			}
		}
	}

	/**
	 * Handles the event when a player interacts with a seed energy source.<br>
	 * This method checks the quest state and grants items based on the {@code GraciaSeeds} type.<br>
	 * It may also spawn surprise monsters for specific annihilation types.
	 * @param player The {@code Player} who triggered the event.
	 * @param seedEnergy The {@code Npc} representing the energy source.
	 * @param seedType The {@code GraciaSeeds} type associated with the interaction.
	 */
	public void seedCollectEvent(Player player, Npc seedEnergy, GraciaSeeds seedType)
	{
		if (player == null)
		{
			return;
		}

		QuestState qs = player.getQuestState("Q00692_HowtoOpposeEvil");
		switch (seedType)
		{
			case GraciaSeeds.INFINITY:
			{
				if ((qs != null) && qs.isCond(3))
				{
					handleQuestDrop(player, 13798);
				}
				break;
			}
			case GraciaSeeds.DESTRUCTION:
			{
				if ((qs != null) && qs.isCond(3))
				{
					handleQuestDrop(player, 13867);
				}
				break;
			}
			case GraciaSeeds.ANNIHILATION_BISTAKON:
			{
				if ((qs != null) && qs.isCond(3))
				{
					handleQuestDrop(player, 15535);
				}

				if (getRandom(100) < 50)
				{
					int length = ANNIHILATION_SUPRISE_MOB_IDS[0].Length;
					Npc mob = spawnSupriseMob(seedEnergy, ANNIHILATION_SUPRISE_MOB_IDS[0][getRandom(length)]);
					mob.setRunning();
					mob.addDamageHate(player, 0, 999);
					mob.getAI().setIntentionAttack(player);
				}
				break;
			}
			case GraciaSeeds.ANNIHILATION_REPTILIKON:
			{
				if ((qs != null) && qs.isCond(3))
				{
					handleQuestDrop(player, 15535);
				}

				if (getRandom(100) < 50)
				{
					int length = ANNIHILATION_SUPRISE_MOB_IDS[1].Length;
					Npc mob = spawnSupriseMob(seedEnergy, ANNIHILATION_SUPRISE_MOB_IDS[1][getRandom(length)]);
					mob.setRunning();
					mob.addDamageHate(player, 0, 999);
					mob.getAI().setIntentionAttack(player);
				}
				break;
			}
			case GraciaSeeds.ANNIHILATION_COKRAKON:
			{
				if ((qs != null) && qs.isCond(3))
				{
					handleQuestDrop(player, 15535);
				}

				if (getRandom(100) < 50)
				{
					int length = ANNIHILATION_SUPRISE_MOB_IDS[2].Length;
					Npc mob = spawnSupriseMob(seedEnergy, ANNIHILATION_SUPRISE_MOB_IDS[2][getRandom(length)]);
					mob.setRunning();
					mob.addDamageHate(player, 0, 999);
					mob.getAI().setIntentionAttack(player);
				}
				break;
			}
		}
	}

	/**
	 * Creates and spawns a surprise {@code Monster} at the location of an {@code Npc}.<br>
	 * The monster is initialized with full health and mana.<br>
	 * It uses the template provided by the {@code npcId}.<br>
	 * A de-spawn timer is started for 30000 milliseconds.
	 * @param energy The {@code Npc} used to determine the spawn location and heading.
	 * @param npcId The unique identifier for the monster template.
	 * @return The newly created {@code Monster} instance.
	 */
	private Npc spawnSupriseMob(Npc energy, int npcId)
	{
		Species surpriseMobTemplate = NpcData.getInstance().getTemplate(npcId);
		Npc monster = new Npc(surpriseMobTemplate);
		monster.setCurrentHpMp(monster.getMaxHp(), monster.getMaxMp());
		monster.setHeading(energy.getHeading());
		monster.setInstanceById(energy.getInstanceId());
		monster.setShowSummonAnimation(true);
		monster.spawnMe(energy.getX(), energy.getY(), energy.getZ());
		startScriptTimer("DeSpawnTask", 30000, monster);
		return monster;
	}

	/**
	 * Processes the logic for giving quest items to a player.<br>
	 * It calculates the number of items based on a specific chance.<br>
	 * If any items are awarded, it plays a quest sound.
	 * @param player The {@code Player} receiving the items.
	 * @param itemId The unique identifier for the item to be given.
	 */
	private void handleQuestDrop(Player player, int itemId)
	{
		double chance = HOW_TO_OPPOSE_EVIL_CHANCE;
		int numItems = (int) (chance / 100);
		chance = chance % 100;
		if (getRandom(100) < chance)
		{
			numItems++;
		}

		if (numItems > 0)
		{
			giveItems(player, itemId, numItems);
			playSound(player, QuestSound.ITEMSOUND_QUEST_ITEMGET);
		}
	}

	/**
	 * Populates the {@code SPAWNS} map with predefined spawn locations.<br>
	 * This method registers various {@code ESSpawn} objects for different areas.<br>
	 * It includes teleporters and energy seeds for the {@code GraciaSeeds.DESTRUCTION} type.
	 */
	private void addSpawnsToList()
	{
		// Seed of Destruction temporary teleporters.
		// @formatter:off
		SPAWNS.put(1, new ESSpawn(this, 1, GraciaSeeds.DESTRUCTION, new Location(-245790,220320,-12104), new int[] {TEMPORARY_TELEPORTER}));
		SPAWNS.put(2, new ESSpawn(this, 2, GraciaSeeds.DESTRUCTION, new Location(-249770,207300,-11952), new int[] {TEMPORARY_TELEPORTER}));

		// Energy Seeds
		SPAWNS.put(3, new ESSpawn(this, 3, GraciaSeeds.DESTRUCTION, new Location(-248360,219272,-12448), new int[] {18678,18679,18680}));
		SPAWNS.put(4, new ESSpawn(this, 4, GraciaSeeds.DESTRUCTION, new Location(-249448,219256,-12448), new int[] {18678,18679,18680}));
		SPAWNS.put(5, new ESSpawn(this, 5, GraciaSeeds.DESTRUCTION, new Location(-249432,220872,-12448), new int[] {18678,18679,18680}));
		SPAWNS.put(6, new ESSpawn(this, 6, GraciaSeeds.DESTRUCTION, new Location(-248360,220888,-12448), new int[] {18678,18679,18680}));

		SPAWNS.put(7, new ESSpawn(this, 7, GraciaSeeds.DESTRUCTION, new Location(-250088,219256,-12448), new int[] {18681,18682}));
		SPAWNS.put(8, new ESSpawn(this, 8, GraciaSeeds.DESTRUCTION, new Location(-250600,219272,-12448), new int[] {18681,18682}));
		SPAWNS.put(9, new ESSpawn(this, 9, GraciaSeeds.DESTRUCTION, new Location(-250584,220904,-12448), new int[] {18681,18682}));
		SPAWNS.put(10, new ESSpawn(this, 10, GraciaSeeds.DESTRUCTION, new Location(-250072,220888,-12448), new int[] {18681,18682}));

		SPAWNS.put(11, new ESSpawn(this, 11, GraciaSeeds.DESTRUCTION, new Location(-253096,217704,-12296), new int[] {18683,18678}));
		SPAWNS.put(12, new ESSpawn(this, 12, GraciaSeeds.DESTRUCTION, new Location(-253112,217048,-12288), new int[] {18683,18678}));
		SPAWNS.put(13, new ESSpawn(this, 13, GraciaSeeds.DESTRUCTION, new Location(-251448,217032,-12288), new int[] {18683,18678}));
		SPAWNS.put(14, new ESSpawn(this, 14, GraciaSeeds.DESTRUCTION, new Location(-251416,217672,-12296), new int[] {18683,18678}));

		SPAWNS.put(15, new ESSpawn(this, 15, GraciaSeeds.DESTRUCTION, new Location(-251416,217672,-12296), new int[] {18679,18680}));
		SPAWNS.put(16, new ESSpawn(this, 16, GraciaSeeds.DESTRUCTION, new Location(-251416,217016,-12280), new int[] {18679,18680}));
		SPAWNS.put(17, new ESSpawn(this, 17, GraciaSeeds.DESTRUCTION, new Location(-249752,217016,-12280), new int[] {18679,18680}));
		SPAWNS.put(18, new ESSpawn(this, 18, GraciaSeeds.DESTRUCTION, new Location(-249736,217688,-12296), new int[] {18679,18680}));

		SPAWNS.put(19, new ESSpawn(this, 19, GraciaSeeds.DESTRUCTION, new Location(-252472,215208,-12120), new int[] {18681,18682}));
		SPAWNS.put(20, new ESSpawn(this, 20, GraciaSeeds.DESTRUCTION, new Location(-252552,216760,-12248), new int[] {18681,18682}));
		SPAWNS.put(21, new ESSpawn(this, 21, GraciaSeeds.DESTRUCTION, new Location(-253160,216744,-12248), new int[] {18681,18682}));
		SPAWNS.put(22, new ESSpawn(this, 22, GraciaSeeds.DESTRUCTION, new Location(-253128,215160,-12096), new int[] {18681,18682}));

		SPAWNS.put(23, new ESSpawn(this, 23, GraciaSeeds.DESTRUCTION, new Location(-250392,215208,-12120), new int[] {18683,18678}));
		SPAWNS.put(24, new ESSpawn(this, 24, GraciaSeeds.DESTRUCTION, new Location(-250264,216744,-12248), new int[] {18683,18678}));
		SPAWNS.put(25, new ESSpawn(this, 25, GraciaSeeds.DESTRUCTION, new Location(-249720,216744,-12248), new int[] {18683,18678}));
		SPAWNS.put(26, new ESSpawn(this, 26, GraciaSeeds.DESTRUCTION, new Location(-249752,215128,-12096), new int[] {18683,18678}));

		SPAWNS.put(27, new ESSpawn(this, 27, GraciaSeeds.DESTRUCTION, new Location(-250280,216760,-12248), new int[] {18679,18680,18681}));
		SPAWNS.put(28, new ESSpawn(this, 28, GraciaSeeds.DESTRUCTION, new Location(-250344,216152,-12248), new int[] {18679,18680,18681}));
		SPAWNS.put(29, new ESSpawn(this, 29, GraciaSeeds.DESTRUCTION, new Location(-252504,216152,-12248), new int[] {18679,18680,18681}));
		SPAWNS.put(30, new ESSpawn(this, 30, GraciaSeeds.DESTRUCTION, new Location(-252520,216792,-12248), new int[] {18679,18680,18681}));

		SPAWNS.put(31, new ESSpawn(this, 31, GraciaSeeds.DESTRUCTION, new Location(-242520,217272,-12384), new int[] {18681,18682,18683}));
		SPAWNS.put(32, new ESSpawn(this, 32, GraciaSeeds.DESTRUCTION, new Location(-241432,217288,-12384), new int[] {18681,18682,18683}));
		SPAWNS.put(33, new ESSpawn(this, 33, GraciaSeeds.DESTRUCTION, new Location(-241432,218936,-12384), new int[] {18681,18682,18683}));
		SPAWNS.put(34, new ESSpawn(this, 34, GraciaSeeds.DESTRUCTION, new Location(-242536,218936,-12384), new int[] {18681,18682,18683}));

		SPAWNS.put(35, new ESSpawn(this, 35, GraciaSeeds.DESTRUCTION, new Location(-240808,217272,-12384), new int[] {18678,18679}));
		SPAWNS.put(36, new ESSpawn(this, 36, GraciaSeeds.DESTRUCTION, new Location(-240280,217272,-12384), new int[] {18678,18679}));
		SPAWNS.put(37, new ESSpawn(this, 37, GraciaSeeds.DESTRUCTION, new Location(-240280,218952,-12384), new int[] {18678,18679}));
		SPAWNS.put(38, new ESSpawn(this, 38, GraciaSeeds.DESTRUCTION, new Location(-240792,218936,-12384), new int[] {18678,18679}));

		SPAWNS.put(39, new ESSpawn(this, 39, GraciaSeeds.DESTRUCTION, new Location(-239576,217240,-12640), new int[] {18680,18681,18682}));
		SPAWNS.put(40, new ESSpawn(this, 40, GraciaSeeds.DESTRUCTION, new Location(-239560,216168,-12640), new int[] {18680,18681,18682}));
		SPAWNS.put(41, new ESSpawn(this, 41, GraciaSeeds.DESTRUCTION, new Location(-237896,216152,-12640), new int[] {18680,18681,18682}));
		SPAWNS.put(42, new ESSpawn(this, 42, GraciaSeeds.DESTRUCTION, new Location(-237912,217256,-12640), new int[] {18680,18681,18682}));

		SPAWNS.put(43, new ESSpawn(this, 43, GraciaSeeds.DESTRUCTION, new Location(-237896,215528,-12640), new int[] {18683,18678}));
		SPAWNS.put(44, new ESSpawn(this, 44, GraciaSeeds.DESTRUCTION, new Location(-239560,215528,-12640), new int[] {18683,18678}));
		SPAWNS.put(45, new ESSpawn(this, 45, GraciaSeeds.DESTRUCTION, new Location(-239560,214984,-12640), new int[] {18683,18678}));
		SPAWNS.put(46, new ESSpawn(this, 46, GraciaSeeds.DESTRUCTION, new Location(-237896,215000,-12640), new int[] {18683,18678}));

		SPAWNS.put(47, new ESSpawn(this, 47, GraciaSeeds.DESTRUCTION, new Location(-237896,213640,-12768), new int[] {18678,18679,18680}));
		SPAWNS.put(48, new ESSpawn(this, 48, GraciaSeeds.DESTRUCTION, new Location(-239560,213640,-12768), new int[] {18678,18679,18680}));
		SPAWNS.put(49, new ESSpawn(this, 49, GraciaSeeds.DESTRUCTION, new Location(-239544,212552,-12768), new int[] {18678,18679,18680}));
		SPAWNS.put(50, new ESSpawn(this, 50, GraciaSeeds.DESTRUCTION, new Location(-237912,212552,-12768), new int[] {18678,18679,18680}));

		SPAWNS.put(51, new ESSpawn(this, 51, GraciaSeeds.DESTRUCTION, new Location(-237912,211912,-12768), new int[] {18681,18682}));
		SPAWNS.put(52, new ESSpawn(this, 52, GraciaSeeds.DESTRUCTION, new Location(-237912,211400,-12768), new int[] {18681,18682}));
		SPAWNS.put(53, new ESSpawn(this, 53, GraciaSeeds.DESTRUCTION, new Location(-239560,211400,-12768), new int[] {18681,18682}));
		SPAWNS.put(54, new ESSpawn(this, 54, GraciaSeeds.DESTRUCTION, new Location(-239560,211912,-12768), new int[] {18681,18682}));

		SPAWNS.put(55, new ESSpawn(this, 55, GraciaSeeds.DESTRUCTION, new Location(-241960,214536,-12512), new int[] {18683,18678,18679}));
		SPAWNS.put(56, new ESSpawn(this, 56, GraciaSeeds.DESTRUCTION, new Location(-241976,213448,-12512), new int[] {18683,18678,18679}));
		SPAWNS.put(57, new ESSpawn(this, 57, GraciaSeeds.DESTRUCTION, new Location(-243624,213448,-12512), new int[] {18683,18678,18679}));
		SPAWNS.put(58, new ESSpawn(this, 58, GraciaSeeds.DESTRUCTION, new Location(-243624,214520,-12512), new int[] {18683,18678,18679}));

		SPAWNS.put(59, new ESSpawn(this, 59, GraciaSeeds.DESTRUCTION, new Location(-241976,212808,-12504), new int[] {18680,18681}));
		SPAWNS.put(60, new ESSpawn(this, 60, GraciaSeeds.DESTRUCTION, new Location(-241960,212280,-12504), new int[] {18680,18681}));
		SPAWNS.put(61, new ESSpawn(this, 61, GraciaSeeds.DESTRUCTION, new Location(-243624,212264,-12504), new int[] {18680,18681}));
		SPAWNS.put(62, new ESSpawn(this, 62, GraciaSeeds.DESTRUCTION, new Location(-243624,212792,-12504), new int[] {18680,18681}));

		SPAWNS.put(63, new ESSpawn(this, 63, GraciaSeeds.DESTRUCTION, new Location(-243640,210920,-12640), new int[] {18682,18683,18678}));
		SPAWNS.put(64, new ESSpawn(this, 64, GraciaSeeds.DESTRUCTION, new Location(-243624,209832,-12640), new int[] {18682,18683,18678}));
		SPAWNS.put(65, new ESSpawn(this, 65, GraciaSeeds.DESTRUCTION, new Location(-241976,209832,-12640), new int[] {18682,18683,18678}));
		SPAWNS.put(66, new ESSpawn(this, 66, GraciaSeeds.DESTRUCTION, new Location(-241976,210920,-12640), new int[] {18682,18683,18678}));

		SPAWNS.put(67, new ESSpawn(this, 67, GraciaSeeds.DESTRUCTION, new Location(-241976,209192,-12640), new int[] {18679,18680}));
		SPAWNS.put(68, new ESSpawn(this, 68, GraciaSeeds.DESTRUCTION, new Location(-241976,208664,-12640), new int[] {18679,18680}));
		SPAWNS.put(69, new ESSpawn(this, 69, GraciaSeeds.DESTRUCTION, new Location(-243624,208664,-12640), new int[] {18679,18680}));
		SPAWNS.put(70, new ESSpawn(this, 70, GraciaSeeds.DESTRUCTION, new Location(-243624,209192,-12640), new int[] {18679,18680}));

		SPAWNS.put(71, new ESSpawn(this, 71, GraciaSeeds.DESTRUCTION, new Location(-241256,208664,-12896), new int[] {18681,18682,18683}));
		SPAWNS.put(72, new ESSpawn(this, 72, GraciaSeeds.DESTRUCTION, new Location(-240168,208648,-12896), new int[] {18681,18682,18683}));
		SPAWNS.put(73, new ESSpawn(this, 73, GraciaSeeds.DESTRUCTION, new Location(-240168,207000,-12896), new int[] {18681,18682,18683}));
		SPAWNS.put(74, new ESSpawn(this, 74, GraciaSeeds.DESTRUCTION, new Location(-241256,207000,-12896), new int[] {18681,18682,18683}));

		SPAWNS.put(75, new ESSpawn(this, 75, GraciaSeeds.DESTRUCTION, new Location(-239528,208648,-12896), new int[] {18678,18679}));
		SPAWNS.put(76, new ESSpawn(this, 76, GraciaSeeds.DESTRUCTION, new Location(-238984,208664,-12896), new int[] {18678,18679}));
		SPAWNS.put(77, new ESSpawn(this, 77, GraciaSeeds.DESTRUCTION, new Location(-239000,207000,-12896), new int[] {18678,18679}));
		SPAWNS.put(78, new ESSpawn(this, 78, GraciaSeeds.DESTRUCTION, new Location(-239512,207000,-12896), new int[] {18678,18679}));

		SPAWNS.put(79, new ESSpawn(this, 79, GraciaSeeds.DESTRUCTION, new Location(-245064,213144,-12384), new int[] {18680,18681,18682}));
		SPAWNS.put(80, new ESSpawn(this, 80, GraciaSeeds.DESTRUCTION, new Location(-245064,212072,-12384), new int[] {18680,18681,18682}));
		SPAWNS.put(81, new ESSpawn(this, 81, GraciaSeeds.DESTRUCTION, new Location(-246696,212072,-12384), new int[] {18680,18681,18682}));
		SPAWNS.put(82, new ESSpawn(this, 82, GraciaSeeds.DESTRUCTION, new Location(-246696,213160,-12384), new int[] {18680,18681,18682}));

		SPAWNS.put(83, new ESSpawn(this, 83, GraciaSeeds.DESTRUCTION, new Location(-245064,211416,-12384), new int[] {18683,18678}));
		SPAWNS.put(84, new ESSpawn(this, 84, GraciaSeeds.DESTRUCTION, new Location(-245048,210904,-12384), new int[] {18683,18678}));
		SPAWNS.put(85, new ESSpawn(this, 85, GraciaSeeds.DESTRUCTION, new Location(-246712,210888,-12384), new int[] {18683,18678}));
		SPAWNS.put(86, new ESSpawn(this, 86, GraciaSeeds.DESTRUCTION, new Location(-246712,211416,-12384), new int[] {18683,18678}));

		SPAWNS.put(87, new ESSpawn(this, 87, GraciaSeeds.DESTRUCTION, new Location(-245048,209544,-12512), new int[] {18679,18680,18681}));
		SPAWNS.put(88, new ESSpawn(this, 88, GraciaSeeds.DESTRUCTION, new Location(-245064,208456,-12512), new int[] {18679,18680,18681}));
		SPAWNS.put(89, new ESSpawn(this, 89, GraciaSeeds.DESTRUCTION, new Location(-246696,208456,-12512), new int[] {18679,18680,18681}));
		SPAWNS.put(90, new ESSpawn(this, 90, GraciaSeeds.DESTRUCTION, new Location(-246712,209544,-12512), new int[] {18679,18680,18681}));

		SPAWNS.put(91, new ESSpawn(this, 91, GraciaSeeds.DESTRUCTION, new Location(-245048,207816,-12512), new int[] {18682,18683}));
		SPAWNS.put(92, new ESSpawn(this, 92, GraciaSeeds.DESTRUCTION, new Location(-245048,207288,-12512), new int[] {18682,18683}));
		SPAWNS.put(93, new ESSpawn(this, 93, GraciaSeeds.DESTRUCTION, new Location(-246696,207304,-12512), new int[] {18682,18683}));
		SPAWNS.put(94, new ESSpawn(this, 94, GraciaSeeds.DESTRUCTION, new Location(-246712,207816,-12512), new int[] {18682,18683}));

		SPAWNS.put(95, new ESSpawn(this, 95, GraciaSeeds.DESTRUCTION, new Location(-244328,207272,-12768), new int[] {18678,18679,18680}));
		SPAWNS.put(96, new ESSpawn(this, 96, GraciaSeeds.DESTRUCTION, new Location(-243256,207256,-12768), new int[] {18678,18679,18680}));
		SPAWNS.put(97, new ESSpawn(this, 97, GraciaSeeds.DESTRUCTION, new Location(-243256,205624,-12768), new int[] {18678,18679,18680}));
		SPAWNS.put(98, new ESSpawn(this, 98, GraciaSeeds.DESTRUCTION, new Location(-244328,205608,-12768), new int[] {18678,18679,18680}));

		SPAWNS.put(99, new ESSpawn(this, 99, GraciaSeeds.DESTRUCTION, new Location(-242616,207272,-12768), new int[] {18681,18682}));
		SPAWNS.put(100, new ESSpawn(this, 100, GraciaSeeds.DESTRUCTION, new Location(-242104,207272,-12768), new int[] {18681,18682}));
		SPAWNS.put(101, new ESSpawn(this, 101, GraciaSeeds.DESTRUCTION, new Location(-242088,205624,-12768), new int[] {18681,18682}));
		SPAWNS.put(102, new ESSpawn(this, 102, GraciaSeeds.DESTRUCTION, new Location(-242600,205608,-12768), new int[] {18681,18682}));

		// Seed of Annihilation
		SPAWNS.put(103, new ESSpawn(this, 103, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184519,183007,-10456), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(104, new ESSpawn(this, 104, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184873,181445,-10488), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(105, new ESSpawn(this, 105, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184009,180962,-10488), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(106, new ESSpawn(this, 106, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-185321,181641,-10448), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(107, new ESSpawn(this, 107, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184035,182775,-10512), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(108, new ESSpawn(this, 108, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-185433,181935,-10424), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(109, new ESSpawn(this, 109, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183309,183007,-10560), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(110, new ESSpawn(this, 110, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184929,181886,-10488), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(111, new ESSpawn(this, 111, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184009,180392,-10424), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(112, new ESSpawn(this, 112, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183793,183239,-10488), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(113, new ESSpawn(this, 113, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184245,180848,-10464), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(114, new ESSpawn(this, 114, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-182704,183761,-10528), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(115, new ESSpawn(this, 115, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184705,181886,-10504), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(116, new ESSpawn(this, 116, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184304,181076,-10488), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(117, new ESSpawn(this, 117, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183596,180430,-10424), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(118, new ESSpawn(this, 118, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184422,181038,-10480), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(119, new ESSpawn(this, 119, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184929,181543,-10496), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(120, new ESSpawn(this, 120, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184398,182891,-10472), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(121, new ESSpawn(this, 121, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-177606,182848,-10584), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(122, new ESSpawn(this, 122, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-178104,183224,-10560), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(123, new ESSpawn(this, 123, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-177274,182284,-10600), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(124, new ESSpawn(this, 124, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-177772,183224,-10560), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(125, new ESSpawn(this, 125, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-181532,180364,-10504), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(126, new ESSpawn(this, 126, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-181802,180276,-10496), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(127, new ESSpawn(this, 127, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-178429,180444,-10512), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(128, new ESSpawn(this, 128, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-177606,182190,-10600), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(129, new ESSpawn(this, 129, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-177357,181908,-10576), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(130, new ESSpawn(this, 130, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-178747,179534,-10408), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(131, new ESSpawn(this, 131, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-178429,179534,-10392), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(132, new ESSpawn(this, 132, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-178853,180094,-10472), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(133, new ESSpawn(this, 133, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-181937,179660,-10416), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(134, new ESSpawn(this, 134, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-180992,179572,-10416), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(135, new ESSpawn(this, 135, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-185552,179252,-10368), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(136, new ESSpawn(this, 136, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184572,178913,-10400), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(137, new ESSpawn(this, 137, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184768,178348,-10312), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(138, new ESSpawn(this, 138, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-184572,178574,-10352), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(139, new ESSpawn(this, 139, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-185062,178913,-10384), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(140, new ESSpawn(this, 140, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-181397,179484,-10416), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(141, new ESSpawn(this, 141, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-181667,179044,-10408), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(142, new ESSpawn(this, 142, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-185258,177896,-10240), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(143, new ESSpawn(this, 143, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183506,176570,-10280), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(144, new ESSpawn(this, 144, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183719,176804,-10240), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(145, new ESSpawn(this, 145, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183648,177116,-10240), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(146, new ESSpawn(this, 146, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183932,176492,-10240), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(147, new ESSpawn(this, 147, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183861,176570,-10240), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(148, new ESSpawn(this, 148, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-183790,175946,-10240), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(149, new ESSpawn(this, 149, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-178641,179604,-10416), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(150, new ESSpawn(this, 150, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-178959,179814,-10432), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(151, new ESSpawn(this, 151, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-176367,178456,-10376), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(152, new ESSpawn(this, 152, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-175845,177172,-10264), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(153, new ESSpawn(this, 153, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-175323,177600,-10248), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(154, new ESSpawn(this, 154, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-174975,177172,-10216), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(155, new ESSpawn(this, 155, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-176019,178242,-10352), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(156, new ESSpawn(this, 156, GraciaSeeds.ANNIHILATION_BISTAKON, new Location(-174801,178456,-10264), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));

		SPAWNS.put(157, new ESSpawn(this, 157, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185648,183384,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(158, new ESSpawn(this, 158, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-186740,180908,-15528), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(159, new ESSpawn(this, 159, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185297,184658,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(160, new ESSpawn(this, 160, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185697,181601,-15488), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(161, new ESSpawn(this, 161, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-186684,182744,-15536), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(162, new ESSpawn(this, 162, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184908,183384,-15616), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(163, new ESSpawn(this, 163, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184994,185572,-15784), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(164, new ESSpawn(this, 164, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185796,182616,-15608), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(165, new ESSpawn(this, 165, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184970,184385,-15648), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(166, new ESSpawn(this, 166, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185995,180809,-15512), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(167, new ESSpawn(this, 167, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185352,182872,-15632), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(168, new ESSpawn(this, 168, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185624,184294,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(169, new ESSpawn(this, 169, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184486,185774,-15816), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(170, new ESSpawn(this, 170, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-186496,184112,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(171, new ESSpawn(this, 171, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184232,185976,-15816), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(172, new ESSpawn(this, 172, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184994,185673,-15792), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(173, new ESSpawn(this, 173, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185733,184203,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(174, new ESSpawn(this, 174, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185079,184294,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(175, new ESSpawn(this, 175, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184803,180710,-15528), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(176, new ESSpawn(this, 176, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-186293,180413,-15528), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(177, new ESSpawn(this, 177, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185352,182936,-15632), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(178, new ESSpawn(this, 178, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184356,180611,-15496), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(179, new ESSpawn(this, 179, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185375,186784,-15816), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(180, new ESSpawn(this, 180, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184867,186784,-15816), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(181, new ESSpawn(this, 181, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180553,180454,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(182, new ESSpawn(this, 182, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180422,180454,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(183, new ESSpawn(this, 183, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-181863,181138,-15120), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(184, new ESSpawn(this, 184, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-181732,180454,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(185, new ESSpawn(this, 185, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180684,180397,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(186, new ESSpawn(this, 186, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-182256,180682,-15112), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(187, new ESSpawn(this, 187, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185492,179492,-15392), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(188, new ESSpawn(this, 188, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185894,178538,-15336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(189, new ESSpawn(this, 189, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-186028,178856,-15336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(190, new ESSpawn(this, 190, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185224,179068,-15336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(191, new ESSpawn(this, 191, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185492,178538,-15336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(192, new ESSpawn(this, 192, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185894,178538,-15336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(193, new ESSpawn(this, 193, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180619,178855,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(194, new ESSpawn(this, 194, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180255,177892,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(195, new ESSpawn(this, 195, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-185804,176472,-15336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(196, new ESSpawn(this, 196, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184580,176370,-15320), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(197, new ESSpawn(this, 197, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184308,176166,-15320), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(198, new ESSpawn(this, 198, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-183764,177186,-15304), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(199, new ESSpawn(this, 199, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180801,177571,-15144), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(200, new ESSpawn(this, 200, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184716,176064,-15320), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(201, new ESSpawn(this, 201, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-184444,175452,-15296), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(202, new ESSpawn(this, 202, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180164,177464,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(203, new ESSpawn(this, 203, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-180164,178213,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(204, new ESSpawn(this, 204, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-179982,178320,-15152), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(205, new ESSpawn(this, 205, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-176925,177757,-15824), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(206, new ESSpawn(this, 206, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-176164,179282,-15720), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(207, new ESSpawn(this, 207, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175692,177613,-15800), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(208, new ESSpawn(this, 208, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175418,178117,-15824), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(209, new ESSpawn(this, 209, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-176103,177829,-15824), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(210, new ESSpawn(this, 210, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175966,177325,-15792), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(211, new ESSpawn(this, 211, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-174778,179732,-15664), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(212, new ESSpawn(this, 212, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175692,178261,-15824), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(213, new ESSpawn(this, 213, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-176038,179192,-15736), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(214, new ESSpawn(this, 214, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175660,179462,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(215, new ESSpawn(this, 215, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175912,179732,-15664), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(216, new ESSpawn(this, 216, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175156,180182,-15680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(217, new ESSpawn(this, 217, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-174240,182059,-15664), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(218, new ESSpawn(this, 218, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-175590,181478,-15640), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(219, new ESSpawn(this, 219, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-174510,181561,-15616), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(220, new ESSpawn(this, 220, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-174240,182391,-15688), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(221, new ESSpawn(this, 221, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-174105,182806,-15672), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(222, new ESSpawn(this, 222, GraciaSeeds.ANNIHILATION_REPTILIKON, new Location(-174645,182806,-15712), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));

		SPAWNS.put(223, new ESSpawn(this, 223, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-214962,182403,-10992), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(224, new ESSpawn(this, 224, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-215019,182493,-11000), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(225, new ESSpawn(this, 225, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-211374,180793,-11672), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(226, new ESSpawn(this, 226, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-211198,180661,-11680), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(227, new ESSpawn(this, 227, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-213097,178936,-12720), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(228, new ESSpawn(this, 228, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-213517,178936,-12712), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(229, new ESSpawn(this, 229, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-214105,179191,-12720), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(230, new ESSpawn(this, 230, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-213769,179446,-12720), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(231, new ESSpawn(this, 231, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-214021,179344,-12720), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(232, new ESSpawn(this, 232, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-210582,180595,-11672), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(233, new ESSpawn(this, 233, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-210934,180661,-11696), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(234, new ESSpawn(this, 234, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207058,178460,-12656), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(235, new ESSpawn(this, 235, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207454,179151,-11368), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(236, new ESSpawn(this, 236, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207422,181365,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(237, new ESSpawn(this, 237, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207358,180627,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(238, new ESSpawn(this, 238, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207230,180996,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(239, new ESSpawn(this, 239, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-208515,184160,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(240, new ESSpawn(this, 240, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207613,184000,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(241, new ESSpawn(this, 241, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-208597,183760,-11352), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(242, new ESSpawn(this, 242, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206710,176142,-12656), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(243, new ESSpawn(this, 243, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206361,178136,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(244, new ESSpawn(this, 244, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206178,178630,-12672), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(245, new ESSpawn(this, 245, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-205738,178715,-12656), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(246, new ESSpawn(this, 246, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206442,178205,-12648), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(247, new ESSpawn(this, 247, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206585,178874,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(248, new ESSpawn(this, 248, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206073,179366,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(249, new ESSpawn(this, 249, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206009,178628,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(250, new ESSpawn(this, 250, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206155,181301,-12656), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(251, new ESSpawn(this, 251, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206595,181641,-12656), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(252, new ESSpawn(this, 252, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206507,181641,-12656), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(253, new ESSpawn(this, 253, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206507,181471,-12640), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(254, new ESSpawn(this, 254, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206974,175972,-12672), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(255, new ESSpawn(this, 255, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206304,175130,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(256, new ESSpawn(this, 256, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206886,175802,-12672), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(257, new ESSpawn(this, 257, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207238,175972,-12672), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(258, new ESSpawn(this, 258, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206386,174857,-11328), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(259, new ESSpawn(this, 259, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-206386,175039,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(260, new ESSpawn(this, 260, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-205976,174584,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(261, new ESSpawn(this, 261, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-207367,184320,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(262, new ESSpawn(this, 262, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219002,180419,-12608), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(263, new ESSpawn(this, 263, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218853,182790,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(264, new ESSpawn(this, 264, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218853,183343,-12600), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(265, new ESSpawn(this, 265, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218358,186247,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(266, new ESSpawn(this, 266, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218358,186083,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(267, new ESSpawn(this, 267, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-217574,185796,-11352), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(268, new ESSpawn(this, 268, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219178,181051,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(269, new ESSpawn(this, 269, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-220171,180313,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(270, new ESSpawn(this, 270, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219293,183738,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(271, new ESSpawn(this, 271, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219381,182553,-12584), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(272, new ESSpawn(this, 272, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219600,183024,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(273, new ESSpawn(this, 273, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219940,182680,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(274, new ESSpawn(this, 274, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219260,183884,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(275, new ESSpawn(this, 275, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219855,183540,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(276, new ESSpawn(this, 276, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218946,186575,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(277, new ESSpawn(this, 277, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219882,180103,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(278, new ESSpawn(this, 278, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219266,179787,-12584), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(279, new ESSpawn(this, 279, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219201,178337,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(280, new ESSpawn(this, 280, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219716,179875,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(281, new ESSpawn(this, 281, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219716,180021,-11328), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(282, new ESSpawn(this, 282, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219989,179437,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(283, new ESSpawn(this, 283, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219078,178298,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(284, new ESSpawn(this, 284, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218684,178954,-11328), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(285, new ESSpawn(this, 285, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219089,178456,-11328), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(286, new ESSpawn(this, 286, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-220266,177623,-12608), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(287, new ESSpawn(this, 287, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219201,178025,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(288, new ESSpawn(this, 288, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219142,177044,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(289, new ESSpawn(this, 289, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219690,177895,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(290, new ESSpawn(this, 290, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219754,177623,-12584), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(291, new ESSpawn(this, 291, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218791,177830,-12584), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(292, new ESSpawn(this, 292, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218904,176219,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(293, new ESSpawn(this, 293, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218768,176384,-12584), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(294, new ESSpawn(this, 294, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218774,177626,-11320), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(295, new ESSpawn(this, 295, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218774,177792,-11328), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(296, new ESSpawn(this, 296, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219880,175901,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(297, new ESSpawn(this, 297, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219210,176054,-12592), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(298, new ESSpawn(this, 298, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219850,175991,-12608), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(299, new ESSpawn(this, 299, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-219079,175021,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(300, new ESSpawn(this, 300, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218812,174229,-11344), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		SPAWNS.put(301, new ESSpawn(this, 301, GraciaSeeds.ANNIHILATION_COKRAKON, new Location(-218723,174669,-11336), new int[] { 18678, 18679, 18680, 18681, 18682, 18683 }));
		// @formatter:on
	}

	public class ESSpawn
	{
		internal readonly int _spawnId;
		internal readonly GraciaSeeds _seedId;
		internal readonly int[] _npcIds;
		internal readonly Location _loc;

		private readonly EnergySeeds _script;

		public ESSpawn(EnergySeeds script, int spawnId, GraciaSeeds seedId, Location loc, int[] npcIds)
		{
			_script = script;
			_spawnId = spawnId;
			_seedId = seedId;
			_loc = loc;
			_npcIds = npcIds;
		}

		public void scheduleRespawn(long waitTime)
		{
			StatSet @params = new StatSet();
			@params.set("spawn", this);
			_script.startScriptTimer("RESPAWN_" + _spawnId, @params, waitTime);
		}
	}

	/**
	 * Checks if a specific seed is currently active.<br>
	 * This method evaluates the state of different {@code GraciaSeeds}.
	 * @param seed The type of {@code GraciaSeeds} to check.
	 * @return {@code true} if the seed is active, {@code false} otherwise.
	 */
	protected bool isSeedActive(GraciaSeeds seed)
	{
		switch (seed)
		{
			case GraciaSeeds.INFINITY:
			{
				return false;
			}
			case GraciaSeeds.DESTRUCTION:
			{
				return SeedOfDestructionManager.getInstance().getSoDState() == 2;
			}
			case GraciaSeeds.ANNIHILATION_BISTAKON:
			case GraciaSeeds.ANNIHILATION_REPTILIKON:
			case GraciaSeeds.ANNIHILATION_COKRAKON:
			{
				return true;
			}
		}

		return true;
	}

	/**
	 * Spawns the middle seeds for the Seed of Infinity.<br>
	 * This method iterates through {@code SOI_MIDDLE_SEEDS} to create NPCs.<br>
	 * It sets the respawn delay and amount for each spawned NPC.
	 */
	public void soiSeedSpawn()
	{
		foreach (int[] spawn in Each(SOI_MIDDLE_SEEDS))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				Npc npc = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4]);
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

				soiList.add(npc);
			}
		}
	}

	/**
	 * Stops the Seed of Infinity event by removing active NPCs.<br>
	 * This method deletes all NPCs currently stored in the {@code soiList}.<br>
	 * It then clears the {@code soiList} to reset the state.
	 */
	public void soiSeedStop()
	{
		if (!soiList.isEmpty())
		{
			foreach (Npc npc in Each(soiList))
			{
				if (npc != null)
				{
					npc.deleteMe();
				}
			}
		}

		soiList.clear();
	}

	/**
	 * Spawns the NPCs for the Seed of Infinity Close Mouth area.<br>
	 * This method iterates through {@code SOI_WORLD_CLOSEMOUTHS} to create instances.<br>
	 * Each spawned NPC is added to the {@code soiclosemouthList}.
	 */
	public void soiCloseMouthSpawn()
	{
		foreach (int[] spawn in Each(SOI_WORLD_CLOSEMOUTHS))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				Npc npc = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4]);
				soiclosemouthList.add(npc);
			}
		}
	}

	/**
	 * Stops the "Close Mouth" event by removing all active NPCs.<br>
	 * This method iterates through the {@code soiclosemouthList}.<br>
	 * It deletes each NPC found in the list and then clears the list.
	 */
	public void soiCloseMouthStop()
	{
		if (!soiclosemouthList.isEmpty())
		{
			foreach (Npc npc in Each(soiclosemouthList))
			{
				if (npc != null)
				{
					npc.deleteMe();
				}
			}
		}

		soiclosemouthList.clear();
	}

	/**
	 * Spawns the world mouths for the Seed of Infinity event.<br>
	 * This method iterates through {@code SOI_WORLD_MOUTHS} to create NPCs.<br>
	 * Each spawned NPC is added to the {@code soimouthList}.
	 */
	public void soiMouthSpawn()
	{
		foreach (int[] spawn in Each(SOI_WORLD_MOUTHS))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				Npc npc = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4]);
				soimouthList.add(npc);
			}
		}
	}

	/**
	 * Stops the Soi Mouth event by removing all active NPCs.<br>
	 * This method iterates through the {@code soimouthList}.<br>
	 * It deletes each {@code Npc} found in the list.<br>
	 * Finally, it clears the {@code soimouthList}.
	 */
	public void soiMouthStop()
	{
		if (!soimouthList.isEmpty())
		{
			foreach (Npc npc in Each(soimouthList))
			{
				if (npc != null)
				{
					npc.deleteMe();
				}
			}
		}

		soimouthList.clear();
	}

	/**
	 * Spawns the Abyss Gaze 2 monsters into the world.<br>
	 * This method iterates through the {@code SOI_WORLD_ABYSSGAZE2} data.<br>
	 * It creates each monster and adds it to the {@code soiabyssgaze2List}.
	 */
	public void soiAbyssGaze2Spawn()
	{
		foreach (int[] spawn in Each(SOI_WORLD_ABYSSGAZE2))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				Npc npc = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4]);
				soiabyssgaze2List.add(npc);
			}
		}
	}

	/**
	 * Stops the Abyss Gaze 2 event.<br>
	 * This method removes all active NPCs from the {@code soiabyssgaze2List}.<br>
	 * It calls {@code deleteMe()} on each NPC and then clears the list.
	 */
	public void soiAbyssGaze2Stop()
	{
		if (!soiabyssgaze2List.isEmpty())
		{
			foreach (Npc npc in Each(soiabyssgaze2List))
			{
				if (npc != null)
				{
					npc.deleteMe();
				}
			}
		}

		soiabyssgaze2List.clear();
	}

	/**
	 * Spawns the Abyss Gaze 1 monsters into the world.<br>
	 * This method iterates through the {@code SOI_WORLD_ABYSSGAZE1} data.<br>
	 * It creates each monster and adds it to the {@code soiabyssgaze1List}.
	 */
	public void soiAbyssGaze1Spawn()
	{
		foreach (int[] spawn in Each(SOI_WORLD_ABYSSGAZE1))
		{
			for (int i = 0; i < spawn[6]; i++)
			{
				Npc npc = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4]);
				soiabyssgaze1List.add(npc);
			}
		}
	}

	/**
	 * Stops the Abyss Gaze 1 event.<br>
	 * This method removes all active NPCs from the {@code soiabyssgaze1List}.<br>
	 * It calls {@code deleteMe()} on each NPC and clears the list.
	 */
	public void soiAbyssGaze1Stop()
	{
		if (!soiabyssgaze1List.isEmpty())
		{
			foreach (Npc npc in Each(soiabyssgaze1List))
			{
				if (npc != null)
				{
					npc.deleteMe();
				}
			}
		}

		soiabyssgaze1List.clear();
	}
}
