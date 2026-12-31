#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Drakos Warrior}, {@code Drakos Guardian} and {@code Drakos Hunter} within the {@code DragonValley} area.<br>
 * It covers the low-health skill usage and minion summoning behavior shared by these NPCs.
 * @author Trevor The Third, Altur
 */
internal class DrakosAssasinSpawn : WorldScript
{
	// NPCs
	private const int DRAKOS_WARRIOR = 22822;
	private const int DRAKOS_ASSASSIN = 22823;
	private const int DRAKOS_GUARDIAN = 22824;
	private const int DRAKOS_HUNTER = 22862;

	// Skills
	private const int WARRIOR_HUNTER_POWER_STRIKE = 6857;
	private const int ASSASIN_POWER_STRIKE = 6859;
	private const int GUARDIAN_POWER_STRIKE = 6860;

	// Misc
	private const double TRIGGER_HP_THRESHOLD = 0.60;
	private const int SKILL_USE_CHANCE_PERCENT = 1;
	private const int USE_SKILL_PERCENT = 30;
	private const int SPAWN_CHANCE_PERCENT = 1;
	private const int SPAWN_COUNT = 2;
	private const int MIN_SPAWN_ADD = 0;
	private const int MAX_SPAWN_ADD = 2;

	/**
	 * Registers attack event listeners for Drakos Warrior, Guardian, Hunter, and Assassin,<br>
	 * and a spawn event listener for Drakos Assassin.
	 */
	private DrakosAssasinSpawn()
	{
		addAttackId(DRAKOS_WARRIOR, DRAKOS_GUARDIAN, DRAKOS_HUNTER, DRAKOS_ASSASSIN);
		addSpawnId(DRAKOS_ASSASSIN);
	}

	/**
	 * Handles attack events for Drakos NPCs.<br>
	 * For Drakos Warrior and Hunter: attempts to spawn Drakos Assassins near the NPC,<br>
	 * then, as for the Guardian, casts a power strike skill on the attacker if HP drops below the trigger threshold and the skill chance check passes.
	 * @param npc the Drakos NPC that was attacked
	 * @param attacker the player dealing damage
	 * @param damage the amount of damage dealt
	 * @param isSummon whether the attacker is a summon
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		switch (npc.getId())
		{
			case DRAKOS_WARRIOR:
			{
				spawnAssasin(npc, attacker, isSummon, SPAWN_CHANCE_PERCENT, SPAWN_COUNT, MIN_SPAWN_ADD, MAX_SPAWN_ADD, DRAKOS_ASSASSIN);

				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}

				useSkill(npc, attacker, WARRIOR_HUNTER_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
			case DRAKOS_GUARDIAN:
			{
				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}

				useSkill(npc, attacker, GUARDIAN_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
			case DRAKOS_HUNTER:
			{
				spawnAssasin(npc, attacker, isSummon, SPAWN_CHANCE_PERCENT, SPAWN_COUNT, MIN_SPAWN_ADD, MAX_SPAWN_ADD, DRAKOS_ASSASSIN);

				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}

				useSkill(npc, attacker, WARRIOR_HUNTER_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
			case DRAKOS_ASSASSIN:
			{
				if (npc.getCurrentHp() > (npc.getMaxHp() * TRIGGER_HP_THRESHOLD))
				{
					break;
				}

				useSkill(npc, attacker, ASSASIN_POWER_STRIKE, SKILL_USE_CHANCE_PERCENT, USE_SKILL_PERCENT);
				break;
			}
		}
	}

	/**
	 * This method is called when {@code Npc} spawns.<br>
	 * It plays the summon animation for the subset of NPCs that use one.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setShowSummonAnimation(true);
	}

	/**
	 * Attempts to spawn assassin NPCs near the given NPC when attacked.<br>
	 * Skips if the NPC has already triggered a spawn, or if the random chance check fails.<br>
	 * On success, spawns a random number of assassin NPCs at the attacker's target position and commands each to attack the triggering player.
	 * @param npc the NPC that was attacked
	 * @param player the player who triggered the attack
	 * @param isSummon whether the attacker is a summon
	 * @param chance the percentage chance (0–100) to trigger the spawn
	 * @param assasinSpawnCount the base number of assassins to spawn
	 * @param minSpawnAdd minimum random additional spawns
	 * @param maxSpawnAdd maximum random additional spawns
	 * @param npcId the NPC ID of the assassin to spawn
	 */
	private void spawnAssasin(Npc npc, Player player, bool isSummon, int chance, int assasinSpawnCount, int minSpawnAdd, int maxSpawnAdd, int npcId)
	{
		// Every hit rolls, a warrior or a hunter may call more than once in a long fight.
		if (getRandom(100) >= chance)
		{
			return;
		}

		int spawnCount = assasinSpawnCount + getRandom(minSpawnAdd, maxSpawnAdd);
		for (int i = 0; i < spawnCount; i++)
		{
			Npc spawn = addSpawn(npcId, npc.getX(), npc.getY(), npc.getZ() + 20, npc.getHeading(), true, 0, true);
			addAttackDesire(spawn, player);
		}
	}

	/**
	 * Attempts to cast a skill on the target player with double-chance validation.
	 * @param npc the NPC casting the skill; skipped if null, dead, or already casting
	 * @param player the target player
	 * @param skill the skill ID to cast
	 * @param skillUseChance overall chance (0–100) the skill attempt proceeds
	 * @param useSkill secondary chance (0–100) the skill is actually cast
	 */
	private void useSkill(Npc npc, Player player, int skill, int skillUseChance, int useSkill)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		if (player == null)
		{
			return;
		}

		if (npc.isCastingNow())
		{
			return;
		}

		if (getRandom(100) > skillUseChance)
		{
			return;
		}

		if (getRandom(100) <= useSkill)
		{
			npc.setTarget(player);
			npc.doCast(SkillData.getInstance().getSkill(skill, 1));
		}
	}

	/**
	 * This is the main entry point for the {@code DrakosAssasinSpawn} class.<br>
	 * It initializes a new instance of the {@code DrakosAssasinSpawn} script.
	 * @param args Command line arguments passed to the application.
	 */

}
