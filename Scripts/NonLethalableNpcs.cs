#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class NonLethalableNpcs : NpcScript
{
	private static readonly int[] NPCS =
	{
		35062, 
		
		35410, 
		35375, 
		35629, 
		35630, 
		35631, 
	};
	
	
	public NonLethalableNpcs()
	{
		addSpawnId(NPCS);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setLethalable(false);
	}
	
	
	
}
