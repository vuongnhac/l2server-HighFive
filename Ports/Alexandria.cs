#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence for the NPC {@code Alexandria}.<br>
 * It handles the behavior of the Armor Merchant in the Giran area.<br>
 * The logic is implemented as a {@code Script} to manage interactions and movements.
 * @author xban1x
 */
internal class Alexandria : WorldScript
{
	// NPC
	private const int ALEXANDRIA = 30098;

	// Items
	private static readonly ItemHolder[] REQUIRED_ITEMS = new ItemHolder[] {
		new ItemHolder(57, 7500000),
		new ItemHolder(5094, 50),
		new ItemHolder(6471, 25),
		new ItemHolder(9814, 4),
		new ItemHolder(9815, 3),
		new ItemHolder(9816, 5),
		new ItemHolder(9817, 5),
	};

	// Agathions
	private static readonly ItemChanceHolder[] LITTLE_DEVILS = new ItemChanceHolder[] {
		new AdditionalItemChanceHolder(10321, 600, 1, 10408),
		new ItemChanceHolder(10322, 10),
		new ItemChanceHolder(10323, 10),
		new ItemChanceHolder(10324, 5),
		new ItemChanceHolder(10325, 5),
		new ItemChanceHolder(10326, 370),
	};
	private static readonly ItemChanceHolder[] LITTLE_ANGELS = new ItemChanceHolder[] {
		new AdditionalItemChanceHolder(10315, 600, 1, 10408),
		new ItemChanceHolder(10316, 10),
		new ItemChanceHolder(10317, 10),
		new ItemChanceHolder(10318, 5),
		new ItemChanceHolder(10319, 5),
		new ItemChanceHolder(10320, 370),
	};
	private static readonly Map<string, List<ItemChanceHolder>> AGATHIONS = new();
	static Alexandria()
	{
		AGATHIONS.put("littleAngel", Arrays.asList(LITTLE_ANGELS));
		AGATHIONS.put("littleDevil", Arrays.asList(LITTLE_DEVILS));
	}

	/**
	 * Initializes the {@code Alexandria} script.<br>
	 * Registers the NPC ID and talk IDs for this entity.
	 */
	private Alexandria()
	{
		addStartNpc(ALEXANDRIA);
		addTalkId(ALEXANDRIA);
		addFirstTalkId(ALEXANDRIA);
	}

	/**
	 * Handles specific events for the Alexandria NPC.<br>
	 * It processes item rewards and HTML responses based on the event name.
	 * @param event The unique identifier for the script event.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} interacting with the NPC.
	 * @return The name of the HTML file to display, or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		if (@event.equals("30098-02.html"))
		{
			htmltext = @event;
		}
		else if (AGATHIONS.containsKey(@event))
		{
			int chance = getRandom(1000);
			int chance2 = 0;
			int chance3 = 0;
			foreach (ItemChanceHolder agathion in Each(AGATHIONS.get(@event)))
			{
				double agathionChance = agathion.getChance();
				chance3 = (int) (chance3 + agathionChance);
				if ((chance2 <= chance) && (chance < chance3))
				{
					if (takeAllItems(player, REQUIRED_ITEMS))
					{
						giveItems(player, agathion);
						htmltext = "30098-03.html";
						if (agathion is AdditionalItemChanceHolder)
						{
							giveItems(player, ((AdditionalItemChanceHolder) agathion).getAdditionalId(), 1);
							htmltext = "30098-03a.html";
						}
					}
					else
					{
						htmltext = "30098-04.html";
					}
					break;
				}

				chance2 = (int) (chance2 + agathionChance);
			}
		}

		return htmltext;
	}

	public record AdditionalItemChanceHolder : ItemChanceHolder
	{
		public readonly int _additionalId;

		public AdditionalItemChanceHolder(int id, int chance, long count, int additionalId) : base(id, chance, count)
		{

			_additionalId = additionalId;
		}

		public int getAdditionalId()
		{
			return _additionalId;
		}
	}

	/**
	 * Handles the initial interaction when a player talks to the NPC.<br>
	 * It returns the path to the specific dialogue file for this NPC.
	 * @param npc The {@code Npc} instance that is being interacted with.
	 * @param player The {@code Player} instance who initiated the conversation.
	 * @return A {@code String} representing the filename of the dialogue.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}

	/**
	 * This is the entry point for the {@code Alexandria} class.<br>
	 * It initializes a new instance of the {@code Alexandria} script.
	 * @param args Command line arguments passed to the program.
	 */

}
