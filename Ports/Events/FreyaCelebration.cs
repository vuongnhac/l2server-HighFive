#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code FreyaCelebration} event.<br>
 * This class manages the logic and behaviors associated with the celebration.
 */
internal class FreyaCelebration : LongTimeEvent
{
	// NPC
	private const int FREYA = 13296;

	// Items
	private const int FREYA_POTION = 15440;
	private const int FREYA_GIFT = 17138;

	// Misc
	private const string RESET_VAR = "FreyaCelebration";
	private const int HOURS = 20;

	private static readonly int[] SKILLS = new int[] {
		9150,
		9151,
		9152,
		9153,
		9154,
		9155,
		9156
	};

	private static readonly NpcStringId[] FREYA_TEXT = new NpcStringId[] {
		NpcStringId.EVEN_THOUGH_YOU_BRING_SOMETHING_CALLED_A_GIFT_AMONG_YOUR_HUMANS_IT_WOULD_JUST_BE_PROBLEMATIC_FOR_ME,
		NpcStringId.I_JUST_DON_T_KNOW_WHAT_EXPRESSION_I_SHOULD_HAVE_IT_APPEARED_ON_ME_ARE_HUMAN_S_EMOTIONS_LIKE_THIS_FEELING,
		NpcStringId.THE_FEELING_OF_THANKS_IS_JUST_TOO_MUCH_DISTANT_MEMORY_FOR_ME,
		NpcStringId.BUT_I_KIND_OF_MISS_IT_LIKE_I_HAD_FELT_THIS_FEELING_BEFORE,
		NpcStringId.I_AM_ICE_QUEEN_FREYA_THIS_FEELING_AND_EMOTION_ARE_NOTHING_BUT_A_PART_OF_MELISSA_A_MEMORIES
	};

	/**
	 * Initializes the {@code FreyaCelebration} event configuration.<br>
	 * This constructor registers the required NPC IDs and interaction triggers.
	 */
	private FreyaCelebration()
	{
		addStartNpc(FREYA);
		addFirstTalkId(FREYA);
		addTalkId(FREYA);
		addSkillSeeId(FREYA);
		addVariableToClear(RESET_VAR);
	}

	/**
	 * Handles specific event logic for the Freya Celebration.<br>
	 * This method processes actions like giving potions based on player inventory and cooldowns.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		if (@event.equalsIgnoreCase("give_potion"))
		{
			if (getQuestItemsCount(player, Inventory.ADENA_ID) > 1)
			{
				long currentTime = JSystem.currentTimeMillis();
				long reuseTime = player.getVariables().getLong(RESET_VAR, 0);
				if (currentTime > reuseTime)
				{
					takeItems(player, Inventory.ADENA_ID, 1);
					giveItems(player, FREYA_POTION, 1);
					player.getVariables().set(RESET_VAR, currentTime + (HOURS * 3600000));
				}
				else
				{
					long remainingTime = (reuseTime - currentTime) / 1000;
					int hours = (int) (remainingTime / 3600);
					int minutes = (int) ((remainingTime % 3600) / 60);
					SystemMessage sm = new SystemMessage(SystemMessageId.S1_WILL_BE_AVAILABLE_FOR_RE_USE_AFTER_S2_HOUR_S_S3_MINUTE_S);
					sm.addItemName(FREYA_POTION);
					sm.addInt(hours);
					sm.addInt(minutes);
					player.sendPacket(sm);
				}
			}
			else
			{
				SystemMessage sm = new SystemMessage(SystemMessageId.S2_UNIT_S_OF_THE_ITEM_S1_IS_ARE_REQUIRED);
				sm.addItemName(Inventory.ADENA_ID);
				sm.addInt(1);
				player.sendPacket(sm);
			}
		}

		return null;
	}

	/**
	 * Handles the logic when an {@code Npc} sees a specific skill being used.<br>
	 * This method checks if the {@code npc} is Freya and rewards the {@code caster} with a gift.<br>
	 * It also triggers random dialogue based on the skill used.
	 */
	public override void onSkillSee(Npc npc, Player caster, Skill skill, List<WorldObject> targets, bool isSummon)
	{
		if ((caster == null) || (npc == null))
		{
			return;
		}

		if ((npc.getId() == FREYA) && targets.contains(npc) && ArrayUtil.contains(SKILLS, skill.getId()))
		{
			if (getRandom(100) < 5)
			{
				CreatureSay cs = new CreatureSay(npc, ChatType.NPC_GENERAL, NpcStringId.DEAR_S1_THINK_OF_THIS_AS_MY_APPRECIATION_FOR_THE_GIFT_TAKE_THIS_WITH_YOU_THERE_S_NOTHING_STRANGE_ABOUT_IT_IT_S_JUST_A_BIT_OF_MY_CAPRICIOUSNESS);
				cs.addStringParameter(caster.getName());

				npc.broadcastPacket(cs);

				caster.addItem(ItemProcessType.REWARD, FREYA_GIFT, 1, npc, true);
			}
			else if (getRandom(10) < 2)
			{
				npc.broadcastPacket(new CreatureSay(npc, ChatType.NPC_GENERAL, getRandomEntry(FREYA_TEXT)));
			}
		}
	}

	/**
	 * Handles the initial interaction between a {@code Player} and an {@code Npc}.<br>
	 * This method is triggered when a player speaks to the NPC for the first time.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return "13296.htm";
	}

}
