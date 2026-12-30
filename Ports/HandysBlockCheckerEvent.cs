#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the Handys Block Checker event.<br>
 * It manages the logic required to run the event script.
 * @authors BiggBoss, Gigiikun
 */
internal class HandysBlockCheckerEvent : WorldScript
{
	// Arena Managers
	private const int A_MANAGER_1 = 32521;
	private const int A_MANAGER_2 = 32522;
	private const int A_MANAGER_3 = 32523;
	private const int A_MANAGER_4 = 32524;

	/**
	 * Initializes the {@code HandysBlockCheckerEvent} script.<br>
	 * It registers the required first talk IDs.<br>
	 * It starts the participant queue in {@code HandysBlockCheckerManager}.
	 */
	public HandysBlockCheckerEvent()
	{
		addFirstTalkId(A_MANAGER_1, A_MANAGER_2, A_MANAGER_3, A_MANAGER_4);
		HandysBlockCheckerManager.getInstance().startUpParticipantsQueue();
	}

	/**
	 * Handles the logic when a {@code Player} talks to an {@code Npc} for the first time.<br>
	 * This method checks if the arena is full or currently being prepared.<br>
	 * If available, it adds the player to the arena and updates the game state.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return Returns {@code null} after processing the logic.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		if ((npc == null) || (player == null))
		{
			return null;
		}

		int arena = npc.getId() - A_MANAGER_1;
		if (eventIsFull(arena))
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_REGISTER_BECAUSE_CAPACITY_HAS_BEEN_EXCEEDED);
			return null;
		}

		if (HandysBlockCheckerManager.getInstance().arenaIsBeingUsed(arena))
		{
			player.sendPacket(SystemMessageId.THE_MATCH_IS_BEING_PREPARED_PLEASE_TRY_AGAIN_LATER);
			return null;
		}

		if (HandysBlockCheckerManager.getInstance().addPlayerToArena(player, arena))
		{
			ArenaParticipantsHolder holder = HandysBlockCheckerManager.getInstance().getHolder(arena);
			player.sendPacket(new ExCubeGameTeamList(holder.getRedPlayers(), holder.getBluePlayers(), arena));
			if ((holder.getBlueTeamSize() >= GeneralConfig.MIN_BLOCK_CHECKER_TEAM_MEMBERS) && (holder.getRedTeamSize() >= GeneralConfig.MIN_BLOCK_CHECKER_TEAM_MEMBERS))
			{
				holder.updateEvent();
				holder.broadCastPacketToTeam(new ExCubeGameRequestReady());
				holder.broadCastPacketToTeam(new ExCubeGameChangeTimeToStart(10));
			}
		}

		return null;
	}

	/**
	 * Checks if a specific arena has reached its maximum capacity.<br>
	 * It returns {@code true} if there are exactly 12 players in the arena.<br>
	 * Otherwise, it returns {@code false}.
	 * @param arena The unique identifier for the arena to check.
	 * @return {@code true} if the arena is full, {@code false} otherwise.
	 */
	private bool eventIsFull(int arena)
	{
		return HandysBlockCheckerManager.getInstance().getHolder(arena).getAllPlayers().size() == 12;
	}

	/**
	 * This is the main entry point for the application.<br>
	 * It checks if the block checker event is enabled in {@code GeneralConfig}.<br>
	 * If enabled, it initializes a new {@code HandysBlockCheckerEvent} instance.
	 * @param args Command line arguments passed to the program.
	 */

}
