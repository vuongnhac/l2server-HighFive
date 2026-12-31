#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Monsters with the retail SummonPrivateRate parameter may call their privates when they die.<br>
 * The privates appear where the monster fell and attack its killer.
 * @author Mobius
 */
internal class SummonPrivatesOnDeath : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		21652, // Scarlet Stakato Noble
		21653, // Assassin Beetle
		21654, // Necromancer of Destruction
		21655, // Arimanes of Destruction
		21656, // Ashuras of Destruction
		21657, // Magma Drake
	};

	private SummonPrivatesOnDeath()
	{
		addKillId(NPCS);
	}

	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		StatSet parameters = npc.getParameters();
		if (getRandom(100) >= parameters.getInt("SummonPrivateRate", 0))
		{
			return;
		}

		Creature attacker = isSummon && (killer.getSummon() != null) ? killer.getSummon() : killer;
		foreach (MinionHolder privates in Each(parameters.getMinionList("Privates")))
		{
			for (int i = 0; i < privates.getCount(); i++)
			{
				Npc newNpc = addSpawn(privates.getId(), npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), false, 0, true).asAttackable();
				newNpc.setRunning();
				newNpc.addDamageHate(attacker, 0, 500);
				newNpc.getAI().setIntentionAttack(attacker);
			}
		}
	}

}
