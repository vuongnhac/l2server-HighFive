#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code OutpostCaptain} NPC.<br>
 * It handles the logic for how this specific entity interacts with players and its environment.
 * @author DS
 */
internal class OutpostCaptain : WorldScript
{
	// NPCs
	private const int CAPTAIN = 18466;
	private static readonly int[] DEFENDERS = new int[] {
		22357, // Enceinte Defender
		22358, // Enceinte Defender
	};

	/**
	 * Initializes the {@code OutpostCaptain} script.<br>
	 * Registers the required NPC IDs for spawning and killing.
	 */
	public OutpostCaptain()
	{
		addKillId(CAPTAIN);
		addSpawnId(CAPTAIN);
		addSpawnId(DEFENDERS);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It opens a specific door and updates the world level if necessary.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon Indicates whether the kill was caused by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Door door = DoorData.getInstance().getDoor(20250001);
		if (door != null)
		{
			door.openMe();
		}

		if (HellboundEngine.getInstance().getLevel() == 8)
		{
			HellboundEngine.getInstance().setLevel(9);
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It handles the initial setup for specific NPCs.<br>
	 * It checks the current level of the {@code HellboundEngine}.<br>
	 * It may delete the NPC or close a door based on the game state.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setRandomWalking(false);

		if (npc.getId() == CAPTAIN)
		{
			int hellboundLevel = HellboundEngine.getInstance().getLevel();
			if ((hellboundLevel < 7) || (hellboundLevel > 8))
			{
				npc.deleteMe();
				npc.getSpawn().stopRespawn();
			}
			else
			{
				Door door = DoorData.getInstance().getDoor(20250001);
				if (door != null)
				{
					door.closeMe();
				}
			}
		}
	}
}
