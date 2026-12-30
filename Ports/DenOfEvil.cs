#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Kasha's Eyes of the {@code Den of Evil}.<br>
 * Every camp has an invisible Nest Controller with four spots; on the seconds 0, 20 and 40 of the clock it fills the empty spots with an eye of a random kind.<br>
 * Each kind of eye alive raises one level of its own effect over the camp: Kasha's Curse, Kasha's Yearning or Kasha's Despair, on the players and on the monsters inside.<br>
 * Killing an eye lowers that level at once and the spot is filled again; ten minutes without an eye dying, the players inside are warned three times, the camp casts Kasha's Betrayal on everyone around and the eyes die to be born again.
 * @author Altur
 */
internal class DenOfEvil : WorldScript
{
	// NPCs
	private const int NEST_CONTROLLER = 32656;
	private const int KASHAS_EYE_CURSE = 18812; // my_buff_type 1
	private const int KASHAS_EYE_YEARNING = 18813; // my_buff_type 2
	private const int KASHAS_EYE_DESPAIR = 18814; // my_buff_type 3
	private static readonly int[] KASHAS_EYES = new int[] {
		KASHAS_EYE_CURSE,
		KASHAS_EYE_YEARNING,
		KASHAS_EYE_DESPAIR,
	};

	// Skills, indexed by the kind of eye (1 = Kasha's Curse, 2 = Kasha's Yearning, 3 = Kasha's Despair)
	private static readonly int[] PLAYER_SKILLS = new int[] {
		0,
		6150,
		6152,
		6154,
	};
	private static readonly int[] MONSTER_SKILLS = new int[] {
		0,
		6151,
		6153,
		6155,
	};
	private static readonly SkillHolder KASHAS_BETRAYAL = new SkillHolder(6149, 1);

	// Misc
	private const int SPOTS = 4;
	private const int KINDS = 3;
	private const int MAX_LEVEL = 4;
	private const int LIMIT_COUNT = 10; // minutes without an eye dying before the camp is destroyed
	private const int FRAME_PERIOD = 20000; // the eyes are born on the seconds 0, 20 and 40 of the clock
	private const int MINUTE_PERIOD = 60000;
	private const int MONSTER_TICK_PERIOD = 15000; // tick of the camp areas
	private const int DESTROY_DELAY = 3000;
	private const int CAMP_RANGE = 2000; // range of Kasha's Betrayal, and it covers every camp polygon
	private static readonly SystemMessageId[] WARNINGS = new SystemMessageId[] {
		SystemMessageId.KASHA_S_EYE_PITCHES_AND_TOSSES_LIKE_IT_S_ABOUT_TO_EXPLODE, // one minute left
		SystemMessageId.I_CAN_FEEL_THAT_THE_ENERGY_BEING_FLOWN_IN_THE_KASHA_S_EYE_IS_GETTING_STRONGER_RAPIDLY, // two minutes left
		SystemMessageId.THE_KASHA_S_EYE_GIVES_YOU_A_STRANGE_FEELING, // three minutes left
	};

	private readonly Map<int, Camp> _camps = new();
	private readonly Map<int, int[]> _eyes = new(); // object id of the eye -> {camp, spot}

	private DenOfEvil()
	{
		addSpawnId(NEST_CONTROLLER);

		// The controllers are already in the world when the script is reloaded.
		foreach (SpawnPoint spawn in Each(SpawnTable.getInstance().getSpawns(NEST_CONTROLLER)))
		{
			Npc controller = spawn.getLastSpawn();
			if ((controller != null) && controller.isSpawned())
			{
				initCamp(controller);
			}
		}
	}

	/**
	 * Runs the timers of the camps: the frame alignment and frame refills, the minute count, the destruction and the monster buffs.
	 * @param event the timer name
	 * @param npc the Nest Controller
	 * @param player the player
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "FRAME_ALIGN":
			{
				fillAll();
				startScriptTimer("FRAME", FRAME_PERIOD, true);
				break;
			}
			case "FRAME":
			{
				fillAll();
				break;
			}
			case "MINUTE":
			{
				Camp camp = campOf(npc);
				if (camp != null)
				{
					countMinute(camp, npc);
				}
				break;
			}
			case "DESTROY":
			{
				Camp camp = campOf(npc);
				if (camp != null)
				{
					destroy(camp, npc);
				}
				break;
			}
			case "MONSTER_TICK":
			{
				Camp camp = campOf(npc);
				if (camp != null)
				{
					buffMonsters(camp, npc);
				}
				break;
			}
			default:
			{
				break;
			}
		}
	}

	public override void onSpawn(Npc npc)
	{
		initCamp(npc);
	}

	/**
	 * Every death of an eye, whoever the killer, empties its spot, lowers the level of its kind and resets the count of the camp.
	 * @param event the death
	 */
	[RegisterEvent(EventType.ON_CREATURE_DEATH)]
	[RegisterType(ListenerRegisterType.NPC)]
	[Id(

		KASHAS_EYE_CURSE,
		KASHAS_EYE_YEARNING,
		KASHAS_EYE_DESPAIR
	)]
	public void onEyeDeath(OnCreatureDeath @event)
	{
		Npc eye = @event.getTarget().asNpc();
		int[] place = _eyes.get(eye.getObjectId());
		if (place == null)
		{
			return; // not one of ours
		}

		Camp camp = _camps.get(place[0]);
		if (camp == null)
		{
			return;
		}

		lock (camp)
		{
			eyeGone(camp, place[1], eye);
		}
	}

	public override void unload(bool removeFromList)
	{
		foreach (Camp camp in Each(_camps.values()))
		{
			teardown(camp, "script unloaded");
		}

		base.unload(removeFromList);
	}

	/**
	 * Builds the camp of a controller from its spawn parameters and fills its spots.
	 * @param controller the Nest Controller
	 */
	private void initCamp(Npc controller)
	{
		StatSet @params = controller.getParameters();
		Location origin = controller.getLocation();
		int group = @params.getInt("GroupNum", 0);
		EffectZone zone = ZoneManager.getInstance().getZoneByName<EffectZone>(@params.getString("my_area", ""));
		ZoneType announce = ZoneManager.getInstance().getZoneByName(@params.getString("my_trr", ""));
		Location[] spots = new Location[SPOTS];
		bool validSpots = true;
		for (int spot = 0; spot < SPOTS; spot++)
		{
			string name = "Spot" + (spot + 1) + "_";
			spots[spot] = new Location(@params.getInt(name + "x", 0), @params.getInt(name + "y", 0), @params.getInt(name + "z", 0), @params.getInt(name + "dir", 0));
			if ((spots[spot].getX() == 0) && (spots[spot].getY() == 0))
			{
				validSpots = false;
			}
		}

		if (!validSpots || (group <= 0) || (zone == null) || (announce == null))
		{
			LOGGER.warning(GetType().Name + ": Nest Controller at " + origin + " without valid parameters (GroupNum " + group + ").");
			return;
		}

		Camp camp = new Camp(group, controller, zone, announce, spots);
		if (_camps.putIfAbsent(group, camp) != null)
		{
			LOGGER.warning(GetType().Name + ": Nest Controller at " + origin + " repeats GroupNum " + group + ", ignored.");
			return;
		}

		controller.setUndying(true);
		controller.disableCoreAI(true);

		// Eyes left behind by a previous instance of the script.
		foreach (Npc monster in Each(World.getVisibleObjectsInRange<Npc>(controller, Kind.Monster, CAMP_RANGE)))
		{
			if (isEye(monster.getId()) && !_eyes.containsKey(monster.getObjectId()))
			{
				SpawnTable.getInstance().removeSpawn(monster.getSpawn());
				monster.deleteMe();
			}
		}

		zone.clearSkills();

		lock (camp)
		{
			fill(camp);
		}

		startScriptTimer("MINUTE", MINUTE_PERIOD, controller, true);
		startScriptTimer("MONSTER_TICK", MONSTER_TICK_PERIOD, controller, true);
		if (!hasScriptTimer("FRAME") && !hasScriptTimer("FRAME_ALIGN"))
		{
			startScriptTimer("FRAME_ALIGN", FRAME_PERIOD - (JSystem.currentTimeMillis() % FRAME_PERIOD), false);
		}
	}

	/**
	 * Fills the empty spots of every camp, and dismantles the camps whose controller is gone.
	 */
	private void fillAll()
	{
		foreach (Camp camp in Each(_camps.values()))
		{
			try
			{
				if (!camp._controller.isSpawned())
				{
					teardown(camp, "controller gone");
					continue;
				}

				lock (camp)
				{
					fill(camp);
				}
			}
			catch (Exception e)
			{
				LOGGER.log(Level.WARNING, GetType().Name + ": Camp " + camp._group + " could not be filled.", e);
			}
		}
	}

	/**
	 * Fills every empty spot of a camp with an eye of a random kind. Called with the lock of the camp.
	 * @param camp the camp
	 */
	private void fill(Camp camp)
	{
		for (int spot = 0; spot < SPOTS; spot++)
		{
			Npc old = camp._eyes[spot];
			if (old != null)
			{
				if (old.isSpawned())
				{
					continue;
				}

				eyeGone(camp, spot, old); // deleted without dying
			}

			Location location = camp._spots[spot];
			Npc eye = addSpawn(getRandomEntry(KASHAS_EYES), location.getX(), location.getY(), location.getZ(), location.getHeading(), false, 0);
			if (eye == null)
			{
				LOGGER.warning(GetType().Name + ": Camp " + camp._group + " could not spawn the eye of spot " + (spot + 1) + ".");
				continue;
			}

			eye.disableCoreAI(true);
			eye.setImmobilized(true);
			SpawnTable.getInstance().addSpawn(eye.getSpawn());
			_eyes.put(eye.getObjectId(), new int[] {
				camp._group,
				spot
			});
			camp._eyes[spot] = eye;
			levelUp(camp, kindOf(eye));
		}
	}

	/**
	 * Empties the spot of an eye that died or was deleted. Called with the lock of the camp.
	 * @param camp the camp
	 * @param spot the spot
	 * @param eye the eye
	 */
	private void eyeGone(Camp camp, int spot, Npc eye)
	{
		if (camp._eyes[spot] != eye)
		{
			return;
		}

		camp._eyes[spot] = null;
		_eyes.remove(eye.getObjectId());
		SpawnTable.getInstance().removeSpawn(eye.getSpawn());
		levelDown(camp, kindOf(eye));
		if (!camp._destroying)
		{
			camp._idleMinutes = 0;
		}
	}

	private void levelUp(Camp camp, int kind)
	{
		if ((kind < 1) || (kind > KINDS) || (camp._levels[kind] >= MAX_LEVEL))
		{
			return;
		}

		camp._levels[kind]++;
		applyLevel(camp, kind);
	}

	private void levelDown(Camp camp, int kind)
	{
		if ((kind < 1) || (kind > KINDS) || (camp._levels[kind] <= 0))
		{
			return;
		}

		camp._levels[kind]--;
		if (camp._levels[kind] == 0)
		{
			camp._zone.removeSkill(PLAYER_SKILLS[kind]); // the running effect ends by itself
			return;
		}

		applyLevel(camp, kind);
	}

	/**
	 * Sets the level of a kind on the zone and applies it at once to the players inside: the zone would wait for the running effect to end.
	 * @param camp the camp
	 * @param kind the kind of eye
	 */
	private void applyLevel(Camp camp, int kind)
	{
		int level = camp._levels[kind];
		camp._zone.addSkill(PLAYER_SKILLS[kind], level);
		Skill skill = SkillData.getInstance().getSkill(PLAYER_SKILLS[kind], level);
		foreach (Player player in Each(camp._zone.getPlayersInside()))
		{
			if (!player.isDead() && !player.isMounted())
			{
				skill.applyEffects(player, player);
			}
		}
	}

	/**
	 * One more minute without an eye dying: warns the players on the last three and starts the destruction on the tenth.
	 * @param camp the camp
	 * @param controller the Nest Controller
	 */
	private void countMinute(Camp camp, Npc controller)
	{
		lock (camp)
		{
			if (camp._destroying || (liveEyes(camp).isEmpty()))
			{
				return;
			}

			camp._idleMinutes++;
			int left = LIMIT_COUNT - camp._idleMinutes;
			if ((left >= 1) && (left <= WARNINGS.Length))
			{
				camp._announce.broadcastPacket(new SystemMessage(WARNINGS[left - 1]));
			}
			else if (left <= 0)
			{
				camp._destroying = true;
				camp._victims = liveEyes(camp); // only the eyes alive now will die
				startScriptTimer("DESTROY", DESTROY_DELAY, controller, false);
			}
		}
	}

	/**
	 * Kasha's Betrayal on every playable around the controller, and the eyes doomed three seconds ago die without drops.
	 * @param camp the camp
	 * @param controller the Nest Controller
	 */
	private void destroy(Camp camp, Npc controller)
	{
		controller.broadcastPacket(new MagicSkillUse(controller, controller, KASHAS_BETRAYAL.getSkillId(), KASHAS_BETRAYAL.getSkillLevel(), 0, 0));
		Skill betrayal = KASHAS_BETRAYAL.getSkill();
		foreach (Creature playable in Each(World.getVisibleObjectsInRange<Creature>(controller, CAMP_RANGE)))
		{
			if (playable.isPlayable() && !playable.isDead())
			{
				betrayal.applyEffects(controller, playable);
			}
		}

		List<Npc> victims;
		lock (camp)
		{
			victims = camp._victims;
			camp._victims = null;
		}

		if (victims != null)
		{
			foreach (Npc eye in Each(victims))
			{
				if (eye.isSpawned() && !eye.isDead())
				{
					eye.asAttackable().clearAggroList();
					eye.doDie(null);
				}
			}
		}

		lock (camp)
		{
			camp._destroying = false;
			camp._idleMinutes = 0;
		}
	}

	/**
	 * Applies the effect of every kind alive to the monsters inside the camp polygon, the eyes included.
	 * @param camp the camp
	 * @param controller the Nest Controller
	 */
	private void buffMonsters(Camp camp, Npc controller)
	{
		int[] levels;
		lock (camp)
		{
			levels = camp._levels.clone();
		}

		List<Npc> monsters = World.getVisibleObjectsInRange<Npc>(controller, Kind.Monster, CAMP_RANGE);
		for (int kind = 1; kind <= KINDS; kind++)
		{
			if (levels[kind] == 0)
			{
				continue;
			}

			Skill skill = SkillData.getInstance().getSkill(MONSTER_SKILLS[kind], levels[kind]);
			foreach (Npc monster in Each(monsters))
			{
				if (!monster.isDead() && camp._zone.isInsideZone(monster))
				{
					skill.applyEffects(monster, monster);
				}
			}
		}
	}

	/**
	 * Removes a camp: its eyes, its levels and its timers.
	 * @param camp the camp
	 * @param reason the reason for the log
	 */
	private void teardown(Camp camp, string reason)
	{
		_camps.remove(camp._group);
		lock (camp)
		{
			for (int spot = 0; spot < SPOTS; spot++)
			{
				Npc eye = camp._eyes[spot];
				if (eye != null)
				{
					_eyes.remove(eye.getObjectId());
					SpawnTable.getInstance().removeSpawn(eye.getSpawn());
					if (eye.isSpawned())
					{
						eye.deleteMe();
					}

					camp._eyes[spot] = null;
				}
			}

			camp._zone.clearSkills();
			for (int kind = 1; kind <= KINDS; kind++)
			{
				camp._levels[kind] = 0;
			}

			camp._victims = null;
		}

		cancelScriptTimer("MINUTE", camp._controller);
		cancelScriptTimer("MONSTER_TICK", camp._controller);
		cancelScriptTimer("DESTROY", camp._controller);
		LOGGER.info(GetType().Name + ": Camp " + camp._group + " dismantled (" + reason + ").");
	}

	private Camp campOf(Npc controller)
	{
		Camp camp = _camps.get(controller.getParameters().getInt("GroupNum", 0));
		return ((camp != null) && (camp._controller == controller)) ? camp : null;
	}

	private List<Npc> liveEyes(Camp camp)
	{
		List<Npc> eyes = new(SPOTS);
		for (int spot = 0; spot < SPOTS; spot++)
		{
			Npc eye = camp._eyes[spot];
			if ((eye != null) && eye.isSpawned() && !eye.isDead())
			{
				eyes.add(eye);
			}
		}

		return eyes;
	}

	private int kindOf(Npc eye)
	{
		return eye.getParameters().getInt("my_buff_type", 0);
	}

	private bool isEye(int npcId)
	{
		foreach (int eye in Each(KASHAS_EYES))
		{
			if (eye == npcId)
			{
				return true;
			}
		}

		return false;
	}

	/**
	 * One camp of the Den of Evil: its controller, its zones, its four spots and what lives on them.
	 */
	public class Camp
	{
		public readonly int _group;
		public readonly Npc _controller;
		public readonly EffectZone _zone; // buffs of the camp
		public readonly ZoneType _announce; // warnings of the camp
		public readonly Location[] _spots;
		public readonly Npc[] _eyes = new Npc[SPOTS];
		public readonly int[] _levels = new int[KINDS + 1];
		public int _idleMinutes;
		public bool _destroying;
		public List<Npc> _victims;

		internal Camp(int group, Npc controller, EffectZone zone, ZoneType announce, Location[] spots)
		{
			_group = group;
			_controller = controller;
			_zone = zone;
			_announce = announce;
			_spots = spots;
		}
	}

}
