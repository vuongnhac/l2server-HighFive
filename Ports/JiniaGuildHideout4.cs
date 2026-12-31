#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the logic for the {@code JiniaGuildHideout4} instance zone.<br>
 * It handles the scripts and mechanics specific to this area.
 * @author Adry_85
 */
internal class JiniaGuildHideout4 : InstanceScript
{
	// NPC
	private const int RAFFORTY = 32020;

	// Location
	private static readonly Location START_LOC = new Location(-23530, -8963, -5413, 0);

	// Misc
	private const int TEMPLATE_ID = 146;

	/**
	 * Initializes the {@code JiniaGuildHideout4} instance script.<br>
	 * Sets the template ID to {@code 146}.<br>
	 * Registers the starting NPC with ID {@code 32020}.<br>
	 * Adds the talk ID for the starting NPC.
	 */
	public JiniaGuildHideout4() : base(TEMPLATE_ID)
	{

		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY);
	}

	/**
	 * This method is called when a {@code Player} enters the instance.<br>
	 * It teleports the player to the starting location.<br>
	 * On first entry, it updates the quest state for {@code Q10287_StoryOfThoseLeft}.
	 * @param player The {@code Player} who entered the zone.
	 * @param instance The {@code Instance} being entered.
	 * @param firstEnter A boolean that is {@code true} if this is the first time entering.
	 */
	public override void onEnter(Player player, WorldInstance instance, bool firstEnter)
	{
		player.teleToLocation(START_LOC, instance);
		if (firstEnter)
		{
			QuestState qs = player.getQuestState("Q10287_StoryOfThoseLeft");
			if (qs != null)
			{
				qs.setCond(2, true);
			}
		}
	}

	/**
	 * Handles the interaction when a {@code Player} talks to an {@code Npc}.<br>
	 * This method triggers the instance entry for the player.
	 * @param npc The {@code Npc} being interacted with.
	 * @param talker The {@code Player} who initiated the conversation.
	 * @return The result of the super class {@code onTalk} method.
	 */
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = talker.getQuestState("Q10287_StoryOfThoseLeft");
		if ((qs != null) && qs.isMemoState(1))
		{
			enterInstance(talker, npc, TEMPLATE_ID);
		}

		return base.onTalk(npc, talker);
	}

	/**
	 * This is the entry point for the {@code JiniaGuildHideout4} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
