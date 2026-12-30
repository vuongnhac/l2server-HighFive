#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code ScarletVanHalisha} boss.<br>
 * It handles the specific combat logic and skill sequences used by this entity during encounters.
 * @author Micr0, Zerox, Mobius
 */
internal class ScarletVanHalisha : WorldScript
{
	// NPCs
	private const int HALISHA2 = 29046;
	private const int HALISHA3 = 29047;

	// Skills
	private const int FRINTEZZA_DAEMON_ATTACK = 5014;
	private const int FRINTEZZA_DAEMON_CHARGE = 5015;
	private const int YOKE_OF_SCARLET = 5016;
	private const int FRINTEZZA_DAEMON_MORPH = 5018;
	private const int FRINTEZZA_DAEMON_FIELD = 5019;

	// Misc
	private const int RANGED_SKILL_MIN_COOLTIME = 60000; // 1 minute
	/// <summary>Choice of one Halisha. Java keeps it in the script, so two tombs at once would share a target.</summary>
	private sealed class Mind
	{
		public Creature _target;
		public Skill _skill;
		public long _lastRangedSkillTime;
	}

	private readonly System.Runtime.CompilerServices.ConditionalWeakTable<Npc, Mind> _minds = new();

	/**
	 * Initializes the {@code ScarletVanHalisha} script.<br>
	 * Registers specific attack and kill IDs for the boss.<br>
	 * Sets up event listeners for spell completion.
	 */
	public ScarletVanHalisha()
	{
		addAttackId(HALISHA2, HALISHA3);
		addKillId(HALISHA2, HALISHA3);
		addSpellFinishedId(HALISHA2, HALISHA3);
		addAttackId(HALISHA2, HALISHA3);
		addKillId(HALISHA2, HALISHA3);
		addSpellFinishedId(HALISHA2, HALISHA3);
	}

	/**
	 * Handles specific events for the {@code ScarletVanHalisha} boss.<br>
	 * It processes logic for attacking and selecting random targets.
	 * @param event The name of the timer event to process.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "ATTACK":
			{
				if (npc != null)
				{
					getSkillAI(npc);
				}
				break;
			}
			case "RANDOM_TARGET":
			{
				_minds.GetOrCreateValue(npc)._target = getRandomTarget(npc, null);
				break;
			}
		}
	}

	/**
	 * This method is called when a spell cast by an {@code Npc} has finished.<br>
	 * It triggers the next set of AI actions for the boss.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who was targeted or involved.
	 * @param skill The {@code Skill} that was just completed.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		getSkillAI(npc);
	}

	/**
	 * Handles the logic triggered when an {@code Npc} is attacked.<br>
	 * This method starts specific timers for target selection and attack actions.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		startScriptTimer("RANDOM_TARGET", 5000, npc, true);
		startScriptTimer("ATTACK", 500, npc, true);
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It cancels specific quest timers for the boss.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who performed the kill.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		cancelScriptTimers("ATTACK");
		cancelScriptTimers("RANDOM_TARGET");
	}

	/**
	 * Selects a random skill for the NPC based on its unique ID.<br>
	 * It uses weighted probabilities to determine which attack to perform.
	 * @param npc The {@code Npc} instance used to check the current ID.
	 * @return The selected {@code Skill} object.
	 */
	private Skill getRndSkills(Npc npc)
	{
		switch (npc.getId())
		{
			case HALISHA2:
			{
				if (getRandom(100) < 10)
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_CHARGE, 2);
				}
				else if (getRandom(100) < 10)
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_CHARGE, 5);
				}
				else if (getRandom(100) < 2)
				{
					return SkillData.getInstance().getSkill(YOKE_OF_SCARLET, 1);
				}
				else
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_ATTACK, 2);
				}
			}
			case HALISHA3:
			{
				if (getRandom(100) < 10)
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_CHARGE, 3);
				}
				else if (getRandom(100) < 10)
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_CHARGE, 6);
				}
				else if (getRandom(100) < 10)
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_CHARGE, 2);
				}
				else if (((_minds.GetOrCreateValue(npc)._lastRangedSkillTime + RANGED_SKILL_MIN_COOLTIME) < JSystem.currentTimeMillis()) && (getRandom(100) < 10))
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_FIELD, 1);
				}
				else if (((_minds.GetOrCreateValue(npc)._lastRangedSkillTime + RANGED_SKILL_MIN_COOLTIME) < JSystem.currentTimeMillis()) && (getRandom(100) < 10))
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_MORPH, 1);
				}
				else if (getRandom(100) < 2)
				{
					return SkillData.getInstance().getSkill(YOKE_OF_SCARLET, 1);
				}
				else
				{
					return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_ATTACK, 3);
				}
			}
		}

		return SkillData.getInstance().getSkill(FRINTEZZA_DAEMON_ATTACK, 1);
	}

	/**
	 * Updates the AI behavior for a specific {@code Npc}.<br>
	 * This method determines if the NPC should cast a skill or move toward a target.<br>
	 * It checks for invulnerability, casting status, and range requirements.
	 * @param npc The {@code Npc} instance to update.
	 */
	private void getSkillAI(Npc npc)
	{
		if (npc.isInvul() || npc.isCastingNow())
		{
			return;
		}

		if ((getRandom(100) < 30) || (_minds.GetOrCreateValue(npc)._target == null) || _minds.GetOrCreateValue(npc)._target.isDead())
		{
			_minds.GetOrCreateValue(npc)._skill = getRndSkills(npc);
			_minds.GetOrCreateValue(npc)._target = getRandomTarget(npc, _minds.GetOrCreateValue(npc)._skill);
		}

		Skill skill = _minds.GetOrCreateValue(npc)._skill;
		if (skill == null)
		{
			skill = getRndSkills(npc);
		}

		if (npc.isPhysicalMuted())
		{
			return;
		}

		Creature target = _minds.GetOrCreateValue(npc)._target;
		if ((target == null) || target.isDead())
		{
			// npc.setCastingNow(false);
			return;
		}

		if (LocationUtil.checkIfInRange(skill.getCastRange(), npc, target, true))
		{
			npc.getAI().setIntentionIdle();
			npc.setTarget(target);
			// npc.setCastingNow(true);
			_minds.GetOrCreateValue(npc)._target = null;
			npc.doCast(skill);
		}
		else
		{
			npc.getAI().setIntentionFollow(target);
			npc.getAI().setIntentionAttack(target);
			// npc.setCastingNow(false);
		}
	}

	/**
	 * Finds a random valid target for an {@code Npc} to use a specific {@code Skill}.<br>
	 * It filters out invisible players and those outside the visible range.<br>
	 * The method also checks if the player is within the required distance for the chosen skill.
	 * @param npc The {@code Npc} performing the action.
	 * @param skill The {@code Skill} being used to determine the target range.
	 * @return A random {@code Creature} from the list of valid targets or {@code null}.
	 */
	private Creature getRandomTarget(Npc npc, Skill skill)
	{
		List<Creature> result = new();
		foreach (Player obj in Each(npc.getWorldInstance().getAllowed()))
		{
			if (obj.isPlayer() && obj.asPlayer().isInvisible())
			{
				continue;
			}

			int npcZ = npc.getZ();
			if (((obj.getZ() < (npcZ - 100)) && (obj.getZ() > (npcZ + 100))) || !GeoEngine.getInstance().canSeeTarget(obj, npc))
			{
				continue;
			}

			int skillRange = 150;
			if (skill != null)
			{
				switch (skill.getId())
				{
					case FRINTEZZA_DAEMON_ATTACK:
					{
						skillRange = 150;
						break;
					}
					case FRINTEZZA_DAEMON_CHARGE:
					{
						skillRange = 400;
						break;
					}
					case YOKE_OF_SCARLET:
					{
						skillRange = 200;
						break;
					}
					case FRINTEZZA_DAEMON_MORPH:
					case FRINTEZZA_DAEMON_FIELD:
					{
						_minds.GetOrCreateValue(npc)._lastRangedSkillTime = JSystem.currentTimeMillis();
						skillRange = 550;
						break;
					}
				}

				if (LocationUtil.checkIfInRange(skillRange, npc, obj, true) && !obj.asCreature().isDead())
				{
					result.add(obj);
				}
			}
		}

		return getRandomEntry(result);
	}

	/**
	 * This is the entry point for the {@code ScarletVanHalisha} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the application.
	 */

}
