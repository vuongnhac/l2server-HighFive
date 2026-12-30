#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Klemis : NpcScript
{
	
	private const int KLEMIS = 32734; 
	
	
	private static readonly Location LOCATION = new Location(-180218, 185923, -10576);
	
	
	private const int MIN_LV = 80;
	
	
	public Klemis()
	{
		addStartNpc(KLEMIS);
		addTalkId(KLEMIS);
		addGreetingId(KLEMIS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("portInside"))
		{
			if (player.getLevel() >= MIN_LV)
			{
				player.teleToLocation(LOCATION);
			}
			else
			{
				return "32734-01.html";
			}
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
}
