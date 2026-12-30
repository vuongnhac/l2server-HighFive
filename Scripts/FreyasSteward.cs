#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class FreyasSteward : NpcScript
{
	
	private const int FREYAS_STEWARD = 32029;
	
	
	private static readonly Location TELEPORT_LOC = new Location(103045, -124361, -2768);
	
	
	private const int MIN_LEVEL = 82;
	
	
	private FreyasSteward()
	{
		addStartNpc(FREYAS_STEWARD);
		addGreetingId(FREYAS_STEWARD);
		addTalkId(FREYAS_STEWARD);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("ENTER"))
		{
			if (player.getLevel() >= MIN_LEVEL)
			{
				player.teleToLocation(TELEPORT_LOC);
				return null;
			}
			
			return "32029-1.html"; 
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return "32029.html";
	}
	
	
	
}
