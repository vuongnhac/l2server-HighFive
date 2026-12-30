#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Ranku : NpcScript
{
	
	private const int RANKU = 25542;
	private const int MINION = 32305;
	private const int MINION_2 = 25543;
	
	
	private readonly HashSet<int> MY_TRACKING_SET = new();
	
	
	public Ranku()
	{
		addAttackId(RANKU);
		addKillId(RANKU, MINION);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("checkup") && (npc.getId() == RANKU) && !npc.isDead())
		{
			foreach (Npc minion in npc.getMinionList().getSpawnedMinions())
			{
				if ((minion != null) && !minion.isDead() && MY_TRACKING_SET.Contains(minion.getObjectId()))
				{
					Player killer = getRandomEntry(minion.NearbyPlayers(1800));
					if(killer!=null && minion.Drain(minion.getMaxHp()/100,killer))onKill(minion,killer,false);
				}
			}
			
			startScriptTimer("checkup", 1000, npc);
		}
	}
	
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if (npc.getId() == RANKU)
		{
			foreach (Npc minion in npc.getMinionList().getSpawnedMinions())
			{
				if ((minion != null) && !minion.isDead() && !MY_TRACKING_SET.Contains(minion.getObjectId()))
				{
					minion.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.DON_T_KILL_ME_PLEASE_SOMETHING_S_STRANGLING_ME);
					startScriptTimer("checkup", 1000, npc);
					MY_TRACKING_SET.Add(minion.getObjectId());
				}
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		if (npcId == MINION)
		{
			MY_TRACKING_SET.Remove(npc.getObjectId());
			
			Npc master = npc.getLeader();
			if ((master != null) && !master.isDead())
			{
				Npc minion2 = addMinion(master, MINION_2);
				minion2.teleToLocation(npc.getLocation());
			}
		}
		else if (npcId == RANKU)
		{
			foreach (Npc minion in npc.getMinionList().getSpawnedMinions())
			{
				MY_TRACKING_SET.Remove(minion.getObjectId());
			}
		}
	}
}
