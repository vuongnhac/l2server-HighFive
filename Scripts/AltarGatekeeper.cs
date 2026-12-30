#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class AltarGatekeeper : NpcScript
{
	private const int ALTAR_GATEKEEPER = 32051;
	private const long SHOUT_COOLDOWN = 30_000L;
	
	private static long _lastShoutAt;
	
	
	private AltarGatekeeper()
	{
		addSpawnId(ALTAR_GATEKEEPER);
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		long now = UtcMillis();
		long last=Interlocked.Read(ref _lastShoutAt); if (now-last<SHOUT_COOLDOWN || Interlocked.CompareExchange(ref _lastShoutAt,now,last)!=last)
		{
			return;
		}
		
		
		npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THE_DOOR_TO_THE_3RD_FLOOR_OF_THE_ALTAR_IS_NOW_OPEN);
	}
	
	
	
}
