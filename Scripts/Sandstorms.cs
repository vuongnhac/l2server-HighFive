#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Sandstorms : NpcScript
{
	
	private const int SANDSTORM = 32350;
	
	
	private static readonly SkillHolder GUST = new SkillHolder(5435, 1); 
	
	
	private const int WANDER_DELAY = 5000;
	
	
	public Sandstorms()
	{
		addSpawnId(SANDSTORM);
		addCreatureSeeId(SANDSTORM);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals("WANDER") || (npc == null))
		{
			return;
		}
		
		if (!npc.isSpawned())
		{
			cancelScriptTimer("WANDER", npc);
			return;
		}
		
		if (npc.getIntention()!=Intention.MOVE_TO && !npc.isCastingNow())
		{
			wander(npc);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.disableCoreAI(true);
		npc.setRunning();
		startScriptTimer("WANDER", WANDER_DELAY, npc, true);
	}
	
	
	
	public override void onCreatureSee(Npc npc, Player creature)
	{
		if (!creature.isDead() && !creature.isInsideZone(ZoneId.PEACE))
		{
			npc.setTarget(creature);
			npc.doCast(GUST.getSkill());
		}
	}
	
	
	private void wander(Npc npc)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (spawn == null)
		{
			return;
		}
		
		int npcX = npc.getX();
		int npcY = npc.getY();
		int npcZ = npc.getZ();
		int x = npcX + getRandom(-300, 300);
		int y = npcY + getRandom(-300, 300);
		if(double.Hypot(x-spawn.getX(),y-spawn.getY())<=300)npc.setIntentionMoveTo(new Location(x,y,npcZ));
	}
	
	
	
}
