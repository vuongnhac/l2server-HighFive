#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Bloody Karik}, {@code Bloody Berserker} and {@code Bloody Karinness} encounters within the {@code Antharas Lair} area.<br>
 * A dead one has a 10% chance to leave five more of its kind behind, and those five never chain again.
 * @author Trevor The Third, Altur
 */
internal class BloodyKarik : WorldScript
{
	// NPCs
	private static readonly int[] BLOODY_MOBS = new int[] {
		22854, // Bloody Karik
		22855, // Bloody Berserker
		22856 // Bloody Karinness
	};

	// Misc
	private const int SPAWN_COUNT = 5;
	private const int SPAWN_CHANCE = 10; // Percent.

	/**
	 * Private constructor for the {@code BloodyKarik} class.<br>
	 * This constructor initializes the script by registering the {@code Bloody Karik}, {@code Bloody Berserker} and {@code Bloody Karinness} NPC triggers.<br>
	 */
	private BloodyKarik()
	{
		addKillId(BLOODY_MOBS);
	}

	/**
	 * This method is called when a Bloody Karik, Bloody Berserker or Bloody Karinness is killed by a {@code Player}.<br>
	 * It has a 10% chance to spawn five more of its kind that do not chain.
	 * @param npc The {@code Npc} that was defeated.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the killed entity was a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int valBloodyKarik = npc.getScriptValue();
		if (valBloodyKarik >= 1)
		{
			return;
		}

		if (getRandom(100) >= SPAWN_CHANCE)
		{
			return;
		}

		int spawnCount = SPAWN_COUNT;
		for (int i = 0; i < spawnCount; i++)
		{
			Npc spawn = addSpawn(npc.getId(), npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
			spawn.setScriptValue(valBloodyKarik + 1);
			addAttackDesire(spawn, killer);
		}
	}

	/**
	 * This is the main entry point for the {@code BloodyKarik} class.<br>
	 * It initializes a new instance of the {@code BloodyKarik} script.
	 * @param args Command line arguments passed to the application.
	 */

}
