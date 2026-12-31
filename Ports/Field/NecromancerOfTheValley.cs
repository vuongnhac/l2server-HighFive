#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Necromancer of the Valley} encounter within the {@code DragonValley} area.<br>
 * It covers the necromancer itself along with the {@code Exploding Orc Ghost} and {@code Wrathful Orc Ghost} it summons.
 * @author Trevor The Third, Altur
 */
internal class NecromancerOfTheValley : WorldScript
{
	// NPC
	private const int NECROMANCER_OF_THE_VALLEY = 22858;
	private const int EXPLODING_ORC_GHOST = 22818;
	private const int WRATHFUL_ORC_GHOST = 22819;

	// Skills
	private const int SUMMON_SKILL = 6848;
	private const int SELF_DESTRUCTION = 6850;

	// Misc
	private const int ON_ATTACK_SPAWN_CHANCE_PERCENT = 10;
	private const double TRIGGER_HP_THRESHOLD = 0.60;

	/**
	 * Private constructor for the {@code NecromancerOfTheValley} class.<br>
	 * This constructor initializes the script by registering the necromancer and its ghost minions.<br>
	 * It sets up attack, kill, spawn, and spell-finished triggers for these entities.
	 */
	private NecromancerOfTheValley()
	{
		addAttackId(NECROMANCER_OF_THE_VALLEY);
		addSpawnId(EXPLODING_ORC_GHOST);
		addSpellFinishedId(EXPLODING_ORC_GHOST);
	}

	/**
	 * Handles script timer and custom events for spawning ghosts and triggering self-destruction.
	 * <ul>
	 * <li><b>SPAWN_GHOST:</b> Randomly spawns an Exploding or Wrathful Orc Ghost and commands it to attack the target player.</li>
	 * <li><b>SELF_DESTRUCTION:</b> Casts the Self-Destruction skill if the target player is within 250 range; otherwise, restarts the 3-second timer.</li>
	 * </ul>
	 * @param event the event name
	 * @param npc the NPC handling the event
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("SPAWN_GHOST") && (npc != null) && !npc.isDead())
		{
			Creature playable = npc.getVariables().getObject<Creature>("playable");
			if (getRandomBoolean())
			{
				Npc explodingGhost = addSpawn(EXPLODING_ORC_GHOST, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true);
				explodingGhost.getVariables().set("playable", playable);
				addAttackDesire(explodingGhost, playable);
			}
			else
			{
				Npc wrathfulGhost = addSpawn(WRATHFUL_ORC_GHOST, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, false);
				addAttackDesire(wrathfulGhost, playable);
			}
		}
		else if (@event.equals("SELF_DESTRUCTION") && (npc != null) && !npc.isDead())
		{
			Creature playable = npc.getVariables().getObject<Creature>("playable");
			if ((playable != null) && (npc.calculateDistance3D(playable) < 250))
			{
				npc.disableCoreAI(true);
				npc.doCast(SkillData.getInstance().getSkill(SELF_DESTRUCTION, 1));
			}
			else if (playable != null)
			{
				startScriptTimer("SELF_DESTRUCTION", 3000, npc);
			}
		}
	}

	/**
	 * Starts a 3-second timer for self-destruction when the NPC spawns.
	 * @param npc the newly spawned {@code Npc}.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("SELF_DESTRUCTION", 3000, npc);
	}

	/**
	 * Triggers NPC death when the Self-Destruction skill finishes casting.
	 * @param npc the NPC casting the skill.
	 * @param player the player associated with the skill interaction.
	 * @param skill the skill that finished casting.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill == SkillData.getInstance().getSkill(SELF_DESTRUCTION, 1))
		{
			npc.doDie(player);
		}
	}

	/**
	 * Handles the logic when the necromancer is attacked by a {@code Player}.<br>
	 * It triggers a low-chance ghost spawn on every attack.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		// Every hit under the threshold rolls, the necromancer may call more than once.
		if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
		{
			return;
		}

		if (getRandom(100) >= ON_ATTACK_SPAWN_CHANCE_PERCENT)
		{
			return;
		}

		npc.getVariables().set("playable", attacker);
		npc.setTarget(npc);
		npc.doCast(SkillData.getInstance().getSkill(SUMMON_SKILL, 1));
		startScriptTimer("SPAWN_GHOST", 5000, npc);
	}

	/**
	 * This is the main entry point for the {@code NecromancerOfTheValley} class.<br>
	 * It initializes a new instance of the {@code NecromancerOfTheValley} script.
	 * @param args Command line arguments passed to the application.
	 */

}
