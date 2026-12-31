#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class manages the logic for the {@code SSQSanctumOfTheLordsOfDawn} instance zone.<br>
 * It handles the specific scripts and mechanics required for this quest area.
 * @author Adry_85
 */
internal class SSQSanctumOfTheLordsOfDawn : InstanceScript
{
	// NPCs
	private const int GUARDS_OF_THE_DAWN = 18834;
	private const int GUARDS_OF_THE_DAWN_2 = 18835;
	private const int GUARDS_OF_THE_DAWN_3 = 27351;
	private const int LIGHT_OF_DAWN = 32575;
	private const int PASSWORD_ENTRY_DEVICE = 32577;
	private const int IDENTITY_CONFIRM_DEVICE = 32578;
	private const int DARKNESS_OF_DAWN = 32579;
	private const int SHELF = 32580;

	// Item
	private const int IDENTITY_CARD = 13822;

	// Skill
	private static readonly SkillHolder GUARD_SKILL = new SkillHolder(5978, 1);

	// Location
	private static readonly Location ENTER = new Location(-76161, 213401, -7120, 0);

	// Misc
	private const int TEMPLATE_ID = 111;
	private const int DOOR_ONE = 17240001;
	private const int DOOR_TWO = 17240003;
	private const int DOOR_THREE = 17240005;
	private static readonly Location[] SAVE_POINT = new Location[] {
		new Location(-75775, 213415, -7120),
		new Location(-74959, 209240, -7472),
		new Location(-77699, 208905, -7640),
		new Location(-79939, 205857, -7888),
	};

	/**
	 * Initializes the {@code SSQSanctumOfTheLordsOfDawn} instance script.<br>
	 * This constructor sets up the starting NPCs and interaction IDs.<br>
	 * It also defines which NPCs trigger aggro when a player enters their range.
	 */
	public SSQSanctumOfTheLordsOfDawn() : base(TEMPLATE_ID)
	{

		addStartNpc(LIGHT_OF_DAWN);
		addTalkId(LIGHT_OF_DAWN, IDENTITY_CONFIRM_DEVICE, PASSWORD_ENTRY_DEVICE, DARKNESS_OF_DAWN, SHELF);
		addAggroRangeEnterId(GUARDS_OF_THE_DAWN, GUARDS_OF_THE_DAWN_2, GUARDS_OF_THE_DAWN_3);
	}

	/**
	 * Handles specific script events for the instance.<br>
	 * It manages spawning groups and teleporting players based on NPC interactions.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} involved in the event.
	 * @param player The {@code Player} who triggered the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "spawn":
			{
				WorldInstance world = player.getWorldInstance();
				if (world != null)
				{
					world.spawnGroup("high_priest_of_dawn");
					player.sendPacket(SystemMessageId.BY_USING_THE_SKILL_OF_EINHASAD_S_HOLY_SWORD_DEFEAT_THE_EVIL_LILIMS);
				}
				break;
			}
			case "teleportPlayer":
			{
				switch (npc.getId())
				{
					case GUARDS_OF_THE_DAWN:
					{
						npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.INTRUDER_PROTECT_THE_PRIESTS_OF_DAWN);
						break;
					}
					case GUARDS_OF_THE_DAWN_2:
					{
						npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.HOW_DARE_YOU_INTRUDE_WITH_THAT_TRANSFORMATION_GET_LOST);
						break;
					}
					case GUARDS_OF_THE_DAWN_3:
					{
						npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.WHO_ARE_YOU_A_NEW_FACE_LIKE_YOU_CAN_T_APPROACH_THIS_PLACE);
						break;
					}
				}

				player.teleToLocation(SAVE_POINT[npc.getScriptValue()]);
				break;
			}
		}
	}

	/**
	 * This method is called when a {@code Player} enters the instance.<br>
	 * It spawns the necessary guards and sets up save points on the first entry.<br>
	 * The player is then teleported to the entrance location.
	 * @param player The {@code Player} who entered the instance.
	 * @param instance The {@code Instance} being entered.
	 * @param firstEnter A boolean that is {@code true} if this is the player's first time entering.
	 */
	public override void onEnter(Player player, WorldInstance instance, bool firstEnter)
	{
		if (firstEnter)
		{
			// Spawn guards and set save points
			for (int i = 1; i <= 4; i++)
			{
				List<Npc> npcs = instance.spawnGroup("save_point" + i);
				foreach (Npc npc in Each(npcs))
				{
					npc.setScriptValue(i - 1);
				}
			}
		}

		player.teleToLocation(ENTER, instance);
	}

	/**
	 * Handles the interaction logic when a {@code Player} talks to an {@code Npc}.<br>
	 * It checks quest conditions and items to trigger instance events or open doors.
	 * @param npc The {@code Npc} that is being interacted with.
	 * @param talker The {@code Player} who initiated the conversation.
	 * @return A {@code String} containing the HTML file ID for the dialogue.
	 */
	public override string onTalk(Npc npc, Player talker)
	{
		switch (npc.getId())
		{
			case LIGHT_OF_DAWN:
			{
				QuestState qs = talker.getQuestState("Q00195_SevenSignsSecretRitualOfThePriests");
				if ((qs != null) && qs.isCond(3) && hasQuestItems(talker, IDENTITY_CARD) && (talker.getTransformationId() == 113))
				{
					enterInstance(talker, npc, TEMPLATE_ID);
					return "32575-01.html";
				}

				return "32575-02.html";
			}
			case IDENTITY_CONFIRM_DEVICE:
			{
				WorldInstance world = npc.getWorldInstance();
				if (world != null)
				{
					if (hasQuestItems(talker, IDENTITY_CARD) && (talker.getTransformationId() == 113))
					{
						if (world.isStatus(0))
						{
							talker.sendPacket(SystemMessageId.BY_USING_THE_INVISIBLE_SKILL_SNEAK_INTO_THE_DAWN_S_DOCUMENT_STORAGE);
							talker.sendPacket(SystemMessageId.MALE_GUARDS_CAN_DETECT_THE_CONCEALMENT_BUT_THE_FEMALE_GUARDS_CANNOT);
							talker.sendPacket(SystemMessageId.FEMALE_GUARDS_NOTICE_THE_DISGUISES_FROM_FAR_AWAY_BETTER_THAN_THE_MALE_GUARDS_DO_SO_BEWARE);
							world.openCloseDoor(DOOR_ONE, true);
							world.setStatus(1);
							npc.decayMe();
						}
						else if (world.isStatus(1))
						{
							world.openCloseDoor(DOOR_TWO, true);
							world.setStatus(2);
							npc.decayMe();
							playMovie(talker, Movie.SSQ_RITUAL_OF_PRIEST);
							startScriptTimer("spawn", 35000, talker);
						}

						return "32578-01.html";
					}

					return "32578-02.html";
				}
				break;
			}
			case PASSWORD_ENTRY_DEVICE:
			{
				WorldInstance world = npc.getWorldInstance();
				if (world != null)
				{
					world.openCloseDoor(DOOR_THREE, true);
					return "32577-01.html";
				}
				break;
			}
			case DARKNESS_OF_DAWN:
			{
				finishInstance(talker, 0);
				return "32579-01.html";
			}
			case SHELF:
			{
				finishInstance(talker);
				talker.teleToLocation(-75925, 213399, -7128);
				return "32580-01.html";
			}
		}

		return "";
	}

	/**
	 * This method is called when a {@code Player} enters the aggro range of an {@code Npc}.<br>
	 * It triggers a specific skill effect and starts a teleport timer.
	 * @param npc The {@code Npc} that the player has entered the aggro range of.
	 * @param player The {@code Player} who entered the aggro range.
	 * @param isSummon A boolean indicating if the {@code Npc} was summoned.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		npc.disableCoreAI(true); // disable core AI
		npc.broadcastPacket(new MagicSkillUse(npc, player, GUARD_SKILL.getSkillId(), 1, 2000, 1));
		startScriptTimer("teleportPlayer", 2000, npc, player);
	}

	/**
	 * This method serves as the entry point for the application.<br>
	 * It initializes a new instance of {@code SSQSanctumOfTheLordsOfDawn}.
	 * @param args Command line arguments passed to the program.
	 */

}
