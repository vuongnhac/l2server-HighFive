#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the war of the {@code Field of Silence} and {@code Field of Whispers}: the Mucrokians against the machines, the braziers and their guardians.<br>
 * A Mucrokian signals its presence every thirty seconds and the guardians around it go for it; a machine or a brazier signals every minute and the Mucrokians around go for it.<br>
 * A machine or a brazier under attack calls its guardians on the attacker, and an attacked Mucrokian calls the Awakened ones.<br>
 * The magic of a player can leave the family crippled on its first hit, a player under the Ancient Herb - Slayer kills them in one hit, and a mage gets their herbs.<br>
 * Every guardian, machine and brazier that falls has a chance to wake one more Contaminated or Awakened Mucrokian in the fields.
 * @author Altur
 */
internal class MucrokianWar : WorldScript
{
	// NPCs
	private const int MUCROKIAN_FANATIC = 22650;
	private const int MUCROKIAN_ASCETIC = 22651;
	private const int MUCROKIAN_SAVIOR = 22652;
	private const int MUCROKIAN_PREACHER = 22653;
	private const int CONTAMINATED_MUCROKIAN = 22654;
	private const int AWAKENED_MUCROKIAN = 22655;
	private const int SUPPRESSOR = 22656;
	private const int EXTERMINATOR = 22657;
	private const int SENTINEL_WATERSPIRIT = 22658;
	private const int GUARDIAN_WATERSPIRIT = 22659;
	private const int WASTE_LANDFILL_MACHINE = 18805;
	private const int BRAZIER_OF_PURITY = 18806;
	private static readonly int[] MUCROKIANS = new int[] {
		MUCROKIAN_FANATIC,
		MUCROKIAN_ASCETIC,
		MUCROKIAN_SAVIOR,
		MUCROKIAN_PREACHER,
		CONTAMINATED_MUCROKIAN,
		AWAKENED_MUCROKIAN,
	};
	private static readonly int[] GUARDIANS = new int[] {
		SUPPRESSOR,
		EXTERMINATOR,
		SENTINEL_WATERSPIRIT,
		GUARDIAN_WATERSPIRIT,
	};
	private static readonly int[] OBJECTS = new int[] {
		WASTE_LANDFILL_MACHINE,
		BRAZIER_OF_PURITY,
	};

	// Skills
	private static readonly SkillHolder SWAMPS_WISH = new SkillHolder(6141, 1);
	private static readonly SkillHolder BOG_STRIDE_1 = new SkillHolder(6140, 1);
	private static readonly SkillHolder BOG_STRIDE_2 = new SkillHolder(6140, 2);
	private static readonly SkillHolder BOG_STRIDE_3 = new SkillHolder(6140, 3);
	private const int ANCIENT_HERB_SLAYER = 2900;

	// Items
	private const int HERB_OF_MANA = 8603;
	private const int GREATER_HERB_OF_MANA = 8604;
	private const int SUPERIOR_HERB_OF_MANA = 8605;
	private const int HERB_OF_THE_MYSTIC = 8613;

	// Misc
	private const string EVENT_GROUP = "innadril03_2223_murc01m1"; // The retail event maker, over both fields.
	private const int EVENT_CAP = 150; // Of each kind.
	private const int MUCROKIAN_SIGNAL_PERIOD = 30000;
	private const int OBJECT_SIGNAL_PERIOD = 60000;
	private const int SIGNAL_RANGE = 300;
	private const int CALL_RANGE = 500;
	private const int REACTION_ROLL = 3; // One in three answers a signal or a call.
	private const int ROLL = 100;
	private const int GUARDIAN_EVENT_ROLL = 33;
	private const int OBJECT_EVENT_ROLL = 50;
	private const int HERB_OF_MANA_ROLL = 20;
	private const int GREATER_HERB_OF_MANA_ROLL = 10;
	private const int SUPERIOR_HERB_OF_MANA_ROLL = 5;
	private const int HERB_OF_THE_MYSTIC_ROLL = 2;
	private const int OBJECT_HERB_ROLL = 33;
	private const int SLAYER_LEVEL_GAP = 5;
	private const int WEAKNESS_CAP = 30;
	private const int CRIPPLE_ROLL = 120;
	private const int WOUND_ROLL = 85;
	private const double CRIPPLED_HP = 0.1;
	private const double WOUNDED_HP = 0.5;

	/**
	 * Private constructor for the {@code MucrokianWar} class.<br>
	 * This constructor initializes the script by registering the NPC triggers of the two fields.<br>
	 */
	private MucrokianWar()
	{
		addSpawnId(MUCROKIANS);
		addSpawnId(OBJECTS);
		addAttackId(MUCROKIANS);
		addAttackId(GUARDIANS);
		addAttackId(OBJECTS);
		addKillId(MUCROKIANS);
		addKillId(GUARDIANS);
		addKillId(OBJECTS);
	}

	/**
	 * The signals: a Mucrokian draws the guardians around it, a machine or a brazier draws the Mucrokians around it.
	 * @param event the event name
	 * @param npc the npc that signals
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc != null) && !npc.isDead())
		{
			if (@event.equals("MUCROKIAN_SIGNAL"))
			{
				callOn(npc, GUARDIANS, SIGNAL_RANGE, npc);
			}
			else if (@event.equals("OBJECT_SIGNAL"))
			{
				callOn(npc, MUCROKIANS, SIGNAL_RANGE, npc);
			}
		}
	}

	/**
	 * The Mucrokians start their signal, the two woken kinds cast their own burden, and the machines and braziers stand still and start theirs.
	 * @param npc The {@code Npc} that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		int id = npc.getId();
		if (isOneOf(id, OBJECTS))
		{
			npc.disableCoreAI(true);
			startScriptTimer("OBJECT_SIGNAL", OBJECT_SIGNAL_PERIOD, npc, true);
			return;
		}

		if (id == CONTAMINATED_MUCROKIAN)
		{
			SkillCaster.triggerCast(npc, npc, SWAMPS_WISH.getSkill());
		}
		else if (id == AWAKENED_MUCROKIAN)
		{
			SkillCaster.triggerCast(npc, npc, BOG_STRIDE_1.getSkill());
		}

		startScriptTimer("MUCROKIAN_SIGNAL", MUCROKIAN_SIGNAL_PERIOD, npc, true);
	}

	/**
	 * A hit on a machine or a brazier calls its guardians, a hit on a Mucrokian calls the Awakened ones, the Slayer herb kills, and the first magic of a player can cripple.
	 * @param npc the npc that was hit
	 * @param attacker the player performing the attack
	 * @param damage the amount of damage dealt
	 * @param isSummon whether the attack comes from a summon
	 * @param skill the skill used to perform the attack
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		int id = npc.getId();
		NpcVariables variables = npc.getVariables();
		if (isOneOf(id, OBJECTS))
		{
			if (Rnd.get(REACTION_ROLL) == 0)
			{
				if (variables.getInt("ALERTED", 0) == 0)
				{
					variables.set("ALERTED", 1);
					npc.broadcastSay(ChatType.NPC_GENERAL, (id == WASTE_LANDFILL_MACHINE) ? NpcStringId.ALERT_ALERT_DAMAGE_DETECTION_RECOGNIZED_COUNTERMEASURES_ENABLED : NpcStringId.THE_PURIFICATION_FIELD_IS_BEING_ATTACKED_GUARDIAN_SPIRITS_PROTECT_THE_MAGIC_FORCE);
				}

				callOn(npc, GUARDIANS, CALL_RANGE, attacker);
			}
			return;
		}

		if (isOneOf(id, MUCROKIANS) && (id != AWAKENED_MUCROKIAN))
		{
			callOn(npc, new int[] {
				AWAKENED_MUCROKIAN
			}, CALL_RANGE, attacker);
		}

		// The Ancient Herb - Slayer strikes the family down in one hit.
		if (((npc.getLevel() - attacker.getLevel()) <= SLAYER_LEVEL_GAP) && attacker.isAffectedBySkill(ANCIENT_HERB_SLAYER))
		{
			npc.doDie(attacker);
			return;
		}

		// The first player hit decides the weakness of the family to magic, once in its life; the woken kinds are immune.
		if ((variables.getInt("MAGIC_CHECKED", 0) == 1) || (id == CONTAMINATED_MUCROKIAN) || (id == AWAKENED_MUCROKIAN))
		{
			return;
		}

		variables.set("MAGIC_CHECKED", 1);
		if (isSummon || (skill == null) || !skill.isMagic())
		{
			return;
		}

		int roll = Rnd.get(ROLL) + weakness(npc, attacker, skill);
		if (roll >= CRIPPLE_ROLL)
		{
			npc.broadcastSay(ChatType.NPC_SHOUT, isOneOf(id, GUARDIANS) ? ((id == SUPPRESSOR) || (id == EXTERMINATOR) ? NpcStringId.DRIVE_DEVICE_ENTIRE_DESTRUCTION_MOVING_SUSPENSION : NpcStringId.AH_AH_FROM_THE_MAGIC_FORCE_NO_MORE_I_WILL_BE_FREED) : NpcStringId.PEUNGLUI_MUGLANEP_NAIA_WAGANAGEL_PEUTAGUN);
			SkillCaster.triggerCast(npc, npc, BOG_STRIDE_3.getSkill());
			npc.setCurrentHp(npc.getCurrentHp() * CRIPPLED_HP);
		}
		else if (roll >= WOUND_ROLL)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, isOneOf(id, GUARDIANS) ? ((id == SUPPRESSOR) || (id == EXTERMINATOR) ? NpcStringId.DRIVE_DEVICE_PARTIAL_DESTRUCTION_IMPULSE_RESULT : NpcStringId.EVEN_THE_MAGIC_FORCE_BINDS_YOU_YOU_WILL_NEVER_BE_FORGIVEN) : NpcStringId.PEUNGLUI_MUGLANEP);
			SkillCaster.triggerCast(npc, npc, BOG_STRIDE_2.getSkill());
			npc.setCurrentHp(npc.getCurrentHp() * WOUNDED_HP);
		}
	}

	/**
	 * A mage gets the herbs of the family and of the machines and braziers.
	 * @param npc the NPC that was killed
	 * @param killer the player who killed the NPC
	 * @param isSummon whether the killer is a summon
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (!killer.isMageClass())
		{
			return;
		}

		if (isOneOf(npc.getId(), OBJECTS))
		{
			if (Rnd.get(ROLL) <= OBJECT_HERB_ROLL)
			{
				npc.dropItem(killer, SUPERIOR_HERB_OF_MANA, 1);
			}
			return;
		}

		// The four herbs roll in a chain, each roll only when the one before it failed.
		if (Rnd.get(ROLL) <= HERB_OF_MANA_ROLL)
		{
			npc.dropItem(killer, HERB_OF_MANA, 1);
		}
		else if (Rnd.get(ROLL) <= GREATER_HERB_OF_MANA_ROLL)
		{
			npc.dropItem(killer, GREATER_HERB_OF_MANA, 1);
		}
		else if (Rnd.get(ROLL) <= SUPERIOR_HERB_OF_MANA_ROLL)
		{
			npc.dropItem(killer, SUPERIOR_HERB_OF_MANA, 1);
		}
		else if (Rnd.get(ROLL) <= HERB_OF_THE_MYSTIC_ROLL)
		{
			npc.dropItem(killer, HERB_OF_THE_MYSTIC, 1);
		}
	}

	/**
	 * Whoever kills a guardian, a machine or a brazier may wake one more Mucrokian in the fields, and a Mucrokian that destroys a machine or a brazier walks home.
	 * @param event the death
	 */
	[RegisterEvent(EventType.ON_CREATURE_DEATH)]
	[RegisterType(ListenerRegisterType.NPC)]
	[Id(

		SUPPRESSOR,
		EXTERMINATOR,
		SENTINEL_WATERSPIRIT,
		GUARDIAN_WATERSPIRIT,
		WASTE_LANDFILL_MACHINE,
		BRAZIER_OF_PURITY
	)]
	public void onCreatureKill(OnCreatureDeath @event)
	{
		int id = @event.getTarget().asNpc().getId();
		bool @object = isOneOf(id, OBJECTS);
		Creature attacker = @event.getAttacker();
		if (@object && (attacker != null) && attacker.isMonster() && isOneOf(attacker.asNpc().getId(), MUCROKIANS) && (attacker.asNpc().getSpawn() != null))
		{
			attacker.getAI().setIntentionMoveTo(attacker.asNpc().getSpawn().getLocation());
		}

		if (Rnd.get(ROLL) <= (@object ? OBJECT_EVENT_ROLL : GUARDIAN_EVENT_ROLL))
		{
			// The machines of the Field of Silence wake an Awakened Mucrokian, the braziers of the Field of Whispers a Contaminated one.
			wakeMucrokian(((id == SUPPRESSOR) || (id == EXTERMINATOR) || (id == WASTE_LANDFILL_MACHINE)) ? AWAKENED_MUCROKIAN : CONTAMINATED_MUCROKIAN);
		}
	}

	/**
	 * Every npc of the given kinds around the caller answers one time in three, with its line, and goes for the target.
	 * @param caller the npc that signals or calls
	 * @param kinds the ids that answer
	 * @param range the radius of the signal
	 * @param target who they go for
	 */
	private void callOn(Npc caller, int[] kinds, int range, Creature target)
	{
		foreach (Npc monster in Each(World.getVisibleObjectsInRange<Npc>(caller, Kind.Monster, range)))
		{
			int id = monster.getId();
			if (monster.isDead() || !isOneOf(id, kinds) || (Rnd.get(REACTION_ROLL) != 0))
			{
				continue;
			}

			monster.broadcastSay(ChatType.NPC_GENERAL, answerOf(id));
			addAttackDesire(monster, target);
		}
	}

	private NpcStringId answerOf(int id)
	{
		switch (id)
		{
			case SUPPRESSOR:
			{
				return NpcStringId.TARGET_RECOGNITION_ACHIEVED_ATTACK_SEQUENCE_COMMENCING;
			}
			case EXTERMINATOR:
			{
				return NpcStringId.TARGET_THREAT_LEVEL_LAUNCHING_STRONGEST_COUNTERMEASURE;
			}
			case SENTINEL_WATERSPIRIT:
			{
				return NpcStringId.PROTECT_THE_BRAZIERS_OF_PURITY_AT_ALL_COSTS;
			}
			case GUARDIAN_WATERSPIRIT:
			{
				return NpcStringId.DEFEND_OUR_DOMAIN_EVEN_AT_RISK_OF_YOUR_OWN_LIFE;
			}
			default:
			{
				return NpcStringId.NAIA_WAGANAGEL_PEUTAGUN;
			}
		}
	}

	/**
	 * The retail score of a magic hit: the level gap, the health left, the distance and the mana of the spell, each worth up to fifteen points, capped at thirty either way.
	 * @param npc the npc hit
	 * @param attacker the caster
	 * @param skill the spell
	 * @return the score to add to a roll of a hundred
	 */
	private int weakness(Npc npc, Player attacker, Skill skill)
	{
		int score = (npc.getLevel() - attacker.getLevel()) * 5;
		double health = npc.getCurrentHp() / npc.getMaxHp();
		if (health >= 0.9)
		{
			score += 15;
		}
		else if (health >= 0.8)
		{
			score += 10;
		}
		else if (health >= 0.7)
		{
			score += 5;
		}
		else if (health >= 0.6)
		{
			score -= 5;
		}
		else if (health >= 0.5)
		{
			score -= 10;
		}
		else
		{
			score -= 15;
		}

		double distance = npc.calculateDistance2D(attacker);
		if (distance > 600)
		{
			score -= 15;
		}
		else if (distance > 500)
		{
			score -= 10;
		}
		else if (distance > 400)
		{
			score -= 5;
		}
		else if (distance > 300)
		{
			score += 5;
		}
		else if (distance > 200)
		{
			score += 10;
		}
		else
		{
			score += 15;
		}

		int mana = skill.getMpConsume();
		if (mana > 125)
		{
			score += 15;
		}
		else if (mana > 100)
		{
			score += 10;
		}
		else if (mana > 75)
		{
			score += 5;
		}
		else if (mana > 50)
		{
			score -= 5;
		}
		else if (mana > 25)
		{
			score -= 10;
		}
		else
		{
			score -= 15;
		}

		return JMath.max(-WEAKNESS_CAP, JMath.min(WEAKNESS_CAP, score));
	}

	/**
	 * Wakes one more Mucrokian of the given kind in the fields, while fewer than the cap are alive.
	 * @param id the kind
	 */
	private void wakeMucrokian(int id)
	{
		SpawnGroup group = SpawnData.getInstance().getSpawnGroupByName(EVENT_GROUP);
		if (group == null)
		{
			return;
		}

		foreach (NpcSpawnTemplate entry in Each(group.getSpawnsById(id)))
		{
			int alive = 0;
			foreach (Npc spawned in Each(entry.getSpawnedNpcs()))
			{
				if (!spawned.isDead())
				{
					alive++;
				}
			}

			if (alive < EVENT_CAP)
			{
				entry.spawnOne(null);
			}
			return;
		}
	}

	private bool isOneOf(int id, int[] ids)
	{
		foreach (int candidate in Each(ids))
		{
			if (candidate == id)
			{
				return true;
			}
		}

		return false;
	}

	/**
	 * Main entry point for the MucrokianWar script.
	 * @param args Command line arguments (unused).
	 */

}
