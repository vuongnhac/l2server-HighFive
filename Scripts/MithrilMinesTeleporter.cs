#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class MithrilMinesTeleporter : NpcScript
{
	
	private const int TELEPORT_CRYSTAL = 32652;
	
	
	private static readonly Location[] LOCS =
	{
		new Location(171946, -173352, 3440),
		new Location(175499, -181586, -904),
		new Location(173462, -174011, 3480),
		new Location(179299, -182831, -224),
		new Location(178591, -184615, -360),
		new Location(175499, -181586, -904)
	};
	
	
	private MithrilMinesTeleporter()
	{
		addStartNpc(TELEPORT_CRYSTAL);
		addGreetingId(TELEPORT_CRYSTAL);
		addTalkId(TELEPORT_CRYSTAL);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		int index = int.Parse(evt) - 1;
		if (LOCS.Length > index)
		{
			Location loc = LOCS[index];
			player.teleToLocation(loc, false);
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (npc.isInsideRadius2D(173147, -173762, 0, Npc.INTERACTION_DISTANCE))
		{
			return "32652-01.htm";
		}
		
		if (npc.isInsideRadius2D(181941, -174614, 0, Npc.INTERACTION_DISTANCE))
		{
			return "32652-02.htm";
		}
		
		if (npc.isInsideRadius2D(179560, -182956, 0, Npc.INTERACTION_DISTANCE))
		{
			return "32652-03.htm";
		}
		
		return base.onTalk(npc, player);
	}
	
	
	
}
