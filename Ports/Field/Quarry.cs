#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for NPCs located in the Quarry area.<br>
 * It handles the logic and actions for {@code Quarry} entities within the Hellbound zone.
 * @author DS, GKR
 */
internal class Quarry : WorldScript
{
	// NPCs
	private const int SLAVE = 32299;

	// Items
	protected static readonly ItemChanceHolder[] DROP_LIST = new ItemChanceHolder[] {
		new ItemChanceHolder(9628, 261), // Leonard
		new ItemChanceHolder(9630, 175), // Orichalcum
		new ItemChanceHolder(9629, 145), // Adamantine
		new ItemChanceHolder(1876, 6667), // Mithril ore
		new ItemChanceHolder(1877, 1333), // Adamantine nugget
		new ItemChanceHolder(1874, 2222), // Oriharukon ore
	};

	// Zone
	private const int ZONE = 40107;

	// Misc
	private const int TRUST = 50;

	/**
	 * Initializes the {@code Quarry} script.<br>
	 * This constructor registers all necessary IDs for NPCs, events, and zones.
	 */
	public Quarry()
	{
		addSpawnId(SLAVE);
		addFirstTalkId(SLAVE);
		addStartNpc(SLAVE);
		addTalkId(SLAVE);
		addKillId(SLAVE);
		addEnterZoneId(ZONE);
	}

	/**
	 * Handles specific events for the {@code Quarry} script.<br>
	 * This method processes logic for following, time limits, and decay.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 * @return A string representing the HTML text to display, or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "FollowMe":
			{
				npc.getAI().setIntentionFollow(player);
				npc.setTarget(player);
				npc.setAutoAttackable(true);
				npc.setRHandId(9136);
				npc.setWalking();

				if (!hasScriptTimer("TIME_LIMIT", npc))
				{
					startScriptTimer("TIME_LIMIT", 900000, npc); // 15 min limit for save.
				}

				htmltext = "32299-02.htm";
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Handles the timers for the {@code Quarry} script.<br>
	 * This method processes logic for time limits and decay.
	 * @param event The name of the timer to trigger.
	 * @param npc The {@code Npc} instance involved in the timer.
	 * @param player The {@code Player} instance involved in the timer.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "TIME_LIMIT":
			{
				foreach (ZoneType zone in Each(ZoneManager.getInstance().getZones(npc)))
				{
					if (zone.getId() == 40108)
					{
						npc.setTarget(null);
						npc.getAI().setIntentionActive();
						npc.setAutoAttackable(false);
						npc.setRHandId(0);
						npc.teleToLocation(npc.getSpawn().getLocation());
						return;
					}
				}

				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.HUN_HUNGRY);
				npc.doDie(npc);
				break;
			}
			case "DECAY":
			{
				if ((npc != null) && !npc.isDead())
				{
					if (npc.getTarget().isPlayer())
					{
						foreach (ItemChanceHolder item in Each(DROP_LIST))
						{
							if (getRandom(10000) < item.getChance())
							{
								npc.dropItem(npc.getTarget().asPlayer(), item.getId(), (int) item.getCount());
								break;
							}
						}
					}

					npc.setAutoAttackable(false);
					npc.getSpawn().decreaseCount(npc);
					HellboundEngine.getInstance().updateTrust(TRUST, true);
					npc.deleteMe();
				}
				break;
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It disables auto-attack for the {@code Npc}.
	 * @param npc The {@code Npc} that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setAutoAttackable(false);
	}

	/**
	 * Determines the correct dialogue file to show when a player talks to an {@code Npc} for the first time.<br>
	 * This method checks the current level of the {@code HellboundEngine}.<br>
	 * It returns different HTML files based on whether the level is 5 or not.
	 * @param npc The {@code Npc} entity being interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} containing the path to the dialogue file.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (HellboundEngine.getInstance().getLevel() != 5)
		{
			return "32299.htm";
		}

		return "32299-01.htm";
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles the logic for what happens after a kill event.<br>
	 * The method disables auto-attack on the target {@code Npc}.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon A boolean indicating if the kill was from a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.setAutoAttackable(false);
	}

	/**
	 * This method is called when a {@code Creature} enters a specific {@code ZoneType}.<br>
	 * It checks if the creature is a living slave and triggers a quest reward.
	 * @param creature The {@code Creature} that entered the zone.
	 * @param zone The type of the {@code ZoneType} entered.
	 */
	public override void onEnterZone(Creature creature, ZoneType zone)
	{
		if (creature.isAttackable())
		{
			Npc npc = creature.asAttackable();
			if ((npc.getId() == SLAVE) && !npc.isDead() && !npc.isDecayed() && (npc.getAI().getIntention() == Intention.FOLLOW) && (HellboundEngine.getInstance().getLevel() == 5))
			{
				startScriptTimer("DECAY", 1000, npc);
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THANK_YOU_FOR_THE_RESCUE_IT_S_A_SMALL_GIFT);
			}
		}
	}
}
