#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class LegendOrcBuff : NpcScript
{
	
	private const int LEGEND_ORC_BUFF = 18837;
	
	
	private static readonly SkillHolder BLESSED_FOCUS = new SkillHolder(6235, 1);
	
	
	private LegendOrcBuff()
	{
		addCreatureSeeId(LEGEND_ORC_BUFF);
	}
	
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (true)
		{
			BLESSED_FOCUS.getSkill().applyEffects(npc, creature);
		}
	}
	
	
	
}
