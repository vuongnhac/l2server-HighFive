#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Delu Lizardmen of the Plains of Dion prefer one-on-one fights, like the retail IsVs monsters.<br>
 * They challenge a player within one level of their own on sight, and call the monsters around them for help when another player interrupts their duel.
 * @author Gladicek, Mobius
 */
internal class PlainsOfDion : WorldScript
{
	private static readonly int[] DELU_LIZARDMEN = new int[] {
		21104, // Delu Lizardman Supplier
		21105, // Delu Lizardman Special Agent
		21107, // Delu Lizardman Commander
	};
	private const string TIMER = "DUEL_OVER";
	private static readonly NpcStringId[] CHALLENGE_MSG = new NpcStringId[] {
		NpcStringId.S1_COME_ON_I_LL_TAKE_YOU_ON,
		NpcStringId.S1_I_LL_DEAL_WITH_YOU_MYSELF,
		NpcStringId.S1_THIS_IS_PERSONAL,
		NpcStringId.S1_LEAVE_US_ALONE_THIS_IS_BETWEEN_US,
		NpcStringId.S1_KILLING_YOU_WILL_BE_A_PLEASURE
	};
	private static readonly NpcStringId[] MONSTERS_MSG = new NpcStringId[] {
		NpcStringId.S1_HOW_DARE_YOU_INTERRUPT_OUR_FIGHT_HEY_GUYS_HELP,
		NpcStringId.S1_HEY_WE_RE_HAVING_A_DUEL_HERE,
		NpcStringId.THE_DUEL_IS_OVER_ATTACK,
		NpcStringId.FOUL_KILL_THE_COWARD,
		NpcStringId.HOW_DARE_YOU_INTERRUPT_A_SACRED_DUEL_YOU_MUST_BE_TAUGHT_A_LESSON
	};
	private static readonly NpcStringId[] MONSTERS_ASSIST_MSG = new NpcStringId[] {
		NpcStringId.DIE_YOU_COWARD,
		NpcStringId.WHAT_ARE_YOU_LOOKING_AT_2,
		NpcStringId.KILL_THE_COWARD
	};

	private PlainsOfDion()
	{
		addCreatureSeeId(DELU_LIZARDMEN);
		addAttackId(DELU_LIZARDMEN);
	}

	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals(TIMER) && (npc != null))
		{
			npc.setScriptValue(0);
		}
	}

	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (!creature.isPlayer() || npc.isDead() || (JMath.abs(creature.getLevel() - npc.getLevel()) >= 2))
		{
			return;
		}

		Intention intention = npc.getAI().getIntention();
		if ((intention == Intention.ATTACK) || (intention == Intention.CAST))
		{
			return;
		}

		npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(CHALLENGE_MSG), creature.getName());
		addAttackDesire(npc, creature);
	}

	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		// Only another player hitting a lizardman busy with its opponent interrupts the duel.
		WorldObject opponent = npc.getTarget();
		if (isSummon || (opponent == null) || (opponent == attacker) || !npc.isScriptValue(0))
		{
			return;
		}

		int i = getRandom(5);
		if (i < 2)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, MONSTERS_MSG[i], attacker.getName());
		}
		else
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, MONSTERS_MSG[i]);
		}

		npc.setScriptValue(attacker.getObjectId());
		startScriptTimer(TIMER, 20000, npc);
		World.forEachVisibleObjectInRange<Npc>(npc, Kind.Monster, 600, monster => {
			if (!monster.isDead() && !monster.isRaid() && (monster.getAI().getIntention() != Intention.ATTACK))
			{
				monster.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(MONSTERS_ASSIST_MSG));
				addAttackDesire(monster, attacker);
			}
		});
	}

}
