#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the artificial intelligence behavior for the {@code EmeraldHorn} mob.<br>
 * This class handles how the creature interacts with players and other entities in the game world.
 * @author Zoey76
 * @since 2.6.0.0
 */
internal class EmeraldHorn : WorldScript
{
	private const int EMERALD_HORN = 25718;

	// Skills
	private static readonly SkillHolder REFLECT_ATTACK = new SkillHolder(6823, 1);
	private static readonly SkillHolder PIERCING_STORM = new SkillHolder(6824, 1);
	private static readonly SkillHolder BLEED_LEVEL_1 = new SkillHolder(6825, 1);
	private static readonly SkillHolder BLEED_LEVEL_2 = new SkillHolder(6825, 2);

	// Variables
	private const string HIGH_DAMAGE_FLAG = "HIGH_DAMAGE_FLAG";
	private const string TOTAL_DAMAGE_COUNT = "TOTAL_DAMAGE_COUNT";
	private const string CAST_FLAG = "CAST_FLAG";

	// Timers
	private const string DAMAGE_TIMER_15S = "DAMAGE_TIMER_15S";

	// Misc
	private const int MAX_CHASE_DIST = 2500;

	/**
	 * Initializes a new instance of the {@code EmeraldHorn} class.<br>
	 * This constructor registers the required attack and spell IDs.
	 */
	public EmeraldHorn()
	{
		addAttackId(EMERALD_HORN);
		addSpellFinishedId(EMERALD_HORN);
	}

	/**
	 * Handles specific events for the {@code EmeraldHorn} AI.<br>
	 * This method processes logic such as skill casting desires based on timers.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (DAMAGE_TIMER_15S.equals(@event))
		{
			if (!npc.getVariables().getBoolean(HIGH_DAMAGE_FLAG, false))
			{
				Creature mostHated = npc.asAttackable().getMostHated();
				if (mostHated != null)
				{
					if (mostHated.isDead())
					{
						npc.asAttackable().stopHating(mostHated);
					}
					else
					{
						addSkillCastDesire(npc, mostHated, PIERCING_STORM, 99999);
					}
				}
			}

			npc.getVariables().set(CAST_FLAG, false);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method checks for distance limits and tracks accumulated damage.<br>
	 * It triggers specific skill desires based on damage thresholds.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt in this instance.
	 * @param isSummon Whether the attack originated from a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}

		if (npc.isAffectedBySkill(REFLECT_ATTACK.getSkillId()) && npc.getVariables().getBoolean(CAST_FLAG, false))
		{
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, npc.getVariables().getInt(TOTAL_DAMAGE_COUNT) + damage);
		}

		if (npc.getVariables().getInt(TOTAL_DAMAGE_COUNT) > 5000)
		{
			addSkillCastDesire(npc, attacker, BLEED_LEVEL_2, 99999);
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, 0);
			npc.getVariables().set(CAST_FLAG, false);
			npc.getVariables().set(HIGH_DAMAGE_FLAG, true);
		}

		if (npc.getVariables().getInt(TOTAL_DAMAGE_COUNT) > 10000)
		{
			addSkillCastDesire(npc, attacker, BLEED_LEVEL_1, 99999);
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, 0);
			npc.getVariables().set(CAST_FLAG, false);
			npc.getVariables().set(HIGH_DAMAGE_FLAG, true);
		}
	}

	/**
	 * This method is called when a spell finishes casting.<br>
	 * It handles specific logic for the {@code EmeraldHorn} AI behavior.<br>
	 * It may reset damage counters and trigger new skills based on random chance.
	 * @param npc The {@code Npc} that cast the skill.
	 * @param player The {@code Player} who was targeted by the skill.
	 * @param skill The {@code Skill} object representing the finished spell.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (getRandom(5) < 1)
		{
			npc.getVariables().set(TOTAL_DAMAGE_COUNT, 0);
			npc.getVariables().set(CAST_FLAG, true);
			addSkillCastDesire(npc, npc, REFLECT_ATTACK, 99999);
			startScriptTimer(DAMAGE_TIMER_15S, 15 * 1000, npc, player);
		}
	}

	/**
	 * This is the entry point for the {@code EmeraldHorn} class.<br>
	 * It initializes a new instance of the {@code EmeraldHorn} script.
	 * @param args Command line arguments passed to the program.
	 */

}
