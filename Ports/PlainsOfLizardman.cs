#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for NPCs in the {@code PlainsOfLizardman} area.<br>
 * It handles specific logic and interactions for entities within this region.
 * @author Gnacik, malyelfik
 */
internal class PlainsOfLizardman : WorldScript
{
	// NPCs
	private const int INVISIBLE_NPC = 18919;
	private const int TANTA_GUARD = 18862;
	private const int FANTASY_MUSHROOM = 18864;
	private const int STICKY_MUSHROOM = 18865;
	private const int RAINBOW_FROG = 18866;
	private const int ENERGY_PLANT = 18868;
	private const int TANTA_SCOUT = 22768;
	private const int TANTA_MAGICIAN = 22773;
	private const int TANTA_SUMMONER = 22774;
	private static readonly int[] TANTA_LIZARDMEN = new int[] {
		22768, // Tanta Lizardman Scout
		22769, // Tanta Lizardman Warrior
		22770, // Tanta Lizardman Soldier
		22771, // Tanta Lizardman Berserker
		22772, // Tanta Lizardman Archer
		22773, // Tanta Lizardman Magician
		22774, // Tanta Lizardman Summoner
	};

	// Skills
	private static readonly SkillHolder STUN_EFFECT = new SkillHolder(6622, 1);
	private static readonly SkillHolder DEMOTIVATION_HEX = new SkillHolder(6425, 1);
	private static readonly SkillHolder FANTASY_MUSHROOM_SKILL = new SkillHolder(6427, 1);
	private static readonly SkillHolder RAINBOW_FROG_SKILL = new SkillHolder(6429, 1);
	private static readonly SkillHolder STICKY_MUSHROOM_SKILL = new SkillHolder(6428, 1);
	private static readonly SkillHolder ENERGY_PLANT_SKILL = new SkillHolder(6430, 1);

	// Misc
	private const double HP_PERCENTAGE = 0.60;

	// Buffs
	private static readonly SkillHolder[] BUFFS = new SkillHolder[] {
		new SkillHolder(6625, 1), // Energy of Life
		new SkillHolder(6626, 2), // Energy of Life's Power
		new SkillHolder(6627, 3), // Energy of Life's Highest Power
		new SkillHolder(6628, 1), // Energy of Mana
		new SkillHolder(6629, 2), // Energy of Mana's Power
		new SkillHolder(6630, 3), // Energy of Mana's Highest Power
		new SkillHolder(6631, 1), // Energy of Power
		new SkillHolder(6633, 1), // Energy of Attack Speed
		new SkillHolder(6635, 1), // Energy of Crt Rate
		new SkillHolder(6636, 1), // Energy of Moving Speed
		new SkillHolder(6638, 1), // Aura of Mystery
		new SkillHolder(6639, 1), // Bane of Auras - Damage
		new SkillHolder(6640, 1), // Energizing Aura
		new SkillHolder(6674, 1), // Energy of Range Increment
	};

	// Misc
	// @formatter:off
	private static readonly int[] BUFF_LIST = new int[] {
		6, 7, 8, 11, 13
	};
	// @formatter:on

	/**
	 * Private constructor for the {@code PlainsOfLizardman} class.<br>
	 * This constructor initializes the attack and kill IDs for the area.<br>
	 * It registers specific NPCs that can be attacked or killed.
	 */
	private PlainsOfLizardman()
	{
		addAttackId(FANTASY_MUSHROOM, RAINBOW_FROG, STICKY_MUSHROOM, ENERGY_PLANT, TANTA_SUMMONER);
		addKillId(TANTA_LIZARDMEN);
	}

	/**
	 * Handles specific events for the Plains of Lizardman area.<br>
	 * This method processes logic when a {@code fantasy_mushroom} event occurs.<br>
	 * It triggers skills and updates targets based on nearby objects.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equals("fantasy_mushroom") && (npc != null) && (player != null))
		{
			npc.doCast(FANTASY_MUSHROOM_SKILL.getSkill());
			World.forEachVisibleObjectInRange<Npc>(npc, Kind.Attackable, 200, monster => {
				npc.setTarget(monster);
				npc.doCast(STUN_EFFECT.getSkill());
				addAttackDesire(monster, player);
			});
			npc.doDie(player);
		}
	}

	/**
	 * Handles special logic when an {@code Npc} is attacked by a {@code Player}.<br>
	 * This method triggers specific skills or behaviors based on the NPC type.
	 * @param npc The {@code Npc} being attacked.
	 * @param attacker The {@code Player} performing the attack.
	 * @param damage The amount of damage dealt to the {@code Npc}.
	 * @param isSummon Whether the attack was performed by a summoned unit.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		switch (npc.getId())
		{
			case TANTA_SUMMONER:
			{
				if ((npc.getCurrentHp() < (npc.getMaxHp() * HP_PERCENTAGE)) && npc.isScriptValue(0))
				{
					npc.setScriptValue(1);
					npc.doCast(DEMOTIVATION_HEX.getSkill());
					int x = npc.getX();
					int y = npc.getY();
					int z = npc.getZ();
					addAttackDesire(addSpawn(TANTA_SCOUT, x, y, z, 0, false, 0, false), attacker);
					addAttackDesire(addSpawn(TANTA_SCOUT, x, y, z, 0, false, 0, false), attacker);
				}
				break;
			}
			case RAINBOW_FROG:
			{
				castSkill(npc, attacker, RAINBOW_FROG_SKILL);
				break;
			}
			case ENERGY_PLANT:
			{
				castSkill(npc, attacker, ENERGY_PLANT_SKILL);
				break;
			}
			case STICKY_MUSHROOM:
			{
				castSkill(npc, attacker, STICKY_MUSHROOM_SKILL);
				break;
			}
			case FANTASY_MUSHROOM:
			{
				if (npc.isScriptValue(0))
				{
					npc.setScriptValue(1);
					npc.setInvul(true);
					World.forEachVisibleObjectInRange<Npc>(npc, Kind.Attackable, 1000, monster => {
						int monsterId = monster.getId();
						if ((monsterId == TANTA_MAGICIAN) || (monsterId == TANTA_SCOUT))
						{
							monster.setRunning();
							monster.getAI().setIntentionMoveTo(new Location(npc.getX(), npc.getY(), npc.getZ()));
						}
					});
					startScriptTimer("fantasy_mushroom", 4000, npc, attacker);
				}
				break;
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed by a {@code Player}.<br>
	 * It handles special logic such as spawning new entities or applying effects.
	 * @param npc The {@code Npc} that was defeated.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		// Tanta Guard
		if (getRandom(1000) == 0)
		{
			addAttackDesire(addSpawn(TANTA_GUARD, npc), killer);
		}

		// Invisible buff npc
		int random = getRandom(100);
		Npc buffer = addSpawn(INVISIBLE_NPC, npc.getLocation(), false, 6000);
		buffer.setTarget(killer);

		if (random <= 42)
		{
			castRandomBuff(buffer, 7, 45, BUFFS[0], BUFFS[1], BUFFS[2]);
		}

		if (random <= 11)
		{
			castRandomBuff(buffer, 8, 60, BUFFS[3], BUFFS[4], BUFFS[5]);
			castRandomBuff(buffer, 3, 6, BUFFS[9], BUFFS[10], BUFFS[12]);
		}

		if (random <= 25)
		{
			buffer.doCast(BUFFS[getRandomEntry(BUFF_LIST)].getSkill());
		}

		if (random <= 10)
		{
			buffer.doCast(BUFFS[13].getSkill());
		}

		if (random <= 1)
		{
			int i = getRandom(100);
			if (i <= 34)
			{
				buffer.doCast(BUFFS[6].getSkill());
				buffer.doCast(BUFFS[7].getSkill());
				buffer.doCast(BUFFS[8].getSkill());
			}
			else if (i < 67)
			{
				buffer.doCast(BUFFS[13].getSkill());
			}
			else
			{
				buffer.doCast(BUFFS[2].getSkill());
				buffer.doCast(BUFFS[5].getSkill());
			}
		}
	}

	/**
	 * Casts a random buff on an {@code Npc} based on provided probabilities.<br>
	 * It selects one skill from the {@code buffs} array using weighted chances.
	 * @param npc The {@code Npc} that will cast the skill.
	 * @param chance1 The probability threshold for the third buff in the array.
	 * @param chance2 The probability threshold for the second buff in the array.
	 * @param buffs A variable number of {@code SkillHolder} objects containing the skills to choose from.
	 */
	private void castRandomBuff(Npc npc, int chance1, int chance2, params SkillHolder[] buffs)
	{
		int rand = getRandom(100);
		if (rand <= chance1)
		{
			npc.doCast(buffs[2].getSkill());
		}
		else if (rand <= chance2)
		{
			npc.doCast(buffs[1].getSkill());
		}
		else
		{
			npc.doCast(buffs[0].getSkill());
		}
	}

	/**
	 * Causes an {@code Npc} to die and cast a specific skill on a {@code Playable} target.<br>
	 * This method also spawns an invisible NPC to perform the skill execution.
	 * @param npc The {@code Npc} that will perform the action.
	 * @param target The {@code Playable} entity receiving the skill.
	 * @param skill The {@code SkillHolder} representing the skill to be cast.
	 */
	public override void castSkill(Npc npc, Creature target, SkillHolder skill)
	{
		npc.doDie(target);
		base.castSkill(addSpawn(INVISIBLE_NPC, npc, false, 6000), target, skill);
	}

	/**
	 * This is the entry point for the {@code PlainsOfLizardman} class.<br>
	 * It initializes a new instance of the script.
	 * @param args The command line arguments.
	 */

}
