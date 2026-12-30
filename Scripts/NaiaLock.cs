#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class NaiaLock : NpcScript
{
	
	private const int LOCK = 18491;
	
	
	public NaiaLock()
	{
		addKillId(LOCK);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.RemoveMinions();
	}
}
