#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code GeneralDilios} NPC.<br>
 * It handles the logic and interactions for this specific character within the game world.
 * @author JIV, Sephiroth, Apocalipce
 */
internal class GeneralDilios : WorldScript
{
	private const int GENERAL_ID = 32549;
	private const int GUARD_ID = 32619;

	private Npc _general = null;
	private readonly Set<SpawnPoint> _guards = new();

	private static readonly NpcStringId[] DILIOS_TEXT = new NpcStringId[] {
		NpcStringId.MESSENGER_INFORM_THE_PATRONS_OF_THE_KEUCEREUS_ALLIANCE_BASE_WE_RE_GATHERING_BRAVE_ADVENTURERS_TO_ATTACK_TIAT_S_MOUNTED_TROOP_THAT_S_ROOTED_IN_THE_SEED_OF_DESTRUCTION,
		// NpcStringId.MESSENGER_INFORM_THE_PATRONS_OF_THE_KEUCEREUS_ALLIANCE_BASE_THE_SEED_OF_DESTRUCTION_IS_CURRENTLY_SECURED_UNDER_THE_FLAG_OF_THE_KEUCEREUS_ALLIANCE,
		// NpcStringId.MESSENGER_INFORM_THE_PATRONS_OF_THE_KEUCEREUS_ALLIANCE_BASE_TIATS_MOUNTED_TROOP_IS_CURRENTLY_TRYING_TO_RETAKE_SEED_OF_DESTRUCTION_COMMIT_ALL_THE_AVAILABLE_REINFORCEMENTS_INTO_SEED_OF_DESTRUCTION,
		NpcStringId.MESSENGER_INFORM_THE_BROTHERS_IN_KUCEREUS_CLAN_OUTPOST_BRAVE_ADVENTURERS_WHO_HAVE_CHALLENGED_THE_SEED_OF_INFINITY_ARE_CURRENTLY_INFILTRATING_THE_HALL_OF_EROSION_THROUGH_THE_DEFENSIVELY_WEAK_HALL_OF_SUFFERING,
		// NpcStringId.MESSENGER_INFORM_THE_BROTHERS_IN_KUCEREUS_CLAN_OUTPOST_SWEEPING_THE_SEED_OF_INFINITY_IS_CURRENTLY_COMPLETE_TO_THE_HEART_OF_THE_SEED_EKIMUS_IS_BEING_DIRECTLY_ATTACKED_AND_THE_UNDEAD_REMAINING_IN_THE_HALL_OF_SUFFERING_ARE_BEING_ERADICATED,
		NpcStringId.MESSENGER_INFORM_THE_PATRONS_OF_THE_KEUCEREUS_ALLIANCE_BASE_THE_SEED_OF_INFINITY_IS_CURRENTLY_SECURED_UNDER_THE_FLAG_OF_THE_KEUCEREUS_ALLIANCE
		// Inform the patrons of the Keucereus alliance base that the resurrected undead in the Seed of Infinity are pouring into the Hall of Suffering and the Hall of Erosion, and tell the brothers in the Kucereus clan outpost that Ekimus is about to be revived by the resurrected undead in the Seed of Infinity, so send all reinforcements to the Heart and the Hall of Suffering.
	};

	/**
	 * Initializes a new instance of the {@code GeneralDilios} class.<br>
	 * This constructor registers the required spawn IDs for the NPC logic.
	 */
	public GeneralDilios()
	{
		addSpawnId(GENERAL_ID, GUARD_ID);
	}

	/**
	 * Handles specific events for the Dilios NPC.<br>
	 * This method processes commands and animation triggers.<br>
	 * It manages broadcasts and script timers based on the event type.
	 * @param event The name of the timer that fired.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.startsWith("command_"))
		{
			int value = JInteger.parseInt(@event.substring(8));
			if (value < 6)
			{
				_general.broadcastPacket(new NpcSay(_general.getObjectId(), ChatType.NPC_GENERAL, GENERAL_ID, NpcStringId.STABBING_THREE_TIMES));
				startScriptTimer("guard_animation_0", 3400);
			}
			else
			{
				value = -1;
				_general.broadcastPacket(new NpcSay(_general.getObjectId(), ChatType.NPC_SHOUT, GENERAL_ID, getRandomEntry(DILIOS_TEXT)));
			}

			startScriptTimer("command_" + (value + 1), 60000);
		}
		else if (@event.startsWith("guard_animation_"))
		{
			int value = JInteger.parseInt(@event.substring(16));
			foreach (SpawnPoint guard in Each(_guards))
			{
				guard.getLastSpawn().broadcastSocialAction(4);
			}

			if (value < 2)
			{
				startScriptTimer("guard_animation_" + (value + 1), 1500);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It initializes the script timer if the NPC is a general.<br>
	 * It adds the spawn location to the guard set if the NPC is a guard.
	 * @param npc The {@code Npc} instance that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		int npcId = npc.getId();
		if (npcId == GENERAL_ID)
		{
			startScriptTimer("command_0", 60000);
			_general = npc;
		}
		else if (npcId == GUARD_ID)
		{
			_guards.add(npc.getSpawn());
		}
	}
}
