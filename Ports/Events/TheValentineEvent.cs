#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for {@code TheValentineEvent}.<br>
 * It manages the logic and behaviors associated with this specific long-time event.
 */
internal class TheValentineEvent : LongTimeEvent
{
	// NPC
	private const int NPC = 4301;

	// Item
	private const int RECIPE = 20191;

	// Misc
	private const string COMPLETED = "TheValentineEvent" + "_completed";

	/**
	 * Private constructor for the {@code TheValentineEvent} class.<br>
	 * It initializes the required NPC IDs and talk sequences.<br>
	 * This constructor is not intended to be called from outside this class.
	 */
	private TheValentineEvent()
	{
		addStartNpc(NPC);
		addFirstTalkId(NPC);
		addTalkId(NPC);
	}

	/**
	 * Handles the logic for specific event triggers.<br>
	 * It checks the {@code event} type and updates the player state.<br>
	 * It may grant items or play sounds based on completion status.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = @event;
		if (@event.equalsIgnoreCase("4301-3.htm"))
		{
			if (player.getVariables().getBoolean(COMPLETED, false))
			{
				htmltext = "4301-4.htm";
			}
			else
			{
				giveItems(player, RECIPE, 1);
				playSound(player, QuestSound.ITEMSOUND_QUEST_ITEMGET);
			}
		}

		return htmltext;
	}

	/**
	 * This method handles the first interaction between a {@code Player} and an {@code Npc}.<br>
	 * It determines which dialogue file to display based on the NPC's ID.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".htm";
	}

	/**
	 * This is the entry point for the {@code TheValentineEvent} class.<br>
	 * It initializes a new instance of the event to start the program.
	 */

}
