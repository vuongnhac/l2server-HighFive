#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * This class defines the artificial intelligence behavior for the {@code Nemo} NPC.<br>
 * It handles the logic and actions performed by this specific entity within the game world.
 * @author St3eT
 */
internal class Nemo : WorldScript
{
	// NPC
	private const int NEMO = 32735; // Nemo
	private const int MAGUEN = 18839; // Wild Maguen

	// Items
	private const int COLLECTOR = 15487; // Maguen Plasma Collector

	// Misc
	private const int MAXIMUM_MAGUEN = 18; // Maximum maguens in one time

	/**
	 * Initializes the {@code Nemo} script.<br>
	 * Registers the required NPC IDs for starting and talking events.
	 */
	public Nemo()
	{
		addStartNpc(NEMO);
		addFirstTalkId(NEMO);
		addTalkId(NEMO);
	}

	/**
	 * Handles specific events for the Nemo NPC.<br>
	 * This method processes logic based on the provided {@code event} string.<br>
	 * It can trigger item rewards, spawn maguens, or update script values.
	 * @param event The name of the event to process.
	 * @param npc The {@code Npc} instance triggering the event.
	 * @param player The {@code Player} interacting with the NPC.
	 * @return The HTML text to display to the player.
	 */
	public override string onEvent(string @event, Npc npc, Player player)
	{
		string htmltext = null;
		switch (@event)
		{
			case "32735-01.html":
			{
				htmltext = @event;
				break;
			}
			case "giveCollector":
			{
				if (hasQuestItems(player, COLLECTOR))
				{
					htmltext = "32735-03.html";
				}
				else if (!player.isInventoryUnder90(false))
				{
					htmltext = "32735-04.html";
				}
				else
				{
					htmltext = "32735-02.html";
					giveItems(player, COLLECTOR, 1);
				}
				break;
			}
			case "summonMaguen":
			{
				if ((player.getVariables().getInt("TEST_MAGUEN", 0) == 0) && (npc.getScriptValue() < MAXIMUM_MAGUEN))
				{
					Npc maguen = addSpawn(MAGUEN, npc.getLocation(), true, 60000, true);
					maguen.getVariables().set("SUMMON_PLAYER", player);
					maguen.getVariables().set("SPAWNED_NPC", npc);
					maguen.getVariables().set("TEST_MAGUEN", 1);
					player.getVariables().set("TEST_MAGUEN", 1);
					maguen.setTitle(player.getName());
					maguen.setRunning();
					maguen.getAI().setIntentionFollow(player);
					maguen.broadcastStatusUpdate();
					showOnScreenMsg(player, NpcStringId.MAGUEN_APPEARANCE, 2, 4000);
					maguenAi().startScriptTimer("DIST_CHECK_TIMER", 1000, maguen, player);
					npc.setScriptValue(npc.getScriptValue() + 1);
					htmltext = "32735-05.html";
				}
				else
				{
					htmltext = "32735-06.html";
				}
				break;
			}
			case "DECREASE_COUNT":
			{
				Npc spawnedNpc = npc.getVariables().getObject<Npc>("SPAWNED_NPC");
				if ((spawnedNpc != null) && (spawnedNpc.getScriptValue() > 0))
				{
					player.getVariables().remove("TEST_MAGUEN");
					spawnedNpc.setScriptValue(spawnedNpc.getScriptValue() - 1);
				}
				break;
			}
		}

		return htmltext;
	}

	/**
	 * Retrieves the quest script for the Maguen AI.<br>
	 * This method fetches the {@code Quest} object from the {@code ScriptManager}.
	 * @return The {@code Quest} instance associated with the Maguen AI.
	 */
	private WorldScript maguenAi()
	{
		return ScriptManager.getInstance().getScript("Maguen");
	}

	/**
	 * This method handles the first interaction between a {@code Player} and an {@code Npc}.<br>
	 * It determines which dialogue file to display based on the NPC's unique ID.
	 * @param npc The {@code Npc} entity that is being spoken to.
	 * @param player The {@code Player} entity who initiated the conversation.
	 * @return A {@code String} representing the path to the HTML dialogue file.
	 */
	public override string onFirstTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
}
