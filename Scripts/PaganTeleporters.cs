#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class PaganTeleporters : NpcScript
{
	
	private const int TRIOLS_MIRROR_1 = 32039;
	private const int TRIOLS_MIRROR_2 = 32040;
	
	
	private static readonly Dictionary<int, Location> TRIOLS_LOCS = new();
	static PaganTeleporters()
 {
		TRIOLS_LOCS.Add(TRIOLS_MIRROR_1, new Location(-12766, -35840, -10856));
		TRIOLS_LOCS.Add(TRIOLS_MIRROR_2, new Location(36640, -51218, 718));
	}
	
	private static readonly int[] NPCS =
	{
		32034, 32035, 32036, 32037, 32039, 32040
	};
	
	
	
	private const int VISITORS_MARK = 8064;
	private const int FADED_VISITORS_MARK = 8065;
	private const int PAGANS_MARK = 8067;
	
	
	private PaganTeleporters()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
		addFirstTalkId(TRIOLS_MIRROR_1, TRIOLS_MIRROR_2);
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "CLOSE_DOOR_1":
			{
				Scene.getDoor(19160001).closeMe();
				break;
			}
			case "CLOSE_DOOR_2":
			{
				Scene.getDoor(19160010).closeMe();
				Scene.getDoor(19160011).closeMe();
				break;
			}
		}
	}
	
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		if (TRIOLS_LOCS.ContainsKey(npcId))
		{
			player.teleToLocation(TRIOLS_LOCS[npcId]);
		}
		
		return "";
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		switch (npc.getId())
		{
			case 32034:
			{
				if (!hasAtLeastOneQuestItem(player, VISITORS_MARK, FADED_VISITORS_MARK, PAGANS_MARK))
				{
					return "noItem.htm";
				}
				
				Scene.getDoor(19160001).openMe();
				startScriptTimer("CLOSE_DOOR_1", 10000);
				return "FadedMark.htm";
			}
			case 32035:
			{
				Scene.getDoor(19160001).openMe();
				startScriptTimer("CLOSE_DOOR_1", 10000);
				return "FadedMark.htm";
			}
			case 32036:
			{
				if (!hasQuestItems(player, PAGANS_MARK))
				{
					return "noMark.htm";
				}
				
				Scene.getDoor(19160010).openMe();
				Scene.getDoor(19160011).openMe();
				startScriptTimer("CLOSE_DOOR_2", 10000);
				return "openDoor.htm";
			}
			case 32037:
			{
				Scene.getDoor(19160010).openMe();
				Scene.getDoor(19160011).openMe();
				startScriptTimer("CLOSE_DOOR_2", 10000);
				return "FadedMark.htm";
			}
		}
		
		return base.onTalk(npc, player);
	}
	
	
	
}
