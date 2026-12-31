#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the logic for growth-capable mobs in the Beast Farm area.<br>
 * It manages the process of polymorphing these mobs upon a successful feeding action.
 * @author Fulminus, Mobius
 */
internal class FeedableBeasts : WorldScript
{
	private const int GOLDEN_SPICE = 6643;
	private const int CRYSTAL_SPICE = 6644;
	private const int SKILL_GOLDEN_SPICE = 2188;
	private const int SKILL_CRYSTAL_SPICE = 2189;
	private const int FOODSKILLDIFF = GOLDEN_SPICE - SKILL_GOLDEN_SPICE;

	// Tamed Wild Beasts
	private const int TRAINED_BUFFALO1 = 16013;
	private const int TRAINED_BUFFALO2 = 16014;
	private const int TRAINED_COUGAR1 = 16015;
	private const int TRAINED_COUGAR2 = 16016;
	private const int TRAINED_KOOKABURRA1 = 16017;
	private const int TRAINED_KOOKABURRA2 = 16018;
	private const int TRAINED_TINY_BABY_BUFFALO = 16020;
	private const int TRAINED_TINY_BABY_COUGAR = 16022;
	private const int TRAINED_TINY_BABY_KOOKABURRA = 16024;
	// @formatter:off
	private static readonly int[] TAMED_BEASTS = new int[] {
		TRAINED_BUFFALO1, TRAINED_BUFFALO2, TRAINED_COUGAR1, TRAINED_COUGAR2, TRAINED_KOOKABURRA1, TRAINED_KOOKABURRA2, TRAINED_TINY_BABY_BUFFALO, TRAINED_TINY_BABY_COUGAR, TRAINED_TINY_BABY_KOOKABURRA
	};

	// all mobs that can eat...
	private static readonly int[] FEEDABLE_BEASTS = new int[] {
		21451, 21452, 21453, 21454, 21455, 21456, 21457, 21458, 21459, 21460,
		21461, 21462, 21463, 21464, 21465, 21466, 21467, 21468, 21469, 21470,
		21471, 21472, 21473, 21474, 21475, 21476, 21477, 21478, 21479, 21480,
		21481, 21482, 21483, 21484, 21485, 21486, 21487, 21488, 21489, 21490,
		21491, 21492, 21493, 21494, 21495, 21496, 21497, 21498, 21499, 21500,
		21501, 21502, 21503, 21504, 21505, 21506, 21507, 21824, 21825, 21826,
		21827, 21828, 21829, TRAINED_BUFFALO1, TRAINED_BUFFALO2, TRAINED_COUGAR1, TRAINED_COUGAR2, TRAINED_KOOKABURRA1, TRAINED_KOOKABURRA2,
		16019, 16021, 16023, TRAINED_TINY_BABY_BUFFALO, TRAINED_TINY_BABY_COUGAR, TRAINED_TINY_BABY_KOOKABURRA
	};
	// @formatter:on

	private static readonly Map<int, int> MAD_COW_POLYMORPH = new();
	static FeedableBeasts()
	{
		MAD_COW_POLYMORPH.put(21824, 21468);
		MAD_COW_POLYMORPH.put(21825, 21469);
		MAD_COW_POLYMORPH.put(21826, 21487);
		MAD_COW_POLYMORPH.put(21827, 21488);
		MAD_COW_POLYMORPH.put(21828, 21506);
		MAD_COW_POLYMORPH.put(21829, 21507);
	}

	private static readonly NpcStringId[][] TEXT = new NpcStringId[][] {
		// @formatter:off
		new NpcStringId[] { NpcStringId.WHAT_DID_YOU_JUST_DO_TO_ME, NpcStringId.ARE_YOU_TRYING_TO_TAME_ME_DON_T_DO_THAT, NpcStringId.DON_T_GIVE_SUCH_A_THING_YOU_CAN_ENDANGER_YOURSELF, NpcStringId.YUCK_WHAT_IS_THIS_IT_TASTES_TERRIBLE, NpcStringId.I_M_HUNGRY_GIVE_ME_A_LITTLE_MORE_PLEASE, NpcStringId.WHAT_IS_THIS_IS_THIS_EDIBLE, NpcStringId.DON_T_WORRY_ABOUT_ME, NpcStringId.THANK_YOU_THAT_WAS_DELICIOUS, NpcStringId.I_THINK_I_AM_STARTING_TO_LIKE_YOU, NpcStringId.EEEEEK_EEEEEK },
		new NpcStringId[] { NpcStringId.DON_T_KEEP_TRYING_TO_TAME_ME_I_DON_T_WANT_TO_BE_TAMED, NpcStringId.IT_IS_JUST_FOOD_TO_ME_ALTHOUGH_IT_MAY_ALSO_BE_YOUR_HAND, NpcStringId.IF_I_KEEP_EATING_LIKE_THIS_WON_T_I_BECOME_FAT_CHOMP_CHOMP, NpcStringId.WHY_DO_YOU_KEEP_FEEDING_ME, NpcStringId.DON_T_TRUST_ME_I_M_AFRAID_I_MAY_BETRAY_YOU_LATER },
		new NpcStringId[] { NpcStringId.GRRRRR, NpcStringId.YOU_BROUGHT_THIS_UPON_YOURSELF, NpcStringId.I_FEEL_STRANGE_I_KEEP_HAVING_THESE_EVIL_THOUGHTS, NpcStringId.ALAS_SO_THIS_IS_HOW_IT_ALL_ENDS, NpcStringId.I_DON_T_FEEL_SO_GOOD_OH_MY_MIND_IS_VERY_TROUBLED }
		// @formatter:on
	};

	private static readonly NpcStringId[] TAMED_TEXT = new NpcStringId[] {
		NpcStringId.S1_SO_WHAT_DO_YOU_THINK_IT_IS_LIKE_TO_BE_TAMED,
		NpcStringId.S1_WHENEVER_I_SEE_SPICE_I_THINK_I_WILL_MISS_YOUR_HAND_THAT_USED_TO_FEED_IT_TO_ME,
		NpcStringId.S1_DON_T_GO_TO_THE_VILLAGE_I_DON_T_HAVE_THE_STRENGTH_TO_FOLLOW_YOU,
		NpcStringId.THANK_YOU_FOR_TRUSTING_ME_S1_I_HOPE_I_WILL_BE_HELPFUL_TO_YOU,
		NpcStringId.S1_WILL_I_BE_ABLE_TO_HELP_YOU,
		NpcStringId.I_GUESS_IT_S_JUST_MY_ANIMAL_MAGNETISM,
		NpcStringId.TOO_MUCH_SPICY_FOOD_MAKES_ME_SWEAT_LIKE_A_BEAST,
		NpcStringId.ANIMALS_NEED_LOVE_TOO
	};

	private readonly Map<int, int> FEED_INFO = new();
	private static readonly Map<int, GrowthCapableMob> GROWTH_CAPABLE_MONSTERS = new();

	// all mobs that grow by eating
	public class GrowthCapableMob
	{
		public readonly int _growthLevel;
		public readonly int _chance;

		public readonly Map<int, int[][]> _spiceToMob = new();

		public GrowthCapableMob(int growthLevel, int chance)
		{
			_growthLevel = growthLevel;
			_chance = chance;
		}

		public void addMobs(int spice, int[][] mobs)
		{
			_spiceToMob.put(spice, mobs);
		}

		public int getMob(int spice, int mobType, int classType)
		{
			int[][] data = _spiceToMob.get(spice);
			return (data != null) ? data[mobType][classType] : 0;
		}

		public int getRandomMob(int spice)
		{
			int[][] temp;
			temp = _spiceToMob.get(spice);
			int rand = getRandom(temp[0].Length);
			return temp[0][rand];
		}

		public int getChance()
		{
			return _chance;
		}

		public int getGrowthLevel()
		{
			return _growthLevel;
		}
	}

	/**
	 * Private constructor for the {@code FeedableBeasts} class.<br>
	 * This constructor initializes the growth data for various monsters.<br>
	 * It registers specific mobs and their required food types into the system.
	 */
	private FeedableBeasts()
	{
		addKillId(FEEDABLE_BEASTS);
		addSkillSeeId(FEEDABLE_BEASTS);

		// TODO: no grendels?
		GrowthCapableMob temp;

		// @formatter:off
		int[][] Kookabura_0_Gold = new int[][] {new int[] { 21452, 21453, 21454, 21455 }};
		int[][] Kookabura_0_Crystal = new int[][] {new int[] { 21456, 21457, 21458, 21459 }};
		int[][] Kookabura_1_Gold_1 = new int[][] {new int[] { 21460, 21462 }};
		int[][] Kookabura_1_Gold_2 = new int[][] {new int[] { 21461, 21463 }};
		int[][] Kookabura_1_Crystal_1 = new int[][] {new int[] { 21464, 21466 }};
		int[][] Kookabura_1_Crystal_2 = new int[][] {new int[] { 21465, 21467 }};
		int[][] Kookabura_2_1 = new int[][] {new int[] { 21468, 21824}, new int[] { TRAINED_KOOKABURRA1, TRAINED_KOOKABURRA2 }};
		int[][] Kookabura_2_2 = new int[][] {new int[] { 21469, 21825}, new int[] { TRAINED_KOOKABURRA1, TRAINED_KOOKABURRA2 }};

		int[][] Buffalo_0_Gold = new int[][] {new int[] { 21471, 21472, 21473, 21474 }};
		int[][] Buffalo_0_Crystal = new int[][] {new int[] { 21475, 21476, 21477, 21478 }};
		int[][] Buffalo_1_Gold_1 = new int[][] {new int[] { 21479, 21481 }};
		int[][] Buffalo_1_Gold_2 = new int[][] {new int[] { 21481, 21482 }};
		int[][] Buffalo_1_Crystal_1 = new int[][] {new int[] { 21483, 21485 }};
		int[][] Buffalo_1_Crystal_2 = new int[][] {new int[] { 21484, 21486 }};
		int[][] Buffalo_2_1 = new int[][] {new int[] { 21487, 21826}, new int[] {TRAINED_BUFFALO1, TRAINED_BUFFALO2 }};
		int[][] Buffalo_2_2 = new int[][] {new int[] { 21488, 21827}, new int[] {TRAINED_BUFFALO1, TRAINED_BUFFALO2 }};

		int[][] Cougar_0_Gold = new int[][] {new int[] { 21490, 21491, 21492, 21493 }};
		int[][] Cougar_0_Crystal = new int[][] {new int[] { 21494, 21495, 21496, 21497 }};
		int[][] Cougar_1_Gold_1 = new int[][] {new int[] { 21498, 21500 }};
		int[][] Cougar_1_Gold_2 = new int[][] {new int[] { 21499, 21501 }};
		int[][] Cougar_1_Crystal_1 = new int[][] {new int[] { 21502, 21504 }};
		int[][] Cougar_1_Crystal_2 = new int[][] {new int[] { 21503, 21505 }};
		int[][] Cougar_2_1 = new int[][] {new int[] { 21506, 21828 }, new int[] { TRAINED_COUGAR1, TRAINED_COUGAR2 }};
		int[][] Cougar_2_2 = new int[][] {new int[] { 21507, 21829 }, new int[] { TRAINED_COUGAR1, TRAINED_COUGAR2 }};
		// @formatter:on

		// Alpen Kookabura
		temp = new GrowthCapableMob(0, 100);
		temp.addMobs(GOLDEN_SPICE, Kookabura_0_Gold);
		temp.addMobs(CRYSTAL_SPICE, Kookabura_0_Crystal);
		GROWTH_CAPABLE_MONSTERS.put(21451, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(GOLDEN_SPICE, Kookabura_1_Gold_1);
		GROWTH_CAPABLE_MONSTERS.put(21452, temp);
		GROWTH_CAPABLE_MONSTERS.put(21454, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(GOLDEN_SPICE, Kookabura_1_Gold_2);
		GROWTH_CAPABLE_MONSTERS.put(21453, temp);
		GROWTH_CAPABLE_MONSTERS.put(21455, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(CRYSTAL_SPICE, Kookabura_1_Crystal_1);
		GROWTH_CAPABLE_MONSTERS.put(21456, temp);
		GROWTH_CAPABLE_MONSTERS.put(21458, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(CRYSTAL_SPICE, Kookabura_1_Crystal_2);
		GROWTH_CAPABLE_MONSTERS.put(21457, temp);
		GROWTH_CAPABLE_MONSTERS.put(21459, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(GOLDEN_SPICE, Kookabura_2_1);
		GROWTH_CAPABLE_MONSTERS.put(21460, temp);
		GROWTH_CAPABLE_MONSTERS.put(21462, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(GOLDEN_SPICE, Kookabura_2_2);
		GROWTH_CAPABLE_MONSTERS.put(21461, temp);
		GROWTH_CAPABLE_MONSTERS.put(21463, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(CRYSTAL_SPICE, Kookabura_2_1);
		GROWTH_CAPABLE_MONSTERS.put(21464, temp);
		GROWTH_CAPABLE_MONSTERS.put(21466, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(CRYSTAL_SPICE, Kookabura_2_2);
		GROWTH_CAPABLE_MONSTERS.put(21465, temp);
		GROWTH_CAPABLE_MONSTERS.put(21467, temp);

		// Alpen Buffalo
		temp = new GrowthCapableMob(0, 100);
		temp.addMobs(GOLDEN_SPICE, Buffalo_0_Gold);
		temp.addMobs(CRYSTAL_SPICE, Buffalo_0_Crystal);
		GROWTH_CAPABLE_MONSTERS.put(21470, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(GOLDEN_SPICE, Buffalo_1_Gold_1);
		GROWTH_CAPABLE_MONSTERS.put(21471, temp);
		GROWTH_CAPABLE_MONSTERS.put(21473, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(GOLDEN_SPICE, Buffalo_1_Gold_2);
		GROWTH_CAPABLE_MONSTERS.put(21472, temp);
		GROWTH_CAPABLE_MONSTERS.put(21474, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(CRYSTAL_SPICE, Buffalo_1_Crystal_1);
		GROWTH_CAPABLE_MONSTERS.put(21475, temp);
		GROWTH_CAPABLE_MONSTERS.put(21477, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(CRYSTAL_SPICE, Buffalo_1_Crystal_2);
		GROWTH_CAPABLE_MONSTERS.put(21476, temp);
		GROWTH_CAPABLE_MONSTERS.put(21478, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(GOLDEN_SPICE, Buffalo_2_1);
		GROWTH_CAPABLE_MONSTERS.put(21479, temp);
		GROWTH_CAPABLE_MONSTERS.put(21481, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(GOLDEN_SPICE, Buffalo_2_2);
		GROWTH_CAPABLE_MONSTERS.put(21480, temp);
		GROWTH_CAPABLE_MONSTERS.put(21482, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(CRYSTAL_SPICE, Buffalo_2_1);
		GROWTH_CAPABLE_MONSTERS.put(21483, temp);
		GROWTH_CAPABLE_MONSTERS.put(21485, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(CRYSTAL_SPICE, Buffalo_2_2);
		GROWTH_CAPABLE_MONSTERS.put(21484, temp);
		GROWTH_CAPABLE_MONSTERS.put(21486, temp);

		// Alpen Cougar
		temp = new GrowthCapableMob(0, 100);
		temp.addMobs(GOLDEN_SPICE, Cougar_0_Gold);
		temp.addMobs(CRYSTAL_SPICE, Cougar_0_Crystal);
		GROWTH_CAPABLE_MONSTERS.put(21489, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(GOLDEN_SPICE, Cougar_1_Gold_1);
		GROWTH_CAPABLE_MONSTERS.put(21490, temp);
		GROWTH_CAPABLE_MONSTERS.put(21492, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(GOLDEN_SPICE, Cougar_1_Gold_2);
		GROWTH_CAPABLE_MONSTERS.put(21491, temp);
		GROWTH_CAPABLE_MONSTERS.put(21493, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(CRYSTAL_SPICE, Cougar_1_Crystal_1);
		GROWTH_CAPABLE_MONSTERS.put(21494, temp);
		GROWTH_CAPABLE_MONSTERS.put(21496, temp);

		temp = new GrowthCapableMob(1, 40);
		temp.addMobs(CRYSTAL_SPICE, Cougar_1_Crystal_2);
		GROWTH_CAPABLE_MONSTERS.put(21495, temp);
		GROWTH_CAPABLE_MONSTERS.put(21497, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(GOLDEN_SPICE, Cougar_2_1);
		GROWTH_CAPABLE_MONSTERS.put(21498, temp);
		GROWTH_CAPABLE_MONSTERS.put(21500, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(GOLDEN_SPICE, Cougar_2_2);
		GROWTH_CAPABLE_MONSTERS.put(21499, temp);
		GROWTH_CAPABLE_MONSTERS.put(21501, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(CRYSTAL_SPICE, Cougar_2_1);
		GROWTH_CAPABLE_MONSTERS.put(21502, temp);
		GROWTH_CAPABLE_MONSTERS.put(21504, temp);

		temp = new GrowthCapableMob(2, 25);
		temp.addMobs(CRYSTAL_SPICE, Cougar_2_2);
		GROWTH_CAPABLE_MONSTERS.put(21503, temp);
		GROWTH_CAPABLE_MONSTERS.put(21505, temp);

		// Tiny Baby Buffalo, Cougar and Kookaburra
		// @formatter:off
		int[][] Tiny_Buffalo = new int[][] {new int[] { 16019, 16019 }, new int[] { TRAINED_TINY_BABY_BUFFALO, TRAINED_TINY_BABY_BUFFALO }};
		int[][] Tiny_Cougar = new int[][] {new int[] { 16021, 16021 }, new int[] { TRAINED_TINY_BABY_COUGAR, TRAINED_TINY_BABY_COUGAR }};
		int[][] Tiny_Kookaburra = new int[][] {new int[] { 16023, 16023 }, new int[] { TRAINED_TINY_BABY_KOOKABURRA, TRAINED_TINY_BABY_KOOKABURRA }};
		// @formatter:on
		temp = new GrowthCapableMob(2, 100);
		temp.addMobs(GOLDEN_SPICE, Tiny_Buffalo);
		GROWTH_CAPABLE_MONSTERS.put(16019, temp);
		temp = new GrowthCapableMob(2, 100);
		temp.addMobs(GOLDEN_SPICE, Tiny_Cougar);
		GROWTH_CAPABLE_MONSTERS.put(16021, temp);
		temp = new GrowthCapableMob(2, 100);
		temp.addMobs(GOLDEN_SPICE, Tiny_Kookaburra);
		GROWTH_CAPABLE_MONSTERS.put(16023, temp);
	}

	/**
	 * Handles specific events for feedable beasts.<br>
	 * This method processes the polymorph transformation of a Mad Cow.<br>
	 * It removes old data and spawns the new entity when triggered.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} instance involved in the event.
	 * @param player The {@code Player} who triggered the action.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("polymorph Mad Cow") && (npc != null) && (player != null) && MAD_COW_POLYMORPH.containsKey(npc.getId()))
		{
			// Remove the feed info from the previous mob.
			int objectId = npc.getObjectId();
			int playerObjectId = player.getObjectId();
			if (FEED_INFO.get(objectId) == playerObjectId)
			{
				FEED_INFO.remove(objectId);
			}

			// Despawn the mad cow.
			npc.deleteMe();

			// Spawn the new mob.
			Npc nextNpc = addSpawn(MAD_COW_POLYMORPH.get(npc.getId()).Value, npc).asAttackable();

			// Register the player in the feedinfo for the mob that just spawned.
			FEED_INFO.put(nextNpc.getObjectId(), playerObjectId);
			nextNpc.setRunning();
			nextNpc.addDamageHate(player, 0, 99999);
			nextNpc.getAI().setIntentionAttack(player);
		}
	}

	/**
	 * Handles the evolution and spawning of the next {@code Npc} after feeding.<br>
	 * It determines the new monster type based on growth levels and player class.<br>
	 * The method deletes the current entity and creates a new one at the same location.<br>
	 * It also manages quest rewards and tamed beast logic if applicable.
	 * @param npc The current {@code Npc} being fed.
	 * @param growthLevel The current level of growth for the monster.
	 * @param player The {@code Player} who performed the feeding action.
	 * @param food The type of food used to trigger the evolution.
	 */
	private void spawnNext(Npc npc, int growthLevel, Player player, int food)
	{
		if (npc.isScriptValue(1))
		{
			return;
		}

		npc.setScriptValue(1);

		if (!npc.isSpawned())
		{
			return;
		}

		int npcId = npc.getId();
		int nextNpcId = 0;

		// find the next mob to spawn, based on the current npcId, growthlevel, and food.
		if (growthLevel == 2)
		{
			// if tamed, the mob that will spawn depends on the class type (fighter/mage) of the player!
			if (getRandom(2) == 0)
			{
				if (player.getPlayerClass().isMage())
				{
					nextNpcId = GROWTH_CAPABLE_MONSTERS.get(npcId).getMob(food, 1, 1);
				}
				else
				{
					nextNpcId = GROWTH_CAPABLE_MONSTERS.get(npcId).getMob(food, 1, 0);
				}
			}
			else
			{
				// if not tamed, there is a small chance that have "mad cow" disease.
				// that is a stronger-than-normal animal that attacks its feeder
				if (getRandom(5) == 0)
				{
					nextNpcId = GROWTH_CAPABLE_MONSTERS.get(npcId).getMob(food, 0, 1);
				}
				else
				{
					nextNpcId = GROWTH_CAPABLE_MONSTERS.get(npcId).getMob(food, 0, 0);
				}
			}
		}
		else
		{
			// all other levels of growth are straight-forward
			nextNpcId = GROWTH_CAPABLE_MONSTERS.get(npcId).getRandomMob(food);
		}

		// remove the feedinfo of the mob that got despawned, if any
		int objectId = npc.getObjectId();
		if (FEED_INFO.containsKey(objectId) && (FEED_INFO.get(objectId) == player.getObjectId()))
		{
			FEED_INFO.remove(objectId);
		}

		// Despawn the old mob; TODO: Is this the same code fixed?
		// @formatter:off
		/*
		 * if (_GrowthCapableMobs.get(npcId).getGrowthLevel() == 0)
			{
				npc.deleteMe();
			}
			else
		{
		 */
		npc.deleteMe();

		// }
		// @formatter:on

		// if this is finally a trained mob, then despawn any other trained mobs that the
		// player might have and initialize the Tamed Beast.
		if (ArrayUtil.contains(TAMED_BEASTS, nextNpcId))
		{
			List<TamedBeast> trainedBeasts = player.getTrainedBeasts();
			if ((trainedBeasts != null) && !trainedBeasts.isEmpty())
			{
				foreach (TamedBeast oldTrained in Each(trainedBeasts))
				{
					oldTrained.deleteMe();
				}
			}

			TamedBeast nextNpc = new TamedBeast(nextNpcId, player, food - FOODSKILLDIFF, npc.getX(), npc.getY(), npc.getZ(), false);
			nextNpc.setRunning();
			Q00020_BringUpWithLove.checkJewelOfInnocence(player.Q);
			Q00655_AGrandPlanForTamingWildBeasts.checkCrystalofPurity(player.Q);

			// also, perform a rare random chat
			if (getRandom(20) == 0)
			{
				NpcStringId message = (NpcStringId) getRandom(2024, 2029);
				NpcSay packet = new NpcSay(nextNpc, ChatType.GENERAL, message);
				if (message.getParamCount() > 0) // player name, $s1
				{
					packet.addStringParameter(player.getName());
				}
				npc.broadcastPacket(packet);
			}
			// @formatter:off
			/*
			TODO: The tamed beast consumes one golden/crystal spice
			every 60 seconds with an initial delay of 60 seconds
			if (tamed beast exists and is alive)
			{
				if (player has 1+ golden/crystal spice)
				{
					take one golden/crystal spice;
					say random NpcString(getRandom(2029, 2038));
				}
			}
			*/
			// @formatter:on
		}
		else
		{
			// if not trained, the newly spawned mob will automatically be aggro against its feeder
			// (what happened to "never bite the hand that feeds you" anyway?!)
			Npc nextNpc = addSpawn(nextNpcId, npc).asAttackable();

			if (MAD_COW_POLYMORPH.containsKey(nextNpcId))
			{
				startScriptTimer("polymorph Mad Cow", 10000, nextNpc, player);
			}

			// register the player in the feedinfo for the mob that just spawned
			FEED_INFO.put(nextNpc.getObjectId(), player.getObjectId());
			nextNpc.setRunning();
			nextNpc.addDamageHate(player, 0, 99999);
			nextNpc.getAI().setIntentionAttack(player);
		}
	}

	/**
	 * Handles the logic when a player uses a specific skill on an NPC.<br>
	 * This method checks if the NPC is a feedable beast and applies growth mechanics.<br>
	 * It manages food consumption, social actions, and random growth chances.
	 * @param npc The {@code Npc} being targeted by the skill.
	 * @param caster The {@code Player} who performed the action.
	 * @param skill The {@code Skill} used to interact with the NPC.
	 * @param targets A {@code List} of {@code WorldObject} entities affected by the skill.
	 * @param isSummon A {@code boolean} indicating if the skill was a summon.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		// This behavior is only run when the target of skill is the passed npc (chest).
		// I.e. when the player is attempting to open the chest using a skill.
		if (!targets.contains(npc))
		{
			return;
		}

		// Check if the npc and skills used are valid for this script. Exit if invalid.
		int skillId = skill.getId();
		// Check if the npc and skills used are valid for this script. Exit if invalid.
		if ((skillId != SKILL_GOLDEN_SPICE) && (skillId != SKILL_CRYSTAL_SPICE))
		{
			return;
		}

		int npcId = npc.getId();

		// First gather some values on local variables.
		int objectId = npc.getObjectId();
		int growthLevel = 3; // If a mob is in FEEDABLE_BEASTS but not in _GrowthCapableMobs, then it's at max growth (3).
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

		FEED_INFO.put(objectId, caster.getObjectId());

		int food = 0;
		switch (skillId)
		{
			case SKILL_GOLDEN_SPICE:
			{
				food = GOLDEN_SPICE;
				break;
			}
			default: // if (skillId == SKILL_CRYSTAL_SPICE)
			{
				food = CRYSTAL_SPICE;
				break;
			}
		}

		// Display the social action of the beast eating the food.
		npc.broadcastSocialAction(2);

		// If this pet can't grow, it's all done.
		GrowthCapableMob growthData2 = GROWTH_CAPABLE_MONSTERS.get(npcId);
		if (growthData2 != null)
		{
			// Do nothing if this monster doesn't eat the specified food (food gets consumed but has no effect).
			if (growthData2.getMob(food, 0, 0) == 0)
			{
				return;
			}

			// Rare random talk...
			if (getRandom(20) == 0)
			{
				NpcStringId message = getRandomEntry(TEXT[growthLevel]);
				NpcSay packet = new NpcSay(npc, ChatType.GENERAL, message);
				if (message.getParamCount() > 0) // player name, $s1
				{
					packet.addStringParameter(caster.getName());
				}

				npc.broadcastPacket(packet);
			}

			if ((growthLevel > 0) && (FEED_INFO.get(objectId) != caster.getObjectId()))
			{
				// Check if this is the same player as the one who raised it from growth 0.
				// If no, then do not allow a chance to raise the pet (food gets consumed but has no effect).
				return;
			}

			// Polymorph the mob, with a certain chance, given its current growth level
			if (getRandom(100) < growthData2.getChance())
			{
				spawnNext(npc, growthLevel, caster, food);
			}
		}
		else if (ArrayUtil.contains(TAMED_BEASTS, npcId) && (npc is TamedBeast))
		{
			TamedBeast beast = (TamedBeast) npc;
			if (skillId == beast.getFoodType())
			{
				beast.onReceiveFood();
				NpcStringId message = getRandomEntry(TAMED_TEXT);
				NpcSay packet = new NpcSay(npc, ChatType.GENERAL, message);
				if (message.getParamCount() > 0)
				{
					packet.addStringParameter(caster.getName());
				}

				beast.broadcastPacket(packet);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It removes the feeding information for the specific {@code Npc}.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon Indicates if the kill was performed by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		// remove the feedinfo of the mob that got killed, if any
		int objectId = npc.getObjectId();
		if (FEED_INFO.containsKey(objectId))
		{
			FEED_INFO.remove(objectId);
		}
	}

	/**
	 * This is the entry point for the {@code FeedableBeasts} class.<br>
	 * It initializes a new instance of the script.
	 * @param args The command line arguments passed to the application.
	 */

}
