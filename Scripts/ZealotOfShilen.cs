#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ZealotOfShilen : NpcScript
{
	
	private const int ZEALOT = 18782;
	private static readonly int[] GUARDS =
	{
		32628,
		32629
	};
	
	
	public ZealotOfShilen()
	{
		addSpawnId(ZEALOT);
		addSpawnId(GUARDS);
		addGreetingId(GUARDS);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (npc == null)
		{
			return;
		}
		
		if (!npc.isAttackingNow() && !npc.isAlikeDead())
		{
			Npc nearby = Scene.Visible().Where(m=>m.Hp>0&&m.T.Hostile&&m.Id!=npc.getObjectId()).Select(m=>Scene.Wrap(m)).Where(n=>n.InstanceId==npc.InstanceId).OrderBy(n=>LocationUtil.Distance(n.getLocation(),npc.getLocation(),true)).FirstOrDefault();
			if (nearby != null)
			{
				npc.setRunning();
				npc.addDamageHate(nearby, 0, 999);
				npc.attack(nearby);
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return (npc.isAttackingNow()) ? "32628-01.html" : npc.getId() + ".html";
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		if (npc.getId() == ZEALOT)
		{
			npc.setRandomWalking(false);
		}
		else
		{
			npc.setInvul(true);
			npc.setCanReturnToSpawnPoint(false);
			startScriptTimer("WATCHING", 10000, npc, true);
		}
	}
}
