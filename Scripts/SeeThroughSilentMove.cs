#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SeeThroughSilentMove : NpcScript
{
	
	private static readonly int[] MONSTERS =
	{
		18001, 18002, 22199, 22215, 22216, 22217, 22327, 22746, 22747, 22748,
		22749, 22750, 22751, 22752, 22753, 22754, 22755, 22756, 22757, 22758,
		22759, 22760, 22761, 22762, 22763, 22764, 22765, 22794, 22795, 22796,
		22797, 22798, 22799, 22800, 22843, 22857, 25725, 25726, 25727, 29009,
		29010, 29011, 29012, 29013
	};
	
	
	
	private SeeThroughSilentMove()
	{
		addSpawnId(MONSTERS);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		if (npc.isAttackable())
		{
			npc.setSeeThroughSilentMove(true);
		}
	}
	
	
	
}
