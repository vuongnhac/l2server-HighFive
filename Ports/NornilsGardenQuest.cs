#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the logic for the {@code NornilsGardenQuest} instance zone.<br>
 * It manages the quest progression and environment for players entering this specific area.
 * @author Zoey76
 */
internal class NornilsGardenQuest : InstanceScript
{
	// NPCs
	private const int RODENPICULA = 32237;
	private const int MOTHER_NORNIL = 32239;

	// Location
	private static readonly Location ENTER_LOC = new Location(-119538, 87177, -12592);

	// Misc
	private const int TEMPLATE_ID = 12;

	/**
	 * Initializes the {@code NornilsGardenQuest} instance script.<br>
	 * This constructor sets up the required NPCs and talk IDs for the quest.<br>
	 * It registers both {@code RODENPICULA} and {@code MOTHER_NORNIL} as valid interaction points.
	 */
	public NornilsGardenQuest() : base(TEMPLATE_ID)
	{

		addStartNpc(RODENPICULA, MOTHER_NORNIL);
		addTalkId(RODENPICULA, MOTHER_NORNIL);
		addFirstTalkId(RODENPICULA, MOTHER_NORNIL);
	}

	/**
	 * Verifies if the {@code Player} meets specific quest requirements.<br>
	 * It checks the progress of the Seeds of Chaos quest.<br>
	 * The method ensures the memo state is between 40 and 45 inclusive.
	 * @param player The {@code Player} to check.
	 * @return {@code true} if all conditions are met, otherwise {@code false}.
	 */
	protected bool checkConditions(Player player)
	{
		QuestState qs = player.getQuestState("Q00236_SeedsOfChaos");
		if (qs != null)
		{
			return (qs.getMemoState() >= 40) && (qs.getMemoState() <= 45);
		}

		return false;
	}

	/**
	 * Handles specific events for the Nornil's Garden quest instance.<br>
	 * This method processes logic for entering and exiting the zone.<br>
	 * It updates quest states and returns the corresponding HTML text.
	 * @param event The name of the event to trigger, such as "enter" or "exit".
	 * @param npc The {@code Npc} object involved in the event.
	 * @param player The {@code Player} object interacting with the instance.
	 * @return A {@code String} containing the HTML text to display to the player.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		QuestState q236 = player.getQuestState("Q00236_SeedsOfChaos");
		switch (@event)
		{
			case "enter":
			{
				if (checkConditions(player))
				{
					Location originLoc = player.getLocation();
					enterInstance(player, npc, TEMPLATE_ID);
					InstanceManager.getInstance().getPlayerInstance(player, false).setParameter("ORIGIN_LOC", originLoc);
					q236.setCond(16, true);
					htmltext = "32190-02.html";
				}
				else
				{
					htmltext = "32190-03.html";
				}
				break;
			}
			case "exit":
			{
				if ((q236 != null) && q236.isCompleted())
				{
					WorldInstance world = InstanceManager.getInstance().getPlayerInstance(player, false);
					player.teleToLocation(world.getParameters().getLocation("ORIGIN_LOC"), null);
					world.finishInstance(0);
					htmltext = "32239-03.html";
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * This method is called when a {@code Player} enters the instance.<br>
	 * It handles initial permissions and teleports the player to the starting location.
	 * @param player The {@code Player} entering the instance.
	 * @param world The {@code Instance} where the player is entering.
	 * @param firstEntrance A boolean that is {@code true} if this is the player's first time entering.
	 */
	public override void onEnter(Player player, WorldInstance world, bool firstEntrance)
	{
		if (firstEntrance)
		{
			world.addAllowed(player);
		}

		teleportPlayer(player, ENTER_LOC, world.getId(), false);
	}

	/**
	 * Handles the first interaction between a {@code Player} and an {@code Npc}.<br>
	 * It determines which dialogue file to show based on the quest status.
	 * @param npc The {@code Npc} that is being spoken to.
	 * @param player The {@code Player} who is initiating the conversation.
	 * @return The name of the HTML file containing the dialogue text.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		string htmltext = null;
		QuestState q236 = player.getQuestState("Q00236_SeedsOfChaos");
		switch (npc.getId())
		{
			case RODENPICULA:
			{
				htmltext = (q236 != null) && (q236.isCompleted()) ? "32237-02.html" : "32237-01.html";
				break;
			}
			case MOTHER_NORNIL:
			{
				htmltext = (q236 != null) && (q236.isCompleted()) ? "32239-02.html" : "32239-01.html";
				break;
			}
		}

		return htmltext;
	}

	/**
	 * This is the entry point for the {@code NornilsGardenQuest} class.<br>
	 * It initializes a new instance of the quest script.
	 * @param args Command line arguments passed to the program.
	 */

}
