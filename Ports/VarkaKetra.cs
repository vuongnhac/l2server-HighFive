#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649,0168,0169
using HighFiveQuests;
using static HighFiveWorld.Java;
namespace HighFiveWorld;

/**
 * Handles the artificial intelligence for mobs in the Varka Silenos Barracks and Ketra Orc Outpost.<br>
 * This {@code ClassName} manages specific behaviors for these locations.
 * @author malyelfik
 */
internal class VarkaKetra : WorldScript
{
	// Monsters
	private static readonly int[] KETRA = new int[] {
		21324, // Ketra Orc Footman
		21325, // Ketra's War Hound
		21327, // Ketra Orc Raider
		21328, // Ketra Orc Scout
		21329, // Ketra Orc Shaman
		21331, // Ketra Orc Warrior
		21332, // Ketra Orc Lieutenant
		21334, // Ketra Orc Medium
		21335, // Ketra Orc Elite Soldier
		21336, // Ketra Orc White Captain
		21338, // Ketra Orc Seer
		21339, // Ketra Orc General
		21340, // Ketra Orc Battalion Commander
		21342, // Ketra Orc Grand Seer
		21343, // Ketra Commander
		21344, // Ketra Elite Guard
		21345, // Ketra's Head Shaman
		21346, // Ketra's Head Guard
		21347, // Ketra Prophet
		21348, // Prophet's Guard
		21349, // Prophet's Aide
		25299, // Ketra's Hero Hekaton (Raid Boss)
		25302, // Ketra's Commander Tayr (Raid Boss)
		25305, // Ketra's Chief Brakki (Raid Boss)
		25306, // Soul of Fire Nastron (Raid Boss)
	};
	private static readonly int[] VARKA = new int[] {
		21350, // Varka Silenos Recruit
		21351, // Varka Silenos Footman
		21353, // Varka Silenos Scout
		21354, // Varka Silenos Hunter
		21355, // Varka Silenos Shaman
		21357, // Varka Silenos Priest
		21358, // Varka Silenos Warrior
		21360, // Varka Silenos Medium
		21361, // Varka Silenos Magus
		21362, // Varka Silenos Officer
		21364, // Varka Silenos Seer
		21365, // Varka Silenos Great Magus
		21366, // Varka Silenos General
		21368, // Varka Silenos Great Seer
		21369, // Varka's Commander
		21370, // Varka's Elite Guard
		21371, // Varka's Head Magus
		21372, // Varka's Head Guard
		21373, // Varka's Prophet
		21374, // Prophet's Guard
		21375, // Disciple of Prophet
		25309, // Varka's Hero Shadith (Raid Boss)
		25312, // Varka's Commander Mos (Raid Boss)
		25315, // Varka's Chief Horus (Raid Boss)
		25316, // Soul of Water Ashutar (Raid Boss)
	};

	// Items
	private static readonly int[] KETRA_MARKS = new int[] {
		7211, // Mark of Ketra's Alliance - Level 1
		7212, // Mark of Ketra's Alliance - Level 2
		7213, // Mark of Ketra's Alliance - Level 3
		7214, // Mark of Ketra's Alliance - Level 4
		7215, // Mark of Ketra's Alliance - Level 5
	};
	private static readonly int[] VARKA_MARKS = new int[] {
		7221, // Mark of Varka's Alliance - Level 1
		7222, // Mark of Varka's Alliance - Level 2
		7223, // Mark of Varka's Alliance - Level 3
		7224, // Mark of Varka's Alliance - Level 4
		7225, // Mark of Varka's Alliance - Level 5
	};

	// Quests
	private static readonly string[] KETRA_QUESTS = new string[] {
		"Q00605_AllianceWithKetraOrcs",
		"Q00606_BattleAgainstVarkaSilenos",
		"Q00607_ProveYourCourageKetra",
		"Q00608_SlayTheEnemyCommanderKetra",
		"Q00609_MagicalPowerOfWaterPart1",
		"Q00610_MagicalPowerOfWaterPart2"
	};
	private static readonly string[] VARKA_QUESTS = new string[] {
		"Q00611_AllianceWithVarkaSilenos",
		"Q00612_BattleAgainstKetraOrcs",
		"Q00613_ProveYourCourageVarka",
		"Q00614_SlayTheEnemyCommanderVarka",
		"Q00615_MagicalPowerOfFirePart1",
		"Q00616_MagicalPowerOfFirePart2"
	};

	/**
	 * Private constructor for the {@code VarkaKetra} class.<br>
	 * This constructor initializes the script by registering monster IDs.<br>
	 * It adds both {@code KETRA} and {@code VARKA} to the kill and hate lists.
	 */
	private VarkaKetra()
	{
		addKillId(KETRA);
		addKillId(VARKA);
		addNpcHateId(KETRA);
		addNpcHateId(VARKA);
	}

	/**
	 * Performs specific actions for a {@code Player} based on their proximity to an {@code Npc}.<br>
	 * This method checks if the player is near the target and updates quest progress.<br>
	 * It reduces alliance marks and exits quests if the player has required items.
	 * @param player The {@code Player} who triggers the action.
	 * @param npc The {@code Npc} being interacted with.
	 * @param isSummon A boolean flag indicating if the action involves a summon.
	 */
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		if (LocationUtil.checkIfInRange(1500, player, npc, false))
		{
			int npcId = npc.getId();
			if (ArrayUtil.contains(KETRA, npcId) && hasAtLeastOneQuestItem(player, KETRA_MARKS))
			{
				decreaseAlliance(player, KETRA_MARKS);
				exitQuests(player, KETRA_QUESTS);
			}
			else if (ArrayUtil.contains(VARKA, npcId) && hasAtLeastOneQuestItem(player, VARKA_MARKS))
			{
				decreaseAlliance(player, VARKA_MARKS);
				exitQuests(player, VARKA_QUESTS);
			}
		}
	}

	/**
	 * Reduces the alliance progress by consuming quest items.<br>
	 * This method checks if the {@code Player} has specific items from the {@code marks} array.<br>
	 * If an item is found, it removes one unit and adds one unit to the previous index in the array.
	 * @param player The {@code Player} who will have their quest items modified.
	 * @param marks An array of item IDs used to track alliance progress.
	 */
	private void decreaseAlliance(Player player, int[] marks)
	{
		for (int i = 0; i < marks.Length; i++)
		{
			if (hasQuestItems(player, marks[i]))
			{
				takeItems(player, marks[i], -1);
				if (i > 0)
				{
					giveItems(player, marks[i - 1], 1);
				}
				return;
			}
		}
	}

	/**
	 * This method removes specific quests from a player.<br>
	 * It checks if each quest in the provided array is currently started.<br>
	 * If a quest is active, it calls {@code exitQuest(true)} on that quest state.
	 * @param player The {@code Player} object to modify.
	 * @param quests An array of {@code String} quest IDs to remove.
	 */
	private void exitQuests(Player player, string[] quests)
	{
		foreach (string quest in Each(quests))
		{
			QuestState qs = player.getQuestState(quest);
			if ((qs != null) && qs.isStarted())
			{
				qs.exitQuest(true);
			}
		}
	}

	/**
	 * This method is called when an {@code Npc} is killed.<br>
	 * It executes specific logic for the player who dealt the killing blow.
	 * @param npc The {@code Npc} that was killed.
	 * @param killer The {@code Player} who killed the {@code Npc}.
	 * @param isSummon Indicates if the kill occurred during a summon action.
	 */
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}

	/**
	 * Determines if an {@code Attackable} mob should target a {@code Player}.<br>
	 * This method checks the player's quest items to see if they are exempt from aggro.<br>
	 * It returns {@code false} if the player has any required quest marks.
	 * @param mob The {@code Attackable} entity currently being checked.
	 * @param player The {@code Player} who is interacting with the mob.
	 * @param isSummon Indicates whether the action was performed by a summon.
	 * @return {@code true} if the mob should attack the player, and {@code false} otherwise.
	 */
	public override bool onNpcHate(Npc mob, Player player, bool isSummon)
	{
		if (ArrayUtil.contains(KETRA, mob.getId()))
		{
			return !hasAtLeastOneQuestItem(player, KETRA_MARKS);
		}

		return !hasAtLeastOneQuestItem(player, VARKA_MARKS);
	}

	/**
	 * This is the main entry point for the {@code VarkaKetra} class.<br>
	 * It initializes a new instance of the script to start the AI logic.
	 * @param args Command line arguments passed to the application.
	 */

}
