#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class GatekeeperZombie : NpcScript
{
	
	private const int GATEKEEPER_ZOMBIE = 22136;
	
	
	private static readonly int[] PAGAN_PASSES =
	{
		8064, 
		8065, 
		8067, 
	};
	
	private GatekeeperZombie()
	{
		addAggroRangeEnterId(GATEKEEPER_ZOMBIE);
		addAttackId(GATEKEEPER_ZOMBIE);
	}
	
	
	
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (hasPass(player))
		{
			npc.stopHating(player);
			npc.getAI().setIntentionActive();
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (hasPass(attacker))
		{
			npc.stopHating(attacker);
		}
	}
	
	
	private static bool hasPass(Player player)
	{
		foreach (int pass in PAGAN_PASSES)
		{
			if (player.getInventory().getItemByItemId(pass) != null)
			{
				return true;
			}
		}
		
		return false;
	}
	
	
}
