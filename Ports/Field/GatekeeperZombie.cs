#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the Gatekeeper Zombies at the gate of the Pagan Temple.<br>
 * A visitor carrying one of the three marks walks past them untouched, anyone else is fair game.
 * @author Mobius
 */
internal class GatekeeperZombie : WorldScript
{
	// NPC
	private const int GATEKEEPER_ZOMBIE = 22136;

	// Items
	private static readonly int[] PAGAN_PASSES = new int[] {
		8064, // Visitor's Mark
		8065, // Faded Visitor's Mark
		8067, // Pagan's Mark
	};

	private GatekeeperZombie()
	{
		addAggroRangeEnterId(GATEKEEPER_ZOMBIE);
		addAttackId(GATEKEEPER_ZOMBIE);
	}

	/**
	 * Lets a player with a mark walk by.
	 * @param npc The gatekeeper.
	 * @param player The player who came into range.
	 * @param isSummon Whether the aggro came from a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (hasPass(player))
		{
			npc.asAttackable().stopHating(player);
			npc.getAI().setIntentionActive();
		}
	}

	/**
	 * Drops the hate again when a player with a mark is the one attacking, so the gate stays open to them.
	 * @param npc The gatekeeper.
	 * @param attacker The attacking player.
	 * @param damage The damage dealt.
	 * @param isSummon Whether a summon dealt it.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (hasPass(attacker))
		{
			npc.asAttackable().stopHating(attacker);
		}
	}

	/**
	 * Tells whether a player carries one of the marks that open the gate.
	 * @param player The player to check.
	 * @return {@code true} when the player holds a mark.
	 */
	private bool hasPass(Player player)
	{
		foreach (int pass in Each(PAGAN_PASSES))
		{
			if (player.getInventory().getItemByItemId(pass) != null)
			{
				return true;
			}
		}

		return false;
	}

}
