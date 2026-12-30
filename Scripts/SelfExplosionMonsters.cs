#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SelfExplosionMonsters : NpcScript
{
	private static readonly int[] NPCS =
	{
		21376, 
		21377, 
		21378, 
		21379, 
		21380, 
		21381, 
		21382, 
		21383, 
		21384, 
		21385, 
		21386, 
		21387, 
		21388, 
		21389, 
		21390, 
		21391, 
		21392, 
		21393, 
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
