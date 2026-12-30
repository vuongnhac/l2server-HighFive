#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

internal class HallOfSufferingAttack : WorldScript
{
	private const int INSTANCEID = 115;
	private const bool debug = false;

	// NPCs
	private const int MOUTHOFEKIMUS = 32537;
	private const int TEPIOS = 32530;

	// mobs
	private const int KLODEKUS = 25665;
	private const int KLANIKUS = 25666;
	private const int TUMOR_ALIVE = 18704;
	private const int TUMOR_DEAD = 32531;

	// @formatter:off
	private static readonly int[] ENTER_TELEPORT = new int[] {-187567,205570,-9538};
	private static readonly int[] TUMOR_MOBIDS = new int[] {22509,22510,22511,22512,22513,22514,22515};
	private static readonly int[] TWIN_MOBIDS = new int[] {22509,22510,22511,22512,22513};

	// Doors/Walls/Zones
	private static readonly int[][] ROOM_1_MOBS = new int[][] {
		new int[] {22509, -186296, 208200, -9544}, new int[] {22509, -186161, 208345, -9544}, new int[] {22509, -186296, 208403, -9544},
		new int[] {22510, -186107, 208113, -9528}, new int[] {22510, -186350, 208200, -9544}
	};
	private static readonly int[][] ROOM_2_MOBS = new int[][] {
		new int[] {22511, -184433, 210953, -9536}, new int[] {22511, -184406, 211301, -9536}, new int[] {22509, -184541, 211272, -9544},
		new int[] {22510, -184244, 211098, -9536}, new int[] {22510, -184352, 211243, -9536}, new int[] {22510, -184298, 211330, -9528}
	};
	private static readonly int[][] ROOM_3_MOBS = new int[][] {
		new int[] {22512, -182611, 213984, -9520}, new int[] {22512, -182908, 214071, -9520}, new int[] {22512, -182962, 213868, -9512},
		new int[] {22509, -182881, 213955, -9512}, new int[] {22511, -182827, 213781, -9504}, new int[] {22511, -182530, 213984, -9528},
		new int[] {22510, -182935, 213723, -9512}, new int[] {22510, -182557, 213868, -9520}
	};
	private static readonly int[][] ROOM_4_MOBS = new int[][] {
		new int[] {22514, -180958, 216860, -9544}, new int[] {22514, -181012, 216628, -9536}, new int[] {22514, -181120, 216715, -9536},
		new int[] {22513, -180661, 216599, -9536}, new int[] {22513, -181039, 216599, -9536}, new int[] {22511, -180715, 216599, -9536},
		new int[] {22511, -181012, 216889, -9536}, new int[] {22512, -180931, 216918, -9536}, new int[] {22512, -180742, 216628, -9536}
	};
	private static readonly int[][] ROOM_5_MOBS = new int[][] {
		new int[] {22512, -177372, 217854, -9536}, new int[] {22512, -177237, 218140, -9536}, new int[] {22512, -177021, 217647, -9528},
		new int[] {22513, -177372, 217792, -9544}, new int[] {22513, -177372, 218053, -9536}, new int[] {22514, -177291, 217734, -9544},
		new int[] {22514, -177264, 217792, -9544}, new int[] {22514, -177264, 218053, -9536}, new int[] {22515, -177156, 217792, -9536},
		new int[] {22515, -177075, 217647, -9528}
	};
	private static readonly int[][] TUMOR_SPAWNS = new int[][] {
		new int[] {-186327,208286,-9544},new int[] {-184429,211155,-9544},new int[] {-182811,213871,-9496},
		new int[] {-181039,216633,-9528},new int[] {-177264,217760,-9544}
	};
	private static readonly int[][] TWIN_SPAWNS = new int[][] {new int[] {25665,-173727,218169,-9536},new int[] {25666,-173727,218049,-9536}};
	private static readonly int[] TEPIOS_SPAWN = new int[] {-173727,218109,-9536};
	// @formatter:on

	private const int BOSS_INVUL_TIME = 30000;
	private const int BOSS_MINION_SPAWN_TIME = 60000;
	private const int BOSS_RESSURECT_TIME = 20000;

	private const int INSTANCEPENALTY = 24;

	/**
	 * Initializes the {@code HallOfSufferingAttack} script.<br>
	 * This constructor registers all necessary NPCs and IDs for the instance.<br>
	 * It sets up starting points, talkable entities, and kill conditions.
	 */
	public HallOfSufferingAttack()
	{
		addStartNpc(MOUTHOFEKIMUS);
		addStartNpc(TEPIOS);
		addTalkId(MOUTHOFEKIMUS);
		addTalkId(TEPIOS);

		addKillId(TUMOR_ALIVE);
		addKillId(KLODEKUS);
		addKillId(KLANIKUS);

		addAttackId(KLODEKUS);
		addAttackId(KLANIKUS);

		addSkillSeeId(TUMOR_MOBIDS);
		addKillId(TUMOR_MOBIDS);
	}

	/**
	 * Handles specific script events for the Hall of Suffering instance.<br>
	 * This method manages boss spawning, twin separation logic, and resurrection mechanics.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} associated with the current action.
	 * @param player The {@code Player} involved in the interaction.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			if (@event.equalsIgnoreCase("spawnBossGuards"))
			{
				StatSet @params = world.getParameters();
				if (!@params.getObject<Npc>("klanikus").isInCombat() && !@params.getObject<Npc>("klodekus").isInCombat())
				{
					world.setParameter("isBossesAttacked", false);
					return;
				}

				int npcInstanceId = npc.getInstanceId();
				Npc mob = addSpawn(getRandomEntry(TWIN_MOBIDS), TWIN_SPAWNS[0][1], TWIN_SPAWNS[0][2], TWIN_SPAWNS[0][3], 0, false, 0, false, npcInstanceId);
				mob.asAttackable().addDamageHate(npc.asAttackable().getMostHated(), 0, 1);
				if (getRandom(100) < 33)
				{
					mob = addSpawn(getRandomEntry(TWIN_MOBIDS), TWIN_SPAWNS[1][1], TWIN_SPAWNS[1][2], TWIN_SPAWNS[1][3], 0, false, 0, false, npcInstanceId);
					mob.asAttackable().addDamageHate(npc.asAttackable().getMostHated(), 0, 1);
				}

				startScriptTimer("spawnBossGuards", BOSS_MINION_SPAWN_TIME, npc);
			}
			else if (@event.equalsIgnoreCase("isTwinSeparated"))
			{
				StatSet @params = world.getParameters();
				Npc klanikus = @params.getObject<Npc>("klanikus");
				Npc klodekus = @params.getObject<Npc>("klodekus");
				if (LocationUtil.checkIfInRange(500, klanikus, klodekus, false))
				{
					klanikus.setInvul(false);
					klodekus.setInvul(false);
				}
				else
				{
					klanikus.setInvul(true);
					klodekus.setInvul(true);
				}

				startScriptTimer("isTwinSeparated", 10000, npc);
			}
			else if (@event.equalsIgnoreCase("ressurectTwin"))
			{
				Skill skill = SkillData.getInstance().getSkill(5824, 1);
				StatSet @params = world.getParameters();
				Npc klanikus = @params.getObject<Npc>("klanikus");
				Npc aliveTwin = (klanikus == npc ? @params.getObject<Npc>("klodekus") : klanikus);
				npc.doRevive();
				npc.doCast(skill);
				npc.setCurrentHp(aliveTwin.getCurrentHp());

				// get most hated of other boss
				Creature hated = aliveTwin.asMonster().getMostHated();
				if (hated != null)
				{
					npc.getAI().notifyActionAggression(hated, 1000);
				}

				aliveTwin.setInvul(true); // make other boss invul
				startScriptTimer("uninvul", BOSS_INVUL_TIME, aliveTwin);
			}
			else if (@event.equals("uninvul"))
			{
				npc.setInvul(false);
			}
		}
	}

	/**
	 * Verifies if the {@code Player} meets all requirements to enter the instance.<br>
	 * Checks for party membership, leader status, level range, proximity, and quest progress.<br>
	 * Returns {@code true} if all conditions are met or if the player is a GM.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @return {@code true} if entry is allowed, {@code false} otherwise.
	 */
	private bool checkConditions(Player player)
	{
		if (debug || player.isGM())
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
			int level = partyMember.getLevel();
			if ((level < 75) || (level > 82))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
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

			if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(partyMember, INSTANCEID))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			QuestState qs = partyMember.getQuestState("Q00694_BreakThroughTheHallOfSuffering");
			if ((qs == null) || !qs.isCond(1))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_QUEST_REQUIREMENT_IS_NOT_SUFFICIENT_AND_CANNOT_BE_ENTERED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}
		}

		return true;
	}

	/**
	 * Moves a {@code Player} to a specific location within an instance.<br>
	 * This method updates the player's instance and coordinates.
	 * @param player The {@code Player} object to move.
	 * @param coords An array containing the new X, Y, and Z coordinates.
	 * @param world The target {@code Instance}.
	 */
	private void teleportPlayer(Player player, int[] coords, WorldInstance world)
	{
		player.teleToLocation(coords[0], coords[1], coords[2], world);
	}

	/**
	 * Handles the logic for a player entering the Hall of Suffering Attack instance.<br>
	 * It checks if the player is already in an instance and validates entry conditions.<br>
	 * If valid, it creates a new {@code Instance} and teleports the player and their party.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @param coords The destination coordinates for teleportation.
	 */
	protected void enterInstance(Player player, int[] coords)
	{
		// Check for existing instances for this player.
		WorldInstance world = InstanceManager.getInstance().getPlayerInstance(player, false);

		// Existing instance.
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
			world.setParameter("npcList", new Map<Npc, bool>());
			world.setParameter("storeTime0", JSystem.currentTimeMillis());
			LOGGER.info("Hall Of Suffering Attack started " + INSTANCEID + " Instance: " + world.getId() + " created by player: " + player.getName());
			runTumors(world);

			Party party = player.getParty();
			if (party == null)
			{
				teleportPlayer(player, coords, world);
				world.addAllowed(player);
			}
			else
			{
				foreach (Player partyMember in Each(party.getMembers()))
				{
					teleportPlayer(partyMember, coords, world);
					world.addAllowed(partyMember);
				}
			}
		}
	}

	/**
	 * Checks if all required NPCs have been defeated in the instance.<br>
	 * It updates the status of the current {@code mob} in the {@code world}.<br>
	 * Returns {@code true} only if every NPC in the list is dead.
	 * @param mob The {@code Npc} that was just interacted with or killed.
	 * @param world The {@code Instance} containing the progress data.
	 * @return {@code true} if all mobs are defeated, {@code false} otherwise.
	 */
	protected bool checkKillProgress(Npc mob, WorldInstance world)
	{
		Map<Npc, bool> npcList = world.getParameters().getMap<bool>("npcList");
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
	 * Retrieves the mob spawn data for a specific room.<br>
	 * This method returns the coordinates based on the provided room index.
	 * @param room The unique identifier of the room to fetch spawns for.
	 * @return A 2D array containing the spawn coordinates, or an empty array if not found.
	 */
	protected int[][] getRoomSpawns(int room)
	{
		switch (room)
		{
			case 0:
			{
				return ROOM_1_MOBS;
			}
			case 1:
			{
				return ROOM_2_MOBS;
			}
			case 2:
			{
				return ROOM_3_MOBS;
			}
			case 3:
			{
				return ROOM_4_MOBS;
			}
			case 4:
			{
				return ROOM_5_MOBS;
			}
			default:
			{
				return new int[][] {};
			}
		}
	}

	/**
	 * Spawns the tumor mobs for the current room.<br>
	 * This method handles both regular spawns and the specific tumor boss.<br>
	 * It updates the {@code Instance} status after spawning.
	 * @param world The {@code Instance} where mobs will be added.
	 */
	protected void runTumors(WorldInstance world)
	{
		Map<Npc, bool> npcList = world.getParameters().getMap<bool>("npcList");
		int status = world.getStatus();
		int instanceId = world.getId();
		foreach (int[] row in Each(getRoomSpawns(status)))
		{
			npcList.put(addSpawn(row[0], row[1], row[2], row[3], 0, false, 0, false, instanceId), false);
		}

		Npc mob = addSpawn(TUMOR_ALIVE, TUMOR_SPAWNS[status][0], TUMOR_SPAWNS[status][1], TUMOR_SPAWNS[status][2], 0, false, 0, false, instanceId);
		mob.disableCoreAI(true);
		mob.setImmobilized(true);
		mob.setCurrentHp(mob.getMaxHp() * 0.5);
		npcList.put(mob, false);
		world.incStatus();
	}

	/**
	 * Handles the spawning logic for the Twins in the instance.<br>
	 * This method updates the status and adds {@code klodekus} and {@code klanikus} to the world.<br>
	 * It also sets both NPCs to be immortal.
	 * @param world The {@code Instance} where the twins will be spawned.
	 */
	protected void runTwins(WorldInstance world)
	{
		world.incStatus();
		int instanceId = world.getId();
		Npc klodekus = addSpawn(TWIN_SPAWNS[0][0], TWIN_SPAWNS[0][1], TWIN_SPAWNS[0][2], TWIN_SPAWNS[0][3], 0, false, 0, false, instanceId);
		Npc klanikus = addSpawn(TWIN_SPAWNS[1][0], TWIN_SPAWNS[1][1], TWIN_SPAWNS[1][2], TWIN_SPAWNS[1][3], 0, false, 0, false, instanceId);
		klanikus.setUndying(true);
		klodekus.setUndying(true);
		world.setParameter("klodekus", klodekus);
		world.setParameter("klanikus", klanikus);
	}

	/**
	 * Handles the death logic for a boss {@code Npc}.<br>
	 * This method sets the health to zero and stops all active actions.<br>
	 * It also notifies the AI and updates the status for all players.
	 * @param boss The {@code Npc} instance that is dying.
	 */
	protected void bossSimpleDie(Npc boss)
	{
		// killing is only possible one time
		lock (this)
		{
			if (boss.isDead())
			{
				return;
			}

			// now reset currentHp to zero
			boss.setCurrentHp(0);
			boss.setDead(true);
		}

		// Set target to null and cancel Attack or Cast
		boss.setTarget(null);

		// Stop movement
		boss.stopMove(null);

		// Stop HP/MP/CP Regeneration task
		boss.getStatus().stopHpMpRegeneration();

		boss.stopAllEffectsExceptThoseThatLastThroughDeath();

		// Send the Server->Client packet StatusUpdate with current HP and MP to all other Player to inform
		boss.broadcastStatusUpdate();

		// Notify Creature AI
		boss.getAI().notifyActionDeath();

		// if (boss.getWorldRegion() != null)
		// {
		// boss.getWorldRegion().onDeath(boss);
		// }
	}

	/**
	 * This method handles logic when an {@code Npc} sees a skill cast by a {@code Player}.<br>
	 * It checks if the {@code Skill} provides healing or health rebalance effects.<br>
	 * If it does, it calculates hate based on the effect point and applies it to the {@code Npc}.
	 * @param npc The {@code Npc} that sees the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} being used.
	 * @param targets A list of {@code WorldObject} targets affected by the skill.
	 * @param isSummon A boolean indicating if the action is a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (skill.hasEffectType(EffectType.REBALANCE_HP, EffectType.HEAL))
		{
			int hate = 2 * skill.getEffectPoint();
			if (hate < 2)
			{
				hate = 1000;
			}

			npc.asAttackable().addDamageHate(caster, 0, hate);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method triggers instance restrictions and boss resurrection mechanics.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Indicates if the attack was performed by a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			if (!world.getParameters().getBoolean("isBossesAttacked", false))
			{
				world.setParameter("isBossesAttacked", true);
				Calendar reenter = Calendar.getInstance();
				reenter.add(Calendar.HOUR, INSTANCEPENALTY);

				SystemMessage sm = new SystemMessage(SystemMessageId.INSTANT_ZONE_S1_S_ENTRY_HAS_BEEN_RESTRICTED_YOU_CAN_CHECK_THE_NEXT_POSSIBLE_ENTRY_TIME_BY_USING_THE_COMMAND_INSTANCEZONE);
				sm.addInstanceName(INSTANCEID);

				// Set instance reenter time for all allowed players.
				foreach (Player player in Each(world.getAllowed()))
				{
					if (player != null)
					{
						InstanceManager.getInstance().setReenterPenalty(player.getObjectId(), INSTANCEID, reenter.getTimeInMillis());
						if (player.isOnline())
						{
							player.sendPacket(sm);
						}
					}
				}

				startScriptTimer("spawnBossGuards", BOSS_MINION_SPAWN_TIME, npc);
				startScriptTimer("isTwinSeparated", 10000, npc);
			}
			else if (damage >= npc.getCurrentHp())
			{
				StatSet @params = world.getParameters();
				Npc klanikus = @params.getObject<Npc>("klanikus");
				Npc klodekus = @params.getObject<Npc>("klodekus");
				if (klanikus.isDead())
				{
					klanikus.setDead(false);
					klanikus.doDie(attacker);
					klodekus.doDie(attacker);
				}
				else if (klodekus.isDead())
				{
					klodekus.setDead(false);
					klodekus.doDie(attacker);
					klanikus.doDie(attacker);
				}
				else
				{
					bossSimpleDie(npc);
					startScriptTimer("ressurectTwin", BOSS_RESSURECT_TIME, npc);
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It handles special logic for spawning new entities and updating the instance status.<br>
	 * The method checks if the kill progress meets specific requirements to trigger events.
	 * @param npc The {@code Npc} that was killed.
	 * @param player The {@code Player} who performed the kill.
	 * @param isSummon Indicates whether the kill was caused by a summon.
	 */
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		WorldInstance world = npc.getWorldInstance();
		if ((world != null) && (world.getTemplateId() == INSTANCEID))
		{
			int npcId = npc.getId();
			if (npcId == TUMOR_ALIVE)
			{
				npc.deleteMe();
				addSpawn(TUMOR_DEAD, npc.getX(), npc.getY(), npc.getZ(), npc.getHeading(), false, 0, false, npc.getInstanceId());
			}

			StatSet @params = world.getParameters();
			int worldStatus = world.getStatus();
			if (worldStatus < 5)
			{
				if (checkKillProgress(npc, world))
				{
					runTumors(world);
				}
			}
			else if (worldStatus == 5)
			{
				if (checkKillProgress(npc, world))
				{
					runTwins(world);
				}
			}
			else if (((worldStatus == 6) && ((npcId == KLODEKUS) || (npcId == KLANIKUS))) //
				&& (@params.getObject<Npc>("klanikus").isDead() && @params.getObject<Npc>("klodekus").isDead()))
			{
				world.incStatus();
				world.setParameter("storeTime1", JSystem.currentTimeMillis());

				long finishDiff = @params.getLong("storeTime1") - @params.getLong("storeTime0");
				if (finishDiff < 1260000)
				{
					world.setParameter("tag", 13777);
				}
				else if (finishDiff < 1380000)
				{
					world.setParameter("tag", 13778);
				}
				else if (finishDiff < 1500000)
				{
					world.setParameter("tag", 13779);
				}
				else if (finishDiff < 1620000)
				{
					world.setParameter("tag", 13780);
				}
				else if (finishDiff < 1740000)
				{
					world.setParameter("tag", 13781);
				}
				else if (finishDiff < 1860000)
				{
					world.setParameter("tag", 13782);
				}
				else if (finishDiff < 1980000)
				{
					world.setParameter("tag", 13783);
				}
				else if (finishDiff < 2100000)
				{
					world.setParameter("tag", 13784);
				}
				else if (finishDiff < 2220000)
				{
					world.setParameter("tag", 13785);
				}
				else
				{
					world.setParameter("tag", 13786);
				}

				world.setParameter("klanikus", null);
				world.setParameter("klodekus", null);
				cancelScriptTimers("ressurectTwin");
				cancelScriptTimers("spawnBossGuards");
				cancelScriptTimers("isTwinSeparated");
				addSpawn(TEPIOS, TEPIOS_SPAWN[0], TEPIOS_SPAWN[1], TEPIOS_SPAWN[2], 0, false, 0, false, world.getId());

				foreach (Player killer in Each(world.getAllowed()))
				{
					if (killer != null)
					{
						killer.sendPacket(new ExSendUIEvent(killer, true, true, 0, 0, ""));
					}
				}

				world.setDuration(5);
			}
		}
	}

	/**
	 * Handles the interaction when a {@code Player} talks to an {@code Npc}.<br>
	 * This method checks if the {@code Npc} is the specific entrance character.<br>
	 * If it is, the player is teleported into the instance.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the talk.
	 * @return A {@code String} containing a message to display, or {@code null}.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		if (npc.getId() == MOUTHOFEKIMUS)
		{
			enterInstance(player, ENTER_TELEPORT);
			return null;
		}

		return "";
	}
}
