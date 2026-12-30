#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class RagnaOrcSeer : NpcScript
{
	private const int RAGNA_ORC_SEER = 22697;
	
	
	private RagnaOrcSeer()
	{
		addSpawnId(RAGNA_ORC_SEER);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in npc.Minions("Privates" + getRandom(1, 2)))
		{
			addMinion(npc, minionHolder.getId());
		}
	}
	
	
	
}
