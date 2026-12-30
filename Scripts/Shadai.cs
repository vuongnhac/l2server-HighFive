#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Shadai : NpcScript
{
	
	private const int SHADAI = 32347;
	
	
	private static readonly Location DAY_COORDS = new Location(16882, 238952, 9776);
	private static readonly Location NIGHT_COORDS = new Location(9064, 253037, -1928);
	
	
	public Shadai()
	{
		addSpawnId(SHADAI);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("VALIDATE_POS") && (npc != null))
		{
			Location coords = DAY_COORDS;
			bool mustRevalidate = false;
			int npcX = npc.getX();
			if ((npcX != NIGHT_COORDS.X) && GameClock.Night(DateTime.Now))
			{
				coords = NIGHT_COORDS;
				mustRevalidate = true;
			}
			else if ((npcX != DAY_COORDS.X) && !GameClock.Night(DateTime.Now))
			{
				mustRevalidate = true;
			}
			
			if (mustRevalidate)
			{
				npc.getSpawn().setLocation(coords);
				npc.teleToLocation(coords);
			}
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("VALIDATE_POS", 60000, npc, true);
	}
}
