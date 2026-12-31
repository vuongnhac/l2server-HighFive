#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for {@code GraveRobbers}.<br>
 * It handles logic for specific types such as Grove Robber Summoner and Grove Robber Megician.
 * @author Zealar, Mobius
 */
internal class GraveRobbers : WorldScript
{
	private const int GRAVE_ROBBER_SUMMONER = 22678;
	private const int GRAVE_ROBBER_MEGICIAN = 22679;

	/**
	 * Private constructor for the {@code GraveRobbers} class.<br>
	 * This constructor registers the required spawn IDs.
	 */
	private GraveRobbers()
	{
		addSpawnId(GRAVE_ROBBER_SUMMONER, GRAVE_ROBBER_MEGICIAN);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It initializes the minions for the specific NPC.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		foreach (MinionHolder minionHolder in Each(npc.getTemplate().getParameters().getMinionList("Privates" + getRandom(1, 2))))
		{
			addMinion(npc.asMonster(), minionHolder.getId());
		}
	}

	/**
	 * This is the entry point for the {@code GraveRobbers} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
