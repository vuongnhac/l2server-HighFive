#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for squads in the Sel Mahum Training Grounds.<br>
 * It manages behaviors for both squads and chefs within this specific area.
 * @author GKR
 */
internal class SelMahumSquad : WorldScript
{
	// NPCs
	private const int CHEF = 18908;
	private const int FIRE = 18927;
	private const int STOVE = 18933;

	private const int OHS_WEAPON = 15280;
	private const int THS_WEAPON = 15281;

	// Sel Mahum Squad Leaders
	private static readonly int[] SQUAD_LEADERS = new int[] {
		22786,
		22787,
		22788
	};

	private static readonly NpcStringId[] CHEF_FSTRINGS = new NpcStringId[] {
		NpcStringId.I_BROUGHT_THE_FOOD,
		NpcStringId.COME_AND_EAT
	};

	private const int FIRE_EFFECT_BURN = 1;
	private const int FIRE_EFFECT_NONE = 2;

	private const int MAHUM_EFFECT_EAT = 1;
	private const int MAHUM_EFFECT_SLEEP = 2;
	private const int MAHUM_EFFECT_NONE = 3;

	/**
	 * Private constructor for the {@code SelMahumSquad} class.<br>
	 * This constructor initializes the script by registering all necessary event IDs.<br>
	 * It ensures that the AI correctly handles interactions for chefs and squad leaders.
	 */
	private SelMahumSquad()
	{
		addAttackId(CHEF);
		addAttackId(SQUAD_LEADERS);
		addEventReceivedId(CHEF, FIRE, STOVE);
		addEventReceivedId(SQUAD_LEADERS);
		addFactionCallId(SQUAD_LEADERS);
		addKillId(CHEF);
		addMoveFinishedId(SQUAD_LEADERS);
		addNodeArrivedId(CHEF);
		addSkillSeeId(STOVE);
		addSpawnId(CHEF, FIRE);
		addSpawnId(SQUAD_LEADERS);
		addSpellFinishedId(CHEF);
	}

	/**
	 * Handles specific script events for the Sel Mahum Training Ground.<br>
	 * This method processes logic for chef interactions, fire effects, and NPC behaviors.
	 * @param event The name of the event to be processed.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "chef_disable_reward":
			{
				npc.getVariables().set("REWARD_TIME_GONE", 1);
				break;
			}
			case "chef_heal_player":
			{
				healPlayer(npc, player);
				break;
			}
			case "chef_remove_invul":
			{
				if (npc.isMonster())
				{
					npc.setInvul(false);
					npc.getVariables().remove("INVUL_REMOVE_TIMER_STARTED");
					if ((player != null) && !player.isDead() && npc.isInSurroundingRegion(player))
					{
						addAttackDesire(npc, player);
					}
				}
				break;
			}
			case "chef_set_invul":
			{
				if (!npc.isDead())
				{
					npc.setInvul(true);
				}
				break;
			}
			case "fire":
			{
				startScriptTimer("fire", 30000 + getRandom(5000), npc);
				npc.setDisplayEffect(FIRE_EFFECT_NONE);

				if (getRandom(GameTimeTaskManager.getInstance().isNight() ? 2 : 4) < 1)
				{
					npc.setDisplayEffect(FIRE_EFFECT_BURN); // fire burns
					npc.broadcastEvent("SCE_CAMPFIRE_START", 600, null);
				}
				else
				{
					npc.setDisplayEffect(FIRE_EFFECT_NONE); // fire goes out
					npc.broadcastEvent("SCE_CAMPFIRE_END", 600, null);
				}
				break;
			}
			case "fire_arrived":
			{
				// myself.i_quest0 = 1;
				npc.setWalking();
				npc.setTarget(npc);

				if (!npc.isRandomWalkingEnabled())
				{
					npc.doCast(SkillData.getInstance().getSkill(6331, 1));
					npc.setDisplayEffect(MAHUM_EFFECT_SLEEP);
				}

				if (npc.getVariables().getInt("BUSY_STATE") == 1) // Eating
				{
					npc.doCast(SkillData.getInstance().getSkill(6332, 1));
					npc.setDisplayEffect(MAHUM_EFFECT_EAT);
				}

				startScriptTimer("remove_effects", 300000, npc);
				break;
			}
			case "notify_dinner":
			{
				npc.broadcastEvent("SCE_DINNER_EAT", 600, null);
				break;
			}
			case "remove_effects":
			{
				// myself.i_quest0 = 0;
				npc.setRunning();
				npc.setDisplayEffect(MAHUM_EFFECT_NONE);
				break;
			}
			case "reset_full_bottle_prize":
			{
				npc.getVariables().remove("FULL_BARREL_REWARDING_PLAYER");
				break;
			}
			case "return_from_fire":
			{
				if (npc.isMonster() && !npc.isDead())
				{
					npc.asMonster().returnHome();
				}
				break;
			}
		}
	}

	/**
	 * Handles logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * It manages quest timers and states for the chef NPC.<br>
	 * It also triggers specific motions for squad leaders.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt.
	 * @param isSummon Whether the attack was performed by a summon.
	 * @param skill The {@code Skill} used for the attack.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon, Skill skill)
	{
		int npcId = npc.getId();
		if ((npcId == CHEF) && (npc.getVariables().getInt("BUSY_STATE") == 0))
		{
			if (npc.getVariables().getInt("INVUL_REMOVE_TIMER_STARTED") == 0)
			{
				startScriptTimer("chef_remove_invul", 180000, npc, attacker);
				startScriptTimer("chef_disable_reward", 60000, npc);
				npc.getVariables().set("INVUL_REMOVE_TIMER_STARTED", 1);
			}

			startScriptTimer("chef_heal_player", 1000, npc, attacker);
			startScriptTimer("chef_set_invul", 60000, npc);
			npc.getVariables().set("BUSY_STATE", 1);
		}
		else if (ArrayUtil.contains(SQUAD_LEADERS, npcId))
		{
			handlePreAttackMotion(npc);
		}
	}

	/**
	 * Handles the logic when a faction call is received.<br>
	 * This method triggers specific behaviors for the {@code npc}.<br>
	 * It executes pre-attack motions before responding to the caller.
	 * @param npc The {@code Npc} receiving the call.
	 * @param caller The {@code Npc} who initiated the call.
	 * @param attacker The {@code Player} currently attacking.
	 * @param isSummon Whether the action was triggered by a summon.
	 */
	public override void onFactionCall(Npc npc, Npc caller, Player attacker, bool isSummon)
	{
		handlePreAttackMotion(npc);
	}

	/**
	 * Handles specific script events for the Sel Mahum training ground.<br>
	 * This method processes logic for dinner checks, campfire interactions, and soup failures.
	 * @param eventName The name of the event being triggered.
	 * @param sender The {@code Npc} that initiated the event.
	 * @param receiver The {@code Npc} that is receiving the event.
	 * @param reference The {@code WorldObject} associated with the event.
	 * @return The result of the superclass method call.
	 */
	public override string onEventReceived(string eventName, Npc sender, Npc receiver, WorldObject reference)
	{
		switch (eventName)
		{
			case "SCE_DINNER_CHECK":
			{
				if (receiver.getId() == FIRE)
				{
					receiver.setDisplayEffect(FIRE_EFFECT_BURN);
					Npc stove = addSpawn(STOVE, receiver.getX(), receiver.getY(), receiver.getZ() + 100, 0, false, 0);
					stove.setSummoner(receiver);
					startScriptTimer("notify_dinner", 2000, receiver); // @SCE_DINNER_EAT
					sender.broadcastSay(ChatType.NPC_GENERAL, CHEF_FSTRINGS[getRandom(2)], 1250);
				}
				break;
			}
			case "SCE_CAMPFIRE_START":
			{
				if (receiver.isRandomWalkingEnabled() && !receiver.isDead() && (receiver.getAI().getIntention() != Intention.ATTACK) && ArrayUtil.contains(SQUAD_LEADERS, receiver.getId()))
				{
					receiver.setRandomWalking(false); // Moving to fire - i_ai0 = 1
					receiver.setRunning();
					Location loc = sender.getPointInRange(100, 200);
					loc.setHeading(receiver.getHeading());
					receiver.stopMove(null);
					receiver.getVariables().set("DESTINATION_X", loc.getX());
					receiver.getVariables().set("DESTINATION_Y", loc.getY());
					receiver.getAI().setIntentionMoveTo(loc);
				}
				break;
			}
			case "SCE_CAMPFIRE_END":
			{
				int receiverId = receiver.getId();
				if ((receiverId == STOVE) && (receiver.getSummoner() == sender))
				{
					receiver.deleteMe();
				}
				else if ((receiver.getAI().getIntention() != Intention.ATTACK) && ArrayUtil.contains(SQUAD_LEADERS, receiverId))
				{
					receiver.setRandomWalking(true);
					receiver.getVariables().remove("BUSY_STATE");
					receiver.setRHandId(THS_WEAPON);
					startScriptTimer("return_from_fire", 3000, receiver);
				}
				break;
			}
			case "SCE_DINNER_EAT":
			{
				if (!receiver.isDead() && (receiver.getAI().getIntention() != Intention.ATTACK) && (receiver.getVariables().getInt("BUSY_STATE", 0) == 0) && ArrayUtil.contains(SQUAD_LEADERS, receiver.getId()))
				{
					if (!receiver.isRandomWalkingEnabled()) // i_ai0 == 1
					{
						receiver.setRHandId(THS_WEAPON);
					}

					receiver.setRandomWalking(false); // Moving to fire - i_ai0 = 1
					receiver.getVariables().set("BUSY_STATE", 1); // Eating - i_ai3 = 1
					receiver.setRunning();
					receiver.broadcastSay(ChatType.NPC_GENERAL, (getRandom(3) < 1) ? NpcStringId.LOOKS_DELICIOUS : NpcStringId.LET_S_GO_EAT);
					Location loc = sender.getPointInRange(100, 200);
					loc.setHeading(receiver.getHeading());
					receiver.stopMove(null);
					receiver.getVariables().set("DESTINATION_X", loc.getX());
					receiver.getVariables().set("DESTINATION_Y", loc.getY());
					receiver.getAI().setIntentionMoveTo(loc);
				}
				break;
			}
			case "SCE_SOUP_FAILURE":
			{
				if (ArrayUtil.contains(SQUAD_LEADERS, receiver.getId()))
				{
					receiver.getVariables().set("FULL_BARREL_REWARDING_PLAYER", reference.getObjectId()); // TODO: Use it in 289 quest
					startScriptTimer("reset_full_bottle_prize", 180000, receiver);
				}
				break;
			}
		}

		return base.onEventReceived(eventName, sender, receiver, reference);
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It handles item drops and cancels specific quest timers.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.isMonster() && (npc.getVariables().getInt("REWARD_TIME_GONE") == 0))
		{
			npc.asMonster().dropItem(killer, 15492, 1);
		}

		cancelScriptTimer("chef_remove_invul", npc);
		cancelScriptTimer("chef_disable_reward", npc);
		cancelScriptTimer("chef_heal_player", npc);
		cancelScriptTimer("chef_set_invul", npc);
	}

	/**
	 * This method is called when an {@code Npc} finishes moving.<br>
	 * It checks if the {@code Npc} has reached its destination coordinates.<br>
	 * If it has arrived, it updates the weapon ID and starts a quest timer.
	 * @param npc The {@code Npc} that finished its movement.
	 */
	public override void onMoveFinished(Npc npc)
	{
		// NPC moves to fire
		if (!npc.isRandomWalkingEnabled() && (npc.getX() == npc.getVariables().getInt("DESTINATION_X")) && (npc.getY() == npc.getVariables().getInt("DESTINATION_Y")))
		{
			npc.setRHandId(OHS_WEAPON);
			startScriptTimer("fire_arrived", 3000, npc);
		}
	}

	/**
	 * This method is called when an {@code Npc} reaches a specific node.<br>
	 * It broadcasts the {@code SCE_DINNER_CHECK} event to nearby entities.<br>
	 * The broadcast has a delay of {@code 300} milliseconds.
	 * @param npc The {@code Npc} that arrived at the node.
	 */
	public override void onNodeArrived(Npc npc)
	{
		npc.broadcastEvent("SCE_DINNER_CHECK", 300, null);
	}

	/**
	 * Handles logic when an {@code Npc} sees a skill being cast.<br>
	 * This method checks for specific interactions between skills and objects.<br>
	 * It triggers special effects or events based on the skill used.
	 * @param npc The {@code Npc} that observes the action.
	 * @param caster The {@code Player} who is casting the skill.
	 * @param skill The {@code Skill} being cast by the player.
	 * @param targets A list of {@code WorldObject} entities targeted by the skill.
	 * @param isSummon Whether the skill is a summon spell.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if ((npc.getId() == STOVE) && (skill.getId() == 9075) && targets.contains(npc))
		{
			npc.doCast(SkillData.getInstance().getSkill(6688, 1));
			npc.broadcastEvent("SCE_SOUP_FAILURE", 600, caster);
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It initializes specific behaviors based on the NPC ID.<br>
	 * It handles invulnerability, quest timers, and display effects.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		int npcId = npc.getId();
		if (npcId == CHEF)
		{
			npc.setInvul(false);
		}
		else if (npcId == FIRE)
		{
			startScriptTimer("fire", 1000, npc);
		}
		else if (ArrayUtil.contains(SQUAD_LEADERS, npcId))
		{
			npc.setDisplayEffect(3);
			npc.setRandomWalking(true);
		}
	}

	/**
	 * This method is called when a spell finishes casting.<br>
	 * It checks if the {@code Skill} ID is equal to {@code 6330}.<br>
	 * If it matches, it triggers a healing effect on the player.
	 * @param npc The {@code Npc} that cast the spell.
	 * @param player The {@code Player} who received the spell.
	 * @param skill The {@code Skill} object used for the spell.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if ((skill != null) && (skill.getId() == 6330))
		{
			healPlayer(npc, player);
		}
	}

	/**
	 * This method handles the healing logic for a {@code Player}.<br>
	 * It checks if the {@code Player} is alive and not null.<br>
	 * The {@code Npc} will cast a specific skill if it is currently attacking or casting.<br>
	 * If conditions are not met, it resets the {@code Npc} state to walking.
	 * @param npc The {@code Npc} performing the action.
	 * @param player The {@code Player} receiving the heal.
	 */
	private void healPlayer(Npc npc, Player player)
	{
		if ((player != null) && !player.isDead() && (npc.getVariables().getInt("INVUL_REMOVE_TIMER_STARTED") != 1) && ((npc.getAI().getIntention() == Intention.ATTACK) || (npc.getAI().getIntention() == Intention.CAST)))
		{
			npc.setTarget(player);
			npc.doCast(SkillData.getInstance().getSkill(6330, 1));
		}
		else
		{
			cancelScriptTimer("chef_set_invul", npc);
			npc.getVariables().remove("BUSY_STATE");
			npc.getVariables().remove("INVUL_REMOVE_TIMER_STARTED");
			npc.setWalking();
		}
	}

	/**
	 * Handles the state changes for an {@code Npc} before it is attacked.<br>
	 * This method resets quest timers and removes specific variables from the target.<br>
	 * It also enables random walking and updates the display effect to {@code MAHUM_EFFECT_NONE}.<br>
	 * If the target holds a specific weapon, it swaps it for another one.
	 * @param attacked The {@code Npc} being targeted by an attack.
	 */
	private void handlePreAttackMotion(Npc attacked)
	{
		cancelScriptTimer("remove_effects", attacked);
		attacked.getVariables().remove("BUSY_STATE");
		attacked.setRandomWalking(true);
		attacked.setDisplayEffect(MAHUM_EFFECT_NONE);
		if (attacked.getRightHandItem() == OHS_WEAPON)
		{
			attacked.setRHandId(THS_WEAPON);
		}

		// TODO: Check about i_quest0
	}

	/**
	 * This is the main entry point for the {@code SelMahumSquad} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
