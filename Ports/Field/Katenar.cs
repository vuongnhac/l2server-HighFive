#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code Katenar} NPC.<br>
 * It is specifically used for the quest {@code Q00065_CertifiedSoulBreaker}.
 * @author ivantotov
 */
internal class Katenar : WorldScript
{
	// NPC
	private const int KATENAR = 32242;

	// Item
	private const int SEALED_DOCUMENT = 9803;

	/**
	 * Private constructor for the {@code Katenar} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private Katenar()
	{
		addStartNpc(KATENAR);
		addTalkId(KATENAR);
		addFirstTalkId(KATENAR);
		addSpawnId(KATENAR);
	}

	/**
	 * Handles specific events for the {@code Katenar} script.<br>
	 * It processes logic based on the provided {@code event} string.<br>
	 * This method manages NPC spawning and dialogue actions.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} who triggered the event.
	 * @return A {@code String} containing HTML text, or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		Npc npc0 = npc.getVariables().getObject<Npc>("npc0");
		string htmltext = null;
		switch (@event)
		{
			case "GOOD_LUCK":
			{
				QuestState qs = player.getQuestState("Q00065_CertifiedSoulBreaker");
				if (qs.isMemoState(14))
				{
					if ((npc0 != null) && !npc.getVariables().getBoolean("SPAWNED", false))
					{
						npc0.getVariables().set("SPAWNED", false);
						npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.GOOD_LUCK);
					}

					npc.deleteMe();
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Removes the {@code Npc} when its creation timer ends.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} who triggered the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		Npc npc0 = npc.getVariables().getObject<Npc>("npc0");
		switch (@event)
		{
			case "CREATED_50":
			{
				if ((npc0 != null) && !npc.getVariables().getBoolean("SPAWNED", false))
				{
					npc0.getVariables().set("SPAWNED", false);
				}

				npc.deleteMe();
				break;
			}
		}
	}

	/**
	 * Handles the first interaction between a {@code Player} and an {@code Npc}.<br>
	 * It checks the quest progress for {@code Q00065_CertifiedSoulBreaker}.<br>
	 * The method returns the appropriate HTML text based on the current memo state.
	 * @param npc The {@code Npc} being interacted with.
	 * @param talker The {@code Player} who initiated the conversation.
	 * @return The name of the HTML file to display.
	 */
	public override string onFirstTalk(Npc npc, Player talker)
	{
		QuestState qs = talker.getQuestState("Q00065_CertifiedSoulBreaker");
		string htmltext = getNoQuestMsg(talker);
		int memoState = qs.getMemoState();
		switch (memoState)
		{
			case 12:
			{
				htmltext = "32242-01.html";
				break;
			}
			case 13:
			{
				Player player = npc.getVariables().getObject<Player>("player0");
				if (player == talker)
				{
					qs.setMemoState(14);
					qs.setCond(13, true);
					htmltext = "32242-02.html";
				}
				else
				{
					qs.setMemoState(14);
					qs.setCond(13, true);
					htmltext = "32242-03.html";
				}

				if (!hasQuestItems(player, SEALED_DOCUMENT))
				{
					giveItems(player, SEALED_DOCUMENT, 1);
				}
				break;
			}
			case 14:
			{
				htmltext = "32242-04.html";
				break;
			}
		}

		return htmltext;
	}

	/**
	 * This method is called when the {@code Npc} spawns.<br>
	 * It starts a quest timer for the NPC.<br>
	 * It checks if a {@code Player} is linked to the NPC and sends a message if they exist.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("CREATED_50", 50000, npc);
		Player player = npc.getVariables().getObject<Player>("player0");
		if (player != null)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.I_AM_LATE);
		}
	}

	/**
	 * This is the entry point for the {@code Katenar} script.<br>
	 * It initializes a new instance of the {@code Katenar} class.
	 * @param args Command line arguments passed to the program.
	 */

}
