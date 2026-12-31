#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code Dragon Knight}s within the {@code Lair Of Antharas} area.<br>
 * Every knight is born with its escort of {@code Dragon Warrior} minions, two for the first knight, four for the second and eight for the elite.<br>
 * A dead knight has a chance to leave a stronger one behind, the second knight from the first and the elite from the second.
 * @author Trevor The Third, Altur
 */
internal class DragonKnight : WorldScript
{
	// NPC
	private const int DRAGON_KNIGHT = 22844;
	private const int DRAGON_KNIGHT2 = 22845;
	private const int ELITE_DRAGON_KNIGHT = 22846;
	private const int DRAGON_WARRIOR = 22847;

	// Misc
	private const int KNIGHT_SPAWN_CHANCE_PERCENT = 50;
	private const int ELITE_KNIGHT_SPAWN_CHANCE_PERCENT = 20;
	private const int WARRIORS_SPAWN_COUNT_SMALL = 2;
	private const int WARRIORS_SPAWN_COUNT_MEDIUM = 4;
	private const int WARRIORS_SPAWN_COUNT_LARGE = 8;

	/**
	 * Constructs the DragonKnight script and registers kill and spawn event listeners for the relevant NPC IDs.
	 */
	private DragonKnight()
	{
		addKillId(DRAGON_KNIGHT, DRAGON_KNIGHT2, ELITE_DRAGON_KNIGHT);
		addSpawnId(DRAGON_KNIGHT, DRAGON_KNIGHT2, ELITE_DRAGON_KNIGHT);
	}

	/**
	 * Frees the warriors of a dead knight so that its decay does not remove them, then rolls the stronger knight that may take its place.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the NPC.
	 * @param isSummon A boolean indicating if the action was a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Npc knight = npc.asMonster();
		if (knight.hasMinions())
		{
			MinionList warriors = knight.getMinionList();
			// A copy, dropping a minion changes the list.
			foreach (Npc warrior in warriors.getSpawnedMinions())
			{
				warriors.onMinionDie(warrior, 0);
			}
		}

		if (npc.getId() == DRAGON_KNIGHT)
		{
			spawnKnight(npc, killer, KNIGHT_SPAWN_CHANCE_PERCENT, DRAGON_KNIGHT2);
		}
		else if (npc.getId() == DRAGON_KNIGHT2)
		{
			spawnKnight(npc, killer, ELITE_KNIGHT_SPAWN_CHANCE_PERCENT, ELITE_DRAGON_KNIGHT);
		}
	}

	/**
	 * Gives the newly spawned knight its warriors and, for the second and elite knights, their war cry.
	 * @param npc The {@code Npc} that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		switch (npc.getId())
		{
			case DRAGON_KNIGHT:
			{
				spawnWarriors(npc, WARRIORS_SPAWN_COUNT_SMALL);
				break;
			}
			case DRAGON_KNIGHT2:
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, getRandomBoolean() ? NpcStringId.THOSE_WHO_SET_FOOT_IN_THIS_PLACE_SHALL_NOT_LEAVE_ALIVE : NpcStringId.WORTHLESS_CREATURES_I_WILL_GRANT_YOU_ETERNAL_SLEEP_IN_FIRE_AND_BRIMSTONE);
				spawnWarriors(npc, WARRIORS_SPAWN_COUNT_MEDIUM);
				break;
			}
			case ELITE_DRAGON_KNIGHT:
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.IF_YOU_WISH_TO_SEE_HELL_I_WILL_GRANT_YOU_YOUR_WISH);
				spawnWarriors(npc, WARRIORS_SPAWN_COUNT_LARGE);
				break;
			}
			default:
			{
				break;
			}
		}
	}

	/**
	 * Spawns the {@code Dragon Warrior} escort of a knight as its minions, so they follow it and share its fights.
	 * @param npc The knight {@code Npc}.
	 * @param warriorSpawnCount The number of warriors to spawn.
	 */
	private void spawnWarriors(Npc npc, int warriorSpawnCount)
	{
		Npc knight = npc.asMonster();
		for (int i = 0; i < warriorSpawnCount; i++)
		{
			MinionList.spawnMinion(knight, DRAGON_WARRIOR);
		}
	}

	/**
	 * Rolls the chance for a stronger knight to appear on the corpse of a dead one and sends it after the killer.
	 * @param npc The dead knight {@code Npc}.
	 * @param player The {@code Player} who killed it.
	 * @param chance The chance percentage.
	 * @param npcId The NPC ID of the knight to spawn.
	 */
	private void spawnKnight(Npc npc, Player player, int chance, int npcId)
	{
		if (getRandom(100) >= chance)
		{
			return;
		}

		addAttackDesire(addSpawn(npcId, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true), player);
	}

	/**
	 * Main entry point for the DragonKnight script.
	 * @param args Command line arguments (unused).
	 */

}
