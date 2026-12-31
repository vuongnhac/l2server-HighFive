#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code DemonPrince} NPC.<br>
 * It handles how the entity interacts with players and other entities within its area.
 * @author GKR
 */
internal class DemonPrince : WorldScript
{
	// NPCs
	private const int DEMON_PRINCE = 25540;
	private const int FIEND = 25541;

	// Skills
	private static readonly SkillHolder UD = new SkillHolder(5044, 2);
	private static readonly SkillHolder[] AOE = new SkillHolder[] {
		new SkillHolder(5376, 4),
		new SkillHolder(5376, 5),
		new SkillHolder(5376, 6),
	};

	private readonly Map<int, bool> ATTACK_STATE = new();

	/**
	 * Initializes the {@code DemonPrince} AI script.<br>
	 * Registers the required attack, kill, and spawn IDs.<br>
	 * This sets up the necessary behaviors for the NPC.
	 */
	public DemonPrince()
	{
		addAttackId(DEMON_PRINCE);
		addKillId(DEMON_PRINCE);
		addSpawnId(FIEND);
	}

	/**
	 * Handles specific events for the Demon Prince AI.<br>
	 * This method checks if a {@code FIEND} is casting a skill.<br>
	 * If so, it triggers a random area of effect skill.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("cast") && (npc != null) && (npc.getId() == FIEND) && !npc.isDead())
		{
			npc.doCast(getRandomEntry(AOE).getSkill());
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method checks the health of the {@code Npc} to trigger special abilities.<br>
	 * It may cast skills or spawn minions based on specific conditions.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt.
	 * @param isSummon Whether the attack was performed by a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		if (!npc.isDead())
		{
			int objectId = npc.getObjectId();
			if (!ATTACK_STATE.containsKey(objectId) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.5)))
			{
				npc.doCast(UD.getSkill());
				spawnMinions(npc);
				ATTACK_STATE.put(objectId, false);
			}
			else if ((npc.getCurrentHp() < (npc.getMaxHp() * 0.1)) && ATTACK_STATE.containsKey(objectId) && ATTACK_STATE.get(objectId) == false)
			{
				npc.doCast(UD.getSkill());
				spawnMinions(npc);
				ATTACK_STATE.put(objectId, true);
			}

			if (getRandom(1000) < 10)
			{
				spawnMinions(npc);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It removes the attack state for the specific {@code Npc}.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		ATTACK_STATE.remove(npc.getObjectId());
	}

	/**
	 * This method is called when an {@code Npc} enters the world.<br>
	 * It checks if the spawned entity is a {@code FIEND}.<br>
	 * If it is, it starts a quest timer for the casting action.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		if (npc.getId() == FIEND)
		{
			startScriptTimer("cast", 15000, npc);
		}
	}

	/**
	 * Creates new minions around a specific master.<br>
	 * This method checks if the {@code master} is alive before spawning.<br>
	 * It places six {@code FIEND} entities at set offsets from the master's position.
	 * @param master The {@code Npc} that will act as the owner of the new minions.
	 */
	private void spawnMinions(Npc master)
	{
		if ((master != null) && !master.isDead())
		{
			int instanceId = master.getInstanceId();
			int x = master.getX();
			int y = master.getY();
			int z = master.getZ();
			addSpawn(FIEND, x + 200, y, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x - 200, y, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x - 100, y - 140, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x - 100, y + 140, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x + 100, y - 140, z, 0, false, 0, false, instanceId);
			addSpawn(FIEND, x + 100, y + 140, z, 0, false, 0, false, instanceId);
		}
	}
}
