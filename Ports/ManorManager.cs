#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the manor manager.<br>
 * It manages interactions related to crop information and seed trading.
 * @author malyelfik
 */
internal class ManorManager : WorldScript
{
	private static readonly int[] NPC = new int[] {
		35644,
		35645,
		35319,
		35366,
		36456,
		35512,
		35558,
		35229,
		35230,
		35231,
		35277,
		35103,
		35145,
		35187
	};

	/**
	 * Initializes the {@code ManorManager} instance.<br>
	 * Registers the required NPC IDs for manor interactions.<br>
	 * Sets up the initial talk and bypass triggers.
	 */
	public ManorManager()
	{
		addStartNpc(NPC);
		addFirstTalkId(NPC);
		addTalkId(NPC);
	}

	/**
	 * Handles specific events for the manor manager.<br>
	 * It returns HTML text based on the provided event name.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 * @return The HTML text for the event or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "manager-help-01.htm":
			case "manager-help-02.htm":
			case "manager-help-03.htm":
			{
				htmltext = @event;
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Handles the initial interaction between a {@code Player} and an {@code Npc}.<br>
	 * It determines which HTML file to display based on manor settings.<br>
	 * If the player is a clan leader of the correct castle, it shows the lord menu.<br>
	 * Otherwise, it displays the standard manager menu or default NPC text.
	 * @param npc The {@code Npc} entity interacting with the player.
	 * @param player The {@code Player} initiating the conversation.
	 * @return The name of the HTML file to be displayed to the player.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (GeneralConfig.ALLOW_MANOR)
		{
			int castleId = npc.getTemplate().getParameters().getInt("manor_id", -1);
			if (!player.isGM() && player.isClanLeader() && (castleId == player.getClan().getCastleId()))
			{
				return "manager-lord.htm";
			}

			return "manager.htm";
		}

		return getHtm(player, "data/html/npcdefault.htm");
	}

	// @formatter:off
	/**
	 * Handles requests sent to the manor NPC.<br>
	 * This method processes actions like buying seeds, selling crops, and viewing manor information.<br>
	 * It checks if the system is under maintenance before responding to the player.
	 * @param event The {@code OnNpcManorBypass} event containing request details.
	 */
	[RegisterEvent(EventType.ON_NPC_MANOR_BYPASS)]
	[RegisterType(ListenerRegisterType.NPC)]
	[Id(35644, 35645, 35319, 35366, 36456, 35512, 35558, 35229, 35230, 35231, 35277, 35103, 35145, 35187)]
	public void onNpcManorBypass(OnNpcManorBypass @event)
	{
		Player player = @event.getPlayer();
		if (CastleManorManager.getInstance().isUnderMaintenance())
		{
			player.sendPacket(SystemMessageId.THE_MANOR_SYSTEM_IS_CURRENTLY_UNDER_MAINTENANCE);
			return;
		}

		Npc npc = @event.getTarget();
		int templateId = npc.getTemplate().getParameters().getInt("manor_id", -1);
		int castleId = (@event.getManorId() == -1) ? templateId : @event.getManorId();
		switch (@event.getRequest())
		{
			case 1: // Seed purchase
			{
				if (templateId != castleId)
				{
					player.sendPacket(new SystemMessage(SystemMessageId.HERE_YOU_CAN_BUY_ONLY_SEEDS_OF_S1_MANOR).addCastleId(templateId));
					return;
				}

				player.sendPacket(new BuyListSeed(player.getAdena(), castleId));
				break;
			}
			case 2: // Crop sales
			{
				player.sendPacket(new ExShowSellCropList(player.getInventory(), castleId));
				break;
			}
			case 3: // Seed info
			{
				player.sendPacket(new ExShowSeedInfo(castleId, @event.isNextPeriod(), false));
				break;
			}
			case 4: // Crop info
			{
				player.sendPacket(new ExShowCropInfo(castleId, @event.isNextPeriod(), false));
				break;
			}
			case 5: // Basic info
			{
				player.sendPacket(new ExShowManorDefaultInfo(false));
				break;
			}
			case 6: // Buy harvester
			{
				((Npc) npc).showBuyWindow(player, 300000 + npc.getId());
				break;
			}
			case 9: // Edit sales (Crop sales)
			{
				player.sendPacket(new ExShowProcureCropDetail(@event.getManorId()));
				break;
			}
			default:
			{
				LOGGER.warning(GetType().Name + ": " + player + " send unknown request id " + @event.getRequest() + "!");
				break;
			}
		}
	}

	/**
	 * This is the entry point for the {@code ManorManager} class.<br>
	 * It initializes a new instance of the manager to start the script.
	 * @param args Command line arguments passed to the application.
	 */

}
