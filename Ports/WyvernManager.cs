#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class manages the logic and behavior for {@code Wyvern} entities.<br>
 * It handles various interactions related to wyverns within the game world.
 * @author xban1x, Mobius
 */
internal class WyvernManager : WorldScript
{
	public enum ManagerType { CASTLE, CLAN_HALL, AGIT, FORT }

	// Misc
	private const int CRYSTAL_B_GRADE = 1460;
	private const int WYVERN = 12621;
	private const int WYVERN_FEE = 25;
	private const int STRIDER_LEVEL = 55;
	private static readonly int[] STRIDERS = new int[] {
		12526,
		12527,
		12528,
		16038,
		16039,
		16040,
		16068,
		13197
	};

	// NPCS
	private static readonly Map<int, ManagerType> MANAGERS = new();
	static WyvernManager()
	{
		MANAGERS.put(35101, ManagerType.CASTLE);
		MANAGERS.put(35143, ManagerType.CASTLE);
		MANAGERS.put(35185, ManagerType.CASTLE);
		MANAGERS.put(35227, ManagerType.CASTLE);
		MANAGERS.put(35275, ManagerType.CASTLE);
		MANAGERS.put(35317, ManagerType.CASTLE);
		MANAGERS.put(35364, ManagerType.CASTLE);
		MANAGERS.put(35510, ManagerType.CASTLE);
		MANAGERS.put(35536, ManagerType.CASTLE);
		MANAGERS.put(35556, ManagerType.CASTLE);
		MANAGERS.put(35419, ManagerType.CLAN_HALL);
		MANAGERS.put(35638, ManagerType.CLAN_HALL);

		// Aden clan hall gatekeepers, reached from their own dialog.
		MANAGERS.put(35440, ManagerType.AGIT);
		MANAGERS.put(35442, ManagerType.AGIT);
		MANAGERS.put(35444, ManagerType.AGIT);
		MANAGERS.put(35446, ManagerType.AGIT);
		MANAGERS.put(35448, ManagerType.AGIT);
		MANAGERS.put(35450, ManagerType.AGIT);
		MANAGERS.put(36457, ManagerType.FORT);
		MANAGERS.put(36458, ManagerType.FORT);
		MANAGERS.put(36459, ManagerType.FORT);
		MANAGERS.put(36460, ManagerType.FORT);
		MANAGERS.put(36461, ManagerType.FORT);
		MANAGERS.put(36462, ManagerType.FORT);
		MANAGERS.put(36463, ManagerType.FORT);
		MANAGERS.put(36464, ManagerType.FORT);
		MANAGERS.put(36465, ManagerType.FORT);
		MANAGERS.put(36466, ManagerType.FORT);
		MANAGERS.put(36467, ManagerType.FORT);
		MANAGERS.put(36468, ManagerType.FORT);
		MANAGERS.put(36469, ManagerType.FORT);
		MANAGERS.put(36470, ManagerType.FORT);
		MANAGERS.put(36471, ManagerType.FORT);
		MANAGERS.put(36472, ManagerType.FORT);
		MANAGERS.put(36473, ManagerType.FORT);
		MANAGERS.put(36474, ManagerType.FORT);
		MANAGERS.put(36475, ManagerType.FORT);
		MANAGERS.put(36476, ManagerType.FORT);
		MANAGERS.put(36477, ManagerType.FORT);
	}

	/**
	 * Private constructor for the {@code WyvernManager} class.<br>
	 * This prevents other classes from creating new instances of this manager.<br>
	 * It initializes the required NPC and talk IDs during class loading.
	 */
	private WyvernManager()
	{
		Set<int> managerKeys = MANAGERS.keySet();
		addStartNpc(managerKeys);
		addTalkId(managerKeys);
		foreach (Entry<int, ManagerType> manager in Each(MANAGERS.entrySet()))
		{
			if (manager.getValue() != ManagerType.AGIT)
			{
				addFirstTalkId(manager.getKey());
			}
		}
	}

	/**
	 * Handles the logic for a player to mount a wyvern.<br>
	 * It checks if the player is currently riding a valid strider and has enough crystals.<br>
	 * If requirements are met, it removes the old mount and provides the new one.
	 * @param npc The {@code Npc} interacting with the player.
	 * @param player The {@code Player} attempting to mount the wyvern.
	 * @return A string representing the HTML file to display to the player.
	 */
	private string mountWyvern(Npc npc, Player player)
	{
		if (player.isMounted() && (player.getMountLevel() >= STRIDER_LEVEL) && ArrayUtil.contains(STRIDERS, player.getMountNpcId()))
		{
			if (isOwnerClan(npc, player) && (getQuestItemsCount(player, CRYSTAL_B_GRADE) >= WYVERN_FEE))
			{
				takeItems(player, CRYSTAL_B_GRADE, WYVERN_FEE);
				player.dismount();
				player.mount(WYVERN, 0, true);

				return "wyvernmanager-04.html";
			}

			return replacePart(player, "wyvernmanager-06.html");
		}

		if (player.getMountType() != MountType.STRIDER)
		{
			player.sendPacket(SystemMessageId.YOU_MAY_ONLY_RIDE_A_WYVERN_WHILE_YOU_RE_RIDING_A_STRIDER);
		}

		return replacePart(player, "wyvernmanager-05.html");
	}

	/**
	 * Checks if the {@code Player} is the leader of the clan that owns the area managed by the {@code Npc}.<br>
	 * This method validates ownership for castles, clan halls, and forts.
	 * @param npc The {@code Npc} representing the manager or location.
	 * @param player The {@code Player} attempting to access the area.
	 * @return {@code true} if the player is the leader of the owning clan; {@code false} otherwise.
	 */
	private bool isOwnerClan(Npc npc, Player player)
	{
		if (!player.isClanLeader())
		{
			return false;
		}

		ManagerType type = MANAGERS.get(npc.getId()).Value;
		switch (type)
		{
			case ManagerType.CASTLE:
			{
				if (npc.getCastle() != null)
				{
					return player.getClanId() == npc.getCastle().getOwnerId();
				}

				return false;
			}
			case ManagerType.CLAN_HALL:
			{
				if (npc.getConquerableHall() != null)
				{
					return player.getClanId() == npc.getConquerableHall().getOwnerId();
				}

				return false;
			}
			case ManagerType.FORT:
			{
				Fort fort = npc.getFort();
				if ((fort != null) && (fort.getOwnerClan() != null))
				{
					return player.getClanId() == npc.getFort().getOwnerClan().getId();
				}

				return false;
			}
			case ManagerType.AGIT:
			{
				ClanHall clanHall = ClanHallTable.getInstance().getNearbyClanHall(npc.getX(), npc.getY(), 500);
				return (clanHall != null) && (player.getClanId() == clanHall.getOwnerId());
			}
			default:
			{
				return false;
			}
		}
	}

	/**
	 * Checks if the given {@code Npc} is currently located in an active siege zone.<br>
	 * It determines this based on whether the {@code Castle} or {@code Fort} associated with the NPC is active.
	 * @param npc The {@code Npc} to check.
	 * @return {@code true} if the NPC is in an active siege, otherwise {@code false}.
	 */
	private bool isInSiege(Npc npc)
	{
		ManagerType type = MANAGERS.get(npc.getId()).Value;
		switch (type)
		{
			case ManagerType.CASTLE:
			{
				return npc.getCastle().getZone().isActive();
			}
			case ManagerType.CLAN_HALL:
			{
				ClanHall hall = npc.getConquerableHall();
				return (hall != null) ? hall.isInSiege() : npc.getCastle().getSiege().isInProgress();
			}
			case ManagerType.FORT:
			{
				return npc.getFort().getZone().isActive();
			}
			default:
			{
				return false;
			}
		}
	}

	/**
	 * Retrieves the name of the residence associated with an {@code Npc}.<br>
	 * It checks if the {@code Npc} belongs to a castle, clan hall, or fort.
	 * @param npc The {@code Npc} object to check.
	 * @return The name of the residence as a {@code String}, or {@code null} if no residence is found.
	 */
	private string getResidenceName(Npc npc)
	{
		ManagerType type = MANAGERS.get(npc.getId()).Value;
		switch (type)
		{
			case ManagerType.CASTLE:
			{
				return npc.getCastle().getName();
			}
			case ManagerType.CLAN_HALL:
			{
				return npc.getConquerableHall().getName();
			}
			case ManagerType.FORT:
			{
				return npc.getFort().getName();
			}
			case ManagerType.AGIT:
			{
				return ClanHallTable.getInstance().getNearbyClanHall(npc.getX(), npc.getY(), 500).getName();
			}
			default:
			{
				return null;
			}
		}
	}

	/**
	 * This method generates a formatted HTML string for the player.<br>
	 * It replaces specific placeholders with the residence name of the {@code Npc}.
	 * @param npc The {@code Npc} entity associated with the residence.
	 * @param player The {@code Player} receiving the message.
	 * @return A formatted string containing the final HTML content.
	 */
	private string replaceAll(Npc npc, Player player)
	{
		return replacePart(player, "wyvernmanager-01.html").replace("%residence_name%", getResidenceName(npc));
	}

	/**
	 * Replaces specific placeholders in an HTML template with constant values.<br>
	 * It replaces {@code %wyvern_fee%} and {@code %strider_level%} with their respective numeric values.
	 * @param player The {@code Player} object associated with the action.
	 * @param htmlFile The path to the HTML file template to be processed.
	 * @return A formatted string containing the final HTML content.
	 */
	private string replacePart(Player player, string htmlFile)
	{
		return getHtm(player, htmlFile).replace("%wyvern_fee%", JString.valueOf(WYVERN_FEE)).replace("%strider_level%", JString.valueOf(STRIDER_LEVEL));
	}

	/**
	 * Handles specific interaction events for the Wyvern Manager.<br>
	 * This method determines which HTML response to return based on the event type and player permissions.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} entity involved in the interaction.
	 * @param player The {@code Player} interacting with the NPC.
	 * @return The HTML content to display or {@code null} if the action is denied.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "Return":
			{
				if (!isOwnerClan(npc, player))
				{
					htmltext = "wyvernmanager-02.html";
				}
				else if (FeatureConfig.ALLOW_WYVERN_ALWAYS)
				{
					htmltext = replaceAll(npc, player);
				}
				else
				{
					ManagerType type = MANAGERS.get(npc.getId()).Value;
					if ((type == ManagerType.CASTLE) && SevenSigns.getInstance().isSealValidationPeriod() && (SevenSigns.getInstance().getSealOwner(SevenSigns.SEAL_STRIFE) == SevenSigns.CABAL_DUSK))
					{
						htmltext = "wyvernmanager-dusk.html";
					}
					else
					{
						htmltext = replaceAll(npc, player);
					}
				}
				break;
			}
			case "Help":
			{
				ManagerType type = MANAGERS.get(npc.getId()).Value;
				htmltext = type == ManagerType.CASTLE ? replacePart(player, "wyvernmanager-03.html") : replacePart(player, "wyvernmanager-03b.html");
				break;
			}
			case "RideWyvern":
			{
				if (!FeatureConfig.ALLOW_WYVERN_ALWAYS)
				{
					// If in siege and config blocks wyvern riding, allow only castle lord.
					if (!FeatureConfig.ALLOW_WYVERN_DURING_SIEGE && player.isClanLeader() && (player.isInSiege() || isInSiege(npc)))
					{
						// Determine if the player is the castle lord: must be clan leader and own the castle.
						Castle castle = CastleManager.getInstance().getCastle(npc);
						bool isCastleLord = (castle != null) && (player.getClanId() == castle.getOwnerId());
						if (!isCastleLord)
						{
							player.sendMessage("You cannot summon a wyvern during a siege.");
							return null;
						}
					}

					// Check Seven Signs restriction.
					ManagerType type = MANAGERS.get(npc.getId()).Value;
					if ((type == ManagerType.CASTLE) && SevenSigns.getInstance().isSealValidationPeriod() && ((SevenSigns.getInstance()).getSealOwner(SevenSigns.SEAL_STRIFE) == SevenSigns.CABAL_DUSK))
					{
						htmltext = "wyvernmanager-dusk.html";
					}
					else
					{
						htmltext = mountWyvern(npc, player);
					}
				}
				else
				{
					htmltext = mountWyvern(npc, player);
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Determines the correct HTML file to display when a player talks to an NPC for the first time.<br>
	 * It checks ownership and configuration settings to decide which message to show.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} initiating the conversation.
	 * @return The name of the HTML file to be displayed as a String.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (!isOwnerClan(npc, player))
		{
			htmltext = "wyvernmanager-02.html";
		}
		else
		{
			if (FeatureConfig.ALLOW_WYVERN_ALWAYS)
			{
				htmltext = replaceAll(npc, player);
			}
			else
			{
				ManagerType type = MANAGERS.get(npc.getId()).Value;
				if ((type == ManagerType.CASTLE) && SevenSigns.getInstance().isSealValidationPeriod() && (SevenSigns.getInstance().getSealOwner(SevenSigns.SEAL_STRIFE) == SevenSigns.CABAL_DUSK))
				{
					htmltext = "wyvernmanager-dusk.html";
				}
				else
				{
					htmltext = replaceAll(npc, player);
				}
			}
		}

		return htmltext;
	}

	/**
	 * This is the entry point for the {@code WyvernManager} class.<br>
	 * It initializes a new instance of the manager to start the system.
	 * @param args Command line arguments passed during startup.
	 */

}
