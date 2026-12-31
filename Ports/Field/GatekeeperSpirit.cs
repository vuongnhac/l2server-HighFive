#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code GatekeeperSpirit} NPC.<br>
 * It handles the logic for how this specific spirit interacts with players and its environment.
 * @author Zoey76
 */
internal class GatekeeperSpirit : WorldScript
{
	// NPCs
	private const int GATEKEEPER_SPIRIT_ENTER = 31111;
	private const int GATEKEEPER_SPIRIT_EXIT = 31112;
	private const int LILITH = 25283;
	private const int ANAKIM = 25286;

	// Exit gatekeeper spawn locations
	private static readonly Location SPAWN_LILITH_GATEKEEPER = new Location(184410, -10111, -5488);
	private static readonly Location SPAWN_ANAKIM_GATEKEEPER = new Location(184410, -13102, -5488);

	// Teleport
	private static readonly Location TELEPORT_DUSK = new Location(184464, -13104, -5504);
	private static readonly Location TELEPORT_DAWN = new Location(184448, -10112, -5504);
	private static readonly Location EXIT = new Location(182960, -11904, -4897);

	/**
	 * Private constructor for the {@code GatekeeperSpirit} class.<br>
	 * This constructor initializes the NPC IDs and script events.<br>
	 * It registers start NPCs, talk IDs, and kill IDs.
	 */
	private GatekeeperSpirit()
	{
		addStartNpc(GATEKEEPER_SPIRIT_ENTER, GATEKEEPER_SPIRIT_EXIT);
		addFirstTalkId(GATEKEEPER_SPIRIT_ENTER, GATEKEEPER_SPIRIT_EXIT);
		addTalkId(GATEKEEPER_SPIRIT_ENTER, GATEKEEPER_SPIRIT_EXIT);
		addKillId(LILITH, ANAKIM);
	}

	/**
	 * Handles specific events for the Gatekeeper Spirit.<br>
	 * This method processes logic for spawning NPCs and teleporting players based on the event type.
	 * @param event The name of the event to trigger, such as "ANAKIM", "LILITH", "ENTER", or "EXIT".
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 * @return A string containing HTML text to display, or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "ENTER":
			{
				int playerCabal = SevenSigns.getInstance().getPlayerCabal(player.getObjectId());
				int sealOfAvariceOwner = SevenSigns.getInstance().getSealOwner(SevenSigns.SEAL_AVARICE);
				int compWinner = SevenSigns.getInstance().getCabalHighestScore();

				if (!SevenSigns.getInstance().isSealValidationPeriod())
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

	/**
	 * This method is called when a timer expires.<br>
	 * It spawns the exit cube of the defeated boss.
	 * @param event The name of the timer event, either "ANAKIM" or "LILITH".
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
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

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles specific logic for the {@code ANAKIM} and {@code LILITH} NPCs.<br>
	 * It starts a quest timer based on the NPC type.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was triggered by a summon.
	 */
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

	/**
	 * Handles the dialogue when a {@code Player} speaks to an {@code Npc} for the first time.<br>
	 * It returns the filename of the specific NPC's dialogue script.
	 * @param npc The {@code Npc} being interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} representing the path to the HTML dialogue file.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}

	/**
	 * This is the main entry point for the {@code GatekeeperSpirit} class.<br>
	 * It initializes a new instance of the script to start the program.
	 * @param args Command line arguments passed to the application.
	 */

}
