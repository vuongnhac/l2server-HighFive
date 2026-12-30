#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the artificial intelligence behavior for the {@code StakatoNest} area.<br>
 * This class handles the logic for NPCs and monsters within this specific zone.
 * @author Gnacik, Mobius
 */
internal class StakatoNest : WorldScript
{
	// Cocoons
	private static readonly Set<int> COCOONS = new();
	static StakatoNest()
	{
		COCOONS.add(18793);
		COCOONS.add(18794);
		COCOONS.add(18795);
		COCOONS.add(18796);
		COCOONS.add(18797);
		COCOONS.add(18798);
	}

	// Cannibalistic Stakato Leader
	private const int STAKATO_LEADER = 22625;

	// Spike Stakato Nurse
	private const int STAKATO_NURSE = 22630;

	// Spike Stakato Nurse (Changed)
	private const int STAKATO_NURSE_2 = 22631;

	// Spiked Stakato Baby
	private const int STAKATO_BABY = 22632;

	// Spiked Stakato Captain
	private const int STAKATO_CAPTAIN = 22629;

	// Female Spiked Stakato
	private const int STAKATO_FEMALE = 22620;

	// Male Spiked Stakato
	private const int STAKATO_MALE = 22621;

	// Male Spiked Stakato (Changed)
	private const int STAKATO_MALE_2 = 22622;

	// Spiked Stakato Guard
	private const int STAKATO_GUARD = 22619;

	// Cannibalistic Stakato Chief
	private const int STAKATO_CHIEF = 25667;

	// Growth Accelerator
	private const int GROWTH_ACCELERATOR = 2905;

	// Small Stakato Cocoon
	private const int SMALL_COCOON = 14833;

	// Large Stakato Cocoon
	private const int LARGE_COCOON = 14834;

	// Subordinate skill
	private static readonly SkillHolder DEVOUR_SUBORDINATE = new SkillHolder(4484, 1);

	/**
	 * Private constructor for the {@code StakatoNest} class.<br>
	 * This constructor initializes the script with specific attack and skill IDs.
	 */
	private StakatoNest()
	{
		addAttackId(STAKATO_LEADER);
		addSkillSeeId(COCOONS);
		addKillId(STAKATO_NURSE, STAKATO_BABY, STAKATO_MALE, STAKATO_FEMALE, STAKATO_CHIEF);
	}

	/**
	 * Handles specific events for the {@code StakatoNest} script.<br>
	 * This method manages NPC transformations based on triggered events.<br>
	 * It checks if the {@code Npc} is alive and not {@code null}.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} interacting with the NPC.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if ((npc == null) || (player == null) || npc.isDead())
		{
			return;
		}

		int npcId = 0;
		switch (@event)
		{
			case "nurse_change":
			{
				npcId = STAKATO_NURSE_2;
				break;
			}
			case "male_change":
			{
				npcId = STAKATO_MALE_2;
				break;
			}
		}

		if (npcId > 0)
		{
			npc.getSpawn().decreaseCount(npc);
			Npc spawned = addSpawn(npcId, npc.getX(), npc.getY(), npc.getZ(), npc.getHeading(), false, 0, true);
			addAttackDesire(spawned, player);
			npc.deleteMe();
		}
	}

	/**
	 * Handles the logic when an {@code Npc} attacks a {@code Player}.<br>
	 * This method checks if the {@code Npc} should perform a cannibalistic action.<br>
	 * It may cause the {@code Npc} to abort its current action to devour a nearby minion.
	 * @param npc The {@code Npc} performing the attack.
	 * @param attacker The {@code Player} being attacked.
	 * @param damage The amount of damage dealt.
	 * @param isSummon Whether the attack was performed by a summon.
	 */
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		if ((getRandom(100) < 10) && (npc.getCurrentHp() < (npc.getMaxHp() * 0.3)))
		{
			Npc follower = checkMinion(npc);
			if (follower != null)
			{
				double hp = follower.getCurrentHp();
				if (hp > (follower.getMaxHp() * 0.3))
				{
					npc.abortAttack();
					npc.abortCast();
					npc.setHeading(LocationUtil.calculateHeadingFrom(npc, follower));
					npc.doCast(DEVOUR_SUBORDINATE.getSkill());
					npc.setCurrentHp(npc.getCurrentHp() + hp);
					follower.doDie(follower);
					follower.deleteMe();
				}
			}
		}
	}

	/**
	 * Handles logic triggered when an {@code Npc} is killed.<br>
	 * This method executes specific rewards or spawns based on the type of {@code Npc} defeated.
	 * @param npc The {@code Npc} that was just killed.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case STAKATO_NURSE:
			{
				Npc monster = checkMinion(npc);
				if (monster != null)
				{
					npc.broadcastPacket(new MagicSkillUse(npc, 2046, 1, 1000, 0));
					for (int i = 0; i < 3; i++)
					{
						Npc spawned = addSpawn(STAKATO_CAPTAIN, monster, true);
						addAttackDesire(spawned, killer);
					}
				}
				break;
			}
			case STAKATO_BABY:
			{
				Npc monster = npc.asMonster().getLeader();
				if ((monster != null) && !monster.isDead())
				{
					startScriptTimer("nurse_change", 5000, monster, killer);
				}
				break;
			}
			case STAKATO_MALE:
			{
				Npc monster = checkMinion(npc);
				if (monster != null)
				{
					npc.broadcastPacket(new MagicSkillUse(npc, 2046, 1, 1000, 0));
					for (int i = 0; i < 3; i++)
					{
						Npc spawned = addSpawn(STAKATO_GUARD, monster, true);
						addAttackDesire(spawned, killer);
					}
				}
				break;
			}
			case STAKATO_FEMALE:
			{
				Npc monster = npc.asMonster().getLeader();
				if ((monster != null) && !monster.isDead())
				{
					startScriptTimer("male_change", 5000, monster, killer);
				}
				break;
			}
			case STAKATO_CHIEF:
			{
				if (killer.isInParty())
				{
					List<Player> party = killer.getParty().getMembers();
					foreach (Player member in Each(party))
					{
						giveCocoon(member, npc);
					}
				}
				else
				{
					giveCocoon(killer, npc);
				}
				break;
			}
		}
	}

	/**
	 * Handles the logic when an {@code Npc} sees a skill being used.<br>
	 * This method checks if the {@code Skill} is the growth accelerator and triggers a specific spawn.
	 * @param npc The {@code Npc} that sees the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} being used by the player.
	 * @param targets A list of {@code WorldObject} objects targeted by the skill.
	 * @param isSummon A boolean indicating if the skill was cast by a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if (targets.contains(npc) && (skill.getId() == GROWTH_ACCELERATOR))
		{
			npc.doDie(caster);
			Npc spawned = addSpawn(STAKATO_CHIEF, npc.getX(), npc.getY(), npc.getZ(), LocationUtil.calculateHeadingFrom(npc, caster), false, 0, true);
			addAttackDesire(spawned, caster);
		}
	}

	/**
	 * Checks if the given {@code Npc} has any active minions.<br>
	 * It returns the first living minion found in the list.<br>
	 * If no minions are spawned or all are dead, it returns {@code null}.
	 * @param npc The {@code Npc} to check for minions.
	 * @return The first active {@code Monster} minion, or {@code null} if none exist.
	 */
	private Npc checkMinion(Npc npc)
	{
		Npc monster = npc.asMonster();
		if (monster.hasMinions())
		{
			MinionList minionList = monster.getMinionList();
			if (minionList.getSpawnedMinionCount() > 0)
			{
				foreach (Npc minion in Each(minionList.getSpawnedMinions()))
				{
					if ((minion != null) && !minion.isDead())
					{
						return minion;
					}
				}
			}
		}

		return null;
	}

	/**
	 * Rewards the {@code Player} with a cocoon item from an {@code Npc}.<br>
	 * The reward is determined by a random chance.
	 * @param player The {@code Player} receiving the item.
	 * @param npc The {@code Npc} providing the reward.
	 */
	private void giveCocoon(Player player, Npc npc)
	{
		player.addItem(ItemProcessType.REWARD, ((getRandom(100) > 80) ? LARGE_COCOON : SMALL_COCOON), 1, npc, true);
	}

	/**
	 * This is the entry point for the {@code StakatoNest} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments.
	 */

}
