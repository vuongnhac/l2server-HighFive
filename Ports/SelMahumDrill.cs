#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the AI behavior for drill groups in the Sel Mahum Training Grounds.<br>
 * It manages how these NPCs interact with players and other entities within their specific area.
 * @author GKR
 */
internal class SelMahumDrill : WorldScript
{
	private static readonly int[] MAHUM_CHIEFS = new int[] {
		22775, // Sel Mahum Drill Sergeant
		22776, // Sel Mahum Training Officer
		22778, // Sel Mahum Drill Sergeant
	};
	private static readonly int[] MAHUM_SOLDIERS = new int[] {
		22780, // Sel Mahum Recruit
		22782, // Sel Mahum Recruit
		22783, // Sel Mahum Soldier
		22784, // Sel Mahum Recruit
		22785, // Sel Mahum Soldier
	};
	private static readonly int[] CHIEF_SOCIAL_ACTIONS = new int[] {
		1,
		4,
		5,
		7
	};
	private static readonly Actions[] SOLDIER_SOCIAL_ACTIONS = new Actions[] {
		Actions.SCE_TRAINING_ACTION_A,
		Actions.SCE_TRAINING_ACTION_B,
		Actions.SCE_TRAINING_ACTION_C,
		Actions.SCE_TRAINING_ACTION_D
	};
	private static readonly NpcStringId[] CHIEF_FSTRINGS = new NpcStringId[] {
		NpcStringId.HOW_DARE_YOU_ATTACK_MY_RECRUITS,
		NpcStringId.WHO_IS_DISRUPTING_THE_ORDER
	};
	private static readonly NpcStringId[] SOLDIER_FSTRINGS = new NpcStringId[] {
		NpcStringId.THE_DRILLMASTER_IS_DEAD,
		NpcStringId.LINE_UP_THE_RANKS
	};

	// Chiefs event broadcast range
	private const int TRAINING_RANGE = 1500;

	public sealed class Actions : JEnum<Actions>
	{
		public static readonly Actions SCE_TRAINING_ACTION_A = new(4, -1, 2, 2333) { Name = "SCE_TRAINING_ACTION_A", Order = 0 };
		public static readonly Actions SCE_TRAINING_ACTION_B = new(1, -1, 2, 4333) { Name = "SCE_TRAINING_ACTION_B", Order = 1 };
		public static readonly Actions SCE_TRAINING_ACTION_C = new(6, 5, 4, 1000) { Name = "SCE_TRAINING_ACTION_C", Order = 2 };
		public static readonly Actions SCE_TRAINING_ACTION_D = new(7, -1, 2, 1000) { Name = "SCE_TRAINING_ACTION_D", Order = 3 };
		public readonly int _socialActionId;
		public readonly int _altSocialActionId;
		public readonly int _repeatCount;
		public readonly int _repeatInterval;
		public Actions(int socialActionId, int altSocialActionId, int repeatCount, int repeatInterval)
		{
			_socialActionId = socialActionId;
			_altSocialActionId = altSocialActionId;
			_repeatCount = repeatCount;
			_repeatInterval = repeatInterval;
		}
		internal int getSocialActionId()
		{
			return _socialActionId;
		}
		internal int getAltSocialActionId()
		{
			return _altSocialActionId;
		}
		internal int getRepeatCount()
		{
			return _repeatCount;
		}
		internal int getRepeatInterval()
		{
			return _repeatInterval;
		}
	}

	/**
	 * Private constructor for the {@code SelMahumDrill} class.<br>
	 * It initializes the required IDs and starts the quest timer.
	 */
	private SelMahumDrill()
	{
		addAttackId(MAHUM_CHIEFS);
		addAttackId(MAHUM_SOLDIERS);
		addKillId(MAHUM_CHIEFS);
		addEventReceivedId(MAHUM_CHIEFS);
		addEventReceivedId(MAHUM_SOLDIERS);
		addSpawnId(MAHUM_CHIEFS);
		addSpawnId(MAHUM_SOLDIERS);

		// Start global return home timer
		startScriptTimer("return_home", 120000, true);
	}

	/**
	 * Handles specific script events for the training ground.<br>
	 * It manages social actions for chiefs and soldiers.<br>
	 * It also handles state resets and returning NPCs to their spawns.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "do_social_action":
			{
				if ((npc != null) && !npc.isDead())
				{
					int npcId = npc.getId();
					if (ArrayUtil.contains(MAHUM_CHIEFS, npcId))
					{
						if ((npc.getVariables().getInt("BUSY_STATE") == 0) && (npc.getAI().getIntention() == Intention.ACTIVE) && npc.staysInSpawnLoc())
						{
							int idx = getRandom(6);
							if (idx <= (CHIEF_SOCIAL_ACTIONS.Length - 1))
							{
								npc.broadcastSocialAction(CHIEF_SOCIAL_ACTIONS[idx]);
								npc.getVariables().set("SOCIAL_ACTION_NEXT_INDEX", idx); // Pass social action index to soldiers via script value
								npc.broadcastEvent("do_social_action", TRAINING_RANGE, null);
							}
						}

						startScriptTimer("do_social_action", 15000, npc);
					}
					else if (ArrayUtil.contains(MAHUM_SOLDIERS, npcId))
					{
						handleSocialAction(npc, SOLDIER_SOCIAL_ACTIONS[npc.getVariables().getInt("SOCIAL_ACTION_NEXT_INDEX")], false);
					}
				}
				break;
			}
			case "reset_busy_state":
			{
				if (npc != null)
				{
					npc.getVariables().remove("BUSY_STATE");
					npc.disableCoreAI(false);
				}
				break;
			}
			case "return_home":
			{
				foreach (int npcId in Each(MAHUM_SOLDIERS))
				{
					foreach (SpawnPoint npcSpawn in Each(SpawnTable.getInstance().getSpawns(npcId)))
					{
						Npc soldier = npcSpawn.getLastSpawn();
						if ((soldier != null) && !soldier.isDead() && (npcSpawn.getName() != null) && npcSpawn.getName().startsWith("smtg_drill_group") && !soldier.staysInSpawnLoc() && ((soldier.getAI().getIntention() == Intention.ACTIVE) || (soldier.getAI().getIntention() == Intention.IDLE)))
						{
							soldier.setHeading(npcSpawn.getHeading());
							soldier.teleToLocation(npcSpawn.getLocation(), false);
						}
					}
				}
				break;
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method checks if the {@code npc} should broadcast an attack event.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((getRandom(10) < 1) && (ArrayUtil.contains(MAHUM_SOLDIERS, npc.getId())))
		{
			npc.broadcastEvent("ATTACKED", 1000, null);
		}
	}

	/**
	 * Processes specific events received by NPCs within the same spawn group.<br>
	 * This method handles social actions, chief deaths, and attack notifications.
	 * @param eventName The name of the event being triggered.
	 * @param sender The NPC that sent the event.
	 * @param receiver The NPC receiving the event.
	 * @param reference A reference to the world object involved in the event.
	 * @return The result of the super class method call or {@code null}.
	 */
	public override string onEventReceived(string eventName, Npc sender, Npc receiver, WorldObject reference)
	{
		if ((receiver != null) && !receiver.isDead() && receiver.isInMySpawnGroup(sender))
		{
			switch (eventName)
			{
				case "do_social_action":
				{
					if (ArrayUtil.contains(MAHUM_SOLDIERS, receiver.getId()))
					{
						int actionIndex = sender.getVariables().getInt("SOCIAL_ACTION_NEXT_INDEX");
						receiver.getVariables().set("SOCIAL_ACTION_NEXT_INDEX", actionIndex);
						handleSocialAction(receiver, SOLDIER_SOCIAL_ACTIONS[actionIndex], true);
					}
					break;
				}
				case "CHIEF_DIED":
				{
					if (!receiver.isAttackable())
					{
						return null;
					}

					if (ArrayUtil.contains(MAHUM_SOLDIERS, receiver.getId()))
					{
						if (getRandom(4) < 1)
						{
							receiver.broadcastSay(ChatType.NPC_GENERAL, SOLDIER_FSTRINGS[getRandom(2)]);
						}

						if (receiver.canBeAttacked())
						{
							receiver.asAttackable().clearAggroList();
						}

						receiver.disableCoreAI(true);
						receiver.getVariables().set("BUSY_STATE", 1);
						receiver.setRunning();
						receiver.getAI().setIntentionMoveTo(new Location((receiver.getX() + getRandom(-800, 800)), (receiver.getY() + getRandom(-800, 800)), receiver.getZ(), receiver.getHeading()));
						startScriptTimer("reset_busy_state", 5000, receiver);
					}
					break;
				}
				case "ATTACKED":
				{
					if (ArrayUtil.contains(MAHUM_CHIEFS, receiver.getId()))
					{
						receiver.broadcastSay(ChatType.NPC_GENERAL, CHIEF_FSTRINGS[getRandom(2)]);
					}
					break;
				}
			}
		}

		return base.onEventReceived(eventName, sender, receiver, reference);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It broadcasts a death event to nearby entities.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		npc.broadcastEvent("CHIEF_DIED", TRAINING_RANGE, null);
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It initializes quest timers for chief NPCs.<br>
	 * It sets specific variables for soldier NPCs based on a random chance.<br>
	 * It enables the core AI for the NPC.
	 * @param npc The {@code Npc} that has just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		int npcId = npc.getId();
		if (ArrayUtil.contains(MAHUM_CHIEFS, npcId))
		{
			startScriptTimer("do_social_action", 15000, npc);
		}

		else if ((getRandom(18) < 1) && ArrayUtil.contains(MAHUM_SOLDIERS, npcId))
		{
			npc.getVariables().set("SOCIAL_ACTION_ALT_BEHAVIOR", 1);
		}

		// Restore AI handling by core
		npc.disableCoreAI(false);
	}

	/**
	 * Processes social actions for a specific {@code Npc}.<br>
	 * It checks if the {@code Npc} is available to perform the action.<br>
	 * The method broadcasts the action and manages its repeat count.
	 * @param npc The {@code Npc} performing the action.
	 * @param action The {@code Actions} type to execute.
	 * @param firstCall A boolean indicating if this is the initial call for the action.
	 */
	private void handleSocialAction(Npc npc, Actions action, bool firstCall)
	{
		if ((npc.getVariables().getInt("BUSY_STATE") != 0) || (npc.getAI().getIntention() != Intention.ACTIVE) || !npc.staysInSpawnLoc())
		{
			return;
		}

		int socialActionId = (npc.getVariables().getInt("SOCIAL_ACTION_ALT_BEHAVIOR") == 0) ? action.getSocialActionId() : action.getAltSocialActionId();
		if (socialActionId < 0)
		{
			return;
		}

		if (firstCall)
		{
			npc.getVariables().set("SOCIAL_ACTION_REMAINED_COUNT", action.getRepeatCount());
		}

		npc.broadcastSocialAction(socialActionId);

		int remainedCount = npc.getVariables().getInt("SOCIAL_ACTION_REMAINED_COUNT");
		if (remainedCount > 0)
		{
			npc.getVariables().set("SOCIAL_ACTION_REMAINED_COUNT", (remainedCount - 1));
			startScriptTimer("do_social_action", action.getRepeatInterval(), npc);
		}
	}

	/**
	 * This is the entry point for the {@code SelMahumDrill} class.<br>
	 * It initializes a new instance of the script to start the training ground logic.
	 * @param args Command line arguments passed during startup.
	 */

}
