#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for monsters that flee from players.<br>
 * This {@code Script} determines how these entities behave when threatened.
 * @author Mobius, NosBit
 */
internal class FleeMonsters : WorldScript
{
	// NPCs
	private static readonly int[] MOBS = new int[] {
		18150, // Victim
		18151, // Victim
		18152, // Victim
		18153, // Victim
		18154, // Victim
		18155, // Victim
		18156, // Victim
		18157, // Victim
		20002, // Rabbit
		20432, // Elpy
		22228, // Grey Elpy
		25604, // Mutated Elpy
	};

	// Misc
	private const int FLEE_DISTANCE = 500;

	/**
	 * Initializes the {@code FleeMonsters} script.<br>
	 * Registers the list of monster IDs to the attack system.
	 */
	private FleeMonsters()
	{
		addAttackId(MOBS);
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked.<br>
	 * This method makes the {@code Npc} flee from the attacker.<br>
	 * It calculates a destination based on the {@code FLEE_DISTANCE}.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} who initiated the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon A boolean indicating if the attack came from a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		npc.disableCoreAI(true);
		npc.setRunning();

		Npc summon = isSummon ? attacker.getSummon() : null;
		IPositionable attackerLoc = summon == null ? attacker : summon;
		double radians = JMath.toRadians(LocationUtil.calculateAngleFrom(attackerLoc, npc));
		int npcX = npc.getX();
		int posX = (int) (npcX + (FLEE_DISTANCE * JMath.cos(radians)));
		int npcY = npc.getY();
		int posY = (int) (npcY + (FLEE_DISTANCE * JMath.sin(radians)));
		int posZ = npc.getZ();
		Location destination = GeoEngine.getInstance().getValidLocation(npcX, npcY, posZ, posX, posY, posZ, npc.getWorldInstance());
		npc.getAI().setIntentionMoveTo(destination);
	}

	/**
	 * This is the entry point for the {@code FleeMonsters} script.<br>
	 * It initializes a new instance of the class to start the logic.
	 * @param args Command line arguments passed to the application.
	 */

}
