#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class StrongholdsTeleports : NpcScript
{
	
	private static readonly int[] NPCs =
	{
		32163,
		32181,
		32184,
		32186
	};
	
	
	private StrongholdsTeleports()
	{
		addGreetingId(NPCs);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (player.getLevel() < 20)
		{
			return npc.getId() + ".htm";
		}
		
		return npc.getId() + "-no.htm";
	}
	
	
	
}
