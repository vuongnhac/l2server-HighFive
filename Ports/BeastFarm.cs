#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Manages the logic for growth-capable mobs in the beast farm area.<br>
 * These mobs can polymorph into new forms upon successful feeding.
 * @author Fulminus, Gigiikun
 */
internal class BeastFarm : WorldScript
{
	private const int GOLDEN_SPICE = 15474;
	private const int CRYSTAL_SPICE = 15475;
	private const int SKILL_GOLDEN_SPICE = 9049;
	private const int SKILL_CRYSTAL_SPICE = 9050;
	private const int SKILL_BLESSED_GOLDEN_SPICE = 9051;
	private const int SKILL_BLESSED_CRYSTAL_SPICE = 9052;
	private const int SKILL_SGRADE_GOLDEN_SPICE = 9053;
	private const int SKILL_SGRADE_CRYSTAL_SPICE = 9054;
	private static readonly int[] TAMED_BEASTS = new int[] {
		18869,
		18870,
		18871,
		18872
	};
	private const int TAME_CHANCE = 20;
	protected static readonly int[] SPECIAL_SPICE_CHANCES = new int[] {
		33,
		75
	};

	// all mobs that can eat...
	private static readonly int[] FEEDABLE_BEASTS = new int[] {
		// Kookaburras
		18873,
		18874,
		18875,
		18876,
		18877,
		18878,
		18879,
		// Cougars
		18880,
		18881,
		18882,
		18883,
		18884,
		18885,
		18886,
		// Buffalos
		18887,
		18888,
		18889,
		18890,
		18891,
		18892,
		18893,
		// Grendels
		18894,
		18895,
		18896,
		18897,
		18898,
		18899,
		18900
	};

	private readonly Map<int, int> FEED_INFO = new();
	private static readonly Map<int, GrowthCapableMob> GROWTH_CAPABLE_MONSTERS = new();
	private List<TamedBeastSkillHolder> TAMED_BEAST_DATA = new();

	/**
	 * Private constructor for the {@code BeastFarm} class.<br>
	 * This constructor initializes the growth data and skill holders.<br>
	 * It prevents direct instantiation of this script.
	 */
	private BeastFarm()
	{
		addSkillSeeId(FEEDABLE_BEASTS);
		addKillId(FEEDABLE_BEASTS);

		GrowthCapableMob temp;

		// Kookabura
		temp = new GrowthCapableMob(100, 0, 18869);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18874);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18875);
		temp.addNpcIdForSkillId(SKILL_BLESSED_GOLDEN_SPICE, 18869);
		temp.addNpcIdForSkillId(SKILL_BLESSED_CRYSTAL_SPICE, 18869);
		temp.addNpcIdForSkillId(SKILL_SGRADE_GOLDEN_SPICE, 18878);
		temp.addNpcIdForSkillId(SKILL_SGRADE_CRYSTAL_SPICE, 18879);
		GROWTH_CAPABLE_MONSTERS.put(18873, temp);

		temp = new GrowthCapableMob(40, 1, 18869);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18876);
		GROWTH_CAPABLE_MONSTERS.put(18874, temp);

		temp = new GrowthCapableMob(40, 1, 18869);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18877);
		GROWTH_CAPABLE_MONSTERS.put(18875, temp);

		temp = new GrowthCapableMob(25, 2, 18869);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18878);
		GROWTH_CAPABLE_MONSTERS.put(18876, temp);

		temp = new GrowthCapableMob(25, 2, 18869);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18879);
		GROWTH_CAPABLE_MONSTERS.put(18877, temp);

		// Cougar
		temp = new GrowthCapableMob(100, 0, 18870);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18881);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18882);
		temp.addNpcIdForSkillId(SKILL_BLESSED_GOLDEN_SPICE, 18870);
		temp.addNpcIdForSkillId(SKILL_BLESSED_CRYSTAL_SPICE, 18870);
		temp.addNpcIdForSkillId(SKILL_SGRADE_GOLDEN_SPICE, 18885);
		temp.addNpcIdForSkillId(SKILL_SGRADE_CRYSTAL_SPICE, 18886);
		GROWTH_CAPABLE_MONSTERS.put(18880, temp);

		temp = new GrowthCapableMob(40, 1, 18870);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18883);
		GROWTH_CAPABLE_MONSTERS.put(18881, temp);

		temp = new GrowthCapableMob(40, 1, 18870);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18884);
		GROWTH_CAPABLE_MONSTERS.put(18882, temp);

		temp = new GrowthCapableMob(25, 2, 18870);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18885);
		GROWTH_CAPABLE_MONSTERS.put(18883, temp);

		temp = new GrowthCapableMob(25, 2, 18870);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18886);
		GROWTH_CAPABLE_MONSTERS.put(18884, temp);

		// Buffalo
		temp = new GrowthCapableMob(100, 0, 18871);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18888);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18889);
		temp.addNpcIdForSkillId(SKILL_BLESSED_GOLDEN_SPICE, 18871);
		temp.addNpcIdForSkillId(SKILL_BLESSED_CRYSTAL_SPICE, 18871);
		temp.addNpcIdForSkillId(SKILL_SGRADE_GOLDEN_SPICE, 18892);
		temp.addNpcIdForSkillId(SKILL_SGRADE_CRYSTAL_SPICE, 18893);
		GROWTH_CAPABLE_MONSTERS.put(18887, temp);

		temp = new GrowthCapableMob(40, 1, 18871);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18890);
		GROWTH_CAPABLE_MONSTERS.put(18888, temp);

		temp = new GrowthCapableMob(40, 1, 18871);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18891);
		GROWTH_CAPABLE_MONSTERS.put(18889, temp);

		temp = new GrowthCapableMob(25, 2, 18871);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18892);
		GROWTH_CAPABLE_MONSTERS.put(18890, temp);

		temp = new GrowthCapableMob(25, 2, 18871);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18893);
		GROWTH_CAPABLE_MONSTERS.put(18891, temp);

		// Grendel
		temp = new GrowthCapableMob(100, 0, 18872);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18895);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18896);
		temp.addNpcIdForSkillId(SKILL_BLESSED_GOLDEN_SPICE, 18872);
		temp.addNpcIdForSkillId(SKILL_BLESSED_CRYSTAL_SPICE, 18872);
		temp.addNpcIdForSkillId(SKILL_SGRADE_GOLDEN_SPICE, 18899);
		temp.addNpcIdForSkillId(SKILL_SGRADE_CRYSTAL_SPICE, 18900);
		GROWTH_CAPABLE_MONSTERS.put(18894, temp);

		temp = new GrowthCapableMob(40, 1, 18872);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18897);
		GROWTH_CAPABLE_MONSTERS.put(18895, temp);

		temp = new GrowthCapableMob(40, 1, 18872);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18898);
		GROWTH_CAPABLE_MONSTERS.put(18896, temp);

		temp = new GrowthCapableMob(25, 2, 18872);
		temp.addNpcIdForSkillId(SKILL_GOLDEN_SPICE, 18899);
		GROWTH_CAPABLE_MONSTERS.put(18897, temp);

		temp = new GrowthCapableMob(25, 2, 18872);
		temp.addNpcIdForSkillId(SKILL_CRYSTAL_SPICE, 18900);
		GROWTH_CAPABLE_MONSTERS.put(18898, temp);

		// Tamed beasts data
		TAMED_BEAST_DATA.add(new TamedBeastSkillHolder("%name% of Focus", new SkillHolder(6432, 1), new SkillHolder(6668, 1)));
		TAMED_BEAST_DATA.add(new TamedBeastSkillHolder("%name% of Guiding", new SkillHolder(6433, 1), new SkillHolder(6670, 1)));
		TAMED_BEAST_DATA.add(new TamedBeastSkillHolder("%name% of Swifth", new SkillHolder(6434, 1), new SkillHolder(6667, 1)));
		TAMED_BEAST_DATA.add(new TamedBeastSkillHolder("Berserker %name%", new SkillHolder(6671, 1)));
		TAMED_BEAST_DATA.add(new TamedBeastSkillHolder("%name% of Protect", new SkillHolder(6669, 1), new SkillHolder(6672, 1)));
		TAMED_BEAST_DATA.add(new TamedBeastSkillHolder("%name% of Vigor", new SkillHolder(6431, 1), new SkillHolder(6666, 1)));
	}

	/**
	 * Handles the evolution of an {@code Npc} after it is fed.<br>
	 * It removes the old entity and spawns a new one based on the provided ID.<br>
	 * If the new ID is a tamed beast, it initializes special skills and names.<br>
	 * Otherwise, it creates a hostile {@code Attackable} entity that targets the player.
	 * @param npc The current {@code Npc} being replaced.
	 * @param player The {@code Player} who fed the previous entity.
	 * @param nextNpcId The ID of the new {@code Npc} to spawn.
	 * @param food The amount of food used for the evolution.
	 */
	public void spawnNext(Npc npc, Player player, int nextNpcId, int food)
	{
		// Remove the feedinfo of the mob that got despawned, if any.
		int objectId = npc.getObjectId();
		int playerObjectId = player.getObjectId();
		if (FEED_INFO.containsKey(objectId) && (FEED_INFO.get(objectId) == playerObjectId))
		{
			FEED_INFO.remove(objectId);
		}

		// Despawn the old mob.
		npc.deleteMe();

		// If this is finally a trained mob, then despawn any other trained mobs that the player might have and initialize the Tamed Beast.
		if (ArrayUtil.contains(TAMED_BEASTS, nextNpcId))
		{
			TamedBeast nextNpc = new TamedBeast(nextNpcId, player, food, npc.getX(), npc.getY(), npc.getZ(), true);
			TamedBeastSkillHolder beast = getRandomEntry(TAMED_BEAST_DATA);
			string name = beast.getName();
			switch (nextNpcId)
			{
				case 18869:
				{
					name = name.replace("%name%", "Alpine Kookaburra");
					break;
				}
				case 18870:
				{
					name = name.replace("%name%", "Alpine Cougar");
					break;
				}
				case 18871:
				{
					name = name.replace("%name%", "Alpine Buffalo");
					break;
				}
				case 18872:
				{
					name = name.replace("%name%", "Alpine Grendel");
					break;
				}
			}

			nextNpc.setName(name);
			nextNpc.broadcastPacket(new RawPacket(nextNpc.Appearance(player).First()));
			nextNpc.setRunning();

			SkillData st = SkillData.getInstance();
			foreach (SkillHolder sh in Each(beast.getSkills()))
			{
				nextNpc.addBeastSkill(st.getSkill(sh.getSkillId(), sh.getSkillLevel()));
			}

			Q00020_BringUpWithLove.checkJewelOfInnocence(player.Q);
			Q00655_AGrandPlanForTamingWildBeasts.checkCrystalofPurity(player.Q);
		}
		else
		{
			// If not trained, the newly spawned mob will automatically be agro against its feeder (what happened to "never bite the hand that feeds you" anyway?!).
			Npc nextNpc = addSpawn(nextNpcId, npc).asAttackable();

			// Register the player in the feedinfo for the mob that just spawned.
			FEED_INFO.put(nextNpc.getObjectId(), playerObjectId);
			nextNpc.setRunning();
			nextNpc.addDamageHate(player, 0, 99999);
			nextNpc.getAI().setIntentionAttack(player);
			player.setTarget(nextNpc);
		}
	}

	/**
	 * Handles logic when a player uses a skill on an {@code Npc}.<br>
	 * This method checks if the {@code Npc} is a feedable beast and processes growth.<br>
	 * It validates the {@code Skill} used and determines if the beast should evolve or drop food.
	 * @param npc The {@code Npc} being targeted by the skill.
	 * @param caster The {@code Player} who cast the skill.
	 * @param skill The {@code Skill} object used for the action.
	 * @param targets A {@code List} of {@code WorldObject} entities affected by the skill.
	 * @param isSummon A {@code boolean} indicating if the skill was a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		// This behavior is only run when the target of skill is the passed npc (chest) i.e. when the player is attempting to open the chest using a skill.
		if (!targets.contains(npc))
		{
			return;
		}

		// Gather some values on local variables.
		int npcId = npc.getId();
		int skillId = skill.getId();

		// Check if the npc and skills used are valid for this script. Exit if invalid.
		if (!ArrayUtil.contains(FEEDABLE_BEASTS, npcId) || ((skillId != SKILL_GOLDEN_SPICE) && (skillId != SKILL_CRYSTAL_SPICE) && (skillId != SKILL_BLESSED_GOLDEN_SPICE) && (skillId != SKILL_BLESSED_CRYSTAL_SPICE) && (skillId != SKILL_SGRADE_GOLDEN_SPICE) && (skillId != SKILL_SGRADE_CRYSTAL_SPICE)))
		{
			return;
		}

		// First gather some values on local variables.
		int objectId = npc.getObjectId();
		int growthLevel = 3; // if a mob is in FEEDABLE_BEASTS but not in _GrowthCapableMobs, then it's at max growth (3)
		GrowthCapableMob growthData = GROWTH_CAPABLE_MONSTERS.get(npcId);
		if (growthData != null)
		{
			growthLevel = growthData.getGrowthLevel();
		}

		// Prevent an exploit where two players simultaneously raise the same zero-growth beast by locking it to the first feeder when the mob is at level zero.
		if ((growthLevel == 0) && FEED_INFO.containsKey(objectId))
		{
			return;
		}

		int casterObjectId = caster.getObjectId();
		FEED_INFO.put(objectId, casterObjectId);

		// Display the social action of the beast eating the food.
		npc.broadcastSocialAction(2);

		int food = 0;
		switch (skillId)
		{
			case SKILL_GOLDEN_SPICE:
			case SKILL_BLESSED_GOLDEN_SPICE:
			{
				food = GOLDEN_SPICE;
				break;
			}
			case SKILL_CRYSTAL_SPICE:
			case SKILL_BLESSED_CRYSTAL_SPICE:
			{
				food = CRYSTAL_SPICE;
				break;
			}
		}

		// If this pet can't grow, it's all done.
		GrowthCapableMob growthData2 = GROWTH_CAPABLE_MONSTERS.get(npcId);
		if (growthData2 != null)
		{
			// Do nothing if this monster doesn't eat the specified food (food gets consumed but has no effect).
			int newNpcId = growthData2.getLeveledNpcId(skillId);
			if (newNpcId == -1)
			{
				if (growthLevel == 0)
				{
					FEED_INFO.remove(objectId);
					npc.setRunning();
					npc.asAttackable().addDamageHate(caster, 0, 1);
					npc.getAI().setIntentionAttack(caster);
				}
				return;
			}
			else if ((growthLevel > 0) && (FEED_INFO.get(objectId) != casterObjectId))
			{
				// Check if this is the same player as the one who raised it from growth 0.
				// If not, then do not allow a chance to raise the pet (food gets consumed but has no effect).
				return;
			}

			spawnNext(npc, caster, newNpcId, food);
		}
		else
		{
			caster.sendMessage("The beast spit out the feed instead of eating it.");
			npc.dropItem(caster, food, 1);
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It removes the feeding information for that specific {@code Npc}.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon Indicates if the kill was a summon action.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		// Remove the feedinfo of the mob that got killed, if any.
		int objectId = npc.getObjectId();
		if (FEED_INFO.containsKey(objectId))
		{
			FEED_INFO.remove(objectId);
		}
	}

	// All mobs that grow by eating.
	public class GrowthCapableMob
	{
		public readonly int _chance;
		public readonly int _growthLevel;
		public readonly int _tameNpcId;
		public readonly Map<int, int> _skillSuccessNpcIdList = new();

		public GrowthCapableMob(int chance, int growthLevel, int tameNpcId)
		{
			_chance = chance;
			_growthLevel = growthLevel;
			_tameNpcId = tameNpcId;
		}

		public void addNpcIdForSkillId(int skillId, int npcId)
		{
			_skillSuccessNpcIdList.put(skillId, npcId);
		}

		public int getGrowthLevel()
		{
			return _growthLevel;
		}

		public int getLeveledNpcId(int skillId)
		{
			if (!_skillSuccessNpcIdList.containsKey(skillId))
			{
				return -1;
			}
			else if ((skillId == SKILL_BLESSED_GOLDEN_SPICE) || (skillId == SKILL_BLESSED_CRYSTAL_SPICE) || (skillId == SKILL_SGRADE_GOLDEN_SPICE) || (skillId == SKILL_SGRADE_CRYSTAL_SPICE))
			{
				if (getRandom(100) < SPECIAL_SPICE_CHANCES[0])
				{
					if (getRandom(100) < SPECIAL_SPICE_CHANCES[1])
					{
						return _skillSuccessNpcIdList.getOrDefault(skillId, 0);
					}
					else if ((skillId == SKILL_BLESSED_GOLDEN_SPICE) || (skillId == SKILL_SGRADE_GOLDEN_SPICE))
					{
						return _skillSuccessNpcIdList.getOrDefault(SKILL_GOLDEN_SPICE, 0);
					}
					else
					{
						return _skillSuccessNpcIdList.getOrDefault(SKILL_CRYSTAL_SPICE, 0);
					}
				}

				return -1;
			}
			else if ((_growthLevel == 2) && (getRandom(100) < TAME_CHANCE))
			{
				return _tameNpcId;
			}
			else if (getRandom(100) < _chance)
			{
				return _skillSuccessNpcIdList.getOrDefault(skillId, 0);
			}
			else
			{
				return -1;
			}
		}
	}

	public class TamedBeastSkillHolder
	{
		public readonly string name;
		public readonly SkillHolder[] sh;

		public TamedBeastSkillHolder(string beastName, params SkillHolder[] holders)
		{
			name = beastName;
			sh = holders;
		}

		public string getName()
		{
			return name;
		}

		public SkillHolder[] getSkills()
		{
			return sh;
		}
	}

	/**
	 * This is the main entry point for the {@code BeastFarm} class.<br>
	 * It initializes a new instance of the {@code BeastFarm} object.
	 * @param args Command line arguments passed to the program.
	 */

}
