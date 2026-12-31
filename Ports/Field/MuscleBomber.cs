#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code MuscleBomber} NPC.<br>
 * It handles how this specific mob interacts with players and other entities in the game world.
 * @author Zoey76
 * @since 2.6.0.0
 */
internal class MuscleBomber : WorldScript
{
	// NPC
	private const int MUSCLE_BOMBER = 25724;
	private const int DRAKOS_ASSASSIN = 22823;

	// Skills
	private static readonly SkillHolder ENHANCE_LEVEL_1 = new SkillHolder(6842, 1);
	private static readonly SkillHolder ENHANCE_LEVEL_2 = new SkillHolder(6842, 2);

	// Variables
	private const string HIGH_HP_FLAG = "HIGH_HP_FLAG";
	private const string MED_HP_FLAG = "MED_HP_FLAG";
	private const string LIMIT_FLAG = "LIMIT_FLAG";

	// Timers
	private const string TIMER_SUMMON = "TIMER_SUMMON";
	private const string TIMER_LIMIT = "TIMER_LIMIT";

	// Misc
	private const int MAX_CHASE_DIST = 2500;
	private const double HIGH_HP_PERCENTAGE = 0.80;
	private const double MED_HP_PERCENTAGE = 0.50;

	/**
	 * Initializes a new instance of the {@code MuscleBomber} class.<br>
	 * This constructor registers the required attack ID for the NPC.
	 */
	public MuscleBomber()
	{
		addAttackId(MUSCLE_BOMBER);
	}

	/**
	 * Handles specific events for the {@code MuscleBomber} script.<br>
	 * It manages timers and spawning logic based on the provided event type.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case TIMER_LIMIT:
			{
				npc.getVariables().set(LIMIT_FLAG, true);
				break;
			}
			case TIMER_SUMMON:
			{
				if (!npc.isDead() && !npc.getVariables().getBoolean(LIMIT_FLAG, false))
				{
					if (player != null)
					{
						int npcX = npc.getX();
						int npcY = npc.getY();
						int npcZ = npc.getZ();
						int npcHeading = npc.getHeading();
						addAttackDesire(addSpawn(DRAKOS_ASSASSIN, npcX + getRandom(100), npcY + getRandom(10), npcZ, npcHeading, false, 0), player);
						addAttackDesire(addSpawn(DRAKOS_ASSASSIN, npcX + getRandom(100), npcY + getRandom(10), npcZ, npcHeading, false, 0), player);
					}

					startScriptTimer(TIMER_SUMMON, 60000, npc, player);
				}
				break;
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method checks health thresholds to trigger specific skills and timers.<br>
	 * It also ensures the {@code Npc} teleports back if it moves too far from its spawn.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}

		double currentHp = npc.getCurrentHp();
		int maxHp = npc.getMaxHp();
		if ((currentHp < (maxHp * HIGH_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(HIGH_HP_FLAG, false))
		{
			npc.getVariables().set(HIGH_HP_FLAG, true);
			addSkillCastDesire(npc, npc, ENHANCE_LEVEL_1, 99999);
		}

		if ((currentHp < (maxHp * MED_HP_PERCENTAGE)) && !npc.getVariables().getBoolean(MED_HP_FLAG, false))
		{
			npc.getVariables().set(MED_HP_FLAG, true);
			addSkillCastDesire(npc, npc, ENHANCE_LEVEL_2, 99999);
			startScriptTimer(TIMER_SUMMON, 60000, npc, attacker);
			startScriptTimer(TIMER_LIMIT, 300000, npc, attacker);
		}
	}

	/**
	 * This is the entry point for the {@code MuscleBomber} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
