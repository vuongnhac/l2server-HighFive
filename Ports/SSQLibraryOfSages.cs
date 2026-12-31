#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the logic and behavior for the {@code SSQLibraryOfSages} instance zone.<br>
 * This class handles the specific scripts and mechanics associated with this area.
 * @author Adry_85
 */
internal class SSQLibraryOfSages : InstanceScript
{
	// NPCs
	private const int SOPHIA1 = 32596;
	private const int PILE_OF_BOOKS1 = 32809;
	private const int PILE_OF_BOOKS2 = 32810;
	private const int PILE_OF_BOOKS3 = 32811;
	private const int PILE_OF_BOOKS4 = 32812;
	private const int PILE_OF_BOOKS5 = 32813;
	private const int SOPHIA2 = 32861;
	private const int SOPHIA3 = 32863;
	private const int ELCADIA_INSTANCE = 32785;

	// Location
	private static readonly Location START_LOC = new Location(37063, -49813, -1128);
	private static readonly Location LIBRARY_LOC = new Location(37355, -50065, -1127);

	// Messages
	private static readonly NpcStringId[] ELCADIA_DIALOGS = new NpcStringId[] {
		NpcStringId.I_MUST_ASK_LIBRARIAN_SOPHIA_ABOUT_THE_BOOK,
		NpcStringId.THIS_LIBRARY_IT_S_HUGE_BUT_THERE_AREN_T_MANY_USEFUL_BOOKS_RIGHT,
		NpcStringId.AN_UNDERGROUND_LIBRARY_I_HATE_DAMP_AND_SMELLY_PLACES,
		NpcStringId.THE_BOOK_THAT_WE_SEEK_IS_CERTAINLY_HERE_SEARCH_INCH_BY_INCH
	};

	// Misc
	private const int TEMPLATE_ID = 156;

	/**
	 * Initializes the {@code SSQLibraryOfSages} instance script.<br>
	 * Sets up the required NPCs and talk IDs for the zone.
	 */
	public SSQLibraryOfSages() : base(TEMPLATE_ID)
	{

		addFirstTalkId(SOPHIA2, ELCADIA_INSTANCE, PILE_OF_BOOKS1, PILE_OF_BOOKS2, PILE_OF_BOOKS3, PILE_OF_BOOKS4, PILE_OF_BOOKS5);
		addStartNpc(SOPHIA1, SOPHIA2, SOPHIA3);
		addTalkId(SOPHIA1, SOPHIA2, SOPHIA3);
	}

	/**
	 * Handles specific script events for the Library of Sages instance.<br>
	 * This method processes actions like teleporting and quest updates.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} involved in the event.
	 * @param player The {@code Player} interacting with the script.
	 * @return The result of the super class method call.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		WorldInstance world = player.getWorldInstance();
		if (world != null)
		{
			Npc elcadia = world.getParameters().getObject<Npc>("elcadia");
			switch (@event)
			{
				case "TELEPORT2":
				{
					player.teleToLocation(LIBRARY_LOC);
					elcadia.teleToLocation(LIBRARY_LOC);
					break;
				}
				case "exit":
				{
					cancelScriptTimer("FOLLOW", npc, player);
					world.setParameter("elcadia", null);
					elcadia.deleteMe();
					teleportPlayerOut(player, world);
					break;
				}
				case "ENTER":
				{
					cancelScriptTimer("FOLLOW", npc, player);
					player.teleToLocation(START_LOC, world);
					elcadia.setInstanceId(world.getId());
					elcadia.teleToLocation(START_LOC);
					break;
				}
			}
		}

		return null;
	}

	/**
	 * Handles the timer events for the Library of Sages instance.<br>
	 * This method makes the Elcadia follow the player.
	 * @param event The name of the timer event to trigger.
	 * @param npc The {@code Npc} involved in the event.
	 * @param player The {@code Player} interacting with the script.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((player.getWorldInstance() != null) && @event.equals("FOLLOW"))
		{
			npc.setRunning();
			npc.getAI().startFollow(player);
			npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(ELCADIA_DIALOGS));
			startScriptTimer("FOLLOW", 10000, npc, player);
		}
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
	 * Handles the interaction when a {@code Player} talks to an {@code Npc}.<br>
	 * This method triggers the instance entry for the player.
	 * @param npc The {@code Npc} that is being spoken to.
	 * @param talker The {@code Player} who initiated the conversation.
	 * @return The result of the super class {@code onTalk} method.
	 */
	public override string onTalk(Npc npc, Player talker)
	{
		enterInstance(talker, npc, TEMPLATE_ID);
		return base.onTalk(npc, talker);
	}

	/**
	 * This method is called when a {@code Player} enters the instance.<br>
	 * It spawns the required NPC and starts a quest timer.<br>
	 * It also saves the spawned NPC to the instance parameters.
	 * @param player The {@code Player} who entered the zone.
	 * @param instance The {@code Instance} being entered.
	 * @param firstEnter A boolean indicating if this is the first time the player enters.
	 */
	public override void onEnter(Player player, WorldInstance instance, bool firstEnter)
	{
		player.teleToLocation(START_LOC, instance);

		Npc npc = addSpawn(ELCADIA_INSTANCE, player, false, 0, false, instance.getId());
		startScriptTimer("FOLLOW", 3000, npc, player);
		instance.setParameter("elcadia", npc);
	}

	/**
	 * This is the entry point for the {@code SSQLibraryOfSages} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
