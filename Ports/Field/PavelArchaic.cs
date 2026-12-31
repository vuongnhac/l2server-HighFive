#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code PavelArchaic} NPC.<br>
 * It handles specific actions and logic for this entity within its designated area.
 * @author Gnacik, St3eT
 */
internal class PavelArchaic : WorldScript
{
	private const int SAFETY_DEVICE = 18917; // Pavel Safety Device
	private const int PINCER_GOLEM = 22801; // Cruel Pincer Golem
	private const int PINCER_GOLEM2 = 22802; // Cruel Pincer Golem
	private const int PINCER_GOLEM3 = 22803; // Cruel Pincer Golem
	private const int JACKHAMMER_GOLEM = 22804; // Horrifying Jackhammer Golem

	/**
	 * Private constructor for the {@code PavelArchaic} class.<br>
	 * This constructor initializes the script and registers specific NPC IDs.<br>
	 * It ensures that the required safety devices and golems are correctly mapped.
	 */
	private PavelArchaic()
	{
		addKillId(SAFETY_DEVICE, PINCER_GOLEM, JACKHAMMER_GOLEM);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for spawning new entities based on the kill event.
	 * @param npc The {@code Npc} that was just defeated.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates whether the {@code Npc} was a summoned entity.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (getRandom(100) < 70)
		{
			int npcX = npc.getX();
			int npcY = npc.getY();
			int npcZ = npc.getZ();
			int npcHeading = npc.getHeading();

			Npc golem1 = addSpawn(PINCER_GOLEM2, npcX, npcY, npcZ + 20, npcHeading, false, 0, false);
			addAttackDesire(golem1, killer);

			Npc golem2 = addSpawn(PINCER_GOLEM3, npcX, npcY, npcZ + 20, npcHeading, false, 0, false);
			addAttackDesire(golem2, killer);
		}
	}

	/**
	 * This is the entry point for the {@code PavelArchaic} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
