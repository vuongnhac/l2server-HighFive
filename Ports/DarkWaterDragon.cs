#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

internal class DarkWaterDragon : WorldScript
{
	private const int DRAGON = 22267;
	private const int SHADE1 = 22268;
	private const int SHADE2 = 22269;
	private const int FAFURION = 18482;
	private const int DETRACTOR1 = 22270;
	private const int DETRACTOR2 = 22271;
	private readonly Set<int> SECOND_SPAWN = new Set<int>(); // Used to track if second Shades were already spawned
	private Set<int> MY_TRACKING_SET = new Set<int>(); // Used to track instances of npcs
	private Map<int, Player> ID_MAP = new(); // Used to track instances of npcs

	/**
	 * Initializes the {@code DarkWaterDragon} script.<br>
	 * Registers all required NPC IDs for events.<br>
	 * Clears the internal tracking sets for new instances.
	 */
	private DarkWaterDragon()
	{
		int[] mobs = new int[] {
			DRAGON,
			SHADE1,
			SHADE2,
			FAFURION,
			DETRACTOR1,
			DETRACTOR2
		};
		addKillId(mobs);
		addAttackId(mobs);
		addSpawnId(mobs);
		MY_TRACKING_SET.clear();
		SECOND_SPAWN.clear();
	}

	/**
	 * Handles specific events for the Dark Water Dragon script.<br>
	 * This method manages spawn timers and special logic like poison effects.<br>
	 * It also handles the despawning of Fafurion and item drops.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (npc != null)
		{
			if (@event.equalsIgnoreCase("first_spawn")) // timer to start timer "1"
			{
				startScriptTimer("1", 40000, npc, true); // spawns detractor every 40 seconds
			}
			else if (@event.equalsIgnoreCase("second_spawn")) // timer to start timer "2"
			{
				startScriptTimer("2", 40000, npc, true); // spawns detractor every 40 seconds
			}
			else if (@event.equalsIgnoreCase("third_spawn")) // timer to start timer "3"
			{
				startScriptTimer("3", 40000, npc, true); // spawns detractor every 40 seconds
			}
			else if (@event.equalsIgnoreCase("fourth_spawn")) // timer to start timer "4"
			{
				startScriptTimer("4", 40000, npc, true); // spawns detractor every 40 seconds
			}
			else if (@event.equalsIgnoreCase("1")) // spawns a detractor
			{
				addSpawn(DETRACTOR1, npc.getX() + 100, npc.getY() + 100, npc.getZ(), 0, false, 40000);
			}
			else if (@event.equalsIgnoreCase("2")) // spawns a detractor
			{
				addSpawn(DETRACTOR2, npc.getX() + 100, npc.getY() - 100, npc.getZ(), 0, false, 40000);
			}
			else if (@event.equalsIgnoreCase("3")) // spawns a detractor
			{
				addSpawn(DETRACTOR1, npc.getX() - 100, npc.getY() + 100, npc.getZ(), 0, false, 40000);
			}
			else if (@event.equalsIgnoreCase("4")) // spawns a detractor
			{
				addSpawn(DETRACTOR2, npc.getX() - 100, npc.getY() - 100, npc.getZ(), 0, false, 40000);
			}
			else if (@event.equalsIgnoreCase("fafurion_despawn")) // Fafurion Kindred disappears and drops reward
			{
				cancelScriptTimer("fafurion_poison", npc);
				cancelScriptTimer("1", npc);
				cancelScriptTimer("2", npc);
				cancelScriptTimer("3", npc);
				cancelScriptTimer("4", npc);

				int objectId = npc.getObjectId();
				MY_TRACKING_SET.remove(objectId);
				Player removed = ID_MAP.remove(objectId);
				if (removed != null)
				{
					npc.asAttackable().doItemDrop(NpcData.getInstance().getTemplate(18485), removed);
				}

				npc.deleteMe();
			}
			else if (@event.equalsIgnoreCase("fafurion_poison")) // Reduces Fafurions hp like it is poisoned
			{
				if (npc.getCurrentHp() <= 500)
				{
					cancelScriptTimer("fafurion_despawn", npc);
					cancelScriptTimer("first_spawn", npc);
					cancelScriptTimer("second_spawn", npc);
					cancelScriptTimer("third_spawn", npc);
					cancelScriptTimer("fourth_spawn", npc);
					cancelScriptTimer("1", npc);
					cancelScriptTimer("2", npc);
					cancelScriptTimer("3", npc);
					cancelScriptTimer("4", npc);

					int objectId = npc.getObjectId();
					MY_TRACKING_SET.remove(objectId);
					ID_MAP.remove(objectId);
				}

				npc.reduceCurrentHp(500, npc, null); // poison kills Fafurion if he is not healed
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked.<br>
	 * This method triggers the spawning of shades based on health thresholds.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} who initiated the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon True if the attack was performed by a summon, false otherwise.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		int npcId = npc.getId();
		int npcObjId = npc.getObjectId();
		if (npcId == DRAGON)
		{
			if (!MY_TRACKING_SET.contains(npcObjId)) // this allows to handle multiple instances of npc
			{
				MY_TRACKING_SET.add(npcObjId);

				// Spawn first 5 shades on first attack on Dark Water Dragon
				Creature originalAttacker = isSummon ? attacker.getSummon() : attacker;
				int x = npc.getX();
				int y = npc.getY();
				int z = npc.getZ();
				spawnShade(originalAttacker, SHADE1, x + 100, y + 100, z);
				spawnShade(originalAttacker, SHADE2, x + 100, y - 100, z);
				spawnShade(originalAttacker, SHADE1, x - 100, y + 100, z);
				spawnShade(originalAttacker, SHADE2, x - 100, y - 100, z);
				spawnShade(originalAttacker, SHADE1, x - 150, y + 150, z);
			}
			else if ((npc.getCurrentHp() < (npc.getMaxHp() / 2.0)) && !(SECOND_SPAWN.contains(npcObjId)))
			{
				SECOND_SPAWN.add(npcObjId);

				// Spawn second 5 shades on half hp of on Dark Water Dragon
				Creature originalAttacker = isSummon ? attacker.getSummon() : attacker;
				int x = npc.getX();
				int y = npc.getY();
				int z = npc.getZ();
				spawnShade(originalAttacker, SHADE2, x + 100, y + 100, z);
				spawnShade(originalAttacker, SHADE1, x + 100, y - 100, z);
				spawnShade(originalAttacker, SHADE2, x - 100, y + 100, z);
				spawnShade(originalAttacker, SHADE1, x - 100, y - 100, z);
				spawnShade(originalAttacker, SHADE2, x - 150, y + 150, z);
			}
		}
	}

	/**
	 * Handles logic that occurs when an {@code Npc} is killed.<br>
	 * This method manages specific spawns and quest timers based on the NPC type.
	 * @param npc The {@code Npc} instance that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		int npcObjId = npc.getObjectId();
		if (npcId == DRAGON)
		{
			MY_TRACKING_SET.remove(npcObjId);
			SECOND_SPAWN.remove(npcObjId);
			Npc faf = addSpawn(FAFURION, npc.getX(), npc.getY(), npc.getZ(), 0, false, 0).asAttackable(); // spawns Fafurion Kindred when Dard Water Dragon is dead
			ID_MAP.put(faf.getObjectId(), killer);
		}
		else if (npcId == FAFURION)
		{
			cancelScriptTimer("fafurion_poison", npc);
			cancelScriptTimer("fafurion_despawn", npc);
			cancelScriptTimer("first_spawn", npc);
			cancelScriptTimer("second_spawn", npc);
			cancelScriptTimer("third_spawn", npc);
			cancelScriptTimer("fourth_spawn", npc);
			cancelScriptTimer("1", npc);
			cancelScriptTimer("2", npc);
			cancelScriptTimer("3", npc);
			cancelScriptTimer("4", npc);
			MY_TRACKING_SET.remove(npcObjId);
			ID_MAP.remove(npcObjId);
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It handles special logic for the {@code FAFURION} npc.<br>
	 * It triggers the spawning of multiple Detractors and manages quest timers.
	 * @param npc The {@code Npc} instance that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		int npcId = npc.getId();
		int npcObjId = npc.getObjectId();
		if ((npcId == FAFURION) && !MY_TRACKING_SET.contains(npcObjId))
		{
			MY_TRACKING_SET.add(npcObjId);

			// Spawn 4 Detractors on spawn of Fafurion
			int x = npc.getX();
			int y = npc.getY();
			int z = npc.getZ();
			addSpawn(DETRACTOR2, x + 100, y + 100, z, 0, false, 40000);
			addSpawn(DETRACTOR1, x + 100, y - 100, z, 0, false, 40000);
			addSpawn(DETRACTOR2, x - 100, y + 100, z, 0, false, 40000);
			addSpawn(DETRACTOR1, x - 100, y - 100, z, 0, false, 40000);
			startScriptTimer("first_spawn", 2000, npc);
			startScriptTimer("second_spawn", 4000, npc);
			startScriptTimer("third_spawn", 8000, npc);
			startScriptTimer("fourth_spawn", 10000, npc);
			startScriptTimer("fafurion_poison", 3000, npc, true);
			startScriptTimer("fafurion_despawn", 120000, npc);
		}
	}

	/**
	 * Spawns a Shade NPC at the specified coordinates.<br>
	 * The new NPC will target the provided {@code attacker}.<br>
	 * It is initialized with immediate aggression toward the source.
	 * @param attacker The {@code Creature} that triggered the spawn.
	 * @param npcId The unique ID of the Shade to spawn.
	 * @param x The X coordinate for spawning.
	 * @param y The Y coordinate for spawning.
	 * @param z The Z coordinate for spawning.
	 */
	public void spawnShade(Creature attacker, int npcId, int x, int y, int z)
	{
		Npc shade = addSpawn(npcId, x, y, z, 0, false, 0);
		shade.setRunning();
		shade.asAttackable().addDamageHate(attacker, 0, 999);
		shade.getAI().setIntentionAttack(attacker);
	}

	/**
	 * This is the entry point for the {@code DarkWaterDragon} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
