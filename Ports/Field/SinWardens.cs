#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class manages the behavior of {@code SinWarden} entities.<br>
 * It handles their disappearance logic and specific chat messages.
 * @author GKR
 */
internal class SinWardens : WorldScript
{
	private static readonly int[] SIN_WARDEN_MINIONS = new int[] {
		22424,
		22425,
		22426,
		22427,
		22428,
		22429,
		22430,
		22432,
		22433,
		22434,
		22435,
		22436,
		22437,
		22438
	};

	private readonly Map<int, int> killedMinionsCount = new();

	/**
	 * Private constructor for the {@code SinWardens} class.<br>
	 * It initializes the script by registering minion IDs.<br>
	 * This prevents other classes from creating new instances.
	 */
	private SinWardens()
	{
		addKillId(SIN_WARDEN_MINIONS);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles special logic for minions and their masters.<br>
	 * If a master reaches 5 kills, it will speak and die.
	 * @param npc The {@code Npc} that was just killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon Whether the entity was a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.isMinion())
		{
			Npc master = npc.asMonster().getLeader();
			if ((master != null) && !master.isDead())
			{
				int objectId = master.getObjectId();
				int killedCount = killedMinionsCount.containsKey(objectId) ? killedMinionsCount.get(objectId).Value : 0;
				killedCount++;

				if (killedCount == 5)
				{
					master.broadcastPacket(new NpcSay(objectId, ChatType.NPC_GENERAL, master.getId(), NpcStringId.WE_MIGHT_NEED_NEW_SLAVES_I_LL_BE_BACK_SOON_SO_WAIT));
					master.doDie(killer);
					killedMinionsCount.remove(objectId);
				}
				else
				{
					killedMinionsCount.put(objectId, killedCount);
				}
			}
		}
	}

	/**
	 * This is the entry point for the {@code SinWardens} class.<br>
	 * It initializes a new instance of the script to start the logic.
	 * @param args Command line arguments passed to the program.
	 */

}
