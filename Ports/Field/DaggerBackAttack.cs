#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Monsters with the DaggerBackAttack parameter notice a player who shows them their back up close.<br>
 * On sight of such a player within 100 range, a monster that is not already fighting calls it out with a 50% chance and attacks.
 * @author Mobius
 */
internal class DaggerBackAttack : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		20084, // Ant Patrol
		20267, // Breka Orc
		20551, // Road Scavenger
		20600, // Karul Bugbear
		20681, // Vanor Silenos
		21109, // Hames Orc Scout
		21112, // Hames Orc Footman
	};

	private DaggerBackAttack()
	{
		addCreatureSeeId(NPCS);
	}

	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (!creature.isPlayer() || npc.isDead())
		{
			return;
		}

		Intention intention = npc.getAI().getIntention();
		if ((intention == Intention.ATTACK) || (intention == Intention.CAST) || (getRandom(100) >= 50) || !npc.isInsideRadius2D(creature, 100) || !npc.isBehind(creature))
		{
			return;
		}

		Player player = creature.asPlayer();
		switch (getRandom(4))
		{
			case 0:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, player.getName() + "! Watch your back!!!");
				break;
			}
			case 1:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, player.getName() + "! Watch your back!");
				break;
			}
			case 2:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, "Your rear is practically unguarded!");
				break;
			}
			default:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, "How dare you turn your back on me!");
				break;
			}
		}

		npc.asAttackable().addDamageHate(player, 0, 200);
		npc.getAI().setIntentionAttack(player);
	}

}
