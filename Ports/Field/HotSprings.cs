#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for NPCs located in hot spring areas.<br>
 * It defines the behaviors and interactions specific to these locations.
 * @author Mobius
 */
internal class HotSprings : WorldScript
{
	// NPCs
	private const int BANDERSNATCHLING = 21314;
	private const int FLAVA = 21316;
	private const int ATROXSPAWN = 21317;
	private const int NEPENTHES = 21319;
	private const int ATROX = 21321;
	private const int BANDERSNATCH = 21322;

	// Skills
	private const int RHEUMATISM = 4551;
	private const int CHOLERA = 4552;
	private const int FLU = 4553;
	private const int MALARIA = 4554;

	// Misc
	private const int DISEASE_CHANCE = 10;

	/**
	 * Private constructor for the {@code HotSprings} class.<br>
	 * This constructor initializes the attack and skill see IDs for specific NPCs.<br>
	 * It prevents other classes from creating new instances of this script.
	 */
	private HotSprings()
	{
		addAttackId(BANDERSNATCHLING, FLAVA, ATROXSPAWN, NEPENTHES, ATROX, BANDERSNATCH);
		addSkillSeeId(BANDERSNATCHLING, FLAVA, ATROXSPAWN, NEPENTHES, ATROX, BANDERSNATCH);
	}

	/**
	 * Handles the logic when an {@code Npc} attacks a {@code Player}.<br>
	 * This method checks for random disease infections based on the NPC type.
	 * @param npc The {@code Npc} performing the attack.
	 * @param attacker The {@code Player} receiving the attack.
	 * @param damage The amount of damage dealt to the player.
	 * @param isSummon Indicates if the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		spreadDisease(npc, attacker);
	}

	/**
	 * Handles the logic when a {@code Skill} is used near an {@code Npc}.<br>
	 * This method checks for random disease infections when the NPC is among the skill targets.
	 * @param npc The {@code Npc} that witnessed the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} object used for the action.
	 * @param targets A {@code List} of {@code WorldObject} entities affected by the skill.
	 * @param isSummon A {@code boolean} indicating if the skill was used by a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (targets.contains(npc))
		{
			spreadDisease(npc, caster);
		}
	}

	/**
	 * Rolls the disease infections for a creature.<br>
	 * Malaria is rolled for every NPC, while the second disease depends on the NPC type.
	 * @param npc The {@code Npc} spreading the disease.
	 * @param creature The {@code Creature} that might be infected.
	 */
	private void spreadDisease(Npc npc, Creature creature)
	{
		if (getRandom(100) < DISEASE_CHANCE)
		{
			tryToInfect(npc, creature, MALARIA);
		}

		if (getRandom(100) < DISEASE_CHANCE)
		{
			switch (npc.getId())
			{
				case BANDERSNATCHLING:
				case ATROX:
				{
					tryToInfect(npc, creature, RHEUMATISM);
					break;
				}
				case FLAVA:
				case NEPENTHES:
				{
					tryToInfect(npc, creature, CHOLERA);
					break;
				}
				case ATROXSPAWN:
				case BANDERSNATCH:
				{
					tryToInfect(npc, creature, FLU);
					break;
				}
			}
		}
	}

	/**
	 * Attempts to apply a disease effect to a target creature.<br>
	 * It checks if the {@code Npc} can cast the skill associated with the {@code diseaseId}.<br>
	 * If successful, the {@code Npc} targets the {@code Creature} and casts the skill.
	 * @param npc The NPC attempting to spread the disease.
	 * @param creature The target creature that might be infected.
	 * @param diseaseId The unique identifier for the disease skill.
	 */
	private void tryToInfect(Npc npc, Creature creature, int diseaseId)
	{
		BuffInfo info = creature.getEffectList().getBuffInfoBySkillId(diseaseId);
		int skillLevel = (info == null) ? 1 : (info.getSkill().getLevel() < 10) ? info.getSkill().getLevel() + 1 : 10;
		Skill skill = SkillData.getInstance().getSkill(diseaseId, skillLevel);
		if ((skill != null) && SkillCaster.checkUseConditions(npc, skill))
		{
			npc.setTarget(creature);
			npc.doCast(skill);
		}
	}

	/**
	 * This is the entry point for the {@code HotSprings} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
