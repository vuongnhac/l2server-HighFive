#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Bleeding Fly} encounter within the {@code DragonValley} area.<br>
 * It covers the Bleeding Fly itself along with the {@code Parasitic Leech} it summons.
 * @author Trevor The Third
 */
internal class ValleyBleedingFly : WorldScript
{
	// NPC
	private const int BLEEDING_FLY = 25720;
	private const int PARASITIC_LEECH = 25734;

	// Skills
	private const int ACUMEN = 6915;

	// Misc
	private const int SPAWN_COUNT = 3;
	private const int MIN_ADD_SPAWN = 1;
	private const int MAX_ADD_SPAWN = 3;

	/**
	 * Private constructor for the {@code ValleyBleedingFly} class.<br>
	 * This constructor initializes the script by registering the {@code Bleeding Fly} NPCs trigger.<br>
	 */
	private ValleyBleedingFly()
	{
		addAttackId(BLEEDING_FLY);
	}

	/**
	 * Handles the logic when a Bleeding Fly summoning trigger {@code Npc} is attacked by a {@code Player}.<br>
	 * Once below half health, it has a small chance to summon a group of {@code Parasitic Leech} minions to attack the attacker. Once below fourth health, it has a small chance to summon a group of {@code Parasitic Leech} minions with Acumen skill to attack the attacker.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		int valBleedingFly = npc.getScriptValue();
		if (valBleedingFly >= 2)
		{
			return;
		}

		if (npc.getCurrentHp() >= (npc.getMaxHp() / 2))
		{
			return;
		}

		if ((valBleedingFly == 1) && (npc.getCurrentHp() >= (npc.getMaxHp() / 4)))
		{
			return;
		}
		npc.setScriptValue(valBleedingFly + 1);

		npc.setTarget(npc);
		npc.doCast(SkillData.getInstance().getSkill(ACUMEN, 3));
		int spawnCount = SPAWN_COUNT + getRandom(MIN_ADD_SPAWN, MAX_ADD_SPAWN);
		for (int i = 0; i < spawnCount; i++)
		{
			Npc spawn = addSpawn(PARASITIC_LEECH, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
			addAttackDesire(spawn, attacker);
		}
	}

	/**
	 * This is the main entry point for the {@code ValleyBleedingFly} class.<br>
	 * It initializes a new instance of the {@code ValleyBleedingFly} script.
	 * @param args Command line arguments passed to the application.
	 */

}
