#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code MasterOfEnchanting} event.<br>
 * It manages the behavior and logic of the NPC during this specific long-time event.
 */
internal class MasterOfEnchanting : LongTimeEvent
{
	// NPC
	private const int MASTER_YOGI = 32599;

	// Items
	private const int MASTER_YOGI_STAFF = 13539;
	private const int MASTER_YOGI_SCROLL = 13540;

	// Misc
	private const int STAFF_PRICE = 1000000;
	private const int SCROLL_24_PRICE = 5000000;
	private const int SCROLL_24_TIME = 6;
	private const int SCROLL_1_PRICE = 500000;
	private const int SCROLL_10_PRICE = 5000000;

	private static readonly int[] HAT_SHADOW_REWARD = new int[] {
		13074,
		13075,
		13076
	};
	private static readonly int[] HAT_EVENT_REWARD = new int[] {
		13518,
		13519,
		13522
	};
	private static readonly int[] CRYSTAL_REWARD = new int[] {
		9570,
		9571,
		9572
	};

	/**
	 * Initializes the {@code MasterOfEnchanting} event.<br>
	 * This constructor sets up the required NPC IDs for the event.<br>
	 * It registers the starting NPC and the talk IDs.
	 */
	private MasterOfEnchanting()
	{
		addStartNpc(MASTER_YOGI);
		addFirstTalkId(MASTER_YOGI);
		addTalkId(MASTER_YOGI);
		addVariableToClear("MasterOfEnchanting");
	}

	/**
	 * Handles specific events for the Master of Enchanting NPC.<br>
	 * It processes item purchases and reward distributions based on player actions.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = @event;
		if (@event.equalsIgnoreCase("buy_staff"))
		{
			if (!hasQuestItems(player, MASTER_YOGI_STAFF) && (getQuestItemsCount(player, Inventory.ADENA_ID) > STAFF_PRICE))
			{
				takeItems(player, Inventory.ADENA_ID, STAFF_PRICE);
				giveItems(player, MASTER_YOGI_STAFF, 1);
				htmltext = "32599-staffbuyed.htm";
			}
			else
			{
				htmltext = "32599-staffcant.htm";
			}
		}
		else if (@event.equalsIgnoreCase("buy_scroll_24"))
		{
			if (DateTimeOffset.FromUnixTimeMilliseconds(player.P.BornAt).LocalDateTime > getStartDate())
			{
				return "32599-birth.htm";
			}

			string value = player.getVariables().getString("MasterOfEnchanting", "");
			long reuse = value.isEmpty() ? 0 : JLong.parseLong(value);
			long curTime = JSystem.currentTimeMillis();
			if (curTime > reuse)
			{
				if (getQuestItemsCount(player, Inventory.ADENA_ID) > SCROLL_24_PRICE)
				{
					takeItems(player, Inventory.ADENA_ID, SCROLL_24_PRICE);
					giveItems(player, MASTER_YOGI_SCROLL, 24);
					player.getVariables().set("MasterOfEnchanting", JLong.toString(JSystem.currentTimeMillis() + (SCROLL_24_TIME * 3600000)));
					htmltext = "32599-scroll24.htm";
				}
				else
				{
					htmltext = "32599-s24-no.htm";
				}
			}
			else
			{
				long remainingTime = (reuse - curTime) / 1000;
				int hours = (int) remainingTime / 3600;
				int minutes = ((int) remainingTime % 3600) / 60;
				if (hours > 0)
				{
					SystemMessage sm = new SystemMessage(SystemMessageId.THERE_ARE_S1_HOURS_S_AND_S2_MINUTE_S_REMAINING_UNTIL_THE_ITEM_CAN_BE_PURCHASED_AGAIN);
					sm.addInt(hours);
					sm.addInt(minutes);
					player.sendPacket(sm);
					htmltext = "32599-scroll24.htm";
				}
				else if (minutes > 0)
				{
					SystemMessage sm = new SystemMessage(SystemMessageId.THERE_ARE_S1_MINUTE_S_REMAINING_UNTIL_THE_ITEM_CAN_BE_PURCHASED_AGAIN);
					sm.addInt(minutes);
					player.sendPacket(sm);
					htmltext = "32599-scroll24.htm";
				}

				// Little glitch. There is no SystemMessage with seconds only.
				// If time is less than 1 minute player can buy scrolls
				else if (getQuestItemsCount(player, Inventory.ADENA_ID) > SCROLL_24_PRICE)
				{
					takeItems(player, Inventory.ADENA_ID, SCROLL_24_PRICE);
					giveItems(player, MASTER_YOGI_SCROLL, 24);
					player.getVariables().set("MasterOfEnchanting", JLong.toString(JSystem.currentTimeMillis() + (SCROLL_24_TIME * 3600000)));
					htmltext = "32599-scroll24.htm";
				}
				else
				{
					htmltext = "32599-s24-no.htm";
				}
			}
		}
		else if (@event.equalsIgnoreCase("buy_scroll_1"))
		{
			if (getQuestItemsCount(player, Inventory.ADENA_ID) > SCROLL_1_PRICE)
			{
				takeItems(player, Inventory.ADENA_ID, SCROLL_1_PRICE);
				giveItems(player, MASTER_YOGI_SCROLL, 1);
				htmltext = "32599-scroll-ok.htm";
			}
			else
			{
				htmltext = "32599-s1-no.htm";
			}
		}
		else if (@event.equalsIgnoreCase("buy_scroll_10"))
		{
			if (getQuestItemsCount(player, Inventory.ADENA_ID) > SCROLL_10_PRICE)
			{
				takeItems(player, Inventory.ADENA_ID, SCROLL_10_PRICE);
				giveItems(player, MASTER_YOGI_SCROLL, 10);
				htmltext = "32599-scroll-ok.htm";
			}
			else
			{
				htmltext = "32599-s10-no.htm";
			}
		}
		else if (@event.equalsIgnoreCase("receive_reward"))
		{
			Item staff = player.getActiveWeaponInstance();
			int enchantLevel = staff?.getEnchantLevel() ?? 0;
			if ((staff?.getId() == MASTER_YOGI_STAFF) && (enchantLevel > 3))
			{
				switch (enchantLevel)
				{
					case 4:
					{
						giveItems(player, 6406, 1); // Firework.
						break;
					}
					case 5:
					{
						giveItems(player, 6406, 2); // Firework.
						giveItems(player, 6407, 1); // Large Firework.
						break;
					}
					case 6:
					{
						giveItems(player, 6406, 3); // Firework.
						giveItems(player, 6407, 2); // Large Firework.
						break;
					}
					case 7:
					{
						giveItems(player, HAT_SHADOW_REWARD[getRandom(3)], 1);
						break;
					}
					case 8:
					{
						giveItems(player, 955, 1); // Scroll: Enchant Weapon (D).
						break;
					}
					case 9:
					{
						giveItems(player, 955, 1); // Scroll: Enchant Weapon (D).
						giveItems(player, 956, 1); // Scroll: Enchant Armor (D).
						break;
					}
					case 10:
					{
						giveItems(player, 951, 1); // Scroll: Enchant Weapon (C).
						break;
					}
					case 11:
					{
						giveItems(player, 951, 1); // Scroll: Enchant Weapon (C).
						giveItems(player, 952, 1); // Scroll: Enchant Armor (C).
						break;
					}
					case 12:
					{
						giveItems(player, 948, 1); // Scroll: Enchant Armor (B).
						break;
					}
					case 13:
					{
						giveItems(player, 729, 1); // Scroll: Enchant Weapon (A).
						break;
					}
					case 14:
					{
						giveItems(player, HAT_EVENT_REWARD[getRandom(3)], 1);
						break;
					}
					case 15:
					{
						giveItems(player, 13992, 1); // Grade S Accessory Chest (Event).
						break;
					}
					case 16:
					{
						giveItems(player, 8762, 1); // Top-Grade Life Stone: level 76.
						break;
					}
					case 17:
					{
						giveItems(player, 959, 1); // Scroll: Enchant Weapon (S).
						break;
					}
					case 18:
					{
						giveItems(player, 13991, 1); // Grade S Armor Chest (Event).
						break;
					}
					case 19:
					{
						giveItems(player, 13990, 1); // Grade S Weapon Chest (Event).
						break;
					}
					case 20:
					{
						giveItems(player, CRYSTAL_REWARD[getRandom(3)], 1); // Red/Blue/Green Soul Crystal - Stage 14.
						break;
					}
					case 21:
					{
						giveItems(player, 8762, 1); // Top-Grade Life Stone: level 76.
						giveItems(player, 8752, 1); // High-Grade Life Stone: level 76.
						giveItems(player, CRYSTAL_REWARD[getRandom(3)], 1); // Red/Blue/Green Soul Crystal - Stage 14.
						break;
					}
					case 22:
					{
						giveItems(player, 13989, 1); // S80 Grade Armor Chest (Event).
						break;
					}
					case 23:
					{
						giveItems(player, 13988, 1); // S80 Grade Weapon Chest (Event).
						break;
					}
					default:
					{
						if (enchantLevel > 23)
						{
							giveItems(player, 13988, 1); // S80 Grade Weapon Chest (Event).
						}
						break;
					}
				}

				takeItems(player, MASTER_YOGI_STAFF, 1);
				htmltext = "32599-rewardok.htm";
			}
			else
			{
				htmltext = "32599-rewardnostaff.htm";
			}
		}

		return htmltext;
	}

	/**
	 * This method handles the initial interaction between a {@code Player} and an {@code Npc}.<br>
	 * It determines which dialogue file to display based on the NPC's unique ID.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".htm";
	}

	/**
	 * This is the entry point for the {@code MasterOfEnchanting} class.<br>
	 * It initializes a new instance of the event handler.
	 */

}
