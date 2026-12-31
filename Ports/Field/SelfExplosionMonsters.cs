#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Monsters with the retail SelfExplosion parameter blow themselves up when attacked.<br>
 * Each hit has a 5% chance to try, which then succeeds by 10% minus a tenth of the HP percentage, so weaker monsters explode more often.
 * @author Mobius
 */
internal class SelfExplosionMonsters : WorldScript
{
	private static readonly int[] NPCS = new int[] {
		21376, // Scarlet Stakato Worker
		21377, // Scarlet Stakato Soldier
		21378, // Scarlet Stakato Noble
		21379, // Tepra Scorpion
		21380, // Tepra Scarab
		21381, // Assassin Beetle
		21382, // Mercenary of Destruction
		21383, // Knight of Destruction
		21384, // Necromancer of Destruction
		21385, // Lavastone Golem
		21386, // Magma Golem
		21387, // Arimanes of Destruction
		21388, // Iblis of Destruction
		21389, // Balrog of Destruction
		21390, // Ashuras of Destruction
		21391, // Lavasillisk
		21392, // Blazing Ifrit
		21393, // Magma Drake
	};

	private SelfExplosionMonsters()
	{
		addAttackId(NPCS);
	}

	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (getRandom(100) >= 5)
		{
			return;
		}

		int hpPercent = (int) ((npc.getCurrentHp() / npc.getMaxHp()) * 100);
		if ((10 - (hpPercent / 10)) <= getRandom(100))
		{
			return;
		}

		SkillHolder explosion = npc.getParameters().getSkillHolder("SelfExplosion");
		if (explosion == null)
		{
			return;
		}

		Skill skill = explosion.getSkill();
		if ((npc.getCurrentMp() > skill.getMpConsume()) && (npc.getCurrentHp() > skill.getHpConsume()) && !npc.isSkillDisabled(skill))
		{
			npc.setTarget(npc);
			npc.doCast(skill);
		}
	}

}
