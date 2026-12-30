#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TurkaCommanderGhost : NpcScript
{
	
	private const int TURKA_COMMANDER_GHOST = 22707;
	
	
	private const string SHOUT_TIMER = "shout";
	
	
	private TurkaCommanderGhost()
	{
		addSpawnId(TURKA_COMMANDER_GHOST);
		addKillId(TURKA_COMMANDER_GHOST);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals(SHOUT_TIMER) && (npc != null) && !npc.isDead())
		{
			npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.ALL_WILL_PAY_A_SEVERE_PRICE_TO_ME_AND_THESE_HERE);
		}
	}
	
	
	
	public override void onSpawn(Npc npc)
	{
		npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.WHO_HAS_AWAKENED_US_FROM_OUR_SLUMBER);
		startScriptTimer(SHOUT_TIMER, 5000, npc);
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.ALL_IS_VANITY_BUT_THIS_CANNOT_BE_THE_END);
	}
	
	
	
}
