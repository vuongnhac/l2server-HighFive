#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ElrokiTeleporters : NpcScript
{
	
	private const int ORAHOCHIN = 32111;
	private const int GARIACHIN = 32112;
	
	
	private static readonly Location TELEPORT_ORAHOCIN = new Location(5361, -2638, -3176);
	private static readonly Location TELEPORT_GARIACHIN = new Location(7327, -5501, -3232);
	
	
	private ElrokiTeleporters()
	{
		addGreetingId(ORAHOCHIN, GARIACHIN);
		addStartNpc(ORAHOCHIN, GARIACHIN);
		addTalkId(ORAHOCHIN, GARIACHIN);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("TELEPORT"))
		{
			if (!player.isInCombat())
			{
				player.teleToLocation((npc.getId() == ORAHOCHIN) ? TELEPORT_ORAHOCIN : TELEPORT_GARIACHIN);
				return null;
			}
			
			return npc.getId() + "-no.html"; 
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
