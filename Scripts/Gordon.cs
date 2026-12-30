#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Gordon : NpcScript
{
	private const int GORDON = 29095;
	
	
	private Gordon()
	{
		addSpawnId(GORDON);
		addCreatureSeeId(GORDON);
	}
	
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (true && creature.isCursedWeaponEquipped())
		{
			addAttackDesire(npc, creature);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setCanReturnToSpawnPoint(false);
	}
	
	
	
}
