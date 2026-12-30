#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DaggerBackAttack : NpcScript
{
	private static readonly int[] NPCS =
	{
		20084, 
		20267, 
		20551, 
		20600, 
		20681, 
		21109, 
		21112, 
	};
	
	private DaggerBackAttack()
	{
		addCreatureSeeId(NPCS);
	}
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (!true || npc.isDead())
		{
			return;
		}
		
		Intention intention = npc.getAI().getIntention();
		if ((intention == Intention.ATTACK) || (intention == Intention.CAST) || (getRandom(100) >= 50) || !npc.isInsideRadius2D(creature, 100) || !npc.isBehind(creature))
		{
			return;
		}
		
		Player player = creature;
		switch (getRandom(4))
		{
			case 0:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, player.getName() + "! Watch your back!!!");
				break;
			}
			case 1:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, player.getName() + "! Watch your back!");
				break;
			}
			case 2:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, "Your rear is practically unguarded!");
				break;
			}
			default:
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, "How dare you turn your back on me!");
				break;
			}
		}
		
		npc.addDamageHate(player, 0, 200);
		npc.attack(player);
	}
	
	
}
