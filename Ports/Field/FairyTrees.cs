#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for {@code FairyTrees}.<br>
 * It defines the behaviors and logic for these specific entities within the game world.
 * @author Charus
 */
internal class FairyTrees : WorldScript
{
	// NPC
	private const int SOUL_GUARDIAN = 27189; // Soul of Tree Guardian

	private static readonly int[] MOBS = new int[] {
		27185, // Fairy Tree of Wind
		27186, // Fairy Tree of Star
		27187, // Fairy Tree of Twilight
		27188, // Fairy Tree of Abyss
	};

	// Skill
	private static readonly SkillHolder VENOMOUS_POISON = new SkillHolder(4243, 1); // Venomous Poison

	// Misc
	private const int MIN_DISTANCE = 1500;

	/**
	 * Private constructor for the {@code FairyTrees} class.<br>
	 * This constructor initializes the script by registering required IDs.<br>
	 * It adds the {@code MOBS} array to both kill and spawn events.
	 */
	private FairyTrees()
	{
		addKillId(MOBS);
		addSpawnId(MOBS);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for spawning new entities based on the kill.<br>
	 * It checks if the {@code killer} is within a specific distance.<br>
	 * It determines which entity to target based on whether it was a summon.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon A boolean indicating if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.calculateDistance3D(killer) <= MIN_DISTANCE)
		{
			for (int i = 0; i < 20; i++)
			{
				Npc guardian = addSpawn(SOUL_GUARDIAN, npc, false, 30000);
				Creature attacker = isSummon ? killer.getSummon() : killer;
				addAttackDesire(guardian, attacker);
				if (getRandomBoolean())
				{
					guardian.setTarget(attacker);
					guardian.doCast(VENOMOUS_POISON.getSkill());
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It disables random walking for the entity.<br>
	 * It sets the entity to be immobilized.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setRandomWalking(false);
		npc.setImmobilized(true);
	}

	/**
	 * This is the entry point for the {@code FairyTrees} application.<br>
	 * It initializes a new instance of the {@code FairyTrees} class.
	 * @param args Command line arguments passed to the program.
	 */

}
