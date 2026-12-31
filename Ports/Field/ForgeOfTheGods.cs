#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code ForgeOfTheGods} area.<br>
 * It defines the behaviors and logic for NPCs within this specific zone.
 * @author nonom, malyelfik
 */
internal class ForgeOfTheGods : WorldScript
{
	// NPCs
	private static readonly int[] FOG_MOBS = new int[] {
		22634, // Scarlet Stakato Worker
		22635, // Scarlet Stakato Soldier
		22636, // Scarlet Stakato Noble
		22637, // Tepra Scorpion
		22638, // Tepra Scarab
		22639, // Assassin Beetle
		22640, // Mercenary of Destruction
		22641, // Knight of Destruction
		22642, // Lavastone Golem
		22643, // Magma Golem
		22644, // Arimanes of Destruction
		22645, // Balor of Destruction
		22646, // Ashuras of Destruction
		22647, // Lavasillisk
		22648, // Blazing Ifrit
		22649, // Magma Drake
	};

	private static readonly int[] LAVASAURUSES = new int[] {
		18799, // Newborn Lavasaurus
		18800, // Fledgling Lavasaurus
		18801, // Adult Lavasaurus
		18802, // Elderly Lavasaurus
		18803, // Ancient Lavasaurus
	};

	private const int REFRESH = 15;

	private const int MOBCOUNT_BONUS_MIN = 3;

	private const int BONUS_UPPER_LV01 = 5;
	private const int BONUS_UPPER_LV02 = 10;
	private const int BONUS_UPPER_LV03 = 15;
	private const int BONUS_UPPER_LV04 = 20;
	private const int BONUS_UPPER_LV05 = 35;

	private const int BONUS_LOWER_LV01 = 5;
	private const int BONUS_LOWER_LV02 = 10;
	private const int BONUS_LOWER_LV03 = 15;

	private const int FORGE_BONUS01 = 20;
	private const int FORGE_BONUS02 = 40;

	private int _npcCount = 0;

	// private static int _npcsAlive = 0; TODO: Require zone spawn support

	/**
	 * Initializes the {@code ForgeOfTheGods} script.<br>
	 * Registers required mob IDs for kills and spawns.<br>
	 * Starts the refresh quest timer.
	 */
	private ForgeOfTheGods()
	{
		addKillId(FOG_MOBS);
		addSpawnId(LAVASAURUSES);
		startScriptTimer("refresh", REFRESH * 1000, true);
	}

	/**
	 * Handles specific events for the Forge of the Gods script.<br>
	 * It processes actions like suicide and refresh logic.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "suicide":
			{
				if (npc != null)
				{
					npc.doDie(null);
				}
				break;
			}
			case "refresh":
			{
				_npcCount = 0;
				break;
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for spawning new mobs based on the kill count.<br>
	 * It also manages specific spawn conditions for different areas.
	 * @param npc The {@code Npc} that was just killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon A boolean indicating if the kill was from a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int rand = getRandom(100);
		Npc mob = null;
		_npcCount++;

		// For monsters at Forge of the Gods - Lower level
		if (npc.getSpawn().getZ() < -5000) // && (_npcsAlive < 48))
		{
			if ((_npcCount > BONUS_LOWER_LV03) && (rand <= FORGE_BONUS02))
			{
				mob = addSpawn(LAVASAURUSES[4], npc, true);
			}
			else if (_npcCount > BONUS_LOWER_LV02)
			{
				mob = spawnLavasaurus(npc, rand, LAVASAURUSES[4], LAVASAURUSES[3]);
			}
			else if (_npcCount > BONUS_LOWER_LV01)
			{
				mob = spawnLavasaurus(npc, rand, LAVASAURUSES[3], LAVASAURUSES[2]);
			}
			else if (_npcCount >= MOBCOUNT_BONUS_MIN)
			{
				mob = spawnLavasaurus(npc, rand, LAVASAURUSES[2], LAVASAURUSES[1]);
			}
		}
		else if ((_npcCount > BONUS_UPPER_LV05) && (rand <= FORGE_BONUS02))
		{
			mob = addSpawn(LAVASAURUSES[4], npc, true);
		}
		else if (_npcCount > BONUS_UPPER_LV04)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[4], LAVASAURUSES[3]);
		}
		else if (_npcCount > BONUS_UPPER_LV03)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[3], LAVASAURUSES[2]);
		}
		else if (_npcCount > BONUS_UPPER_LV02)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[2], LAVASAURUSES[1]);
		}
		else if (_npcCount > BONUS_UPPER_LV01)
		{
			mob = spawnLavasaurus(npc, rand, LAVASAURUSES[1], LAVASAURUSES[0]);
		}
		else if ((_npcCount >= MOBCOUNT_BONUS_MIN) && (rand <= FORGE_BONUS01))
		{
			mob = addSpawn(LAVASAURUSES[0], npc, true);
		}

		if (mob != null)
		{
			mob.asAttackable().addDamageHate(killer, 0, 9999);
			mob.getAI().setIntentionAttack(killer);
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It starts a suicide timer for the spawned entity.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("suicide", 60000, npc);
	}

	/**
	 * Spawns a Lavasaurus based on a random value and a list of mobs.<br>
	 * This method checks if the {@code mobs} array has at least 2 elements.<br>
	 * It selects a mob from the provided array using the {@code rand} value.
	 * @param npc The {@code Npc} used as a reference for spawning.
	 * @param rand A random integer used to determine which mob to spawn.
	 * @param mobs A variable number of mob IDs to choose from.
	 * @return The spawned {@code Npc} object or {@code null} if conditions are not met.
	 */
	private Npc spawnLavasaurus(Npc npc, int rand, params int[] mobs)
	{
		if (mobs.Length < 2)
		{
			return null;
		}

		Npc mob = null;
		if (rand <= FORGE_BONUS01)
		{
			mob = addSpawn(mobs[0], npc, true);
		}
		else if (rand <= FORGE_BONUS02)
		{
			mob = addSpawn(mobs[1], npc, true);
		}

		return mob;
	}

	/**
	 * This is the main entry point for the {@code ForgeOfTheGods} script.<br>
	 * It initializes a new instance of the class to start the logic.
	 * @param args The command line arguments passed to the application.
	 */

}
