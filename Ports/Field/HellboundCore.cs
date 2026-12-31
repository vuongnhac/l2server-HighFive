#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class manages the logic for Naia's cast on the {@code HellboundCore}.<br>
 * It handles the specific script behaviors required for this interaction.
 * @author GKR
 */
internal class HellboundCore : WorldScript
{
	// NPCs
	private const int NAIA = 18484;
	private const int HELLBOUND_CORE = 32331;

	// Skills
	private static readonly SkillHolder BEAM = new SkillHolder(5493, 1);

	/**
	 * Initializes the {@code HellboundCore} script.<br>
	 * This constructor registers the required spawn IDs for the core mechanics.
	 */
	public HellboundCore()
	{
		addSpawnId(HELLBOUND_CORE, NAIA);
	}

	/**
	 * Handles specific events for the {@code HellboundCore}.<br>
	 * This method checks if a cast event occurs and triggers Naia's beam.<br>
	 * It also manages quest timers based on the current level.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance where the event occurred.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("cast") && (HellboundEngine.getInstance().getLevel() <= 6))
		{
			World.forEachVisibleObjectInRange<Creature>(npc, 900, naia => {
				if ((naia != null) && naia.isMonster() && (naia.getId() == NAIA) && !naia.isDead())
				{
					naia.setTarget(npc);
					naia.doCast(BEAM.getSkill());
				}
			});
			startScriptTimer("cast", 10000, npc);
		}
	}

	/**
	 * This method is called when an {@code Npc} enters the world.<br>
	 * It handles specific behaviors based on the NPC's ID.<br>
	 * If the NPC is Naia, it disables random walking.<br>
	 * Otherwise, it starts a quest timer for the cast action.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		if (npc.getId() == NAIA)
		{
			npc.setRandomWalking(false);
		}
		else
		{
			startScriptTimer("cast", 10000, npc);
		}
	}
}
