#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the phantom of Etis van Etina.<br>
 * It serves as a boss decoy within the Seven Signs SSQ2 content.<br>
 * The {@code EtisVanEtinaPhantom} script manages the entity's behavior and actions.
 * @author Altur
 */
internal class EtisVanEtinaPhantom : WorldScript
{
	// NPCs
	private const int PHANTOM_REAL = 18950;
	private const int PHANTOM_FAKE = 18951;
	// Skills
	private static readonly SkillHolder PETRIFY = new SkillHolder(6735, 1);
	private static readonly SkillHolder DF_SELF_DESTRUCTION = new SkillHolder(6708, 1);
	private const int SELF_DESTRUCTION_DR_ID = 6707;
	private const int SELF_DESTRUCTION_DF_ID = 6708;
	// Events
	private const string EVT_PHANTOM_REAL_DEAD = "ETIS_PHANTOM_REAL_DEAD";
	private const string EVT_BOSS_DEAD = "ETIS_BOSS_DEAD";
	// Timers
	private const string CAST_PETRIFY = "CAST_PETRIFY";
	private const string DELAYED_ATTACK = "DELAYED_ATTACK";
	private const string DF_THINK = "DF_THINK";
	// Misc
	private const int BROADCAST_RADIUS = 5000;
	private const int PETRIFY_DELAY = 1000;
	private const int PETRIFY_DURATION = 5000;
	private const int POST_PETRIFY_BUFFER = 500;
	private const int DF_THINK_INTERVAL = 500;
	private const int DF_BLAST_RANGE = 100;
	private const int TARGET_SCAN_RANGE = 1500;

	/**
	 * Private constructor for the {@code EtisVanEtinaPhantom} class.<br>
	 * This constructor initializes the required IDs for spawning and events.
	 */
	private EtisVanEtinaPhantom()
	{
		addSpawnId(PHANTOM_REAL, PHANTOM_FAKE);
		addKillId(PHANTOM_REAL);
		addEventReceivedId(PHANTOM_REAL, PHANTOM_FAKE);
		addSpellFinishedId(PHANTOM_REAL, PHANTOM_FAKE);
	}

	/**
	 * Handles specific logic for events triggered by the phantom AI.<br>
	 * It processes skills like petrify and self-destruction based on the event type.<br>
	 * This method ensures the {@code Npc} reacts correctly to game triggers.
	 * @param event The name of the event being triggered.
	 * @param npc The {@code Npc} instance that is triggering the event.
	 * @param player The {@code Player} involved in the interaction.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc == null) || npc.isDead())
		{
			return;
		}

		if (@event.equals(CAST_PETRIFY))
		{
			if (!npc.isCastingNow())
			{
				npc.doCast(PETRIFY.getSkill());
			}
		}
		else if (@event.equals(DELAYED_ATTACK))
		{
			Creature mostHated = npc.asAttackable().getMostHated();
			if ((mostHated != null) && !mostHated.isDead())
			{
				npc.setRunning();
				npc.getAI().setIntentionAttack(mostHated);
			}
		}
		else if (@event.equals(DF_THINK) && (npc.getId() == PHANTOM_FAKE))
		{
			WorldObject currentTarget = npc.getTarget();
			Player nearestPlayer = null;
			if ((currentTarget != null) && currentTarget.isPlayer() && !currentTarget.asPlayer().isDead())
			{
				nearestPlayer = currentTarget.asPlayer();
			}
			else
			{
				Player[] found = new Player[1];
				World.forEachVisibleObjectInRange<Player>(npc, DF_BLAST_RANGE, p => {
					if ((found[0] == null) && !p.isDead() && !p.isInvisible())
					{
						found[0] = p;
					}
				});
				nearestPlayer = found[0];

				if (nearestPlayer != null)
				{
					npc.setTarget(nearestPlayer);
				}
			}

			if ((nearestPlayer != null) && (npc.calculateDistance3D(nearestPlayer) <= DF_BLAST_RANGE) && !npc.isCastingNow())
			{
				npc.doCast(DF_SELF_DESTRUCTION.getSkill());
			}

			startScriptTimer(DF_THINK, DF_THINK_INTERVAL, npc);
		}
	}

	/**
	 * This method is called when a spell finishes casting.<br>
	 * It checks if the {@code Skill} used was a self-destruction skill.<br>
	 * If it was, the {@code Npc} will be killed.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who triggered the action.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if ((npc == null) || npc.isDead() || (skill == null))
		{
			return;
		}

		int skillId = skill.getId();
		if ((skillId == SELF_DESTRUCTION_DR_ID) || (skillId == SELF_DESTRUCTION_DF_ID))
		{
			npc.doDie(null);
		}
	}

	/**
	 * Handles specific events received by an {@code Npc}.<br>
	 * This method removes the receiver if certain death events occur.
	 * @param eventName The name of the event being triggered.
	 * @param sender The {@code Npc} that sent the event.
	 * @param receiver The {@code Npc} receiving the event.
	 * @param reference The {@code WorldObject} associated with the event.
	 * @return The result of the superclass method call.
	 */
	public override string onEventReceived(string eventName, Npc sender, Npc receiver, WorldObject reference)
	{
		if ((receiver == null) || receiver.isDead())
		{
			return base.onEventReceived(eventName, sender, receiver, reference);
		}

		if (eventName.equals(EVT_BOSS_DEAD))
		{
			receiver.deleteMe();
		}
		else if (eventName.equals(EVT_PHANTOM_REAL_DEAD) && (receiver.getId() == PHANTOM_FAKE))
		{
			receiver.deleteMe();
		}

		return base.onEventReceived(eventName, sender, receiver, reference);
	}

	/**
	 * This method is called when the {@code Npc} first spawns.<br>
	 * It initializes the target for the NPC based on variables or nearby players.<br>
	 * It also starts several quest timers to manage combat behavior.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		Player[] target = new Player[1];
		int targetId = npc.getVariables().getInt("etisTargetId", 0);
		if (targetId > 0)
		{
			Player p = World.getPlayer(targetId);
			if ((p != null) && !p.isDead())
			{
				target[0] = p;
			}
		}

		if (target[0] == null)
		{
			World.forEachVisibleObjectInRange<Player>(npc, TARGET_SCAN_RANGE, p => {
				if ((target[0] == null) && !p.isDead() && !p.isInvisible())
				{
					target[0] = p;
				}
			});
		}

		if (target[0] != null)
		{
			npc.asAttackable().addDamageHate(target[0], 0, 999);
			npc.setTarget(target[0]);
		}

		startScriptTimer(CAST_PETRIFY, PETRIFY_DELAY, npc);
		startScriptTimer(DELAYED_ATTACK, PETRIFY_DELAY + PETRIFY_DURATION + POST_PETRIFY_BUFFER, npc);
		if (npc.getId() == PHANTOM_FAKE)
		{
			startScriptTimer(DF_THINK, PETRIFY_DELAY + PETRIFY_DURATION + POST_PETRIFY_BUFFER + DF_THINK_INTERVAL, npc);
		}
	}

	/**
	 * Handles logic when an {@code Npc} is killed.<br>
	 * This method checks if the dead entity is a real phantom.<br>
	 * If it is, it broadcasts a specific death event.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon Whether the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.getId() == PHANTOM_REAL)
		{
			npc.broadcastEvent(EVT_PHANTOM_REAL_DEAD, BROADCAST_RADIUS, null);
		}
	}

	/**
	 * This is the main entry point for the {@code EtisVanEtinaPhantom} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments.
	 */

}
