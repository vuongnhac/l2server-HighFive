#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code QueenShyeed} boss.<br>
 * It manages the boss's behaviors and interactions within the game world.
 * @author malyelfik, Mobius
 */
internal class QueenShyeed : WorldScript
{
	// NPC
	private const int SHYEED = 25671;
	private static readonly Location SHYEED_LOC = new Location(79634, -55428, -6104, 0);

	// Respawn
	private const int RESPAWN = 86400000; // 24 h
	private const int RANDOM_RESPAWN = 43200000; // 12 h

	// Zones
	private readonly EffectZone MOB_BUFF_ZONE = ZoneManager.getInstance().getZoneByName<EffectZone>("22_16_stakato_mob_buff");
	private readonly EffectZone MOB_BUFF_DISPLAY_ZONE = ZoneManager.getInstance().getZoneByName<EffectZone>("22_16_stakato_mob_buff_display");
	private readonly EffectZone PC_BUFF_ZONE = ZoneManager.getInstance().getZoneByName<EffectZone>("22_16_stakato_pc_buff");

	/**
	 * Private constructor for the {@code QueenShyeed} class.<br>
	 * It initializes the NPC by adding its kill ID and spawning it.
	 */
	private QueenShyeed()
	{
		addKillId(SHYEED);
		spawnShyeed();
	}

	/**
	 * Handles specific events for the {@code QueenShyeed} script.<br>
	 * It manages the respawn and despawn logic for the NPC.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "respawn":
			{
				spawnShyeed();
				break;
			}
			case "despawn":
			{
				if (!npc.isDead())
				{
					startRespawn();
					npc.deleteMe();
				}
				break;
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for restarting the respawn timer.<br>
	 * It also enables specific zone effects and broadcasts a message.
	 * @param npc The {@code Npc} that was defeated.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was triggered by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.SHYEED_S_CRY_IS_STEADILY_DYING_DOWN);
		startRespawn();
		PC_BUFF_ZONE.setEnabled(true);
	}

	/**
	 * Handles the spawning logic for Queen Shyeed.<br>
	 * Checks if the respawn timer has expired before creating the {@code Npc}.<br>
	 * Updates the status of various {@code EffectZone} instances during spawn.
	 */
	private void spawnShyeed()
	{
		long respawn = GlobalVariablesManager.getInstance().getLong("QueenShyeedRespawn", 0);
		long remain = respawn != 0 ? respawn - JSystem.currentTimeMillis() : 0;
		if (remain > 0)
		{
			PC_BUFF_ZONE.setEnabled(true);
			startScriptTimer("respawn", remain);
			return;
		}

		Npc npc = addSpawn(SHYEED, SHYEED_LOC, false, 0);
		startScriptTimer("despawn", 10800000, npc);
		PC_BUFF_ZONE.setEnabled(false);

		MOB_BUFF_ZONE.setEnabled(true);
		MOB_BUFF_DISPLAY_ZONE.setEnabled(true);
	}

	/**
	 * Initializes the timer for the next boss appearance.<br>
	 * Calculates a random respawn time based on {@code RESPAWN} and {@code RANDOM_RESPAWN}.<br>
	 * Updates the global variable {@code QueenShyeedRespawn} with the new timestamp.<br>
	 * Disables the {@code MOB_BUFF_ZONE} and {@code MOB_BUFF_DISPLAY_ZONE} effects.
	 */
	private void startRespawn()
	{
		int respawnTime = RESPAWN - getRandom(RANDOM_RESPAWN);
		GlobalVariablesManager.getInstance().set("QueenShyeedRespawn", JLong.toString(JSystem.currentTimeMillis() + respawnTime));
		startScriptTimer("respawn", respawnTime);

		MOB_BUFF_ZONE.setEnabled(false);
		MOB_BUFF_DISPLAY_ZONE.setEnabled(false);
	}

	/**
	 * This is the entry point for the {@code QueenShyeed} class.<br>
	 * It initializes a new instance of the {@code QueenShyeed} script.
	 * @param args Command line arguments passed to the program.
	 */

}
