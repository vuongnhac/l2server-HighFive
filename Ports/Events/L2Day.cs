#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code L2Day} event.<br>
 * It manages the logic and behaviors associated with this specific long-time event.
 */
internal class L2Day : LongTimeEvent
{
	// NPCs
	private static readonly Map<int, int> MANAGERS = new();
	static L2Day()
	{
		MANAGERS.put(31854, 7117); // Talking Island Village
		MANAGERS.put(31855, 7118); // Elven Village
		MANAGERS.put(31856, 7119); // Dark Elven Village
		MANAGERS.put(31857, 7121); // Dwarven Village
		MANAGERS.put(31858, 7120); // Orc Village
	}

	// Items
	private const int A = 3875;
	private const int C = 3876;
	private const int E = 3877;
	private const int F = 3878;
	private const int G = 3879;
	private const int H = 3880;
	private const int I = 3881;
	private const int L = 3882;
	private const int N = 3883;
	private const int O = 3884;
	private const int R = 3885;
	private const int S = 3886;
	private const int T = 3887;
	private const int II = 3888;

	// Rewards
	private static readonly ItemChanceHolder[] L2_REWARDS = new ItemChanceHolder[] {
		new ItemChanceHolder(10260, 90, 3), // Alacrity Juice
		new ItemChanceHolder(10261, 85, 3), // Accuracy Juice
		new ItemChanceHolder(10262, 80, 3), // Critical Hit Juice
		new ItemChanceHolder(10263, 75, 3), // Critical Rate Juice
		new ItemChanceHolder(10264, 70, 3), // Casting Spd. Juice
		new ItemChanceHolder(10265, 65, 3), // Evasion Juice
		new ItemChanceHolder(10266, 60, 3), // M. Atk. Juice
		new ItemChanceHolder(10267, 55, 3), // Power Juice
		new ItemChanceHolder(10268, 50, 3), // Speed Juice
		new ItemChanceHolder(10269, 45, 3), // Defense Juice
		new ItemChanceHolder(10270, 40, 3), // MP Consumption Juice
		new ItemChanceHolder(9546, 37, 2), // Fire Stone
		new ItemChanceHolder(9547, 34, 2), // Water Stone
		new ItemChanceHolder(9548, 31, 2), // Earth Stone
		new ItemChanceHolder(9549, 28, 2), // Wind Stone
		new ItemChanceHolder(9550, 25, 2), // Dark Stone
		new ItemChanceHolder(9551, 22, 2), // Holy Stone
		new ItemChanceHolder(8947, 19, 1), // L2day - Rabbit Ears
		new ItemChanceHolder(8948, 16, 1), // L2day - Little Angel Wings
		new ItemChanceHolder(8949, 13, 1), // L2day - Fairy Antennae
		new ItemChanceHolder(3959, 10, 2), // Blessed Scroll of Resurrection (Event)
		new ItemChanceHolder(3958, 7, 2), // Blessed Scroll of Escape (Event)
		new ItemChanceHolder(8752, 4, 2), // High-Grade Life Stone - Level 76
		new ItemChanceHolder(8762, 1, 1), // Top-Grade Life Stone - Level 76
		new ItemChanceHolder(6660, 0, 1), // Ring of Queen Ant
	};
	private static readonly ItemChanceHolder[] NC_REWARDS = new ItemChanceHolder[] {
		new ItemChanceHolder(10260, 90, 2), // Alacrity Juice
		new ItemChanceHolder(10261, 85, 2), // Accuracy Juice
		new ItemChanceHolder(10262, 80, 2), // Critical Hit Juice
		new ItemChanceHolder(10263, 75, 2), // Critical Rate Juice
		new ItemChanceHolder(10264, 70, 2), // Casting Spd. Juice
		new ItemChanceHolder(10265, 65, 2), // Evasion Juice
		new ItemChanceHolder(10266, 60, 2), // M. Atk. Juice
		new ItemChanceHolder(10267, 55, 2), // Power Juice
		new ItemChanceHolder(10268, 50, 2), // Speed Juice
		new ItemChanceHolder(10269, 45, 2), // Defense Juice
		new ItemChanceHolder(10270, 40, 2), // MP Consumption Juice
		new ItemChanceHolder(9546, 37, 1), // Fire Stone
		new ItemChanceHolder(9547, 34, 1), // Water Stone
		new ItemChanceHolder(9548, 31, 1), // Earth Stone
		new ItemChanceHolder(9549, 28, 1), // Wind Stone
		new ItemChanceHolder(9550, 25, 1), // Dark Stone
		new ItemChanceHolder(9551, 22, 1), // Holy Stone
		new ItemChanceHolder(8948, 19, 1), // L2day - Little Angel Wings
		new ItemChanceHolder(8949, 16, 1), // L2day - Fairy Antennae
		new ItemChanceHolder(8950, 13, 1), // L2day - Feathered Hat
		new ItemChanceHolder(3959, 10, 1), // Blessed Scroll of Resurrection (Event)
		new ItemChanceHolder(3958, 7, 1), // Blessed Scroll of Escape (Event)
		new ItemChanceHolder(8742, 4, 2), // Mid-Grade Life Stone - Level 76
		new ItemChanceHolder(8752, 1, 1), // High-Grade Life Stone - Level 76
		new ItemChanceHolder(6661, 0, 1), // Earring of Orfen
	};
	private static readonly ItemChanceHolder[] CH_REWARDS = new ItemChanceHolder[] {
		new ItemChanceHolder(10260, 90, 1), // Alacrity Juice
		new ItemChanceHolder(10261, 85, 1), // Accuracy Juice
		new ItemChanceHolder(10262, 80, 1), // Critical Hit Juice
		new ItemChanceHolder(10263, 75, 1), // Critical Rate Juice
		new ItemChanceHolder(10264, 70, 1), // Casting Spd. Juice
		new ItemChanceHolder(10265, 65, 1), // Evasion Juice
		new ItemChanceHolder(10266, 60, 1), // M. Atk. Juice
		new ItemChanceHolder(10267, 55, 1), // Power Juice
		new ItemChanceHolder(10268, 50, 1), // Speed Juice
		new ItemChanceHolder(10269, 45, 1), // Defense Juice
		new ItemChanceHolder(10270, 40, 1), // MP Consumption Juice
		new ItemChanceHolder(9546, 37, 1), // Fire Stone
		new ItemChanceHolder(9547, 34, 1), // Water Stone
		new ItemChanceHolder(9548, 31, 1), // Earth Stone
		new ItemChanceHolder(9549, 28, 1), // Wind Stone
		new ItemChanceHolder(9550, 25, 1), // Dark Stone
		new ItemChanceHolder(9551, 22, 1), // Holy Stone
		new ItemChanceHolder(8949, 19, 1), // L2day - Fairy Antennae
		new ItemChanceHolder(8950, 16, 1), // L2day - Feathered Hat
		new ItemChanceHolder(8951, 13, 1), // L2day - Artisan's Goggles
		new ItemChanceHolder(3959, 10, 1), // Blessed Scroll of Resurrection (Event)
		new ItemChanceHolder(3958, 7, 1), // Blessed Scroll of Escape (Event)
		new ItemChanceHolder(8742, 4, 1), // Mid-Grade Life Stone - Level 76
		new ItemChanceHolder(8752, 1, 1), // High-Grade Life Stone - Level 76
		new ItemChanceHolder(6662, 0, 1), // Ring of Core
	};

	/**
	 * Private constructor for the {@code L2Day} class.<br>
	 * This constructor initializes the event by registering NPCs.<br>
	 * It populates the starting, first talk, and regular talk IDs.
	 */
	private L2Day()
	{
		Set<int> managersKeys = MANAGERS.keySet();
		addStartNpc(managersKeys);
		addFirstTalkId(managersKeys);
		addTalkId(managersKeys);
	}

	/**
	 * Handles the logic for specific event actions.<br>
	 * It checks player items and provides rewards based on the {@code event} type.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = @event;
		switch (@event)
		{
			case "collect_l2":
			{
				if (hasQuestItems(player, L, I, N, E, A, G, II) && (getQuestItemsCount(player, E) > 1))
				{
					takeItems(player, 1, L, I, N, E, A, G, E, II);
					int random = getRandom(100);
					if (random >= 95)
					{
						giveItems(player, MANAGERS[npc.getId()], 2);
					}
					else
					{
						foreach (ItemChanceHolder holder in Each(L2_REWARDS))
						{
							if (random >= holder.getChance())
							{
								giveItems(player, holder);
								break;
							}
						}
					}

					htmltext = "manager-1.htm";
				}
				else
				{
					htmltext = "manager-no.htm";
				}
				break;
			}
			case "collect_nc":
			{
				if (hasQuestItems(player, N, C, S, O, F, T))
				{
					takeItems(player, 1, N, C, S, O, F, T);
					int random = getRandom(100);
					if (random >= 95)
					{
						giveItems(player, MANAGERS[npc.getId()], 1);
					}
					else
					{
						foreach (ItemChanceHolder holder in Each(NC_REWARDS))
						{
							if (random >= holder.getChance())
							{
								giveItems(player, holder);
								break;
							}
						}
					}

					htmltext = "manager-1.htm";
				}
				else
				{
					htmltext = "manager-no.htm";
				}
				break;
			}
			case "collect_ch":
			{
				if (hasQuestItems(player, C, H, R, O, N, I, L, E) && (getQuestItemsCount(player, C) > 1))
				{
					takeItems(player, 1, C, H, R, O, N, I, C, L, E);
					int random = getRandom(100);
					if (random >= 95)
					{
						giveItems(player, MANAGERS[npc.getId()], 1);
					}
					else
					{
						foreach (ItemChanceHolder holder in Each(CH_REWARDS))
						{
							if (random >= holder.getChance())
							{
								giveItems(player, holder);
								break;
							}
						}
					}

					htmltext = "manager-1.htm";
				}
				else
				{
					htmltext = "manager-no.htm";
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Handles the dialogue when a {@code Player} speaks to an {@code Npc} for the first time.<br>
	 * This method determines which HTML file to display based on the interaction.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return "manager-1.htm";
	}

	/**
	 * This is the entry point for the {@code L2Day} class.<br>
	 * It initializes a new instance of the event handler.
	 */

}
