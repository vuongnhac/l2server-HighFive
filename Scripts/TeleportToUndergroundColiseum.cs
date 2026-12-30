#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class TeleportToUndergroundColiseum : NpcScript
{
	
	private const int COLISEUM_HELPER = 32491;
	private const int PADDIES = 32378;
	private static readonly int[] MANAGERS =
	{
		32377,
		32513,
		32514,
		32515,
		32516
	};
	
	
	private static readonly Location[] COLISEUM_LOCS =
	new Location[] { new Location(-81896, -49589, -10352),
		new Location(-82271, -49196, -10352),
		new Location(-81886, -48784, -10352),
		new Location(-81490, -49167, -10352)
	 };
	
	private static readonly Location[] RETURN_LOCS =
	new Location[] { new Location(-59161, -56954, -2036),
		new Location(-59155, -56831, -2036),
		new Location(-59299, -56955, -2036),
		new Location(-59224, -56837, -2036),
		new Location(-59134, -56899, -2036)
	 };
	
	private static readonly Location[][] MANAGERS_LOCS =
	{
		new Location[] { new Location(-84451, -45452, -10728),
			new Location(-84580, -45587, -10728)
		 },
		new Location[] { new Location(-86154, -50429, -10728),
			new Location(-86118, -50624, -10728)
		 },
		new Location[] { new Location(-82009, -53652, -10728),
			new Location(-81802, -53665, -10728)
		 },
		new Location[] { new Location(-77603, -50673, -10728),
			new Location(-77586, -50503, -10728)
		 },
		new Location[] { new Location(-79186, -45644, -10728),
			new Location(-79309, -45561, -10728)
		 }
	};
	
	
	private TeleportToUndergroundColiseum()
	{
		addStartNpc(MANAGERS);
		addStartNpc(COLISEUM_HELPER, PADDIES);
		addTalkId(MANAGERS);
		addTalkId(COLISEUM_HELPER, PADDIES);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.EndsWith(".htm"))
		{
			return evt;
		}
		else if (evt.Equals("return"))
		{
			player.teleToLocation(getRandomEntry(RETURN_LOCS), false);
		}
		else if (StringUtil.isNumeric(evt))
		{
			int val = int.Parse(evt) - 1;
			player.teleToLocation(getRandomEntry(MANAGERS_LOCS[val]), false);
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (MANAGERS.Contains(npc.getId()))
		{
			player.teleToLocation(getRandomEntry(RETURN_LOCS), false);
		}
		else
		{
			player.teleToLocation(getRandomEntry(COLISEUM_LOCS), false);
		}
		
		return null;
	}
	
	
	
}
