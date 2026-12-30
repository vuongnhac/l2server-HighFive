#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class FortressArcherCaptain : NpcScript
{
	
	private static readonly int[] ARCHER_CAPTAIN =
	{
		35661, 
		35692, 
		35730, 
		35761, 
		35799, 
		35830, 
		35861, 
		35899, 
		35930, 
		35968, 
		36006, 
		36037, 
		36075, 
		36113, 
		36144, 
		36175, 
		36213, 
		36251, 
		36289, 
		36320, 
		36358, 
	};
	
	
	private FortressArcherCaptain()
	{
		addStartNpc(ARCHER_CAPTAIN);
		addGreetingId(ARCHER_CAPTAIN);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return ((player.getClan() != null) && (player.getClanId() == (npc.getFort().getOwnerClan() == null ? 0 : npc.getFort().getOwnerClan().getId()))) ? "FortressArcherCaptain.html" : "FortressArcherCaptain-01.html";
	}
	
	
	
}
