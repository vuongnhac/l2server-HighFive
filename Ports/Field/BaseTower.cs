#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Represents the base tower area within the Hellbound zone.<br>
 * This class handles the specific logic and behaviors for this location.<br>
 * It extends {@code Script} to manage interactive elements in the tower.
 * @author GKR
 */
internal class BaseTower : WorldScript
{
	// NPCs
	private const int GUZEN = 22362;
	private const int KENDAL = 32301;
	private const int BODY_DESTROYER = 22363;

	// Skills
	private static readonly SkillHolder DEATH_WORD = new SkillHolder(5256, 1);

	// Misc
	private readonly Map<int, Player> BODY_DESTROYER_TARGET_LIST = new();

	/**
	 * Initializes the {@code BaseTower} script.<br>
	 * This constructor registers specific NPC IDs for various events.<br>
	 * It sets up requirements for talking, aggro, and killing.
	 */
	public BaseTower()
	{
		addKillId(GUZEN);
		addKillId(BODY_DESTROYER);
		addFirstTalkId(KENDAL);
		addAggroRangeEnterId(BODY_DESTROYER);
	}

	/**
	 * Handles specific events triggered by the {@code BaseTower} script.<br>
	 * It checks for a {@code CLOSE} event to interact with doors.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("CLOSE"))
		{
			DoorData.getInstance().getDoor(20260004).closeMe();
		}
	}

	/**
	 * Handles the dialogue shown when a player talks to an {@code Npc} for the first time.<br>
	 * It checks the {@code PlayerClass} of the {@code Player}.<br>
	 * Different HTML files are returned based on whether the player is a {@code HELL_KNIGHT} or {@code SOULTAKER}.
	 * @param npc The {@code Npc} that was interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return The name of the HTML file to display as dialogue.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		PlayerClass playerClass = player.getPlayerClass();
		if (playerClass.equalsOrChildOf(PlayerClass.HELL_KNIGHT) || playerClass.equalsOrChildOf(PlayerClass.SOULTAKER))
		{
			return "32301-02.htm";
		}

		return "32301-01.htm";
	}

	/**
	 * This method is called when an {@code Npc} enters the aggro range of a {@code Player}.<br>
	 * It handles the initial targeting logic for specific NPCs.<br>
	 * If the NPC is not already in the target list, it sets the player as its target and casts a skill.
	 * @param npc The {@code Npc} that entered the aggro range.
	 * @param player The {@code Player} who triggered the aggro.
	 * @param isSummon Indicates whether the action was triggered by a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		int objectId = npc.getObjectId();
		if (!BODY_DESTROYER_TARGET_LIST.containsKey(objectId))
		{
			BODY_DESTROYER_TARGET_LIST.put(objectId, player);
			npc.setTarget(player);
			npc.doCast(DEATH_WORD.getSkill());
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles specific logic for different NPC types.<br>
	 * For example, it can trigger door openings or remove skill effects.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon A boolean indicating if the kill was caused by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case GUZEN:
			{
				// Should Kendal be despawned before Guzen's spawn? Or it will be crowd of Kendal's
				addSpawn(KENDAL, npc.getSpawn().getLocation(), false, npc.getSpawn().getRespawnDelay(), false);
				DoorData.getInstance().getDoor(20260003).openMe();
				DoorData.getInstance().getDoor(20260004).openMe();
				startScriptTimer("CLOSE", 60000, npc, false);
				break;
			}
			case BODY_DESTROYER:
			{
				int objectId = npc.getObjectId();
				if (BODY_DESTROYER_TARGET_LIST.containsKey(objectId))
				{
					Player pl = BODY_DESTROYER_TARGET_LIST.get(objectId);
					if ((pl != null) && pl.isOnline() && !pl.isDead())
					{
						pl.stopSkillEffects(SkillFinishType.REMOVED, DEATH_WORD.getSkillId());
					}

					BODY_DESTROYER_TARGET_LIST.remove(objectId);
				}
				break;
			}
		}
	}
}
