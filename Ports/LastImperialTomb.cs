#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the boss in the Last Imperial Tomb.<br>
 * This class is a reworked version of the original L2J implementation.<br>
 * It manages combat behaviors and special mechanics for this specific instance.
 * @author Mobius, Trevor The Third
 */
internal class LastImperialTomb : InstanceScript
{
	// NPCs
	private const int GUIDE = 32011;
	private const int CUBE = 29061;
	private const int HALL_ALARM = 18328;
	private const int HALL_KEEPER_CAPTAIN = 18329;
	private const int HALL_KEEPER_WIZARD = 18330;
	private const int HALL_KEEPER_GUARD = 18331;
	private const int HALL_KEEPER_PATROL = 18332;
	private const int HALL_KEEPER_SUICIDAL_SOLDIER = 18333;
	private const int DARK_CHOIR_CAPTAIN = 18334;
	private const int DARK_CHOIR_PRIMA_DONNA = 18335;
	private const int DARK_CHOIR_LANCER = 18336;
	private const int DARK_CHOIR_ARCHER = 18337;
	private const int DARK_CHOIR_WITCH_DOCTOR = 18338;
	private const int DARK_CHOIR_PLAYER = 18339;
	private const int DUMMY = 29052;
	private const int DUMMY2 = 29053;
	private const int FRINTEZZA = 29045;
	private const int SCARLET1 = 29046;
	private const int SCARLET2 = 29047;
	private static readonly int[] MONSTERS_FIRST_ROOM = new int[] {
		HALL_KEEPER_CAPTAIN,
		HALL_KEEPER_WIZARD,
		HALL_KEEPER_GUARD,
		HALL_KEEPER_PATROL,
		HALL_KEEPER_SUICIDAL_SOLDIER
	};
	private static readonly int[] MONSTERS_SECOND_ROOM = new int[] {
		DARK_CHOIR_CAPTAIN,
		DARK_CHOIR_PRIMA_DONNA,
		DARK_CHOIR_LANCER,
		DARK_CHOIR_ARCHER,
		DARK_CHOIR_WITCH_DOCTOR
	};
	private const int PORTRAIT_1 = 29048;
	private const int PORTRAIT_2 = 29049;
	private static readonly int[] PORTRAITS = new int[] {
		PORTRAIT_1,
		PORTRAIT_2
	};
	private const int DEMON_1 = 29050;
	private const int DEMON_2 = 29051;
	private static readonly int[] DEMONS = new int[] {
		DEMON_1,
		DEMON_2
	};

	// Items
	private const int DEWDROP_OF_DESTRUCTION_ITEM_ID = 8556;
	private const int FIRST_SCARLET_WEAPON = 8204;
	private const int SECOND_SCARLET_WEAPON = 7903;
	private const int FRINTEZZAS_SCROLL = 8073;

	// Doors
	private static readonly int[] FIRST_ROOM_DOORS = new int[] {
		17130051,
		17130052,
		17130053,
		17130054,
		17130055,
		17130056,
		17130057,
		17130058
	};
	private static readonly int[] SECOND_ROOM_DOORS = new int[] {
		17130061,
		17130062,
		17130063,
		17130064,
		17130065,
		17130066,
		17130067,
		17130068,
		17130069,
		17130070
	};
	private static readonly int[] FIRST_ROUTE_DOORS = new int[] {
		17130042,
		17130043
	};
	private static readonly int[] SECOND_ROUTE_DOORS = new int[] {
		17130045,
		17130046
	};

	// Skills
	private const int DEWDROP_OF_DESTRUCTION_SKILL_ID = 2276;
	private const int SOUL_BREAKING_ARROW_SKILL_ID = 2234;
	private static readonly SkillHolder INTRO_SKILL = new SkillHolder(5004, 1);
	private static readonly SkillHolder FIRST_MORPH_SKILL = new SkillHolder(5017, 1);
	private static readonly Map<int, NpcStringId> SKILL_MSG = new();
	static LastImperialTomb()
	{
		SKILL_MSG.put(1, NpcStringId.REQUIEM_OF_HATRED);
		SKILL_MSG.put(2, NpcStringId.RONDO_OF_SOLITUDE);
		SKILL_MSG.put(3, NpcStringId.FRENETIC_TOCCATA);
		SKILL_MSG.put(4, NpcStringId.FUGUE_OF_JUBILATION);
		SKILL_MSG.put(5, NpcStringId.HYPNOTIC_MAZURKA);
	}

	// Locations
	private static readonly Location ENTER_TELEPORT = new Location(-88015, -141153, -9168);
	private static readonly Location ENTER_TELEPORT_FRINTEZZA_ROOM = new Location(-87773, -151624, -9168);
	private static readonly Location FIRST_ROOM_CENTER = new Location(-87904, -141296, -9168, 0);
	private static readonly Location SECOND_ROOM_CENTER = new Location(-87919, -147013, -9214, 0);

	// Spawns
	internal static readonly int[][] PORTRAIT_SPAWNS = new int[][] {
		// @formatter:off
		new int[] {29048, -89381, -153981, -9168, 3368, -89378, -153968, -9168, 3368},
		new int[] {29048, -86234, -152467, -9168, 37656, -86261, -152492, -9168, 37656},
		new int[] {29049, -89342, -152479, -9168, -5152, -89311, -152491, -9168, -5152},
		new int[] {29049, -86189, -153968, -9168, 29456, -86217, -153956, -9168, 29456},
		// @formatter:on
	};

	// Misc
	private const int TEMPLATE_ID = 136;
	private const int MIN_PLAYERS = 9;
	private const int MAX_PLAYERS = 27;
	private const int FRINTEZZA_WAIT_TIME = 10; // minutes
	private const int RANDOM_SONG_INTERVAL = 90; // seconds
	private const int SONG_BREAK_TIME = 35; // seconds without a song after Soul Breaking Arrow
	private const int SONG_PAUSE_TIME = 35; // seconds without a song after one ends
	private const int TIME_BETWEEN_DEMON_SPAWNS = 20; // seconds
	private const int MAX_DEMONS = 24;
	private int KILL_COUNT = 0;

	/**
	 * Initializes the {@code LastImperialTomb} instance.<br>
	 * Sets up all required NPCs, talk IDs, and attack IDs.<br>
	 * Configures kill effects and spawn behaviors for the dungeon.
	 */
	public LastImperialTomb() : base(TEMPLATE_ID)
	{

		addStartNpc(GUIDE);
		addTalkId(GUIDE, CUBE);
		addAttackId(SCARLET1);
		addSkillSeeId(PORTRAITS);
		addSkillSeeId(FRINTEZZA);
		addKillId(HALL_ALARM);
		addKillId(DARK_CHOIR_PLAYER);
		addKillId(MONSTERS_FIRST_ROOM);
		addKillId(MONSTERS_SECOND_ROOM);
		addKillId(SCARLET2);
		addKillId(PORTRAITS);
		addKillId(DEMONS);
		addSpawnId(HALL_ALARM, DUMMY, DUMMY2);
		addSpellFinishedId(HALL_KEEPER_SUICIDAL_SOLDIER);
	}

	/**
	 * Handles specific scripted events for the Frintezza instance.<br>
	 * It manages quest timers, door states, NPC spawning, and camera movements.
	 * @param event The unique identifier for the script event to execute.
	 * @param npc The {@code Npc} entity associated with the current action.
	 * @param player The {@code Player} who triggered or is viewing the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "FRINTEZZA_INTRO_START":
			{
				WorldInstance world = player.getWorldInstance();
				startScriptTimer("FRINTEZZA_INTRO_1", 17000, player, false);
				startScriptTimer("FRINTEZZA_INTRO_2", 20000, player, false);
				broadcastPacket(world, new Earthquake(-87784, -155083, -9087, 45, 27));
				break;
			}
			case "FRINTEZZA_INTRO_1":
			{
				WorldInstance world = player.getWorldInstance();
				foreach (int doorId in Each(FIRST_ROOM_DOORS))
				{
					world.openCloseDoor(doorId, false);
				}

				foreach (int doorId in Each(FIRST_ROUTE_DOORS))
				{
					world.openCloseDoor(doorId, false);
				}

				foreach (int doorId in Each(SECOND_ROOM_DOORS))
				{
					world.openCloseDoor(doorId, false);
				}

				foreach (int doorId in Each(SECOND_ROUTE_DOORS))
				{
					world.openCloseDoor(doorId, false);
				}

				addSpawn(CUBE, -87904, -141296, -9168, 0, false, 0, false, world.getId());
				break;
			}
			case "FRINTEZZA_INTRO_2":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezzaDummy = addSpawn(DUMMY, -87784, -155083, -9087, 16048, false, 0, false, world.getId());
				world.setParameter("frintezzaDummy", frintezzaDummy);

				Npc overheadDummy = addSpawn(DUMMY, -87784, -153298, -9175, 16384, false, 0, false, world.getId());
				overheadDummy.setCollisionHeight(600);
				world.setParameter("overheadDummy", overheadDummy);

				Npc portraitDummy1 = addSpawn(DUMMY, -89566, -153168, -9165, 16048, false, 0, false, world.getId());
				world.setParameter("portraitDummy1", portraitDummy1);

				Npc portraitDummy3 = addSpawn(DUMMY, -86004, -153168, -9165, 16048, false, 0, false, world.getId());
				world.setParameter("portraitDummy3", portraitDummy3);

				Npc scarletDummy = addSpawn(DUMMY2, -87784, -153298, -9175, 16384, false, 0, false, world.getId());
				world.setParameter("scarletDummy", scarletDummy);
				disablePlayers(world);

				// broadcastPacket(world, new SpecialCamera(overheadDummy, 0, 75, -89, 0, 100, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(overheadDummy, 0, 75, 89, 0, 100, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(overheadDummy, 300, 90, 10, 6500, 7000, 0, 0, 1, 0, 0));

				Npc frintezza = addSpawn(FRINTEZZA, -87780, -155086, -9080, 16384, false, 0, false, world.getId());
				frintezza.setImmobilized(true);
				frintezza.setInvul(true);
				frintezza.disableAllSkills();
				world.setParameter("frintezza", frintezza);

				List<Npc> demons = new();
				foreach (int[] element in Each(PORTRAIT_SPAWNS))
				{
					Npc demon = addSpawn(element[0] + 2, element[5], element[6], element[7], element[8], false, 0, false, world.getId()).asMonster();
					demon.setImmobilized(true);
					demon.disableAllSkills();
					demons.add(demon);
				}

				world.setParameter("demons", demons);
				startScriptTimer("FRINTEZZA_INTRO_3", 6500, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_3":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezzaDummy = world.getParameters().getObject<Npc>("frintezzaDummy");
				broadcastPacket(world, new SpecialCamera(frintezzaDummy, 1800, 90, 8, 6500, 7000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_4", 900, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_4":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezzaDummy = world.getParameters().getObject<Npc>("frintezzaDummy");
				broadcastPacket(world, new SpecialCamera(frintezzaDummy, 140, 90, 10, 2500, 4500, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_5", 4000, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_5":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 40, 75, 10, 0, 1000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(frintezza, 40, 75, 10, 0, 12000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_6", 1350, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_6":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SocialAction(frintezza.getObjectId(), 2));
				Npc frintezzaDummy = world.getParameters().getObject<Npc>("frintezzaDummy");
				frintezzaDummy.deleteMe();
				startScriptTimer("FRINTEZZA_INTRO_7", 8000, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_7":
			{
				WorldInstance world = player.getWorldInstance();
				List<Npc> demons = world.getParameters().getList<Npc>("demons", Kind.Monster);
				broadcastPacket(world, new SocialAction(demons.get(1).getObjectId(), 1));
				broadcastPacket(world, new SocialAction(demons.get(2).getObjectId(), 1));
				startScriptTimer("FRINTEZZA_INTRO_8", 400, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_8":
			{
				WorldInstance world = player.getWorldInstance();
				List<Npc> demons = world.getParameters().getList<Npc>("demons", Kind.Monster);
				Npc portraitDummy1 = world.getParameters().getObject<Npc>("portraitDummy1");
				Npc portraitDummy3 = world.getParameters().getObject<Npc>("portraitDummy3");
				broadcastPacket(world, new SocialAction(demons.get(0).getObjectId(), 1));
				broadcastPacket(world, new SocialAction(demons.get(3).getObjectId(), 1));
				sendPacketX(world, new SpecialCamera(portraitDummy1, 1000, 118, 0, 0, 1000, 0, 0, 1, 0, 0), new SpecialCamera(portraitDummy3, 1000, 62, 0, 0, 1000, 0, 0, 1, 0, 0), -87784);
				sendPacketX(world, new SpecialCamera(portraitDummy1, 1000, 118, 0, 0, 10000, 0, 0, 1, 0, 0), new SpecialCamera(portraitDummy3, 1000, 62, 0, 0, 10000, 0, 0, 1, 0, 0), -87784);
				startScriptTimer("FRINTEZZA_INTRO_9", 2000, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_9":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				Npc portraitDummy1 = world.getParameters().getObject<Npc>("portraitDummy1");
				Npc portraitDummy3 = world.getParameters().getObject<Npc>("portraitDummy3");
				broadcastPacket(world, new SpecialCamera(frintezza, 240, 90, 0, 0, 1000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(frintezza, 240, 90, 25, 5500, 10000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SocialAction(frintezza.getObjectId(), 3));
				portraitDummy1.deleteMe();
				portraitDummy3.deleteMe();
				startScriptTimer("FRINTEZZA_INTRO_10", 4500, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_10":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 100, 195, 35, 0, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_11", 700, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_11":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 100, 195, 35, 0, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_12", 1300, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_12":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new ExShowScreenMessage(NpcStringId.MOURNFUL_CHORALE_PRELUDE, 2, 5000));
				broadcastPacket(world, new SpecialCamera(frintezza, 120, 180, 45, 1500, 10000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new MagicSkillUse(frintezza, frintezza, 5006, 1, 34000, 0));
				startScriptTimer("FRINTEZZA_INTRO_13", 1500, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_13":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 520, 135, 45, 8000, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_14", 7500, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_14":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 1500, 110, 25, 10000, 13000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_15", 9500, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_15":
			{
				WorldInstance world = player.getWorldInstance();
				Npc overheadDummy = world.getParameters().getObject<Npc>("overheadDummy");
				Npc scarletDummy = world.getParameters().getObject<Npc>("scarletDummy");
				broadcastPacket(world, new SpecialCamera(overheadDummy, 930, 160, 10, 0, 1000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(overheadDummy, 1000, 180, 0, 0, 10000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new MagicSkillUse(scarletDummy, overheadDummy, 5004, 1, 5800, 0));
				startScriptTimer("FRINTEZZA_INTRO_16", 5000, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_16":
			{
				WorldInstance world = player.getWorldInstance();
				Npc scarletDummy = world.getParameters().getObject<Npc>("scarletDummy");
				Npc activeScarlet = addSpawn(SCARLET1, -87789, -153295, -9176, 16384, false, 0, false, world.getId());
				world.setParameter("activeScarlet", activeScarlet);
				activeScarlet.setRHandId(FIRST_SCARLET_WEAPON);
				activeScarlet.setInvul(true);
				activeScarlet.setImmobilized(true);
				activeScarlet.disableAllSkills();
				broadcastPacket(world, new SocialAction(activeScarlet.getObjectId(), 3));
				broadcastPacket(world, new SpecialCamera(scarletDummy, 800, 180, 10, 1000, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_17", 2100, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_17":
			{
				WorldInstance world = player.getWorldInstance();
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				broadcastPacket(world, new SpecialCamera(activeScarlet, 300, 60, 8, 0, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("FRINTEZZA_INTRO_18", 2000, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_18":
			{
				WorldInstance world = player.getWorldInstance();
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				broadcastPacket(world, new SpecialCamera(activeScarlet, 500, 90, 10, 3000, 5000, 0, 0, 1, 0, 0));
				world.setParameter("isPlayingSong", false);
				playRandomSong(world);
				startScriptTimer("FRINTEZZA_INTRO_19", 3000, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_19":
			{
				WorldInstance world = player.getWorldInstance();
				Map<Npc, int> portraits = new();
				for (int i = 0; i < PORTRAIT_SPAWNS.Length; i++)
				{
					Npc portrait = addSpawn(PORTRAIT_SPAWNS[i][0], PORTRAIT_SPAWNS[i][1], PORTRAIT_SPAWNS[i][2], PORTRAIT_SPAWNS[i][3], PORTRAIT_SPAWNS[i][4], false, 0, false, world.getId());
					portraits.put(portrait, i);
				}

				world.setParameter("portraits", portraits);
				Npc overheadDummy = world.getParameters().getObject<Npc>("overheadDummy");
				Npc scarletDummy = world.getParameters().getObject<Npc>("scarletDummy");
				overheadDummy.deleteMe();
				scarletDummy.deleteMe();
				startScriptTimer("FRINTEZZA_INTRO_20", 2000, player, false);
				break;
			}
			case "FRINTEZZA_INTRO_20":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				List<Npc> demons = world.getParameters().getList<Npc>("demons", Kind.Monster);
				foreach (Npc demon in Each(demons))
				{
					demon.setImmobilized(false);
					demon.enableAllSkills();
				}

				activeScarlet.setInvul(false);
				activeScarlet.setImmobilized(false);
				activeScarlet.enableAllSkills();
				activeScarlet.setRunning();
				activeScarlet.doCast(INTRO_SKILL.getSkill());
				frintezza.enableAllSkills();
				frintezza.disableCoreAI(true);
				frintezza.setInvul(true);
				enablePlayers(world);
				startScriptTimer("PLAY_RANDOM_SONG", RANDOM_SONG_INTERVAL * 1000, frintezza, false);
				startScriptTimer("SPAWN_DEMONS", TIME_BETWEEN_DEMON_SPAWNS * 1000, player, false);
				break;
			}
			case "SPAWN_DEMONS":
			{
				WorldInstance world = player.getWorldInstance();
				if (world != null)
				{
					Map<Npc, int> portraits = world.getParameters().getMap<int>("portraits");
					if ((portraits != null) && !portraits.isEmpty())
					{
						List<Npc> demons = world.getParameters().getList<Npc>("demons", Kind.Monster);
						foreach (int i in Each(portraits.values()))
						{
							if (demons.size() > MAX_DEMONS)
							{
								break;
							}

							Npc demon = addSpawn(PORTRAIT_SPAWNS[i][0] + 2, PORTRAIT_SPAWNS[i][5], PORTRAIT_SPAWNS[i][6], PORTRAIT_SPAWNS[i][7], PORTRAIT_SPAWNS[i][8], false, 0, false, world.getId()).asMonster();
							demons.add(demon);
						}

						world.setParameter("demons", demons);
						startScriptTimer("SPAWN_DEMONS", TIME_BETWEEN_DEMON_SPAWNS * 1000, player, false);
					}
				}
				break;
			}
			case "PLAY_RANDOM_SONG":
			{
				if (npc != null)
				{
					WorldInstance world = npc.getWorldInstance();
					Npc frintezza = world.getParameters().getObject<Npc>("frintezza");

					// The next song follows 35 seconds after this one ends.
					int songTime = playRandomSong(world);
					startScriptTimer("PLAY_RANDOM_SONG", songTime + (SONG_PAUSE_TIME * 1000), frintezza, false);
				}
				break;
			}
			case "SCARLET_FIRST_MORPH":
			{
				WorldInstance world = npc.getWorldInstance();
				npc.doCast(FIRST_MORPH_SKILL.getSkill());
				playRandomSong(world);
				break;
			}
			case "SCARLET_SECOND_MORPH":
			{
				WorldInstance world = player.getWorldInstance();
				disablePlayers(world);
				deactivateDemons(world);
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				activeScarlet.abortAttack();
				activeScarlet.abortCast();
				activeScarlet.setInvul(true);
				activeScarlet.setImmobilized(true);
				activeScarlet.disableAllSkills();
				cancelScriptTimer("PLAY_RANDOM_SONG", frintezza);
				broadcastPacket(world, new MagicSkillCanceled(frintezza.getObjectId()));
				startScriptTimer("PLAY_RANDOM_SONG", RANDOM_SONG_INTERVAL * 1000, frintezza, false);
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_1", 2000, player, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_1":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SocialAction(frintezza.getObjectId(), 4));
				broadcastPacket(world, new SpecialCamera(frintezza, 250, 120, 15, 0, 1000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(frintezza, 250, 120, 15, 0, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_2", 7000, player, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_2":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new ExShowScreenMessage(NpcStringId.MOURNFUL_CHORALE_PRELUDE, 2, 5000));
				broadcastPacket(world, new SpecialCamera(frintezza, 500, 70, 15, 3000, 10000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new MagicSkillUse(frintezza, frintezza, 5006, 1, 34000, 0));
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_3", 3000, player, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_3":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 2500, 90, 12, 6000, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_4", 3000, player, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_4":
			{
				WorldInstance world = player.getWorldInstance();
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				Location scarletLocation = activeScarlet.getLocation();
				int newHeading = 0;
				if (scarletLocation.getHeading() < 32768)
				{
					newHeading = JMath.abs(180 - (int) (scarletLocation.getHeading() / 182.044444444));
				}
				else
				{
					newHeading = JMath.abs(540 - (int) (scarletLocation.getHeading() / 182.044444444));
				}

				world.setParameter("scarletLocation", scarletLocation);
				world.setParameter("newHeading", newHeading);
				broadcastPacket(world, new SpecialCamera(activeScarlet, 250, newHeading, 12, 0, 1000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(activeScarlet, 250, newHeading, 12, 0, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_5", 500, player, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_5":
			{
				WorldInstance world = player.getWorldInstance();
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				int newHeading = world.getParameters().getInt("newHeading");
				activeScarlet.doDie(activeScarlet);
				broadcastPacket(world, new SpecialCamera(activeScarlet, 450, newHeading, 14, 8000, 8000, 0, 0, 1, 0, 0));
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_6", 6250, player, false);
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_7", 7200, player, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_6":
			{
				WorldInstance world = player.getWorldInstance();
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				activeScarlet.deleteMe();
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_7":
			{
				WorldInstance world = player.getWorldInstance();
				int newHeading = world.getParameters().getInt("newHeading");
				Location scarletLocation = world.getParameters().getLocation("scarletLocation");
				Npc activeScarlet = addSpawn(SCARLET2, scarletLocation, false, 0, false, world.getId());
				world.setParameter("activeScarlet", activeScarlet);
				activeScarlet.setLHandId(SECOND_SCARLET_WEAPON);
				activeScarlet.setInvul(true);
				activeScarlet.setImmobilized(true);
				activeScarlet.disableAllSkills();
				broadcastPacket(world, new SpecialCamera(activeScarlet, 450, newHeading, 12, 500, 14000, 0, 0, 1, 0, 0));
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_8", 8100, activeScarlet, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_8":
			{
				WorldInstance world = npc.getWorldInstance();
				broadcastPacket(world, new SocialAction(npc.getObjectId(), 2));
				startScriptTimer("SCARLET_SECOND_MORPH_CAMERA_9", 9000, npc, false);
				break;
			}
			case "SCARLET_SECOND_MORPH_CAMERA_9":
			{
				WorldInstance world = npc.getWorldInstance();
				npc.setInvul(false);
				npc.setImmobilized(false);
				npc.enableAllSkills();
				enablePlayers(world);
				activateDemons(world);
				playRandomSong(world);
				break;
			}
			case "FINISH_CAMERA_1":
			{
				WorldInstance world = npc.getWorldInstance();
				Npc activeScarlet = world.getParameters().getObject<Npc>("activeScarlet");
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				int newHeading = world.getParameters().getInt("newHeading");
				broadcastPacket(world, new SpecialCamera(activeScarlet, 300, newHeading - 180, 5, 0, 7000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(activeScarlet, 200, newHeading, 85, 4000, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("FINISH_CAMERA_2", 7400, frintezza, player, false);
				startScriptTimer("FINISH_CAMERA_3", 7500, player, false);
				break;
			}
			case "FINISH_CAMERA_2":
			{
				WorldInstance world = npc.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				frintezza.doDie(player);
				break;
			}
			case "FINISH_CAMERA_3":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 100, 120, 5, 0, 7000, 0, 0, 1, 0, 0));
				broadcastPacket(world, new SpecialCamera(frintezza, 100, 90, 5, 5000, 15000, 0, 0, 1, 0, 0));
				startScriptTimer("FINISH_CAMERA_4", 7000, player, false);
				break;
			}
			case "FINISH_CAMERA_4":
			{
				WorldInstance world = player.getWorldInstance();
				Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
				broadcastPacket(world, new SpecialCamera(frintezza, 900, 90, 25, 7000, 10000, 0, 0, 1, 0, 0));
				startScriptTimer("FINISH_CAMERA_5", 9000, player, false);
				break;
			}
			case "FINISH_CAMERA_5":
			{
				WorldInstance world = player.getWorldInstance();
				foreach (int doorId in Each(FIRST_ROOM_DOORS))
				{
					world.openCloseDoor(doorId, true);
				}

				foreach (int doorId in Each(FIRST_ROUTE_DOORS))
				{
					world.openCloseDoor(doorId, true);
				}

				foreach (int doorId in Each(SECOND_ROOM_DOORS))
				{
					world.openCloseDoor(doorId, true);
				}

				foreach (int doorId in Each(SECOND_ROUTE_DOORS))
				{
					world.openCloseDoor(doorId, true);
				}

				enablePlayers(world);
				break;
			}
		}
	}

	/**
	 * Handles the logic when a {@code Player} interacts with an {@code Npc}.<br>
	 * It checks if the NPC is a guide to enter the instance.<br>
	 * Otherwise, it teleports the player out of the current world.
	 * @param npc The {@code Npc} being interacted with.
	 * @param player The {@code Player} who initiated the interaction.
	 * @return Always returns {@code null}.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		if (npc.getId() == GUIDE)
		{
			if ((getPlayerInstance(player) != null) || checkConditions(player))
			{
				enterInstance(player, npc, TEMPLATE_ID);
			}
		}
		else // Teleport Cube
		{
			WorldInstance world = getPlayerInstance(player);
			if (world != null)
			{
				teleportPlayerOut(player, world);
			}
		}

		return null;
	}

	/**
	 * Verifies if the {@code Player} meets all requirements to enter the instance.<br>
	 * This method checks for GM status, party membership, and leader permissions.<br>
	 * It also validates item requirements, party size, player levels, and proximity.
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

		CommandChannel channel = party.getCommandChannel();
		if (channel == null)
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_BECAUSE_YOU_ARE_NOT_ASSOCIATED_WITH_THE_CURRENT_COMMAND_CHANNEL);
			return false;
		}
		else if (channel.getLeader() != player)
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return false;
		}
		else if (player.getInventory().getItemByItemId(FRINTEZZAS_SCROLL) == null)
		{
			SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_ITEM_REQUIREMENT_IS_NOT_SUFFICIENT_AND_CANNOT_BE_ENTERED);
			sm.addPcName(player);
			player.sendPacket(sm);
			return false;
		}
		else if ((channel.getMemberCount() < MIN_PLAYERS) || (channel.getMemberCount() > MAX_PLAYERS))
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_DUE_TO_THE_PARTY_HAVING_EXCEEDED_THE_LIMIT);
			return false;
		}

		foreach (Player channelMember in Each(channel.getMembers()))
		{
			if (channelMember.getLevel() < 80)
			{
				party.broadcastPacket(new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY).addPcName(channelMember));
				return false;
			}

			if (!LocationUtil.checkIfInRange(1000, player, channelMember, true))
			{
				party.broadcastPacket(new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED).addPcName(channelMember));
				return false;
			}

			if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(channelMember, TEMPLATE_ID))
			{
				party.broadcastPacket(new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET).addPcName(channelMember));
				return false;
			}
		}

		return true;
	}

	/**
	 * Handles logic when a player enters the instance.<br>
	 * This method manages item removal and teleportation based on entry status.
	 * @param player The {@code Player} entering the area.
	 * @param world The {@code Instance} being entered.
	 * @param firstEnter A boolean indicating if this is the players first time entering.
	 */
	public override void onEnter(Player player, WorldInstance world, bool firstEnter)
	{
		if (firstEnter)
		{
			// The instance file keeps the Hall Alarm out by default and no Java code calls it in: without it the tomb never starts.
			world.spawnGroup("alarm");
			Party party = player.getParty();
			if ((party == null) || (party.getCommandChannel() == null))
			{
				long dewdropCount = player.getInventory().getInventoryItemCount(DEWDROP_OF_DESTRUCTION_ITEM_ID, -1);
				if (dewdropCount > 0)
				{
					player.destroyItemByItemId(ItemProcessType.FEE, DEWDROP_OF_DESTRUCTION_ITEM_ID, dewdropCount, null, true);
				}

				world.addAllowed(player);
				player.teleToLocation(ENTER_TELEPORT, world);
			}
			else
			{
				// The command channel leader pays one scroll on the first entry.
				player.destroyItemByItemId(ItemProcessType.FEE, FRINTEZZAS_SCROLL, 1, null, true);

				foreach (Player channelMember in Each(party.getCommandChannel().getMembers()))
				{
					long channelDewdropCount = channelMember.getInventory().getInventoryItemCount(DEWDROP_OF_DESTRUCTION_ITEM_ID, -1);
					if (channelDewdropCount > 0)
					{
						channelMember.destroyItemByItemId(ItemProcessType.FEE, DEWDROP_OF_DESTRUCTION_ITEM_ID, channelDewdropCount, null, true);
					}

					world.addAllowed(channelMember);
					channelMember.teleToLocation(ENTER_TELEPORT, world);
				}
			}
		}
		else
		{
			if (world.getStatus() > 3)
			{
				player.teleToLocation(ENTER_TELEPORT_FRINTEZZA_ROOM, world);
			}
			else
			{
				player.teleToLocation(ENTER_TELEPORT, world);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It initializes the movement and status of the spawned entity.<br>
	 * Specific logic is applied based on whether the NPC is a hall alarm or a dummy.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setRandomWalking(false);
		npc.setImmobilized(true);
		if (npc.getId() == HALL_ALARM)
		{
			npc.disableCoreAI(true);
		}
		else // dummy
		{
			npc.setInvul(true);
		}
	}

	/**
	 * Handles logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method checks for specific health thresholds to trigger morphs.<br>
	 * It updates script values and starts quest timers based on the damage received.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt.
	 * @param isSummon Indicates if the attack was performed by a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if (npc.getId() == SCARLET1)
		{
			double currentHp = npc.getCurrentHp();
			int maxHp = npc.getMaxHp();
			if (npc.isScriptValue(0) && (currentHp < (maxHp * 0.80)))
			{
				npc.setScriptValue(1);
				startScriptTimer("SCARLET_FIRST_MORPH", 1000, npc, false);
			}

			if (npc.isScriptValue(1) && (currentHp < (maxHp * 0.20)))
			{
				npc.setScriptValue(2);
				startScriptTimer("SCARLET_SECOND_MORPH", 1000, attacker, false);
			}
		}
	}

	/**
	 * This method handles specific logic when an {@code Npc} sees a skill used by a {@code Player}.<br>
	 * It checks if the {@code Skill} is a specific type and triggers a suicide for certain portraits.
	 * @param npc The {@code Npc} that is reacting to the skill.
	 * @param attacker The {@code Player} who used the skill.
	 * @param skill The {@code Skill} being cast by the player.
	 * @param targets A collection of {@code WorldObject} objects targeted by the skill.
	 * @param isSummon A boolean indicating if the skill was used on a summon.
	 */
	public override void onSkillSee(Npc npc, Player attacker, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (skill != null)
		{
			// When Dewdrop of Destruction is used on Portraits they suicide.
			if (ArrayUtil.contains(PORTRAITS, npc.getId()) && (skill.getId() == DEWDROP_OF_DESTRUCTION_SKILL_ID))
			{
				npc.doDie(attacker);
			}
			// Soul Breaking Arrow on Frintezza stops the current song; the next one follows after 35 seconds.
			else if ((npc.getId() == FRINTEZZA) && (skill.getId() == SOUL_BREAKING_ARROW_SKILL_ID) && targets.contains(npc))
			{
				cancelScriptTimer("PLAY_RANDOM_SONG", npc);
				npc.abortCast();
				broadcastPacket(npc.getWorldInstance(), new MagicSkillCanceled(npc.getObjectId()));
				startScriptTimer("PLAY_RANDOM_SONG", SONG_BREAK_TIME * 1000, npc, false);
			}
		}
	}

	/**
	 * This method is called when a spell cast by an {@code Npc} has finished.<br>
	 * It checks if the skill was a suicide attack.<br>
	 * If it was a suicide attack, it triggers the {@code onKill} logic.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who triggered the action.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill.isSuicideAttack())
		{
			onKill(npc, null, false);
		}
	}

	/**
	 * This method handles logic triggered when an {@code Npc} is killed.<br>
	 * It manages room transitions, monster spawning, and quest timers based on the specific NPC type.<br>
	 * It also updates the kill count and handles loot drops for certain entities.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		// A suicidal soldier has no killer: Java fails on the null here and the room never clears.
		WorldInstance world = npc.getWorldInstance();
		if (world == null)
		{
			return;
		}

		killer ??= world.getPlayers().FirstOrDefault();
		int npcId = npc.getId();
		if ((npcId == HALL_ALARM) && (world.getStatus() == 0))
		{
			world.setStatus(1);
			world.spawnGroup("room1");
			List<Npc> monsters = world.getAliveNpcs(MONSTERS_FIRST_ROOM);
			world.setParameter("monstersCount", monsters.size());
			foreach (int doorId in Each(FIRST_ROOM_DOORS))
			{
				world.openCloseDoor(doorId, true);
			}

			foreach (Npc monster in Each(monsters))
			{
				attackPlayer(world, monster, FIRST_ROOM_CENTER);
			}
		}
		else if (npcId == SCARLET2)
		{
			Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
			cancelScriptTimer("PLAY_RANDOM_SONG", frintezza);
			broadcastPacket(world, new MagicSkillCanceled(frintezza.getObjectId()));
			startScriptTimer("FINISH_CAMERA_1", 500, npc, killer, false);
			killPortraitsAndDemons(world);
			world.finishInstance();
		}
		else
		{
			switch (npcId)
			{
				case DEMON_1:
				case DEMON_2:
				{
					List<Npc> demons = world.getParameters().getList<Npc>("demons");
					if (demons != null)
					{
						demons.remove(npc);
						world.setParameter("demons", demons);
					}
					break;
				}
				case PORTRAIT_1:
				case PORTRAIT_2:
				{
					Map<Npc, int> portraits = world.getParameters().getMap<int>("portraits");
					if (portraits != null)
					{
						portraits.remove(npc);
						world.setParameter("portraits", portraits);
					}
					break;
				}
				default:
				{
					lock (world)
					{
						KILL_COUNT = world.getParameters().getInt("monstersCount");
						KILL_COUNT--;
						world.setParameter("monstersCount", KILL_COUNT);
					}

					if (KILL_COUNT <= 0)
					{
						switch (world.getStatus())
						{
							case 1:
							{
								world.setStatus(2);
								world.spawnGroup("room2_part1");
								List<Npc> monsters = world.getAliveNpcs(DARK_CHOIR_PLAYER);
								world.setParameter("monstersCount", monsters.size());
								foreach (int doorId in Each(FIRST_ROUTE_DOORS))
								{
									world.openCloseDoor(doorId, true);
								}
								break;
							}
							case 2:
							{
								world.setStatus(3);
								world.spawnGroup("room2_part2");
								List<Npc> monsters = world.getAliveNpcs(MONSTERS_SECOND_ROOM);
								world.setParameter("monstersCount", monsters.size());
								foreach (int doorId in Each(SECOND_ROOM_DOORS))
								{
									world.openCloseDoor(doorId, true);
								}

								foreach (Npc monster in Each(monsters))
								{
									attackPlayer(world, monster, SECOND_ROOM_CENTER);
								}
								break;
							}
							case 3:
							{
								world.setStatus(4);
								foreach (int doorId in Each(SECOND_ROUTE_DOORS))
								{
									world.openCloseDoor(doorId, true);
								}

								startScriptTimer("FRINTEZZA_INTRO_START", FRINTEZZA_WAIT_TIME * 60 * 1000, killer, false);
								break;
							}
						}
					}

					if ((getRandom(100) < 5) && (killer != null))
					{
						npc.dropItem(killer, DEWDROP_OF_DESTRUCTION_ITEM_ID, 1);
					}
					break;
				}
			}
		}
	}

	/**
	 * Plays a random song effect in the instance.<br>
	 * This method checks if a song is already playing before starting a new one.<br>
	 * It selects a random song: Heal, Rampage and Power affect the monsters, Plague and Psycho affect the players.
	 * @param world The {@code Instance} where the song will be played.
	 * @return the cast time of the song in milliseconds, 0 when no song was started
	 */
	private int playRandomSong(WorldInstance world)
	{
		bool isPlayingSong = world.getParameters().getBoolean("isPlayingSong");
		if (isPlayingSong)
		{
			return 0;
		}

		Npc frintezza = world.getParameters().getObject<Npc>("frintezza");
		world.setParameter("isPlayingSong", true);
		int random = getRandom(1, 5);
		SkillHolder skill = new SkillHolder(5007, random);
		Skill songEffect = new SkillHolder(5008, random).getSkill();
		broadcastPacket(world, new ExShowScreenMessage(2, -1, 2, 0, 0, 0, 0, true, 4000, false, null, SKILL_MSG.get(random), null));
		broadcastPacket(world, new MagicSkillUse(frintezza, frintezza, skill.getSkillId(), skill.getSkillLevel(), skill.getSkill().getHitTime(), 0));
		if (random <= 3)
		{
			// Heal, Rampage and Power affect the monsters of the hall.
			foreach (Npc npc in Each(world.getAliveNpcs()))
			{
				if (npc.isMonster())
				{
					songEffect.applyEffects(frintezza, npc);
				}
			}
		}
		else
		{
			// Plague (40%) and Psycho (60%) affect the players.
			int chance = random == 4 ? 40 : 60;
			foreach (Player player in Each(world.getPlayers()))
			{
				if ((player != null) && player.isOnline() && !player.isDead() && (getRandom(100) < chance))
				{
					songEffect.applyEffects(frintezza, player);
				}
			}
		}

		world.setParameter("isPlayingSong", false);
		return skill.getSkill().getHitTime();
	}

	/**
	 * Disables all actions for players in a specific instance.<br>
	 * This method stops movement, casting, and attacking for every online {@code Player}.<br>
	 * It also sets the player to an immobilized state with no target.
	 * @param world The {@code Instance} where players should be disabled.
	 */
	private void disablePlayers(WorldInstance world)
	{
		foreach (Player player in Each(world.getPlayers()))
		{
			if ((player != null) && player.isOnline())
			{
				player.abortAttack();
				player.abortCast();
				player.disableAllSkills();
				player.setTarget(null);
				player.stopMove(null);
				player.setImmobilized(true);
				player.getAI().setIntentionIdle();
			}
		}
	}

	/**
	 * Enables all skills and removes immobilization for players in the instance.<br>
	 * This method iterates through every {@code Player} in the provided {@code Instance}.<br>
	 * It checks if the player is online before applying changes.
	 * @param world The {@code Instance} where players should be enabled.
	 */
	private void enablePlayers(WorldInstance world)
	{
		foreach (Player player in Each(world.getPlayers()))
		{
			if ((player != null) && player.isOnline())
			{
				player.enableAllSkills();
				player.setImmobilized(false);
			}
		}
	}

	/**
	 * Sends a specific packet to all online players in an instance.<br>
	 * This method iterates through every {@code Player} in the provided {@code Instance}.<br>
	 * It checks if the player is not {@code null} and is currently online before sending.
	 * @param world The {@code Instance} where the packet will be broadcast.
	 * @param packet The {@code ServerPacket} to be sent to each player.
	 */
	internal void broadcastPacket(WorldInstance world, ServerPacket packet)
	{
		foreach (Player player in Each(world.getPlayers()))
		{
			if ((player != null) && player.isOnline())
			{
				player.sendPacket(packet);
			}
		}
	}

	/**
	 * Sends specific packets to players based on their horizontal position.<br>
	 * It checks if a player's {@code x} coordinate is less than the provided value.<br>
	 * Players to the left receive {@code packet1}.<br>
	 * Players to the right or at the same position receive {@code packet2}.
	 * @param world The {@code Instance} where the players are located.
	 * @param packet1 The {@code ServerPacket} sent to players with an {@code x} coordinate less than the limit.
	 * @param packet2 The {@code ServerPacket} sent to all other online players.
	 * @param x The threshold value used to determine which packet to send.
	 */
	private void sendPacketX(WorldInstance world, ServerPacket packet1, ServerPacket packet2, int x)
	{
		foreach (Player player in Each(world.getPlayers()))
		{
			if ((player != null) && player.isOnline())
			{
				if (player.getX() < x)
				{
					player.sendPacket(packet1);
				}
				else
				{
					player.sendPacket(packet2);
				}
			}
		}
	}

	/**
	 * Makes the {@code Npc} attack a random living player.<br>
	 * If no players are found, the {@code Npc} moves to the specified {@code Location}.
	 * @param world The current {@code Instance} where the action occurs.
	 * @param npc The {@code Npc} performing the action.
	 * @param LOCATION The target {@code Location} for movement if no players exist.
	 */
	private void attackPlayer(WorldInstance world, Npc npc, Location LOCATION)
	{
		List<Player> players = world.getPlayers().stream().filter(player => !player.isDead() && !player.isInvisible()).toList();
		Player target = (!players.isEmpty()) ? players.get(getRandom(0, (players.size() - 1))) : null;

		if (target != null)
		{
			npc.asAttackable().addDamageHate(target, 0, 500);
			npc.getAI().setIntentionAttack(target);
			npc.setRunning();
		}
		else
		{
			npc.getAI().setIntentionMoveTo(LOCATION);
		}
	}

	/**
	 * Disables all active demons within the specified instance.<br>
	 * This method sets the immobilized state to {@code true} for each demon.<br>
	 * It also removes all skills from these entities.
	 * @param world The {@code Instance} where the demons are located.
	 */
	private void deactivateDemons(WorldInstance world)
	{
		foreach (Npc demon in Each(world.getAliveNpcs(DEMONS)))
		{
			demon.setImmobilized(true);
			demon.disableAllSkills();
		}
	}

	/**
	 * Activates all demons within the specified instance.<br>
	 * This method removes immobilization from each demon.<br>
	 * It also enables all skills for every demon in the {@code DEMONS} group.
	 * @param world The {@code Instance} where the demons are located.
	 */
	private void activateDemons(WorldInstance world)
	{
		foreach (Npc demon in Each(world.getAliveNpcs(DEMONS)))
		{
			demon.setImmobilized(false);
			demon.enableAllSkills();
		}
	}

	/**
	 * This method removes all active demons and portraits from the world.<br>
	 * It calls {@code doDie(null)} on every NPC in both categories.<br>
	 * It also resets the {@code demons} and {@code portraits} parameters to {@code 0}.
	 * @param world The {@code Instance} where the NPCs should be removed.
	 */
	private void killPortraitsAndDemons(WorldInstance world)
	{
		foreach (Npc demon in Each(world.getAliveNpcs(DEMONS)))
		{
			demon.doDie(null);
		}

		world.setParameter("demons", 0);

		foreach (Npc portrait in Each(world.getAliveNpcs(PORTRAITS)))
		{
			portrait.doDie(null);
		}

		world.setParameter("portraits", 0);
	}

	/**
	 * This is the main entry point for the application.<br>
	 * It initializes a new instance of {@code LastImperialTomb}.
	 * @param args Command line arguments passed to the program.
	 */

}
