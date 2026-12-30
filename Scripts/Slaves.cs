#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Slaves : NpcScript
{
	
	private static readonly int[] MASTERS =
	{
		22320, 
		22321, 
	};
	
	
	private static readonly Location MOVE_TO = new Location(-25451, 252291, -3252, 3500);
	
	
	private const int TRUST_REWARD = 10;
	
	
	public override void onTimerEvent(string evt,Npc npc,Player p){if(evt=="escape")npc.deleteMe();} public Slaves()
	{
		addSpawnId(MASTERS);
		addKillId(MASTERS);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.enableMinions(Scene.Hellbound.getLevel() < 5);
		npc.setOnKillDelay(1000);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.getMinionList() != null)
		{
			List<Npc> slaves = npc.getMinionList().getSpawnedMinions();
			if ((slaves != null) && slaves.Count>0)
			{
				foreach (Npc slave in slaves)
				{
					if ((slave == null) || slave.isDead())
					{
						continue;
					}
					
					slave.clearAggroList();
					slave.abortAttack();
					slave.abortCast();
					slave.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THANK_YOU_FOR_SAVING_ME_FROM_THE_CLUTCHES_OF_EVIL);
					int level = Scene.Hellbound.getLevel();
					if ((level >= 1) && (level <= 2))
					{
						Scene.Hellbound.updateTrust(TRUST_REWARD, false);
					}
					
					slave.getAI().setIntentionMoveTo(MOVE_TO);
					startScriptTimer("escape",30000,slave);
				}
			}
		}
	}
}
