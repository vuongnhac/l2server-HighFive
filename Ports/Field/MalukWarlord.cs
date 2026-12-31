#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Maluk Warlord} encounter within the {@code Antharas Lair} area.<br>
 * @author Trevor The Third
 */
internal class MalukWarlord : WorldScript
{
	// NPC
	private const int MALUK_WARLORD = 22839;

	// Skills
	private const int DEVIL_STRIKE = 6755;
	private const int REVIVAL = 6752;

	// Misc
	private const double TRIGGER_HP_THRESHOLD = 0.10;

	/**
	 * Private constructor for the {@code MalukWarlord} class.<br>
	 * This constructor initializes the script by registering the {@code Maluk Warload} NPC trigger.<br>
	 */
	private MalukWarlord()
	{
		addAttackId(MALUK_WARLORD);
		addAggroRangeEnterId(MALUK_WARLORD);
	}

	/**
	 * Handles the event when a player or summon enters the NPC's aggro range.<br>
	 * If the NPC has a stored playable target within a 3D distance of 200 units,<br>
	 * it immediately casts Devil Strike.
	 * @param npc The {@code Npc} that has been entered by the player.
	 * @param player The {@code Player} who triggered the aggro.
	 * @param isSummon A boolean indicating if the action was a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if ((player == null))
		{
			return;
		}

		if (npc.getCurrentMp() < SkillData.getInstance().getSkill(DEVIL_STRIKE, 1).getMpConsume())
		{
			return;
		}

		if (npc.calculateDistance3D(player) < 200)
		{
			npc.setTarget(player);
			npc.doCast(SkillData.getInstance().getSkill(DEVIL_STRIKE, 1));
		}
	}

	/**
	 * Handles attack events on the NPC, casting the {@code REVIVAL} skill on self,<br>
	 * if HP drops below the trigger threshold and MP is sufficient.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
		{
			return;
		}

		if (npc.getCurrentMp() < SkillData.getInstance().getSkill(REVIVAL, 1).getMpConsume())
		{
			return;
		}
		npc.setTarget(npc);
		npc.doCast(SkillData.getInstance().getSkill(REVIVAL, 1));
	}

	/**
	 * This is the main entry point for the {@code MalukWarlord} class.<br>
	 * It initializes a new instance of the {@code MalukWarlord} script.
	 * @param args Command line arguments passed to the application.
	 */

}
