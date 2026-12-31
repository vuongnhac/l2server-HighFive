#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for NPCs within the {@code FrozenLabyrinth} area.<br>
 * It defines specific behaviors and logic for entities in this zone.
 * @author malyelfik
 */
internal class FrozenLabyrinth : WorldScript
{
	// Monsters
	private const int PRONGHORN_SPIRIT = 22087;
	private const int PRONGHORN = 22088;
	private const int LOST_BUFFALO = 22093;
	private const int FROST_BUFFALO = 22094;

	/**
	 * Private constructor for the {@code FrozenLabyrinth} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private FrozenLabyrinth()
	{
		addAttackId(PRONGHORN, FROST_BUFFALO);
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method triggers special spawning behavior based on specific conditions.<br>
	 * It checks if the {@code npc} has a script value and the {@code skill} is not magic.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code npc}.
	 * @param isSummon Indicates if the attack comes from a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if (npc.isScriptValue(0) && (skill != null) && !skill.isMagic())
		{
			int spawnId = (npc.getId() == PRONGHORN) ? PRONGHORN_SPIRIT : LOST_BUFFALO;
			int diff = 0;
			for (int i = 0; i < 6; i++)
			{
				int x = diff < 60 ? npc.getX() + diff : npc.getX();
				int y = diff >= 60 ? npc.getY() + (diff - 40) : npc.getY();
				Npc monster = addSpawn(spawnId, x, y, npc.getZ(), npc.getHeading(), false, 0);
				addAttackDesire(monster, attacker);
				diff += 20;
			}

			npc.setScriptValue(1);
			npc.deleteMe();
		}
	}

	/**
	 * This is the entry point for the {@code FrozenLabyrinth} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
