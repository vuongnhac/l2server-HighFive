#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Asher : NpcScript
{
	
	private const int ASHER = 32714;
	
	
	private static readonly Location LOCATION = new Location(43835, -47749, -792);
	
	
	private const int ADENA = 50000;
	
	
	private Asher()
	{
		addGreetingId(ASHER);
		addStartNpc(ASHER);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("teleport"))
		{
			if (player.getAdena() >= ADENA)
			{
				player.teleToLocation(LOCATION);
				takeItems(player, Inventory.ADENA_ID, ADENA);
			}
			else
			{
				return "32714-02.html";
			}
		}
		else if (evt.Equals("32714-01.html"))
		{
			return evt;
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
