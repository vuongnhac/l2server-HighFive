#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class NoxiousScorpionSpawn : NpcScript
{
	
	private const int GIANT_NOXIOUS_SCORPION = 22825;
	private const int NOXIOUS_SCORPION = 22826;
	private const int HARD_NOXIOUS_SCORPION = 22861;
	private static readonly HashSet<int> SCORPIONS = new HashSet<int>{GIANT_NOXIOUS_SCORPION, HARD_NOXIOUS_SCORPION, NOXIOUS_SCORPION};
	
	
	private NoxiousScorpionSpawn()
	{
		addAttackId(SCORPIONS);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		List<Npc> nearbyGroup = npc.Nearby(800, true);
		foreach (Npc monster in nearbyGroup)
		{
			if ((SCORPIONS.Contains(monster.getId())) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}
	
	
	
}
