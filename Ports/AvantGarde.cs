#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the {@code AvantGarde} AI logic for players.<br>
 * Manages sub-class certifications, skill learning, and transformation scroll mechanics.
 * @author Zoey76
 */
internal class AvantGarde : WorldScript
{
	// NPC
	private const int AVANT_GARDE = 32323;

	// Items
	// @formatter:off
	private static readonly int[] ITEMS = new int[] {
		10280, 10281, 10282, 10283, 10284, 10285, 10286, 10287, 10288, 10289, 10290, 10291, 10292, 10293, 10294, 10612
	};
	// @formatter:on

	// Misc
	private static readonly string[] QUEST_VAR_NAMES = new string[] {
		"EmergentAbility65-",
		"EmergentAbility70-",
		"ClassAbility75-",
		"ClassAbility80-"
	};

	/**
	 * Initializes the {@code AvantGarde} script.<br>
	 * Registers the required NPC and talk IDs.<br>
	 * Sets up the skill acquisition ID.
	 */
	public AvantGarde()
	{
		addStartNpc(AVANT_GARDE);
		addTalkId(AVANT_GARDE);
		addFirstTalkId(AVANT_GARDE);
		addAcquireSkillId(AVANT_GARDE);
	}

	/**
	 * Handles the logic when a player attempts to acquire a skill.<br>
	 * It displays specific skill lists based on the acquisition type.
	 * @param npc The {@code Npc} interacting with the player.
	 * @param player The {@code Player} attempting to learn the skill.
	 * @param skill The {@code Skill} being acquired.
	 * @param type The {@code AcquireSkillType} category of the skill.
	 */
	public override void onAcquireSkill(Npc npc, Player player, Skill skill, AcquireSkillType type)
	{
		switch (type)
		{
			case AcquireSkillType.TRANSFORM:
			{
				showTransformSkillList(player);
				break;
			}
			case AcquireSkillType.SUBCLASS:
			{
				showSubClassSkillList(player);
				break;
			}
		}
	}

	/**
	 * Handles specific events for the Avant-Garde NPC.<br>
	 * This method processes requests like learning skills, buying items, and canceling certifications.<br>
	 * It returns the HTML content to display based on the player's status and actions.
	 * @param event The name of the event or HTML file being requested.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} instance interacting with the NPC.
	 * @return A {@code String} containing the HTML text to be sent to the client.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "32323-02.html":
			case "32323-02a.html":
			case "32323-02b.html":
			case "32323-02c.html":
			case "32323-05.html":
			case "32323-05a.html":
			case "32323-05no.html":
			case "32323-06.html":
			case "32323-06no.html":
			{
				htmltext = @event;
				break;
			}
			case "LearnTransformationSkill":
			{
				if (RequestAcquireSkill.canTransform(player))
				{
					showTransformSkillList(player);
				}
				else
				{
					htmltext = "32323-03.html";
				}
				break;
			}
			case "BuyTransformationItems":
			{
				if (RequestAcquireSkill.canTransform(player))
				{
					MultisellData.getInstance().separateAndSend(32323001, player, npc, false);
				}
				else
				{
					htmltext = "32323-04.html";
				}
				break;
			}
			case "LearnSubClassSkill":
			{
				if (!RequestAcquireSkill.canTransform(player))
				{
					htmltext = "32323-04.html";
				}

				if (player.isSubClassActive())
				{
					htmltext = "32323-08.html";
				}
				else
				{
					bool hasItems = false;
					foreach (int id in Each(ITEMS))
					{
						if (player.getInventory().getItemByItemId(id) != null)
						{
							hasItems = true;
							break;
						}
					}

					if (hasItems)
					{
						showSubClassSkillList(player);
					}
					else
					{
						htmltext = "32323-08.html";
					}
				}
				break;
			}
			case "CancelCertification":
			{
				if (player.getSubClasses().isEmpty())
				{
					htmltext = "32323-07.html";
				}
				else if (player.isSubClassActive())
				{
					htmltext = "32323-08.html";
				}
				else if (player.getAdena() < PlayerConfig.FEE_DELETE_SUBCLASS_SKILLS)
				{
					htmltext = "32323-08no.html";
				}
				else
				{
					QuestState qs = player.getQuestState("SubClassSkills");
					if (qs == null)
					{
						qs = ScriptManager.getInstance().getScript("SubClassSkills").newQuestState(player);
					}

					int activeCertifications = 0;
					foreach (string varName in Each(QUEST_VAR_NAMES))
					{
						for (int i = 1; i <= PlayerConfig.MAX_SUBCLASS; i++)
						{
							string qvar = player.getVariables().getString(varName + i, "0");
							if (!qvar.isEmpty() && (qvar.endsWith(";") || !qvar.equals("0")))
							{
								activeCertifications++;
							}
						}
					}

					if (activeCertifications == 0)
					{
						htmltext = "32323-10no.html";
					}
					else
					{
						foreach (string varName in Each(QUEST_VAR_NAMES))
						{
							for (int i = 1; i <= PlayerConfig.MAX_SUBCLASS; i++)
							{
								string qvarName = varName + i;
								string qvar = player.getVariables().getString(qvarName, "0");
								if (qvar.endsWith(";"))
								{
									string skillIdVar = qvar.replace(";", "");
									if (StringUtil.isNumeric(skillIdVar))
									{
										int skillId = JInteger.parseInt(skillIdVar);
										Skill sk = SkillData.getInstance().getSkill(skillId, 1);
										if (sk != null)
										{
											player.removeSkill(sk);
											player.getVariables().set(qvarName, "0");
										}
									}
									else
									{
										LOGGER.warning("Invalid Sub-Class Skill Id: " + skillIdVar + " for " + player + "!");
									}
								}
								else if (!qvar.isEmpty() && !qvar.equals("0"))
								{
									if (StringUtil.isNumeric(qvar))
									{
										int itemObjId = JInteger.parseInt(qvar);
										Item itemInstance = player.getInventory().getItemByObjectId(itemObjId);
										if (itemInstance != null)
										{
											player.destroyItem(ItemProcessType.DESTROY, itemObjId, 1, player, false);
										}
										else
										{
											itemInstance = player.getWarehouse().getItemByObjectId(itemObjId);
											if (itemInstance != null)
											{
												LOGGER.warning("Somehow " + player.getName() + " put a certification book into warehouse!");
												player.getWarehouse().destroyItem(ItemProcessType.DESTROY, itemInstance, 1, player, false);
											}
											else
											{
												LOGGER.warning("Somehow " + player.getName() + " deleted a certification book!");
											}
										}

										player.getVariables().set(qvarName, "0");
									}
									else
									{
										LOGGER.warning("Invalid item object Id: " + qvar + " for " + player + "!");
									}
								}
							}
						}

						player.reduceAdena(ItemProcessType.FEE, PlayerConfig.FEE_DELETE_SUBCLASS_SKILLS, npc, true);
						htmltext = "32323-09no.html";
						player.sendSkillList();
					}

					// Let's consume all certification books, even those not present in database.
					foreach (int itemId in Each(ITEMS))
					{
						Item item = player.getInventory().getItemByItemId(itemId);
						if (item != null)
						{
							LOGGER.warning(GetType().Name + ": " + player + " had 'extra' certification skill books while cancelling sub-class certifications!");
							player.destroyItem(ItemProcessType.DESTROY, item, npc, false);
						}
					}
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Handles the initial interaction between a {@code Player} and an {@code Npc}.<br>
	 * This method returns the path to the HTML file displayed during the first dialogue.
	 * @param npc The {@code Npc} entity that is being interacted with.
	 * @param player The {@code Player} entity who initiated the conversation.
	 * @return A {@code String} representing the name of the HTML file to display.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return "32323-01.html";
	}

	/**
	 * Handles the interaction when a {@code Player} talks to an {@code Npc}.<br>
	 * This method returns the path to the HTML file for the dialogue.
	 * @param npc The {@code Npc} being interacted with.
	 * @param talker The {@code Player} who initiated the conversation.
	 * @return A {@code String} representing the name of the HTML file to display.
	 */
	public override string onTalk(Npc npc, Player talker)
	{
		return "32323-01.html";
	}

	/**
	 * Displays the list of available sub-class skills to a player.<br>
	 * It retrieves valid skills from {@code SkillTreeData}.<br>
	 * If no skills are found, it sends a system message to the player.
	 * @param player The {@code Player} who will receive the skill list.
	 */
	public void showSubClassSkillList(Player player)
	{
		List<SkillLearn> subClassSkills = SkillTreeData.getInstance().getAvailableSubClassSkills(player);
		AcquireSkillList asl = new AcquireSkillList(AcquireSkillType.SUBCLASS);
		int count = 0;

		foreach (SkillLearn s in Each(subClassSkills))
		{
			int skillId = s.getSkillId();
			int skillLevel = s.getSkillLevel();
			if (SkillData.getInstance().getSkill(skillId, skillLevel) != null)
			{
				count++;
				asl.addSkill(skillId, skillLevel, skillLevel, 0, 0);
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
	}

	/**
	 * Displays the list of available transformation skills to the player.<br>
	 * It checks for learnable skills based on the current character data.<br>
	 * If no skills are available, it sends a message regarding the required level.<br>
	 * Otherwise, it sends an {@code AcquireSkillList} packet containing all valid skills.
	 * @param player The {@code Player} who will receive the skill list or notification.
	 */
	public void showTransformSkillList(Player player)
	{
		List<SkillLearn> skills = SkillTreeData.getInstance().getAvailableTransformSkills(player);
		AcquireSkillList asl = new AcquireSkillList(AcquireSkillType.TRANSFORM);
		int counts = 0;

		foreach (SkillLearn s in Each(skills))
		{
			if (SkillData.getInstance().getSkill(s.getSkillId(), s.getSkillLevel()) != null)
			{
				counts++;
				asl.addSkill(s.getSkillId(), s.getSkillLevel(), s.getSkillLevel(), s.getLevelUpSp(), 0);
			}
		}

		if (counts == 0)
		{
			int minlevel = SkillTreeData.getInstance().getMinLevelForNewSkill(player, SkillTreeData.getInstance().getTransformSkillTree());
			if (minlevel > 0)
			{
				// No more skills to learn, come back when you level.
				SystemMessage sm = new SystemMessage(SystemMessageId.YOU_DO_NOT_HAVE_ANY_FURTHER_SKILLS_TO_LEARN_COME_BACK_WHEN_YOU_HAVE_REACHED_LEVEL_S1);
				sm.addInt(minlevel);
				player.sendPacket(sm);
			}
			else
			{
				player.sendPacket(SystemMessageId.THERE_ARE_NO_OTHER_SKILLS_TO_LEARN);
			}
		}
		else
		{
			player.sendPacket(asl);
		}
	}

	/**
	 * This is the entry point for the {@code AvantGarde} class.<br>
	 * It initializes a new instance of the script.
	 * @param args The command line arguments.
	 */

}
