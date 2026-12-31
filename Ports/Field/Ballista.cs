#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Ballista} entity.<br>
 * It defines the behaviors and actions performed by this specific NPC script.
 * @author St3eT
 */
internal class Ballista : WorldScript
{
	// NPCs
	private static readonly int[] BALLISTA = new int[] {
		35685, // Shanty Fortress
		35723, // Southern Fortress
		35754, // Hive Fortress
		35792, // Valley Fortress
		35823, // Ivory Fortress
		35854, // Narsell Fortress
		35892, // Bayou Fortress
		35923, // White Sands Fortress
		35961, // Borderland Fortress
		35999, // Swamp Fortress
		36030, // Archaic Fortress
		36068, // Floran Fortress
		36106, // Cloud Mountain)
		36137, // Tanor Fortress
		36168, // Dragonspine Fortress
		36206, // Antharas's Fortress
		36244, // Western Fortress
		36282, // Hunter's Fortress
		36313, // Aaru Fortress
		36351, // Demon Fortress
		36389, // Monastic Fortress
	};

	// Skill
	private static readonly SkillHolder BOMB = new SkillHolder(2342, 1); // Ballista Bomb
	// Misc
	private const int MIN_CLAN_LV = 5;

	/**
	 * Private constructor for the {@code Ballista} class.<br>
	 * This constructor initializes the script by registering necessary IDs.<br>
	 * It adds the {@code BALLISTA} array to both skill and spawn registries.
	 */
	private Ballista()
	{
		addSkillSeeId(BALLISTA);
		addSpawnId(BALLISTA);
	}

	/**
	 * Handles the logic when an {@code Npc} sees a skill being used.<br>
	 * This method checks if the {@code Skill} is a bomb and applies rewards.<br>
	 * It grants clan reputation points to the {@code Player} if requirements are met.
	 * @param npc The {@code Npc} that sees the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} being used.
	 * @param targets A list of {@code WorldObject} targets hit by the skill.
	 * @param isSummon A boolean indicating if the skill is a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if ((skill != null) && (caster.getTarget() == npc) && (getRandom(100) < 40) && (skill == BOMB.getSkill()))
		{
			if (npc.getFort().getSiege().isInProgress() && (caster.getClan() != null) && (caster.getClan().getLevel() >= MIN_CLAN_LV))
			{
				caster.getClan().addReputationScore(FeatureConfig.BALLISTA_POINTS);
				caster.sendPacket(SystemMessageId.THE_BALLISTA_HAS_BEEN_SUCCESSFULLY_DESTROYED_THE_CLAN_S_REPUTATION_WILL_BE_INCREASED);
			}

			npc.doDie(caster);
		}
	}

	/**
	 * This method is called when a new {@code Npc} spawns.<br>
	 * It disables the default core AI for the entity.<br>
	 * It sets the entity to be undying.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.disableCoreAI(true);
		npc.setUndying(true);
	}

	/**
	 * This is the entry point for the {@code Ballista} class.<br>
	 * It initializes a new instance of the {@code Ballista} script.
	 * @param args Command line arguments passed to the program.
	 */

}
