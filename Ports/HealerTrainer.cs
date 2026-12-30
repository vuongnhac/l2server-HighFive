#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for healer trainers.<br>
 * It manages how these NPCs interact with players to teach healing skills.
 * @author Zoey76
 */
internal class HealerTrainer : WorldScript
{
	// NPC
	// @formatter:off
	private static readonly int[] HEALER_TRAINERS = new int[] {
		30022, 30030, 30032, 30036, 30067, 30068, 30116, 30117, 30118, 30119,
		30144, 30145, 30188, 30194, 30293, 30330, 30375, 30377, 30464, 30473,
		30476, 30680, 30701, 30720, 30721, 30858, 30859, 30860, 30861, 30864,
		30906, 30908, 30912, 31280, 31281, 31287, 31329, 31330, 31335, 31969,
		31970, 31976, 32155, 32162
	};
	// @formatter:on

	// Misc
	private const int MIN_LEVEL = 76;
	private const int MIN_CLASS_LEVEL = 3;

	/**
	 * Private constructor for the {@code HealerTrainer} class.<br>
	 * This constructor initializes the script by registering NPCs and talk IDs.
	 */
	private HealerTrainer()
	{
		addStartNpc(HEALER_TRAINERS);
		addTalkId(HEALER_TRAINERS);
		addFirstTalkId(HEALER_TRAINERS);
	}

	/**
	 * Handles specific events for the healer trainer script.<br>
	 * It processes skill transfers and cleansing based on player requirements.
	 * @param event The name of the event to trigger.
	 * @param npc The {@code Npc} interacting with the player.
	 * @param player The {@code Player} interacting with the NPC.
	 * @return The name of the HTML file to display or {@code null}.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "30864.html":
			case "30864-1.html":
			{
				htmltext = @event;
				break;
			}
			case "SkillTransfer":
			{
				htmltext = "main.html";
				break;
			}
			case "SkillTransferLearn":
			{
				PlayerClass playerClass = player.getPlayerClass();
				if (!npc.getTemplate().canTeach(playerClass))
				{
					htmltext = npc.getId() + "-noteach.html";
					break;
				}

				if ((player.getLevel() < MIN_LEVEL) || (playerClass.level() < MIN_CLASS_LEVEL))
				{
					htmltext = "learn-lowlevel.html";
					break;
				}

				AcquireSkillList asl = new AcquireSkillList(AcquireSkillType.TRANSFER);
				int count = 0;
				foreach (SkillLearn skillLearn in Each(SkillTreeData.getInstance().getAvailableTransferSkills(player)))
				{
					if (SkillData.getInstance().getSkill(skillLearn.getSkillId(), skillLearn.getSkillLevel()) != null)
					{
						count++;
						asl.addSkill(skillLearn.getSkillId(), skillLearn.getSkillLevel(), skillLearn.getSkillLevel(), skillLearn.getLevelUpSp(), 0);
					}
				}

				if (count > 0)
				{
					player.sendPacket(asl);
				}
				else
				{
					player.sendPacket(SystemMessageId.THERE_ARE_NO_OTHER_SKILLS_TO_LEARN);
				}
				break;
			}
			case "SkillTransferCleanse":
			{
				PlayerClass playerClass = player.getPlayerClass();
				if (!npc.getTemplate().canTeach(playerClass))
				{
					htmltext = "cleanse-no.html";
					break;
				}

				if ((player.getLevel() < MIN_LEVEL) || (playerClass.level() < MIN_CLASS_LEVEL))
				{
					htmltext = "cleanse-no.html";
					break;
				}

				if (player.getAdena() < PlayerConfig.FEE_DELETE_TRANSFER_SKILLS)
				{
					player.sendPacket(SystemMessageId.YOU_CANNOT_RESET_THE_SKILL_LINK_BECAUSE_THERE_IS_NOT_ENOUGH_ADENA);
					break;
				}

				if (hasTransferSkillItems(player))
				{
					// Come back when you have used all transfer skill items for this class.
					htmltext = "cleanse-no_skills.html";
				}
				else
				{
					bool hasSkills = false;
					ICollection<SkillLearn> skills = SkillTreeData.getInstance().getTransferSkillTree(playerClass).values();
					foreach (SkillLearn skillLearn in Each(skills))
					{
						Skill skill = player.getKnownSkill(skillLearn.getSkillId());
						if (skill != null)
						{
							player.removeSkill(skill);
							foreach (ItemHolder item in Each(skillLearn.getRequiredItems()))
							{
								player.addItem(ItemProcessType.REFUND, item.getId(), item.getCount(), npc, true);
							}

							hasSkills = true;
						}
					}

					// Adena gets reduced once.
					if (hasSkills)
					{
						player.reduceAdena(ItemProcessType.FEE, PlayerConfig.FEE_DELETE_TRANSFER_SKILLS, npc, true);
					}
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Checks if the player has a specific skill transfer item.<br>
	 * The required item depends on the player's class.<br>
	 * It returns {@code true} if the item is found in the inventory.
	 * @param player The {@code Player} to check.
	 * @return {@code true} if the item exists, otherwise {@code false}.
	 */
	private bool hasTransferSkillItems(Player player)
	{
		int itemId;
		switch (player.getPlayerClass())
		{
			case PlayerClass.CARDINAL:
			{
				itemId = 15307;
				break;
			}
			case PlayerClass.EVA_SAINT:
			{
				itemId = 15308;
				break;
			}
			case PlayerClass.SHILLIEN_SAINT:
			{
				itemId = 15309;
				break;
			}
			default:
			{
				itemId = -1;
				break;
			}
		}

		return (player.getInventory().getInventoryItemCount(itemId, -1) > 0);
	}

	/**
	 * Handles the initial interaction between a {@code Player} and an {@code Npc}.<br>
	 * It returns the filename for the dialogue window.
	 * @param npc The {@code Npc} that is being interacted with.
	 * @param player The {@code Player} who initiated the conversation.
	 * @return A {@code String} representing the path to the HTML file.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}

	/**
	 * This is the entry point for the {@code HealerTrainer} class.<br>
	 * It initializes a new instance of the trainer script.
	 * @param args The command line arguments passed to the program.
	 */

}
