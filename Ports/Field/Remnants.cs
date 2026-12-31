#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for {@code Remnants} entities.<br>
 * It defines their behaviors and interactions within the game world.
 * @author DS
 */
internal class Remnants : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		18463,
		18464,
		18465
	};
	private const int SKILL_HOLY_WATER = 2358;

	// TODO: Find retail strings.
	// private static final String MSG = "The holy water affects Remnants Ghost. You have freed his soul.";
	// private static final String MSG_DEREK = "The holy water affects Derek. You have freed his soul.";
	/**
	 * Private constructor for the {@code Remnants} class.<br>
	 * This constructor initializes the script by registering specific NPC IDs.<br>
	 * It sets up the required spawn and skill detection logic.
	 */
	private Remnants()
	{
		addSpawnId(NPCS);
		addSkillSeeId(NPCS);
		// Do not override onKill for Derek here. Let's make global Hellbound manipulations in Engine where it is possible.
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It sets the mortality of the {@code npc} to {@code false}.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setUndying(true);
	}

	/**
	 * Handles the logic when an {@code Npc} sees a skill used by a {@code Player}.<br>
	 * This method checks if the skill is holy water and applies specific effects.<br>
	 * It triggers death for the {@code Npc} under certain health conditions.
	 * @param npc The {@code Npc} that sees the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} being used.
	 * @param targets A list of {@code WorldObject} targets hit by the skill.
	 * @param isSummon A boolean indicating if the skill is a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if ((skill.getId() == SKILL_HOLY_WATER) && !npc.isDead() && !targets.isEmpty() && (targets.get(0) == npc) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.02)))
		{
			npc.doDie(caster);
			// @formatter:off
			/*if (npc.getNpcId() == DEREK)
			{
				caster.sendMessage(MSG_DEREK);
			}
			else
			{
				caster.sendMessage(MSG);
			}*/
			// @formatter:on
		}
	}

	/**
	 * This is the main entry point for the {@code Remnants} class.<br>
	 * It initializes a new instance of the script to start the program.
	 * @param args Command line arguments passed to the application.
	 */

}
