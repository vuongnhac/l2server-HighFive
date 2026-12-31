#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the logic for the {@code SSQHideoutOfTheDawn} instance zone.<br>
 * It handles the script execution and mechanics specific to this area.
 * @author Adry_85
 */
internal class SSQHideoutOfTheDawn : InstanceScript
{
	// NPCs
	private const int WOOD = 32593;
	private const int JAINA = 32617;

	// Location
	private static readonly Location WOOD_LOC = new Location(-23758, -8959, -5384);
	private static readonly Location JAINA_LOC = new Location(147072, 23743, -1984);

	// Misc
	private const int TEMPLATE_ID = 113;

	/**
	 * Private constructor for the {@code SSQHideoutOfTheDawn} class.<br>
	 * This constructor initializes the instance script settings.<br>
	 * It sets up the starting NPCs and their dialogue IDs.
	 */
	private SSQHideoutOfTheDawn() : base(TEMPLATE_ID)
	{

		addFirstTalkId(JAINA);
		addStartNpc(WOOD);
		addTalkId(WOOD, JAINA);
	}

	/**
	 * Shows the default dialog of the {@code Npc} when a {@code Player} talks to it.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} representing the HTML file to display.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}

	/**
	 * Handles specific events triggered within the instance.<br>
	 * It processes interactions between a {@code Player} and an {@code Npc}.<br>
	 * The method may teleport players or trigger new instances based on the event type.
	 * @param event The unique identifier for the event being triggered.
	 * @param npc The {@code Npc} entity involved in the interaction.
	 * @param player The {@code Player} who initiated the action.
	 * @return The name of the HTML text to display, or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "32617-01.html":
			case "32617-02a.html":
			{
				htmltext = @event;
				break;
			}
			case "32617-02.html":
			{
				player.teleToLocation(JAINA_LOC, PlayerConfig.MAX_OFFSET_ON_TELEPORT, null);
				htmltext = @event;
				break;
			}
			case "32593-01.html":
			{
				enterInstance(player, npc, TEMPLATE_ID);
				htmltext = @event;
				break;
			}
		}

		return htmltext;
	}

	/**
	 * This method is called when a {@code Player} enters the instance.<br>
	 * It teleports the player to a specific location.
	 * @param player The {@code Player} who entered the instance.
	 * @param instance The {@code Instance} being entered.
	 * @param firstEnter A boolean that is {@code true} if this is the player's first time entering.
	 */
	public override void onEnter(Player player, WorldInstance instance, bool firstEnter)
	{
		player.teleToLocation(WOOD_LOC, instance);
	}

	/**
	 * This is the entry point for the {@code SSQHideoutOfTheDawn} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
