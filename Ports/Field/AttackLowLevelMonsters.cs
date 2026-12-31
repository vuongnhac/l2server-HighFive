#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Monsters with the AttackLowLevel parameter look around while they fight and turn on characters far below their level.<br>
 * Every 7 seconds of combat, a player within 300 range who is more than 15 levels lower becomes their only target.
 * @author Mobius
 */
internal class AttackLowLevelMonsters : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		20621, // Death Wave
		20623, // Plando
		20627, // Maluk Lord
		20812, // Archer of Despair
		20815, // Hound Dog of Hallate
		20817, // Corrupt Sage
		20821, // Erin Ediunce
		20826, // Platinum Tribe Archer
		20828, // Platinum Tribe Shaman
		20830, // Guardian Angel
		20985, // Bound Archer
		21066, // Platinum Guardian Shaman
		21067, // Guardian Archangel
		21070, // Seal Archangel
		21085, // Bloody Sniper
		21086, // Bloody Liviona
		21088, // Bloody Banshee
		21090, // Bloody Guardian
	};
	private const string TIMER = "LOOK_AROUND";

	private AttackLowLevelMonsters()
	{
		addAttackId(NPCS);
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (!@event.equals(TIMER) || (npc == null) || npc.isDead())
		{
			return;
		}

		Intention intention = npc.getAI().getIntention();
		if ((intention != Intention.ATTACK) && (intention != Intention.CAST))
		{
			return;
		}

		foreach (Player nearby in Each(World.getVisibleObjectsInRange<Player>(npc, 300)))
		{
			if (!nearby.isDead() && ((nearby.getLevel() + 15) < npc.getLevel()))
			{
				npc.asAttackable().clearAggroList();
				addAttackDesire(npc, nearby, 700);
				break;
			}
		}

		startScriptTimer(TIMER, 7000, npc);
	}

	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (!hasScriptTimer(TIMER, npc))
		{
			startScriptTimer(TIMER, 7000, npc);
		}
	}

}
