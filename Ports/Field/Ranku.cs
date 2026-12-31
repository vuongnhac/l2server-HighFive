#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code Ranku} NPC.<br>
 * It handles the logic for how this entity interacts with players and other entities in the game world.
 * @author GKR
 */
internal class Ranku : WorldScript
{
	// NPCs
	private const int RANKU = 25542;
	private const int MINION = 32305;
	private const int MINION_2 = 25543;

	// Misc
	private readonly Set<int> MY_TRACKING_SET = new();

	/**
	 * Initializes the {@code Ranku} script.<br>
	 * Registers the required attack and kill IDs for this NPC.
	 */
	public Ranku()
	{
		addAttackId(RANKU);
		addKillId(RANKU, MINION);
	}

	/**
	 * Handles specific events for the {@code Ranku} NPC.<br>
	 * This method checks for a "checkup" event to manage minion health.<br>
	 * It reduces the HP of tracked minions if they are alive.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} instance where the event occurred.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("checkup") && (npc.getId() == RANKU) && !npc.isDead())
		{
			foreach (Npc minion in Each(npc.asMonster().getMinionList().getSpawnedMinions()))
			{
				if ((minion != null) && !minion.isDead() && MY_TRACKING_SET.contains(minion.getObjectId()))
				{
					Player killer = getRandomEntry(World.getVisibleObjectsInRange<Player>(minion, 4000));
					minion.reduceCurrentHp(minion.getMaxHp() / 100, killer, null);
				}
			}

			startScriptTimer("checkup", 1000, npc);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method checks if the target is a specific boss and triggers unique dialogue for its minions.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Indicates if the attack was performed by a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if (npc.getId() == RANKU)
		{
			foreach (Npc minion in Each(npc.asMonster().getMinionList().getSpawnedMinions()))
			{
				if ((minion != null) && !minion.isDead() && !MY_TRACKING_SET.contains(minion.getObjectId()))
				{
					minion.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.DON_T_KILL_ME_PLEASE_SOMETHING_S_STRANGLING_ME);
					startScriptTimer("checkup", 1000, npc);
					MY_TRACKING_SET.add(minion.getObjectId());
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles specific logic for minions and the main boss.<br>
	 * It updates tracking sets and can spawn new entities.
	 * @param npc The {@code Npc} that was just killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		if (npcId == MINION)
		{
			MY_TRACKING_SET.remove(npc.getObjectId());

			Npc master = npc.asMonster().getLeader();
			if ((master != null) && !master.isDead())
			{
				Npc minion2 = MinionList.spawnMinion(master, MINION_2);
				minion2.teleToLocation(npc.getLocation());
			}
		}
		else if (npcId == RANKU)
		{
			foreach (Npc minion in Each(npc.asMonster().getMinionList().getSpawnedMinions()))
			{
				MY_TRACKING_SET.remove(minion.getObjectId());
			}
		}
	}
}
