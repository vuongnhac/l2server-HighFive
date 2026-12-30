#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class GatekeeperSpirit : NpcScript
{
	
	private const int GATEKEEPER_SPIRIT_ENTER = 31111;
	private const int GATEKEEPER_SPIRIT_EXIT = 31112;
	private const int LILITH = 25283;
	private const int ANAKIM = 25286;
	
	
	private static readonly Location SPAWN_LILITH_GATEKEEPER = new Location(184410, -10111, -5488);
	private static readonly Location SPAWN_ANAKIM_GATEKEEPER = new Location(184410, -13102, -5488);
	
	
	private static readonly Location TELEPORT_DUSK = new Location(184464, -13104, -5504);
	private static readonly Location TELEPORT_DAWN = new Location(184448, -10112, -5504);
	private static readonly Location EXIT = new Location(182960, -11904, -4897);
	
	
	private GatekeeperSpirit()
	{
		addStartNpc(GATEKEEPER_SPIRIT_ENTER, GATEKEEPER_SPIRIT_EXIT);
		addGreetingId(GATEKEEPER_SPIRIT_ENTER, GATEKEEPER_SPIRIT_EXIT);
		addTalkId(GATEKEEPER_SPIRIT_ENTER, GATEKEEPER_SPIRIT_EXIT);
		addKillId(LILITH, ANAKIM);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "ENTER":
			{
				int playerCabal = Scene.Signs.getPlayerCabal(player.getObjectId());
				int sealOfAvariceOwner = Scene.Signs.getSealOwner(SevenSigns.SEAL_AVARICE);
				int compWinner = Scene.Signs.getCabalHighestScore();
				
				if (!Scene.Signs.isSealValidationPeriod())
				{
					htmltext = "31111-no.html";
				}
				else if ((compWinner == SevenSigns.CABAL_DUSK) && (playerCabal == SevenSigns.CABAL_DUSK) && (sealOfAvariceOwner == SevenSigns.CABAL_DUSK))
				{
					player.teleToLocation(TELEPORT_DUSK, false);
				}
				else if ((compWinner == SevenSigns.CABAL_DAWN) && (playerCabal == SevenSigns.CABAL_DAWN) && (sealOfAvariceOwner == SevenSigns.CABAL_DAWN))
				{
					player.teleToLocation(TELEPORT_DAWN, false);
				}
				else
				{
					htmltext = "31111-no.html";
				}
				break;
			}
			case "EXIT":
			{
				player.teleToLocation(EXIT, true);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		switch (evt)
		{
			case "ANAKIM":
			{
				addSpawn(GATEKEEPER_SPIRIT_EXIT, SPAWN_ANAKIM_GATEKEEPER, false, 900000);
				break;
			}
			case "LILITH":
			{
				addSpawn(GATEKEEPER_SPIRIT_EXIT, SPAWN_LILITH_GATEKEEPER, false, 900000);
				break;
			}
		}
	}
	
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case ANAKIM:
			{
				startScriptTimer("ANAKIM", 10000, npc, killer);
				break;
			}
			case LILITH:
			{
				startScriptTimer("LILITH", 10000, npc, killer);
				break;
			}
		}
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
