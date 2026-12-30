#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the script logic for {@code DestroyedTumors} NPCs in the Gracia area.<br>
 * It manages specific behaviors and interactions for these entities within the game world.
 * @author LordWinter, Mobius
 */
internal class DestroyedTumors : WorldScript
{
	private readonly long warpTimer = JSystem.currentTimeMillis();

	/**
	 * Initializes the {@code DestroyedTumors} script.<br>
	 * This constructor registers the required NPCs and talk IDs for the quest.
	 */
	public DestroyedTumors()
	{
		addStartNpc(32535);
		addFirstTalkId(32535);
		addTalkId(32535);

		addStartNpc(32536);
		addFirstTalkId(32536);
		addTalkId(32536);
	}

	/**
	 * Handles specific events for the Destroyed Tumors quest.<br>
	 * It determines which HTML text to display based on the event type, world ID, and player status.
	 * @param event The name of the event triggered by the player.
	 * @param npc The {@code Npc} object involved in the interaction.
	 * @param player The {@code Player} object interacting with the NPC.
	 * @return The filename of the HTML text to be displayed.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = @event;

		QuestState st = player.getQuestState(getName());
		if (st == null)
		{
			st = newQuestState(player);
		}

		WorldInstance world = InstanceManager.getInstance().getPlayerInstance(player, false);

		if ((world != null) && (world.getTemplateId() == 119))
		{
			if (@event.equalsIgnoreCase("examine_tumor"))
			{
				Party party = player.getParty();
				if ((party == null) || (party.getLeader() != player))
				{
					htmltext = "32535-2.htm";
				}
				else
				{
					htmltext = "32535-1.htm";
				}
			}
			else if (@event.equalsIgnoreCase("showcheckpage"))
			{
				if (player.getInventory().getItemByItemId(13797) == null)
				{
					htmltext = "32535-6.htm";
				}
				else if ((warpTimer + 60000) > JSystem.currentTimeMillis())
				{
					htmltext = "32535-4.htm";
				}
				else if (world.getParameters().getInt("tag", 0) <= 0)
				{
					htmltext = "32535-3.htm";
				}
				else
				{
					htmltext = "32535-5a.htm";
				}
			}
		}
		else if ((world != null) && (world.getTemplateId() == 120))
		{
			if (@event.equalsIgnoreCase("examine_tumor"))
			{
				Party party = player.getParty();
				if ((party == null) || (party.getLeader() != player))
				{
					htmltext = "32535-2.htm";
				}
				else
				{
					htmltext = "32535-1.htm";
				}
			}
			else if (@event.equalsIgnoreCase("showcheckpage"))
			{
				if (player.getInventory().getItemByItemId(13797) == null)
				{
					htmltext = "32535-6.htm";
				}
				else if ((warpTimer + 60000) > JSystem.currentTimeMillis())
				{
					htmltext = "32535-4.htm";
				}
				else if (world.getParameters().getInt("tag", 0) <= 0)
				{
					htmltext = "32535-3.htm";
				}
				else
				{
					htmltext = "32535-5b.htm";
				}
			}
		}
		else if ((world != null) && (world.getTemplateId() == 121))
		{
			if (@event.equalsIgnoreCase("examine_tumor"))
			{
				int npcId = npc.getId();
				if (npcId == 32536)
				{
					Party party = player.getParty();
					if ((party == null) || (party.getLeader() != player))
					{
						htmltext = "32536-2.htm";
					}
					else
					{
						htmltext = "32536-1.htm";
					}
				}

				if (npcId == 32535)
				{
					Party party = player.getParty();
					if ((party == null) || (party.getLeader() != player))
					{
						htmltext = "32535-2.htm";
					}
					else
					{
						htmltext = "32535-7.htm";
					}
				}
			}
			else if (@event.equalsIgnoreCase("showcheckpage"))
			{
				if (player.getInventory().getItemByItemId(13797) == null)
				{
					htmltext = "32535-6.htm";
				}
				else if ((warpTimer + 60000) > JSystem.currentTimeMillis())
				{
					htmltext = "32535-4.htm";
				}
				else if (world.getParameters().getInt("tag", 0) <= 0)
				{
					htmltext = "32535-3.htm";
				}
				else
				{
					htmltext = "32535-5.htm";
				}
			}
			else if (@event.equalsIgnoreCase("reenter"))
			{
				Item item = player.getInventory().getItemByItemId(13797);
				if ((item == null) || (item.getCount() < 3))
				{
					htmltext = "32535-6.htm";
				}
				else
				{
					htmltext = "32535-8.htm";
				}
			}
		}
		else if ((world != null) && (world.getTemplateId() == 122))
		{
			if (@event.equalsIgnoreCase("examine_tumor"))
			{
				if (npc.getId() == 32535)
				{
					htmltext = "32535-4.htm";
				}
			}
		}

		return htmltext;
	}

	/**
	 * Handles the dialogue for a player's first interaction with an {@code Npc}.<br>
	 * It checks the {@code Npc} ID to determine which HTML file to display.<br>
	 * The method also ensures the player has a valid {@code QuestState}.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return The name of the HTML file to display, or an empty string if no match is found.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		QuestState st = player.getQuestState(getName());
		if (st == null)
		{
			st = newQuestState(player);
		}

		int npcId = npc.getId();
		if (npcId == 32535)
		{
			return "32535.htm";
		}

		if (npcId == 32536)
		{
			return "32536.htm";
		}

		return "";
	}
}
