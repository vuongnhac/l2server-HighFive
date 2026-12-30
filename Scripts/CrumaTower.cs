#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CrumaTower : NpcScript
{
	
	private const int MOZELLA = 30483;
	
	
	private static readonly Location TELEPORT_LOC1 = new Location(17776, 113968, -11671);
	private static readonly Location TELEPORT_LOC2 = new Location(17680, 113968, -11671);
	
	
	private const int MAX_LEVEL = 55;
	
	
	private CrumaTower()
	{
		addGreetingId(MOZELLA);
		addStartNpc(MOZELLA);
		addTalkId(MOZELLA);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("ENTER"))
		{
			if (player.getLevel() <= MAX_LEVEL)
			{
				player.teleToLocation(getRandomBoolean() ? TELEPORT_LOC1 : TELEPORT_LOC2);
				return null;
			}
			
			return "30483-1.html"; 
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
