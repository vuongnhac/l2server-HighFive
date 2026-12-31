#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the {@code Typhoon} mob.<br>
 * It defines the behaviors and logic for this specific entity within the Hellbound area.
 * @author GKR, Mobius
 */
internal class Typhoon : WorldScript
{
	// NPCs
	private const int TYPHOON = 25539;
	private const int SANDSTORM = 32350;

	// Skills
	private static readonly SkillHolder STORM = new SkillHolder(5434, 1); // Gust
	private const int STORM_RANGE = 300;

	/**
	 * Initializes the {@code Typhoon} AI script.<br>
	 * Registers necessary event IDs for the NPC.<br>
	 * Sets up initial behavior if a valid boss is found.
	 */
	public Typhoon()
	{
		addAggroRangeEnterId(TYPHOON);
		addSpawnId(TYPHOON);
		addSpellFinishedId(TYPHOON);
	}

	/**
	 * Handles specific events for the {@code Typhoon} AI.<br>
	 * This method checks if the {@code event} is "CAST".<br>
	 * If true, it triggers a skill and starts a timer.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("CAST") && (npc != null) && !npc.isDead())
		{
			npc.doCast(STORM.getSkill());
			startScriptTimer("CAST", 5000, npc);
		}
	}

	/**
	 * This method triggers when an entity enters the aggro range of a {@code Npc}.<br>
	 * It handles specific behaviors for both players and summons.<br>
	 * The NPC will cast its storm skill upon detection.
	 * @param npc The {@code Npc} that is detecting the target.
	 * @param player The {@code Player} who entered the range.
	 * @param isSummon A boolean indicating if the target is a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		npc.doCast(STORM.getSkill());
	}

	/**
	 * This method is called when an {@code Npc} is first spawned.<br>
	 * It initializes the quest timer for the entity.
	 * @param npc The {@code Npc} instance that was just created.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("CAST", 5000, npc);
	}

	/**
	 * Called when Typhoon finishes a skill: its Gust blows away the sandstorms it reaches (retail sandstorm AI despawns on 5434).
	 * @param npc Typhoon.
	 * @param player The target player, if any.
	 * @param skill The finished skill.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if (skill.getId() != STORM.getSkillId())
		{
			return;
		}

		foreach (Npc sandstorm in Each(World.getVisibleObjectsInRange<Npc>(npc, STORM_RANGE)))
		{
			if (sandstorm.getId() == SANDSTORM)
			{
				sandstorm.deleteMe();
			}
		}
	}
}
