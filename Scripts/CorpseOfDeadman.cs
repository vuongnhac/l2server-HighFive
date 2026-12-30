#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CorpseOfDeadman : NpcScript
{
	private const int CORPSE_OF_DEADMAN = 18119;
	
	
	public CorpseOfDeadman()
	{
		addSpawnId(CORPSE_OF_DEADMAN);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.disableCoreAI(true);
		npc.doDie(null);
	}
	
	
	
}
