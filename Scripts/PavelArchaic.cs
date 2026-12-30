#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class PavelArchaic : NpcScript
{
	private const int SAFETY_DEVICE = 18917; 
	private const int PINCER_GOLEM = 22801; 
	private const int PINCER_GOLEM2 = 22802; 
	private const int PINCER_GOLEM3 = 22803; 
	private const int JACKHAMMER_GOLEM = 22804; 
	
	
	private PavelArchaic()
	{
		addKillId(SAFETY_DEVICE, PINCER_GOLEM, JACKHAMMER_GOLEM);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (getRandom(100) < 70)
		{
			int npcX = npc.getX();
			int npcY = npc.getY();
			int npcZ = npc.getZ();
			int npcHeading = npc.getHeading();
			
			Npc golem1 = addSpawn(PINCER_GOLEM2, npcX, npcY, npcZ + 20, npcHeading, false, 0, false);
			addAttackDesire(golem1, killer);
			
			Npc golem2 = addSpawn(PINCER_GOLEM3, npcX, npcY, npcZ + 20, npcHeading, false, 0, false);
			addAttackDesire(golem2, killer);
		}
	}
	
	
	
}
