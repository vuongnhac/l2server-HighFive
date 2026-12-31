#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Lindvior} scene.<br>
 * It manages specific behaviors and scripts for NPCs within this area.
 * @author nonom
 */
internal class Lindvior : WorldScript
{
	private const int LINDVIOR_CAMERA = 18669;
	private const int TOMARIS = 32552;
	private const int ARTIUS = 32559;

	private const int RESET_HOUR = 18;
	private const int RESET_MIN = 58;
	private const int RESET_DAY_1 = Calendar.TUESDAY;
	private const int RESET_DAY_2 = Calendar.FRIDAY;

	private bool ALT_MODE = false;
	private int ALT_MODE_MIN = 60; // schedule delay in minutes if ALT_MODE enabled

	/**
	 * Initializes the {@code Lindvior} script.<br>
	 * This constructor schedules the next visit for the scene.
	 */
	public Lindvior()
	{
		scheduleNextLindviorVisit();
	}

	/**
	 * Handles specific events for the Lindvior scene.<br>
	 * This method processes NPC dialogue and triggers cinematic movies based on the event name.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance associated with the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "tomaris_shout1":
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.HUH_THE_SKY_LOOKS_FUNNY_WHAT_S_THAT);
				break;
			}
			case "artius_shout":
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.A_POWERFUL_SUBORDINATE_IS_BEING_HELD_BY_THE_BARRIER_ORB_THIS_REACTION_MEANS);
				break;
			}
			case "tomaris_shout2":
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.BE_CAREFUL_SOMETHING_S_COMING);
				break;
			}
			case "lindvior_scene":
			{
				if (npc != null)
				{
					World.forEachVisibleObjectInRange<Player>(npc, 4000, pl => {
						int z = pl.getZ();
						if ((z >= 1100) && (z <= 3100))
						{
							playMovie(pl, Movie.SC_LINDVIOR);
						}
					});
				}
				break;
			}
			case "start":
			{
				SpawnPoint cameraSpawn = SpawnTable.getInstance().getAnySpawn(LINDVIOR_CAMERA);
				SpawnPoint tomarisSpawn = SpawnTable.getInstance().getAnySpawn(TOMARIS);
				SpawnPoint artiusSpawn = SpawnTable.getInstance().getAnySpawn(ARTIUS);
				if ((cameraSpawn == null) || (tomarisSpawn == null) || (artiusSpawn == null))
				{
					break;
				}

				Npc camera = cameraSpawn.getLastSpawn();
				Npc tomaris = tomarisSpawn.getLastSpawn();
				Npc artius = artiusSpawn.getLastSpawn();
				if ((camera == null) || (tomaris == null) || (artius == null))
				{
					break;
				}

				startScriptTimer("tomaris_shout1", 1000, tomaris);
				startScriptTimer("artius_shout", 60000, artius);
				startScriptTimer("tomaris_shout2", 90000, tomaris);
				startScriptTimer("lindvior_scene", 120000, camera);
				scheduleNextLindviorVisit();
				break;
			}
		}
	}

	/**
	 * Schedules the next visit for the Lindvior scene.<br>
	 * It calculates the time delay based on the current {@code ALT_MODE} status.<br>
	 * The method then starts a quest timer to trigger the event.
	 */
	public void scheduleNextLindviorVisit()
	{
		long delay = (ALT_MODE) ? ALT_MODE_MIN * 60000 : scheduleNextLindviorDate();
		startScriptTimer("start", delay);
	}

	/**
	 * Calculates the time remaining until the next Lindvior event.<br>
	 * This method determines the correct day and time based on the server schedule.<br>
	 * It returns the difference in milliseconds between now and the next occurrence.
	 * @return The number of milliseconds until the next scheduled date.
	 */
	protected long scheduleNextLindviorDate()
	{
		DateTime now = DateTimeOffset.FromUnixTimeMilliseconds(JSystem.currentTimeMillis()).LocalDateTime;
		DateTime date = now.Date.AddHours(RESET_HOUR).AddMinutes(RESET_MIN);
		if (now >= date)
		{
			date = date.AddDays(1);
		}

		// Counted from Sunday as 1.
		int dayOfWeek = (int) date.DayOfWeek + 1;
		if (dayOfWeek <= RESET_DAY_1)
		{
			date = date.AddDays(RESET_DAY_1 - dayOfWeek);
		}
		else if (dayOfWeek <= RESET_DAY_2)
		{
			date = date.AddDays(RESET_DAY_2 - dayOfWeek);
		}
		else
		{
			date = date.AddDays(1 + RESET_DAY_1);
		}

		return (long) (date - now).TotalMilliseconds;
	}
}
