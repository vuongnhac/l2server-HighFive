#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Survivor : NpcScript
{
	
	private const int SURVIVOR = 32632;
	
	
	private const int MIN_LEVEL = 75;
	
	
	private static readonly Location TELEPORT = new Location(-149406, 255247, -80);
	
	
	private Survivor()
	{
		addStartNpc(SURVIVOR);
		addTalkId(SURVIVOR);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if ("32632-2.htm".Equals(evt))
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "32632-3.htm";
			}
			else if (player.getAdena() < 150000)
			{
				return evt;
			}
			else
			{
				takeItems(player, Inventory.ADENA_ID, 150000);
				player.teleToLocation(TELEPORT);
				return null;
			}
		}
		
		return evt;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return "32632-1.htm";
	}
	
	
	
}
