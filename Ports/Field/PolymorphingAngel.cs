#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

internal class PolymorphingAngel : WorldScript
{
	private static readonly Map<int, int> ANGELSPAWNS = new();
	static PolymorphingAngel()
	{
		ANGELSPAWNS.put(20830, 20859);
		ANGELSPAWNS.put(21067, 21068);
		ANGELSPAWNS.put(21062, 21063);
		ANGELSPAWNS.put(20831, 20860);
		ANGELSPAWNS.put(21070, 21071);
	}

	/**
	 * This is a private constructor for the {@code PolymorphingAngel} class.<br>
	 * It initializes the script by registering specific NPC IDs to be tracked.<br>
	 * It ensures that the spawning logic is set up when the object is created.
	 */
	private PolymorphingAngel()
	{
		addKillId(ANGELSPAWNS.keySet());
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for spawning a new entity based on the death of the current one.
	 * @param npc The {@code Npc} that was just killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon A boolean indicating if the kill was from a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Npc newNpc = addSpawn(ANGELSPAWNS.get(npc.getId()).Value, npc).asAttackable();
		newNpc.setRunning();
	}

	/**
	 * This is the entry point for the {@code PolymorphingAngel} class.<br>
	 * It initializes a new instance of the script to start the logic.
	 * @param args Command line arguments passed to the application.
	 */

}
