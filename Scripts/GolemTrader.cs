#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class GolemTrader : NpcScript
{
	
	private const int GOLEM_TRADER = 13128;
	
	
	private GolemTrader()
	{
		addSpawnId(GOLEM_TRADER);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.scheduleDespawn(180000);
	}
	
	
	
}
