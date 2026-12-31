#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the logic and behavior for the Elcadia's Tent instance zone.<br>
 * This class handles the script execution for this specific instance area.
 * @author Adry_85
 */
internal class SSQElcadiasTent : InstanceScript
{
	// NPCs
	private const int ELCADIA = 32784;
	private const int GRUFF_LOOKING_MAN = 32862;

	// Location
	private static readonly Location START_LOC = new Location(89797, -238081, -9632);

	// Misc
	private const int TEMPLATE_ID = 158;

	/**
	 * Initializes the {@code SSQElcadiasTent} instance script.<br>
	 * This constructor sets up the required NPCs and talk IDs for the zone.
	 */
	public SSQElcadiasTent() : base(TEMPLATE_ID)
	{

		addFirstTalkId(GRUFF_LOOKING_MAN, ELCADIA);
		addStartNpc(GRUFF_LOOKING_MAN, ELCADIA);
		addTalkId(GRUFF_LOOKING_MAN, ELCADIA);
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
	 * It checks specific quest progress to determine if the player can enter the instance.<br>
	 * If requirements are met, it triggers the instance entry for the correct template.<br>
	 * Otherwise, it returns a default dialogue or finishes the instance.
	 * @param npc The {@code Npc} being interacted with.
	 * @param talker The {@code Player} initiating the conversation.
	 * @return A {@code String} containing the dialogue text or null.
	 */
	public override string onTalk(Npc npc, Player talker)
	{
		if (npc.getId() == GRUFF_LOOKING_MAN)
		{
			QuestState girlOfDoubt = talker.getQuestState("Q10292_SevenSignsGirlOfDoubt");
			QuestState forbiddenBook = talker.getQuestState("Q10293_SevenSignsForbiddenBookOfTheElmoreAdenKingdom");
			QuestState monastery = talker.getQuestState("Q10294_SevenSignsToTheMonasteryOfSilence");
			QuestState powerOfSeal = talker.getQuestState("Q10296_SevenSignsOneWhoSeeksThePowerOfTheSeal");
			if (((girlOfDoubt != null) && (girlOfDoubt.getMemoState() > 1) && (girlOfDoubt.getMemoState() < 9)) //
				|| ((girlOfDoubt != null) && girlOfDoubt.isCompleted() && (forbiddenBook == null)) //
				|| ((forbiddenBook != null) && forbiddenBook.isStarted()) //
				|| ((forbiddenBook != null) && forbiddenBook.isCompleted() && (monastery == null)) //
				|| ((powerOfSeal != null) && (powerOfSeal.getMemoState() > 2) && (powerOfSeal.getMemoState() < 4)))
			{
				enterInstance(talker, npc, TEMPLATE_ID);
			}
			else
			{
				return "32862-01.html";
			}
		}
		else
		{
			finishInstance(talker, 0);
		}

		return base.onTalk(npc, talker);
	}

	/**
	 * This method is called when a {@code Player} enters the instance.<br>
	 * It teleports the player to the starting location.
	 * @param player The {@code Player} who entered the instance.
	 * @param instance The {@code Instance} being entered.
	 * @param firstEnter A boolean that is {@code true} if this is the player's first time entering.
	 */
	public override void onEnter(Player player, WorldInstance instance, bool firstEnter)
	{
		player.teleToLocation(START_LOC, instance);
	}

	/**
	 * This is the entry point for the {@code SSQElcadiasTent} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
