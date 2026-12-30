#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the class pack checkers summoned by the Equipment Set Pack tickets.<br>
 * The checker reads the class of the character that summoned it, hands over the pack of that class and leaves.
 * @author Mobius
 */
internal class EquipmentSetPack : WorldScript
{
	// NPCs
	private const int CHECKER_10_DAY = 32702;
	private const int CHECKER_30_DAY = 32703;
	private const int CHECKER_90_DAY = 13284;

	// Packs, in the order of CLASS_CATEGORIES, with the fallback pack last.
	private static readonly int[] PACKS_10_DAY = new int[] {
		15194,
		15195,
		15196,
		15197,
		15198,
		15199,
		15200,
		15210
	};

	private static readonly int[] PACKS_30_DAY = new int[] {
		15201,
		15202,
		15203,
		15204,
		15205,
		15206,
		15207,
		15211
	};

	private static readonly int[] PACKS_90_DAY = new int[] {
		16968,
		16969,
		16970,
		16971,
		16972,
		16973,
		16974,
		16853
	};

	private static readonly CategoryType[] CLASS_CATEGORIES = new CategoryType[] {
		CategoryType.RECOM_KNIGHT_GROUP,
		CategoryType.RECOM_MAGIC_GROUP,
		CategoryType.RECOM_WARRIOR_GROUP,
		CategoryType.RECOM_ROGUE_GROUP,
		CategoryType.RECOM_KAMAEL_GROUP,
		CategoryType.RECOM_ORCF_GROUP,
		CategoryType.RECOM_ORCM_GROUP
	};

	// Misc
	private const int GIVE_DELAY = 100;
	private const int DESPAWN_DELAY = 5000;

	private EquipmentSetPack()
	{
		addSpawnId(CHECKER_10_DAY, CHECKER_30_DAY, CHECKER_90_DAY);
	}

	/**
	 * Hands the pack of the summoner's class over, then removes the checker.
	 * @param event The timer name.
	 * @param npc The checker.
	 * @param player Unused.
	 */
	public override void onTimerEvent(string @event, Npc npc, Player player)
	{
		if (npc == null)
		{
			return;
		}

		switch (@event)
		{
			case "give":
			{
				Creature summoner = npc.getSummoner()?.asCreature();
				if ((summoner == null) || !summoner.isPlayer())
				{
					break;
				}

				Player owner = summoner.asPlayer();
				int[] packs = getPacks(npc.getId());
				int packIndex = CLASS_CATEGORIES.Length; // The fallback pack.
				for (int i = 0; i < CLASS_CATEGORIES.Length; i++)
				{
					if (owner.isInCategory(CLASS_CATEGORIES[i]))
					{
						packIndex = i;
						break;
					}
				}

				giveItems(owner, packs[packIndex], 1);
				break;
			}
			case "despawn":
			{
				npc.deleteMe();
				break;
			}
		}
	}

	/**
	 * Starts the pack and despawn timers of a summoned checker.<br>
	 * SummonNpc sets the summoner only after the spawn event, so the pack is handed over by a short timer.
	 * @param npc The checker that was just summoned.
	 */
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("give", GIVE_DELAY, npc);
		startScriptTimer("despawn", DESPAWN_DELAY, npc);
	}

	/**
	 * Returns the pack table of a checker.
	 * @param npcId The checker id.
	 * @return The pack ids of that ticket.
	 */
	private int[] getPacks(int npcId)
	{
		switch (npcId)
		{
			case CHECKER_30_DAY:
			{
				return PACKS_30_DAY;
			}
			case CHECKER_90_DAY:
			{
				return PACKS_90_DAY;
			}
			default:
			{
				return PACKS_10_DAY;
			}
		}
	}

}
