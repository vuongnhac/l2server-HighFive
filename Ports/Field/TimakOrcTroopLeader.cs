#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the Timak Orc Troop Leader.<br>
 * It handles the specific actions and logic for this NPC type within the game world.
 * @author Mobius
 */
internal class TimakOrcTroopLeader : WorldScript
{
	private const int TIMAK_ORC_TROOP_LEADER = 20767;
	private static readonly NpcStringId[] ON_ATTACK_MSG = new NpcStringId[] {
		NpcStringId.COME_OUT_YOU_CHILDREN_OF_DARKNESS,
		NpcStringId.SHOW_YOURSELVES,
		NpcStringId.DESTROY_THE_ENEMY_MY_BROTHERS,
		NpcStringId.FORCES_OF_DARKNESS_FOLLOW_ME
	};

	/**
	 * Private constructor for the {@code TimakOrcTroopLeader} class.<br>
	 * This constructor initializes the script and registers the attack ID.<br>
	 * It prevents other classes from creating new instances of this class.
	 */
	private TimakOrcTroopLeader()
	{
		addAttackId(TIMAK_ORC_TROOP_LEADER);
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked.<br>
	 * This method may trigger a minion summon if certain conditions are met.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} who performed the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attack was a summon action.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		// Retail calls the whole troop at once, with the SummonPrivateRate chance per hit, only once per spawn.
		if (!npc.isMonster() || !npc.isScriptValue(0))
		{
			return;
		}

		Npc monster = npc.asMonster();
		if (monster.isTeleporting() || (getRandom(100) >= npc.getTemplate().getParameters().getInt("SummonPrivateRate", 0)))
		{
			return;
		}

		npc.setScriptValue(1);
		npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(ON_ATTACK_MSG));
		foreach (MinionHolder @is in Each(npc.getTemplate().getParameters().getMinionList("Privates")))
		{
			for (int i = 0; i < @is.getCount(); i++)
			{
				addMinion(monster, @is.getId());
			}
		}
	}

	/**
	 * This is the entry point for the {@code TimakOrcTroopLeader} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
