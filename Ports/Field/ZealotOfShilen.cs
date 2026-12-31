#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code ZealotOfShilen} NPC.<br>
 * It handles how this specific enemy interacts with players and other entities in the game world.
 * @author nonom, Mobius
 */
internal class ZealotOfShilen : WorldScript
{
	// NPCs
	private const int ZEALOT = 18782;
	private static readonly int[] GUARDS = new int[] {
		32628,
		32629
	};

	/**
	 * Initializes the {@code ZealotOfShilen} script.<br>
	 * Registers the required spawn IDs and talk IDs for this NPC type.
	 */
	public ZealotOfShilen()
	{
		addSpawnId(ZEALOT);
		addSpawnId(GUARDS);
		addFirstTalkId(GUARDS);
	}

	/**
	 * Handles the timer events for the {@code ZealotOfShilen} NPC.<br>
	 * This method checks if the {@code Npc} should target a nearby monster.<br>
	 * It updates the {@code Npc} state to running and sets its attack intention.
	 * @param event The name of the timer event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (npc == null)
		{
			return;
		}

		if (!npc.isAttackingNow() && !npc.isDead())
		{
			Npc nearby = World.getNearestVisibleObjectInRange<Npc>(npc, 4000, m => m.isMonster() && !m.isDead() && !m.isDecayed());
			if (nearby != null)
			{
				npc.setRunning();
				npc.asAttackable().addDamageHate(nearby, 0, 999);
				npc.getAI().setIntentionAttack(nearby);
			}
		}
	}

	/**
	 * Determines the correct dialogue file to show when a player talks to an {@code Npc} for the first time.<br>
	 * It checks if the {@code Npc} is currently attacking the {@code Player}.<br>
	 * If attacking, it returns the guard dialogue.<br>
	 * Otherwise, it returns the standard dialogue based on the {@code Npc} ID.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} representing the name of the HTML dialogue file.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return (npc.isAttackingNow()) ? "32628-01.html" : npc.getId() + ".html";
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It configures the behavior of the NPC based on its ID.<br>
	 * Specific settings are applied to handle walking, invulnerability, and quest timers.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		if (npc.getId() == ZEALOT)
		{
			npc.setRandomWalking(false);
		}
		else
		{
			npc.setInvul(true);
			npc.asAttackable().setCanReturnToSpawnPoint(false);
			startScriptTimer("WATCHING", 10000, npc, true);
		}
	}
}
