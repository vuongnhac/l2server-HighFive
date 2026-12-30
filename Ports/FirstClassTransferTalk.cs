#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This script manages the dialogs for headmasters in all newbie villages.<br>
 * These NPCs do not perform actual class transfers and only provide information about them.
 * @author jurchiks, xban1x, Mobius
 */
internal class FirstClassTransferTalk : WorldScript
{
	private static readonly Map<int, Race> MASTERS = new();
	static FirstClassTransferTalk()
	{
		MASTERS.put(30026, Race.HUMAN); // Blitz, TI Fighter Guild Head Master
		MASTERS.put(30031, Race.HUMAN); // Biotin, TI Einhasad Temple High Priest
		MASTERS.put(30154, Race.ELF); // Asterios, Elven Village Tetrarch
		MASTERS.put(30358, Race.DARK_ELF); // Thifiell, Dark Elf Village Tetrarch
		MASTERS.put(30565, Race.ORC); // Kakai, Orc Village Flame Lord
		MASTERS.put(30520, Race.DWARF); // Reed, Dwarven Village Warehouse Chief
		MASTERS.put(30525, Race.DWARF); // Bronk, Dwarven Village Head Blacksmith
		// Kamael Village NPCs
		MASTERS.put(32171, Race.DWARF); // Hoffa, Warehouse Chief
		MASTERS.put(32158, Race.DWARF); // Fisler, Dwarf Guild Warehouse Chief
		MASTERS.put(32157, Race.DWARF); // Moka, Dwarf Guild Head Blacksmith
		MASTERS.put(32160, Race.DARK_ELF); // Devon, Dark Elf Guild Grand Magister
		MASTERS.put(32147, Race.ELF); // Rivian, Elf Guild Grand Master
		MASTERS.put(32150, Race.ORC); // Took, Orc Guild High Prefect
		MASTERS.put(32153, Race.HUMAN); // Prana, Human Guild High Priest
		MASTERS.put(32154, Race.HUMAN); // Aldenia, Human Guild Grand Master
	}

	/**
	 * Private constructor for the {@code FirstClassTransferTalk} class.<br>
	 * This constructor initializes the script by registering NPCs and talk IDs.<br>
	 * It ensures that the village masters are correctly mapped to their respective races.
	 */
	private FirstClassTransferTalk()
	{
		Set<int> mastersKeys = MASTERS.keySet();
		addStartNpc(mastersKeys);
		addTalkId(mastersKeys);
	}

	/**
	 * Handles specific events triggered by the script.<br>
	 * This method processes the logic for a given {@code event}.<br>
	 * It returns the original event string to the system.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} entity involved in the event.
	 * @param player The {@code Player} entity interacting with the script.
	 * @return The original {@code event} string.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		return @event;
	}

	/**
	 * Handles the dialogue logic when a {@code Player} talks to an {@code Npc}.<br>
	 * It determines which HTML file to display based on the player's race and class.
	 * @param npc The {@code Npc} entity that is being spoken to.
	 * @param player The {@code Player} entity who is initiating the conversation.
	 * @return A {@code String} containing the path to the HTML dialogue file.
	 */
	public override string onTalk(Npc npc, Player player)
	{
		int npcId = npc.getId();
		string htmltext = npcId + "_";
		if (MASTERS.get(npcId) != player.getRace())
		{
			return htmltext += "no.html";
		}

		Race race = MASTERS.get(npcId).Value;
		switch (race)
		{
			case Race.HUMAN:
			{
				if (player.getPlayerClass().level() == 0)
				{
					if (player.isMageClass())
					{
						if (GuildMaster.PRIEST_MASTERS.contains(npcId))
						{
							htmltext += "mystic.html";
						}
						else
						{
							htmltext += "no.html";
						}
					}
					else if (GuildMaster.FIGHTER_MASTERS.contains(npcId))
					{
						htmltext += "fighter.html";
					}
					else
					{
						htmltext += "no.html";
					}
				}
				else if (player.getPlayerClass().level() == 1)
				{
					htmltext += "transfer_1.html";
				}
				else
				{
					htmltext += "transfer_2.html";
				}
				break;
			}
			case Race.ELF:
			case Race.DARK_ELF:
			case Race.ORC:
			{
				if (player.getPlayerClass().level() == 0)
				{
					if (player.isMageClass())
					{
						htmltext += "mystic.html";
					}
					else
					{
						htmltext += "fighter.html";
					}
				}
				else if (player.getPlayerClass().level() == 1)
				{
					htmltext += "transfer_1.html";
				}
				else
				{
					htmltext += "transfer_2.html";
				}
				break;
			}
			case Race.DWARF:
			{
				if (player.getPlayerClass().level() == 0)
				{
					htmltext += "fighter.html";
				}
				else if (player.getPlayerClass().level() == 1)
				{
					htmltext += "transfer_1.html";
				}
				else
				{
					htmltext += "transfer_2.html";
				}
				break;
			}
			default:
			{
				htmltext += "no.html";
				break;
			}
		}

		return htmltext;
	}

	/**
	 * This is the entry point for the {@code FirstClassTransferTalk} script.<br>
	 * It initializes a new instance of the class to start the program.
	 * @param args Command line arguments passed to the application.
	 */

}
