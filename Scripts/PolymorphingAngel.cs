#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class PolymorphingAngel : NpcScript
{
	private static readonly Dictionary<int,int> ANGELSPAWNS = new();
	static PolymorphingAngel()
 {
		ANGELSPAWNS.Add(20830, 20859);
		ANGELSPAWNS.Add(21067, 21068);
		ANGELSPAWNS.Add(21062, 21063);
		ANGELSPAWNS.Add(20831, 20860);
		ANGELSPAWNS.Add(21070, 21071);
	}
	
	
	private PolymorphingAngel()
	{
		addKillId(ANGELSPAWNS.Keys.ToArray());
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Npc newNpc = addSpawn(ANGELSPAWNS[npc.getId()], npc);
		newNpc.setRunning();
	}
	
	
	
}
