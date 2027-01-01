#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Warpgate : NpcScript
{
	
	private static readonly int[] WARPGATES =
	{
		32314,
		32315,
		32316,
		32317,
		32318,
		32319,
	};
	
	
	private static readonly Location ENTER_LOC = new Location(-11272, 236464, -3248);
	private static readonly Location REMOVE_LOC = new Location(-16555, 209375, -3670);
	
	
	private const int MAP = 9994;
	
	
	private const int ZONE = 40101;
	
	
	public Warpgate()
	{
		addStartNpc(WARPGATES);
		addGreetingId(WARPGATES);
		addTalkId(WARPGATES);
		addEnterZoneId(ZONE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("enter"))
		{
			if (canEnter(player))
			{
				player.teleToLocation(ENTER_LOC, true);
			}
			else
			{
				return "Warpgate-03.html";
			}
		}
		
		return null;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("TELEPORT"))
		{
			player.teleToLocation(REMOVE_LOC, true);
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return Scene.Hellbound.isLocked() ? "Warpgate-01.html" : "Warpgate-02.html";
	}
	
	
	
	public override void onEnterZone(Player creature, ZoneType zone)
	{
		if (true)
		{
			Player player = creature;
			if (!canEnter(player) && !player.isGM() && !player.isOnEvent())
			{
				startScriptTimer("TELEPORT", 1000, player);
			}
			else if (!player.isMinimapAllowed() && hasAtLeastOneQuestItem(player, MAP))
			{
				player.setMinimapAllowed(true);
			}
		}
	}
	
	
	private static bool canEnter(Player player)
	{
		if (player.isFlying())
		{
			return false;
		}
		
		if (HighFiveWorld.GeneralConfig.HELLBOUND_WITHOUT_QUEST)
		{
			return true;
		}
		
		QuestState qs1 = player.getQuestState("Q00130_PathToHellbound");
		QuestState qs2 = player.getQuestState("Q00133_ThatsBloodyHot");
		return (((qs1 != null) && qs1.isCompleted()) || ((qs2 != null) && qs2.isCompleted()));
	}
}
