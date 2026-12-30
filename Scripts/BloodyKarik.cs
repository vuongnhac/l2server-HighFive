#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BloodyKarik : NpcScript
{
	
	private static readonly int[] BLOODY_MOBS =
	{
		22854, 
		22855, 
		22856 
	};
	
	
	private const int SPAWN_COUNT = 5;
	private const int SPAWN_CHANCE = 10; 
	
	
	private BloodyKarik()
	{
		addKillId(BLOODY_MOBS);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int valBloodyKarik = npc.getScriptValue();
		if (valBloodyKarik >= 1)
		{
			return;
		}
		
		if (getRandom(100) >= SPAWN_CHANCE)
		{
			return;
		}
		
		int spawnCount = SPAWN_COUNT;
		for (int i = 0; i < spawnCount; i++)
		{
			Npc spawn = addSpawn(npc.getId(), npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
			spawn.setScriptValue(valBloodyKarik + 1);
			addAttackDesire(spawn, killer);
		}
	}
	
	
	
}
