#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class GraveRobbers : NpcScript
{
	private const int GRAVE_ROBBER_SUMMONER = 22678;
	private const int GRAVE_ROBBER_MEGICIAN = 22679;
	
	
	private GraveRobbers()
	{
		addSpawnId(GRAVE_ROBBER_SUMMONER, GRAVE_ROBBER_MEGICIAN);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in npc.Minions("Privates" + getRandom(1, 2)))
		{
			addMinion(npc, minionHolder.getId());
		}
	}
	
	
	
}
