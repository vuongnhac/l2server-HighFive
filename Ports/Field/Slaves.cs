#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for {@code Slaves} in the Hellbound area.<br>
 * It handles how these entities interact with players and other monsters within their environment.
 * @author DS
 */
internal class Slaves : WorldScript
{
	// NPCs
	private static readonly int[] MASTERS = new int[] {
		22320, // Junior Watchman
		22321, // Junior Summoner
	};

	// Locations
	private static readonly Location MOVE_TO = new Location(-25451, 252291, -3252, 3500);

	// Misc
	private const int TRUST_REWARD = 10;

	/**
	 * Initializes the {@code Slaves} script.<br>
	 * Registers the required spawn and kill IDs for the masters.
	 */
	public Slaves()
	{
		addSpawnId(MASTERS);
		addKillId(MASTERS);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It configures the monster's minion settings based on the current level.<br>
	 * It also sets a specific kill delay for the monster.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.asMonster().enableMinions(HellboundEngine.getInstance().getLevel() < 5);
		npc.asMonster().setOnKillDelay(1000);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the behavior of slaves after their master dies.<br>
	 * Slaves will stop attacking and move to a specific location.
	 * @param npc The {@code Npc} that was just killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon A boolean indicating if the kill was a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.asMonster().getMinionList() != null)
		{
			ICollection<Npc> slaves = npc.asMonster().getMinionList().getSpawnedMinions();
			if ((slaves != null) && !slaves.isEmpty())
			{
				foreach (Npc slave in Each(slaves))
				{
					if ((slave == null) || slave.isDead())
					{
						continue;
					}

					slave.clearAggroList();
					slave.abortAttack();
					slave.abortCast();
					slave.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THANK_YOU_FOR_SAVING_ME_FROM_THE_CLUTCHES_OF_EVIL);
					int level = HellboundEngine.getInstance().getLevel();
					if ((level >= 1) && (level <= 2))
					{
						HellboundEngine.getInstance().updateTrust(TRUST_REWARD, false);
					}

					slave.getAI().setIntentionMoveTo(MOVE_TO);
					slave.scheduleDespawn(slave.T.CorpseTime * 1000L);
				}
			}
		}
	}
}
