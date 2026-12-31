#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for {@code Natives} NPCs.<br>
 * It handles their specific actions and interactions within the Hellbound area.
 * @author DS, GKR
 */
internal class Natives : WorldScript
{
	// NPCs
	private const int NATIVE = 32362;
	private const int INSURGENT = 32363;
	private const int TRAITOR = 32364;
	private const int INCASTLE = 32357;

	// Items
	private const int MARK_OF_BETRAYAL = 9676; // Mark of Betrayal
	private const int BADGES = 9674; // Darion's Badge

	// Misc
	private static readonly int[] DOORS = new int[] {
		19250003,
		19250004,
	};

	/**
	 * Initializes the {@code Natives} script.<br>
	 * This constructor registers various IDs for NPCs and events.<br>
	 * It sets up the initial talk, spawn, and start conditions.
	 */
	public Natives()
	{
		addFirstTalkId(NATIVE);
		addFirstTalkId(INSURGENT);
		addFirstTalkId(INCASTLE);
		addStartNpc(TRAITOR);
		addStartNpc(INCASTLE);
		addTalkId(TRAITOR);
		addTalkId(INCASTLE);
		addSpawnId(NATIVE);
	}

	/**
	 * Handles specific events for different NPC types.<br>
	 * This method processes logic for opening doors, freeing slaves, and npc deaths.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} interacting with the NPC.
	 * @return The HTML text to display, or {@code null} if no text is required.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		int npcId = npc.getId();
		if (npcId == TRAITOR)
		{
			if (@event.equalsIgnoreCase("open_door"))
			{
				if (getQuestItemsCount(player, MARK_OF_BETRAYAL) >= 10)
				{
					takeItems(player, MARK_OF_BETRAYAL, 10);
					npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.ALRIGHT_NOW_LEODAS_IS_YOURS);
					HellboundEngine.getInstance().updateTrust(-50, true);

					foreach (int doorId in Each(DOORS))
					{
						Door door = DoorData.getInstance().getDoor(doorId);
						if (door != null)
						{
							door.openMe();
						}
					}

					cancelScriptTimers("close_doors");
					startScriptTimer("close_doors", 1800000, npc, player); // 30 min
				}
				else if (hasQuestItems(player, MARK_OF_BETRAYAL))
				{
					htmltext = "32364-01.htm";
				}
				else
				{
					htmltext = "32364-02.htm";
				}
			}
		}
		else if (npcId == INCASTLE)
		{
			if (@event.equalsIgnoreCase("FreeSlaves"))
			{
				if (getQuestItemsCount(player, BADGES) >= 5)
				{
					takeItems(player, BADGES, 5);
					npc.setBusy(true); // Prevent Native from take items more, than once
					HellboundEngine.getInstance().updateTrust(100, true);
					htmltext = "32357-02.htm";
					startScriptTimer("delete_me", 3000, npc);
				}
				else
				{
					htmltext = "32357-02a.htm";
				}
			}
		}

		return htmltext;
	}

	/**
	 * Handles the timer events for different NPC types.<br>
	 * This method processes logic for closing doors, starving natives and freed slaves leaving.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} instance involved in the timer.
	 * @param player The {@code Player} involved in the timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		int npcId = npc.getId();
		if (npcId == TRAITOR)
		{
			if (@event.equalsIgnoreCase("close_doors"))
			{
				foreach (int doorId in Each(DOORS))
				{
					Door door = DoorData.getInstance().getDoor(doorId);
					if (door != null)
					{
						door.closeMe();
					}
				}
			}
		}
		else if ((npcId == NATIVE) && @event.equalsIgnoreCase("hungry_death"))
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.HUN_HUNGRY);
			npc.doDie(null);
		}
		else if (npcId == INCASTLE)
		{
			if (@event.equalsIgnoreCase("delete_me"))
			{
				npc.setBusy(false); // TODO: Does it really need?
				npc.getSpawn().decreaseCount(npc);
				npc.deleteMe();
			}
		}
	}

	/**
	 * Determines the correct dialogue file for an {@code Npc} when first spoken to by a {@code Player}.<br>
	 * The selection depends on the current hellbound level and specific NPC IDs.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return The filename of the HTML dialogue to display.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		string htmltext = null;
		int hellboundLevel = HellboundEngine.getInstance().getLevel();
		switch (npc.getId())
		{
			case NATIVE:
			{
				htmltext = hellboundLevel > 5 ? "32362-01.htm" : "32362.htm";
				break;
			}
			case INSURGENT:
			{
				htmltext = hellboundLevel > 5 ? "32363-01.htm" : "32363.htm";
				break;
			}
			case INCASTLE:
			{
				if (hellboundLevel < 9)
				{
					htmltext = "32357-01a.htm";
				}
				else if (hellboundLevel == 9)
				{
					htmltext = npc.isBusy() ? "32357-02.htm" : "32357-01.htm";
				}
				else
				{
					htmltext = "32357-01b.htm";
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It checks if the NPC is a native and starts a quest timer.<br>
	 * The timer only triggers if the current level is below 6.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		if ((npc.getId() == NATIVE) && (HellboundEngine.getInstance().getLevel() < 6))
		{
			startScriptTimer("hungry_death", 600000, npc);
		}
	}
}
