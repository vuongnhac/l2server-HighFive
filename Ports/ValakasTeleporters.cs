#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the teleportation logic for Grand Bosses.<br>
 * This class implements the original Python script provided by Emperorc.
 * @author Plim, Skache
 */
internal class ValakasTeleporters : WorldScript
{
	// NPCs
	private static readonly int[] NPCs = new int[] {
		31384, // Gatekeeper of Fire Dragon: Opening some doors.
		31385, // Heart of Volcano: Teleport into Lair of Valakas.
		31540, // Watcher of Valakas Klein: Teleport into Hall of Flames.
		31686, // Gatekeeper of Fire Dragon: Opens doors to Heart of Volcano.
		31687, // Gatekeeper of Fire Dragon: Opens doors to Heart of Volcano.
		31759, // Teleportation Cubic: Teleport out of Lair of Valakas.
	};

	// Items
	private const int VACUALITE_FLOATING_STONE = 7267;
	private static readonly Location ENTER_HALL_OF_FLAMES = new Location(183813, -115157, -3303);
	private static readonly Location TELEPORT_INTO_VALAKAS_LAIR = new Location(204328, -111874, 70);
	private static readonly Location TELEPORT_OUT_OF_VALAKAS_LAIR = new Location(150037, -57720, -2976);

	private int playerCount = 0;

	/**
	 * Initializes the {@code ValakasTeleporters} script.<br>
	 * Registers all required NPCs for teleportation events.<br>
	 * Sets up the talk IDs for these specific NPCs.
	 */
	private ValakasTeleporters()
	{
		addStartNpc(NPCs);
		addTalkId(NPCs);
	}

	/**
	 * Handles specific events for the Valakas teleporter script.<br>
	 * It checks if a {@code Player} has the required items to proceed.<br>
	 * If requirements are met, it teleports the player and updates their quest state.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} that triggered the event.
	 * @param player The {@code Player} involved in the interaction.
	 * @return A string containing the HTML text to display or an empty string.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = "";

		switch (@event)
		{
			case "ENTER":
			{
				if (hasQuestItems(player, VACUALITE_FLOATING_STONE))
				{
					player.teleToLocation(ENTER_HALL_OF_FLAMES);
					qs.set("allowEnter", "1");
				}
				else
				{
					htmltext = "31540-06.htm";
				}
				break;
			}

			case "ENTER_LAIR":
			{
				if (valakasAI() != null)
				{
					int status = GrandBossManager.getInstance().getStatus(29028);
					if (((status == 0) || (status == 1)) && (qs.getInt("allowEnter") == 1))
					{
						if (playerCount >= 200)
						{
							htmltext = "31385-03.htm";
						}
						else
						{
							qs.unset("allowEnter");
							BossZone zone = GrandBossManager.getInstance().getZone(212852, -114842, -1632);
							if (zone != null)
							{
								zone.allowPlayerEntry(player, 30);
							}

							player.teleToLocation(TELEPORT_INTO_VALAKAS_LAIR.getX() + getRandom(600), TELEPORT_INTO_VALAKAS_LAIR.getY() + getRandom(600), TELEPORT_INTO_VALAKAS_LAIR.getZ());
							playerCount++;

							if (status == 0)
							{
								Npc valakas = GrandBossManager.getInstance().getBoss(29028);
								valakasAI().startScriptTimer("VALAKAS_START_ENCOUNTER", GrandBossConfig.VALAKAS_WAIT_TIME * 60000, valakas);
								GrandBossManager.getInstance().setStatus(29028, 1);
							}
						}
					}
					else
					{
						htmltext = (status == 2) ? "31385-02.htm" : "31385-04.htm";
					}
				}
				else
				{
					htmltext = "31385-01.htm";
				}
				break;
			}

			case "OPEN_DOOR_1":
			{
				DoorData.getInstance().getDoor(24210004).openMe();
				break;
			}

			case "OPEN_DOOR_2":
			{
				DoorData.getInstance().getDoor(24210005).openMe();
				break;
			}

			case "OPEN_DOOR_3":
			{
				DoorData.getInstance().getDoor(24210006).openMe();
				break;
			}

			case "EXIT":
			{
				player.teleToLocation(TELEPORT_OUT_OF_VALAKAS_LAIR.getX() + getRandom(500), TELEPORT_OUT_OF_VALAKAS_LAIR.getY() + getRandom(500), TELEPORT_OUT_OF_VALAKAS_LAIR.getZ());
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Handles the interaction logic when a {@code Player} talks to an {@code Npc}.<br>
	 * This method manages teleportation, door opening, and dialogue based on the NPC ID.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the interaction.
	 * @return A {@code String} containing the HTML text to display or an empty string.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		switch (npcId)
		{
			case 31540: // Watcher of Valakas Klein
			{
				if (playerCount < 50)
				{
					return "31540-01.htm";
				}
				else if (playerCount < 100)
				{
					return "31540-02.htm";
				}
				else if (playerCount < 150)
				{
					return "31540-03.htm";
				}
				else if (playerCount < 200)
				{
					return "31540-04.htm";
				}
				else
				{
					return "31540-05.htm";
				}
			}
			default:
			{
				return npcId + ".htm";
			}
		}
	}

	/**
	 * Retrieves the quest script for the {@code Valakas} boss.<br>
	 * This method fetches the script from the {@code ScriptManager}.
	 * @return a {@code Quest} object associated with the {@code Valakas} class.
	 */
	private WorldScript valakasAI()
	{
		return ScriptManager.getInstance().getScript("Valakas");
	}

	/**
	 * This is the entry point for the {@code ValakasTeleporters} class.<br>
	 * It initializes a new instance of the script to start the teleportation logic.
	 * @param args Command line arguments passed to the program.
	 */

}
