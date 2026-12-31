#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code DustRider} mob.<br>
 * It handles the logic for how this entity interacts with players and other NPCs in the game world.
 * @author Zoey76
 * @since 2.6.0.0
 */
internal class DustRider : WorldScript
{
	private const int DUST_RIDER = 25719;

	// Skills
	private static readonly SkillHolder NPC_HASTE_LEVEL_3 = new SkillHolder(6914, 3);

	// Variables
	private const string CAST_FLAG = "CAST_FLAG";

	// Misc
	private const int MAX_CHASE_DIST = 2500;
	private const double MIN_HP_PERCENTAGE = 0.30;

	/**
	 * Initializes a new instance of the {@code DustRider} class.<br>
	 * This constructor registers the default attack ID for this entity.
	 */
	public DustRider()
	{
		addAttackId(DUST_RIDER);
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked.<br>
	 * It checks if the {@code Npc} needs to return to its spawn point.<br>
	 * It also triggers a skill cast if the {@code Npc} health is low.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} who performed the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Indicates if the attack came from a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (LocationUtil.calculateDistance(npc, spawn, false, false) > MAX_CHASE_DIST)
		{
			npc.teleToLocation(spawn.getX(), spawn.getY(), spawn.getZ());
		}

		if (!npc.getVariables().getBoolean(CAST_FLAG, false) && (npc.getCurrentHp() < (npc.getMaxHp() * MIN_HP_PERCENTAGE)))
		{
			npc.getVariables().set(CAST_FLAG, true);
			addSkillCastDesire(npc, npc, NPC_HASTE_LEVEL_3, 99999);
		}
	}

	/**
	 * This is the main entry point for the {@code DustRider} script.<br>
	 * It initializes a new instance of the {@code DustRider} class.
	 * @param args Command line arguments passed to the program.
	 */

}
