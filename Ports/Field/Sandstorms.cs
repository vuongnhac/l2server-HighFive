#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Sandstorm AI, as the retail npc_sandwind class: runs and wanders around its territory and casts Gust on every creature it sees.<br>
 * It never fights otherwise, so the core AI stays disabled. Typhoon's Gust 5434 blows it away (see Typhoon).
 * @author Ectis, Mobius
 */
internal class Sandstorms : WorldScript
{
	// NPCs
	private const int SANDSTORM = 32350;

	// Skills
	private static readonly SkillHolder GUST = new SkillHolder(5435, 1); // Gust

	// Misc
	private const int WANDER_DELAY = 5000;

	/**
	 * Initializes a new instance of the {@code Sandstorms} class.<br>
	 * Registers the spawn and creature-see events of the sandstorm.
	 */
	public Sandstorms()
	{
		addSpawnId(SANDSTORM);
		addCreatureSeeId(SANDSTORM);
	}

	/**
	 * Handles the wander timer of a sandstorm.<br>
	 * An idle sandstorm moves to a random point of its territory; the timer stops once the sandstorm is gone.
	 * @param event The name of the event.
	 * @param npc The sandstorm.
	 * @param player Unused.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (!@event.equals("WANDER") || (npc == null))
		{
			return;
		}

		if (!npc.isSpawned())
		{
			cancelScriptTimer("WANDER", npc);
			return;
		}

		if (!npc.isMoving() && !npc.isCastingNow())
		{
			wander(npc);
		}
	}

	/**
	 * Called when a sandstorm spawns: the core AI is disabled, the sandstorm runs and starts wandering.
	 * @param npc The sandstorm.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.disableCoreAI(true);
		npc.setRunning();
		startScriptTimer("WANDER", WANDER_DELAY, npc, true);
	}

	/**
	 * Called when a sandstorm sees a creature: it casts Gust on it when it can.
	 * @param npc The sandstorm.
	 * @param creature The creature that came into view.
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (!creature.isDead() && (creature.isPlayable() || (creature is Npc other && other.isAutoAttackable(npc))))
		{
			npc.setTarget(creature);
			npc.doCast(GUST.getSkill());
		}
	}

	/**
	 * Moves the sandstorm to a random point near it, inside its spawn territory.
	 * @param npc The sandstorm.
	 */
	private void wander(Npc npc)
	{
		SpawnPoint spawn = npc.getSpawn();
		if (spawn == null)
		{
			return;
		}

		int npcX = npc.getX();
		int npcY = npc.getY();
		int npcZ = npc.getZ();
		int x = npcX + Rnd.get(-NpcConfig.MAX_DRIFT_RANGE, NpcConfig.MAX_DRIFT_RANGE);
		int y = npcY + Rnd.get(-NpcConfig.MAX_DRIFT_RANGE, NpcConfig.MAX_DRIFT_RANGE);
		if (spawn.HasTerritory && !spawn.isInsideSpawnTerritory(x, y))
		{
			return;
		}

		npc.getAI().setIntentionMoveTo(GeoEngine.getInstance().getValidLocation(npcX, npcY, npcZ, x, y, npcZ, npc.getWorldInstance()));
	}

	/**
	 * This is the entry point for the {@code Sandstorms} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
