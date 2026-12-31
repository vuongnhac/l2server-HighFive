#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence logic for the {@code IsleOfPrayer} area.<br>
 * This class manages specific behaviors and interactions within this zone.
 * @author Zoey76
 */
internal class IsleOfPrayer : WorldScript
{
	// Items
	private const int YELLOW_SEED_OF_EVIL_SHARD = 9593;
	private const int GREEN_SEED_OF_EVIL_SHARD = 9594;
	private const int BLUE_SEED_OF_EVIL_SHARD = 9595;
	private const int RED_SEED_OF_EVIL_SHARD = 9596;

	// Monsters
	private static readonly Map<int, ItemChanceHolder> MONSTERS = new();
	static IsleOfPrayer()
	{
		MONSTERS.put(22257, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2087)); // Island Guardian
		MONSTERS.put(22258, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2147)); // White Sand Mirage
		MONSTERS.put(22259, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2642)); // Muddy Coral
		MONSTERS.put(22260, new ItemChanceHolder(YELLOW_SEED_OF_EVIL_SHARD, 2292)); // Kleopora
		MONSTERS.put(22261, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1171)); // Seychelles
		MONSTERS.put(22262, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1173)); // Naiad
		MONSTERS.put(22263, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1403)); // Sonneratia
		MONSTERS.put(22264, new ItemChanceHolder(GREEN_SEED_OF_EVIL_SHARD, 1207)); // Castalia
		MONSTERS.put(22265, new ItemChanceHolder(RED_SEED_OF_EVIL_SHARD, 575)); // Chrysocolla
		MONSTERS.put(22266, new ItemChanceHolder(RED_SEED_OF_EVIL_SHARD, 493)); // Pythia
		MONSTERS.put(22267, new ItemChanceHolder(RED_SEED_OF_EVIL_SHARD, 770)); // Dark Water Dragon
		MONSTERS.put(22268, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 987)); // Shade
		MONSTERS.put(22269, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 995)); // Shade
		MONSTERS.put(22270, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 1008)); // Water Dragon Detractor
		MONSTERS.put(22271, new ItemChanceHolder(BLUE_SEED_OF_EVIL_SHARD, 1008)); // Water Dragon Detractor
	}

	/**
	 * Private constructor for the {@code IsleOfPrayer} class.<br>
	 * This constructor initializes the monster kill IDs.<br>
	 * It registers all keys from the {@code MONSTERS} map.
	 */
	private IsleOfPrayer()
	{
		addKillId(MONSTERS.keySet());
	}

	/**
	 * This method handles the logic when an {@code Npc} is killed.<br>
	 * It checks if the monster should drop a specific item based on its ID.<br>
	 * If the random chance is met, the item is given to the killer.
	 * @param npc The {@code Npc} that was just defeated.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates whether the killed entity was a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		ItemChanceHolder holder = MONSTERS.get(npc.getId());
		if (getRandom(10000) <= holder.getChance())
		{
			npc.dropItem(killer, holder);
		}
	}

	/**
	 * This method serves as the entry point for the {@code IsleOfPrayer} class.<br>
	 * It initializes a new instance of the {@code IsleOfPrayer} object.
	 * @param args A list of command line arguments passed to the program.
	 */

}
