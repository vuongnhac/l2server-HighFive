#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the AI behavior and logic for the NPC {@code EilhalderVonHellmann}.<br>
 * This script handles specific interactions and actions within the Forest of the Dead area.
 * @author Mobius
 */
internal class EilhalderVonHellmann : WorldScript
{
	private const int EILHALDER_VON_HELLMANN = 25328;
	private static readonly Location SPAWN_LOCATION = new Location(59090, -42188, -3003);
	private Npc _npcInstance;

	/**
	 * Private constructor for the {@code EilhalderVonHellmann} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private EilhalderVonHellmann()
	{
	}

	/**
	 * Handles specific events for the {@code EilhalderVonHellmann} script.<br>
	 * This method checks if the {@code Npc} is in combat to manage its despawn timer.<br>
	 * If the {@code Npc} is not in combat, it will be deleted from the world.
	 * @param event The name of the timer event being triggered.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (npc != null)
		{
			if (npc.isInCombat())
			{
				startScriptTimer("despawn", 30000, _npcInstance);
			}
			else
			{
				npc.deleteMe();
				_npcInstance = null;
			}
		}
	}

	/**
	 * This method handles logic when the game time changes between day and night.<br>
	 * It manages the spawning and despawning of the NPC based on the current time.<br>
	 * The NPC will spawn at night if it is not already present.<br>
	 * The NPC will be removed during the day unless it is currently in combat.
	 * @param event The {@code OnDayNightChange} object containing the current time state.
	 */
	[RegisterEvent(EventType.ON_DAY_NIGHT_CHANGE)]
	[RegisterType(ListenerRegisterType.GLOBAL)]
	public void onDayNightChange(OnDayNightChange @event)
	{
		if (!@event.isNight())
		{
			if (_npcInstance != null)
			{
				if (!_npcInstance.isInCombat())
				{
					_npcInstance.deleteMe();
					_npcInstance = null;
				}
				else
				{
					startScriptTimer("despawn", 30000, _npcInstance);
				}
			}
		}
		else if (_npcInstance == null)
		{
			_npcInstance = addSpawn(EILHALDER_VON_HELLMANN, SPAWN_LOCATION);
		}
	}

	/**
	 * This is the entry point for the {@code EilhalderVonHellmann} script.<br>
	 * It initializes a new instance of the class to start the logic.
	 * @param args Command line arguments passed to the application.
	 */

}
