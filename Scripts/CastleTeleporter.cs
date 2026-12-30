#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CastleTeleporter : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		35095, 
		35137, 
		35179, 
		35221, 
		35266, 
		35311, 
		35355, 
		35502, 
		35547, 
	};
	
	
	private CastleTeleporter()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
		addGreetingId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("TELEPORT_START"))
		{
			if (npc.isScriptValue(0))
			{
				Siege siege = npc.getCastle().getSiege();
				int time = (siege.isInProgress() && (siege.getControlTowerCount() == 0)) ? 480000 : 30000;
				startScriptTimer("TELEPORT_EXECUTE", time, npc);
				npc.setScriptValue(1);
			}
			
			return "teleporter-03.html";
		}
		
		return null;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("TELEPORT_EXECUTE"))
		{
			int region = ZoneMap.Region(npc.getLocation());
			NpcSay msg = new NpcSay(npc, ChatType.NPC_SHOUT, NpcStringId.THE_DEFENDERS_OF_S1_CASTLE_WILL_BE_TELEPORTED_TO_THE_INNER_CASTLE);
			msg.addStringParameter(npc.getCastle().getName());
			npc.getCastle().oustAllPlayers();
			npc.setScriptValue(0);
			
			
			foreach (Player pl in Scene.Estates.OnlinePlayers)
			{
				if (region == ZoneMap.Region(pl.Position))
				{
					pl.Post(msg.Encode());
				}
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		Siege siege = npc.getCastle().getSiege();
		return npc.isScriptValue(0) ? (siege.isInProgress() && (siege.getControlTowerCount() == 0)) ? "teleporter-02.html" : "teleporter-01.html" : "teleporter-03.html";
	}
	
	
	
}
