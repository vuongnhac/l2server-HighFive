#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the Monastery of Silence area.<br>
 * This {@code MonasteryOfSilence} class manages specific behaviors and scripts for NPCs within this zone.
 * @author Kerberos, nonom
 */
internal class MonasteryOfSilence : WorldScript
{
	// NPCs
	private const int CAPTAIN = 18910; // Solina Knight Captain
	private const int KNIGHT = 18909; // Solina Knights
	private const int SCARECROW = 18912; // Scarecrow
	private const int GUIDE = 22789; // Guide Solina
	private const int SEEKER = 22790; // Seeker Solina
	private const int SAVIOR = 22791; // Savior Solina
	private const int ASCETIC = 22793; // Ascetic Solina
	private static readonly int[] DIVINITY_CLAN = new int[] {
		22794, // Divinity Judge
		22795, // Divinity Manager
	};

	// Skills
	private static readonly SkillHolder ORDEAL_STRIKE = new SkillHolder(6303, 1); // Trial of the Coup
	private static readonly SkillHolder LEADER_STRIKE = new SkillHolder(6304, 1); // Shock
	private static readonly SkillHolder SAVER_STRIKE = new SkillHolder(6305, 1); // Sacred Gnosis
	private static readonly SkillHolder SAVER_BLEED = new SkillHolder(6306, 1); // Solina Strike
	private static readonly SkillHolder LEARNING_MAGIC = new SkillHolder(6308, 1); // Opus of the Wave
	private static readonly SkillHolder STUDENT_CANCEL = new SkillHolder(6310, 1); // Loss of Quest
	private static readonly SkillHolder WARRIOR_THRUSTING = new SkillHolder(6311, 1); // Solina Thrust
	private static readonly SkillHolder KNIGHT_BLESS = new SkillHolder(6313, 1); // Solina Bless

	// Misc
	private static readonly NpcStringId[] DIVINITY_MSG = new NpcStringId[] {
		NpcStringId.S1_WHY_WOULD_YOU_CHOOSE_THE_PATH_OF_DARKNESS,
		NpcStringId.S1_HOW_DARE_YOU_DEFY_THE_WILL_OF_EINHASAD
	};
	private static readonly NpcStringId[] SOLINA_KNIGHTS_MSG = new NpcStringId[] {
		NpcStringId.PUNISH_ALL_THOSE_WHO_TREAD_FOOTSTEPS_IN_THIS_PLACE,
		NpcStringId.WE_ARE_THE_SWORD_OF_TRUTH_THE_SWORD_OF_SOLINA,
		NpcStringId.WE_RAISE_OUR_BLADES_FOR_THE_GLORY_OF_SOLINA
	};

	/**
	 * Private constructor for the {@code MonasteryOfSilence} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private MonasteryOfSilence()
	{
		addSkillSeeId(DIVINITY_CLAN);
		addAttackId(KNIGHT, CAPTAIN, GUIDE, SEEKER, ASCETIC);
		addNpcHateId(GUIDE, SEEKER, SAVIOR, ASCETIC);
		addAggroRangeEnterId(GUIDE, SEEKER, SAVIOR, ASCETIC);
		addSpawnId(SCARECROW);
	}

	/**
	 * Handles specific events for the Monastery of Silence script.<br>
	 * Processes logic for training, casting skills, and timers.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance involved in the event.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		switch (@event)
		{
			case "TRAINING":
			{
				World.forEachVisibleObjectInRange<Npc>(npc, 400, character => {
					if ((getRandom(100) < 30) && !character.isDead() && !character.isInCombat())
					{
						int characterId = character.getId();
						if ((characterId == CAPTAIN) && (getRandom(100) < 10) && npc.isScriptValue(0))
						{
							character.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(SOLINA_KNIGHTS_MSG));
							character.setScriptValue(1);
							startScriptTimer("TIMER", 10000, character);
						}
						else if (characterId == KNIGHT)
						{
							character.setRunning();
							character.asAttackable().addDamageHate(npc, 0, 100);
							character.getAI().setIntentionAttack(npc);
						}
					}
				});
				break;
			}
			case "DO_CAST":
			{
				if ((npc != null) && (player != null) && (getRandom(100) < 3))
				{
					Skill skill = STUDENT_CANCEL.getSkill();
					if (SkillCaster.checkUseConditions(npc, skill))
					{
						npc.setTarget(player);
						npc.doCast(skill);
					}

					npc.setScriptValue(0);
				}
				break;
			}
			case "TIMER":
			{
				if (npc != null)
				{
					npc.setScriptValue(0);
				}
				break;
			}
		}
	}

	/**
	 * Handles special behaviors when an {@code Npc} attacks a {@code Player}.<br>
	 * This method triggers specific skills and actions based on the NPC type.
	 * @param npc The {@code Npc} performing the attack.
	 * @param player The {@code Player} being attacked.
	 * @param damage The amount of damage dealt during the attack.
	 * @param isSummon Indicates if the attacker is a summon.
	 */
	public override void onAttack(Npc npc, Player player, int damage, bool isSummon)
	{
		Npc mob = npc.asAttackable();

		switch (npc.getId())
		{
			case KNIGHT:
			{
				if ((getRandom(100) < 10) && (mob.getMostHated() == player) && SkillCaster.checkUseConditions(mob, WARRIOR_THRUSTING.getSkill()))
				{
					npc.setTarget(player);
					npc.doCast(WARRIOR_THRUSTING.getSkill());
				}
				break;
			}
			case CAPTAIN:
			{
				if ((getRandom(100) < 20) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.5)) && npc.isScriptValue(0))
				{
					if (SkillCaster.checkUseConditions(npc, KNIGHT_BLESS.getSkill()))
					{
						npc.setTarget(npc);
						npc.doCast(KNIGHT_BLESS.getSkill());
					}

					npc.setScriptValue(1);
					npc.broadcastSay(ChatType.GENERAL, NpcStringId.FOR_THE_GLORY_OF_SOLINA);
					addAttackDesire(addSpawn(KNIGHT, npc), player);
				}
				break;
			}
			case GUIDE:
			{
				if ((getRandom(100) < 3) && (mob.getMostHated() == player) && SkillCaster.checkUseConditions(npc, ORDEAL_STRIKE.getSkill()))
				{
					npc.setTarget(player);
					npc.doCast(ORDEAL_STRIKE.getSkill());
				}
				break;
			}
			case SEEKER:
			{
				if ((getRandom(100) < 33) && (mob.getMostHated() == player) && SkillCaster.checkUseConditions(npc, SAVER_STRIKE.getSkill()))
				{
					npc.setTarget(npc);
					npc.doCast(SAVER_STRIKE.getSkill());
				}
				break;
			}
			case ASCETIC:
			{
				if ((mob.getMostHated() == player) && npc.isScriptValue(0))
				{
					npc.setScriptValue(1);
					startScriptTimer("DO_CAST", 20000, npc, player);
				}
				break;
			}
		}
	}

	/**
	 * Determines if an {@code Attackable} mob should target a {@code Player}.<br>
	 * This check returns {@code true} only if the player is currently holding a weapon.
	 * @param mob The {@code Attackable} entity that might become hostile.
	 * @param player The {@code Player} being checked for hostility.
	 * @param isSummon Indicates if the action involves a summon.
	 * @return {@code true} if the player has an active weapon, otherwise {@code false}.
	 */
	public override bool onNpcHate(Npc mob, Player player, bool isSummon)
	{
		return player.getActiveWeaponInstance() != null;
	}

	/**
	 * Handles logic when a {@code Player} enters the aggro range of an {@code Npc}.<br>
	 * This method checks if the player is using a weapon and triggers specific skills.<br>
	 * It also handles dialogue for unauthorized weapons and updates attack desires.
	 * @param npc The {@code Npc} that has detected the player.
	 * @param player The {@code Player} who entered the aggro range.
	 * @param isSummon Indicates if the action involves a summon.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (player.getActiveWeaponInstance() != null)
		{
			SkillHolder skill = null;
			switch (npc.getId())
			{
				case GUIDE:
				{
					if (getRandom(100) < 3)
					{
						skill = LEADER_STRIKE;
					}
					break;
				}
				case SEEKER:
				{
					skill = SAVER_BLEED;
					break;
				}
				case SAVIOR:
				{
					skill = LEARNING_MAGIC;
					break;
				}
				case ASCETIC:
				{
					if (getRandom(100) < 3)
					{
						skill = STUDENT_CANCEL;
					}

					if (npc.isScriptValue(0))
					{
						npc.setScriptValue(1);
						startScriptTimer("DO_CAST", 20000, npc, player);
					}
					break;
				}
			}

			if ((skill != null) && SkillCaster.checkUseConditions(npc, skill.getSkill()))
			{
				npc.setTarget(player);
				npc.doCast(skill.getSkill());
			}

			if (!npc.isInCombat())
			{
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.YOU_CANNOT_CARRY_A_WEAPON_WITHOUT_AUTHORIZATION);
			}

			addAttackDesire(npc, player);
		}
	}

	/**
	 * Handles the logic when an {@code Npc} sees a skill used by a {@code Player}.<br>
	 * This method checks if specific mobs are targeted by aggression skills.<br>
	 * If triggered, the {@code Npc} will speak and attack the {@code caster}.
	 * @param npc The {@code Npc} that is reacting to the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} object being used.
	 * @param targets A list of {@code WorldObject} items targeted by the skill.
	 * @param isSummon A boolean indicating if the skill was cast on a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (skill.hasEffectType(EffectType.AGGRESSION) && (!targets.isEmpty()))
		{
			foreach (WorldObject obj in Each(targets))
			{
				if (obj.equals(npc))
				{
					npc.broadcastSay(ChatType.NPC_GENERAL, getRandomEntry(DIVINITY_MSG), caster.getName());
					addAttackDesire(npc, caster);
					break;
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} spawns.<br>
	 * It sets the NPC to be invincible and disables its core AI.<br>
	 * It also manages the quest timers for the entity.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setInvul(true);
		npc.disableCoreAI(true);
		startScriptTimer("TRAINING", 30000, npc, true);
	}

	/**
	 * This is the entry point for the {@code MonasteryOfSilence} class.<br>
	 * It initializes a new instance of the script to start the AI logic.
	 * @param args Command line arguments passed to the program.
	 */

}
