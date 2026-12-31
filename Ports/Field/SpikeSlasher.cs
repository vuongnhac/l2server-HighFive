#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Spike Slasher} within the {@code DragonValley} area.<br>
 * It covers the low-health minion summoning behavior of this NPC.
 * @author Trevor The Third
 */
internal class SpikeSlasher : WorldScript
{
	// NPC
	private const int SPIKE_SLASHER = 25723;
	private const int GEM_DRAGON = 25733;

	// Skills
	private const int SUMMON_SUBORDINATE = 6841;

	// Misc
	private const int SPAWN_COUNT = 3;
	private const int MIN_ADD_SPAWN = 1;
	private const int MAX_ADD_SPAWN = 3;

	/**
	 * Private constructor for the {@code SpikeSlasher} class.<br>
	 * This constructor initializes the script by registering the {@code Spike Slasher} NPC trigger.<br>
	 */
	private SpikeSlasher()
	{
		addAttackId(SPIKE_SLASHER);
	}

	/**
	 * Handles script timer and custom events for spawning minions.<br>
	 * Spawns a {@code Demons' Banquet}s and commands them to attack the target player
	 * @param event the event name
	 * @param npc the NPC handling the event
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("SPAWN_MINIONS") && (npc != null) && !npc.isDead())
		{
			Creature playable = npc.getVariables().getObject<Creature>("playable");
			int spawnCount = SPAWN_COUNT + getRandom(MIN_ADD_SPAWN, MAX_ADD_SPAWN);
			for (int i = 0; i < spawnCount; i++)
			{
				Npc spawn = addSpawn(GEM_DRAGON, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
				addAttackDesire(spawn, playable);
			}
		}
	}

	/**
	 * Handles the logic when a Spike Slasher trigger {@code Npc} is attacked by a {@code Player}.<br>
	 * Once below half health, it will summon a {@code Gem Dragon} minions to attack the attacker.<br>
	 * Once below fourth health, it will summon {@code Gem Dragon} minions again to attack the attacker.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		int valSpikeSlasher = npc.getScriptValue();
		if (valSpikeSlasher >= 2)
		{
			return;
		}

		if (npc.getCurrentHp() > (npc.getMaxHp() / 2))
		{
			return;
		}

		if ((valSpikeSlasher == 1) && (npc.getCurrentHp() > (npc.getMaxHp() / 4)))
		{
			return;
		}
		npc.setScriptValue(valSpikeSlasher + 1);

		npc.getVariables().set("playable", attacker);
		npc.setScriptValue(valSpikeSlasher + 1);
		npc.setTarget(npc);
		npc.doCast(SkillData.getInstance().getSkill(SUMMON_SUBORDINATE, 1));
		startScriptTimer("SPAWN_MINIONS", 5000, npc);
	}

	/**
	 * This is the main entry point for the {@code SpikeSlasher} class.<br>
	 * It initializes a new instance of the {@code SpikeSlasher} script.
	 * @param args Command line arguments passed to the application.
	 */

}
