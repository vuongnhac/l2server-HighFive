#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the Mercenary Medic Selina.<br>
 * It defines her behaviors and actions as a {@code Script}.
 * @author Zoey76
 */
internal class Selina : WorldScript
{
	// NPC
	private const int SELINA = 31556;

	// Items
	private const int GOLDEN_RAM_BADGE_RECRUIT = 7246;
	private const int GOLDEN_RAM_BADGE_SOLDIER = 7247;
	private const int GOLDEN_RAM_COIN = 7251;

	// Skills
	private static readonly Map<string, BuffHolder> BUFFS = new();
	static Selina()
	{
		BUFFS.put("4359", new BuffHolder(4359, 2, 2)); // Focus
		BUFFS.put("4360", new BuffHolder(4360, 2, 2)); // Death Whisper
		BUFFS.put("4345", new BuffHolder(4345, 3, 3)); // Might
		BUFFS.put("4355", new BuffHolder(4355, 2, 3)); // Acumen
		BUFFS.put("4352", new BuffHolder(4352, 1, 3)); // Berserker Spirit
		BUFFS.put("4354", new BuffHolder(4354, 2, 3)); // Vampiric Rage
		BUFFS.put("4356", new BuffHolder(4356, 1, 6)); // Empower
		BUFFS.put("4357", new BuffHolder(4357, 2, 6)); // Haste
	}

	/**
	 * Initializes the {@code Selina} script.<br>
	 * This constructor registers all necessary NPC and talk IDs.<br>
	 * It prepares the AI for interaction with players.
	 */
	public Selina()
	{
		addStartNpc(SELINA);
		addTalkId(SELINA);
		addFirstTalkId(SELINA);
		addSpellFinishedId(SELINA);
	}

	/**
	 * Handles specific events triggered by the {@code Player}.<br>
	 * It checks if the player has enough items to receive a buff.<br>
	 * If valid, it casts the skill and returns the result.<br>
	 * Otherwise, it logs a warning or returns a default message.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} instance involved in the interaction.
	 * @param player The {@code Player} instance interacting with the NPC.
	 * @return A string representing the response or HTML file to display.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		BuffHolder buff = BUFFS.get(@event);
		if (buff != null)
		{
			if ((getQuestItemsCount(player, GOLDEN_RAM_COIN) >= buff.getCost()))
			{
				castSkill(npc, player, buff);
				return null;
			}
		}
		else
		{
			LOGGER.warning("Selina" + " AI: player " + player + " sent invalid bypass: " + @event);
		}

		return "31556-02.html";
	}

	/**
	 * Determines the correct dialogue to show when a player talks to this NPC for the first time.<br>
	 * It checks if the {@code Player} has specific quest items.
	 * @param npc The {@code Npc} instance that is being interacted with.
	 * @param player The {@code Player} instance who initiated the conversation.
	 * @return A {@code String} representing the filename of the HTML dialogue to display.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		string htmltext;
		if (hasQuestItems(player, GOLDEN_RAM_BADGE_SOLDIER))
		{
			htmltext = "31556-08.html";
		}
		else if (hasQuestItems(player, GOLDEN_RAM_BADGE_RECRUIT))
		{
			htmltext = "31556-01.html";
		}
		else
		{
			htmltext = "31556-09.html";
		}

		return htmltext;
	}

	/**
	 * Handles logic after a spell is completed.<br>
	 * This method checks if the {@code Skill} used provides a specific buff.<br>
	 * If it does, it removes the required amount of {@code GOLDEN_RAM_COIN} from the {@code Player}.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who received the effect or paid the cost.
	 * @param skill The {@code Skill} object used to trigger this event.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		BuffHolder buff = BUFFS.get(JInteger.toString(skill.getId()));
		if (buff != null)
		{
			takeItems(player, GOLDEN_RAM_COIN, buff.getCost());
		}
	}

	/**
	 * This is the entry point for the {@code Selina} class.<br>
	 * It initializes a new instance of the {@code Selina} script.
	 * @param args Command line arguments passed to the program.
	 */

	public record BuffHolder : SkillHolder
	{
		public readonly int _cost;

		public BuffHolder(int skillId, int skillLevel, int cost) : base(skillId, skillLevel)
		{

			_cost = cost;
		}

		public int getCost()
		{
			return _cost;
		}
	}
}
