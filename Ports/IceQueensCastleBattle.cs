#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class manages the logic for the Ice Queen's Castle (Normal Battle) instance zone.<br>
 * It handles the script execution and mechanics specific to this battle environment.
 * @author St3eT, Mobius
 */
internal class IceQueensCastleBattle : InstanceScript
{
	// NPCs
	private const int FREYA_THRONE = 29177; // First freya
	private const int FREYA_SPELLING = 29178; // Second freya
	private const int FREYA_STAND_EASY = 29179; // Last freya - Easy mode
	private const int FREYA_STAND_HARD = 29180; // Last freya - Hardcore mode
	private const int INVISIBLE_NPC = 18919;
	private const int KNIGHT_EASY = 18855; // Archery Knight - Easy mode
	private const int KNIGHT_HARD = 18856; // Archery Knight - Hardcore mode
	private const int GLACIER = 18853; // Glacier
	private const int BREATH = 18854; // Archer's Breath
	private const int GLAKIAS_EASY = 25699; // Glakias (Archery Knight Captain) - Easy mode
	private const int GLAKIAS_HARD = 25700; // Glakias (Archery Knight Captain) - Hardcore mode
	private const int SIRRA = 32762; // Sirra
	private const int JINIA = 32781; // Jinia
	private const int SUPP_JINIA = 18850; // Jinia
	private const int SUPP_KEGOR = 18851; // Kegor

	// Skills
	private static readonly SkillHolder ETERNAL_BLIZZARD = new SkillHolder(6274, 1); // Eternal Blizzard
	private static readonly SkillHolder ETERNAL_BLIZZARD_HARD = new SkillHolder(6275, 1); // Eternal Blizzard Hard
	private static readonly SkillHolder ETERNAL_BLIZZARD_FORCE = new SkillHolder(6697, 1); // Eternal Blizzard Force
	private static readonly SkillHolder BREATH_OF_ICE_PALACE = new SkillHolder(6299, 1); // Breath of Ice Palace - Ice Storm
	private static readonly SkillHolder SELF_DESTRUCTION = new SkillHolder(6300, 1); // Self-Destruction
	private static readonly SkillHolder JINIAS_PRAYER = new SkillHolder(6288, 1); // Jinia's Prayer
	private static readonly SkillHolder KEGORS_COURAGE = new SkillHolder(6289, 1); // Kegor's Courage
	private static readonly SkillHolder COLD_MANAS_FRAGMENT = new SkillHolder(6301, 1); // Cold Mana's Fragment
	private static readonly SkillHolder NPC_CANCEL_PC_TARGET = new SkillHolder(4618, 1); // NPC Cancel PC Target
	private static readonly SkillHolder POWER_STRIKE = new SkillHolder(6293, 1); // Power Strike
	private static readonly SkillHolder POINT_TARGET = new SkillHolder(6295, 1); // Point Target
	private static readonly SkillHolder CYLINDER_THROW = new SkillHolder(6297, 1); // Cylinder Throw
	private static readonly SkillHolder LEADERS_ROAR = new SkillHolder(6294, 1); // Leader's Roar
	private static readonly SkillHolder RUSH = new SkillHolder(6296, 1); // Rush
	private static readonly SkillHolder HINDER_STRIDER = new SkillHolder(4258, 1); // Hinder Strider
	private static readonly SkillHolder ICE_BALL = new SkillHolder(6278, 1); // Ice Ball
	private static readonly SkillHolder SUMMON_SPIRITS = new SkillHolder(6277, 1); // Summon Spirits
	private static readonly SkillHolder ATTACK_NEARBY_RANGE = new SkillHolder(6279, 1); // Attack Nearby Range
	private static readonly SkillHolder REFLECT_MAGIC = new SkillHolder(6282, 1); // Reflect Magic
	private static readonly SkillHolder RAGE_OF_ICE = new SkillHolder(6285, 1); // Rage of Ice
	private static readonly SkillHolder FREYA_BLESS = new SkillHolder(6284, 1); // Freya's Bless
	// Locations
	private static readonly Location FREYA_SPAWN = new Location(114720, -117085, -11088, 15956);
	private static readonly Location FREYA_SPELLING_SPAWN = new Location(114723, -117502, -10672, 15956);
	private static readonly Location FREYA_CORPSE = new Location(114767, -114795, -11200, 0);
	private static readonly Location MIDDLE_POINT = new Location(114730, -114805, -11200);
	private static readonly Location KEGOR_FINISH = new Location(114659, -114796, -11205);
	private static readonly Location GLAKIAS_SPAWN = new Location(114707, -114799, -11199, 15956);
	private static readonly Location SUPP_JINIA_SPAWN = new Location(114751, -114781, -11205);
	private static readonly Location SUPP_KEGOR_SPAWN = new Location(114659, -114796, -11205);
	private static readonly Location BATTLE_PORT = new Location(114694, -113700, -11200);
	private static readonly Location CONTROLLER_LOC = new Location(114394, -112383, -11200);
	private static readonly Location[] ENTER_LOC = new Location[] {
		new Location(114185, -112435, -11210),
		new Location(114183, -112280, -11210),
		new Location(114024, -112435, -11210),
		new Location(114024, -112278, -11210),
		new Location(113865, -112435, -11210),
		new Location(113865, -112276, -11210),
	};
	private static readonly Location[] STATUES_LOC = new Location[] {
		new Location(113845, -116091, -11168, 8264),
		new Location(113381, -115622, -11168, 8264),
		new Location(113380, -113978, -11168, -8224),
		new Location(113845, -113518, -11168, -8224),
		new Location(115591, -113516, -11168, -24504),
		new Location(116053, -113981, -11168, -24504),
		new Location(116061, -115611, -11168, 24804),
		new Location(115597, -116080, -11168, 24804),
		new Location(112942, -115480, -10960, 52),
		new Location(112940, -115146, -10960, 52),
		new Location(112945, -114453, -10960, 52),
		new Location(112945, -114123, -10960, 52),
		new Location(116497, -114117, -10960, 32724),
		new Location(116499, -114454, -10960, 32724),
		new Location(116501, -115145, -10960, 32724),
		new Location(116502, -115473, -10960, 32724),
	};
	private Location[] KNIGHTS_LOC = new Location[] {
		new Location(114502, -115315, -11205, 15451),
		new Location(114937, -115323, -11205, 18106),
		new Location(114722, -115185, -11205, 16437),
	};

	// Misc
	private const int MAX_PLAYERS = 27;
	private const int MIN_PLAYERS = 10;
	private const int MIN_LEVEL = 82;
	private const int GLAKIAS_KILL_TIMER = 6; // Harcore Glakias Kill Timer in minutes
	private const int TEMPLATE_ID_EASY = 139; // Ice Queen's Castle
	private const int TEMPLATE_ID_HARD = 144; // Ice Queen's Castle (Epic)
	private const int DOOR_ID = 23140101;
	private int[] EMMITERS = new int[] {
		23140202,
		23140204,
		23140206,
		23140208,
		23140212,
		23140214,
		23140216,
	};

	/**
	 * Initializes the battle instance configuration.<br>
	 * This constructor sets up all required NPCs and interaction IDs.<br>
	 * It defines specific behaviors for attacks, kills, and spells.
	 */
	private IceQueensCastleBattle() : base(TEMPLATE_ID_EASY, TEMPLATE_ID_HARD)
	{

		addStartNpc(SIRRA, SUPP_KEGOR, SUPP_JINIA);
		addFirstTalkId(SUPP_KEGOR, SUPP_JINIA);
		addTalkId(SIRRA, JINIA, SUPP_KEGOR);
		addAttackId(FREYA_THRONE, FREYA_STAND_EASY, FREYA_STAND_HARD, GLAKIAS_EASY, GLAKIAS_HARD, GLACIER, BREATH, KNIGHT_EASY, KNIGHT_HARD);
		addKillId(GLAKIAS_EASY, GLAKIAS_HARD, FREYA_STAND_EASY, FREYA_STAND_HARD, KNIGHT_EASY, KNIGHT_HARD, GLACIER, BREATH);
		addSpellFinishedId(BREATH);
	}

	/**
	 * Handles various game events within the Ice Queen's Castle Battle instance.<br>
	 * It manages transitions between stages, spawns NPCs, and triggers movies or quest updates.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} triggering the event.
	 * @param player The {@code Player} involved in the event.
	 * @return The original event string if it is a specific HTML file, otherwise null.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("enterEasy"))
		{
			if (checkConditions(player))
			{
				enterInstance(player, npc, TEMPLATE_ID_EASY);
			}
		}
		else if (@event.equals("enterHardcore"))
		{
			if (checkConditions(player))
			{
				enterInstance(player, npc, TEMPLATE_ID_HARD);
			}
		}
		else
		{
			WorldInstance world = npc.getWorldInstance();
			if (world != null)
			{
				StatSet @params = world.getParameters();
				Npc controller = @params.getObject<Npc>("controller");
				Npc freya = @params.getObject<Npc>("freya");
				switch (@event)
				{
					case "openDoor":
					{
						if (npc.isScriptValue(0))
						{
							npc.setScriptValue(1);
							world.openCloseDoor(DOOR_ID, true);
							Npc control = addSpawn(INVISIBLE_NPC, CONTROLLER_LOC, false, 0, true, world.getId());
							foreach (Location loc in Each(STATUES_LOC))
							{
								if (loc.getZ() == -11168)
								{
									addSpawn(INVISIBLE_NPC, loc, false, 0, false, world.getId());
								}
							}

							if (!@params.getBoolean("isHardCore", false))
							{
								foreach (Player players in Each(@params.getList<Player>("playersInside")))
								{
									if ((players != null) && !players.isDead() && (players.getInstanceId() == world.getId()))
									{
										QuestState qs = player.getQuestState("Q10286_ReunionWithSirra");
										if ((qs != null) && qs.isStarted() && qs.isCond(5))
										{
											qs.setCond(6, true);
										}
									}
								}
							}

							world.setParameter("controller", control);
							startScriptTimer("STAGE_1_MOVIE", 60000, control);
						}
						break;
					}
					case "portInside":
					{
						teleportPlayer(player, BATTLE_PORT, world.getId());
						break;
					}
					case "killFreya":
					{
						QuestState qs = player.getQuestState("Q10286_ReunionWithSirra");
						if ((qs != null) && qs.isStarted() && qs.isCond(6))
						{
							qs.setMemoState(10);
							qs.setCond(7, true);
						}

						world.getNpc(SUPP_KEGOR).deleteMe();
						freya.decayMe();
						manageMovie(world, Movie.SC_BOSS_FREYA_ENDING_B);
						startScriptTimer("FINISH_WORLD", 58500, controller);
						break;
					}
					case "18851-01.html":
					{
						return @event;
					}
					case "STAGE_1_FINISH":
					{
						if (freya != null)
						{
							world.setParameter("freya", null);
							freya.deleteMe();
							manageDespawnMinions(world);
							manageMovie(world, Movie.SC_BOSS_FREYA_PHASECH_A);
							startScriptTimer("STAGE_1_PAUSE", 24100 - 1000, controller);
						}
						break;
					}
					case "STAGE_2_MOVIE":
					{
						manageMovie(world, Movie.SC_ICE_HEAVYKNIGHT_SPAWN);
						startScriptTimer("STAGE_2_GLAKIAS", 7000, controller);
						break;
					}
					case "START_SPAWN":
					{
						foreach (Npc statues in Each(getKnightStatues(world)))
						{
							notifyEvent("SPAWN_KNIGHT", statues, null);
						}

						foreach (Location loc in Each(KNIGHTS_LOC))
						{
							Npc knight = addSpawn((@params.getBoolean("isHardCore", false) ? KNIGHT_HARD : KNIGHT_EASY), loc, false, 0, false, world.getId()).asAttackable();
							knight.disableCoreAI(true);
							knight.setDisplayEffect(1);
							knight.getSpawn().setLocation(loc);
							startScriptTimer("ICE_RUPTURE", getRandom(2, 5) * 1000, knight);
						}

						for (int i = 0; i < world.getStatus(); i++)
						{
							notifyEvent("SPAWN_GLACIER", controller, null);
						}
						break;
					}
					case "SPAWN_KNIGHT":
					{
						spawnKnight(world, npc);
						break;
					}
					case "SPAWN_GLACIER":
					{
						spawnGlacier(world);
						break;
					}
					case "SUICIDE":
					{
						npc.setDisplayEffect(3);
						npc.setUndying(false);
						npc.doDie(null);
						break;
					}
				}
			}
		}

		return null;
	}

	/**
	 * Handles the timers of the Ice Queens Castle Battle.<br>
	 * It manages the stages of the battle, the knights, the glaciers and the boss abilities.
	 * @param event The name of the timer event being triggered.
	 * @param npc The {@code Npc} entity associated with the timer.
	 * @param player The {@code Player} associated with the timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			StatSet worldParams = world.getParameters();
			Npc controller = worldParams.getObject<Npc>("controller");
			Npc freya = worldParams.getObject<Npc>("freya");
			switch (@event)
			{
				case "STAGE_1_MOVIE":
				{
					world.openCloseDoor(DOOR_ID, false);
					world.setStatus(1);
					manageMovie(world, Movie.SC_BOSS_FREYA_OPENING);
					startScriptTimer("STAGE_1_START", 53500, controller);
					break;
				}
				case "STAGE_1_START":
				{
					Npc frey = addSpawn(FREYA_THRONE, FREYA_SPAWN, false, 0, true, world.getId());
					frey.setUndying(true);
					manageScreenMsg(world, NpcStringId.BEGIN_STAGE_1);
					startScriptTimer("CAST_BLIZZARD", 50000, controller);
					world.setParameter("freya", frey);
					startScriptTimer("STAGE_1_SPAWN", 2000, frey);
					break;
				}
				case "STAGE_1_SPAWN":
				{
					notifyEvent("START_SPAWN", controller, null);
					break;
				}
				case "STAGE_1_PAUSE":
				{
					Npc frey = (Npc) addSpawn(FREYA_SPELLING, FREYA_SPELLING_SPAWN, false, 0, true, world.getId());
					frey.setInvul(true);
					frey.setRandomWalking(false);
					frey.disableCoreAI(true);
					manageTimer(world, 60, NpcStringId.TIME_REMAINING_UNTIL_NEXT_BATTLE);
					world.setStatus(2);
					world.setParameter("freya", frey);
					startScriptTimer("STAGE_2_START", 60000, controller);
					break;
				}
				case "STAGE_2_START":
				{
					world.setParameter("canSpawnMobs", true);
					notifyEvent("START_SPAWN", controller, null);
					manageScreenMsg(world, NpcStringId.BEGIN_STAGE_2);
					if (worldParams.getBoolean("isHardCore", false))
					{
						startScriptTimer("STAGE_2_FAILED", GLAKIAS_KILL_TIMER * 60 * 1000, controller);
						manageTimer(world, 360, NpcStringId.BATTLE_END_LIMIT_TIME);
						controller.getVariables().set("TIMER_END", JSystem.currentTimeMillis() + (GLAKIAS_KILL_TIMER * 60 * 1000));
					}
					break;
				}
				case "STAGE_2_GLAKIAS":
				{
					bool isHardMode = worldParams.getBoolean("isHardCore", false);
					foreach (Location loc in Each(STATUES_LOC))
					{
						if (loc.getZ() == -10960)
						{
							Npc statue = addSpawn(INVISIBLE_NPC, loc, false, 0, false, world.getId());
							startScriptTimer("SPAWN_KNIGHT", 5000, statue);
						}
					}

					Npc glakias = (Npc) addSpawn((isHardMode ? GLAKIAS_HARD : GLAKIAS_EASY), GLAKIAS_SPAWN, false, 0, true, world.getId());
					startScriptTimer("LEADER_DELAY", 5000, glakias);
					if (isHardMode)
					{
						startScriptTimer("SHOW_GLAKIAS_TIMER", 3000, controller);
					}
					break;
				}
				case "STAGE_2_FAILED":
				{
					manageMovie(world, Movie.SC_BOSS_FREYA_DEFEAT);
					startScriptTimer("STAGE_2_FAILED2", 22000, npc);
					break;
				}
				case "STAGE_2_FAILED2":
				{
					world.finishInstance();
					break;
				}
				case "STAGE_3_MOVIE":
				{
					freya.deleteMe();
					manageMovie(world, Movie.SC_BOSS_FREYA_PHASECH_B);
					startScriptTimer("STAGE_3_START", 21500, controller);
					break;
				}
				case "STAGE_3_START":
				{
					bool isHardMode = worldParams.getBoolean("isHardCore", false);
					foreach (Player players in Each(worldParams.getList<Player>("playersInside")))
					{
						if (players != null)
						{
							players.broadcastPacket(ExChangeClientEffectInfo.STATIC_FREYA_DESTROYED);

							foreach (int emmiterId in Each(EMMITERS))
							{
								players.sendPacket(new OnEventTrigger(emmiterId, true));
							}
						}
					}

					Npc frey = addSpawn((isHardMode ? FREYA_STAND_HARD : FREYA_STAND_EASY), FREYA_SPAWN, false, 0, true, world.getId());
					world.setStatus(4);
					world.setParameter("canSpawnMobs", true);
					world.setParameter("freya", frey);
					controller.getVariables().set("FREYA_MOVE", 0);
					notifyEvent("START_SPAWN", controller, null);
					startScriptTimer("START_MOVE", 10000, controller);
					startScriptTimer("CAST_BLIZZARD", 50000, controller);
					manageScreenMsg(world, NpcStringId.BEGIN_STAGE_3);
					if (isHardMode)
					{
						frey.doCast(RAGE_OF_ICE.getSkill());
						startScriptTimer("FREYA_BUFF", 15000, controller);
					}
					break;
				}
				case "FREYA_BUFF":
				{
					freya.doCast(FREYA_BLESS.getSkill());
					startScriptTimer("FREYA_BUFF", 15000, controller);
					break;
				}
				case "START_MOVE":
				{
					if (npc.getVariables().getInt("FREYA_MOVE") == 0)
					{
						controller.getVariables().set("FREYA_MOVE", 1);
						if (!freya.isInCombat())
						{
							freya.setRunning();
							freya.getAI().setIntentionMoveTo(MIDDLE_POINT);
						}
					}
					break;
				}
				case "CAST_BLIZZARD":
				{
					bool isHardMode = worldParams.getBoolean("isHardCore", false);
					if ((freya != null) && !freya.isInvul())
					{
						int blizzardForceCount = controller.getVariables().getInt("BLIZZARD_FORCE_COUNT", 0);
						if (isHardMode && (blizzardForceCount < 4) && (freya.getCurrentHp() < (freya.getMaxHp() * (0.8 - (0.2 * blizzardForceCount)))))
						{
							controller.getVariables().set("BLIZZARD_FORCE_COUNT", blizzardForceCount + 1);
							freya.doCast(ETERNAL_BLIZZARD_FORCE.getSkill());
							startScriptTimer("MANA_BURN", 7000, controller);
							manageScreenMsg(world, NpcStringId.MAGIC_POWER_SO_STRONG_THAT_IT_COULD_MAKE_YOU_LOSE_YOUR_MIND_CAN_BE_FELT_FROM_SOMEWHERE);
						}
						else
						{
							Skill skill = (isHardMode ? ETERNAL_BLIZZARD_HARD.getSkill() : ETERNAL_BLIZZARD.getSkill());
							freya.doCast(skill);
							manageScreenMsg(world, NpcStringId.STRONG_MAGIC_POWER_CAN_BE_FELT_FROM_SOMEWHERE);
						}
					}

					int time = (isHardMode ? getRandom(35, 40) : getRandom(55, 60)) * 1000;
					startScriptTimer("CAST_BLIZZARD", time, controller);
					foreach (Npc minion in Each(world.getNpcs(BREATH, GLACIER, KNIGHT_EASY, KNIGHT_HARD)))
					{
						if ((minion != null) && !minion.isDead() && !minion.isInCombat())
						{
							manageRandomAttack(world, minion.asAttackable());
						}
					}
					break;
				}
				case "SPAWN_SUPPORT":
				{
					foreach (Player players in Each(worldParams.getList<Player>("playersInside")))
					{
						players.setInvul(false);
					}

					freya.setInvul(false);
					freya.disableCoreAI(false);
					manageScreenMsg(world, NpcStringId.BEGIN_STAGE_4);

					Npc jinia = addSpawn(SUPP_JINIA, SUPP_JINIA_SPAWN, false, 0, true, world.getId());
					jinia.setRunning();
					jinia.setInvul(true);
					jinia.setCanReturnToSpawnPoint(false);

					Npc kegor = addSpawn(SUPP_KEGOR, SUPP_KEGOR_SPAWN, false, 0, true, world.getId());
					kegor.setRunning();
					kegor.setInvul(true);
					kegor.setCanReturnToSpawnPoint(false);

					startScriptTimer("ATTACK_FREYA", 5000, jinia);
					startScriptTimer("ATTACK_FREYA", 5000, kegor);
					startScriptTimer("GIVE_SUPPORT", 1000, controller);
					break;
				}
				case "GIVE_SUPPORT":
				{
					if (worldParams.getBoolean("isSupportActive", false))
					{
						Npc supportJinia = world.getNpc(SUPP_JINIA);
						Npc supportKegor = world.getNpc(SUPP_KEGOR);
						Skill jiniaSkill = JINIAS_PRAYER.getSkill();
						Skill kegorSkill = KEGORS_COURAGE.getSkill();
						supportJinia.doCast(jiniaSkill);
						supportKegor.doCast(kegorSkill);

						// The supporters are friendly NPCs, so their not-friend buffs reach nobody through the cast; give them to the players in range.
						foreach (Player member in Each(world.getPlayers()))
						{
							if (member.isInsideRadius3D(supportJinia, jiniaSkill.getAffectRange()))
							{
								jiniaSkill.applyEffects(supportJinia, member);
							}

							if (member.isInsideRadius3D(supportKegor, kegorSkill.getAffectRange()))
							{
								kegorSkill.applyEffects(supportKegor, member);
							}
						}

						startScriptTimer("GIVE_SUPPORT", 25000, controller);
					}
					break;
				}
				case "FINISH_STAGE":
				{
					world.getNpc(SUPP_JINIA).deleteMe();
					freya.teleToLocation(FREYA_CORPSE, 0);
					world.getNpc(SUPP_KEGOR).teleToLocation(KEGOR_FINISH, 0);
					break;
				}
				case "SPAWN_KNIGHT":
				{
					spawnKnight(world, npc);
					break;
				}
				case "SPAWN_GLACIER":
				{
					spawnGlacier(world);
					break;
				}
				case "ICE_RUPTURE":
				{
					if (npc.isCoreAIDisabled())
					{
						npc.disableCoreAI(false);
						npc.setImmobilized(false);
						npc.setDisplayEffect(2);
						manageRandomAttack(world, npc.asAttackable());
					}
					break;
				}
				case "FIND_TARGET":
				{
					manageRandomAttack(world, npc.asAttackable());
					break;
				}
				case "CHANGE_STATE":
				{
					npc.setDisplayEffect(2);
					startScriptTimer("CAST_SKILL", 20000, npc);
					break;
				}
				case "CAST_SKILL":
				{
					if (npc.isScriptValue(0) && !npc.isDead())
					{
						npc.setTarget(npc);
						npc.doCast(COLD_MANAS_FRAGMENT.getSkill());
						npc.setScriptValue(1);

						// Cold Mana's Fragment targets self (AURA), so onSpellFinished never fires with a player. Drive the breath spawn from a timer instead.
						startScriptTimer("MANAS_FRAGMENT", 1000, npc);
					}
					break;
				}
				case "MANAS_FRAGMENT":
				{
					if (getRandom(100) < 75)
					{
						Npc breath = addSpawn(BREATH, npc.getLocation(), false, 0, false, world.getId()).asAttackable();
						manageRandomAttack(world, breath);
						startScriptTimer("BLIZZARD", 20000, breath);
					}
					notifyEvent("SUICIDE", npc, null);
					break;
				}
				case "BLIZZARD":
				{
					npc.getVariables().set("SUICIDE_COUNT", npc.getVariables().getInt("SUICIDE_COUNT") + 1);
					if (npc.getVariables().getInt("SUICIDE_ON") == 0)
					{
						if (npc.getVariables().getInt("SUICIDE_COUNT") == 2)
						{
							startScriptTimer("ELEMENTAL_SUICIDE", 20000, npc);
						}
						else
						{
							if (SkillCaster.checkUseConditions(npc, BREATH_OF_ICE_PALACE.getSkill()) && !npc.isCastingNow())
							{
								npc.setTarget(npc);
								npc.doCast(BREATH_OF_ICE_PALACE.getSkill());
							}

							startScriptTimer("BLIZZARD", 20000, npc);
						}
					}
					break;
				}
				case "ELEMENTAL_SUICIDE":
				{
					npc.setTarget(npc);
					npc.doCast(SELF_DESTRUCTION.getSkill());
					break;
				}
				case "ELEMENTAL_KILLED":
				{
					if (npc.getVariables().getInt("SUICIDE_ON") == 1)
					{
						npc.setTarget(npc);
						npc.doCast(SELF_DESTRUCTION.getSkill());
					}
					break;
				}
				case "ATTACK_FREYA":
				{
					SkillHolder skill = npc.getTemplate().getParameters().getObject<SkillHolder>("Skill01_ID");
					if (npc.isInsideRadius2D(freya, 100))
					{
						if (SkillCaster.checkUseConditions(npc, skill.getSkill()) && !npc.isCastingNow())
						{
							npc.setTarget(freya);
							npc.doCast(skill.getSkill());
							startScriptTimer("ATTACK_FREYA", 20000, npc);
						}
						else
						{
							startScriptTimer("ATTACK_FREYA", 5000, npc);
						}
					}
					else
					{
						npc.getAI().setIntentionFollow(freya);
						startScriptTimer("ATTACK_FREYA", 5000, npc);
					}
					break;
				}
				case "FINISH_WORLD":
				{
					if (freya != null)
					{
						freya.decayMe();
					}

					foreach (Player players in Each(worldParams.getList<Player>("playersInside")))
					{
						if (players != null)
						{
							players.broadcastPacket(ExChangeClientEffectInfo.STATIC_FREYA_DEFAULT);
						}
					}

					world.finishInstance();
					break;
				}
				case "LEADER_RANGEBUFF":
				{
					if (SkillCaster.checkUseConditions(npc, LEADERS_ROAR.getSkill()) && !npc.isCastingNow())
					{
						npc.setTarget(npc);
						npc.doCast(LEADERS_ROAR.getSkill());
					}
					else
					{
						startScriptTimer("LEADER_RANGEBUFF", 30000, npc);
					}
					break;
				}
				case "LEADER_RANDOMIZE":
				{
					Npc mob = npc.asAttackable();
					mob.clearAggroList();

					World.forEachVisibleObjectInRange<Player>(npc, 1000, character => mob.addDamageHate(character, 0, getRandom(10000, 20000)));
					startScriptTimer("LEADER_RANDOMIZE", 25000, npc);
					break;
				}
				case "LEADER_DASH":
				{
					Creature mostHated = npc.asAttackable().getMostHated();
					if (getRandomBoolean() && !npc.isCastingNow() && (mostHated != null) && !mostHated.isDead() && (npc.calculateDistance3D(mostHated) < 1000))
					{
						npc.setTarget(mostHated);
						npc.doCast(RUSH.getSkill());
					}

					startScriptTimer("LEADER_DASH", 10000, npc);
					break;
				}
				case "LEADER_DESTROY":
				{
					Npc mob = npc.asAttackable();
					if (npc.getVariables().getInt("OFF_SHOUT") == 0)
					{
						manageScreenMsg(world, NpcStringId.THE_SPACE_FEELS_LIKE_ITS_GRADUALLY_STARTING_TO_SHAKE);

						switch (getRandom(4))
						{
							case 0:
							{
								npc.broadcastSay(ChatType.SHOUT, NpcStringId.ARCHER_GIVE_YOUR_BREATH_FOR_THE_INTRUDER);
								break;
							}
							case 1:
							{
								npc.broadcastSay(ChatType.SHOUT, NpcStringId.MY_KNIGHTS_SHOW_YOUR_LOYALTY);
								break;
							}
							case 2:
							{
								npc.broadcastSay(ChatType.SHOUT, NpcStringId.I_CAN_TAKE_IT_NO_LONGER);
								break;
							}
							case 3:
							{
								npc.broadcastSay(ChatType.SHOUT, NpcStringId.ARCHER_HEED_MY_CALL);
								for (int i = 0; i < 3; i++)
								{
									Npc breath = addSpawn(BREATH, npc.getLocation(), true, 0, false, world.getId()).asAttackable();
									breath.setRunning();
									breath.addDamageHate(mob.getMostHated(), 0, 999);
									breath.getAI().setIntentionAttack(mob.getMostHated());
									startScriptTimer("BLIZZARD", 20000, breath);
								}
								break;
							}
						}
					}
					break;
				}
				case "LEADER_DELAY":
				{
					if (npc.getVariables().getInt("DELAY_VAL") == 0)
					{
						npc.getVariables().set("DELAY_VAL", 1);
					}
					break;
				}
				case "SHOW_GLAKIAS_TIMER":
				{
					int time = (int) ((controller.getVariables().getLong("TIMER_END", 0) - JSystem.currentTimeMillis()) / 1000);
					manageTimer(world, time, NpcStringId.BATTLE_END_LIMIT_TIME);
					break;
				}
				case "MANA_BURN":
				{
					foreach (Player temp in Each(worldParams.getList<Player>("playersInside")))
					{
						if ((temp != null) && (temp.getInstanceId() == world.getId()))
						{
							temp.setCurrentMp(0);
							temp.broadcastStatusUpdate();
						}
					}
					break;
				}
			}
		}
	}

	/**
	 * Handles the logic when a {@code Player} talks to an {@code Npc} for the first time.<br>
	 * It checks specific conditions based on the {@code Npc} ID and world parameters.<br>
	 * Returns a dialog file path or {@code null} if the interaction is blocked.
	 * @param npc The {@code Npc} being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return A {@code String} representing the dialog ID, or {@code null}.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			int npcId = npc.getId();
			if (npcId == SUPP_JINIA)
			{
				player.sendPacket(ActionFailed.STATIC_PACKET);
				return null;
			}
			else if (npcId == SUPP_KEGOR)
			{
				if (world.getParameters().getBoolean("isSupportActive", false))
				{
					player.sendPacket(ActionFailed.STATIC_PACKET);
					return null;
				}

				return "18851.html";
			}
		}

		player.sendPacket(ActionFailed.STATIC_PACKET);
		return null;
	}

	/**
	 * Handles special logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method triggers unique behaviors, skill casts, and state changes based on the specific NPC type.<br>
	 * It manages boss mechanics such as health-based transitions and target selection.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the NPC.
	 * @param isSummon Whether the attack was performed by a summoned unit.
	 * @param skill The {@code Skill} used to perform the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			StatSet @params = world.getParameters();
			switch (npc.getId())
			{
				case FREYA_THRONE:
				{
					Npc controller = @params.getObject<Npc>("controller");
					Npc freya = @params.getObject<Npc>("freya");
					if ((controller.getVariables().getInt("FREYA_MOVE") == 0) && world.isStatus(1))
					{
						controller.getVariables().set("FREYA_MOVE", 1);
						if (!freya.isInCombat())
						{
							manageScreenMsg(world, NpcStringId.FREYA_HAS_STARTED_TO_MOVE);
							freya.setRunning();
							freya.getAI().setIntentionMoveTo(MIDDLE_POINT);
						}
					}

					if (npc.getCurrentHp() < (npc.getMaxHp() * 0.02))
					{
						notifyEvent("STAGE_1_FINISH", controller, null);
						cancelScriptTimer("CAST_BLIZZARD", controller);
					}
					else
					{
						if ((attacker.getMountType() == MountType.STRIDER) && !attacker.isAffectedBySkill(HINDER_STRIDER.getSkillId()) && !npc.isCastingNow() && !npc.isSkillDisabled(HINDER_STRIDER.getSkill()))
						{
							npc.setTarget(attacker);
							npc.doCast(HINDER_STRIDER.getSkill());
						}

						Creature mostHated = npc.asAttackable().getMostHated();
						bool canReachMostHated = (mostHated != null) && !mostHated.isDead() && (npc.calculateDistance3D(mostHated) <= 800);
						if (getRandom(10000) < 3333)
						{
							if (getRandomBoolean())
							{
								if ((npc.calculateDistance3D(attacker) <= 800) && SkillCaster.checkUseConditions(npc, ICE_BALL.getSkill()) && !npc.isCastingNow())
								{
									npc.setTarget(attacker);
									npc.doCast(ICE_BALL.getSkill());
								}
							}
							else
							{
								if (canReachMostHated && SkillCaster.checkUseConditions(npc, ICE_BALL.getSkill()) && !npc.isCastingNow())
								{
									npc.setTarget(mostHated);
									npc.doCast(ICE_BALL.getSkill());
								}
							}
						}
						else if (getRandom(10000) < 800)
						{
							if (getRandomBoolean())
							{
								if ((npc.calculateDistance3D(attacker) <= 800) && SkillCaster.checkUseConditions(npc, SUMMON_SPIRITS.getSkill()) && !npc.isCastingNow())
								{
									npc.setTarget(attacker);
									npc.doCast(SUMMON_SPIRITS.getSkill());
								}
							}
							else
							{
								if (canReachMostHated && SkillCaster.checkUseConditions(npc, SUMMON_SPIRITS.getSkill()) && !npc.isCastingNow())
								{
									npc.setTarget(mostHated);
									npc.doCast(SUMMON_SPIRITS.getSkill());
								}
							}
						}
						else if ((getRandom(10000) < 1500) && !npc.isAffectedBySkill(ATTACK_NEARBY_RANGE.getSkillId()) && SkillCaster.checkUseConditions(npc, ATTACK_NEARBY_RANGE.getSkill()) && !npc.isCastingNow())
						{
							npc.setTarget(npc);
							npc.doCast(ATTACK_NEARBY_RANGE.getSkill());
						}
					}
					break;
				}
				case FREYA_STAND_EASY:
				case FREYA_STAND_HARD:
				{
					Npc controller = @params.getObject<Npc>("controller");
					Npc freya = @params.getObject<Npc>("freya");
					if (controller.getVariables().getInt("FREYA_MOVE") == 0)
					{
						controller.getVariables().set("FREYA_MOVE", 1);
						if (!freya.isInCombat())
						{
							freya.setRunning();
							freya.getAI().setIntentionMoveTo(MIDDLE_POINT);
						}
					}

					if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.2)) && !@params.getBoolean("isSupportActive", false))
					{
						world.setParameter("isSupportActive", true);
						freya.setInvul(true);
						freya.disableCoreAI(true);
						foreach (Player players in Each(@params.getList<Player>("playersInside")))
						{
							players.setInvul(true);
							players.abortAttack();
						}

						manageMovie(world, Movie.SC_BOSS_KEGOR_INTRUSION);
						startScriptTimer("SPAWN_SUPPORT", 27000, controller);
					}

					if ((attacker.getMountType() == MountType.STRIDER) && !attacker.isAffectedBySkill(HINDER_STRIDER.getSkillId()) && !npc.isCastingNow() && !npc.isSkillDisabled(HINDER_STRIDER.getSkill()))
					{
						npc.setTarget(attacker);
						npc.doCast(HINDER_STRIDER.getSkill());
					}

					Creature mostHated = npc.asAttackable().getMostHated();
					bool canReachMostHated = (mostHated != null) && !mostHated.isDead() && (npc.calculateDistance3D(mostHated) <= 800);
					if (getRandom(10000) < 3333)
					{
						if (getRandomBoolean())
						{
							if ((npc.calculateDistance3D(attacker) <= 800) && SkillCaster.checkUseConditions(npc, ICE_BALL.getSkill()) && !npc.isCastingNow())
							{
								npc.setTarget(attacker);
								npc.doCast(ICE_BALL.getSkill());
							}
						}
						else
						{
							if (canReachMostHated && SkillCaster.checkUseConditions(npc, ICE_BALL.getSkill()) && !npc.isCastingNow())
							{
								npc.setTarget(mostHated);
								npc.doCast(ICE_BALL.getSkill());
							}
						}
					}
					else if (getRandom(10000) < 1333)
					{
						if (getRandomBoolean())
						{
							if ((npc.calculateDistance3D(attacker) <= 800) && SkillCaster.checkUseConditions(npc, SUMMON_SPIRITS.getSkill()) && !npc.isCastingNow())
							{
								npc.setTarget(attacker);
								npc.doCast(SUMMON_SPIRITS.getSkill());
							}
						}
						else
						{
							if (canReachMostHated && SkillCaster.checkUseConditions(npc, SUMMON_SPIRITS.getSkill()) && !npc.isCastingNow())
							{
								npc.setTarget(mostHated);
								npc.doCast(SUMMON_SPIRITS.getSkill());
							}
						}
					}
					else if (getRandom(10000) < 1500)
					{
						if (!npc.isAffectedBySkill(ATTACK_NEARBY_RANGE.getSkillId()) && SkillCaster.checkUseConditions(npc, ATTACK_NEARBY_RANGE.getSkill()) && !npc.isCastingNow())
						{
							npc.setTarget(npc);
							npc.doCast(ATTACK_NEARBY_RANGE.getSkill());
						}
					}
					else if (getRandom(10000) < 1333)
					{
						if (!npc.isAffectedBySkill(REFLECT_MAGIC.getSkillId()) && SkillCaster.checkUseConditions(npc, REFLECT_MAGIC.getSkill()) && !npc.isCastingNow())
						{
							npc.setTarget(npc);
							npc.doCast(REFLECT_MAGIC.getSkill());
						}
					}
					break;
				}
				case GLACIER:
				{
					if (npc.isScriptValue(0) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.5)))
					{
						npc.setTarget(attacker);
						npc.doCast(COLD_MANAS_FRAGMENT.getSkill());
						npc.setScriptValue(1);

						// Cold Mana's Fragment targets self (AURA), so onSpellFinished never fires with a player. Drive the breath spawn from a timer instead.
						startScriptTimer("MANAS_FRAGMENT", 1000, npc);
					}
					break;
				}
				case BREATH:
				{
					if ((npc.getCurrentHp() < (npc.getMaxHp() / 20)) && (npc.getVariables().getInt("SUICIDE_ON", 0) == 0))
					{
						npc.getVariables().set("SUICIDE_ON", 1);
						startScriptTimer("ELEMENTAL_KILLED", 1000, npc);
					}
					break;
				}
				case KNIGHT_EASY:
				case KNIGHT_HARD:
				{
					if (npc.isCoreAIDisabled())
					{
						manageRandomAttack(world, npc.asAttackable());
						npc.disableCoreAI(false);
						npc.setImmobilized(false);
						npc.setDisplayEffect(2);
						cancelScriptTimer("ICE_RUPTURE", npc);
					}
					break;
				}
				case GLAKIAS_EASY:
				case GLAKIAS_HARD:
				{
					if (npc.getCurrentHp() < (npc.getMaxHp() * 0.02))
					{
						if (npc.getVariables().getInt("OFF_SHOUT") == 0)
						{
							npc.getVariables().set("OFF_SHOUT", 1);
							npc.getVariables().set("DELAY_VAL", 2);
							npc.setTarget(attacker);
							npc.doCast(NPC_CANCEL_PC_TARGET.getSkill());
						}
						else if (npc.getVariables().getInt("OFF_SHOUT") == 1)
						{
							npc.setTarget(attacker);
							npc.doCast(NPC_CANCEL_PC_TARGET.getSkill());
						}
					}
					else if ((npc.getVariables().getInt("OFF_SHOUT") == 0) && (npc.getVariables().getInt("DELAY_VAL") == 1))
					{
						Creature mostHated = npc.asAttackable().getMostHated();
						bool canReachMostHated = (mostHated != null) && !mostHated.isDead() && (npc.calculateDistance3D(mostHated) < 1000);
						if (npc.getVariables().getInt("TIMER_ON") == 0)
						{
							npc.getVariables().set("TIMER_ON", 1);
							startScriptTimer("LEADER_RANGEBUFF", getRandom(5, 30) * 1000, npc);
							startScriptTimer("LEADER_RANDOMIZE", 25000, npc);
							startScriptTimer("LEADER_DASH", 5000, npc);
							startScriptTimer("LEADER_DESTROY", 60000, npc);
						}

						if (getRandom(10000) < 2500)
						{
							if (getRandom(10000) < 2500)
							{
								if (SkillCaster.checkUseConditions(npc, POWER_STRIKE.getSkill()) && !npc.isCastingNow())
								{
									npc.setTarget(attacker);
									npc.doCast(POWER_STRIKE.getSkill());
								}
							}
							else if (SkillCaster.checkUseConditions(npc, POWER_STRIKE.getSkill()) && !npc.isCastingNow() && canReachMostHated)
							{
								npc.setTarget(npc.asAttackable().getMostHated());
								npc.doCast(POWER_STRIKE.getSkill());
							}
						}
						else if (getRandom(10000) < 1500)
						{
							if (getRandomBoolean())
							{
								if (SkillCaster.checkUseConditions(npc, POINT_TARGET.getSkill()) && !npc.isCastingNow())
								{
									npc.setTarget(attacker);
									npc.doCast(POINT_TARGET.getSkill());
								}
							}
							else if (SkillCaster.checkUseConditions(npc, POINT_TARGET.getSkill()) && !npc.isCastingNow() && canReachMostHated)
							{
								npc.setTarget(npc.asAttackable().getMostHated());
								npc.doCast(POINT_TARGET.getSkill());
							}
						}
						else if (getRandom(10000) < 1500)
						{
							if (getRandomBoolean())
							{
								if (SkillCaster.checkUseConditions(npc, CYLINDER_THROW.getSkill()) && !npc.isCastingNow())
								{
									npc.setTarget(attacker);
									npc.doCast(CYLINDER_THROW.getSkill());
								}
							}
							else if (SkillCaster.checkUseConditions(npc, CYLINDER_THROW.getSkill()) && !npc.isCastingNow() && canReachMostHated)
							{
								npc.setTarget(npc.asAttackable().getMostHated());
								npc.doCast(CYLINDER_THROW.getSkill());
							}
						}
					}
					break;
				}
			}
		}
	}

	/**
	 * This method is called when a spell finishes.<br>
	 * It checks if the {@code Npc} is the {@code BREATH} boss and the skill is {@code SELF_DESTRUCTION}.<br>
	 * If both conditions are met, the {@code Npc} will die.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who cast the spell.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (npc.getId() == BREATH) && (skill == SELF_DESTRUCTION.getSkill()))
		{
			npc.doDie(null);
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles specific logic based on the ID of the defeated {@code Npc}.<br>
	 * It manages quest timers, movies, and world states for different boss encounters.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if (world != null)
		{
			StatSet @params = world.getParameters();
			Npc controller = @params.getObject<Npc>("controller");
			switch (npc.getId())
			{
				case GLAKIAS_EASY:
				case GLAKIAS_HARD:
				{
					manageDespawnMinions(world);
					manageTimer(world, 60, NpcStringId.TIME_REMAINING_UNTIL_NEXT_BATTLE);
					cancelScriptTimer("STAGE_2_FAILED", controller);
					startScriptTimer("STAGE_3_MOVIE", 60000, controller);
					break;
				}
				case FREYA_STAND_EASY:
				case FREYA_STAND_HARD:
				{
					world.setParameter("isSupportActive", false);
					manageMovie(world, Movie.SC_BOSS_FREYA_ENDING_A);
					manageDespawnMinions(world);
					npc.DecayTask?.cancel(false);
					cancelScriptTimer("ATTACK_FREYA", world.getNpc(SUPP_JINIA));
					cancelScriptTimer("ATTACK_FREYA", world.getNpc(SUPP_KEGOR));
					cancelScriptTimer("GIVE_SUPPORT", controller);
					cancelScriptTimer("CAST_BLIZZARD", controller);
					cancelScriptTimer("FREYA_BUFF", controller);
					startScriptTimer("FINISH_STAGE", 16000, controller);
					startScriptTimer("FINISH_WORLD", 300000, controller);
					break;
				}
				case KNIGHT_EASY:
				case KNIGHT_HARD:
				{
					Npc spawnedBy = npc.getVariables().getObject<Npc>("SPAWNED_NPC");
					NpcVariables var = controller.getVariables();
					int knightCount = var.getInt("KNIGHT_COUNT");

					if ((var.getInt("FREYA_MOVE") == 0) && world.isStatus(1))
					{
						var.set("FREYA_MOVE", 1);
						Npc freya = @params.getObject<Npc>("freya");
						if (!freya.isInCombat())
						{
							manageScreenMsg(world, NpcStringId.FREYA_HAS_STARTED_TO_MOVE);
							freya.setRunning();
							freya.getAI().setIntentionMoveTo(MIDDLE_POINT);
						}
					}

					if ((knightCount < 10) && (world.isStatus(2)))
					{
						knightCount++;
						var.set("KNIGHT_COUNT", knightCount);
						if (knightCount == 10)
						{
							notifyEvent("STAGE_2_MOVIE", controller, null);
							world.setStatus(3);
						}
					}

					if (spawnedBy != null)
					{
						int time = (@params.getBoolean("isHardCore", false) ? getRandom(30, 60) : getRandom(50, 60)) * 1000;
						startScriptTimer("SPAWN_KNIGHT", time, spawnedBy);
					}
					break;
				}
				case GLACIER:
				{
					startScriptTimer("SPAWN_GLACIER", getRandom(30, 60) * 1000, controller);
					break;
				}
			}
		}
	}

	/**
	 * Handles the logic when a {@code Player} enters an {@code Instance}.<br>
	 * It initializes settings and effects if it is the first time entering.<br>
	 * Otherwise, it teleports the player to the correct entry location.
	 * @param player The {@code Player} who entered the instance.
	 * @param world The {@code Instance} being entered.
	 * @param firstEntrance A boolean indicating if this is the first time the player enters.
	 */
	public override void onEnter(Player player, WorldInstance world, bool firstEntrance)
	{
		if (firstEntrance)
		{
			world.setParameter("isHardCore", world.getTemplateId() == TEMPLATE_ID_HARD);

			List<Player> playersInside = new();
			Party party = player.getParty();
			if (party == null)
			{
				playersInside.add(player);
				managePlayerEnter(player, world);
			}
			else if (party.isInCommandChannel())
			{
				foreach (Player member in Each(party.getCommandChannel().getMembers()))
				{
					playersInside.add(member);
					managePlayerEnter(member, world);
				}
			}
			else
			{
				foreach (Player member in Each(party.getMembers()))
				{
					playersInside.add(member);
					managePlayerEnter(member, world);
				}
			}

			foreach (Player players in Each(playersInside))
			{
				if (players != null)
				{
					players.broadcastPacket(ExChangeClientEffectInfo.STATIC_FREYA_DEFAULT);

					foreach (int emmiterId in Each(EMMITERS))
					{
						players.sendPacket(new OnEventTrigger(emmiterId, false));
					}
				}
			}

			world.setParameter("playersInside", playersInside);
		}
		else
		{
			teleportPlayer(player, world.isStatus(4) ? BATTLE_PORT : getRandomEntry(ENTER_LOC), world.getId());
		}
	}

	/**
	 * Handles the logic for a player entering the instance.<br>
	 * Adds the {@code Player} to the allowed list of the {@code Instance}.<br>
	 * Teleports the {@code Player} to a random entry location.
	 * @param player The {@code Player} who is entering the instance.
	 * @param world The {@code Instance} where the player is entering.
	 */
	private void managePlayerEnter(Player player, WorldInstance world)
	{
		world.addAllowed(player);
		teleportPlayer(player, getRandomEntry(ENTER_LOC), world.getId(), false);
	}

	/**
	 * Verifies if the player meets all requirements to enter the instance.<br>
	 * This method checks for GM status, party membership, and leader permissions.<br>
	 * It also validates the party size, member levels, locations, and cooldowns.
	 * @param player The {@code Player} object to validate.
	 * @return {@code true} if all conditions are met, otherwise {@code false}.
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

		CommandChannel channel = party.getCommandChannel();
		if (channel == null)
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_BECAUSE_YOU_ARE_NOT_ASSOCIATED_WITH_THE_CURRENT_COMMAND_CHANNEL);
			return false;
		}

		if (player != channel.getLeader())
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return false;
		}

		int memberCount = channel.getMemberCount();
		if ((memberCount < MIN_PLAYERS) || (memberCount > MAX_PLAYERS))
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_DUE_TO_THE_PARTY_HAVING_EXCEEDED_THE_LIMIT);
			return false;
		}

		foreach (Player channelMember in Each(channel.getMembers()))
		{
			if (channelMember.getLevel() < MIN_LEVEL)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(channelMember);
				party.broadcastPacket(sm);
				return false;
			}
			else if (!LocationUtil.checkIfInRange(1000, player, channelMember, true))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(channelMember);
				party.broadcastPacket(sm);
				return false;
			}
			else if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(channelMember, TEMPLATE_ID_EASY))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
				sm.addPcName(channelMember);
				party.broadcastPacket(sm);
				return false;
			}
			else if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(channelMember, TEMPLATE_ID_HARD))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
				sm.addPcName(channelMember);
				party.broadcastPacket(sm);
				return false;
			}
		}

		return true;
	}

	private void spawnKnight(WorldInstance world, Npc npc)
	{
		StatSet worldParams = world.getParameters();
		if (worldParams.getBoolean("canSpawnMobs", true))
		{
			bool isHardMode = worldParams.getBoolean("isHardCore", false);
			Location loc = new Location(MIDDLE_POINT.getX() + getRandom(-1000, 1000), MIDDLE_POINT.getY() + getRandom(-1000, 1000), MIDDLE_POINT.getZ());
			Npc knight = addSpawn(isHardMode ? KNIGHT_HARD : KNIGHT_EASY, npc.getLocation(), false, 0, false, world.getId()).asAttackable();
			knight.getVariables().set("SPAWNED_NPC", npc);
			knight.disableCoreAI(true);
			knight.setImmobilized(true);
			knight.setDisplayEffect(1);
			knight.getSpawn().setLocation(loc);

			int time = (isHardMode ? getRandom(5, 10) : getRandom(15, 20)) * 1000;
			startScriptTimer("ICE_RUPTURE", time, knight);
		}
	}

	private void spawnGlacier(WorldInstance world)
	{
		if (world.getParameters().getBoolean("canSpawnMobs", true))
		{
			Location loc = new Location(MIDDLE_POINT.getX() + getRandom(-1000, 1000), MIDDLE_POINT.getY() + getRandom(-1000, 1000), MIDDLE_POINT.getZ());
			Npc glacier = addSpawn(GLACIER, loc, false, 0, false, world.getId()).asAttackable();
			glacier.setDisplayEffect(1);
			glacier.disableCoreAI(true);
			glacier.setImmobilized(true);
			startScriptTimer("CHANGE_STATE", 1400, glacier);
		}
	}

	/**
	 * Handles the logic for a random attack by a monster.<br>
	 * It selects a valid player from the {@code Instance}.<br>
	 * If a target is found, it makes the {@code Attackable} mob pursue them.<br>
	 * Otherwise, it starts a timer to find a new target.
	 * @param world The current {@code Instance} context.
	 * @param mob The {@code Attackable} monster performing the attack.
	 */
	private void manageRandomAttack(WorldInstance world, Npc mob)
	{
		List<Player> players = new();
		foreach (Player player in Each(world.getParameters().getList<Player>("playersInside")))
		{
			if ((player != null) && !player.isDead() && (player.getInstanceId() == world.getId()) && !player.isInvisible())
			{
				players.add(player);
			}
		}

		Collections.shuffle(players);
		Player target = (!players.isEmpty()) ? players.get(0) : null;
		if (target != null)
		{
			mob.addDamageHate(target, 0, 999);
			mob.setRunning();
			mob.getAI().setIntentionAttack(target);
		}
		else
		{
			startScriptTimer("FIND_TARGET", 10000, mob);
		}
	}

	/**
	 * This method handles the removal of specific minions from the world.<br>
	 * It sets the {@code canSpawnMobs} parameter to {@code false}.<br>
	 * It iterates through all alive {@code Monster} entities of certain types and kills them.
	 * @param world The {@code Instance} where the cleanup occurs.
	 */
	private void manageDespawnMinions(WorldInstance world)
	{
		world.setParameter("canSpawnMobs", false);
		foreach (Npc mobs in Each(world.getAliveNpcs(BREATH, GLACIER, KNIGHT_EASY, KNIGHT_HARD)))
		{
			mobs.doDie(null);
		}
	}

	/**
	 * Handles the timing logic for specific events within an instance.<br>
	 * It sends a UI event packet to all valid players currently inside the world.
	 * @param world The {@code Instance} where the event occurs.
	 * @param time The numerical value used for the UI timer.
	 * @param npcStringId The unique identifier for the NPC string associated with the event.
	 */
	private void manageTimer(WorldInstance world, int time, NpcStringId npcStringId)
	{
		foreach (Player players in Each(world.getParameters().getList<Player>("playersInside")))
		{
			if ((players != null) && (players.getInstanceId() == world.getId()))
			{
				players.sendPacket(new ExSendUIEvent(players, false, false, time, 0, npcStringId));
			}
		}
	}

	/**
	 * Displays a specific message to all players currently inside the instance.<br>
	 * It checks if the player's {@code InstanceId} matches the world's ID before sending.<br>
	 * The message is shown on screen for 6000 milliseconds.
	 * @param world The {@code Instance} where the message will be displayed.
	 * @param stringId The {@code NpcStringId} representing the text to show.
	 */
	private void manageScreenMsg(WorldInstance world, NpcStringId stringId)
	{
		foreach (Player players in Each(world.getParameters().getList<Player>("playersInside")))
		{
			if ((players != null) && (players.getInstanceId() == world.getId()))
			{
				showOnScreenMsg(players, stringId, 2, 6000);
			}
		}
	}

	/**
	 * This method handles the playback of a specific cinematic for players.<br>
	 * It iterates through all players currently inside the {@code Instance}.<br>
	 * The movie is played only if the player's instance ID matches the world's ID.
	 * @param world The current {@code Instance} where the action takes place.
	 * @param movie The {@code Movie} object containing the cinematic to be played.
	 */
	private void manageMovie(WorldInstance world, Movie movie)
	{
		foreach (Player player in Each(world.getParameters().getList<Player>("playersInside")))
		{
			if ((player != null) && (player.getInstanceId() == world.getId()))
			{
				playMovie(player, movie);
			}
		}
	}

	/**
	 * Retrieves a list of invisible {@code Npc} objects from the provided instance.<br>
	 * This method excludes the main controller npc from the resulting list.
	 * @param world The {@code Instance} to search for NPCs.
	 * @return A {@code List} of invisible {@code Npc} entities.
	 */
	private List<Npc> getKnightStatues(WorldInstance world)
	{
		Npc controller = world.getParameters().getObject<Npc>("controller");
		List<Npc> invis = world.getNpcs(INVISIBLE_NPC);
		invis.remove(controller);
		return invis;
	}

	/**
	 * This is the entry point for the {@code IceQueensCastleBattle} class.<br>
	 * It initializes a new instance of the battle logic.
	 * @param args The command line arguments passed to the application.
	 */

}
