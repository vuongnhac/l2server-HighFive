#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class OutpostCaptain : NpcScript
{
	
	private const int CAPTAIN = 18466;
	private static readonly int[] DEFENDERS =
	{
		22357, 
		22358, 
	};
	
	
	public OutpostCaptain()
	{
		addKillId(CAPTAIN);
		addSpawnId(CAPTAIN);
		addSpawnId(DEFENDERS);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Door door = Scene.getDoor(20250001);
		if (door != null)
		{
			door.openMe();
		}
		
		if (Scene.Hellbound.getLevel() == 8)
		{
			Scene.Hellbound.setLevel(9);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.setRandomWalking(false);
		
		if (npc.getId() == CAPTAIN)
		{
			int hellboundLevel = Scene.Hellbound.getLevel();
			if ((hellboundLevel < 7) || (hellboundLevel > 8))
			{
				npc.deleteMe();
				npc.getSpawn().stopRespawn();
			}
			else
			{
				Door door = Scene.getDoor(20250001);
				if (door != null)
				{
					door.closeMe();
				}
			}
		}
	}
}
