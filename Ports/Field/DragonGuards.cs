#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code Dragon Guard} and {@code Dragon Mage} within the {@code Lair Of Antharas} area.<br>
 * This class manages specific behaviors and logic for NPCs within this zone.
 * @author Trevor The Third
 */
internal class DragonGuards : WorldScript
{
	// NPC
	private const int DRAGON_GUARD = 22852;
	private const int DRAGON_MAGE = 22853;
	private static readonly Set<int> DRAGON_GUARDS = SetOf.of(DRAGON_GUARD, DRAGON_MAGE);

	/**
	 * Private constructor for the {@code DragonGuards} class.<br>
	 * This constructor initializes the script by registering various NPC IDs.<br>
	 * It sets up attack behavior for Dragon Guards.
	 */
	private DragonGuards()
	{
		addAttackId(DRAGON_GUARDS);
	}

	/**
	 * On attack, calls in nearby Dragon Guards (within 600 range) to join the fight against the attacker.<br>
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

		List<Npc> nearbyGroup = World.getVisibleObjectsInRange<Npc>(npc, Kind.Monster, 600);
		foreach (Npc monster in Each(nearbyGroup))
		{
			if ((DRAGON_GUARDS.contains(monster.getId())) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}

	/**
	 * This is the entry point for the {@code DragonGuards} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
