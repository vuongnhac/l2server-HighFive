#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the script logic for the Warriors Mounted Troop instance in the Gracia Seed of Destruction area.<br>
 * It manages the spawning and behavior of mounted troops within this specific instance zone.
 * @author Lomka, Mobius
 */
internal class WarriorsMountedTroop : InstanceScript
{
	private const int TEMPLATE_ID = 125;
	private const int MAX_PLAYERS = 9;
	private const int MIN_LEVEL = 75;
	private const int EDRIC = 32527;

	private const int DEFEATED_TROOPS_WHITE_DRAGON_LEADER = 18785;
	private const int DEFEATED_TROOPS_INFANTRY = 18786;
	private const int DEFEATED_TROOPS_HEALER = 18790;
	private const int DEFEATED_TROOPS_BATALION_COMMANDER = 18784;
	private const int DEFEATED_TROOPS_COMMANDER = 18783;
	private const int DEFEATED_TROOPS_MAGICIAN = 18788;

	private const int DOORMAN = DEFEATED_TROOPS_WHITE_DRAGON_LEADER;

	private const int REMNANT_MACHINE = 18703;
	private const int SEED_CONTROLLER = 32602;

	private static readonly int[] DOORS = new int[] {
		12240001,
		12240002
	};

	private static readonly Location ENTER_TELEPORT_LOC = new Location(-242754, 219982, -10011);
	private static readonly Location DOORMAN_SPAWN_LOC = new Location(-239504, 219984, -10112, 32767);
	private static readonly Location REMNANT_MACHINE_LOC = new Location(-238320, 219983, -10112, 0);

	private readonly PolygonTerritory _hallZone1 = new PolygonTerritory(1);
	private readonly PolygonTerritory _hallZone2 = new PolygonTerritory(2);

	private static readonly Map<int, int> HALL_1_SPAWNS = new();
	static WarriorsMountedTroop()
	{
		{
		HALL_1_SPAWNS.put(DEFEATED_TROOPS_WHITE_DRAGON_LEADER, 1);
		HALL_1_SPAWNS.put(DEFEATED_TROOPS_INFANTRY, 3);
		HALL_1_SPAWNS.put(DEFEATED_TROOPS_HEALER, 2);
		HALL_1_SPAWNS.put(DEFEATED_TROOPS_BATALION_COMMANDER, 3);
		HALL_1_SPAWNS.put(DEFEATED_TROOPS_COMMANDER, 1);
	}
		{
		HALL_2_SPAWNS.put(DEFEATED_TROOPS_BATALION_COMMANDER, 3);
		HALL_2_SPAWNS.put(DEFEATED_TROOPS_MAGICIAN, 3);
		HALL_2_SPAWNS.put(DEFEATED_TROOPS_INFANTRY, 1);
	}
	}

	private static readonly Map<int, int> HALL_2_SPAWNS = new();

	private static readonly int[][] HALL_ZONE_1_COORDINATES = new int[][] {
		// @formatter:off
		new int[] {-240766, 219168, -10178, -9978},
		new int[] {-240755, 220795, -10178, -9978},
		new int[] {-240667, 220889, -10178, -9978},
		new int[] {-239595, 220886, -10178, -9978},
		new int[] {-239487, 220765, -10178, -9978},
		new int[] {-239490, 219170, -10178, -9978},
		new int[] {-239583, 219059, -10178, -9978},
		new int[] {-240665, 219065, -10178, -9978},
	};

	private static readonly int[][] HALL_ZONE_2_COORDINATES = new int[][] {
		new int[] {-238353, 219165, -10175, -9975},
		new int[] {-238340, 220788, -10175, -9975},
		new int[] {-238431, 220888, -10175, -9975},
		new int[] {-238933, 220890, -10175, -9975},
		new int[] {-239027, 220789, -10175, -9975},
		new int[] {-239034, 219195, -10175, -9975},
		new int[] {-238924, 219067, -10175, -9975},
		new int[] {-238445, 219065, -10175, -9975},
		// @formatter:on
	};

	/**
	 * Initializes the {@code WarriorsMountedTroop} instance script.<br>
	 * This constructor sets up starting NPCs and kill IDs.<br>
	 * It also defines the coordinates for the hall zones.
	 */
	public WarriorsMountedTroop() : base(TEMPLATE_ID)
	{

		addStartNpc(EDRIC);
		addTalkId(EDRIC);
		addKillId(DOORMAN, REMNANT_MACHINE);
		foreach (int[] coord in Each(HALL_ZONE_1_COORDINATES))
		{
			_hallZone1.add(coord[0], coord[1], coord[2], coord[3], 0);
		}

		foreach (int[] coord in Each(HALL_ZONE_2_COORDINATES))
		{
			_hallZone2.add(coord[0], coord[1], coord[2], coord[3], 0);
		}
	}

	/**
	 * Handles specific events triggered within the instance.<br>
	 * This method processes logic for entering the area or interacting with NPCs.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} involved in the event.
	 * @param player The {@code Player} who triggered the event.
	 * @return A string representing the HTML message or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "enter":
			{
				if ((npc.getId() == EDRIC) && checkConditions(player))
				{
					foreach (Player partyMember in Each(player.getParty().getMembers()))
					{
						enterInstance(partyMember, npc, TEMPLATE_ID);
						InstanceManager.getInstance().setReenterPenalty(partyMember.getObjectId(), TEMPLATE_ID, JSystem.currentTimeMillis() + 86400000); // 24 hours
					}

					return "32527-entrance.html";
				}
				break;
			}
		}

		return null;
	}

	/**
	 * Handles the timers of the instance script.<br>
	 * It opens the doors when the door man is killed.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} involved in the timer.
	 * @param player The {@code Player} involved in the timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "DOORMAN_KILLED":
			{
				int npcInstanceId = npc.getInstanceId();
				openDoor(DOORS[0], npcInstanceId);
				openDoor(DOORS[1], npcInstanceId);
				break;
			}
		}
	}

	/**
	 * Verifies if the {@code Player} meets all requirements to enter the instance.<br>
	 * Checks for party membership, leader status, and player limits.<br>
	 * Validates member levels, proximity, cooldowns, and transformation states.
	 * @param player The {@code Player} attempting to enter the instance.
	 * @return {@code true} if all conditions are met; {@code false} otherwise.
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

		if (party.getMemberCount() > MAX_PLAYERS)
		{
			player.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_DUE_TO_THE_PARTY_HAVING_EXCEEDED_THE_LIMIT);
			return false;
		}

		foreach (Player partyMember in Each(party.getMembers()))
		{
			if (partyMember.getLevel() < MIN_LEVEL)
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

			if (JSystem.currentTimeMillis() < InstanceManager.getInstance().getInstanceTime(partyMember, TEMPLATE_ID))
			{
				NpcHtmlMessage packet = new NpcHtmlMessage();
				packet.setHtml(getHtm(player, "32527-instance-lock.html"));
				player.sendPacket(packet);

				SystemMessage sm = new SystemMessage(SystemMessageId.C1_MAY_NOT_RE_ENTER_YET);
				sm.addPcName(partyMember);
				party.broadcastPacket(sm);
				return false;
			}

			if (partyMember.isFlyingMounted())
			{
				partyMember.sendPacket(SystemMessageId.YOU_CANNOT_ENTER_A_SEED_WHILE_IN_A_FLYING_TRANSFORMATION_STATE);
				return false;
			}
		}

		return true;
	}

	/**
	 * Handles logic when a player enters the instance.<br>
	 * It adds the player to the allowed list of the {@code Instance}.<br>
	 * If it is the first entrance, it spawns initial mobs and sets up the environment.
	 * @param player The {@code Player} entering the instance.
	 * @param world The {@code Instance} where the action occurs.
	 * @param firstEntrance A boolean indicating if this is the player's first time entering.
	 */
	public override void onEnter(Player player, WorldInstance world, bool firstEntrance)
	{
		world.addAllowed(player);
		if (firstEntrance)
		{
			Party party = player.getParty();
			int worldInstanceId = world.getId();
			Npc doorMan = (Npc) addSpawn(DOORMAN, DOORMAN_SPAWN_LOC, false, 0, false, worldInstanceId);
			doorMan.setRandomWalking(true);
			world.setParameter("doorMan", doorMan);

			Npc remnantMachine = (Npc) addSpawn(REMNANT_MACHINE, REMNANT_MACHINE_LOC, false, 0, false, worldInstanceId);
			remnantMachine.disableCoreAI(true);
			remnantMachine.setImmobilized(true);
			world.setParameter("remnantMachine", remnantMachine);

			// Spawn mobs in the 1st hall.
			foreach (Entry<int, int> entry in Each(HALL_1_SPAWNS.entrySet()))
			{
				for (int i = 0; i < entry.getValue(); i++)
				{
					Location location = _hallZone1.getRandomPoint();
					location.setHeading(getRandom(65536));
					Npc spawn = (Npc) addSpawn(entry.getKey(), location, false, 0, false, worldInstanceId);
					spawn.setRandomWalking(true);
				}
			}

			// Spawn mobs in the 2nd hall.
			foreach (Entry<int, int> entry in Each(HALL_2_SPAWNS.entrySet()))
			{
				for (int i = 0; i < entry.getValue(); i++)
				{
					Location location = _hallZone2.getRandomPoint();
					location.setHeading(getRandom(65536));
					Npc spawn = (Npc) addSpawn(entry.getKey(), location, false, 0, false, worldInstanceId);
					spawn.setRandomWalking(true);
				}
			}

			// Spawn temporary teleporter.
			addSpawn(SEED_CONTROLLER, ENTER_TELEPORT_LOC, false, 0, false, worldInstanceId);
			closeDoor(DOORS[0], worldInstanceId);
			closeDoor(DOORS[1], worldInstanceId);

			if (party != null)
			{
				foreach (Player players in Each(party.getMembers()))
				{
					QuestState qs = players.getQuestState("Q00693_DefeatingDragonkinRemnants");
					if (qs != null)
					{
						qs.set("difficulty", 3);
						qs.setMemoState(2);
						qs.set("members", party.getMemberCount());
						world.addAllowed(players);
						teleportPlayer(players, ENTER_TELEPORT_LOC, worldInstanceId, true);
					}
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles specific logic for the door man and remnant machines.<br>
	 * It updates quest states and instance timers based on the kill.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the {@code Npc} was a summoned entity.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		WorldInstance world = InstanceManager.getInstance().getInstance(npc.getInstanceId());
		if (world == null)
		{
			return;
		}

		Npc doorMan = world.getParameters().getObject<Npc>("doorMan");
		if (npc == doorMan)
		{
			startScriptTimer("DOORMAN_KILLED", 2000, npc);
		}

		if (npc.getId() == REMNANT_MACHINE)
		{
			foreach (Npc monster in Each(world.getAliveNpcs().Where(n => n.isMonster()).ToList()))
			{
				monster.deleteMe();
			}

			Party party = killer.getParty();
			if (party != null)
			{
				foreach (Player member in Each(party.getMembers()))
				{
					QuestState qs = member.getQuestState("Q00693_DefeatingDragonkinRemnants");
					if ((qs != null) && (member.getInstanceId() == world.getId()))
					{
						qs.setMemoState(3);
					}
				}
			}

			// Finish Instance.
			cancelScriptTimers("FAILED_IN_TIME");

			WorldInstance instance = InstanceManager.getInstance().getInstance(npc.getInstanceId());
			if (instance != null)
			{
				instance.setDuration(GeneralConfig.INSTANCE_FINISH_TIME / 60000);
			}
		}
	}
}
