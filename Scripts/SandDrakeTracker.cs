#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SandDrakeTracker : NpcScript
{
	
	private const int SAND_DRAKE_TRACKER = 22833;
	
	
	private const int DECREASE_SPEED = 6757;
	
	
	private const int CAST_DECREASE_SPEED_CHANCE_PERCENT = 20;
	
	
	private SandDrakeTracker()
	{
		addAggroRangeEnterId(SAND_DRAKE_TRACKER);
	}
	
	
	
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (getRandom(100) <= CAST_DECREASE_SPEED_CHANCE_PERCENT)
		{
			npc.doCast(new Skill(DECREASE_SPEED, 1));
		}
	}
	
	
	
}
