#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class RagnaOrcCommander : NpcScript
{
	private const int RAGNA_ORC_COMMANDER = 22694;
	
	
	private RagnaOrcCommander()
	{
		addSpawnId(RAGNA_ORC_COMMANDER);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in npc.Minions("Privates1"))
		{
			addMinion(npc, minionHolder.getId());
		}
		
		foreach (MinionHolder minionHolder in npc.Minions(getRandomBoolean() ? "Privates2" : "Privates3"))
		{
			addMinion(npc, minionHolder.getId());
		}
	}
	
	
	
}
