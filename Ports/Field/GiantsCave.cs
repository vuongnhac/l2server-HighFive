#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for NPCs located in the {@code GiantsCave} area.<br>
 * It defines the behaviors and scripts used by these entities to interact with players.
 * @author Gnacik, St3eT
 */
internal class GiantsCave : WorldScript
{
	// NPC
	private static readonly int[] SCOUTS = new int[] {
		22668, // Gamlin (Scout)
		22669, // Leogul (Scout)
	};

	/**
	 * Private constructor for the {@code GiantsCave} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private GiantsCave()
	{
		addAttackId(SCOUTS);
		addAggroRangeEnterId(SCOUTS);
	}

	/**
	 * Handles specific events for the {@code GiantsCave} script.<br>
	 * It processes logic for attacks and clearing actions.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("ATTACK") && (player != null) && (npc != null) && !npc.isDead())
		{
			if (npc.getId() == SCOUTS[0]) // Gamlin
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.INTRUDER_DETECTED);
			}
			else
			{
				npc.broadcastSay(ChatType.NPC_SHOUT, NpcStringId.OH_GIANTS_AN_INTRUDER_HAS_BEEN_DISCOVERED);
			}

			World.forEachVisibleObjectInRange<Npc>(npc, Kind.Attackable, 450, characters => {
				if ((getRandomBoolean()))
				{
					addAttackDesire(characters, player);
				}
			});
		}
		else if (@event.equals("CLEAR") && (npc != null) && !npc.isDead())
		{
			npc.setScriptValue(0);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method updates script values and starts specific quest timers.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Indicates if the attack was triggered by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if (npc.isScriptValue(0))
		{
			npc.setScriptValue(1);
			startScriptTimer("ATTACK", 6000, npc, attacker);
			startScriptTimer("CLEAR", 120000, npc);
		}
	}

	/**
	 * This method is called when a {@code Player} enters the aggro range of an {@code Npc}.<br>
	 * It handles specific logic for detecting players and starting quest timers.<br>
	 * The behavior depends on whether the {@code npc} has been previously triggered.
	 * @param npc The {@code Npc} that is detecting the player.
	 * @param player The {@code Player} who entered the aggro range.
	 * @param isSummon Indicates if the action was triggered by a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (npc.isScriptValue(0))
		{
			npc.setScriptValue(1);
			if (getRandomBoolean())
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.YOU_GUYS_ARE_DETECTED);
			}
			else
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.WHAT_KIND_OF_CREATURES_ARE_YOU);
			}

			startScriptTimer("ATTACK", 6000, npc, player);
			startScriptTimer("CLEAR", 120000, npc);
		}
	}

	/**
	 * This is the main entry point for the {@code GiantsCave} script.<br>
	 * It initializes a new instance of the class to start the AI logic.
	 * @param args Command line arguments passed to the program.
	 */

}
