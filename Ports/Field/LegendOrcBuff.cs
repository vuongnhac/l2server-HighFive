#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for the Legend Orc buffing behavior.<br>
 * It manages how these NPCs apply buffs within the {@code CryptsOfDisgrace} area.
 * @author Altur
 */
internal class LegendOrcBuff : WorldScript
{
	// NPC
	private const int LEGEND_ORC_BUFF = 18837;

	// Skill
	private static readonly SkillHolder BLESSED_FOCUS = new SkillHolder(6235, 1);

	/**
	 * Private constructor for the {@code LegendOrcBuff} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private LegendOrcBuff()
	{
		addCreatureSeeId(LEGEND_ORC_BUFF);
	}

	/**
	 * This method is called when an {@code Npc} sees a {@code Creature}.<br>
	 * It checks if the {@code Creature} is a player.<br>
	 * If it is a player, the {@code Npc} applies the {@code BLESSED_FOCUS} skill effect.
	 * @param npc The {@code Npc} that sees the creature.
	 * @param creature The {@code Creature} that was seen.
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (creature.isPlayer())
		{
			BLESSED_FOCUS.getSkill().applyEffects(npc, creature);
		}
	}

	/**
	 * This is the entry point for the {@code LegendOrcBuff} script.<br>
	 * It initializes a new instance of the class to start the logic.
	 * @param args Command line arguments passed to the application.
	 */

}
