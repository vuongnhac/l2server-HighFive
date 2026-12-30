#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CastleBlacksmith : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		35098, 
		35140, 
		35182, 
		35224, 
		35272, 
		35314, 
		35361, 
		35507, 
		35553, 
	};
	
	
	private CastleBlacksmith()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
		addGreetingId(NPCS);
	}
	
	
	private bool hasRights(Player player, Npc npc)
	{
		return player.isGM() || npc.isMyLord(player) || ((player.getClanId() == npc.getCastle().getOwnerId()) && player.hasAccess(ClanAccess.CASTLE_MANOR));
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		return (evt.equalsIgnoreCase(npc.getId() + "-02.html") && hasRights(player, npc)) ? evt : null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return hasRights(player, npc) ? npc.getId() + "-01.html" : "no.html";
	}
	
	
	
}
