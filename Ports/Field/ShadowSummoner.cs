#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code ShadowSummoner} NPC.<br>
 * It handles how the entity interacts with players and other creatures in the game world.
 * @author Zoey76
 * @since 2.6.0.0
 */
internal class ShadowSummoner : WorldScript
{
	// NPCs
	private const int SHADOW_SUMMONER = 25722;
	private const int DEMONS_BANQUET_1 = 25730;
	private const int DEMONS_BANQUET_2 = 25731;

	// Skills
	private static readonly SkillHolder SUMMON_SKELETON = new SkillHolder(6835, 1);

	// Variables
	private const string LOW_HP_FLAG = "LOW_HP_FLAG";
	private const string LIMIT_FLAG = "LIMIT_FLAG";

	// Timers
	private const string SUMMON_TIMER = "SUMMON_TIMER";
	private const string FEED_TIMER = "FEED_TIMER";
	private const string LIMIT_TIMER = "LIMIT_TIMER";
	private const string DELAY_TIMER = "DELAY_TIMER";

	// Misc
	private const int MAX_CHASE_DIST = 2500;
	private const double MIN_HP_PERCENTAGE = 0.25;

	/**
	 * Initializes a new instance of the {@code ShadowSummoner} class.<br>
	 * This constructor registers the required attack and vision IDs for the NPC.
	 */
	public ShadowSummoner()
	{
		addAttackId(SHADOW_SUMMONER);
		addCreatureSeeId(SHADOW_SUMMONER);
	}

	/**
	 * Handles specific script events for the {@code ShadowSummoner}.<br>
	 * It manages timers for summoning, feeding, and limiting actions.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} interacting with the NPC.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (npc.isDead())
		{
			return;
		}

		if (SUMMON_TIMER.equals(@event))
		{
			if (!npc.getVariables().getBoolean(LIMIT_FLAG, false))
			{
				startScriptTimer(DELAY_TIMER, 5000, npc, player);
				startScriptTimer(SUMMON_TIMER, 30000, npc, player);
			}
		}
		else if (FEED_TIMER.equals(@event))
		{
			if (!npc.getVariables().getBoolean(LIMIT_FLAG, false))
			{
				npc.getAI().setIntentionAttack(player);
				startScriptTimer(FEED_TIMER, 30000, npc, player);
			}
		}
		else if (LIMIT_TIMER.equals(@event))
		{
			npc.getVariables().set(LIMIT_FLAG, true);
		}
		else if (DELAY_TIMER.equals(@event))
		{
			addSkillCastDesire(npc, npc, SUMMON_SKELETON, 99999);
			Npc demonsBanquet = addSpawn(getRandom(2) < 1 ? DEMONS_BANQUET_1 : DEMONS_BANQUET_2, npc.getX() + 150, npc.getY() + 150, npc.getZ(), npc.getHeading(), false, 0);
			addAttackDesire(demonsBanquet, player, 10000);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * It checks if the {@code Npc} needs to teleport back to its spawn point.<br>
	 * It also triggers specific timers if the {@code Npc} health falls below a threshold.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Indicates if the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}

		if ((npc.getCurrentHp() < (npc.getMaxHp() * MIN_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(LOW_HP_FLAG, false))
		{
			npc.getVariables().set(LOW_HP_FLAG, true);
			startScriptTimer(SUMMON_TIMER, 1000, npc, attacker);
			startScriptTimer(FEED_TIMER, 30000, npc, attacker);
			startScriptTimer(LIMIT_TIMER, 600000, npc, attacker);
		}
	}

	/**
	 * This method is called when an {@code Npc} sees a {@code Creature}.<br>
	 * It checks if the target is a specific non-player entity.<br>
	 * If it matches, the NPC clears its aggro list and targets the creature with high priority.
	 * @param npc The {@code Npc} that spotted the creature.
	 * @param creature The {@code Creature} that was seen.
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (!creature.isPlayer() && (creature.getId() == DEMONS_BANQUET_2))
		{
			npc.asAttackable().clearAggroList();
			addAttackDesire(npc, creature, 99999);
		}
	}

	/**
	 * This is the entry point for the {@code ShadowSummoner} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
