#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the NPC {@code Crimson Hatu Otis} in the Kamaloka (33) area.<br>
 * It handles the specific actions and logic for this mob using the {@code Script} system.
 * @author Gladicek
 */
internal class CrimsonHatuOtis : WorldScript
{
	// Npc
	private const int CRIMSON_HATU_OTIS = 18558;

	// Skills
	private static readonly SkillHolder BOSS_SPINING_SLASH = new SkillHolder(4737, 1);
	private static readonly SkillHolder BOSS_HASTE = new SkillHolder(4175, 1);

	/**
	 * Private constructor for the {@code CrimsonHatuOtis} class.<br>
	 * This constructor initializes the required attack and kill IDs.<br>
	 * It prevents other classes from creating new instances of this script.
	 */
	private CrimsonHatuOtis()
	{
		addAttackId(CRIMSON_HATU_OTIS);
		addKillId(CRIMSON_HATU_OTIS);
	}

	/**
	 * Handles specific events for the Crimson Hatu Otis NPC.<br>
	 * It processes skill usage and buff logic based on the event type.
	 * @param event The name of the timer event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "SKILL":
			{
				if (npc.isDead())
				{
					cancelScriptTimer("SKILL", npc);
					return;
				}

				npc.setTarget(player);
				npc.doCast(BOSS_SPINING_SLASH.getSkill());
				startScriptTimer("SKILL", 60000, npc);
				break;
			}
			case "BUFF":
			{
				if (npc.isScriptValue(2))
				{
					npc.setTarget(npc);
					npc.doCast(BOSS_HASTE.getSkill());
				}
				break;
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method manages specific script values and quest timers based on health.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Indicates if the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(0))
		{
			npc.setScriptValue(1);
			startScriptTimer("SKILL", 5000, npc);
		}
		else if (npc.isScriptValue(1) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.3)))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.I_VE_HAD_IT_UP_TO_HERE_WITH_YOU_I_LL_TAKE_CARE_OF_YOU);
			npc.setScriptValue(2);
			startScriptTimer("BUFF", 1000, npc);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is killed by a {@code Player}.<br>
	 * This method cancels specific quest timers for the target.
	 * @param npc The {@code Npc} that was defeated.
	 * @param player The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill occurred on a summon.
	 */
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		cancelScriptTimer("SKILL", npc);
		cancelScriptTimer("BUFF", npc);
	}

	/**
	 * This is the entry point for the {@code CrimsonHatuOtis} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
