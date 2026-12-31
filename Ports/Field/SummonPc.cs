#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This {@code SummonPc} script handles the logic for summoning a player character.<br>
 * It triggers when an {@code Npc} attacks, forcing the target {@code Player} to move toward it.
 * @author Zoey76, Mobius
 */
internal class SummonPc : WorldScript
{
	// NPCs
	private const int PORTA = 20213;
	private const int PERUM = 20221;

	// Skill
	private static readonly SkillHolder SUMMON_PC = new SkillHolder(4161, 1);

	/**
	 * Private constructor for the {@code SummonPc} class.<br>
	 * This constructor initializes the required attack and spell IDs.
	 */
	private SummonPc()
	{
		addAttackId(PORTA, PERUM);
		addSpellFinishedId(PORTA, PERUM);
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked.<br>
	 * This method checks if the {@code npc} should cast a summon skill on the {@code attacker}.<br>
	 * It evaluates distance, mana, health, and random chance before triggering the action.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code npc}.
	 * @param isSummon A boolean flag indicating if the attack is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		int chance = getRandom(100);
		bool attacked = npc.getVariables().getBoolean("attacked", false);
		if ((npc.calculateDistance3D(attacker) > 300) && !attacked)
		{
			if (chance < 50)
			{
				double currentMp = npc.getCurrentMp();
				double currentHp = npc.getCurrentHp();
				bool skillDisabled = npc.isSkillDisabled(SUMMON_PC.getSkill());
				if ((SUMMON_PC.getSkill().getMpConsume() < currentMp) && (SUMMON_PC.getSkill().getHpConsume() < currentHp) && !skillDisabled)
				{
					npc.setTarget(attacker);
					npc.doCast(SUMMON_PC.getSkill());
					npc.getVariables().set("attacked", true);
				}
			}
		}
		else if ((npc.calculateDistance3D(attacker) > 100) && !attacked)
		{
			Npc monster = npc.asAttackable();
			if (monster.getMostHated() != null)
			{
				if ((((monster.getMostHated() == attacker) && (chance < 50)) || (chance < 10)) //
					&& ((SUMMON_PC.getSkill().getMpConsume() < npc.getCurrentMp()) && (SUMMON_PC.getSkill().getHpConsume() < npc.getCurrentHp()) && !npc.isSkillDisabled(SUMMON_PC.getSkill())))
				{
					npc.setTarget(attacker);
					npc.doCast(SUMMON_PC.getSkill());
					npc.getVariables().set("attacked", true);
				}
			}
		}
	}

	/**
	 * This method is called when a spell finishes.<br>
	 * It checks if the {@code skill} used was the summon skill.<br>
	 * If valid, it teleports the {@code player} to the {@code npc}.<br>
	 * It also resets the attack variable on the {@code npc}.
	 * @param npc The NPC that cast the spell.
	 * @param player The player who cast the spell.
	 * @param skill The skill that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if ((skill.getId() == SUMMON_PC.getSkillId()) && !npc.isDead() && npc.getVariables().getBoolean("attacked", false))
		{
			player.teleToLocation(npc);
			npc.getVariables().set("attacked", false);
		}
	}

	/**
	 * This is the entry point for the {@code SummonPc} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
