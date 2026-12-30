#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class RagnaOrcHero : NpcScript
{
	private const int RAGNA_ORC_HERO = 22693;
	
	
	private RagnaOrcHero()
	{
		addSpawnId(RAGNA_ORC_HERO);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in npc.Minions(getRandom(100) < 70 ? "Privates1" : "Privates2"))
		{
			addMinion(npc, minionHolder.getId());
		}
	}
	
	
	
}
