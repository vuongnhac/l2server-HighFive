#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Defines the artificial intelligence behavior for the {@code TarBeetle} NPC.<br>
 * This script handles how the creature interacts with players and its environment within the Forge of the Gods area.
 * @author nonom, malyelfik
 */
internal class TarBeetle : WorldScript
{
	// NPC
	private const int TAR_BEETLE = 18804;

	// Skills
	private const int TAR_SPITE = 6142;
	private static readonly SkillHolder[] SKILLS = new SkillHolder[] {
		new SkillHolder(TAR_SPITE, 1),
		new SkillHolder(TAR_SPITE, 2),
		new SkillHolder(TAR_SPITE, 3)
	};

	private readonly TarBeetleSpawn spawn = new TarBeetleSpawn();

	/**
	 * Private constructor for the {@code TarBeetle} class.<br>
	 * This constructor initializes the required script IDs.<br>
	 * It registers the aggro range and spell finished events.
	 */
	private TarBeetle()
	{
		addAggroRangeEnterId(TAR_BEETLE);
		addSpellFinishedId(TAR_BEETLE);
	}

	/**
	 * This method is called when an {@code Npc} enters the aggro range of a {@code Player}.<br>
	 * It checks if the {@code Npc} has a specific script value and applies skills based on the player's buff level.<br>
	 * The {@code Npc} will target the {@code Player} and cast a skill if it is not disabled.
	 * @param npc The {@code Npc} entity that entered the range.
	 * @param player The {@code Player} who triggered the aggro.
	 * @param isSummon A boolean indicating if the {@code Npc} was summoned.
	 */
	public override void onAggroRangeEnter(Npc npc, Player player, bool isSummon)
	{
		if (npc.getScriptValue() > 0)
		{
			BuffInfo info = player.getEffectList().getBuffInfoBySkillId(TAR_SPITE);
			int level = (info != null) ? info.getSkill().getAbnormalLevel() : 0;
			if (level < 3)
			{
				Skill skill = SKILLS[level].getSkill();
				if (!npc.isSkillDisabled(skill))
				{
					npc.setTarget(player);
					npc.doCast(skill);
				}
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} finishes casting a skill.<br>
	 * It checks if the skill used was {@code TAR_SPITE}.<br>
	 * It updates the internal script value or removes the beetle if conditions are met.
	 * @param npc The {@code Npc} that performed the action.
	 * @param player The {@code Player} who was targeted by the skill.
	 * @param skill The {@code Skill} object representing the finished ability.
	 */
	public override void onSpellFinished(Npc npc, Player player, Skill skill)
	{
		if ((skill != null) && (skill.getId() == TAR_SPITE))
		{
			int val = npc.getScriptValue() - 1;
			if ((val <= 0) || (SKILLS[0].getSkill().getMpConsume() > npc.getCurrentMp()))
			{
				spawn.removeBeetle(npc);
			}
			else
			{
				npc.setScriptValue(val);
			}
		}
	}

	/**
	 * Unloads the {@code TarBeetle} script and its associated spawn logic.<br>
	 * This method cleans up resources used by this entity.
	 */
	public override void unload()
	{
		
		base.unload();
	}

	/**
	 * This is the entry point for the {@code TarBeetle} class.<br>
	 * It initializes a new instance of the {@code TarBeetle} script.
	 * @param args Command line arguments passed to the application.
	 */

}
