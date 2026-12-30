#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Drakos : NpcScript
{
	
	private const int DRAKOS = 22815;
	private const int DRAKOS_WARRIOR = 22822;
	private const int DRAKOS_ASSASSIN = 22823;
	private const int DRAKOS_GUARDIAN = 22824;
	private const int DRAKOS_HUNTER = 22862;
	private static readonly HashSet<int> DRAKOS_CLAN = new HashSet<int>{DRAKOS, DRAKOS_WARRIOR, DRAKOS_ASSASSIN, DRAKOS_GUARDIAN, DRAKOS_HUNTER};
	
	
	private Drakos()
	{
		addCreatureSeeId(DRAKOS_CLAN);
		addAttackId(DRAKOS);
		addAttackId(DRAKOS_CLAN);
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
			if ((DRAKOS_CLAN.Contains(monster.getId())) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}
	
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (!creature.isPlayable())
		{
			return;
		}
		
		if (npc.calculateDistance3D(creature) < 300)
		{
			addAttackDesire(npc, creature.asPlayable());
		}
	}
	
	
	
}
