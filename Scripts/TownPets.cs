#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TownPets : NpcScript
{
	
	private static readonly int[] PETS =
	{
		31202, 
		31203, 
		31204, 
		31205, 
		31206, 
		31207, 
		31208, 
		31209, 
		31266, 
		31593, 
		31758, 
		31955, 
	};
	
	
	private const int MOVE_INTERVAL = 5000;
	
	
	private TownPets()
	{
		addSpawnId(PETS);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ((npc != null) && npc.isSpawned() && evt.Equals("move"))
		{
			if (npc.NearbyPlayers(1800).Count>0)
			{
				SpawnPoint spawn = npc.getSpawn();
				int locX = spawn.getX() + getRandom(-50, 50);
				int locY = spawn.getY() + getRandom(-50, 50);
				int npcZ = npc.getZ();
				Location moveLocation = new Location(locX,locY,npcZ);
				if (npc.calculateDistance3D(moveLocation) > 20)
				{
					npc.getAI().setIntentionMoveTo(moveLocation);
				}
				
				startScriptTimer("move", MOVE_INTERVAL, npc);
			}
			else
			{
				startScriptTimer("move", MOVE_INTERVAL * 3, npc);
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setRunning();
		startScriptTimer("move", MOVE_INTERVAL, npc);
	}
	
	
	
}
