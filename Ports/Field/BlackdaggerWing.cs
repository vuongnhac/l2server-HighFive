#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code BlackdaggerWing} mob.<br>
 * It handles how this specific entity interacts with players and other creatures in the game world.
 * @author Zoey76
 * @since 2.6.0.0
 */
internal class BlackdaggerWing : WorldScript
{
	// NPCs
	private const int BLACKDAGGER_WING = 25721;

	// Skills
	private static readonly SkillHolder POWER_STRIKE = new SkillHolder(6833, 1);
	private static readonly SkillHolder RANGE_MAGIC_ATTACK = new SkillHolder(6834, 1);

	// Variables
	private const string MID_HP_FLAG = "MID_HP_FLAG";
	private const string POWER_STRIKE_CAST_COUNT = "POWER_STRIKE_CAST_COUNT";

	// Timers
	private const string DAMAGE_TIMER = "DAMAGE_TIMER";

	// Misc
	private const int MAX_CHASE_DIST = 2500;
	private const double MID_HP_PERCENTAGE = 0.50;

	/**
	 * Initializes a new instance of the {@code BlackdaggerWing} class.<br>
	 * This constructor registers the necessary event IDs for the script.<br>
	 * It prepares the AI to handle attacks, spells, and vision events.
	 */
	public BlackdaggerWing()
	{
		addAttackId(BLACKDAGGER_WING);
		addSpellFinishedId(BLACKDAGGER_WING);
		addCreatureSeeId(BLACKDAGGER_WING);
	}

	/**
	 * Handles specific events for the {@code BlackdaggerWing} script.<br>
	 * It checks if the {@code event} matches a timer and updates the NPC behavior.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} involved in the interaction.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (DAMAGE_TIMER.equals(@event))
		{
			npc.getAI().setIntentionAttack(player);
			startScriptTimer(DAMAGE_TIMER, 30000, npc, player);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method checks if the {@code Npc} needs to teleport back to its spawn point.<br>
	 * It also manages special behavior when the {@code Npc} health drops below a certain threshold.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}

		if ((npc.getCurrentHp() < (npc.getMaxHp() * MID_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(MID_HP_FLAG, false))
		{
			npc.getVariables().set(MID_HP_FLAG, true);
			startScriptTimer(DAMAGE_TIMER, 10000, npc, attacker);
		}
	}

	/**
	 * This method is called when an {@code Npc} sees a {@code Creature}.<br>
	 * It handles specific logic for attacking targets based on health flags.<br>
	 * The NPC may prioritize casting skills on different targets.
	 * @param npc The {@code Npc} that spotted the creature.
	 * @param creature The {@code Creature} that was seen.
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (npc.getVariables().getBoolean(MID_HP_FLAG, false))
		{
			Creature mostHated = npc.asAttackable().getMostHated();
			if ((mostHated != null) && mostHated.isPlayer() && (mostHated != creature) && (getRandom(5) < 1))
			{
				addSkillCastDesire(npc, creature, RANGE_MAGIC_ATTACK, 99999);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} finishes casting a {@code Skill}.<br>
	 * It tracks the number of times the NPC uses specific skills.<br>
	 * It updates the AI behavior based on the cast count.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who was targeted by the skill.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill.getId() == POWER_STRIKE.getSkillId())
		{
			int castCount = npc.getVariables().getInt(POWER_STRIKE_CAST_COUNT);
			npc.getVariables().set(POWER_STRIKE_CAST_COUNT, castCount + 1);
			if (castCount > 3)
			{
				addSkillCastDesire(npc, player, RANGE_MAGIC_ATTACK, 99999);
				npc.getVariables().set(POWER_STRIKE_CAST_COUNT, 0);
			}
		}
	}

	/**
	 * This is the entry point for the {@code BlackdaggerWing} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
