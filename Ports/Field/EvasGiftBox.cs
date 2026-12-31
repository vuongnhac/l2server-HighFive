#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the artificial intelligence for {@code EvasGiftBox}.<br>
 * It defines the behaviors and interactions for this specific NPC script.
 * @author St3eT
 */
internal class EvasGiftBox : WorldScript
{
	// NPC
	private const int BOX = 32342; // Eva's Gift Box

	// Skill
	private const int BUFF = 1073; // Kiss of Eva

	// Items
	private static readonly ItemHolder CORAL = new ItemHolder(9692, 1); // Red Coral
	private static readonly ItemHolder CRYSTAL = new ItemHolder(9693, 1); // Crystal Fragment

	/**
	 * Private constructor for the {@code EvasGiftBox} class.<br>
	 * It initializes the script by registering the NPC ID.<br>
	 * This prevents other classes from creating new instances.
	 */
	private EvasGiftBox()
	{
		addKillId(BOX);
		addSpawnId(BOX);
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It handles special loot drops based on the killer's status.<br>
	 * The logic checks if the {@code Player} has a specific abnormal type.
	 * @param npc The {@code Npc} that was defeated.
	 * @param killer The {@code Player} who dealt the killing blow.
	 * @param isSummon Indicates whether the kill was caused by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (killer.isAffectedBySkill(BUFF))
		{
			if (getRandomBoolean())
			{
				npc.dropItem(killer, CRYSTAL);
			}

			if (getRandom(100) < 33)
			{
				npc.dropItem(killer, CORAL);
			}
		}
	}

	/**
	 * This method is called when the {@code Npc} is first created.<br>
	 * It disables random walking for the entity.<br>
	 * It sets the kill delay to {@code 0}.
	 * @param npc The {@code Npc} instance that was just spawned.
	 */
	public override void onSpawn(Npc npc)
	{
		npc.setRandomWalking(false);
		npc.asAttackable().setOnKillDelay(0);
	}

	/**
	 * This is the entry point for the {@code EvasGiftBox} class.<br>
	 * It initializes a new instance of the script.
	 * @param args Command line arguments passed to the program.
	 */

}
