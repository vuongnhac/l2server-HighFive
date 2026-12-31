#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for {@code EtisVanEtina}.<br>
 * It handles the specific actions and logic for the Head of the Embryo NPC.
 * @author Altur
 */
internal class EtisVanEtina : WorldScript
{
	// NPCs
	private const int ETIS_VAN_ETINA = 18949;
	private const int PHANTOM_REAL = 18950;
	private const int PHANTOM_FAKE = 18951;
	// Misc
	private const string THINK_TIMER = "THINK";
	private const string EVT_PHANTOM_REAL_DEAD = "ETIS_PHANTOM_REAL_DEAD";
	private const string EVT_BOSS_DEAD = "ETIS_BOSS_DEAD";
	private const int PHASE_NORMAL = 0;
	private const int PHASE_TRANSFORM = 1;
	private const int THINK_INTERVAL = 5000;
	private const int PHANTOM_BROADCAST_RADIUS = 5000;

	/**
	 * Initializes the {@code EtisVanEtina} script.<br>
	 * Registers the required IDs for spawning, killing, and receiving events.
	 */
	private EtisVanEtina()
	{
		addSpawnId(ETIS_VAN_ETINA);
		addKillId(ETIS_VAN_ETINA);
		addEventReceivedId(ETIS_VAN_ETINA);
	}

	/**
	 * Handles specific logic for the NPC based on triggered events.<br>
	 * This method manages phase transitions and phantom spawning during the {@code THINK_TIMER}.
	 * @param event The name of the event being processed.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance associated with the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals(THINK_TIMER) && (npc != null) && !npc.isDead())
		{
			int phase = npc.getVariables().getInt("phase", PHASE_NORMAL);
			if ((phase == PHASE_NORMAL) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.5)))
			{
				npc.getVariables().set("phase", PHASE_TRANSFORM);
			}

			if ((npc.getVariables().getInt("phase", PHASE_NORMAL) == PHASE_TRANSFORM) && !npc.getVariables().getBoolean("phantomsAlive", false))
			{
				Npc dr = addSpawn(PHANTOM_REAL, npc.getLocation(), true, 0, false, npc.getInstanceId());
				Npc df = addSpawn(PHANTOM_FAKE, npc.getLocation(), true, 0, false, npc.getInstanceId());
				WorldObject target = npc.getTarget();
				if ((target != null) && target.isPlayer())
				{
					int targetId = target.getObjectId();
					if (dr != null)
					{
						dr.getVariables().set("etisTargetId", targetId);
					}

					if (df != null)
					{
						df.getVariables().set("etisTargetId", targetId);
					}
				}
				npc.getVariables().set("phantomsAlive", true);
			}

			startScriptTimer(THINK_TIMER, THINK_INTERVAL, npc);
		}
	}

	/**
	 * This method is called when the {@code Npc} first appears in the world.<br>
	 * It initializes the starting variables for the NPC.<br>
	 * It also starts a recurring timer to handle AI logic.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.getVariables().set("phase", PHASE_NORMAL);
		npc.getVariables().set("phantomsAlive", false);
		startScriptTimer(THINK_TIMER, THINK_INTERVAL, npc);
	}

	/**
	 * Handles events received by the NPC script.<br>
	 * This method updates internal variables based on specific event names.<br>
	 * It checks if the {@code receiver} is the boss and marks phantoms as dead.
	 * @param eventName The name of the event being triggered.
	 * @param sender The NPC that sent the event.
	 * @param receiver The NPC receiving the event.
	 * @param reference The {@code WorldObject} associated with the event.
	 * @return The result of the superclass method call.
	 */
	public override string onEventReceived(string eventName, Npc sender, Npc receiver, WorldObject reference)
	{
		if (eventName.equals(EVT_PHANTOM_REAL_DEAD) && (receiver != null) && (receiver.getId() == ETIS_VAN_ETINA) && !receiver.isDead())
		{
			receiver.getVariables().set("phantomsAlive", false);
		}

		return base.onEventReceived(eventName, sender, receiver, reference);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It cancels the active quest timer for the entity.<br>
	 * It also broadcasts a death event to nearby players.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon A boolean indicating if the kill was from a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		cancelScriptTimer(THINK_TIMER, npc);
		npc.broadcastEvent(EVT_BOSS_DEAD, PHANTOM_BROADCAST_RADIUS, null);
	}

	/**
	 * This is the main entry point for the {@code EtisVanEtina} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
