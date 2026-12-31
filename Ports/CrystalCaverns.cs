#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

internal class CrystalCaverns : InstanceScript
{
	public class CrystalGolem
	{
		internal DroppedItem foodItem = null;
		internal bool isAtDestination = false;
		internal Location oldLoc = null;
	}

	// Items
	private const int WHITE_SEED_OF_EVIL_SHARD = 9597;
	private const int BLACK_SEED_OF_EVIL_SHARD = 9598;
	private const int CONTAMINATED_CRYSTAL = 9690;
	private const int RED_CORAL = 9692;
	private const int CRYSTAL_FRAGMENT = 9693;
	private const int SECRET_KEY = 9694;
	private const int BLUE_CRYSTAL = 9695;
	private const int RED_CRYSTAL = 9696;
	private const int CLEAR_CRYSTAL = 9697;

	// NPCs
	private const int ORACLE_GUIDE_1 = 32281;
	private const int ORACLE_GUIDE_2 = 32278;
	private const int ORACLE_GUIDE_3 = 32280;
	private const int ORACLE_GUIDE_4 = 32279;
	private const int CRYSTALLINE_GOLEM = 32328;
	private static readonly int[] DOOR_OPENING_TRAP = new int[] {
		18378,
		143680,
		142608,
		-11886,
		0
	};
	private const int GATEKEEPER_LOHAN = 22275;
	private const int GATEKEEPER_PROVO = 22277;
	private const int TOURMALINE = 22292;
	private const int TEROD = 22301;
	private const int DOLPH = 22299;
	private const int WEYLIN = 22298;
	private const int GUARDIAN_OF_THE_SQUARE = 22303;
	private const int GUARDIAN_OF_THE_EMERALD = 22304;
	private const int TEARS = 25534;
	private const int TEARS_COPY = 25535;
	private const int KECHI = 25532;
	private const int KECHIS_HENCHMAN = 25533;
	private const int BAYLOR = 29099;
	private const int DARNEL = 25531;
	private const int ALARM = 18474;
	private static readonly int[] CGMOBS = new int[] {
		22311,
		22312,
		22313,
		22314,
		22315,
		22316,
		22317
	};
	private static readonly int[] SPAWN = new int[] {
		60000,
		120000,
		90000,
		60000,
		50000,
		40000
	}; // Kechi Hencmans spawn times
	private static readonly int[] MOBLIST = new int[] {
		22279,
		22280,
		22281,
		22282,
		22283,
		22285,
		22286,
		22287,
		22288,
		22289,
		22293,
		22294,
		22295,
		22296,
		22297,
		22305,
		22306,
		22307,
		22416,
		22418,
		22419,
		22420
	};

	// Locations
	private static readonly Location START_LOC = new Location(143348, 148707, -11972);

	// Misc
	private const int TEMPLATE_ID = 10;
	private const int MIN_LEVEL = 78;
	private const int DOOR1 = 24220021;
	private const int DOOR2 = 24220024;
	private const int DOOR3 = 24220023;
	private const int DOOR4 = 24220061;
	private const int DOOR5 = 24220025;
	private const int DOOR6 = 24220022;
	private static readonly int[] ZONES = new int[] {
		20105,
		20106,
		20107
	};
	private static readonly int[][] ALARMSPAWN = new int[][] {
		// @formatter:off
		new int[] {153572, 141277, -12738},
		new int[] {153572, 142852, -12738},
		new int[] {154358, 142075, -12738},
		new int[] {152788, 142075, -12738}
	};

	// Oracle order
	private static readonly int[][] ordreOracle1 = new int[][] {
		new int[] {32274, 147090, 152505, -12169, 31613},
		new int[] {32275, 147090, 152575, -12169, 31613},
		new int[] {32274, 147090, 152645, -12169, 31613},
		new int[] {32274, 147090, 152715, -12169, 31613}
	};

	private static readonly int[][] ordreOracle2 = new int[][] {
		new int[] {32274, 149783, 152505, -12169, 31613},
		// {32274, 149783, 152575, -12169, 31613},
		new int[] {32274, 149783, 152645, -12169, 31613},
		new int[] {32276, 149783, 152715, -12169, 31613}
	};

	private static readonly int[][] ordreOracle3 = new int[][] {
		new int[] {32274, 152461, 152505, -12169, 31613},
		// {32274, 152461, 152575, -12169, 31613},
		new int[] {32277, 152461, 152645, -12169, 31613},
		// {32274, 152461, 152715, -12169, 31613}
	};
	private int[][] HALL_SPAWNS = new int[][] {
		new int[] {141842, 152556, -11814, 50449},
		new int[] {141503, 153395, -11814, 40738},
		new int[] {141070, 153201, -11814, 39292},
		new int[] {141371, 152986, -11814, 35575},
		new int[] {141602, 154188, -11814, 24575},
		new int[] {141382, 154719, -11814, 37640},
		new int[] {141376, 154359, -11814, 12054},
		new int[] {140895, 154383, -11814, 37508},
		new int[] {140972, 154740, -11814, 52690},
		new int[] {141045, 154504, -11814, 50674},
		new int[] {140757, 152740, -11814, 39463},
		new int[] {140406, 152376, -11814, 16599},
		new int[] {140268, 152007, -11817, 45316},
		new int[] {139996, 151485, -11814, 47403},
		new int[] {140378, 151190, -11814, 58116},
		new int[] {140521, 150711, -11815, 55997},
		new int[] {140816, 150215, -11814, 53682},
		new int[] {141528, 149909, -11814, 22020},
		new int[] {141644, 150360, -11817, 13283},
		new int[] {142048, 150695, -11815, 5929},
		new int[] {141852, 151065, -11817, 27071},
		new int[] {142408, 151211, -11815, 2402},
		new int[] {142481, 151762, -11815, 12876},
		new int[] {141929, 152193, -11815, 27511},
		new int[] {142083, 151791, -11814, 47176},
		new int[] {141435, 150402, -11814, 41798},
		new int[] {140390, 151199, -11814, 50069},
		new int[] {140557, 151849, -11814, 45293},
		new int[] {140964, 153445, -11814, 56672},
		new int[] {142851, 154109, -11814, 24920},
		new int[] {142379, 154725, -11814, 30342},
		new int[] {142816, 154712, -11814, 33193},
		new int[] {142276, 154223, -11814, 33922},
		new int[] {142459, 154490, -11814, 33184},
		new int[] {142819, 154372, -11814, 21318},
		new int[] {141157, 154541, -11814, 27090},
		new int[] {141095, 150281, -11814, 55186}
	};

	// first spawns
	private int[][] FIRST_SPAWNS = new int[][] {
		new int[] {22276, 148109, 149601, -12132, 34490},
		new int[] {22276, 148017, 149529, -12132, 33689},
		new int[] {22278, 148065, 151202, -12132, 35323},
		new int[] {22278, 147966, 151117, -12132, 33234},
		new int[] {22279, 144063, 150238, -12132, 29654},
		new int[] {22279, 144300, 149118, -12135, 5520},
		new int[] {22279, 144397, 149337, -12132, 644},
		new int[] {22279, 144426, 150639, -12132, 50655},
		new int[] {22282, 145841, 151097, -12132, 31810},
		new int[] {22282, 144387, 149958, -12132, 61173},
		new int[] {22282, 145821, 149498, -12132, 31490},
		new int[] {22282, 146619, 149694, -12132, 33374},
		new int[] {22282, 146669, 149244, -12132, 31360},
		new int[] {22284, 144147, 151375, -12132, 58395},
		new int[] {22284, 144485, 151067, -12132, 64786},
		new int[] {22284, 144356, 149571, -12132, 63516},
		new int[] {22285, 144151, 150962, -12132, 664},
		new int[] {22285, 146657, 151365, -12132, 33154},
		new int[] {22285, 146623, 150857, -12132, 28034},
		new int[] {22285, 147046, 151089, -12132, 32941},
		new int[] {22285, 145704, 151255, -12132, 32523},
		new int[] {22285, 145359, 151101, -12132, 32767},
		new int[] {22285, 147785, 150817, -12132, 27423},
		new int[] {22285, 147727, 151375, -12132, 37117},
		new int[] {22285, 145428, 149494, -12132, 890},
		new int[] {22285, 145601, 149682, -12132, 32442},
		new int[] {22285, 147003, 149476, -12132, 31554},
		new int[] {22285, 147738, 149210, -12132, 20971},
		new int[] {22285, 147769, 149757, -12132, 34980}
	};

	// Emerald Square
	private int[][] EMERALD_SPAWNS = new int[][] {
		new int[] {22280, 144437, 143395, -11969, 34248},
		new int[] {22281, 149241, 143735, -12230, 24575},
		new int[] {22281, 147917, 146861, -12289, 60306},
		new int[] {22281, 144406, 147782, -12133, 14349},
		new int[] {22281, 144960, 146881, -12039, 23881},
		new int[] {22281, 144985, 147679, -12135, 27594},
		new int[] {22283, 147784, 143540, -12222, 2058},
		new int[] {22283, 149091, 143491, -12230, 24836},
		new int[] {22287, 144479, 147569, -12133, 20723},
		new int[] {22287, 145158, 146986, -12058, 21970},
		new int[] {22287, 145142, 147175, -12092, 24420},
		new int[] {22287, 145110, 147133, -12088, 22465},
		new int[] {22287, 144664, 146604, -12028, 14861},
		new int[] {22287, 144596, 146600, -12028, 14461},
		new int[] {22288, 143925, 146773, -12037, 10813},
		new int[] {22288, 144415, 147070, -12069, 8568},
		new int[] {22288, 143794, 145584, -12027, 14849},
		new int[] {22288, 143429, 146166, -12030, 4078},
		new int[] {22288, 144477, 147009, -12056, 8752},
		new int[] {22289, 142577, 145319, -12029, 5403},
		new int[] {22289, 143831, 146902, -12051, 9717},
		new int[] {22289, 143714, 146705, -12028, 10044},
		new int[] {22289, 143937, 147134, -12078, 7517},
		new int[] {22293, 143356, 145287, -12027, 8126},
		new int[] {22293, 143462, 144352, -12008, 25905},
		new int[] {22293, 143745, 142529, -11882, 17102},
		new int[] {22293, 144574, 144032, -12005, 34668},
		new int[] {22295, 143992, 142419, -11884, 19697},
		new int[] {22295, 144671, 143966, -12004, 32088},
		new int[] {22295, 144440, 143269, -11957, 34169},
		new int[] {22295, 142642, 146362, -12028, 281},
		new int[] {22295, 143865, 142707, -11881, 21326},
		new int[] {22295, 143573, 142530, -11879, 16141},
		new int[] {22295, 143148, 146039, -12031, 65014},
		new int[] {22295, 143001, 144853, -12014, 0},
		new int[] {22296, 147505, 146580, -12260, 59041},
		new int[] {22296, 149366, 146932, -12358, 39407},
		new int[] {22296, 149284, 147029, -12352, 41120},
		new int[] {22296, 149439, 143940, -12230, 23189},
		new int[] {22296, 147698, 143995, -12220, 27028},
		new int[] {22296, 141885, 144969, -12007, 2526},
		new int[] {22296, 147843, 143763, -12220, 28386},
		new int[] {22296, 144753, 143650, -11982, 35429},
		new int[] {22296, 147613, 146760, -12271, 56296}
	};

	private int[][] ROOM1_SPAWNS = new int[][] {
		new int[] {22288, 143114, 140027, -11888, 15025},
		new int[] {22288, 142173, 140973, -11888, 55698},
		new int[] {22289, 143210, 140577, -11888, 17164},
		new int[] {22289, 142638, 140107, -11888, 6571},
		new int[] {22297, 142547, 140938, -11888, 48556},
		new int[] {22298, 142690, 140479, -11887, 7663}
	};

	private int[][] ROOM2_SPAWNS = new int[][] {
		new int[] {22303, 146276, 141483, -11880, 34643},
		new int[] {22287, 145707, 142161, -11880, 28799},
		new int[] {22288, 146857, 142129, -11880, 33647},
		new int[] {22288, 146869, 142000, -11880, 31215},
		new int[] {22289, 146897, 140880, -11880, 19210}
	};

	private int[][] ROOM3_SPAWNS = new int[][] {
		new int[] {22302, 145123, 143713, -12808, 65323},
		new int[] {22294, 145188, 143331, -12808, 496},
		new int[] {22294, 145181, 144104, -12808, 64415},
		new int[] {22293, 144994, 143431, -12808, 65431},
		new int[] {22293, 144976, 143915, -12808, 61461}
	};

	private int[][] ROOM4_SPAWNS = new int[][] {
		new int[] {22304, 150563, 142240, -12108, 16454},
		new int[] {22294, 150769, 142495, -12108, 16870},
		new int[] {22281, 150783, 141995, -12108, 20033},
		new int[] {22283, 150273, 141983, -12108, 16043},
		new int[] {22294, 150276, 142492, -12108, 13540}
	};

	// Steam Corridor
	private int[][] STEAM1_SPAWNS = new int[][] {
		new int[] {22305, 145260, 152387, -12165, 32767},
		new int[] {22305, 144967, 152390, -12165, 30464},
		new int[] {22305, 145610, 152586, -12165, 17107},
		new int[] {22305, 145620, 152397, -12165, 8191},
		new int[] {22418, 146081, 152847, -12165, 31396},
		new int[] {22418, 146795, 152641, -12165, 33850},
		// {22308, 145093, 152502, -12165, 31841},
		// {22308, 146158, 152776, -12165, 30810},
		// {22308, 146116, 152976, -12133, 32571}
	};
	private int[][] STEAM2_SPAWNS = new int[][] {
		new int[] {22306, 147740, 152767, -12165, 65043},
		new int[] {22306, 148215, 152828, -12165, 970},
		new int[] {22306, 147743, 152846, -12165, 64147},
		// {22308, 147849, 152854, -12165, 60534},
		// {22308, 147754, 152908, -12141, 59827},
		// {22308, 148194, 152681, -12165, 63620},
		// {22308, 147767, 152939, -12133, 63381},
		// {22309, 147737, 152671, -12165, 65320},
		new int[] {22418, 148207, 152725, -12165, 61801},
		new int[] {22419, 149058, 152828, -12165, 64564}
	};

	private int[][] STEAM3_SPAWNS = new int[][] {
		new int[] {22307, 150735, 152316, -12145, 31930},
		new int[] {22307, 150725, 152467, -12165, 33635},
		new int[] {22307, 151058, 152316, -12146, 65342},
		new int[] {22307, 151057, 152461, -12165, 2171},
		// {22308, 150794, 152455, -12165, 31613},
		// {22308, 150665, 152383, -12165, 32767},
		// {22308, 151697, 152621, -12167, 31423},
		// {22309, 151061, 152581, -12165, 6228},
		// {22309, 150653, 152253, -12132, 31343},
		// {22309, 150628, 152431, -12165, 33022},
		// {22309, 151620, 152487, -12165, 30114},
		// {22309, 151672, 152544, -12165, 31846},
		// {22309, 150488, 152350, -12165, 29072},
		// {22310, 151139, 152238, -12132, 1069}
	};

	private int[][] STEAM4_SPAWNS = new int[][] {
		// {22308, 151707, 150199, -12165, 32859},
		// {22308, 152091, 150140, -12165, 32938},
		// {22308, 149757, 150204, -12138, 65331},
		// {22308, 149950, 150307, -12132, 62437},
		// {22308, 149901, 150322, -12132, 62136},
		// {22309, 150071, 150173, -12165, 64943},
		new int[] {22416, 151636, 150280, -12142, 36869},
		new int[] {22416, 149893, 150232, -12165, 64258},
		new int[] {22416, 149864, 150110, -12165, 65054},
		new int[] {22416, 151926, 150218, -12165, 31613},
		new int[] {22420, 149986, 150051, -12165, 105},
		new int[] {22420, 151970, 149997, -12165, 32170},
		new int[] {22420, 150744, 150006, -12165, 63},
		// {22417, 149782, 150188, -12151, 64001}
		// @formatter:on
	};
	private const int DRAGONSCALETIME = 3000;
	private const int DRAGONCLAWTIME = 3000;

	/**
	 * Private constructor for the {@code CrystalCaverns} class.<br>
	 * This constructor initializes the instance data.<br>
	 * It sets up NPCs, talk IDs, and kill requirements.
	 */
	private CrystalCaverns() : base(TEMPLATE_ID)
	{

		addStartNpc(ORACLE_GUIDE_1, ORACLE_GUIDE_4);
		addTalkId(ORACLE_GUIDE_1, ORACLE_GUIDE_3, ORACLE_GUIDE_4, 32275, 32276, 32277);
		addFirstTalkId(ORACLE_GUIDE_1, ORACLE_GUIDE_2, ORACLE_GUIDE_4, CRYSTALLINE_GOLEM, 32274, 32275, 32276, 32277);
		addKillId(TEARS, GATEKEEPER_LOHAN, GATEKEEPER_PROVO, TEROD, WEYLIN, DOLPH, DARNEL, KECHI, GUARDIAN_OF_THE_SQUARE, GUARDIAN_OF_THE_EMERALD, TOURMALINE, BAYLOR, ALARM);
		addSkillSeeId(BAYLOR, 25534, 32275, 32276, 32277);
		addTrapActionId(DOOR_OPENING_TRAP[0]);
		addSpellFinishedId(BAYLOR);
		addAttackId(TEARS);
		addKillId(MOBLIST);
		addKillId(CGMOBS);
		addEnterZoneId(ZONES);
		addExitZoneId(ZONES);
	}

	/**
	 * Handles various game events within the Crystal Caverns instance.<br>
	 * It processes logic for teleportation, timers, NPC spawning, and boss mechanics.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} associated with the current action.
	 * @param player The {@code Player} involved in the interaction.
	 * @return A string representing the result of the event processing.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
		{
			if (@event.equalsIgnoreCase("TeleportOut"))
			{
				teleportPlayer(player, new Location(149413, 173078, -5014), 0);
			}
			else if (@event.equalsIgnoreCase("TeleportParme"))
			{
				teleportPlayer(player, new Location(153689, 142226, -9750), world.getId());
			}
			else if (@event.equalsIgnoreCase("EmeraldSteam"))
			{
				runEmerald(world);
				foreach (Npc oracle in Each(world.getParameters().getList<Npc>("oracle")))
				{
					oracle.decayMe();
				}
			}
			else if (@event.equalsIgnoreCase("CoralGarden"))
			{
				runCoral(world);
				foreach (Npc oracle in Each(world.getParameters().getList<Npc>("oracle")))
				{
					oracle.decayMe();
				}
			}
		}

		return null;
	}

	/**
	 * Handles the timer events within the Crystal Caverns instance.<br>
	 * It processes logic for timers, NPC spawning, and boss mechanics.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} associated with the current action.
	 * @param player The {@code Player} involved in the interaction.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
		{
			if (@event.equalsIgnoreCase("Timer2") || @event.equalsIgnoreCase("Timer3") || @event.equalsIgnoreCase("Timer4") || @event.equalsIgnoreCase("Timer5"))
			{
				if (player.getInstanceId() == world.getId())
				{
					teleportPlayer(player, new Location(144653, 152606, -12126), world.getId());
					player.stopSkillEffects(SkillFinishType.REMOVED, 5239);
					SkillData.getInstance().getSkill(5239, 1).applyEffects(player, player);
					startScriptTimer("Timer2", 300000, npc, player);
				}
			}
			else if (@event.equalsIgnoreCase("Timer21") || @event.equalsIgnoreCase("Timer31") || @event.equalsIgnoreCase("Timer41") || @event.equalsIgnoreCase("Timer51"))
			{
				world.removeNpcs();
				getNpcList2(world).clear();
				runSteamRooms(world, STEAM1_SPAWNS, 22);
				startScriptTimer("Timer21", 300000, npc);
			}

			else if (@event.equalsIgnoreCase("checkKechiAttack"))
			{
				if (npc.isInCombat())
				{
					startScriptTimer("spawnGuards", SPAWN[0], npc);
					cancelScriptTimers("checkKechiAttack");
					world.openCloseDoor(DOOR4, false);
					world.openCloseDoor(DOOR3, false);
				}
				else
				{
					startScriptTimer("checkKechiAttack", 1000, npc);
				}
			}
			else if (@event.equalsIgnoreCase("spawnGuards"))
			{
				int kechisHenchmanSpawn = world.getParameters().getInt("kechisHenchmanSpawn", 0) + 1;
				world.setParameter("kechisHenchmanSpawn", kechisHenchmanSpawn);
				List<Npc> guards = world.getParameters().getList<Npc>("guards");
				guards.add(addSpawn(KECHIS_HENCHMAN, 153622, 149699, -12131, 56890, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153609, 149622, -12131, 64023, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153606, 149428, -12131, 64541, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153601, 149534, -12131, 64901, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153620, 149354, -12131, 1164, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153637, 149776, -12131, 61733, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153638, 149292, -12131, 64071, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153647, 149857, -12131, 59402, false, 0, true, world.getId()));
				guards.add(addSpawn(KECHIS_HENCHMAN, 153661, 149227, -12131, 65275, false, 0, true, world.getId()));
				if (kechisHenchmanSpawn <= 5)
				{
					startScriptTimer("spawnGuards", SPAWN[kechisHenchmanSpawn], npc);
				}
				else
				{
					cancelScriptTimers("spawnGuards");
				}
			}
			else if (@event.equalsIgnoreCase("spawn_oracle"))
			{
				addSpawn(32271, 153572, 142075, -9728, 10800, false, 0, false, world.getId());
				addSpawn((getRandom(10) < 5 ? 29116 : 29117), npc.getX(), npc.getY(), npc.getZ(), npc.getHeading(), false, 0, false, world.getId()); // Baylor's Chest
				addSpawn(ORACLE_GUIDE_4, 153572, 142075, -12738, 10800, false, 0, false, world.getId());
				cancelScriptTimer("baylor_despawn", npc);
				cancelScriptTimers("baylor_skill");
			}
			else if (@event.equalsIgnoreCase("baylorEffect0"))
			{
				npc.getAI().setIntentionIdle();
				npc.broadcastSocialAction(1);
				startScriptTimer("baylorCamera0", 11000, npc);
				startScriptTimer("baylorEffect1", 19000, npc);
			}
			else if (@event.equalsIgnoreCase("baylorCamera0"))
			{
				npc.broadcastPacket(new SpecialCamera(npc, 500, -45, 170, 5000, 9000, 0, 0, 1, 0, 0));
			}
			else if (@event.equalsIgnoreCase("baylorEffect1"))
			{
				npc.broadcastPacket(new SpecialCamera(npc, 300, 0, 120, 2000, 5000, 0, 0, 1, 0, 0));
				npc.broadcastSocialAction(3);
				startScriptTimer("baylorEffect2", 4000, npc);
			}
			else if (@event.equalsIgnoreCase("baylorEffect2"))
			{
				npc.broadcastPacket(new SpecialCamera(npc, 747, 0, 160, 2000, 3000, 0, 0, 1, 0, 0));
				npc.broadcastPacket(new MagicSkillUse(npc, npc, 5402, 1, 2000, 0));
				startScriptTimer("RaidStart", 2000, npc);
			}
			else if (@event.equalsIgnoreCase("BaylorMinions"))
			{
				List<Npc> animationMobs = world.getParameters().getList<Npc>("_animationMobs");
				for (int i = 0; i < 10; i++)
				{
					int radius = 300;
					int x = (int) (radius * JMath.cos(i * 0.618));
					int y = (int) (radius * JMath.sin(i * 0.618));
					Npc mob = addSpawn(29104, 153571 + x, 142075 + y, -12737, 0, false, 0, false, world.getId());
					mob.getAI().setIntentionIdle();
					animationMobs.add(mob);
				}

				startScriptTimer("baylorEffect0", 200, npc);
			}
			else if (@event.equalsIgnoreCase("RaidStart"))
			{
				world.getParameters().getObject<Npc>("_camera").decayMe();
				world.setParameter("_camera", null);
				npc.setParalyzed(false);
				foreach (Player p in Each(world.getParameters().getList<Player>("_raiders")))
				{
					p.setParalyzed(false);
					Throw(npc, p);
					if (p.getSummon() != null)
					{
						Throw(npc, p.getSummon());
					}
				}

				world.setParameter("_raidStatus", 0);
				List<Npc> animationMobs = world.getParameters().getList<Npc>("_animationMobs");
				foreach (Npc mob in Each(animationMobs))
				{
					mob.doDie(mob);
				}

				animationMobs.clear();
				startScriptTimer("baylor_despawn", 60000, npc, true);
				startScriptTimer("checkBaylorAttack", 1000, npc);
			}
			else if (@event.equalsIgnoreCase("checkBaylorAttack"))
			{
				if (npc.isInCombat())
				{
					cancelScriptTimers("checkBaylorAttack");
					startScriptTimer("baylor_alarm", 40000, npc);
					startScriptTimer("baylor_skill", 5000, npc, true);
					world.setParameter("_raidStatus", world.getParameters().getInt("_raidStatus", 0) + 1);
				}
				else
				{
					startScriptTimer("checkBaylorAttack", 1000, npc);
				}
			}
			else if (@event.equalsIgnoreCase("baylor_alarm"))
			{
				if (world.getParameters().getObject<Npc>("_alarm") == null)
				{
					int[] spawnLoc = getRandomEntry(ALARMSPAWN);
					npc.addSkill(SkillData.getInstance().getSkill(5244, 1));
					npc.addSkill(SkillData.getInstance().getSkill(5245, 1));
					Npc alarm = addSpawn(ALARM, spawnLoc[0], spawnLoc[1], spawnLoc[2], 10800, false, 0, false, world.getId());
					world.setParameter("_alarm", alarm);
					alarm.disableCoreAI(true);
					alarm.setImmobilized(true);
					alarm.broadcastSay(ChatType.SHOUT, NpcStringId.AN_ALARM_HAS_BEEN_SET_OFF_EVERYBODY_WILL_BE_IN_DANGER_IF_THEY_ARE_NOT_TAKEN_CARE_OF_IMMEDIATELY);
				}
			}
			else if (@event.equalsIgnoreCase("baylor_skill"))
			{
				StatSet worldParams = world.getParameters();
				if (worldParams.getObject<Npc>("_baylor") == null)
				{
					cancelScriptTimers("baylor_skill");
				}
				else
				{
					int maxHp = npc.getMaxHp();
					double nowHp = npc.getStatus().getCurrentHp();
					int rand = getRandom(100);
					if ((nowHp < (maxHp * 0.2)) && (worldParams.getInt("_raidStatus", 0) < 3) && !npc.isAffectedBySkill(5224) && !npc.isAffectedBySkill(5225))
					{
						if ((nowHp < (maxHp * 0.15)) && (worldParams.getInt("_raidStatus", 0) == 2))
						{
							npc.doCast(SkillData.getInstance().getSkill(5225, 1));
							npc.broadcastSay(ChatType.SHOUT, NpcStringId.DEMON_KING_BELETH_GIVE_ME_THE_POWER_AAAHH);
						}
						else if ((rand < 10) || (nowHp < (maxHp * 0.15)))
						{
							npc.doCast(SkillData.getInstance().getSkill(5225, 1));
							npc.broadcastSay(ChatType.SHOUT, NpcStringId.DEMON_KING_BELETH_GIVE_ME_THE_POWER_AAAHH);
							startScriptTimer("baylor_remove_invul", 30000, worldParams.getObject<Npc>("_baylor"));
						}
					}
					else if ((nowHp < (maxHp * 0.3)) && (rand > 50) && !npc.isAffectedBySkill(5225) && !npc.isAffectedBySkill(5224))
					{
						npc.doCast(SkillData.getInstance().getSkill(5224, 1));
					}
					else if (rand < 33)
					{
						npc.setTarget(getRandomEntry(worldParams.getList<Player>("_raiders")));
						npc.doCast(SkillData.getInstance().getSkill(5229, 1));
					}
				}
			}
			else if (@event.equalsIgnoreCase("baylor_remove_invul"))
			{
				npc.stopSkillEffects(SkillFinishType.SILENT, 5225);
			}
			else if (@event.equalsIgnoreCase("Baylor"))
			{
				Npc baylor = addSpawn(29099, 153572, 142075, -12738, 10800, false, 0, false, world.getId());
				world.setParameter("_baylor", baylor);
				baylor.setParalyzed(true);
				Npc camera = addSpawn(29120, 153273, 141400, -12738, 10800, false, 0, false, world.getId());
				world.setParameter("_camera", camera);
				camera.broadcastPacket(new SpecialCamera(camera, 700, -45, 160, 500, 15200, 0, 0, 1, 0, 0));
				startScriptTimer("baylorMinions", 2000, baylor);
			}
			else if (!@event.endsWith("Food"))
			{
				return;
			}
			else if (@event.equalsIgnoreCase("autoFood"))
			{
				Map<Npc, CrystalGolem> crystalGolems = getCrystalGolems(world);
				if (!crystalGolems.containsKey(npc))
				{
					crystalGolems.put(npc, new CrystalGolem());
				}

				if ((world.getStatus() != 3) || !crystalGolems.containsKey(npc) || (crystalGolems.get(npc).foodItem != null) || crystalGolems.get(npc).isAtDestination)
				{
					return;
				}

				CrystalGolem cryGolem = crystalGolems.get(npc);
				DroppedItem nearest = World.getNearestVisibleObjectInRange<DroppedItem>(npc, 300, obj => obj.getId() == CRYSTAL_FRAGMENT);
				if (nearest != null)
				{
					cryGolem.foodItem = nearest;
					startScriptTimer("getFood", 2000, npc);
				}
				else
				{
					if (getRandom(100) < 5)
					{
						npc.broadcastSay(ChatType.SHOUT, NpcStringId.AH_I_M_HUNGRY);
					}

					startScriptTimer("autoFood", 2000, npc);
				}

				return;
			}
			else if (!getCrystalGolems(world).containsKey(npc) || getCrystalGolems(world).get(npc).isAtDestination)
			{
				return;
			}
			else if (@event.equalsIgnoreCase("backFood"))
			{
				if (npc.getAI().getIntention() == Intention.ACTIVE)
				{
					cancelScriptTimers("backFood");
					npc.getAI().setIntentionIdle();
					getCrystalGolems(world).get(npc).foodItem = null;
					startScriptTimer("autoFood", 2000, npc);
				}
			}
			else if (@event.equalsIgnoreCase("reachFood"))
			{
				CrystalGolem cryGolem = getCrystalGolems(world).get(npc);
				int dx;
				int dy;
				if ((cryGolem.foodItem == null) || !cryGolem.foodItem.isSpawned())
				{
					npc.getAI().setIntentionMoveTo(cryGolem.oldLoc);
					cancelScriptTimers("reachFood");
					startScriptTimer("backFood", 2000, npc, true);
					return;
				}
				else if (npc.getAI().getIntention() == Intention.ACTIVE)
				{
					cryGolem.foodItem.deleteMe();
					npc.getAI().setIntentionIdle();
					cryGolem.foodItem = null;
					dx = npc.getX() - 142999;
					dy = npc.getY() - 151671;
					int d1 = (dx * dx) + (dy * dy);
					dx = npc.getX() - 139494;
					dy = npc.getY() - 151668;
					int d2 = (dx * dx) + (dy * dy);
					if ((d1 < 10000) || (d2 < 10000))
					{
						npc.broadcastPacket(new MagicSkillUse(npc, npc, 5441, 1, 1, 0));
						cryGolem.isAtDestination = true;
						int correctGolems = world.getParameters().getInt("correctGolems", 0) + 1;
						world.setParameter("correctGolems", correctGolems);
						if (correctGolems >= 2)
						{
							world.openCloseDoor(24220026, true);
							world.setStatus(4);
						}
					}
					else
					{
						startScriptTimer("autoFood", 2000, npc);
					}

					cancelScriptTimers("reachFood");
				}

				return;
			}
			else if (@event.equalsIgnoreCase("getFood"))
			{
				CrystalGolem cryGolem = getCrystalGolems(world).get(npc);
				Location newLoc = new Location(cryGolem.foodItem.getX(), cryGolem.foodItem.getY(), cryGolem.foodItem.getZ(), 0);
				cryGolem.oldLoc = new Location(npc.getX(), npc.getY(), npc.getZ(), npc.getHeading());
				npc.getAI().setIntentionMoveTo(newLoc);
				startScriptTimer("reachFood", 2000, npc, true);
				cancelScriptTimers("getFood");
			}
		}
	}

	/**
	 * Verifies if a {@code Player} meets all requirements to enter the instance.<br>
	 * Checks for GM status, party leadership, level, items, location, and cooldowns.
	 * @param player The {@code Player} attempting to enter.
	 * @return {@code true} if all conditions are met; {@code false} otherwise.
	 */
	protected bool checkConditions(Player player)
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

		foreach (Player partyMember in Each(party.getMembers()))
		{
			if (partyMember.getLevel() < MIN_LEVEL)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			Item item = partyMember.getInventory().getItemByItemId(CONTAMINATED_CRYSTAL);
			if (item == null)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_ITEM_REQUIREMENT_IS_NOT_SUFFICIENT_AND_CANNOT_BE_ENTERED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			if (!LocationUtil.checkIfInRange(1000, player, partyMember, true))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(partyMember, TEMPLATE_ID))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}
		}

		return true;
	}

	/**
	 * Verifies if a {@code Player} meets the requirements to enter the Oracle area.<br>
	 * Checks if the player is a GM or a party leader with all members nearby.<br>
	 * Ensures every party member possesses the required {@code RED_CORAL} item.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @return {@code true} if all conditions are met, {@code false} otherwise.
	 */
	private bool checkOracleConditions(Player player)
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

		foreach (Player partyMember in Each(party.getMembers()))
		{
			Item item = partyMember.getInventory().getItemByItemId(RED_CORAL);
			if (item == null)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_ITEM_REQUIREMENT_IS_NOT_SUFFICIENT_AND_CANNOT_BE_ENTERED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			if (!LocationUtil.checkIfInRange(1000, player, partyMember, true))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}
		}

		return true;
	}

	/**
	 * Verifies if a {@code Player} meets the requirements to enter Baylor.<br>
	 * Checks if the player is a GM or a party leader with all members nearby.<br>
	 * Ensures every party member possesses the required crystals.
	 * @param player The {@code Player} attempting to enter.
	 * @return {@code true} if all conditions are met, {@code false} otherwise.
	 */
	private bool checkBaylorConditions(Player player)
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

		foreach (Player partyMember in Each(party.getMembers()))
		{
			Item item1 = partyMember.getInventory().getItemByItemId(BLUE_CRYSTAL);
			Item item2 = partyMember.getInventory().getItemByItemId(RED_CRYSTAL);
			Item item3 = partyMember.getInventory().getItemByItemId(CLEAR_CRYSTAL);
			if ((item1 == null) || (item2 == null) || (item3 == null))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_ITEM_REQUIREMENT_IS_NOT_SUFFICIENT_AND_CANNOT_BE_ENTERED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			if (!LocationUtil.checkIfInRange(1000, player, partyMember, true))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}
		}

		return true;
	}

	// this should be handled from skill effect
	/**
	 * Throws the {@code effected} creature away from the {@code effector}.<br>
	 * It calculates a new destination based on the distance and angle between both creatures.<br>
	 * The method then updates the position of the {@code effected} creature to that location.
	 * @param effector The creature performing the throw action.
	 * @param effected The creature being thrown.
	 */
	private void Throw(Creature effector, Creature effected)
	{
		// Get current position of the Creature
		int curX = effected.getX();
		int curY = effected.getY();
		int curZ = effected.getZ();

		// Calculate distance between effector and effected current position
		int effectorX = effector.getX();
		int effectorY = effector.getY();
		double dx = effectorX - curX;
		double dy = effectorY - curY;
		double dz = effector.getZ() - curZ;
		double distance = JMath.sqrt((dx * dx) + (dy * dy));
		int offset = JMath.min((int) distance + 300, 1400);
		double cos;
		double sin;

		// Approximation for moving further when Z coordinates are different; TODO: handle Z axis movement better.
		offset += (int) JMath.abs(dz);
		if (offset < 5)
		{
			offset = 5;
		}

		if (distance < 1)
		{
			return;
		}

		// Calculate movement angles needed
		sin = dy / distance;
		cos = dx / distance;

		// Calculate the new destination with offset included
		int _x = effectorX - (int) (offset * cos);
		int _y = effectorY - (int) (offset * sin);
		int _z = curZ;
		Location destination = GeoEngine.getInstance().getValidLocation(curX, curY, curZ, _x, _y, _z, effected.getWorldInstance());
		effected.broadcastPacket(new FlyToLocation(effected, destination.getX(), destination.getY(), destination.getZ(), FlyType.THROW_UP));

		// maybe is need force set X,Y,Z
		effected.setXYZ(destination.getX(), destination.getY(), destination.getZ());
		effected.broadcastPacket(new ValidateLocation(effected));
	}

	/**
	 * Handles the logic when a player enters the instance.<br>
	 * If it is the first entrance, it welcomes the party and starts the Oracle event.<br>
	 * Otherwise, it simply teleports the player to the starting location.
	 * @param player The {@code Player} entering the instance.
	 * @param world The {@code Instance} where the player is entering.
	 * @param firstEntrance A boolean that is {@code true} if this is the players first time entering.
	 */
	public override void onEnter(Player player, WorldInstance world, bool firstEntrance)
	{
		if (firstEntrance)
		{
			world.setParameter("npcList1", new Map<Npc, bool>());
			world.setParameter("copys", new List<Npc>());
			world.setParameter("crystalGolems", new Map<Npc, CrystalGolem>());
			world.setParameter("OracleTriggered", new bool[3]);
			world.setParameter("roomsStatus", new int[4]);
			world.setParameter("openedDoors", new Map<Door, Player>());
			world.setParameter("npcList2", new Map<int, Map<Npc, bool>>());
			world.setParameter("oracles", new Map<Npc, Npc>());
			world.setParameter("keyKeepers", new List<Npc>());
			world.setParameter("guards", new List<Npc>());
			world.setParameter("oracle", new List<Npc>());
			world.setParameter("_raiders", new List<Player>());
			world.setParameter("_animationMobs", new List<Npc>());

			Party party = player.getParty();
			if (party == null)
			{
				// This can happen only if GM enters solo.
				player.sendMessage("Welcome to Crystal Caverns.");
				teleportPlayer(player, START_LOC, world.getId());
				world.addAllowed(player);
			}
			else
			{
				foreach (Player partyMember in Each(party.getMembers()))
				{
					partyMember.sendMessage("Welcome to Crystal Caverns.");
					teleportPlayer(partyMember, START_LOC, world.getId());
					world.addAllowed(partyMember);
				}
			}

			runOracle(world);
		}
		else
		{
			teleportPlayer(player, START_LOC, world.getId());
		}
	}

	/**
	 * Stops all current combat actions for the specified {@code Player}.<br>
	 * This method clears targets and cancels active attacks or casts.<br>
	 * It also applies these changes to any active {@code Summon} pet.<br>
	 * The AI intention is set to idle for both the player and their pet.
	 * @param player The {@code Player} whose actions need to be stopped.
	 */
	protected void stopAttack(Player player)
	{
		player.setTarget(null);
		player.abortAttack();
		player.abortCast();
		player.getAI().setIntentionIdle();
		Npc pet = player.getSummon();
		if (pet != null)
		{
			pet.setTarget(null);
			pet.abortAttack();
			pet.abortCast();
			pet.getAI().setIntentionIdle();
		}
	}

	/**
	 * Initializes the Oracle section of the instance.<br>
	 * This method sets the world status to {@code 0}.<br>
	 * It also adds a specific guide spawn to the oracle list.
	 * @param world The {@code Instance} object representing the current instance.
	 */
	protected void runOracle(WorldInstance world)
	{
		world.setStatus(0);

		world.getParameters().getList<Npc>("oracle").add(addSpawn(ORACLE_GUIDE_1, 143172, 148894, -11975, 0, false, 0, false, world.getId()));
	}

	/**
	 * Initializes the Emerald section of the instance.<br>
	 * Sets the world status to {@code 1}.<br>
	 * Executes the {@code runFirst} logic.<br>
	 * Opens the door identified by {@code DOOR1}.
	 * @param world The {@code Instance} object representing the current instance.
	 */
	protected void runEmerald(WorldInstance world)
	{
		world.setStatus(1);
		runFirst(world);
		world.openCloseDoor(DOOR1, true);
	}

	/**
	 * Executes the logic for the Coral section of the instance.<br>
	 * It updates the world status and opens specific doors.
	 * @param world The {@code Instance} object representing the current instance state.
	 */
	protected void runCoral(WorldInstance world)
	{
		world.setStatus(1);
		runHall(world);
		world.openCloseDoor(DOOR2, true);
		world.openCloseDoor(DOOR5, true);
	}

	/**
	 * Initializes the Hall area of the instance.<br>
	 * Sets the current status to {@code 2}.<br>
	 * Spawns mobs from the {@code CGMOBS} list into the specified locations.
	 * @param world The {@code Instance} object representing the current instance.
	 */
	protected void runHall(WorldInstance world)
	{
		world.setStatus(2);

		Map<Npc, bool> npcList1 = world.getParameters().getMap<bool>("npcList1");
		foreach (int[] spawn in Each(HALL_SPAWNS))
		{
			Npc mob = addSpawn(getRandomEntry(CGMOBS), spawn[0], spawn[1], spawn[2], spawn[3], false, 0, false, world.getId());
			npcList1.put(mob, false);
		}
	}

	/**
	 * Initializes the first area of the instance.<br>
	 * Sets the world status to {@code 2}.<br>
	 * Spawns the initial key keepers and required mobs.
	 * @param world The {@code Instance} object representing the current instance.
	 */
	protected void runFirst(WorldInstance world)
	{
		world.setStatus(2);

		int instanceId = world.getId();
		List<Npc> keyKeepers = world.getParameters().getList<Npc>("keyKeepers");
		keyKeepers.add(addSpawn(GATEKEEPER_LOHAN, 148206, 149486, -12140, 32308, false, 0, false, instanceId));
		keyKeepers.add(addSpawn(GATEKEEPER_PROVO, 148203, 151093, -12140, 31100, false, 0, false, instanceId));
		foreach (int[] spawn in Each(FIRST_SPAWNS))
		{
			addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, instanceId);
		}
	}

	/**
	 * Initializes the Emerald Square area within the instance.<br>
	 * This method sets the world status to {@code 3}.<br>
	 * It spawns all NPCs defined in {@code EMERALD_SPAWNS} and adds them to the NPC list.
	 * @param world The {@code Instance} object representing the current instance.
	 */
	protected void runEmeraldSquare(WorldInstance world)
	{
		world.setStatus(3);

		Map<Npc, bool> spawnList = new();
		foreach (int[] spawn in Each(EMERALD_SPAWNS))
		{
			Npc mob = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, world.getId());
			spawnList.put(mob, false);
		}

		getNpcList2(world).put(0, spawnList);
	}

	/**
	 * Spawns the mobs for a specific room in the Emerald Rooms.<br>
	 * This method populates the {@code npcList2} map and updates the {@code roomsStatus}.<br>
	 * It also handles special spawning logic if the {@code room} index is {@code 1}.
	 * @param world The {@code Instance} instance where mobs will be added.
	 * @param spawnList A 2D array containing the coordinates and data for the mobs to spawn.
	 * @param room The specific room number being initialized.
	 */
	protected void runEmeraldRooms(WorldInstance world, int[][] spawnList, int room)
	{
		Map<Npc, bool> spawned = new();
		foreach (int[] spawn in Each(spawnList))
		{
			Npc mob = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, world.getId());
			spawned.put(mob, false);
		}

		if (room == 1)
		{
			addSpawn(32359, 142110, 139896, -11888, 8033, false, 0, false, world.getId());
		}

		getNpcList2(world).put(room, spawned);
		world.getParameters().getObject<int[]>("roomsStatus")[room - 1] = 1;
	}

	/**
	 * Initializes the Darnel room sequence.<br>
	 * Sets the world status to {@code 9}.<br>
	 * Spawns the {@code DARNEL} NPC and opens specific doors.
	 * @param world The {@code Instance} instance where the actions occur.
	 */
	protected void runDarnel(WorldInstance world)
	{
		world.setStatus(9);

		addSpawn(DARNEL, 152759, 145949, -12588, 21592, false, 0, false, world.getId());

		// TODO: missing traps
		world.openCloseDoor(24220005, true);
		world.openCloseDoor(24220006, true);
	}

	/**
	 * Updates the instance status and spawns NPCs for the steam rooms.<br>
	 * It iterates through the provided spawn list to create new {@code Npc} entities.<br>
	 * The spawned mobs are then stored in the world's NPC tracking map.
	 * @param world The {@code Instance} instance where the action occurs.
	 * @param spawnList A 2D array containing the coordinates and data for each mob to spawn.
	 * @param status The new integer status to set for the {@code Instance}.
	 */
	protected void runSteamRooms(WorldInstance world, int[][] spawnList, int status)
	{
		world.setStatus(status);

		Map<Npc, bool> spawned = new();
		foreach (int[] spawn in Each(spawnList))
		{
			Npc mob = addSpawn(spawn[0], spawn[1], spawn[2], spawn[3], spawn[4], false, 0, false, world.getId());
			spawned.put(mob, false);
		}

		getNpcList2(world).put(0, spawned);
	}

	/**
	 * This method initializes the steam oracles in the current instance.<br>
	 * It clears existing oracles from the {@code Instance}.<br>
	 * It then populates the world with new oracles based on the provided order.
	 * @param world The {@code Instance} object representing the current instance.
	 * @param oracleOrder A 2D array containing the coordinates and data for each oracle.
	 */
	protected void runSteamOracles(WorldInstance world, int[][] oracleOrder)
	{
		Map<Npc, Npc> oracles = getOracles(world);
		oracles.clear();
		foreach (int[] oracle in Each(oracleOrder))
		{
			oracles.put(addSpawn(oracle[0], oracle[1], oracle[2], oracle[3], oracle[4], false, 0, false, world.getId()), null);
		}
	}

	/**
	 * Checks if all mobs in a specific room have been defeated.<br>
	 * It marks the current {@code mob} as dead and verifies the status of other mobs.
	 * @param room The unique identifier for the room to check.
	 * @param mob The {@code Npc} that was just killed.
	 * @param world The {@code Instance} instance containing the progress data.
	 * @return {@code true} if all mobs in the room are dead, otherwise {@code false}.
	 */
	protected bool checkKillProgress(int room, Npc mob, WorldInstance world)
	{
		Map<Npc, bool> npcList = getNpcList2(world).get(room);
		if (npcList.containsKey(mob))
		{
			npcList.put(mob, true);
		}

		foreach (bool isDead in Each(npcList.values()))
		{
			if (!isDead)
			{
				return false;
			}
		}

		return true;
	}

	/**
	 * Retrieves the room mob maps stored in the world parameters.
	 * @param world The {@code Instance} holding the parameter.
	 * @return The map of room numbers to mob kill states.
	 */
	private Map<int, Map<Npc, bool>> getNpcList2(WorldInstance world)
	{
		return world.getParameters().getObject<Map<int, Map<Npc, bool>>>("npcList2");
	}

	/**
	 * Retrieves the oracle link map stored in the world parameters.
	 * @param world The {@code Instance} holding the parameter.
	 * @return The map of oracles to their linked mobs.
	 */
	private Map<Npc, Npc> getOracles(WorldInstance world)
	{
		return world.getParameters().getObject<Map<Npc, Npc>>("oracles");
	}

	/**
	 * Retrieves the crystal golem map stored in the world parameters.
	 * @param world The {@code Instance} holding the parameter.
	 * @return The map of golem npcs to their golem data.
	 */
	private Map<Npc, CrystalGolem> getCrystalGolems(WorldInstance world)
	{
		return world.getParameters().getMap<CrystalGolem>("crystalGolems");
	}

	/**
	 * Handles the dialogue logic when a {@code Player} talks to an {@code Npc} for the first time.<br>
	 * This method checks specific NPC IDs and world conditions to return the correct HTML file or show a chat window.<br>
	 * It also handles special cases like quest progress checks and interaction failures.
	 * @param npc The {@code Npc} that is being interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} containing the HTML file name, or {@code null} if no specific dialogue is triggered.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		if (npcId == ORACLE_GUIDE_1)
		{
			WorldInstance world = npc.getWorldInstance();
			if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
			{
				if ((world.getStatus() == 0) && world.getParameters().getList<Npc>("oracle").contains(npc))
				{
					return "32281.htm"; // TODO: Missing HTML.
				}
			}

			npc.showChatWindow(player);
			return null;
		}
		else if ((npcId >= 32275) && (npcId <= 32277))
		{
			WorldInstance world = npc.getWorldInstance();
			if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
			{
				if (!world.getParameters().getObject<bool[]>("OracleTriggered")[npcId - 32275])
				{
					return "no.htm"; // TODO: Missing HTML.
				}

				npc.showChatWindow(player);
				return null;
			}
		}
		else if (npcId == 32274)
		{
			WorldInstance tmpworld = npc.getWorldInstance();
			if ((tmpworld != null) && (tmpworld.getTemplateId() == TEMPLATE_ID))
			{
				return "no.htm"; // TODO: Missing HTML.
			}
		}
		else if (npcId == 32279)
		{
			QuestState qs = player.getQuestState("Q00131_BirdInACage");
			return (qs != null) && !qs.isCompleted() ? "32279-01.htm" : "32279.htm";
		}
		else if (npcId == CRYSTALLINE_GOLEM)
		{
			player.sendPacket(ActionFailed.STATIC_PACKET);
		}

		return null;
	}

	/**
	 * Handles special logic when an {@code Npc} sees a skill used by a {@code Player}.<br>
	 * This method checks for specific skills and triggers unique events like oracle decay or boss mechanics.<br>
	 * It processes interactions based on the target list, the skill ID, and whether it is a summon.
	 * @param npc The {@code Npc} that sees the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} being used.
	 * @param targets A {@code List} of {@code WorldObject} targets affected by the skill.
	 * @param isSummon A boolean indicating if the skill is a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		bool doReturn = true;
		foreach (WorldObject obj in Each(targets))
		{
			if (obj == npc)
			{
				doReturn = false;
			}
		}

		if (doReturn)
		{
			return;
		}

		int skillId = skill.getId();
		switch (skillId)
		{
			case 1011:
			case 1015:
			case 1217:
			case 1218:
			case 1401:
			case 2360:
			case 2369:
			case 5146:
			{
				doReturn = false;
				break;
			}
			default:
			{
				doReturn = true;
			}
				break;
		}

		if (doReturn)
		{
			return;
		}

		int npcId = npc.getId();
		if ((npcId >= 32275) && (npcId <= 32277) && (skillId != 2360) && (skillId != 2369))
		{
			WorldInstance tmpworld = npc.getWorldInstance();
			if ((tmpworld != null) && (tmpworld.getTemplateId() == TEMPLATE_ID) && (getRandom(100) < 15))
			{
				foreach (Npc oracle in Each(getOracles(tmpworld).keySet()))
				{
					if (oracle != npc)
					{
						oracle.decayMe();
					}
				}

				tmpworld.getParameters().getObject<bool[]>("OracleTriggered")[npcId - 32275] = true;
			}
		}
		else if (npc.isInvul() && (npcId == BAYLOR) && (skillId == 2360) && (caster != null))
		{
			if (caster.getParty() == null)
			{
				return;
			}

			WorldInstance world = npc.getWorldInstance();
			if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
			{
				StatSet @params = world.getParameters();
				long currentTime = JSystem.currentTimeMillis();
				if (((@params.getLong("_dragonClawStart", 0) + DRAGONCLAWTIME) <= currentTime) || (@params.getInt("_dragonClawNeed", 0) <= 0))
				{
					world.setParameter("_dragonClawStart", currentTime);
					world.setParameter("_dragonClawNeed", caster.getParty().getMemberCount() - 1);
				}
				else
				{
					world.setParameter("_dragonClawNeed", @params.getInt("_dragonClawNeed", 0) - 1);
				}

				if (@params.getInt("_dragonClawNeed", 0) == 0)
				{
					npc.stopSkillEffects(SkillFinishType.SILENT, 5225);
					npc.broadcastPacket(new MagicSkillUse(npc, npc, 5480, 1, 4000, 0));
					if (@params.getInt("_raidStatus", 0) == 3)
					{
						world.setParameter("_raidStatus", @params.getInt("_raidStatus", 0) + 1);
					}
				}
			}
		}
		else if (npc.isInvul() && (npcId == TEARS) && (skillId == 2369) && (caster != null))
		{
			WorldInstance world = npc.getWorldInstance();
			if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
			{
				Party party = caster.getParty();
				if ((party == null) && !caster.isGM())
				{
					return;
				}

				StatSet @params = world.getParameters();
				if (((@params.getLong("dragonScaleStart", 0) + DRAGONSCALETIME) <= JSystem.currentTimeMillis()) || (@params.getInt("dragonScaleNeed", 0) <= 0))
				{
					world.setParameter("dragonScaleStart", JSystem.currentTimeMillis());
					world.setParameter("dragonScaleNeed", ((party == null) && caster.isGM()) ? 0 : party != null ? (party.getMemberCount() - 1) : 100);
				}
				else
				{
					world.setParameter("dragonScaleNeed", @params.getInt("dragonScaleNeed", 0) - 1);
				}

				if ((@params.getInt("dragonScaleNeed", 0) == 0) && (getRandom(100) < 80))
				{
					npc.setInvul(false);
				}
			}
		}
	}

	/**
	 * Handles the logic when a player attacks an {@code Npc}.<br>
	 * It checks for specific world conditions and triggers special effects like spawning copies or making the NPC invincible.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt.
	 * @param isSummon Whether the attack comes from a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
		{
			if (world.getStatus() != 4)
			{
				// Lucky cheater, the code only kicks his/her ass out of the dungeon
				teleportPlayer(attacker, new Location(149361, 172327, -945), 0);
			}
			else if (world.getParameters().getObject<Npc>("tears") != npc)
			{
				return;
			}
			else if (!world.getParameters().getList<Npc>("copys").isEmpty())
			{
				bool notAOE = true;
				if ((skill != null) && (skill.Scope != "SINGLE"))
				{
					notAOE = false;
				}

				if (notAOE)
				{
					List<Npc> copys = world.getParameters().getList<Npc>("copys");
					foreach (Npc copy in Each(copys))
					{
						copy.onDecay();
					}

					copys.clear();
				}
				return;
			}

			int maxHp = npc.getMaxHp();
			double nowHp = npc.getStatus().getCurrentHp();
			int rand = getRandom(1000);
			if ((nowHp < (maxHp * 0.4)) && (rand < 5))
			{
				Party party = attacker.getParty();
				if (party != null)
				{
					foreach (Player partyMember in Each(party.getMembers()))
					{
						stopAttack(partyMember);
					}
				}
				else
				{
					stopAttack(attacker);
				}

				WorldObject aiTarget = npc.getAI().getTarget();
				Creature target = aiTarget == null ? null : aiTarget.asCreature();
				List<Npc> copys = world.getParameters().getList<Npc>("copys");
				for (int i = 0; i < 10; i++)
				{
					Npc copy = addSpawn(TEARS_COPY, npc.getX(), npc.getY(), npc.getZ(), 0, false, 0, false, attacker.getInstanceId());
					copy.setRunning();
					copy.asAttackable().addDamageHate(target, 0, 99999);
					copy.getAI().setIntentionAttack(target);
					copy.setCurrentHp(nowHp);
					copys.add(copy);
				}
			}
			else if ((nowHp < (maxHp * 0.15)) && !world.getParameters().getBoolean("isUsedInvulSkill", false) && ((rand > 994) || (nowHp < (maxHp * 0.1))))
			{
				world.setParameter("isUsedInvulSkill", true);
				npc.setInvul(true);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} finishes casting a specific skill.<br>
	 * It checks if the {@code Npc} is {@code BAYLOR} and the {@code Skill} ID is {@code 5225}.<br>
	 * If both conditions are met, it increments the raid status in the {@code Instance}.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who triggered the action.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if ((npc.getId() == BAYLOR) && (skill.getId() == 5225))
		{
			WorldInstance tmpworld = npc.getWorldInstance();
			if ((tmpworld != null) && (tmpworld.getTemplateId() == TEMPLATE_ID))
			{
				tmpworld.setParameter("_raidStatus", tmpworld.getParameters().getInt("_raidStatus", 0) + 1);
			}
		}
	}

	/**
	 * Distributes rewards to players who completed the instance.<br>
	 * It checks for specific quest items and grants boss crystals.<br>
	 * Players also receive a random seed based on drop rates.
	 * @param player The {@code Player} receiving the rewards.
	 * @param instanceId The unique identifier for the current instance.
	 * @param bossCry The item ID of the crystal to be awarded.
	 * @param isBaylor A boolean flag indicating if the Baylor condition applies.
	 */
	private void giveRewards(Player player, int instanceId, int bossCry, bool isBaylor)
	{
		int num = JMath.max((int) RatesConfig.RATE_DEATH_DROP_CHANCE_MULTIPLIER, 1);
		Party party = player.getParty();
		if (party != null)
		{
			foreach (Player partyMember in Each(party.getMembers()))
			{
				if (partyMember.getInstanceId() == instanceId)
				{
					if (!isBaylor && hasQuestItems(partyMember, CONTAMINATED_CRYSTAL))
					{
						takeItems(partyMember, CONTAMINATED_CRYSTAL, 1);
						giveItems(partyMember, bossCry, 1);
					}

					if (getRandom(10) < 5)
					{
						giveItems(partyMember, WHITE_SEED_OF_EVIL_SHARD, num);
					}
					else
					{
						giveItems(partyMember, BLACK_SEED_OF_EVIL_SHARD, num);
					}
				}
			}
		}
		else if (player.getInstanceId() == instanceId)
		{
			if (!isBaylor && hasQuestItems(player, CONTAMINATED_CRYSTAL))
			{
				takeItems(player, CONTAMINATED_CRYSTAL, 1);
				giveItems(player, bossCry, 1);
			}

			if (getRandom(10) < 5)
			{
				giveItems(player, WHITE_SEED_OF_EVIL_SHARD, num);
			}
			else
			{
				giveItems(player, BLACK_SEED_OF_EVIL_SHARD, num);
			}
		}
	}

	/**
	 * Handles the logic triggered when an {@code Npc} is killed.<br>
	 * This method updates the instance status and spawns new entities based on the current progress.<br>
	 * It also manages rewards, quest timers, and specific boss mechanics.
	 * @param npc The {@code Npc} that was killed.
	 * @param player The {@code Player} who performed the kill.
	 * @param isSummon Whether the {@code Npc} was a summon.
	 */
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
		{
			if ((world.getStatus() == 2) && world.getParameters().getMap<bool>("npcList1").containsKey(npc))
			{
				Map<Npc, bool> npcList1 = world.getParameters().getMap<bool>("npcList1");
				npcList1.put(npc, true);
				foreach (bool isDead in Each(npcList1.values()))
				{
					if (!isDead)
					{
						return;
					}
				}

				world.setStatus(3);
				world.setParameter("tears", addSpawn(TEARS, 144298, 154420, -11854, 32767, false, 0, false, world.getId())); // Tears
				CrystalGolem crygolem1 = new CrystalGolem();
				CrystalGolem crygolem2 = new CrystalGolem();
				Map<Npc, CrystalGolem> crystalGolems = getCrystalGolems(world);
				crystalGolems.put(addSpawn(CRYSTALLINE_GOLEM, 140547, 151670, -11813, 32767, false, 0, false, world.getId()), crygolem1);
				crystalGolems.put(addSpawn(CRYSTALLINE_GOLEM, 141941, 151684, -11813, 63371, false, 0, false, world.getId()), crygolem2);
				foreach (Npc crygolem in Each(crystalGolems.keySet()))
				{
					startScriptTimer("autoFood", 2000, crygolem);
				}
			}
			else if ((world.getStatus() == 4) && (npc.getId() == TEARS))
			{
				world.setDuration(5);
				addSpawn(32280, 144312, 154420, -11855, 0, false, 0, false, world.getId());
				giveRewards(player, npc.getInstanceId(), CLEAR_CRYSTAL, false);
			}
			else if ((world.getStatus() == 2) && world.getParameters().getList<Npc>("keyKeepers").contains(npc))
			{
				if (npc.getId() == GATEKEEPER_LOHAN)
				{
					npc.dropItem(player, 9698, 1);
					runEmeraldSquare(world);
				}
				else if (npc.getId() == GATEKEEPER_PROVO)
				{
					npc.dropItem(player, 9699, 1);
					runSteamRooms(world, STEAM1_SPAWNS, 22);
					Party party = player.getParty();
					if (party != null)
					{
						foreach (Player partyMember in Each(party.getMembers()))
						{
							if (partyMember.getInstanceId() == world.getId())
							{
								SkillData.getInstance().getSkill(5239, 1).applyEffects(partyMember, partyMember);
								startScriptTimer("Timer2", 300000, npc, partyMember);
							}
						}
					}
					else
					{
						SkillData.getInstance().getSkill(5239, 1).applyEffects(player, player);
						startScriptTimer("Timer2", 300000, npc, player);
					}

					startScriptTimer("Timer21", 300000, npc);
				}

				foreach (Npc gk in Each(world.getParameters().getList<Npc>("keyKeepers")))
				{
					if (gk != npc)
					{
						gk.decayMe();
					}
				}
			}
			else if (world.getStatus() == 3)
			{
				if (checkKillProgress(0, npc, world))
				{
					world.setStatus(4);
					addSpawn(TOURMALINE, 148202, 144791, -12235, 0, false, 0, false, world.getId());
				}
				else
				{
					return;
				}
			}
			else if (world.getStatus() == 4)
			{
				if (npc.getId() == TOURMALINE)
				{
					world.setStatus(5);
					addSpawn(TEROD, 147777, 146780, -12281, 0, false, 0, false, world.getId());
				}
			}
			else if (world.getStatus() == 5)
			{
				if (npc.getId() == TEROD)
				{
					world.setStatus(6);
					addSpawn(TOURMALINE, 143694, 142659, -11882, 0, false, 0, false, world.getId());
				}
			}
			else if (world.getStatus() == 6)
			{
				if (npc.getId() == TOURMALINE)
				{
					world.setStatus(7);
					addSpawn(DOLPH, 142054, 143288, -11825, 0, false, 0, false, world.getId());
				}
			}
			else if (world.getStatus() == 7)
			{
				if (npc.getId() == DOLPH)
				{
					world.setStatus(8);

					// first door opener trap
					Npc trap = addTrap(DOOR_OPENING_TRAP[0], DOOR_OPENING_TRAP[1], DOOR_OPENING_TRAP[2], DOOR_OPENING_TRAP[3], DOOR_OPENING_TRAP[4], world.getId());
					trap.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.YOU_HAVE_FINALLY_COME_HERE_BUT_YOU_WILL_NOT_BE_ABLE_TO_FIND_THE_SECRET_ROOM);
				}
			}
			else if (world.getStatus() == 8)
			{
				int[] roomsStatus = world.getParameters().getObject<int[]>("roomsStatus");
				for (int i = 0; i < 4; i++)
				{
					if ((roomsStatus[i] == 1) && checkKillProgress(i + 1, npc, world))
					{
						roomsStatus[i] = 2;
					}

					if (roomsStatus[i] == 2)
					{
						int cleanedRooms = world.getParameters().getInt("cleanedRooms", 0) + 1;
						world.setParameter("cleanedRooms", cleanedRooms);
						if (cleanedRooms == 21)
						{
							runDarnel(world);
						}
					}
				}
			}
			else if ((world.getStatus() >= 22) && (world.getStatus() <= 25))
			{
				if (npc.getId() == 22416)
				{
					Map<Npc, Npc> oracles = getOracles(world);
					foreach (Npc oracle in Each(oracles.keySet()))
					{
						if (oracles.get(oracle) == npc)
						{
							oracles.put(oracle, null);
						}
					}
				}

				if (checkKillProgress(0, npc, world))
				{
					getNpcList2(world).clear();
					int[][] oracleOrder;
					switch (world.getStatus())
					{
						case 22:
						{
							world.openCloseDoor(DOOR6, false);
							oracleOrder = ordreOracle1;
							break;
						}
						case 23:
						{
							oracleOrder = ordreOracle2;
							break;
						}
						case 24:
						{
							oracleOrder = ordreOracle3;
							break;
						}
						case 25:
						{
							world.setStatus(26);
							Party party = player.getParty();
							if (party != null)
							{
								foreach (Player partyMember in Each(party.getMembers()))
								{
									partyMember.stopSkillEffects(SkillFinishType.REMOVED, 5239);
								}
							}

							cancelScriptTimers("Timer5");
							cancelScriptTimers("Timer51");
							world.openCloseDoor(DOOR3, true);
							world.openCloseDoor(DOOR4, true);
							Npc kechi = addSpawn(KECHI, 154069, 149525, -12158, 51165, false, 0, false, world.getId());
							startScriptTimer("checkKechiAttack", 1000, kechi);
							return;
						}
						default:
						{
							LOGGER.warning("CrystalCavern-SteamCorridor: status " + world.getStatus() + " error. OracleOrder not found in " + world.getId());
							return;
						}
					}

					runSteamOracles(world, oracleOrder);
				}
			}
			else if (((world.getStatus() == 9) && (npc.getId() == DARNEL)) || ((world.getStatus() == 26) && (npc.getId() == KECHI)))
			{
				world.setDuration(5);
				int bossCry;
				if (npc.getId() == KECHI)
				{
					bossCry = RED_CRYSTAL;
					cancelScriptTimers("spawnGuards");
					addSpawn(32280, 154077, 149527, -12159, 0, false, 0, false, world.getId());
				}
				else if (npc.getId() == DARNEL)
				{
					bossCry = BLUE_CRYSTAL;
					addSpawn(32280, 152761, 145950, -12588, 0, false, 0, false, world.getId());
				}
				else
				{
					// something is wrong
					return;
				}

				giveRewards(player, npc.getInstanceId(), bossCry, false);
			}

			if (npc.getId() == ALARM)
			{
				world.setParameter("_alarm", null);
				Npc baylor = world.getParameters().getObject<Npc>("_baylor");
				if (baylor != null)
				{
					baylor.removeSkill(5244);
					baylor.removeSkill(5245);

					if ((baylor.getMaxHp() * 0.3) < baylor.getStatus().getCurrentHp())
					{
						startScriptTimer("baylor_alarm", 40000, baylor);
					}
				}
			}
			else if (npc.getId() == BAYLOR)
			{
				world.setStatus(31);
				world.setParameter("_baylor", null);
				npc.broadcastPacket(new PlaySound(1, "BS01_D", 1, npc.getObjectId(), npc.getX(), npc.getY(), npc.getZ()));
				world.setDuration(5);
				startScriptTimer("spawn_oracle", 1000, npc);
				giveRewards(player, npc.getInstanceId(), -1, true);
			}
		}
	}

	/**
	 * Handles interactions when a {@code Player} talks to an {@code Npc}.<br>
	 * This method manages instance entry, teleportation logic, and quest progression.<br>
	 * It checks specific conditions for different NPC IDs like guides or triggers.
	 * @param npc The {@code Npc} that the player is interacting with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} message to be displayed, or {@code null} if no message is sent.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			qs = newQuestState(player);
		}

		if (npcId == ORACLE_GUIDE_1)
		{
			WorldInstance current = InstanceManager.getInstance().getPlayerInstance(player, false);
			if (current != null)
			{
				if (current.getTemplateId() == TEMPLATE_ID)
				{
					onEnter(player, current, false);
					return null;
				}

				player.sendPacket(SystemMessageId.YOU_HAVE_ENTERED_ANOTHER_INSTANCE_ZONE_THEREFORE_YOU_CANNOT_ENTER_CORRESPONDING_DUNGEON);
				return null;
			}

			if (checkConditions(player))
			{
				enterInstance(player, npc, TEMPLATE_ID);
			}

			return null;
		}

		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
		{
			if (npcId == CRYSTALLINE_GOLEM)
			{
				return null;
			}
			else if ((npc.getId() >= 32275) && (npc.getId() <= 32277) && world.getParameters().getObject<bool[]>("OracleTriggered")[npc.getId() - 32275])
			{
				bool doTeleport = false;
				Location loc = null;
				Party party = player.getParty();
				doTeleport = true;
				switch (npc.getId())
				{
					case 32275:
					{
						if (world.getStatus() == 22)
						{
							runSteamRooms(world, STEAM2_SPAWNS, 23);
						}

						loc = new Location(147529, 152587, -12169);
						cancelScriptTimers("Timer2");
						cancelScriptTimers("Timer21");
						if (party != null)
						{
							foreach (Player partyMember in Each(party.getMembers()))
							{
								if (partyMember.getInstanceId() == world.getId())
								{
									partyMember.stopSkillEffects(SkillFinishType.REMOVED, 5239);
									SkillData.getInstance().getSkill(5239, 2).applyEffects(partyMember, partyMember);
									startScriptTimer("Timer3", 600000, npc, partyMember);
								}
							}
						}
						else
						{
							player.stopSkillEffects(SkillFinishType.REMOVED, 5239);
							SkillData.getInstance().getSkill(5239, 2).applyEffects(player, player);
							startScriptTimer("Timer3", 600000, npc, player);
						}

						startScriptTimer("Timer31", 600000, npc);
						break;
					}
					case 32276:
					{
						if (world.getStatus() == 23)
						{
							runSteamRooms(world, STEAM3_SPAWNS, 24);
						}

						loc = new Location(150194, 152610, -12169);
						cancelScriptTimers("Timer3");
						cancelScriptTimers("Timer31");
						if (party != null)
						{
							foreach (Player partyMember in Each(party.getMembers()))
							{
								if (partyMember.getInstanceId() == world.getId())
								{
									partyMember.stopSkillEffects(SkillFinishType.REMOVED, 5239);
									SkillData.getInstance().getSkill(5239, 4).applyEffects(partyMember, partyMember);
									startScriptTimer("Timer4", 1200000, npc, partyMember);
								}
							}
						}
						else
						{
							player.stopSkillEffects(SkillFinishType.REMOVED, 5239);
							SkillData.getInstance().getSkill(5239, 4).applyEffects(player, player);
							startScriptTimer("Timer4", 1200000, npc, player);
						}

						startScriptTimer("Timer41", 1200000, npc);
						break;
					}
					case 32277:
					{
						if (world.getStatus() == 24)
						{
							runSteamRooms(world, STEAM4_SPAWNS, 25);
						}

						loc = new Location(149743, 149986, -12141);
						cancelScriptTimers("Timer4");
						cancelScriptTimers("Timer41");
						if (party != null)
						{
							foreach (Player partyMember in Each(party.getMembers()))
							{
								if (partyMember.getInstanceId() == world.getId())
								{
									partyMember.stopSkillEffects(SkillFinishType.REMOVED, 5239);
									SkillData.getInstance().getSkill(5239, 3).applyEffects(partyMember, partyMember);
									startScriptTimer("Timer5", 900000, npc, partyMember);
								}
							}
						}
						else
						{
							player.stopSkillEffects(SkillFinishType.REMOVED, 5239);
							SkillData.getInstance().getSkill(5239, 3).applyEffects(player, player);
							startScriptTimer("Timer5", 900000, npc, player);
						}

						startScriptTimer("Timer51", 900000, npc);
						break;
					}
					default:
					{
						// something is wrong
						doTeleport = false;
					}
						break;
				}

				if (doTeleport && (loc != null))
				{
					if (!checkOracleConditions(player))
					{
						return null;
					}
					else if (party != null)
					{
						foreach (Player partyMember in Each(party.getMembers()))
						{
							partyMember.destroyItemByItemId(ItemProcessType.QUEST, RED_CORAL, 1, player, true);
							teleportPlayer(partyMember, loc, npc.getInstanceId());
						}
					}
					else
					{
						teleportPlayer(player, loc, npc.getInstanceId());
					}
				}
			}
			else if (npc.getId() == ORACLE_GUIDE_3)
			{
				if ((world.getStatus() < 30) && checkBaylorConditions(player))
				{
					List<Player> gathered = world.getParameters().getList<Player>("_raiders");
					gathered.clear();
					Party party = player.getParty();
					if (party == null)
					{
						gathered.add(player);
					}
					else
					{
						foreach (Player partyMember in Each(party.getMembers()))
						{
							// int rnd = getRandom(100);
							// partyMember.destroyItemByItemId(ItemProcessType.QUEST, (rnd < 33 ? BLUE_CRYSTAL:(rnd < 67 ? RED_CRYSTAL:CLEAR_CRYSTAL)), 1, partyMember, true); Crystals are no longer beign cunsumed while entering to Baylor Lair.
							gathered.add(partyMember);
						}
					}
				}
				else
				{
					return null;
				}

				world.setStatus(30);
				world.setDuration((int) ((world.getEndTime() - JSystem.currentTimeMillis()) / 60000));

				int radius = 150;
				int i = 0;
				List<Player> raiders = world.getParameters().getList<Player>("_raiders");
				int members = raiders.size();
				foreach (Player p in Each(raiders))
				{
					int x = (int) (radius * JMath.cos((i * 2 * JMath.PI) / members));
					int y = (int) (radius * JMath.sin((i++ * 2 * JMath.PI) / members));
					p.teleToLocation(new Location(153571 + x, 142075 + y, -12737));
					p.setInstanceById(world.getId());
					Npc pet = p.getSummon();
					if (pet != null)
					{
						pet.teleToLocation(new Location(153571 + x, 142075 + y, -12737), true);
						pet.setInstanceById(world.getId());
						pet.broadcastPacket(new ValidateLocation(pet));
					}

					p.setParalyzed(true);
					p.broadcastPacket(new ValidateLocation(p));
				}

				startScriptTimer("Baylor", 30000, npc);
			}
			else if ((npc.getId() == ORACLE_GUIDE_4) && (world.getStatus() == 31))
			{
				teleportPlayer(player, new Location(153522, 144212, -9747), npc.getInstanceId());
			}
		}

		return null;
	}

	/**
	 * Handles the logic that occurs when a {@code Trap} is triggered by a {@code Creature}.<br>
	 * This method checks the specific {@code TrapAction} and updates the world state accordingly.
	 * @param trap The {@code Trap} object that was activated.
	 * @param trigger The {@code Creature} that caused the trap to fire.
	 * @param action The type of {@code TrapAction} performed.
	 */
	public override void onTrapAction(TrapNpc trap, Creature trigger, TrapAction action)
	{
		WorldInstance world = trap.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
		{
			switch (action)
			{
				case TrapAction.TRAP_DISARMED:
				{
					if (trap.getId() == DOOR_OPENING_TRAP[0])
					{
						world.openCloseDoor(24220001, true);
						runEmeraldRooms(world, ROOM1_SPAWNS, 1);
					}
					break;
				}
			}
		}
	}

	/**
	 * Handles logic when a {@code Creature} enters a specific {@code ZoneType}.<br>
	 * This method checks if the creature is a player and triggers room progression.<br>
	 * It can open doors and spawn mobs based on the zone ID.
	 * @param creature The {@code Creature} entering the zone.
	 * @param zone The {@code ZoneType} of the area entered.
	 */
	public override void onEnterZone(Creature creature, ZoneType zone)
	{
		if (creature.isPlayer())
		{
			WorldInstance world = creature.getWorldInstance();
			if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
			{
				if (world.getStatus() == 8)
				{
					int room;
					int[][] spawns;
					int zoneId = zone.getId();
					switch (zoneId)
					{
						case 20105:
						{
							spawns = ROOM2_SPAWNS;
							room = 2;
							break;
						}
						case 20106:
						{
							spawns = ROOM3_SPAWNS;
							room = 3;
							break;
						}
						case 20107:
						{
							spawns = ROOM4_SPAWNS;
							room = 4;
							break;
						}
						default:
						{
							return;
						}
					}

					foreach (Door door in Each(world.getDoors()))
					{
						if (door.getId() == (room + 24220000))
						{
							if (door.isOpen())
							{
								return;
							}

							if (!hasQuestItems(creature.asPlayer(), SECRET_KEY))
							{
								return;
							}

							if (world.getParameters().getObject<int[]>("roomsStatus")[zoneId - 20104] == 0)
							{
								runEmeraldRooms(world, spawns, room);
							}

							door.openMe();
							takeItems(creature.asPlayer(), SECRET_KEY, 1);
							world.getParameters().getObject<Map<Door, Player>>("openedDoors").put(door, creature.asPlayer());
							break;
						}
					}
				}
			}
		}
	}

	/**
	 * This method is called when a {@code Creature} leaves a specific {@code ZoneType}.<br>
	 * It checks if the creature is a {@code Player} and handles door logic for specific zones.<br>
	 * If the conditions are met, it closes the door associated with that zone.
	 * @param creature The {@code Creature} that is exiting the zone.
	 * @param zone The {@code ZoneType} being exited by the creature.
	 */
	public override void onExitZone(Creature creature, ZoneType zone)
	{
		if (creature.isPlayer())
		{
			WorldInstance world = creature.getWorldInstance();
			if ((world != null) && (world.getTemplateId() == TEMPLATE_ID))
			{
				if (world.getStatus() == 8)
				{
					int doorId;
					switch (zone.getId())
					{
						case 20105:
						{
							doorId = 24220002;
							break;
						}
						case 20106:
						{
							doorId = 24220003;
							break;
						}
						case 20107:
						{
							doorId = 24220004;
							break;
						}
						default:
						{
							return;
						}
					}

					foreach (Door door in Each(world.getDoors()))
					{
						if (door.getId() == doorId)
						{
							Map<Door, Player> openedDoors = world.getParameters().getObject<Map<Door, Player>>("openedDoors");
							if (door.isOpen() && (openedDoors.get(door) == creature))
							{
								door.closeMe();
								openedDoors.remove(door);
							}
							break;
						}
					}
				}
			}
		}
	}

	/**
	 * This is the main entry point for the {@code CrystalCaverns} class.<br>
	 * It initializes a new instance of the {@code CrystalCaverns} object.
	 * @param args Command line arguments passed to the application.
	 */

}
