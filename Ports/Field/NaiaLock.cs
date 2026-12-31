#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code NaiaLock} NPC.<br>
 * It ensures that all minions are removed from the game world once their master dies.
 * @author GKR
 */
internal class NaiaLock : WorldScript
{
	// NPCs
	private const int LOCK = 18491;

	/**
	 * Initializes a new instance of the {@code NaiaLock} class.<br>
	 * This constructor registers the specific NPC ID for the lock.
	 */
	public NaiaLock()
	{
		addKillId(LOCK);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for what happens after a death event.
	 * @param npc The {@code Npc} that was just killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon A boolean indicating if the kill was from a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.asMonster().getMinionList().onMasterDie(true);
	}
}
