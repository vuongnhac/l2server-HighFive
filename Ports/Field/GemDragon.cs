#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Gem Dragon} encounter within the {@code DragonValley} area.<br>
 * It covers the power strike it answers with and its reaction to the skills it sees.
 * @author Trevor The Third, Altur
 */
internal class GemDragon : WorldScript
{
	// NPCs
	private const int GEM_DRAGON = 22830;

	// Skills
	private const int GEM_DRAGON_POWER_STRIKE = 6877;

	/**
	 * Private constructor for the {@code GemDragon} class.<br>
	 * This constructor initializes the script by registering the {@code Gem Dragon} NPCs trigger.<br>
	 */
	private GemDragon()
	{
		addAttackId(GEM_DRAGON);
		addSkillSeeId(GEM_DRAGON);
	}

	/**
	 * If the caster is within 600 units, the NPC retaliates with {@code GEM_DRAGON_POWER_STRIKE}.
	 * @param npc the NPC that witnessed the skill; skipped if null, dead, or already casting
	 * @param caster the player who cast the skill
	 * @param skill the skill that was observed; no action taken if null
	 * @param targets the targets affected by the observed skill (unused)
	 * @param isSummon whether the caster is a summon (unused)
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		if (caster == null)
		{
			return;
		}

		if (npc.isCastingNow())
		{
			return;
		}

		if (skill != null)
		{
			if (npc.calculateDistance3D(caster) < 600)
			{
				npc.setTarget(caster);
				npc.doCast(SkillData.getInstance().getSkill(GEM_DRAGON_POWER_STRIKE, 1));
			}
		}
	}

	/**
	 * Called when this NPC is attacked. If the attacker is valid and this NPC is still alive.<br>
	 * Finds all nearby {@code Gem Dragon}s within range and joins them to the fight.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		List<Npc> nearbyGroup = World.getVisibleObjectsInRange<Npc>(npc, Kind.Monster, 800);
		foreach (Npc monster in Each(nearbyGroup))
		{
			if ((monster.getId() == GEM_DRAGON) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}

	/**
	 * This is the main entry point for the {@code GemDragon} class.<br>
	 * It initializes a new instance of the {@code GemDragon} script.
	 * @param args Command line arguments passed to the application.
	 */

}
