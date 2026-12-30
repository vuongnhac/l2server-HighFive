#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code Knoriks} within the {@code Lair Of Antharas} area.<br>
 * An unseen {@code Guardian Manager} keeps up to three Knoriks on each of the four courses of the lair: every thirty minutes a course short of its three gets a new one at its start.<br>
 * A Knoriks is born invisible, shows itself with a shout at a random node of its course, runs the course once and leaves after standing still for a minute with nobody to fight.<br>
 * Dragged too far from where it started it goes back there, an archer or a wizard hitting it from afar may get a Dark Wind, and it shakes off stun, sleep, paralysis, petrification, fear and roots.
 * @author Trevor The Third, Altur
 */
internal class Knoriks : WorldScript
{
	// NPCs
	private const int KNORIKS = 22857;
	private const int GUARDIAN_MANAGER = 18968;

	// Skills
	private const int DECREASE_SPEED = 6757;
	private const int DARK_STORM = 6744;
	private const int DARK_WIND = 6743;

	// Misc
	private const int CAST_DECREASE_SPEED_CHANCE_PERCENT = 60;
	private const int CAST_DARK_STORM_CHANCE_PERCENT = 50;
	private const int CAST_DARK_WIND_CHANCE_PERCENT = 10;
	private const int CHASE_RANGE = 3000;
	private const int RANGED_ATTACKER_RANGE = 250;
	private const int MAX_ROAMING_PER_COURSE = 3;
	private const int SPAWN_INTERVAL = 1800000; // 30 minutes.
	private const int FIRST_SPAWN_DELAY = 10000;
	private const int STILL_CHECK_INTERVAL = 60000;
	private static readonly Location[] COURSE_STARTS = new Location[] {
		new Location(140604, 114508, -3720),
		new Location(143820, 110172, -3936),
		new Location(146460, 109809, -3424),
		new Location(145484, 120220, -3912)
	};
	private static readonly int[] COURSE_NODES = new int[] {
		29,
		27,
		27,
		17
	};
	private readonly Set<Npc> ROAMING = new Set<Npc>();
	private static readonly Set<AbnormalType> SHAKEN_OFF = SetOf.of(AbnormalType.STUN, AbnormalType.SLEEP, AbnormalType.PARALYZE, AbnormalType.TURN_STONE, AbnormalType.TURN_FLEE, AbnormalType.ROOT_MAGICALLY, AbnormalType.ROOT_PHYSICALLY);

	/**
	 * Private constructor for the {@code Knoriks} class.<br>
	 * This constructor initializes the script by registering various NPC IDs.<br>
	 * It sets up the manager courses and the aggro, kill and route behaviors of Knoriks.
	 */
	private Knoriks()
	{
		addSpawnId(GUARDIAN_MANAGER);
		addAggroRangeEnterId(KNORIKS);
		addAttackId(KNORIKS);
		addKillId(KNORIKS);
		addNodeArrivedId(KNORIKS);
		addSkillSeeId(KNORIKS);
	}

	/**
	 * Handles the course timers of the manager and the stillness check of a Knoriks.
	 * @param event the event name
	 * @param npc the NPC handling the event
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		if (@event.startsWith("COURSE_"))
		{
			// A course short of its three Knoriks gets a new one at its start, the walker starts the course by itself.
			int course = JInteger.parseInt(@event.substring(7));
			if (countRoaming(course) < MAX_ROAMING_PER_COURSE)
			{
				Npc knoriks = addSpawn(KNORIKS, COURSE_STARTS[course - 1], false, 0);
				NpcVariables variables = knoriks.getVariables();
				variables.set("COURSE", course);
				variables.set("REVEAL_NODE", getRandom(COURSE_NODES[course - 1] - 1) + 1);
				variables.set("STILL_X", knoriks.getX());
				variables.set("STILL_Y", knoriks.getY());

				// Unseen and harmless until its reveal node.
				knoriks.setInvisible(true);
				knoriks.disableCoreAI(true);
				ROAMING.add(knoriks);
				startScriptTimer("STILL_CHECK", STILL_CHECK_INTERVAL, knoriks);
			}

			startScriptTimer(@event, SPAWN_INTERVAL, npc);
		}
		else if (@event.equals("STILL_CHECK"))
		{
			// A Knoriks that stood on the same spot for a minute with nobody to fight leaves and frees its course.
			NpcVariables variables = npc.getVariables();
			if (!npc.isInCombat() && (variables.getInt("STILL_X") == npc.getX()) && (variables.getInt("STILL_Y") == npc.getY()))
			{
				ROAMING.remove(npc);
				npc.deleteMe();
			}
			else
			{
				variables.set("STILL_X", npc.getX());
				variables.set("STILL_Y", npc.getY());
				startScriptTimer("STILL_CHECK", STILL_CHECK_INTERVAL, npc);
			}
		}
	}

	/**
	 * This method is called when a player enters the aggro range of an {@code Npc}.<br>
	 * Has a chance to cast a decrease speed skill on the intruder once the Knoriks has shown itself.
	 * @param npc The {@code Npc} that has been entered by the player.
	 * @param player The {@code Player} who triggered the aggro.
	 * @param isSummon A boolean indicating if the action was a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (npc.isInvisible())
		{
			return;
		}

		if (getRandom(100) <= CAST_DECREASE_SPEED_CHANCE_PERCENT)
		{
			npc.doCast(SkillData.getInstance().getSkill(DECREASE_SPEED, 1));
		}
	}

	/**
	 * When the NPC is attacked, goes back to where it started if it was dragged too far, may cast a dark wind on an archer or a wizard hitting from afar, and has a chance to cast a dark storm skill on the attacker.<br>
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if ((spawn != null) && (npc.calculateDistance2D(spawn) > CHASE_RANGE))
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}

		if ((npc.calculateDistance2D(attacker) > RANGED_ATTACKER_RANGE) && (attacker.isInCategory(CategoryType.ARCHER_GROUP) || attacker.isInCategory(CategoryType.WIZARD_GROUP)) && (getRandom(100) < CAST_DARK_WIND_CHANCE_PERCENT))
		{
			npc.setTarget(attacker);
			npc.doCast(SkillData.getInstance().getSkill(DARK_WIND, 1));
			return;
		}

		int valKnoriks = npc.getScriptValue();
		if (valKnoriks >= 1)
		{
			return;
		}

		if (getRandom(100) > CAST_DARK_STORM_CHANCE_PERCENT)
		{
			return;
		}

		npc.setScriptValue(valKnoriks + 1);
		npc.setTarget(attacker);
		npc.doCast(SkillData.getInstance().getSkill(DARK_STORM, 1));
	}

	/**
	 * Frees the course of a killed Knoriks.
	 * @param npc the killed Knoriks
	 * @param killer the killer
	 * @param isSummon whether the killer is a summon
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		ROAMING.remove(npc);
	}

	/**
	 * Shakes off the stun, sleep, paralysis, petrification, fear or root that a player just landed on it.
	 * @param npc the Knoriks that saw the skill
	 * @param caster the player who cast it
	 * @param skill the skill
	 * @param targets the targets of the skill
	 * @param isSummon whether a summon cast it
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (targets.contains(npc))
		{
			npc.getEffectList().stopEffects(info => SHAKEN_OFF.contains(info.getSkill().getAbnormalType()), true, true);
		}
	}

	/**
	 * Counts the arrived nodes of a Knoriks and reveals it with a shout at the node rolled for it.
	 * @param npc the Knoriks that arrived at a node
	 */
	public override void onNodeArrived(Npc npc)
	{
		NpcVariables variables = npc.getVariables();
		int node = variables.getInt("NODE") + 1;
		variables.set("NODE", node);
		if (npc.isInvisible() && (node == variables.getInt("REVEAL_NODE")))
		{
			npc.setInvisible(false);
			npc.disableCoreAI(false);
			npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.WHO_S_THERE_IF_YOU_DISTURB_THE_TEMPER_OF_THE_GREAT_LAND_DRAGON_ANTHARAS_I_WILL_NEVER_FORGIVE_YOU);
		}
	}

	/**
	 * Hides the manager and starts its four course timers within the first ten seconds.
	 * @param npc the newly spawned manager
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setInvisible(true);
		for (int course = 1; course <= COURSE_STARTS.Length; course++)
		{
			startScriptTimer("COURSE_" + course, getRandom(FIRST_SPAWN_DELAY), npc);
		}
	}

	/**
	 * Counts the living Knoriks of a course, dropping the ones that left the world.
	 * @param course the course number, one to four
	 * @return the number of Knoriks roaming that course
	 */
	private int countRoaming(int course)
	{
		int count = 0;
		foreach (Npc knoriks in Each(ROAMING))
		{
			if (knoriks.isDead() || !knoriks.isSpawned())
			{
				ROAMING.remove(knoriks);
			}
			else if (knoriks.getVariables().getInt("COURSE") == course)
			{
				count++;
			}
		}

		return count;
	}

	/**
	 * This is the entry point for the {@code Knoriks} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
