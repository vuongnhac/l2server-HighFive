#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code Drakos} within the {@code Dragon Valley} area.<br>
 * This class manages specific behaviors and logic for NPC within this zone.
 * @author Trevor The Third
 */
internal class Drakos : WorldScript
{
	// NPC
	private const int DRAKOS = 22815;
	private const int DRAKOS_WARRIOR = 22822;
	private const int DRAKOS_ASSASSIN = 22823;
	private const int DRAKOS_GUARDIAN = 22824;
	private const int DRAKOS_HUNTER = 22862;
	private static readonly Set<int> DRAKOS_CLAN = SetOf.of(DRAKOS, DRAKOS_WARRIOR, DRAKOS_ASSASSIN, DRAKOS_GUARDIAN, DRAKOS_HUNTER);

	/**
	 * Private constructor for the {@code Drakos} class.<br>
	 * This constructor initializes the script by registering various NPC IDs.<br>
	 * It sets up aggro and kill behaviors for specific mobs.
	 */
	private Drakos()
	{
		addCreatureSeeId(DRAKOS_CLAN);
		addAttackId(DRAKOS);
		addAttackId(DRAKOS_CLAN);
	}

	/**
	 * On attack, calls in nearby Drakos (within 600 range) to join the fight against the attacker.<br>
	 * then casts a power strike skill on the attacker if HP drops below the trigger threshold and the skill chance check passes.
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
			if ((DRAKOS_CLAN.contains(monster.getId())) && !monster.isDead() && !monster.isInCombat())
			{
				addAttackDesire(monster, attacker);
			}
		}
	}

	/**
	 * Triggered when an NPC observes a creature nearby.<br>
	 * If the observed creature is a playable character (player or summon) <br>
	 * within 300 units distance, the NPC adds an attack desire targeting that player.
	 * @param npc the NPC seeing the creature
	 * @param creature the creature being observed
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (!creature.isPlayable())
		{
			return;
		}

		if (npc.calculateDistance3D(creature) < 300)
		{
			addAttackDesire(npc, creature.asPlayable());
		}
	}

	/**
	 * This is the entry point for the {@code Drakos} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
