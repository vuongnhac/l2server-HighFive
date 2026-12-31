#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Serves as the base class for all chambers within the Chambers of Delusion instance.<br>
 * It provides core functionality inherited from {@code InstanceScript} to manage chamber-specific logic.
 * @author GKR
 */
internal abstract class Chamber : InstanceScript
{
	// Items
	private const int ENRIA = 4042;
	private const int ASOFE = 4043;
	private const int THONS = 4044;
	private const int LEONARD = 9628;
	private const int DELUSION_MARK = 15311;

	// NPCs
	private readonly int ENTRANCE_GATEKEEPER;
	private readonly int ROOM_GATEKEEPER_FIRST;
	private readonly int ROOM_GATEKEEPER_LAST;
	private readonly int AENKINEL;
	private readonly int BOX;

	// Skills
	private static readonly SkillHolder SUCCESS_SKILL = new SkillHolder(5758, 1);
	private static readonly SkillHolder FAIL_SKILL = new SkillHolder(5376, 4);

	private const int ROOM_CHANGE_INTERVAL = 480; // 8 min
	private const int ROOM_CHANGE_RANDOM_TIME = 120; // 2 min

	// Instance restart time
	private const int RESET_HOUR = 6;
	private const int RESET_MIN = 30;

	// Following values vary between scripts
	private readonly int INSTANCEID;

	protected Location[] ROOM_ENTER_POINTS;

	// Misc
	private const string RETURN = "Chamber" + "_return";

	/**
	 * Initializes a new {@code Chamber} instance with specific IDs.<br>
	 * This constructor sets up the required NPCs and their associated interaction IDs.
	 * @param instanceId The unique identifier for this instance.
	 * @param entranceGKId The ID of the gatekeeper at the entrance.
	 * @param roomGKFirstId The starting ID of the room gatekeepers.
	 * @param roomGKLastId The ending ID of the room gatekeepers.
	 * @param aenkinelId The ID of the Aenkinel NPC.
	 * @param boxId The ID of the box object.
	 */
	protected Chamber(int instanceId, int entranceGKId, int roomGKFirstId, int roomGKLastId, int aenkinelId, int boxId) : base(instanceId)
	{

		INSTANCEID = instanceId;
		ENTRANCE_GATEKEEPER = entranceGKId;
		ROOM_GATEKEEPER_FIRST = roomGKFirstId;
		ROOM_GATEKEEPER_LAST = roomGKLastId;
		AENKINEL = aenkinelId;
		BOX = boxId;

		addStartNpc(ENTRANCE_GATEKEEPER);
		addTalkId(ENTRANCE_GATEKEEPER);
		for (int i = ROOM_GATEKEEPER_FIRST; i <= ROOM_GATEKEEPER_LAST; i++)
		{
			addStartNpc(i);
			addTalkId(i);
		}

		addKillId(AENKINEL);
		addAttackId(BOX);
		addSpellFinishedId(BOX);
		addEventReceivedId(BOX);
	}

	/**
	 * Checks if the current instance is a big chamber.<br>
	 * It returns {@code true} if the {@code INSTANCEID} is either {@code 131} or {@code 132}.<br>
	 * Otherwise, it returns {@code false}.
	 * @return {@code true} if the instance is a big chamber, {@code false} otherwise.
	 */
	private bool isBigChamber()
	{
		return ((INSTANCEID == 131) || (INSTANCEID == 132));
	}

	/**
	 * Checks if the current room is the boss room.<br>
	 * It compares the current room index to the last available point.
	 * @param world The {@code Instance} to check.
	 * @return {@code true} if it is the boss room, {@code false} otherwise.
	 */
	private bool isBossRoom(WorldInstance world)
	{
		return (world.getParameters().getInt("currentRoom", 0) == (ROOM_ENTER_POINTS.Length - 1));
	}

	/**
	 * Verifies if the {@code Player} meets all requirements to enter the instance.<br>
	 * Checks if the player is in a party and is the leader.<br>
	 * Validates that all members are at least level 80.<br>
	 * Ensures all members are within range and not on cooldown.
	 * @param player The {@code Player} attempting to enter.
	 * @return {@code true} if all conditions are met, otherwise {@code false}.
	 */
	protected bool checkConditions(Player player)
	{
		Party party = player.getParty();
		if (party == null)
		{
			player.sendPacket(SystemMessageId.YOU_ARE_NOT_CURRENTLY_IN_A_PARTY_SO_YOU_CANNOT_ENTER);
			return false;
		}

		if (party.getLeader() != player)
		{
			player.sendPacket(SystemMessageId.ONLY_A_PARTY_LEADER_CAN_MAKE_THE_REQUEST_TO_ENTER);
			return false;
		}

		foreach (Player partyMember in Each(party.getMembers()))
		{
			if (partyMember.getLevel() < 80)
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_S_LEVEL_DOES_NOT_CORRESPOND_TO_THE_REQUIREMENTS_FOR_ENTRY);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			if (!LocationUtil.checkIfInRange(1000, player, partyMember, true))
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.C1_IS_IN_A_LOCATION_WHICH_CANNOT_BE_ENTERED_THEREFORE_IT_CANNOT_BE_PROCESSED);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			if (isBigChamber())
			{
				long reentertime = InstanceManager.getInstance().getInstanceTime(partyMember, INSTANCEID);
				if (JSystem.currentTimeMillis() < reentertime)
				{
					SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
					sm.addPcName(partyMember);
					party.broadcastPacket(sm);
					return false;
				}
			}
		}

		return true;
	}

	/**
	 * Restricts the instance from being re-entered by players.<br>
	 * This method calculates the next available entry time based on a reset schedule.<br>
	 * It sends a system message to all online players in the world and updates their instance timers.
	 * @param world The {@code Instance} object to apply restrictions to.
	 */
	private void markRestriction(WorldInstance world)
	{
		if (world != null)
		{
			Calendar reenter = Calendar.getInstance();
			Calendar now = Calendar.getInstance();
			reenter.set(Calendar.MINUTE, RESET_MIN);
			reenter.set(Calendar.HOUR_OF_DAY, RESET_HOUR);
			if (reenter.before(now))
			{
				reenter.add(Calendar.DAY_OF_WEEK, 1);
			}

			// Set instance reenter time for all allowed players.
			world.setReenterTime(reenter.getTimeInMillis());
		}
	}

	/**
	 * Teleports all party members to a new room within the instance.<br>
	 * This method handles logic for choosing the next room based on chamber type and time limits.<br>
	 * It also updates the current room parameter and schedules future changes if applicable.
	 * @param world The {@code Instance} where the change occurs.
	 */
	protected void changeRoom(WorldInstance world)
	{
		Party party = world.getParameters().getObject<Party>("PartyInside");
		if (party == null)
		{
			return;
		}

		// Do nothing, if there are raid room of Sqare or Tower Chamber
		if (isBigChamber() && isBossRoom(world))
		{
			return;
		}

		int newRoom = world.getParameters().getInt("currentRoom", 0);
		// Teleport to raid room 10 min or lesser before instance end time for Tower and Square Chambers
		if (isBigChamber() && ((world.getEndTime() - JSystem.currentTimeMillis()) < 600000))
		{
			newRoom = ROOM_ENTER_POINTS.Length - 1;
		}
		// 10% chance for teleport to raid room if not here already for Northern, Southern, Western and Eastern Chambers
		else if (!isBigChamber() && !isBossRoom(world) && (getRandom(100) < 10))
		{
			newRoom = ROOM_ENTER_POINTS.Length - 1;
		}
		else
		{
			int currentRoom = world.getParameters().getInt("currentRoom", 0);
			while (newRoom == currentRoom) // Otherwise teleport to another room, except current.
			{
				newRoom = getRandom(ROOM_ENTER_POINTS.Length);
			}
		}

		foreach (Player partyMember in Each(party.getMembers()))
		{
			int instanceId = world.getId();
			if (instanceId == partyMember.getInstanceId())
			{
				partyMember.getAI().setIntentionIdle();
				teleportPlayer(partyMember, ROOM_ENTER_POINTS[newRoom], instanceId);
			}
		}

		world.setParameter("currentRoom", newRoom);

		// Do not schedule room change for Square and Tower Chambers, if raid room is reached
		if (isBigChamber() && isBossRoom(world))
		{
			world.setDuration((int) ((world.getEndTime() - JSystem.currentTimeMillis()) / 60000) + 20); // Add 20 min to instance time if raid room is reached
			foreach (Npc npc in Each(world.getNpcs()))
			{
				int npcId = npc.getId();
				if (npcId == ROOM_GATEKEEPER_LAST)
				{
					npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, npcId, NpcStringId.TWENTY_MINUTES_ARE_ADDED_TO_THE_REMAINING_TIME_IN_THE_INSTANT_ZONE));
				}
			}
		}
		else
		{
			scheduleRoomChange(world, false);
		}
	}

	/**
	 * Handles the logic for players entering a new area.<br>
	 * It removes items from members and gives them to the leader.<br>
	 * It also saves locations and updates instance permissions.<br>
	 * Finally, it calls {@code changeRoom} to move the party.
	 * @param world The {@code Instance} where the action occurs.
	 */
	private void enter(WorldInstance world)
	{
		Party party = world.getParameters().getObject<Party>("PartyInside");
		if (party == null)
		{
			return;
		}

		foreach (Player partyMember in Each(party.getMembers()))
		{
			if (hasQuestItems(partyMember, DELUSION_MARK))
			{
				takeItems(partyMember, DELUSION_MARK, -1);
			}

			if (party.isLeader(partyMember))
			{
				giveItems(partyMember, DELUSION_MARK, 1);
			}

			// Save location for teleport back into main hall
			partyMember.getVariables().set(RETURN, partyMember.getX() + ";" + partyMember.getY() + ";" + partyMember.getZ());

			partyMember.setInstanceById(world.getId());
			world.addAllowed(partyMember);
		}

		changeRoom(world);
	}

	/**
	 * Triggers an earthquake effect for players in the instance.<br>
	 * It checks if a {@code Party} exists within the world parameters.<br>
	 * If found, it sends an {@code Earthquake} packet to each member currently in this instance.
	 * @param world The {@code Instance} where the earthquake occurs.
	 */
	protected void earthQuake(WorldInstance world)
	{
		Party party = world.getParameters().getObject<Party>("PartyInside");
		if (party == null)
		{
			return;
		}

		foreach (Player partyMember in Each(party.getMembers()))
		{
			if (world.getId() == partyMember.getInstanceId())
			{
				partyMember.sendPacket(new Earthquake(partyMember.getX(), partyMember.getY(), partyMember.getZ(), 20, 10));
			}
		}
	}

	/**
	 * Handles logic when a {@code Player} enters the instance.<br>
	 * If it is the first entrance, it initializes party data and tasks.<br>
	 * Otherwise, it teleports the player to the next room.
	 * @param player The {@code Player} entering the instance.
	 * @param world The {@code Instance} where the action occurs.
	 * @param firstEntrance A boolean indicating if this is the first time the player enters.
	 */
	public override void onEnter(Player player, WorldInstance world, bool firstEntrance)
	{
		if (firstEntrance)
		{
			world.setParameter("PartyInside", player.getParty());
			StatSet @params = new StatSet();
			@params.set("world", world);
			startScriptTimer("BANISH_" + world.getId(), @params, 60000, 60000, null, player);
			enter(world);
		}
		else
		{
			teleportPlayer(player, ROOM_ENTER_POINTS[world.getParameters().getInt("currentRoom", 0)], world.getId());
		}
	}

	/**
	 * Handles the logic for a {@code Player} leaving an instance.<br>
	 * It teleports the player to the exit location or a saved return point.
	 * @param player The {@code Player} who is exiting the instance.
	 */
	protected void exitInstance(Player player)
	{
		if ((player == null) || !player.isOnline() || !player.isInInstance())
		{
			return;
		}

		WorldInstance instance = InstanceManager.getInstance().getInstance(player.getInstanceId());
		Location ret = instance.getExitLocation(player);
		string returnPoint = player.getVariables().getString(RETURN, null);
		if (returnPoint != null)
		{
			string[] coords = returnPoint.split(";");
			if (coords.Length == 3)
			{
				try
				{
					int x = JInteger.parseInt(coords[0]);
					int y = JInteger.parseInt(coords[1]);
					int z = JInteger.parseInt(coords[2]);
					ret = new Location(x, y, z);
				}
				catch (Exception e)
				{
					// Not important.
				}
			}
		}

		teleportPlayer(player, ret, 0);
	}

	/**
	 * Handles specific events triggered by an {@code Npc}.<br>
	 * This method processes logic for room changes, exiting the instance, and party checks.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} that triggered the event.
	 * @param player The {@code Player} who initiated the action.
	 * @return A string containing HTML text for the player or an empty string.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = "";
		WorldInstance world = npc.getWorldInstance();
		if ((player != null) && (world != null) && (npc.getId() >= ROOM_GATEKEEPER_FIRST) && (npc.getId() <= ROOM_GATEKEEPER_LAST))
		{
			Party party = player.getParty();
			switch (@event)
			{
				case "next_room":
				{
					if (party == null)
					{
						htmltext = getHtm(player, "data/scripts/instances/ChambersOfDelusion/no_party.html");
					}
					else if (party.getLeaderObjectId() != player.getObjectId())
					{
						htmltext = getHtm(player, "data/scripts/instances/ChambersOfDelusion/no_leader.html");
					}
					else if (hasQuestItems(player, DELUSION_MARK))
					{
						takeItems(player, DELUSION_MARK, 1);
						stopRoomChangeTask(world);
						changeRoom(world);
					}
					else
					{
						htmltext = getHtm(player, "data/scripts/instances/ChambersOfDelusion/no_item.html");
					}
					break;
				}
				case "go_out":
				{
					if (party == null)
					{
						htmltext = getHtm(player, "data/scripts/instances/ChambersOfDelusion/no_party.html");
					}
					else if (party.getLeaderObjectId() != player.getObjectId())
					{
						htmltext = getHtm(player, "data/scripts/instances/ChambersOfDelusion/no_leader.html");
					}
					else
					{
						stopRoomChangeTask(world);
						stopBanishTask(world);

						foreach (Player partyMember in Each(party.getMembers()))
						{
							exitInstance(partyMember);
						}

						world.finishInstance(0);
					}
					break;
				}
				case "look_party":
				{
					if ((party != null) && (party == world.getParameters().getObject<Party>("PartyInside")))
					{
						int currentRoom = world.getParameters().getInt("currentRoom", 0);
						teleportPlayer(player, ROOM_ENTER_POINTS[currentRoom], world.getId(), false);
					}
					break;
				}
			}
		}

		return htmltext;
	}

	public override void onTimerEvent(string @event, StatSet @params, Npc npc, Player player)
	{
		if (@event.startsWith("BANISH_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			WorldInstance instance = InstanceManager.getInstance().getInstance(world.getId());
			if ((instance == null) || ((instance.getEndTime() - JSystem.currentTimeMillis()) < 60000))
			{
				cancelScriptTimers("BANISH_" + world.getId());
			}
			else
			{
				foreach (Player pl in Each(instance.getPlayers()))
				{
					if ((pl != null) && pl.isOnline())
					{
						Party party = world.getParameters().getObject<Party>("PartyInside");
						if ((party == null) || !pl.isInParty() || (party != pl.getParty()))
						{
							exitInstance(pl);
						}
					}
				}
			}
		}
		else if (@event.startsWith("ROOM_CHANGE_"))
		{
			WorldInstance world = @params.getObject<WorldInstance>("world");
			try
			{
				earthQuake(world);
				ThreadPool.schedule(() => changeRoom(world), 5000);
			}
			catch (Exception e)
			{
				LOGGER.log(Level.WARNING, GetType().Name + " ChangeRoomTask exception : " + e.getMessage(), e);
			}
		}
	}

	/**
	 * Handles logic when a player or pet attacks an {@code Npc}.<br>
	 * This method checks if the {@code Npc} is near death and triggers special rewards.<br>
	 * Rewards are granted based on random chances if the {@code Npc} has less than 10% health.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isPet Whether the attack was performed by a pet.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isPet, Skill skill)
	{
		if (!npc.isBusy() && (npc.getCurrentHp() < (npc.getMaxHp() / 10)))
		{
			npc.setBusy(true);
			if (getRandom(100) < 25) // 25% chance to reward
			{
				if (getRandom(100) < 33)
				{
					npc.dropItem(attacker, ENRIA, 3);
				}

				if (getRandom(100) < 50)
				{
					npc.dropItem(attacker, THONS, 4);
				}

				if (getRandom(100) < 50)
				{
					npc.dropItem(attacker, ASOFE, 4);
				}

				if (getRandom(100) < 16)
				{
					npc.dropItem(attacker, LEONARD, 2);
				}

				npc.broadcastEvent("SCE_LUCKY", 2000, null);
				npc.doCast(SUCCESS_SKILL.getSkill());
			}
			else
			{
				npc.broadcastEvent("SCE_DREAM_FIRE_IN_THE_HOLE", 2000, null);
			}
		}
	}

	/**
	 * Handles specific events received between two {@code Npc} entities.<br>
	 * This method processes logic for custom event names like lucky or dream fire.
	 * @param eventName The name of the event being triggered.
	 * @param sender The {@code Npc} that initiated the event.
	 * @param receiver The {@code Npc} that will react to the event.
	 * @param reference The {@code WorldObject} associated with this interaction.
	 * @return Returns {@code null} after processing the event.
	 */
	public override string onEventReceived(string eventName, Npc sender, Npc receiver, WorldObject reference)
	{
		switch (eventName)
		{
			case "SCE_LUCKY":
			{
				receiver.setBusy(true);
				receiver.doCast(SUCCESS_SKILL.getSkill());
				break;
			}
			case "SCE_DREAM_FIRE_IN_THE_HOLE":
			{
				receiver.setBusy(true);
				receiver.doCast(FAIL_SKILL.getSkill());
				break;
			}
		}

		return null;
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It handles instance logic such as updating timers or spawning new objects.
	 * @param npc The {@code Npc} that was defeated.
	 * @param player The {@code Player} who dealt the killing blow.
	 * @param isPet Indicates if the kill was performed by a pet instead of the player.
	 */
	public override void onKill(Npc npc, Player player, bool isPet)
	{
		WorldInstance world = InstanceManager.getInstance().getPlayerInstance(player, false);
		if (world != null)
		{
			if (isBigChamber())
			{
				markRestriction(world); // Set reenter restriction
				if ((world.getEndTime() - JSystem.currentTimeMillis()) > 300000)
				{
					world.setDuration(5); // Finish instance in 5 minutes
				}
			}
			else
			{
				stopRoomChangeTask(world);
				scheduleRoomChange(world, true);
			}

			world.spawnGroup("boxes");
		}
	}

	/**
	 * This method is called when a {@code Skill} finishes casting.<br>
	 * It checks if the {@code Npc} is the {@code BOX} and the skill ID matches specific values.<br>
	 * If conditions are met, it causes the {@code Npc} to die.
	 * @param npc The {@code Npc} that performed or was affected by the skill.
	 * @param player The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if ((npc.getId() == BOX) && ((skill.getId() == 5376) || (skill.getId() == 5758)) && !npc.isDead())
		{
			npc.doDie(player);
		}
	}

	/**
	 * Handles the logic when a {@code Player} talks to an {@code Npc}.<br>
	 * It checks if the player meets requirements to enter the instance.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the talk.
	 * @return A string containing the dialogue response.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		getQuestState(player, true);

		if ((npcId == ENTRANCE_GATEKEEPER) && checkConditions(player))
		{
			enterInstance(player, npc, INSTANCEID);
		}

		return "";
	}

	/**
	 * Retrieves the {@code Party} object associated with the instance.<br>
	 * This method looks for a parameter named {@code PartyInside} in the {@code Instance}.
	 * @param world The {@code Instance} to check for the party.
	 * @return The {@code Party} object if it exists, otherwise {@code null}.
	 */
	protected Party getPartyInside(WorldInstance world)
	{
		return world.getParameters().getObject<Party>("PartyInside");
	}

	/**
	 * Schedules the next room change for a specific instance world.<br>
	 * It calculates the delay based on whether the current area is a boss room.<br>
	 * The task runs as a script timer.
	 * @param world The {@code Instance} where the change will occur.
	 * @param bossRoom A boolean indicating if the current room is a boss room.
	 */
	protected void scheduleRoomChange(WorldInstance world, bool bossRoom)
	{
		long nextInterval = bossRoom ? 60000 : (ROOM_CHANGE_INTERVAL + getRandom(ROOM_CHANGE_RANDOM_TIME)) * 1000;

		// Schedule next room change only if remaining time is enough
		if ((world.getEndTime() - JSystem.currentTimeMillis()) > nextInterval)
		{
			StatSet @params = new StatSet();
			@params.set("world", world);
			startScriptTimer("ROOM_CHANGE_" + world.getId(), @params, nextInterval - 5000, null, world.getFirstPlayer());
		}
	}

	/**
	 * Stops the active banish task for a specific world.
	 * @param world The {@code Instance} where the task should be stopped.
	 */
	protected void stopBanishTask(WorldInstance world)
	{
		cancelScriptTimers("BANISH_" + world.getId());
	}

	/**
	 * Stops the scheduled room change task for a specific world.
	 * @param world The {@code Instance} where the task should be stopped.
	 */
	protected void stopRoomChangeTask(WorldInstance world)
	{
		cancelScriptTimers("ROOM_CHANGE_" + world.getId());
	}
}
