#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code CastleAmbassador} NPC.<br>
 * It manages the behavior and logic of ambassadors during siege events.
 * @author St3eT
 */
internal class CastleAmbassador : WorldScript
{
	// NPCs
	// @formatter:off
	private static readonly int[] CASTLE_AMBASSADOR = new int[] {
		36393, 36394, 36437, 36435, // Gludio
		36395, 36436, 36439, 36441, // Dion
		36396, 36440, 36444, 36449, 36451, // Giran
		36397, 36438, 36442, 36443, 36446, // Oren
		36398, 36399, 36445, 36448, // Aden
		36400, 36450, // Innadril
		36401, 36447, 36453, // Goddard
		36433, 36452, 36454, // Rune
		36434, 36455, // Schuttgart
	};
	// @formatter:on

	/**
	 * Private constructor for the {@code CastleAmbassador} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private CastleAmbassador()
	{
		addStartNpc(CASTLE_AMBASSADOR);
		addTalkId(CASTLE_AMBASSADOR);
		addFirstTalkId(CASTLE_AMBASSADOR);
		addEventReceivedId(CASTLE_AMBASSADOR);
		addSpawnId(CASTLE_AMBASSADOR);
	}

	/**
	 * Handles specific events for the Castle Ambassador NPC.<br>
	 * This method updates the fort state and manages quest timers based on player actions.<br>
	 * It returns the name of the HTML file to display to the player.
	 * @param event The type of event that occurred, such as "signed", "rejected".
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} who interacted with the NPC.
	 * @return The name of the HTML file to display, or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if (npc != null)
		{
			Fort fortresss = npc.getFort();
			string htmltext = null;

			switch (@event)
			{
				case "signed":
				{
					if (fortresss.getFortState() == 0)
					{
						fortresss.setFortState(2, fortresss.getCastleIdByAmbassador(npc.getId()));
						startScriptTimer("DESPAWN", 3000, npc);
						htmltext = "ambassador-05.html";
					}
					else if (fortresss.getFortState() == 1)
					{
						htmltext = "ambassador-04.html";
					}
					break;
				}
				case "rejected":
				{
					if (fortresss.getFortState() == 0)
					{
						fortresss.setFortState(1, fortresss.getCastleIdByAmbassador(npc.getId()));
						startScriptTimer("DESPAWN", 3000, npc);
						htmltext = "ambassador-02.html";
					}
					else if (fortresss.getFortState() == 2)
					{
						htmltext = "ambassador-02.html";
					}
					break;
				}
			}

			if (htmltext != null)
			{
				NpcHtmlMessage packet = new NpcHtmlMessage(npc.getObjectId());
				packet.setHtml(getHtm(player, htmltext));
				packet.replace("%castleName%", fortresss.getCastleByAmbassador(npc.getId()).getName());
				player.sendPacket(packet);
			}
		}

		return null;
	}

	/**
	 * Handles the timer events for the Castle Ambassador NPC.<br>
	 * This method updates the fort state and despawns the ambassador when its timer expires.
	 * @param event The name of the timer event to process.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} who interacted with the NPC.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (npc != null)
		{
			Fort fortresss = npc.getFort();
			switch (@event)
			{
				case "DESPAWN":
				{
					if (fortresss.getFortState() == 0)
					{
						fortresss.setFortState(1, fortresss.getCastleIdByAmbassador(npc.getId()));
					}

					cancelScriptTimer("DESPAWN", npc);
					npc.broadcastEvent("DESPAWN", 1000, null);
					npc.deleteMe();
					break;
				}
			}
		}
	}

	/**
	 * Handles events received between two {@code Npc} entities.<br>
	 * This method checks if the event is a {@code DESPAWN} and deletes the receiver if it exists.
	 * @param eventName The name of the event being triggered.
	 * @param sender The {@code Npc} that sent the event.
	 * @param receiver The {@code Npc} that received the event.
	 * @param reference The {@code WorldObject} associated with the event.
	 * @return The result of the base {@code onEventReceived} method.
	 */
	public override string onEventReceived(string eventName, Npc sender, Npc receiver, WorldObject reference)
	{
		if (receiver != null)
		{
			receiver.deleteMe();
		}

		return base.onEventReceived(eventName, sender, receiver, reference);
	}

	/**
	 * Handles the initial interaction between a player and an ambassador.<br>
	 * It determines which HTML file to display based on clan ownership.<br>
	 * The result is formatted with the specific castle name.
	 * @param npc The {@code Npc} instance of the ambassador.
	 * @param player The {@code Player} instance interacting with the NPC.
	 * @return The formatted HTML string to be displayed to the player.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		Fort fortresss = npc.getFort();
		int fortOwner = fortresss.getOwnerClan() == null ? 0 : fortresss.getOwnerClan().getId();
		string htmltext = null;

		if (player.isClanLeader() && (player.getClanId() == fortOwner))
		{
			htmltext = fortresss.isBorderFortress() ? "ambassador-01.html" : "ambassador.html";
		}
		else
		{
			htmltext = "ambassador-03.html";
		}

		NpcHtmlMessage packet = new NpcHtmlMessage(npc.getObjectId());
		packet.setHtml(getHtm(player, htmltext));
		packet.replace("%castleName%", fortresss.getCastleByAmbassador(npc.getId()).getName());
		player.sendPacket(packet);
		return null;
	}

	/**
	 * This method is called when an {@code Npc} is spawned.<br>
	 * It checks if the {@code Npc} belongs to a valid castle and fort.<br>
	 * If the requirements are not met, the {@code Npc} will be deleted.<br>
	 * Otherwise, it starts a despawn timer for the entity.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		Fort fort = npc.getFort();
		Castle castle = fort == null ? null : fort.getCastleByAmbassador(npc.getId());
		if ((castle == null) || (castle.getOwnerId() == 0))
		{
			npc.deleteMe();
		}
		else
		{
			startScriptTimer("DESPAWN", 3600000, npc);
		}
	}

	/**
	 * This is the main entry point for the {@code CastleAmbassador} class.<br>
	 * It initializes a new instance of the script to start the application.
	 * @param args Command line arguments passed during startup.
	 */

}
