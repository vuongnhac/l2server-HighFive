#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TimakOrcTroopLeader : NpcScript
{
	private const int TIMAK_ORC_TROOP_LEADER = 20767;
	private static readonly NpcStringId[] ON_ATTACK_MSG =
	{
		NpcStringId.COME_OUT_YOU_CHILDREN_OF_DARKNESS,
		NpcStringId.SHOW_YOURSELVES,
		NpcStringId.DESTROY_THE_ENEMY_MY_BROTHERS,
		NpcStringId.FORCES_OF_DARKNESS_FOLLOW_ME
	};
	
	
	private TimakOrcTroopLeader()
	{
		addAttackId(TIMAK_ORC_TROOP_LEADER);
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		
		if (!npc.isMonster() || !npc.isScriptValue(0))
		{
			return;
		}
		
		Npc monster = npc;
		if (monster.Removed || (getRandom(100) >= npc.Body.T.Parameters.getInt("SummonPrivateRate", 0)))
		{
			return;
		}
		
		npc.setScriptValue(1);
		npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(ON_ATTACK_MSG));
		foreach (MinionHolder unit in npc.Minions("Privates"))
		{
			
			{
				addMinion(monster, unit.getId());
			}
		}
	}
	
	
	
}
