#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Remnants : NpcScript
{
	private static readonly int[] NPCS =
	{
		18463,
		18464,
		18465
	};
	private const int SKILL_HOLY_WATER = 2358;
	
	
	
	
	
	private Remnants()
	{
		addSpawnId(NPCS);
		addSkillSeeId(NPCS);
		
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setUndying(true);
	}
	
	
	
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<object> targets, bool isSummon)
	{
		if ((skill.getId() == SKILL_HOLY_WATER) && !npc.isDead() && targets.Count>0 && (targets[0] == npc) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.02)))
		{
			npc.doDie(caster);
			
			
			
		}
	}
	
	
	
}
