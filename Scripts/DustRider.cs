#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DustRider : NpcScript
{
	private const int DUST_RIDER = 25719;
	
	
	private static readonly SkillHolder NPC_HASTE_LEVEL_3 = new SkillHolder(6914, 3);
	
	
	private const string CAST_FLAG = "CAST_FLAG";
	
	
	private const int MAX_CHASE_DIST = 2500;
	private const double MIN_HP_PERCENTAGE = 0.30;
	
	
	public DustRider()
	{
		addAttackId(DUST_RIDER);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}
		
		if (!npc.getVariables().getBoolean(CAST_FLAG, false) && (npc.getCurrentHp() < (npc.getMaxHp() * MIN_HP_PERCENTAGE)))
		{
			npc.getVariables().set(CAST_FLAG, true);
			addSkillCastDesire(npc, npc, NPC_HASTE_LEVEL_3, 99999);
		}
	}
	
	
	
}
