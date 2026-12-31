#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Giant Noxious Scorpion} and {@code Hard Noxious Scorpion} encounter within the {@code DragonValley} area.<br>
 * It covers the power strike the scorpions answer with.
 * @author Trevor The Third, Altur
 */
internal class NoxiousScorpionSpawn : WorldScript
{
	// NPC
	private const int GIANT_NOXIOUS_SCORPION = 22825;
	private const int NOXIOUS_SCORPION = 22826;
	private const int HARD_NOXIOUS_SCORPION = 22861;
	private static readonly Set<int> SCORPIONS = SetOf.of(GIANT_NOXIOUS_SCORPION, HARD_NOXIOUS_SCORPION, NOXIOUS_SCORPION);

	/**
	 * Private constructor for the {@code NoxiousScorpionSpawn} class.<br>
	 * This constructor initializes the script by registering the scorpions.<br>
	 * It sets up attack for these entities.
	 */
	private NoxiousScorpionSpawn()
	{
		addAttackId(SCORPIONS);
	}

	/**
	 * Called when this NPC is attacked. If the attacker is valid and this NPC is still alive.<br>
	 * Finds all nearby {@code Scorpion}s within range and joins them to the fight.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		List<Npc> nearbyGroup = World.getVisibleObjectsInRange<Npc>(npc, Kind.Monster, 800);
		foreach (Npc monster in Each(nearbyGroup))
		{
			if ((SCORPIONS.contains(monster.getId())) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}

	/**
	 * This is the main entry point for the {@code NoxiousScorpionSpawn} class.<br>
	 * It initializes a new instance of the {@code NoxiousScorpionSpawn} script.
	 * @param args Command line arguments passed to the application.
	 */

}
