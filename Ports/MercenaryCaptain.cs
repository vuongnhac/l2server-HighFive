#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code MercenaryCaptain} NPC.<br>
 * It handles the logic for how this specific unit interacts with players and the game world.
 * @author malyelfik
 */
internal class MercenaryCaptain : WorldScript
{
	// NPCs
	private static readonly Map<int, int> NPCS = new();
	static MercenaryCaptain()
	{
		NPCS.put(36481, 13757); // Mercenary Captain (Gludio)
		NPCS.put(36482, 13758); // Mercenary Captain (Dion)
		NPCS.put(36483, 13759); // Mercenary Captain (Giran)
		NPCS.put(36484, 13760); // Mercenary Captain (Oren)
		NPCS.put(36485, 13761); // Mercenary Captain (Aden)
		NPCS.put(36486, 13762); // Mercenary Captain (Innadril)
		NPCS.put(36487, 13763); // Mercenary Captain (Goddard)
		NPCS.put(36488, 13764); // Mercenary Captain (Rune)
		NPCS.put(36489, 13765); // Mercenary Captain (Schuttgart)
	}

	// Items
	private const int STRIDER_WIND = 4422;
	private const int STRIDER_STAR = 4423;
	private const int STRIDER_TWILIGHT = 4424;
	private const int GUARDIAN_STRIDER = 14819;
	private const int ELITE_MERCENARY_CERTIFICATE = 13767;
	private const int TOP_ELITE_MERCENARY_CERTIFICATE = 13768;

	// Misc
	private const int DELAY = 3600000; // 1 hour
	private const int MIN_LEVEL = 40;
	private const int CLASS_LEVEL = 2;

	/**
	 * Private constructor for the {@code MercenaryCaptain} class.<br>
	 * This constructor initializes the NPC data and quest timers.<br>
	 * It registers all required NPCs and sets up initial events.
	 */
	private MercenaryCaptain()
	{
		foreach (int id in Each(NPCS.keySet()))
		{
			addStartNpc(id);
			addFirstTalkId(id);
			addTalkId(id);
			addSpawnId(id);
		}

		foreach (Territory terr in Each(TerritoryWarManager.getInstance().getAllTerritories()))
		{
			foreach (TerritoryNPCSpawn spawn in Each(terr.getSpawnList()))
			{
				if (NPCS.containsKey(spawn.getId()) && (spawn.getNpc() != null))
				{
					startScriptTimer("say", DELAY, spawn.getNpc(), true);
				}
			}
		}
	}

	/**
	 * Captains appear when their castle gets an owner, which may be long after this script was created.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("say", DELAY, npc, true);
	}

	/**
	 * Handles various events triggered by the Mercenary Captain NPC.<br>
	 * This method processes interactions like trading striders or checking certificates.<br>
	 * @param event The unique identifier for the specific action to perform.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 * @return A {@code String} representing the HTML text to display or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		if (player != null)
		{
			StringTokenizer st = new StringTokenizer(@event, " ");
			switch (st.nextToken())
			{
				case "36481-02.html":
				{
					htmltext = @event;
					break;
				}
				case "36481-03.html":
				{
					NpcHtmlMessage html = new NpcHtmlMessage(npc.getObjectId());
					html.setHtml(getHtm(player, "36481-03.html"));
					html.replace("%strider%", JString.valueOf(TerritoryWarManager.MINTWBADGEFORSTRIDERS));
					html.replace("%gstrider%", JString.valueOf(TerritoryWarManager.MINTWBADGEFORBIGSTRIDER));
					player.sendPacket(html);
					break;
				}
				case "territory":
				{
					player.sendPacket(new ExShowDominionRegistry(npc.getCastle().getResidenceId(), player));
					break;
				}
				case "strider":
				{
					string type = st.nextToken();
					int price = (type.equals("3")) ? TerritoryWarManager.MINTWBADGEFORBIGSTRIDER : TerritoryWarManager.MINTWBADGEFORSTRIDERS;
					int badgeId = NPCS.getOrDefault(npc.getId(), 0);
					if (getQuestItemsCount(player, badgeId) < price)
					{
						return "36481-07.html";
					}

					int striderId;
					switch (type)
					{
						case "0":
						{
							striderId = STRIDER_WIND;
							break;
						}
						case "1":
						{
							striderId = STRIDER_STAR;
							break;
						}
						case "2":
						{
							striderId = STRIDER_TWILIGHT;
							break;
						}
						case "3":
						{
							striderId = GUARDIAN_STRIDER;
							break;
						}
						default:
						{
							LOGGER.warning("MercenaryCaptain" + ": Unknown strider type: " + type);
							return null;
						}
					}

					takeItems(player, badgeId, price);
					giveItems(player, striderId, 1);
					htmltext = "36481-09.html";
					break;
				}
				case "elite":
				{
					if (!hasQuestItems(player, ELITE_MERCENARY_CERTIFICATE))
					{
						htmltext = "36481-10.html";
					}
					else
					{
						int listId = 676 + npc.getCastle().getResidenceId();
						MultisellData.getInstance().separateAndSend(listId, player, npc, false);
					}
					break;
				}
				case "top-elite":
				{
					if (!hasQuestItems(player, TOP_ELITE_MERCENARY_CERTIFICATE))
					{
						htmltext = "36481-10.html";
					}
					else
					{
						int listId = 685 + npc.getCastle().getResidenceId();
						MultisellData.getInstance().separateAndSend(listId, player, npc, false);
					}
					break;
				}
			}
		}

		return htmltext;
	}

	/**
	 * Handles the timed dialogue of the {@code MercenaryCaptain} NPC.<br>
	 * It makes the {@code Npc} shout a message depending on the territory war state.
	 * @param event The unique identifier for the timer.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} instance, always {@code null} for this timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("say") && !npc.isDecayed())
		{
			if (TerritoryWarManager.getInstance().isTWInProgress())
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.CHARGE_CHARGE_CHARGE);
			}
			else if (getRandom(2) == 0)
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.COURAGE_AMBITION_PASSION_MERCENARIES_WHO_WANT_TO_REALIZE_THEIR_DREAM_OF_FIGHTING_IN_THE_TERRITORY_WAR_COME_TO_ME_FORTUNE_AND_GLORY_ARE_WAITING_FOR_YOU);
			}
			else
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.DO_YOU_WISH_TO_FIGHT_ARE_YOU_AFRAID_NO_MATTER_HOW_HARD_YOU_TRY_YOU_HAVE_NOWHERE_TO_RUN_BUT_IF_YOU_FACE_IT_HEAD_ON_OUR_MERCENARY_TROOP_WILL_HELP_YOU_OUT);
			}
		}
	}

	/**
	 * Determines the correct HTML message to display when a player talks to an {@code Npc} for the first time.<br>
	 * The logic checks the player's level, class level, and lordship status.<br>
	 * It also considers whether a siege or territory war is currently in progress.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return A {@code String} representing the filename of the HTML message to display.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		string htmltext;
		if ((player.getLevel() < MIN_LEVEL) || (player.getPlayerClass().level() < CLASS_LEVEL))
		{
			htmltext = "36481-08.html";
		}
		else if (npc.isMyLord(player))
		{
			htmltext = (npc.getCastle().getSiege().isInProgress() || TerritoryWarManager.getInstance().isTWInProgress()) ? "36481-05.html" : "36481-04.html";
		}
		else
		{
			htmltext = (npc.getCastle().getSiege().isInProgress() || TerritoryWarManager.getInstance().isTWInProgress()) ? "36481-06.html" : npc.getId() + "-01.html";
		}

		return htmltext;
	}

	/**
	 * This is the entry point for the {@code MercenaryCaptain} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
