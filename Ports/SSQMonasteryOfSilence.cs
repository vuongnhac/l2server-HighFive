#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the logic and behavior for the Monastery of Silence instance zone.<br>
 * This class handles the specific scripts required for this quest area.
 * @author Adry_85, Altur
 */
internal class SSQMonasteryOfSilence : InstanceScript
{
	// NPCs
	private const int ELCADIA_INSTANCE = 32787;
	private const int ERIS_EVIL_THOUGHTS = 32792;
	private const int RELIC_GUARDIAN = 32803;
	private const int RELIC_WATCHER1 = 32804;
	private const int RELIC_WATCHER2 = 32805;
	private const int RELIC_WATCHER3 = 32806;
	private const int RELIC_WATCHER4 = 32807;
	private const int ODD_GLOBE = 32815;
	private const int TELEPORT_CONTROL_DEVICE1 = 32817;
	private const int TELEPORT_CONTROL_DEVICE2 = 32818;
	private const int TELEPORT_CONTROL_DEVICE3 = 32819;
	private const int TELEPORT_CONTROL_DEVICE4 = 32820;
	private const int TOMB_OF_THE_SAINTESS = 32843;

	// Monsters
	private const int TRAINEE_OF_REST = 27403;
	private const int SUPPLICANT_OF_REST = 27404;
	private const int ETIS_VAN_ETINA = 18949;
	private const int SOLINAS_GUARDIAN_1 = 18952;
	private const int SOLINAS_GUARDIAN_2 = 18953;
	private const int SOLINAS_GUARDIAN_3 = 18954;
	private const int SOLINAS_GUARDIAN_4 = 18955;
	private const int GUARDIAN_OF_THE_TOMB_1 = 18956;
	private const int GUARDIAN_OF_THE_TOMB_2 = 18957;
	private const int GUARDIAN_OF_THE_TOMB_3 = 18958;
	private const int GUARDIAN_OF_THE_TOMB_4 = 18959;

	// Items
	private const int SCROLL_OF_ABSTINENCE = 17228;
	private const int SHIELD_OF_SACRIFICE = 17229;
	private const int SWORD_OF_HOLY_SPIRIT = 17230;
	private const int STAFF_OF_BLESSING = 17231;

	// Skills
	private static readonly SkillHolder GREATER_BATTLE_HEAL = new SkillHolder(6730, 1); // Greater Battle Heal of Elcadia
	private static readonly SkillHolder[][] BLESSINGS = new SkillHolder[][] {
		new SkillHolder[] {
			new SkillHolder(6714, 1), // Wind Walk of Elcadia
			new SkillHolder(6715, 1), // Haste of Elcadia
			new SkillHolder(6716, 1), // Might of Elcadia
			new SkillHolder(6718, 1), // Death Whisper of Elcadia
			new SkillHolder(6719, 1), // Guidance of Elcadia
			new SkillHolder(6720, 1), // Focus of Elcadia
		},
		new SkillHolder[] {
			new SkillHolder(6721, 1), // Empower of Elcadia
			new SkillHolder(6722, 1), // Acumen of Elcadia
			new SkillHolder(6723, 1), // Concentration of Elcadia
			new SkillHolder(6725, 1), // Bless the Blood of Elcadia
			new SkillHolder(6727, 1), // Vampiric Rage of Elcadia
			new SkillHolder(6729, 1), // Resist Holy of Elcadia
		},
	};

	// Locations
	private static readonly Location START_LOC = new Location(120717, -86879, -3424);
	private static readonly Location EXIT_LOC = new Location(115983, -87351, -3397);
	private static readonly Location CENTRAL_ROOM_LOC = new Location(85794, -249788, -8320);
	private static readonly Location SOUTH_WATCHERS_ROOM_LOC = new Location(85798, -246566, -8320);
	private static readonly Location WEST_WATCHERS_ROOM_LOC = new Location(82531, -249405, -8320);
	private static readonly Location EAST_WATCHERS_ROOM_LOC = new Location(88665, -249784, -8320);
	private static readonly Location NORTH_WATCHERS_ROOM_LOC = new Location(85792, -252336, -8320);
	private static readonly Location BACK_LOC = new Location(120710, -86971, -3392);
	private static readonly Location START_LOC_Q10295 = new Location(45545, -249423, -6788);
	private static readonly Location CASKET_ROOM_LOC = new Location(56033, -252944, -6792);
	private static readonly Location SOLINAS_RESTING_PLACE_LOC = new Location(55955, -250394, -6792);
	private static readonly Location DIRECTORS_ROOM_LOC = new Location(120717, -86879, -3424);
	private static readonly Location GUARDIAN_OF_THE_TOMB_1_LOC = new Location(55498, -252781, -6752, 0);
	private static readonly Location GUARDIAN_OF_THE_TOMB_2_LOC = new Location(55520, -252160, -6752, 0);
	private static readonly Location GUARDIAN_OF_THE_TOMB_3_LOC = new Location(56635, -252776, -6752, -32180);
	private static readonly Location GUARDIAN_OF_THE_TOMB_4_LOC = new Location(56672, -252156, -6754, 32252);
	private static readonly Location SOLINAS_GUARDIAN_1_LOC = new Location(45399, -253051, -6765, 16584);
	private static readonly Location SOLINAS_GUARDIAN_2_LOC = new Location(48736, -249632, -6768, -32628);
	private static readonly Location SOLINAS_GUARDIAN_3_LOC = new Location(45392, -246303, -6768, -16268);
	private static readonly Location SOLINAS_GUARDIAN_4_LOC = new Location(42016, -249648, -6764, 0);
	private static readonly Location ELCADIA_LOC = new Location(115927, -87005, -3392);
	private static readonly Location SPACE_LOC = new Location(76736, -241021, -10780);
	private static readonly Location ETIS_VAN_ETINA_LOC = new Location(76625, -240824, -10832, 0);
	private static readonly Location[] SLAVE_SPAWN_1_LOC = new Location[] {
		new Location(55680, -252832, -6752),
		new Location(55825, -252792, -6752),
		new Location(55687, -252718, -6752),
		new Location(55824, -252679, -6752),
	};
	private static readonly Location[] SLAVE_SPAWN_2_LOC = new Location[] {
		new Location(55672, -252099, -6751),
		new Location(55810, -252262, -6752),
		new Location(55824, -252112, -6752),
		new Location(55669, -252227, -6752),
	};
	private static readonly Location[] SLAVE_SPAWN_3_LOC = new Location[] {
		new Location(56480, -252833, -6751),
		new Location(56481, -252725, -6752),
		new Location(56368, -252787, -6752),
		new Location(56368, -252669, -6752),
	};
	private static readonly Location[] SLAVE_SPAWN_4_LOC = new Location[] {
		new Location(56463, -252225, -6751),
		new Location(56469, -252108, -6752),
		new Location(56336, -252168, -6752),
		new Location(56336, -252288, -6752),
	};

	// NpcString
	private static readonly NpcStringId[] ELCADIA_DIALOGS_Q010294 = new NpcStringId[] {
		NpcStringId.WE_MUST_SEARCH_HIGH_AND_LOW_IN_EVERY_ROOM_FOR_THE_READING_DESK_THAT_CONTAINS_THE_BOOK_WE_SEEK,
		NpcStringId.REMEMBER_THE_CONTENT_OF_THE_BOOKS_THAT_YOU_FOUND_YOU_CAN_T_TAKE_THEM_OUT_WITH_YOU,
		NpcStringId.IT_SEEMS_THAT_YOU_CANNOT_REMEMBER_TO_THE_ROOM_OF_THE_WATCHER_WHO_FOUND_THE_BOOK
	};

	private static readonly NpcStringId[] ELCADIA_DIALOGS_Q010295 = new NpcStringId[] {
		NpcStringId.THE_GUARDIAN_OF_THE_SEAL_DOESN_T_SEEM_TO_GET_INJURED_AT_ALL_UNTIL_THE_BARRIER_IS_DESTROYED,
		NpcStringId.THE_DEVICE_LOCATED_IN_THE_ROOM_IN_FRONT_OF_THE_GUARDIAN_OF_THE_SEAL_IS_DEFINITELY_THE_BARRIER_THAT_CONTROLS_THE_GUARDIAN_S_POWER,
		NpcStringId.TO_REMOVE_THE_BARRIER_YOU_MUST_FIND_THE_RELICS_THAT_FIT_THE_BARRIER_AND_ACTIVATE_THE_DEVICE
	};

	// Misc
	private const int TEMPLATE_ID = 151;

	// Doors
	private const int TOMB_DOOR = 21100018;
	private static readonly int[] DOORS = new int[] {
		21100014,
		21100001,
		21100006,
		21100010,
		21100003,
		21100008,
		21100012,
		21100016,
		21100002,
		21100015,
		21100005,
		21100004,
		21100009,
		21100007,
		21100013,
		21100011
	};

	private static readonly int[] FAKE_TOMB_DOORS = new int[] {
		21100101,
		21100102,
		21100103,
		21100104
	};

	private SSQMonasteryOfSilence() : base(TEMPLATE_ID)
	{

		addFirstTalkId(TELEPORT_CONTROL_DEVICE1, TELEPORT_CONTROL_DEVICE2, TELEPORT_CONTROL_DEVICE3, TELEPORT_CONTROL_DEVICE4);
		addKillId(SOLINAS_GUARDIAN_1, SOLINAS_GUARDIAN_2, SOLINAS_GUARDIAN_3, SOLINAS_GUARDIAN_4, GUARDIAN_OF_THE_TOMB_1, GUARDIAN_OF_THE_TOMB_2, GUARDIAN_OF_THE_TOMB_3, GUARDIAN_OF_THE_TOMB_4, ETIS_VAN_ETINA);
		addSpawnId(ERIS_EVIL_THOUGHTS, TOMB_OF_THE_SAINTESS);
		addStartNpc(ODD_GLOBE, TELEPORT_CONTROL_DEVICE1, TELEPORT_CONTROL_DEVICE2, TELEPORT_CONTROL_DEVICE3, TELEPORT_CONTROL_DEVICE4, ERIS_EVIL_THOUGHTS);
		addTalkId(ODD_GLOBE, ERIS_EVIL_THOUGHTS, RELIC_GUARDIAN, RELIC_WATCHER1, RELIC_WATCHER2, RELIC_WATCHER3, RELIC_WATCHER4, TELEPORT_CONTROL_DEVICE1, TELEPORT_CONTROL_DEVICE2, TELEPORT_CONTROL_DEVICE3, TELEPORT_CONTROL_DEVICE4, ERIS_EVIL_THOUGHTS);
	}

	public override string onEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			switch (@event)
			{
				case "TELE2":
				{
					teleportPlayer(player, CENTRAL_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(CENTRAL_ROOM_LOC, 0);
					startScriptTimer("START_MOVIE", 2000, npc, player);
					break;
				}
				case "EXIT":
				{
					cancelScriptTimer("FOLLOW", npc, player);
					cancelScriptTimer("BLESS", npc, player);
					cancelScriptTimer("DIALOG", npc, player);
					teleportPlayer(player, EXIT_LOC, 0);
					world.getParameters().getObject<Npc>("elcadia").deleteMe();
					break;
				}
				case "BACK":
				{
					teleportPlayer(player, BACK_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(BACK_LOC, 0);
					break;
				}
				case "EAST":
				{
					teleportPlayer(player, EAST_WATCHERS_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(EAST_WATCHERS_ROOM_LOC, 0);
					break;
				}
				case "WEST":
				{
					teleportPlayer(player, WEST_WATCHERS_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(WEST_WATCHERS_ROOM_LOC, 0);
					break;
				}
				case "NORTH":
				{
					teleportPlayer(player, NORTH_WATCHERS_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(NORTH_WATCHERS_ROOM_LOC, 0);
					break;
				}
				case "SOUTH":
				{
					teleportPlayer(player, SOUTH_WATCHERS_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(SOUTH_WATCHERS_ROOM_LOC, 0);
					break;
				}
				case "CENTER":
				{
					teleportPlayer(player, CENTRAL_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(CENTRAL_ROOM_LOC, 0);
					break;
				}
				case "ENTER_Q10295":
				{
					teleportPlayer(player, START_LOC_Q10295, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(START_LOC_Q10295, 0);
					startScriptTimer("START_MOVIE_Q10295", 2000, npc, player);
					break;
				}
				case "CASKET_ROOM":
				{
					teleportPlayer(player, CASKET_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(CASKET_ROOM_LOC, 0);
					break;
				}
				case "SOLINAS_RESTING_PLACE":
				{
					teleportPlayer(player, SOLINAS_RESTING_PLACE_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(SOLINAS_RESTING_PLACE_LOC, 0);
					break;
				}
				case "ERIS_OFFICE":
				{
					teleportPlayer(player, START_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(START_LOC, 0);
					break;
				}
				case "DIRECTORS_ROOM":
				{
					teleportPlayer(player, DIRECTORS_ROOM_LOC, world.getId());
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(DIRECTORS_ROOM_LOC, 0);
					break;
				}
				case "USE_SCROLL":
				{
					// TODO (Adry_85): Missing area debuff
					if (hasQuestItems(player, SCROLL_OF_ABSTINENCE))
					{
						takeItems(player, SCROLL_OF_ABSTINENCE, 1);
						addSpawn(SOLINAS_GUARDIAN_1, SOLINAS_GUARDIAN_1_LOC, false, 0, false, world.getId());
					}
					break;
				}
				case "USE_SHIELD":
				{
					// TODO (Adry_85): Missing area debuff
					if (hasQuestItems(player, SHIELD_OF_SACRIFICE))
					{
						takeItems(player, SHIELD_OF_SACRIFICE, 1);
						addSpawn(SOLINAS_GUARDIAN_2, SOLINAS_GUARDIAN_2_LOC, false, 0, false, world.getId());
					}
					break;
				}
				case "USE_SWORD":
				{
					// TODO (Adry_85): Missing area debuff
					if (hasQuestItems(player, SWORD_OF_HOLY_SPIRIT))
					{
						takeItems(player, SWORD_OF_HOLY_SPIRIT, 1);
						addSpawn(SOLINAS_GUARDIAN_3, SOLINAS_GUARDIAN_3_LOC, false, 0, false, world.getId());
					}
					break;
				}
				case "USE_STAFF":
				{
					// TODO (Adry_85): Missing area debuff
					if (hasQuestItems(player, STAFF_OF_BLESSING))
					{
						takeItems(player, STAFF_OF_BLESSING, 1);
						addSpawn(SOLINAS_GUARDIAN_4, SOLINAS_GUARDIAN_4_LOC, false, 0, false, world.getId());
					}
					break;
				}
				case "TOMB_GUARDIAN_SPAWN":
				{
					foreach (int doorId in Each(FAKE_TOMB_DOORS))
					{
						world.openCloseDoor(doorId, true);
					}

					addSpawn(GUARDIAN_OF_THE_TOMB_1, GUARDIAN_OF_THE_TOMB_1_LOC, false, 0, false, world.getId());
					foreach (Location LOC in Each(SLAVE_SPAWN_1_LOC))
					{
						sendSlaveAtPlayer(addSpawn(TRAINEE_OF_REST, LOC, false, 0, false, world.getId()), player);
					}

					addSpawn(GUARDIAN_OF_THE_TOMB_2, GUARDIAN_OF_THE_TOMB_2_LOC, false, 0, false, world.getId());
					foreach (Location LOC in Each(SLAVE_SPAWN_2_LOC))
					{
						sendSlaveAtPlayer(addSpawn(TRAINEE_OF_REST, LOC, false, 0, false, world.getId()), player);
					}

					addSpawn(GUARDIAN_OF_THE_TOMB_3, GUARDIAN_OF_THE_TOMB_3_LOC, false, 0, false, world.getId());
					foreach (Location LOC in Each(SLAVE_SPAWN_3_LOC))
					{
						sendSlaveAtPlayer(addSpawn(SUPPLICANT_OF_REST, LOC, false, 0, false, world.getId()), player);
					}

					addSpawn(GUARDIAN_OF_THE_TOMB_4, GUARDIAN_OF_THE_TOMB_4_LOC, false, 0, false, world.getId());
					foreach (Location LOC in Each(SLAVE_SPAWN_4_LOC))
					{
						sendSlaveAtPlayer(addSpawn(SUPPLICANT_OF_REST, LOC, false, 0, false, world.getId()), player);
					}

					return "32843-01.html";
				}
				case "START_MOVIE_Q10296":
				{
					playMovie(player, Movie.SSQ2_BOSS_OPENING);
					startScriptTimer("TELEPORT_SPACE", 60000, npc, player);
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(ELCADIA_LOC, 0);
					break;
				}
				case "TELEPORT_SPACE":
				{
					teleportToSpace(player, world);
					break;
				}
			}
		}

		return null;
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			switch (@event)
			{
				case "START_MOVIE":
				{
					playMovie(player, Movie.SSQ2_HOLY_BURIAL_GROUND_OPENING);
					break;
				}
				case "FOLLOW":
				{
					// Retail sends her away once her master is no longer in the monastery.
					if (player.getWorldInstance() != world)
					{
						cancelScriptTimer("BLESS", npc, player);
						npc.deleteMe();
						break;
					}

					npc.setRunning();
					npc.getAI().startFollow(player);

					// Retail heals her master below 60% of HP, checked every five seconds.
					if (player.getCurrentHp() < (player.getMaxHp() * 0.6))
					{
						SkillCaster.triggerCast(npc, player, GREATER_BATTLE_HEAL.getSkill());
					}

					startScriptTimer("FOLLOW", 5000, npc, player);
					break;
				}
				case "BLESS":
				{
					// Retail blesses her master with one of two random sets every five minutes.
					foreach (SkillHolder skill in Each(BLESSINGS[getRandom(BLESSINGS.Length)]))
					{
						SkillCaster.triggerCast(npc, player, skill.getSkill());
					}

					startScriptTimer("BLESS", 300000, npc, player);
					break;
				}
				case "DIALOG":
				{
					QuestState qs10294 = player.getQuestState("Q10294_SevenSignsToTheMonasteryOfSilence");
					QuestState qs10295 = player.getQuestState("Q10295_SevenSignsSolinasTomb");
					if ((qs10294 != null) && qs10294.isStarted())
					{
						npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(ELCADIA_DIALOGS_Q010294));
					}

					if ((qs10295 != null) && qs10295.isMemoState(1))
					{
						npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(ELCADIA_DIALOGS_Q010295));
					}

					startScriptTimer("DIALOG", 10000, npc, player);
					break;
				}
				case "START_MOVIE_Q10295":
				{
					playMovie(player, Movie.SSQ2_SOLINA_TOMB_OPENING);
					break;
				}
				case "OPEN_DOORS":
				{
					foreach (int doorId in Each(DOORS))
					{
						world.openCloseDoor(doorId, true);
					}
					break;
				}
				case "CLOSE_TOMB_DOORS":
				{
					foreach (int doorId in Each(FAKE_TOMB_DOORS))
					{
						world.openCloseDoor(doorId, false);
					}
					break;
				}
				case "TELEPORT_SPACE":
				{
					teleportToSpace(player, world);
					break;
				}
				case "TELEPORT_TO_PLAYER":
				{
					world.getParameters().getObject<Npc>("elcadia").teleToLocation(player.getX(), player.getY(), player.getZ(), 0);
					break;
				}
			}
		}
	}

	public override void onEnter(Player player, WorldInstance instance, bool firstEnter)
	{
		player.teleToLocation(START_LOC, instance);
		spawnElcadia(player, instance);
	}

	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			switch (npc.getId())
			{
				case GUARDIAN_OF_THE_TOMB_1:
				case GUARDIAN_OF_THE_TOMB_2:
				case GUARDIAN_OF_THE_TOMB_3:
				case GUARDIAN_OF_THE_TOMB_4:
				{
					int deadTombGuardianCount = world.getParameters().getInt("deadTombGuardianCount", 0) + 1;
					world.setParameter("deadTombGuardianCount", deadTombGuardianCount);
					if (deadTombGuardianCount == 4)
					{
						world.openCloseDoor(TOMB_DOOR, true);
						QuestState qs = player.getQuestState("Q10295_SevenSignsSolinasTomb");
						if ((qs != null) && qs.isMemoState(2))
						{
							qs.setMemoState(3);
						}
					}
					break;
				}
				case SOLINAS_GUARDIAN_1:
				case SOLINAS_GUARDIAN_2:
				case SOLINAS_GUARDIAN_3:
				case SOLINAS_GUARDIAN_4:
				{
					int deadSolinaGuardianCount = world.getParameters().getInt("deadSolinaGuardianCount", 0) + 1;
					world.setParameter("deadSolinaGuardianCount", deadSolinaGuardianCount);
					if (deadSolinaGuardianCount == 4)
					{
						playMovie(player, Movie.SSQ2_SOLINA_TOMB_CLOSING);
						QuestState qs = player.getQuestState("Q10295_SevenSignsSolinasTomb");
						if ((qs != null) && qs.isMemoState(1))
						{
							qs.setMemoState(2);
						}
					}
					break;
				}
				case ETIS_VAN_ETINA:
				{
					playMovie(player, Movie.SSQ2_BOSS_CLOSING);
					Npc elcadia = world.getParameters().getObject<Npc>("elcadia");
					elcadia.teleToLocation(ELCADIA_LOC, 0);
					startScriptTimer("TELEPORT_TO_PLAYER", 63000, elcadia, player);
					QuestState qs = player.getQuestState("Q10296_SevenSignsOneWhoSeeksThePowerOfTheSeal");
					if ((qs != null) && qs.isMemoState(2))
					{
						qs.setMemoState(3);
					}
					break;
				}
			}
		}
	}

	public override void onSpawn(Npc npc)
	{
		switch (npc.getId())
		{
			case ERIS_EVIL_THOUGHTS:
			{
				startScriptTimer("OPEN_DOORS", 1000, npc);
				break;
			}
			case TOMB_OF_THE_SAINTESS:
			{
				startScriptTimer("CLOSE_TOMB_DOORS", 1000, npc);
				break;
			}
		}
	}

	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}

	public override string onTalk(Npc npc, Player talker)
	{
		if (npc.getId() == ODD_GLOBE)
		{
			enterInstance(talker, npc, TEMPLATE_ID);
		}

		return base.onTalk(npc, talker);
	}

	/**
	 * Sends a freshly spawned tomb slave at the player.<br>
	 * The template of a slave can be a Folk, which is not attackable, so the aggression is only applied when it is.
	 * @param slave the spawned slave
	 * @param player the player to send it at
	 */
	private void sendSlaveAtPlayer(Npc slave, Player player)
	{
		Npc mob = slave.asAttackable();
		if (mob == null)
		{
			return;
		}

		mob.setRunning();
		mob.addDamageHate(player, 0, 999);
		mob.getAI().setIntentionAttack(player);
	}

	/**
	 * Teleports the player and Elcadia to the space of the boss.
	 * @param player the player to teleport
	 * @param world the instance of the player
	 */
	private void teleportToSpace(Player player, WorldInstance world)
	{
		// The player may have left during the scene, and Elcadia was sent away then.
		if (player.getWorldInstance() != world)
		{
			return;
		}

		teleportPlayer(player, SPACE_LOC, world.getId());
		world.getParameters().getObject<Npc>("elcadia").teleToLocation(SPACE_LOC, 0);
		addSpawn(ETIS_VAN_ETINA, ETIS_VAN_ETINA_LOC, false, 0, false, world.getId());
	}

	protected void spawnElcadia(Player player, WorldInstance world)
	{
		if (world.getParameters().getObject<Npc>("elcadia") != null)
		{
			world.getParameters().getObject<Npc>("elcadia").deleteMe();
		}

		Npc elcadia = addSpawn(ELCADIA_INSTANCE, player.getX(), player.getY(), player.getZ(), 0, false, 0, false, world.getId());
		world.setParameter("elcadia", elcadia);
		startScriptTimer("FOLLOW", 5000, elcadia, player);
		startScriptTimer("BLESS", 1000, elcadia, player);
		startScriptTimer("DIALOG", 10000, elcadia, player);
	}

}
