#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the artificial intelligence behavior for the Ragna Orc Hero.<br>
 * This class handles the specific actions and logic for this NPC within the {@code DenOfEvil} area.
 * @author Zealar, Mobius
 */
internal class RagnaOrcHero : WorldScript
{
	private const int RAGNA_ORC_HERO = 22693;

	/**
	 * Private constructor for the {@code RagnaOrcHero} class.<br>
	 * This constructor initializes the spawn ID for this script.<br>
	 * It prevents other classes from creating new instances of this class.
	 */
	private RagnaOrcHero()
	{
		addSpawnId(RAGNA_ORC_HERO);
	}

	/**
	 * This method is called when an {@code Npc} is spawned.<br>
	 * It initializes the minions for the NPC based on its parameters.<br>
	 * It selects a random group of minions to add to the entity.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in Each(npc.getTemplate().getParameters().getMinionList(getRandom(100) < 70 ? "Privates1" : "Privates2")))
		{
			addMinion(npc.asMonster(), minionHolder.getId());
		}
	}

	/**
	 * This is the main entry point for the {@code RagnaOrcHero} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
