#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code Gordon} NPC.<br>
 * It handles the specific logic and actions performed by this entity within the game world.
 * @author TOFIZ, malyelfik
 */
internal class Gordon : WorldScript
{
	private const int GORDON = 29095;

	/**
	 * Private constructor for the {@code Gordon} class.<br>
	 * This constructor initializes the required spawn and creature see IDs.
	 */
	private Gordon()
	{
		addSpawnId(GORDON);
		addCreatureSeeId(GORDON);
	}

	/**
	 * This method is called when an {@code Npc} sees a {@code Creature}.<br>
	 * It checks if the {@code Creature} is a player with a cursed weapon.<br>
	 * If both conditions are met, it increases the {@code Npc} desire to attack that player.
	 * @param npc The {@code Npc} entity that performs the action.
	 * @param creature The {@code Creature} entity that was spotted.
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (creature.isPlayer() && creature.asPlayer().isCursedWeaponEquipped())
		{
			addAttackDesire(npc, creature);
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It prevents the NPC from returning to its spawn point.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.asAttackable().setCanReturnToSpawnPoint(false);
	}

	/**
	 * This is the entry point for the {@code Gordon} class.<br>
	 * It initializes a new instance of the {@code Gordon} object.
	 * @param args Command line arguments passed to the program.
	 */

}
