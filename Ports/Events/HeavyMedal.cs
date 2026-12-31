#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code HeavyMedal} event.<br>
 * It manages the behavior and logic of the event over a long duration.
 */
internal class HeavyMedal : LongTimeEvent
{
	private const int CAT_ROY = 31228;
	private const int CAT_WINNIE = 31229;
	private const int GLITTERING_MEDAL = 6393;

	private const int WIN_CHANCE = 50;

	private static readonly int[] MEDALS = new int[] {
		5,
		10,
		20,
		40
	};
	private static readonly int[] BADGES = new int[] {
		6399,
		6400,
		6401,
		6402
	};

	/**
	 * Private constructor for the {@code HeavyMedal} class.<br>
	 * This constructor initializes the event NPCs and talk IDs.<br>
	 * It prevents other classes from creating new instances of this event.
	 */
	private HeavyMedal()
	{
		addStartNpc(CAT_ROY);
		addStartNpc(CAT_WINNIE);
		addTalkId(CAT_ROY);
		addTalkId(CAT_WINNIE);
		addFirstTalkId(CAT_ROY);
		addFirstTalkId(CAT_WINNIE);
	}

	/**
	 * Handles the logic for specific event interactions.<br>
	 * It determines which HTML file to display based on the player's progress.<br>
	 * This method updates items and levels for game, heads, tails, or talk events.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = @event;
		int level = checkLevel(player);
		if (@event.equalsIgnoreCase("game"))
		{
			htmltext = getQuestItemsCount(player, GLITTERING_MEDAL) < MEDALS[level] ? "31229-no.htm" : "31229-game.htm";
		}
		else if (@event.equalsIgnoreCase("heads") || @event.equalsIgnoreCase("tails"))
		{
			if (getQuestItemsCount(player, GLITTERING_MEDAL) < MEDALS[level])
			{
				htmltext = "31229-" + @event.ToLowerInvariant() + "-10.htm";
			}
			else
			{
				takeItems(player, GLITTERING_MEDAL, MEDALS[level]);
				if (getRandom(100) > WIN_CHANCE)
				{
					level = 0;
				}
				else
				{
					if (level > 0)
					{
						takeItems(player, BADGES[level - 1], -1);
					}

					giveItems(player, BADGES[level], 1);
					playSound(player, QuestSound.ITEMSOUND_QUEST_ITEMGET);
					level++;
				}

				htmltext = "31229-" + @event.ToLowerInvariant() + "-" + level + ".htm";
			}
		}
		else if (@event.equalsIgnoreCase("talk"))
		{
			htmltext = npc.getId() + "-lvl-" + level + ".htm";
		}

		return htmltext;
	}

	/**
	 * Handles the logic when a player talks to an {@code Npc} for the first time.<br>
	 * It initializes the quest state if it does not exist.<br>
	 * It returns the filename of the dialogue to display.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (player.getQuestState(getName()) == null)
		{
			newQuestState(player);
		}

		return npc.getId() + ".htm";
	}

	/**
	 * Determines the current progress level of a player.<br>
	 * This method checks for specific quest items in the {@code Player} inventory.<br>
	 * It returns an integer representing the highest level reached.
	 */
	public int checkLevel(Player player)
	{
		int level = 0;
		if (hasQuestItems(player, 6402))
		{
			level = 4;
		}
		else if (hasQuestItems(player, 6401))
		{
			level = 3;
		}
		else if (hasQuestItems(player, 6400))
		{
			level = 2;
		}
		else if (hasQuestItems(player, 6399))
		{
			level = 1;
		}

		return level;
	}

	/**
	 * This is the entry point for the {@code HeavyMedal} class.<br>
	 * It initializes a new instance of the event handler.
	 */

}
