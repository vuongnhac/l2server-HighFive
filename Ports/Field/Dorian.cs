#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class handles the quest-related artificial intelligence for the NPC {@code Dorian}.<br>
 * It manages specific behaviors and interactions required for the Raid Fighter quest line.
 * @author malyelfik, Mobius
 */
internal class Dorian : WorldScript
{
	// NPC
	private const int DORIAN = 25332;

	// Items
	private const int SILVER_CROSS = 7153;
	private const int BROKEN_SILVER_CROSS = 7154;

	/**
	 * Private constructor for the {@code Dorian} class.<br>
	 * It initializes the script by registering the NPC ID.<br>
	 * This prevents other classes from creating new instances.
	 */
	private Dorian()
	{
		addCreatureSeeId(DORIAN);
	}

	/**
	 * This method is called when an {@code Npc} sees a {@code Creature}.<br>
	 * It checks if the creature is a {@code Player} with a specific quest condition.<br>
	 * If the conditions are met, it updates the player's items and quest state.
	 * @param npc The {@code Npc} that performed the action.
	 * @param creature The {@code Creature} that was seen by the NPC.
	 */
	public override void onCreatureSee(Npc npc, Creature creature)
	{
		if (creature.isPlayer())
		{
			Player pl = creature.asPlayer();
			QuestState qs = pl.getQuestState("Q00024_InhabitantsOfTheForestOfTheDead");
			if ((qs != null) && qs.isCond(3) && hasQuestItems(pl, SILVER_CROSS))
			{
				takeItems(pl, SILVER_CROSS, -1);
				giveItems(pl, BROKEN_SILVER_CROSS, 1);
				qs.setCond(4, true);
				npc.broadcastSay(ChatType.NPC_GENERAL, NpcStringId.THAT_SIGN);
			}
		}
	}

	/**
	 * This is the entry point for the {@code Dorian} class.<br>
	 * It initializes a new instance of the {@code Dorian} script.
	 * @param args Command line arguments passed to the program.
	 */

}
