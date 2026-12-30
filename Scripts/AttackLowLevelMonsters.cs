#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class AttackLowLevelMonsters : NpcScript
{
	private static readonly int[] NPCS =
	{
		20621, 
		20623, 
		20627, 
		20812, 
		20815, 
		20817, 
		20821, 
		20826, 
		20828, 
		20830, 
		20985, 
		21066, 
		21067, 
		21070, 
		21085, 
		21086, 
		21088, 
		21090, 
	};
	private const string TIMER = "LOOK_AROUND";
	
	private AttackLowLevelMonsters()
	{
		addAttackId(NPCS);
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals(TIMER) || (npc == null) || npc.isDead())
		{
			return;
		}
		
		Intention intention = npc.getAI().getIntention();
		if ((intention != Intention.ATTACK) && (intention != Intention.CAST))
		{
			return;
		}
		
		foreach (Player nearby in npc.NearbyPlayers(300))
		{
			if (!nearby.isDead() && ((nearby.getLevel() + 15) < npc.getLevel()))
			{
				npc.clearAggroList();
				addAttackDesire(npc, nearby, 700);
				break;
			}
		}
		
		startScriptTimer(TIMER, 7000, npc);
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (!hasScriptTimer(TIMER, npc))
		{
			startScriptTimer(TIMER, 7000, npc);
		}
	}
	
	
}
