#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Manages the validation of blocks within game instances.<br>
 * This class ensures that {@code Block} entities are correctly placed and accessible.<br>
 * It handles various checks to maintain game world integrity.
 * @author BiggBoss
 */
internal class BlockCheckerManager
{

	// The object which holds all basic members info.
	protected ArenaParticipantsHolder _holder;

	// Maps to hold player of each team and his points.
	protected Map<Player, int> _redTeamPoints = new();
	protected Map<Player, int> _blueTeamPoints = new();

	// The initial points of the event.
	protected int _redPoints = 15;
	protected int _bluePoints = 15;

	// Current used arena
	protected int _arena = -1;

	// All blocks
	protected readonly Set<SpawnPoint> _spawns = new();

	// Sets if the red team won the event at the end of this (used for packets).
	protected bool _isRedWinner;

	// Time when the event starts. Used on packet sending.
	protected long _startedTime;

	// The required arena coordinates are Arena X: team1X, team1Y, team2X, team2Y, ArenaCenterX, and ArenaCenterY.
	protected static readonly int[][] _arenaCoordinates = new int[][] {
		// @formatter:off
		// Arena 0 - Team 1 XY, Team 2 XY - CENTER XY
		new int[] { -58368, -62745, -57751, -62131, -58053, -62417 },
		// Arena 1 - Team 1 XY, Team 2 XY - CENTER XY
		new int[] { -58350, -63853, -57756, -63266, -58053, -63551 },
		// Arena 2 - Team 1 XY, Team 2 XY - CENTER XY
		new int[] { -57194, -63861, -56580, -63249, -56886, -63551 },
		// Arena 3 - Team 1 XY, Team 2 XY - CENTER XY
		new int[] { -57200, -62727, -56584, -62115, -56850, -62391 }
		// @formatter:on
	};

	// Common z coordinate
	private const int Z_COORD = -2405;

	// List of dropped items in event (for later deletion).
	protected readonly Set<DroppedItem> _drops = new();

	// Default arena
	private const int DEFAULT_ARENA = -1;

	// Event is started
	protected bool _isStarted = false;

	// Event end
	protected ScheduledFuture _task;

	// Preserve from exploit reward by logging out.
	protected bool _abnormalEnd = false;

	/**
	 * Initializes a new instance of the {@code BlockCheckerManager}.<br>
	 * This constructor sets up the initial points for all players in the arena.<br>
	 * It also validates and assigns the specific arena ID.
	 * @param holder The {@code ArenaParticipantsHolder} containing the participants.
	 * @param arena The unique identifier for the current arena.
	 */
	public BlockCheckerManager(ArenaParticipantsHolder holder, int arena)
	{
		_holder = holder;
		if ((arena > -1) && (arena < 4))
		{
			_arena = arena;
		}

		foreach (Player player in Each(holder.getRedPlayers()))
		{
			_redTeamPoints.put(player, 0);
		}

		foreach (Player player in Each(holder.getBluePlayers()))
		{
			_blueTeamPoints.put(player, 0);
		}
	}

	/**
	 * Updates the player information when the arena starts.<br>
	 * This method initializes the data within the {@code ArenaParticipantsHolder}.
	 * @param holder The {@code ArenaParticipantsHolder} to be updated.
	 */
	public void updatePlayersOnStart(ArenaParticipantsHolder holder)
	{
		_holder = holder;
	}

	/**
	 * Retrieves the current holder of arena participants.<br>
	 * This method returns the internal {@code ArenaParticipantsHolder} object.
	 * @return the {@code ArenaParticipantsHolder} associated with this manager.
	 */
	public ArenaParticipantsHolder getHolder()
	{
		return _holder;
	}

	/**
	 * Retrieves the unique identifier for the current arena.<br>
	 * This value is used to distinguish between different active game instances.
	 * @return The {@code int} ID of the arena.
	 */
	public int getArena()
	{
		return _arena;
	}

	/**
	 * Returns the time when the event started.<br>
	 * The value is returned as a {@code long}.
	 * @return The starting timestamp of the event.
	 */
	public long getStarterTime()
	{
		return _startedTime;
	}

	/**
	 * Retrieves the current number of points for the red team.<br>
	 * This method is synchronized to ensure thread safety.
	 * @return the total amount of {@code int} points held by the red team.
	 */
	public int getRedPoints()
	{
		lock (this)
		{
			return _redPoints;
		}
	}

	/**
	 * Retrieves the current number of blue points.<br>
	 * This method is synchronized to ensure thread safety.
	 * @return The total count of {@code bluePoints}.
	 */
	public int getBluePoints()
	{
		lock (this)
		{
			return _bluePoints;
		}
	}

	/**
	 * Retrieves the current points for a specific player based on their team.<br>
	 * It checks if the player belongs to either the red or blue team.<br>
	 * If the player is not found in any team, it returns 0.
	 * @param player The {@code Player} object to check.
	 * @param isRed A boolean where {@code true} indicates the red team and {@code false} indicates the blue team.
	 * @return The integer score of the player for the specified team.
	 */
	public int getPlayerPoints(Player player, bool isRed)
	{
		if (!_redTeamPoints.containsKey(player) && !_blueTeamPoints.containsKey(player))
		{
			return 0;
		}

		if (isRed)
		{
			return _redTeamPoints.getOrDefault(player, 0);
		}

		return _blueTeamPoints.getOrDefault(player, 0);
	}

	/**
	 * Increases the score for a specific player based on their team.<br>
	 * This method updates both individual and total team points.<br>
	 * It handles point adjustments for red and blue teams.
	 * @param player The {@code Player} whose points will be increased.
	 * @param team The team identifier where {@code 0} represents the red team and any other value represents the blue team.
	 */
	public void increasePlayerPoints(Player player, int team)
	{
		if (player == null)
		{
			return;
		}

		if (team == 0)
		{
			int points = _redTeamPoints.getOrDefault(player, 0) + 1;
			_redTeamPoints.put(player, points);
			_redPoints++;
			_bluePoints--;
		}
		else
		{
			int points = _blueTeamPoints.getOrDefault(player, 0) + 1;
			_blueTeamPoints.put(player, points);
			_bluePoints++;
			_redPoints--;
		}
	}

	/**
	 * Adds a new item to the drop list.<br>
	 * This method checks if the provided {@code Item} is not {@code null}.<br>
	 * If it is valid, the item is added to the internal collection.
	 * @param item The {@code Item} instance to be added to the drops.
	 */
	public void addNewDrop(DroppedItem item)
	{
		if (item != null)
		{
			_drops.add(item);
		}
	}

	/**
	 * Checks if the game event has started.<br>
	 * Returns {@code true} if the event is currently active.<br>
	 * Returns {@code false} otherwise.
	 * @return The current start status of the event.
	 */
	public bool isStarted()
	{
		return _isStarted;
	}

	/**
	 * Sends a packet to all players in the current arena.<br>
	 * This updates their view of the relationship with the specified {@code Player}.
	 * @param plr The player whose relation status is being updated.
	 */
	protected void broadcastRelationChanged(Player plr)
	{
		foreach (Player p in Each(_holder.getAllPlayers()))
		{
			p.sendPacket(new RelationChanged(plr, plr.getRelation(p), plr.isAutoAttackable(p)));
		}
	}

	/**
	 * Stops the current event due to an unexpected error.<br>
	 * Sets the {@code _isStarted} flag to {@code false}.<br>
	 * Cancels any active tasks and triggers the {@code EndEvent} task.<br>
	 * Marks the event as having ended abnormally.
	 */
	public void endEventAbnormally()
	{
		try
		{
			lock (this)
			{
				_isStarted = false;
				if (_task != null)
				{
					_task.cancel(true);
				}

				_abnormalEnd = true;
				ThreadPool.execute(new EndEvent(this).run);
			}
		}
		catch (Exception e)
		{
			LOGGER.log(Level.SEVERE, "Could not end Block Checker event at " + _arena, e);
		}
	}

	/**
	 * This inner class set ups all player and arena parameters to start the event
	 */
	internal void startEvent()
	{
		new StartEvent(this).run();
	}

	internal sealed class StartEvent(BlockCheckerManager e)
	{
		// In event used skills
		public readonly Skill _freeze = SkillData.getInstance().getSkill(6034, 1);
		public readonly Skill _transformationRed = SkillData.getInstance().getSkill(6035, 1);
		public readonly Skill _transformationBlue = SkillData.getInstance().getSkill(6036, 1);

		// Common and unparametizer packet
		public readonly ExCubeGameCloseUI _closeUserInterface = new ExCubeGameCloseUI();


		/**
		 * Will set up all player parameters and port them to their respective location based on their teams
		 */
		public void setUpPlayers()
		{
			// Set current arena as being used.
			HandysBlockCheckerManager.getInstance().setArenaBeingUsed(e._arena);

			// Initialize packets avoiding create a new one per player.
			e._redPoints = e._spawns.size() / 2;
			e._bluePoints = e._spawns.size() / 2;
			ExCubeGameChangePoints initialPoints = new ExCubeGameChangePoints(300, e._bluePoints, e._redPoints);
			ExCubeGameExtendedChangePoints clientSetUp;
			foreach (Player player in Each(e._holder.getAllPlayers()))
			{
				if (player == null)
				{
					continue;
				}

				// Send the secret client packet set up.
				bool isRed = e._holder.getRedPlayers().contains(player);
				clientSetUp = new ExCubeGameExtendedChangePoints(300, e._bluePoints, e._redPoints, isRed, player, 0);
				player.sendPacket(clientSetUp);

				player.sendPacket(ActionFailed.STATIC_PACKET);

				// Teleport Player - Array access.
				// Team 0 * 2 = 0; 0 = 0, 0 + 1 = 1.
				// Team 1 * 2 = 2; 2 = 2, 2 + 1 = 3
				int tc = e._holder.getPlayerTeam(player) * 2;

				// Get x and y coordinates.
				int x = _arenaCoordinates[e._arena][tc];
				int y = _arenaCoordinates[e._arena][tc + 1];
				player.teleToLocation(x, y, Z_COORD);

				// Set the player team.
				if (isRed)
				{
					e._redTeamPoints.put(player, 0);
					player.setTeam(Team.RED);
				}
				else
				{
					e._blueTeamPoints.put(player, 0);
					player.setTeam(Team.BLUE);
				}

				player.stopAllEffects();

				if (player.hasSummon())
				{
					player.getSummon().unSummon(player);
				}

				// Give the player start up effects.
				// Freeze
				_freeze.applyEffects(player, player);

				// Transformation
				if (e._holder.getPlayerTeam(player) == 0)
				{
					_transformationRed.applyEffects(player, player);
				}
				else
				{
					_transformationBlue.applyEffects(player, player);
				}

				// Set the current player arena.
				player.setBlockCheckerArena(e._arena);
				player.setInsideZone(ZoneId.PVP, true);

				// Send needed packets
				player.sendPacket(initialPoints);
				player.sendPacket(_closeUserInterface);

				// ExBasicActionList
				player.sendPacket(ExBasicActionList.STATIC_PACKET);
				e.broadcastRelationChanged(player);
			}
		}

		public void run()
		{
			// Wrong arena passed, stop event.
			if (e._arena == -1)
			{
				LOGGER.severe("Could not set up the arena Id for the Block Checker event, cancelling event...");
				return;
			}

			e._isStarted = true;

			// Spawn the blocks
			ThreadPool.execute(new SpawnRound(e, 16, 1).run);

			// Start up player parameters.
			setUpPlayers();

			// Set the started time.
			e._startedTime = JSystem.currentTimeMillis() + 300000;
		}
	}

	/**
	 * This class spawns the second round of boxes and schedules the event end
	 */
	public sealed class SpawnRound(BlockCheckerManager e, int _numOfBoxes, int _round)
	{

		public void run()
		{
			if (!e._isStarted)
			{
				return;
			}

			switch (_round)
			{
				case 1: // Schedule second spawn round
				{
					e._task = ThreadPool.schedule(new SpawnRound(e, 20, 2).run, 60000);
					break;
				}
				case 2: // Schedule third spawn round
				{
					e._task = ThreadPool.schedule(new SpawnRound(e, 14, 3).run, 60000);
					break;
				}
				case 3: // Schedule Event End Count Down
				{
					e._task = ThreadPool.schedule(new EndEvent(e).run, 180000);
					break;
				}
			}

			// random % 2, if == 0 will spawn a red block
			// if != 0, will spawn a blue block
			byte random = 2;

			// Spawn blocks
			try
			{
				// Creates 50 new blocks
				for (int i = 0; i < _numOfBoxes; i++)
				{
					SpawnPoint spawn = new SpawnPoint(18672);
					spawn.setXYZ(_arenaCoordinates[e._arena][4] + Rnd.get(-400, 400), _arenaCoordinates[e._arena][5] + Rnd.get(-400, 400), Z_COORD);
					spawn.setAmount(1);
					spawn.setHeading(1);
					spawn.setRespawnDelay(1);
					SpawnTable.getInstance().addSpawn(spawn);
					spawn.init();
					Npc block = spawn.getLastSpawn();

					// switch color
					block.setRed((random % 2) == 0);
					block.disableCoreAI(true);
					e._spawns.add(spawn);
					random++;
				}
			}
			catch (Exception ex)
			{
				LOGGER.warning(GetType().Name + ": " + ex.getMessage());
			}

			// Spawn the block carrying girl.
			if ((_round == 1) || (_round == 2))
			{
				try
				{
					SpawnPoint girlSpawn = new SpawnPoint(18676);
					girlSpawn.setXYZ(_arenaCoordinates[e._arena][4] + Rnd.get(-400, 400), _arenaCoordinates[e._arena][5] + Rnd.get(-400, 400), Z_COORD);
					girlSpawn.setAmount(1);
					girlSpawn.setHeading(1);
					girlSpawn.setRespawnDelay(1);
					SpawnTable.getInstance().addSpawn(girlSpawn);
					girlSpawn.init();

					// Schedule his deletion after 9 secs of spawn.
					ThreadPool.schedule(new CarryingGirlUnspawn(girlSpawn).run, 9000);
				}
				catch (Exception ex)
				{
					LOGGER.warning("Could not Spawn Block Checker NPCs! Wrong instance type at npc table?");
					LOGGER.warning(GetType().Name + ": " + ex.getMessage());
				}
			}

			e._redPoints += _numOfBoxes / 2;
			e._bluePoints += _numOfBoxes / 2;
			e._holder.broadCastPacketToTeam(new ExCubeGameChangePoints((int) ((e._startedTime - JSystem.currentTimeMillis()) / 1000), e.getBluePoints(), e.getRedPoints()));
		}
	}

	public sealed class CarryingGirlUnspawn(SpawnPoint _spawn)
	{

		public void run()
		{
			if (_spawn == null)
			{
				LOGGER.warning("HBCE: Block Carrying Girl is null");
				return;
			}

			SpawnTable.getInstance().removeSpawn(_spawn);
			_spawn.stopRespawn();
			_spawn.getLastSpawn().deleteMe();
		}
	}


	/**
	 * This class erase all event parameters on player and port them back near Handy. Also, unspawn blocks, runs a garbage collector and set as free the used arena
	 */
	public sealed class EndEvent(BlockCheckerManager e)
	{
		// Garbage collector and arena free setter.
		public void clearMe()
		{
			HandysBlockCheckerManager.getInstance().clearPaticipantQueueByArenaId(e._arena);
			e._holder.clearPlayers();
			e._blueTeamPoints.clear();
			e._redTeamPoints.clear();
			HandysBlockCheckerManager.getInstance().setArenaFree(e._arena);

			foreach (SpawnPoint spawn in Each(e._spawns))
			{
				spawn.stopRespawn();
				spawn.getLastSpawn().deleteMe();
				SpawnTable.getInstance().removeSpawn(spawn);
			}

			e._spawns.clear();

			foreach (DroppedItem item in Each(e._drops))
			{
				// npe
				if (item == null)
				{
					continue;
				}

				// a player has it, it will be deleted later
				if (!item.isSpawned() || (item.getOwnerId() != 0))
				{
					continue;
				}

				item.decayMe();
				// World.removeObject(item); // redundant - decayMe() already calls World.removeObject
			}

			e._drops.clear();
		}

		/**
		 * Reward players after event. Tie - No Reward
		 */
		public void rewardPlayers()
		{
			if (e._redPoints == e._bluePoints)
			{
				return;
			}

			e._isRedWinner = e._redPoints > e._bluePoints;
			if (e._isRedWinner)
			{
				rewardAsWinner(true);
				rewardAsLooser(false);
				SystemMessage msg = new SystemMessage(SystemMessageId.THE_C1_TEAM_HAS_WON);
				msg.addString("Red Team");
				e._holder.broadCastPacketToTeam(msg);
			}
			else if (e._bluePoints > e._redPoints)
			{
				rewardAsWinner(false);
				rewardAsLooser(true);
				SystemMessage msg = new SystemMessage(SystemMessageId.THE_C1_TEAM_HAS_WON);
				msg.addString("Blue Team");
				e._holder.broadCastPacketToTeam(msg);
			}
			else
			{
				rewardAsLooser(true);
				rewardAsLooser(false);
			}
		}

		/**
		 * Reward the specified team as a winner team 1) Higher score - 8 extra 2) Higher score - 5 extra
		 * @param isRed
		 */
		public void rewardAsWinner(bool isRed)
		{
			Map<Player, int> tempPoints = isRed ? e._redTeamPoints : e._blueTeamPoints;

			// Main give
			foreach (Entry<Player, int> points in Each(tempPoints.entrySet().ToArray()))
			{
				if (points.getKey() == null)
				{
					continue;
				}

				if (points.getValue() >= 10)
				{
					points.getKey().addItem(ItemProcessType.QUEST, 13067, 2, points.getKey(), true);
				}
				else
				{
					tempPoints.remove(points.getKey());
				}
			}

			int first = 0;
			int second = 0;
			Player winner1 = null;
			Player winner2 = null;
			foreach (Entry<Player, int> entry in Each(tempPoints.entrySet().ToArray()))
			{
				Player pc = entry.getKey();
				int pcPoints = entry.getValue();
				if (pcPoints > first)
				{
					// Move old data
					second = first;
					winner2 = winner1;

					// Set new data
					first = pcPoints;
					winner1 = pc;
				}
				else if (pcPoints > second)
				{
					second = pcPoints;
					winner2 = pc;
				}
			}

			if (winner1 != null)
			{
				winner1.addItem(ItemProcessType.QUEST, 13067, 8, winner1, true);
			}

			if (winner2 != null)
			{
				winner2.addItem(ItemProcessType.QUEST, 13067, 5, winner2, true);
			}
		}

		/**
		 * Will reward the looser team with the predefined rewards Player got >= 10 points: 2 coins Player got < 10 points: 0 coins
		 * @param isRed
		 */
		public void rewardAsLooser(bool isRed)
		{
			foreach (Entry<Player, int> entry in Each((isRed ? e._redTeamPoints : e._blueTeamPoints).entrySet()))
			{
				Player player = entry.getKey();
				if ((player != null) && (entry.getValue() >= 10))
				{
					player.addItem(ItemProcessType.QUEST, 13067, 2, player, true);
				}
			}
		}

		/**
		 * Teleport players back, give status back and send final packet
		 */
		public void setPlayersBack()
		{
			ExCubeGameEnd end = new ExCubeGameEnd(e._isRedWinner);
			foreach (Player player in Each(e._holder.getAllPlayers()))
			{
				if (player == null)
				{
					continue;
				}

				player.stopAllEffects();

				// Remove team aura
				player.setTeam(Team.NONE);

				// Set default arena
				player.setBlockCheckerArena(DEFAULT_ARENA);

				// Untransform.
				player.untransform();

				// Remove the event items.
				PlayerInventory inv = player.getInventory();
				if (inv.getItemByItemId(13787) != null)
				{
					inv.destroyItemByItemId(ItemProcessType.DESTROY, 13787, inv.getInventoryItemCount(13787, 0), player, player);
				}

				if (inv.getItemByItemId(13788) != null)
				{
					inv.destroyItemByItemId(ItemProcessType.DESTROY, 13788, inv.getInventoryItemCount(13788, 0), player, player);
				}

				e.broadcastRelationChanged(player);

				// Teleport Back
				player.teleToLocation(-57478, -60367, -2370);
				player.setInsideZone(ZoneId.PVP, false);

				// Send end packet
				player.sendPacket(end);
				player.broadcastUserInfo();
			}
		}

		public void run()
		{
			if (!e._abnormalEnd)
			{
				rewardPlayers();
			}

			setPlayersBack();
			clearMe();
			e._isStarted = false;
			e._abnormalEnd = false;
		}
	}
}
