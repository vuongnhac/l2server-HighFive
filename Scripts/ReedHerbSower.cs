#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ReedHerbSower : NpcScript
{
	
	private const int REED_HERB_SOWER = 18936;
	
	
	private const int ANCIENT_HERB_SLAYER = 14824;
	private const int ANCIENT_HERB_IMMORTAL = 14825;
	private const int ANCIENT_HERB_TERMINATOR = 14826;
	private const int ANCIENT_HERB_GUIDE = 14827;
	
	
	private const int SWAMP_MIN_Z = -3800;
	private const int SWAMP_MAX_Z = -3750;
	private const int SOWING_PERIOD = 240000; 
	private const int ROLL = 100;
	private const int SLAYER_ROLL = 10;
	private const int TERMINATOR_ROLL = 25;
	private const int IMMORTAL_ROLL = 5;
	private const int GUIDE_ROLL = 50;
	
	
	private ReedHerbSower()
	{
		addSpawnId(REED_HERB_SOWER);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("SOW") && (npc != null))
		{
			sow(npc);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		sow(npc);
		startScriptTimer("SOW", SOWING_PERIOD, npc, true);
	}
	
	
	private static void sow(Npc npc)
	{
		int z = npc.getZ();
		if ((z < SWAMP_MIN_Z) || (z > SWAMP_MAX_Z))
		{
			return;
		}
		
		if (getRandom(ROLL) <= SLAYER_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_SLAYER);
		}
		else if (getRandom(ROLL) <= TERMINATOR_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_TERMINATOR);
		}
		else if (getRandom(ROLL) <= IMMORTAL_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_IMMORTAL);
		}
		else if (getRandom(ROLL) <= GUIDE_ROLL)
		{
			leaveHerb(npc, ANCIENT_HERB_GUIDE);
		}
	}
	
	
	private static void leaveHerb(Npc npc, int itemId)
	{
		npc.Context?.DropHerb(npc,itemId);
    }
}
