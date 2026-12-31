#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for the {@code GiftOfVitality} event.<br>
 * This class manages the logic and behaviors associated with this specific long-time event.
 */
internal class GiftOfVitality : LongTimeEvent
{
	// NPC
	private const int STEVE_SHYAGEL = 4306;

	// Skills
	private static readonly SkillHolder GIFT_OF_VITALITY = new SkillHolder(23179, 1);
	private static readonly SkillHolder JOY_OF_VITALITY = new SkillHolder(23180, 1);

	private static readonly SkillHolder[] FIGHTER_SKILLS = new SkillHolder[] {
		new SkillHolder(5627, 1), // Wind Walk
		new SkillHolder(5628, 1), // Shield
		new SkillHolder(5637, 1), // Magic Barrier
		new SkillHolder(5629, 1), // Bless the Body
		new SkillHolder(5630, 1), // Vampiric Rage
		new SkillHolder(5631, 1), // Regeneration
		new SkillHolder(5632, 1), // Haste
	};

	private static readonly SkillHolder[] MAGE_SKILLS = new SkillHolder[] {
		new SkillHolder(5627, 1), // Wind Walk
		new SkillHolder(5628, 1), // Shield
		new SkillHolder(5637, 1), // Magic Barrier
		new SkillHolder(5633, 1), // Bless the Soul
		new SkillHolder(5634, 1), // Acumen
		new SkillHolder(5635, 1), // Concentration
		new SkillHolder(5636, 1), // Empower
	};

	private static readonly SkillHolder[] SERVITOR_SKILLS = new SkillHolder[] {
		new SkillHolder(5627, 1), // Wind Walk
		new SkillHolder(5628, 1), // Shield
		new SkillHolder(5637, 1), // Magic Barrier
		new SkillHolder(5629, 1), // Bless the Body
		new SkillHolder(5633, 1), // Bless the Soul
		new SkillHolder(5630, 1), // Vampiric Rage
		new SkillHolder(5634, 1), // Acumen
		new SkillHolder(5631, 1), // Regeneration
		new SkillHolder(5635, 1), // Concentration
		new SkillHolder(5632, 1), // Haste
		new SkillHolder(5636, 1), // Empower
	};

	// Misc
	private const int HOURS = 5; // Reuse between buffs
	private const int MIN_LEVEL = 75;
	private const string REUSE = "GiftOfVitality" + "_reuse";

	/**
	 * Private constructor for the {@code GiftOfVitality} class.<br>
	 * This constructor initializes the event by registering the required NPC IDs.
	 */
	private GiftOfVitality()
	{
		addStartNpc(STEVE_SHYAGEL);
		addFirstTalkId(STEVE_SHYAGEL);
		addTalkId(STEVE_SHYAGEL);
		addVariableToClear(REUSE);
	}

	/**
	 * Handles specific event logic for the Gift of Vitality system.<br>
	 * It processes vitality rewards, player buffs, and summoner buffs based on the provided event type.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = @event;
		switch (@event)
		{
			case "vitality":
			{
				long reuse = player.getVariables().getLong(REUSE, 0);
				if (reuse > JSystem.currentTimeMillis())
				{
					long remainingTime = (reuse - JSystem.currentTimeMillis()) / 1000;
					int hours = (int) (remainingTime / 3600);
					int minutes = (int) ((remainingTime % 3600) / 60);
					SystemMessage sm = new SystemMessage(SystemMessageId.S1_WILL_BE_AVAILABLE_FOR_RE_USE_AFTER_S2_HOUR_S_S3_MINUTE_S);
					sm.addSkillName(23179);
					sm.addInt(hours);
					sm.addInt(minutes);
					player.sendPacket(sm);
					htmltext = "4306-notime.htm";
				}
				else
				{
					player.doCast(GIFT_OF_VITALITY.getSkill());
					SkillCaster.triggerCast(player, player, JOY_OF_VITALITY.getSkill());
					player.getVariables().set(REUSE, JSystem.currentTimeMillis() + (HOURS * 3600000));
					htmltext = "4306-okvitality.htm";
				}
				break;
			}
			case "memories_player":
			{
				if (player.getLevel() <= MIN_LEVEL)
				{
					htmltext = "4306-nolevel.htm";
				}
				else
				{
					SkillHolder[] skills = (player.isMageClass()) ? MAGE_SKILLS : FIGHTER_SKILLS;
					npc.setTarget(player);
					foreach (SkillHolder sk in Each(skills))
					{
						npc.doCast(sk.getSkill());
					}

					htmltext = "4306-okbuff.htm";
				}
				break;
			}
			case "memories_summon":
			{
				if (player.getLevel() <= MIN_LEVEL)
				{
					htmltext = "4306-nolevel.htm";
				}
				else if (!player.hasServitor())
				{
					htmltext = "4306-nosummon.htm";
				}
				else
				{
					npc.setTarget(player.getSummon());
					foreach (SkillHolder sk in Each(SERVITOR_SKILLS))
					{
						npc.doCast(sk.getSkill());
					}

					htmltext = "4306-okbuff.htm";
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Returns the dialogue file for the first interaction.<br>
	 * This is used when a {@code Player} speaks to an {@code Npc} for the first time.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return "4306.htm";
	}

	/**
	 * This is the entry point for the {@code GiftOfVitality} class.<br>
	 * It initializes a new instance of the event AI.
	 */

}
