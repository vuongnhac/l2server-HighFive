#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class SteelCitadelTeleport : NpcScript
{
	
	private const int BELETH = 29118;
	private const int NAIA_CUBE = 32376;
	
	
	private static readonly Location TELEPORT_CITADEL = new Location(16342, 209557, -9352);
	
	
	
	
	
	private SteelCitadelTeleport()
	{
		addStartNpc(NAIA_CUBE);
		addTalkId(NAIA_CUBE);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		int belethStatus = (int)Scene.Globals.getLong("boss/"+BELETH);
		if (belethStatus == 3)
		{
			return "32376-02.htm";
		}
		
		if (belethStatus > 0)
		{
			return "32376-03.htm";
		}
		
		CommandChannel channel = player.getParty() == null ? null : player.getParty().getCommandChannel();
		if ((channel == null) || (channel.Teams[0].getLeader().getObjectId() != player.getObjectId()) || (channel.getMemberCount() < HighFiveWorld.GrandBossConfig.BELETH_MIN_PLAYERS))
		{
			return "32376-02a.htm";
		}
		
		if (channel.Teams.Count>0)
		{
			Scene.Globals.set("boss/"+BELETH,1);
			foreach (Party party in channel.Teams)
			{
				if (party == null)
				{
					continue;
				}
				
				foreach (Player pl in party.getMembers())
				{
					if (pl.getInstanceId()==player.getInstanceId()&&pl.isInsideRadius3D(npc,3000))
					{
						pl.P.Vars["zone/12018"]=(UtcMillis()+30000).ToString();
						pl.teleToLocation(TELEPORT_CITADEL);pl.Dirty=true;
					}
				}
			}
		}
		
		return null;
	}
	
	
	
}
