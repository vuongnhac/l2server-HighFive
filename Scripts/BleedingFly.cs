#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class BleedingFly : NpcScript
{
	
	private const int BLEEDING_FLY = 25720;
	private const int PARASITIC_LEECH = 25734;
	
	
	private const int ACUMEN = 6915;
	
	
	private const int SPAWN_COUNT = 3;
	private const int MIN_ADD_SPAWN = 1;
	private const int MAX_ADD_SPAWN = 3;
	
	
	private BleedingFly()
	{
		addAttackId(BLEEDING_FLY);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		int valBleedingFly = npc.getScriptValue();
		if (valBleedingFly >= 2)
		{
			return;
		}
		
		if (npc.getCurrentHp() >= (npc.getMaxHp() / 2))
		{
			return;
		}
		
		if ((valBleedingFly == 1) && (npc.getCurrentHp() >= (npc.getMaxHp() / 4)))
		{
			return;
		}
		npc.setScriptValue(valBleedingFly + 1);
		
		npc.setTarget(npc);
		npc.doCast(new Skill(ACUMEN, 3));
		int spawnCount = SPAWN_COUNT + getRandom(MIN_ADD_SPAWN, MAX_ADD_SPAWN);
		for (int i = 0; i < spawnCount; i++)
		{
			Npc spawn = addSpawn(PARASITIC_LEECH, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
			addAttackDesire(spawn, attacker);
		}
	}
	
	
	
}
