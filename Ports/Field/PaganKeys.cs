#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class is a custom {@code Script} used to remove specific key drops from NPC XML files.<br>
 * It allows for more convenient access to the Pagan Temple area.
 * @author Mobius
 */
internal class PaganKeys : WorldScript
{
	// Items
	private const int ANTEROOM_KEY = 8273;
	private const int CHAPEL_KEY = 8274;
	private const int KEY_OF_DARKNESS = 8275;

	// NPCs
	private const int ZOMBIE_WORKER = 22140;
	private const int TRIOLS_LAYPERSON = 22142;
	private const int TRIOLS_PRIEST = 22168;

	// Misc
	private const int ANTEROOM_KEY_CHANCE = 10;
	private const int CHAPEL_KEY_CHANCE = 10;
	private const int KEY_OF_DARKNESS_CHANCE = 10;

	/**
	 * Private constructor for the {@code PaganKeys} class.<br>
	 * This prevents other classes from creating new instances of this script.
	 */
	private PaganKeys()
	{
		addKillId(ZOMBIE_WORKER, TRIOLS_LAYPERSON, TRIOLS_PRIEST);
	}

	/**
	 * Handles logic when an {@code Npc} is killed.<br>
	 * This method determines if a special key should be dropped based on the NPC type.<br>
	 * It checks for specific drop chances and handles item distribution to the {@code Player}.
	 * @param npc The {@code Npc} that was defeated.
	 * @param killer The {@code Player} who killed the entity.
	 * @param isSummon Indicates if the kill was caused by a summon.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		switch (npc.getId())
		{
			case ZOMBIE_WORKER:
			{
				if (getRandom(100) < ANTEROOM_KEY_CHANCE)
				{
					if (PlayerConfig.AUTO_LOOT)
					{
						giveItems(killer, ANTEROOM_KEY, 1);
					}
					else
					{
						npc.dropItem(killer, ANTEROOM_KEY, 1);
					}
				}
				break;
			}
			case TRIOLS_LAYPERSON:
			{
				if (getRandom(100) < CHAPEL_KEY_CHANCE)
				{
					if (PlayerConfig.AUTO_LOOT)
					{
						giveItems(killer, CHAPEL_KEY, 1);
					}
					else
					{
						npc.dropItem(killer, CHAPEL_KEY, 1);
					}
				}
				break;
			}
			case TRIOLS_PRIEST:
			{
				if (getRandom(100) < KEY_OF_DARKNESS_CHANCE)
				{
					if (PlayerConfig.AUTO_LOOT)
					{
						giveItems(killer, KEY_OF_DARKNESS, 1);
					}
					else
					{
						npc.dropItem(killer, KEY_OF_DARKNESS, 1);
					}
				}
				break;
			}
		}
	}

	/**
	 * This is the entry point for the {@code PaganKeys} class.<br>
	 * It initializes a new instance of the script to run in the game.
	 * @param args Command line arguments passed to the application.
	 */

}
