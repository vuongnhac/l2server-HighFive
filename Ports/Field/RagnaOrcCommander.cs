#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code RagnaOrcCommander} NPC.<br>
 * It handles the specific actions and logic for this commander within the Den of Evil area.
 * @author Zealar, Mobius
 */
internal class RagnaOrcCommander : WorldScript
{
	private const int RAGNA_ORC_COMMANDER = 22694;

	/**
	 * Private constructor for the {@code RagnaOrcCommander} class.<br>
	 * This constructor initializes the spawn ID for the NPC.<br>
	 * It prevents other classes from creating new instances of this script.
	 */
	private RagnaOrcCommander()
	{
		addSpawnId(RAGNA_ORC_COMMANDER);
	}

	/**
	 * This method is called when the {@code Npc} is first created.<br>
	 * It initializes the minions for the commander based on its parameters.<br>
	 * It adds specific groups of minions to the NPC's active list.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in Each(npc.getTemplate().getParameters().getMinionList("Privates1")))
		{
			addMinion(npc.asMonster(), minionHolder.getId());
		}

		foreach (MinionHolder minionHolder in Each(npc.getTemplate().getParameters().getMinionList(getRandomBoolean() ? "Privates2" : "Privates3")))
		{
			addMinion(npc.asMonster(), minionHolder.getId());
		}
	}

	/**
	 * This is the entry point for the {@code RagnaOrcCommander} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
