#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DragonGuards : NpcScript
{
	
	private const int DRAGON_GUARD = 22852;
	private const int DRAGON_MAGE = 22853;
	private static readonly HashSet<int> DRAGON_GUARDS = new HashSet<int>{DRAGON_GUARD, DRAGON_MAGE};
	
	
	private DragonGuards()
	{
		addAttackId(DRAGON_GUARDS);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}
		
		List<Npc> nearbyGroup = npc.Nearby(600, true);
		foreach (Npc monster in nearbyGroup)
		{
			if ((DRAGON_GUARDS.Contains(monster.getId())) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}
	
	
	
}
