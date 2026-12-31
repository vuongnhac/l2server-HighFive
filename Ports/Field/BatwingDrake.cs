#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code Batwing Drake} within the {@code Dragon Valley} area.<br>
 * The sixth {@code Vampiric Claw} it lands and every fifth one after it bring a {@code Parasitic Leech} to its side, ten in its whole life.<br>
 * Every fifth leech call makes the leeches around blast themselves and the drake detonate on its target.
 * @author Trevor The Third, Altur
 */
internal class BatwingDrake : WorldScript
{
	// NPCs
	private const int BATWING_DRAKE = 22827;
	private const int PARASITIC_LEECH = 22828;

	// Skills
	private const int VAMPIRIC_CLAW = 6866;
	private static readonly SkillHolder DETONATE = new SkillHolder(6869, 1);
	private static readonly SkillHolder SELF_DESTRUCTION = new SkillHolder(6872, 1);

	// Misc
	private const int CLAWS_BETWEEN_LEECHES = 5;
	private const int MAX_LEECHES = 10;
	private const int LEECH_CALLS_PER_BLAST = 5;
	private const int BLAST_RANGE = 1000;
	private const int LEECH_DEATH_DELAY = 1000; // After the self destruction cast.

	/**
	 * Private constructor for the {@code BatwingDrake} class.<br>
	 * This constructor initializes the script by registering the {@code Batwing Drake} NPC trigger.<br>
	 */
	private BatwingDrake()
	{
		addSpellFinishedId(BATWING_DRAKE);
		addSpawnId(PARASITIC_LEECH);
	}

	/**
	 * A leech that blasted itself falls once the cast is over.
	 * @param event the timer name
	 * @param npc the leech
	 * @param player the player interacting with the NPC
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("LEECH_DEATH") && (npc != null) && !npc.isDead())
		{
			npc.doDie(npc);
		}
	}

	/**
	 * Counts the vampiric claws of the drake: every fifth one calls a leech and every fifth call ends in a blast.
	 * @param npc the drake that finished the cast
	 * @param player the player it cast on
	 * @param skill the skill cast
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill.getId() != VAMPIRIC_CLAW)
		{
			return;
		}

		NpcVariables variables = npc.getVariables();
		int claws = variables.getInt("CLAWS") + 1;
		if (claws <= CLAWS_BETWEEN_LEECHES)
		{
			variables.set("CLAWS", claws);
			return;
		}

		// The claw that calls the leech counts for the next one.
		variables.set("CLAWS", 1);
		Npc drake = npc.asMonster();
		int leeches = variables.getInt("LEECHES");
		if (leeches < MAX_LEECHES)
		{
			MinionList.spawnMinion(drake, PARASITIC_LEECH);
			variables.set("LEECHES", leeches + 1);
		}

		int calls = variables.getInt("LEECH_CALLS") + 1;
		if (calls < LEECH_CALLS_PER_BLAST)
		{
			variables.set("LEECH_CALLS", calls);
			return;
		}

		variables.set("LEECH_CALLS", 0);
		if (drake.hasMinions())
		{
			Skill selfDestruction = SELF_DESTRUCTION.getSkill();
			foreach (Npc leech in drake.getMinionList().getSpawnedMinions())
			{
				if (leech.isDead() || !leech.isInsideRadius3D(drake, BLAST_RANGE))
				{
					continue;
				}

				// A moving attackable refuses a cast, the leech stops where it stands like its retail desire does.
				leech.stopMove(null);
				leech.doCast(selfDestruction);
				startScriptTimer("LEECH_DEATH", selfDestruction.getHitTime() + LEECH_DEATH_DELAY, leech);
			}
		}

		npc.stopMove(null);
		npc.setTarget(player);
		npc.doCast(DETONATE.getSkill());
	}

	/**
	 * Shows the summon animation for a newly spawned leech.
	 * @param npc The {@code Npc} that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setShowSummonAnimation(true);
	}

	/**
	 * Main entry point for the BatwingDrake script.
	 * @param args Command line arguments (unused).
	 */

}
