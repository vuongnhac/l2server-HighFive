#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for fortress siege events.<br>
 * It manages the logic and behavior of NPCs during these specific game mechanics.
 * @author St3eT
 */
internal class FortressSiegeManager : WorldScript
{
	// NPCs
	private static readonly int[] MANAGERS = new int[] {
		35659, // Shanty Fortress
		35690, // Southern Fortress
		35728, // Hive Fortress
		35759, // Valley Fortress
		35797, // Ivory Fortress
		35828, // Narsell Fortress
		35859, // Bayou Fortress
		35897, // White Sands Fortress
		35928, // Borderland Fortress
		35966, // Swamp Fortress
		36004, // Archaic Fortress
		36035, // Floran Fortress
		36073, // Cloud Mountain
		36111, // Tanor Fortress
		36142, // Dragonspine Fortress
		36173, // Antharas's Fortress
		36211, // Western Fortress
		36249, // Hunter's Fortress
		36287, // Aaru Fortress
		36318, // Demon Fortress
		36356, // Monastic Fortress
	};

	/**
	 * Private constructor for the {@code FortressSiegeManager} class.<br>
	 * This constructor initializes the manager by registering all required NPCs and talk IDs.
	 */
	private FortressSiegeManager()
	{
		addStartNpc(MANAGERS);
		addTalkId(MANAGERS);
		addFirstTalkId(MANAGERS);
	}

	/**
	 * Handles specific events for the Fortress Siege Manager.<br>
	 * It processes interactions like registration, cancellation, and information display.<br>
	 * The method returns the appropriate HTML content based on the player's clan status and fortress state.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} interacting with the manager.
	 * @param player The {@code Player} triggering the event.
	 * @return A {@code String} containing the HTML text to display.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "FortressSiegeManager-11.html":
			case "FortressSiegeManager-13.html":
			case "FortressSiegeManager-14.html":
			case "FortressSiegeManager-15.html":
			case "FortressSiegeManager-16.html":
			{
				return htmltext = @event;
			}
			case "register":
			{
				if (player.getClan() == null)
				{
					htmltext = "FortressSiegeManager-02.html";
				}
				else
				{
					Clan clan = player.getClan();
					Fort fortress = npc.getFort();
					Castle castle = npc.getCastle();
					if (clan.getFortId() == fortress.getResidenceId())
					{
						NpcHtmlMessage html = new NpcHtmlMessage(npc.getObjectId());
						html.setHtml(getHtm(player, "FortressSiegeManager-12.html"));
						html.replace("%clanName%", fortress.getOwnerClan().getName());
						return html.getHtml();
					}
					else if (!player.hasAccess(ClanAccess.CASTLE_SIEGE))
					{
						htmltext = "FortressSiegeManager-10.html";
					}
					else if (clan.getLevel() < FortSiegeManager.getInstance().getSiegeClanMinLevel())
					{
						htmltext = "FortressSiegeManager-04.html";
					}
					else if ((player.getClan().getCastleId() == castle.getResidenceId()) && (fortress.getFortState() == 2))
					{
						htmltext = "FortressSiegeManager-18.html";
					}
					else if ((clan.getCastleId() != 0) && (clan.getCastleId() != castle.getResidenceId()) && FortSiegeManager.getInstance().canRegisterJustTerritory())
					{
						htmltext = "FortressSiegeManager-17.html";
					}
					else if ((fortress.getTimeTillRebelArmy() > 0) && (fortress.getTimeTillRebelArmy() <= 7200))
					{
						htmltext = "FortressSiegeManager-19.html";
					}
					else
					{
						switch (npc.getFort().getSiege().addAttacker(player, true))
						{
							case 1:
							{
								htmltext = "FortressSiegeManager-03.html";
								break;
							}
							case 2:
							{
								htmltext = "FortressSiegeManager-07.html";
								break;
							}
							case 3:
							{
								htmltext = "FortressSiegeManager-06.html";
								break;
							}
							case 4:
							{
								SystemMessage sm = new SystemMessage(SystemMessageId.YOUR_CLAN_HAS_BEEN_REGISTERED_TO_S1_S_FORTRESS_BATTLE);
								sm.addString(npc.getFort().getName());
								player.sendPacket(sm);
								htmltext = "FortressSiegeManager-05.html";
								break;
							}
						}
					}
				}
				break;
			}
			case "cancel":
			{
				if (player.getClan() == null)
				{
					htmltext = "FortressSiegeManager-02.html";
				}
				else
				{
					Clan clan = player.getClan();
					Fort fortress = npc.getFort();
					if (clan.getFortId() == fortress.getResidenceId())
					{
						NpcHtmlMessage html = new NpcHtmlMessage(npc.getObjectId());
						html.setHtml(getHtm(player, "FortressSiegeManager-12.html"));
						html.replace("%clanName%", fortress.getOwnerClan().getName());
						return html.getHtml();
					}
					else if (!player.hasAccess(ClanAccess.CASTLE_SIEGE))
					{
						htmltext = "FortressSiegeManager-10.html";
					}
					else if (!FortSiegeManager.getInstance().checkIsRegistered(clan, fortress.getResidenceId()))
					{
						htmltext = "FortressSiegeManager-09.html";
					}
					else
					{
						fortress.getSiege().removeAttacker(player.getClan());
						htmltext = "FortressSiegeManager-08.html";
					}
				}
				break;
			}
			case "warInfo":
			{
				htmltext = npc.getFort().getSiege().getAttackerClans().isEmpty() ? "FortressSiegeManager-20.html" : "FortressSiegeManager-21.html";
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Handles the initial interaction between a player and an NPC.<br>
	 * It checks if the fortress has an owner to determine which message to show.<br>
	 * If no owner exists, it returns the default HTML file.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} who initiated the talk.
	 * @return The HTML content to be displayed to the player.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		Fort fortress = npc.getFort();
		int fortOwner = fortress.getOwnerClan() == null ? 0 : fortress.getOwnerClan().getId();
		if (fortOwner == 0)
		{
			return "FortressSiegeManager.html";
		}

		int objectId = npc.getObjectId();
		NpcHtmlMessage html = new NpcHtmlMessage(objectId);
		html.setHtml(getHtm(player, "FortressSiegeManager-01.html"));
		html.replace("%clanName%", fortress.getOwnerClan().getName());
		html.replace("%objectId%", objectId);
		return html.getHtml();
	}

	/**
	 * This is the entry point for the {@code FortressSiegeManager} application.<br>
	 * It initializes a new instance of the manager to start the script.
	 * @param args The command line arguments passed to the program.
	 */

}
