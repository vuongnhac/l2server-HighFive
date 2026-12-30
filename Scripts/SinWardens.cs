#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SinWardens : NpcScript
{
	private static readonly int[] SIN_WARDEN_MINIONS =
	{
		22424,
		22425,
		22426,
		22427,
		22428,
		22429,
		22430,
		22432,
		22433,
		22434,
		22435,
		22436,
		22437,
		22438
	};
	
	private Dictionary<int,int> killedMinionsCount = new();
	
	
	private SinWardens()
	{
		addKillId(SIN_WARDEN_MINIONS);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.isMinion())
		{
			Npc master = npc.getLeader();
			if ((master != null) && !master.isDead())
			{
				int objectId = master.getObjectId();
				int killedCount = killedMinionsCount.ContainsKey(objectId) ? killedMinionsCount[objectId] : 0;
				killedCount++;
				
				if (killedCount == 5)
				{
					master.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, master.getId(), NpcStringId.WE_MIGHT_NEED_NEW_SLAVES_I_LL_BE_BACK_SOON_SO_WAIT));
					master.doDie(killer);
					killedMinionsCount.Remove(objectId);
				}
				else
				{
					killedMinionsCount[objectId]=killedCount;
				}
			}
		}
	}
	
	
	
}
