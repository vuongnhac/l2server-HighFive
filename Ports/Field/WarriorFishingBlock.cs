#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the Warrior Fishing Block.<br>
 * It defines the behavior of this specific NPC script.
 * @author Zoey76
 */
internal class WarriorFishingBlock : WorldScript
{
	// Monsters
	private static readonly int[] MONSTERS = new int[] {
		18319, // Caught Frog
		18320, // Caught Undine
		18321, // Caught Rakul
		18322, // Caught Sea Giant
		18323, // Caught Sea Horse Soldier
		18324, // Caught Homunculus
		18325, // Caught Flava
		18326, // Caught Gigantic Eye
	};

	// NPC Strings
	private static readonly NpcStringId[] NPC_STRINGS_ON_SPAWN = new NpcStringId[] {
		NpcStringId.CROAK_CROAK_FOOD_LIKE_S1_IN_THIS_PLACE,
		NpcStringId.S1_HOW_LUCKY_I_AM,
		NpcStringId.PRAY_THAT_YOU_CAUGHT_A_WRONG_FISH_S1
	};
	private static readonly NpcStringId[] NPC_STRINGS_ON_ATTACK = new NpcStringId[] {
		NpcStringId.DO_YOU_KNOW_WHAT_A_FROG_TASTES_LIKE,
		NpcStringId.I_WILL_SHOW_YOU_THE_POWER_OF_A_FROG,
		NpcStringId.I_WILL_SWALLOW_AT_A_MOUTHFUL
	};
	private static readonly NpcStringId[] NPC_STRINGS_ON_KILL = new NpcStringId[] {
		NpcStringId.UGH_NO_CHANCE_HOW_COULD_THIS_ELDER_PASS_AWAY_LIKE_THIS,
		NpcStringId.CROAK_CROAK_A_FROG_IS_DYING,
		NpcStringId.A_FROG_TASTES_BAD_YUCK
	};

	// Misc
	private const int CHANCE_TO_SHOUT_ON_ATTACK = 33;
	private const int DESPAWN_TIME = 50; // 50 seconds to despawn

	/**
	 * Initializes the {@code WarriorFishingBlock} script.<br>
	 * This constructor registers all required monster IDs for attack, kill, and spawn events.
	 */
	public WarriorFishingBlock()
	{
		addAttackId(MONSTERS);
		addKillId(MONSTERS);
		addSpawnId(MONSTERS);
	}

	/**
	 * Handles specific events for the warrior fishing block.<br>
	 * It processes logic for spawning and despawning behaviors.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "SPAWN":
			{
				WorldObject obj = npc.getTarget();
				if ((obj == null) || !obj.isPlayer())
				{
					npc.decayMe();
				}
				else
				{
					Player target = obj.asPlayer();
					npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(NPC_STRINGS_ON_SPAWN), target.getName());
					npc.asAttackable().addDamageHate(target, 0, 2000);
					npc.getAI().setIntentionAttack(target);

					startScriptTimer("DESPAWN", DESPAWN_TIME * 1000, npc, target);
				}
				break;
			}
			case "DESPAWN":
			{
				npc.decayMe();
				break;
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * It may trigger a random dialogue message based on a specific chance.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (getRandom(100) < CHANCE_TO_SHOUT_ON_ATTACK)
		{
			npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(NPC_STRINGS_ON_ATTACK));
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is killed.<br>
	 * It broadcasts a random message and cancels the despawn timer.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon Whether the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(NPC_STRINGS_ON_KILL));
		cancelScriptTimer("DESPAWN", npc, killer);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It cancels existing quest timers for the NPC.<br>
	 * It starts a new {@code SPAWN} quest timer for 2000 milliseconds.
	 * @param npc The {@code Npc} instance that just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		cancelScriptTimer("SPAWN", npc);
		cancelScriptTimer("DESPAWN", npc);
		startScriptTimer("SPAWN", 2000, npc);
	}

	/**
	 * This is the entry point for the {@code WarriorFishingBlock} class.<br>
	 * It initializes a new instance of the script.
	 * @param args The command line arguments passed to the program.
	 */

}
