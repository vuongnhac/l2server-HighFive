#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00426_QuestForFishingShot : Quest
{
	private static readonly int[] NPC =
	{
		31562, 
		31563, 
		31564, 
		31565, 
		31566, 
		31567, 
		31568, 
		31569, 
		31570, 
		31571, 
		31572, 
		31573, 
		31574, 
		31575, 
		31576, 
		31577, 
		31578, 
		31579, 
		31696, 
		31697, 
		31989, 
		32007, 
		32348, 
	};
	private static readonly Dictionary<int, ChanceReward> MOBS = new(240);
	static Q00426_QuestForFishingShot()
 {
		MOBS.Add(20005, new ChanceReward(45, 1, 0)); 
		MOBS.Add(20013, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20016, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20017, new ChanceReward(115, 1, 0)); 
		MOBS.Add(20030, new ChanceReward(105, 1, 0)); 
		MOBS.Add(20044, new ChanceReward(125, 1, 0)); 
		MOBS.Add(20046, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20047, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20050, new ChanceReward(140, 1, 0)); 
		MOBS.Add(20058, new ChanceReward(140, 1, 0)); 
		MOBS.Add(20063, new ChanceReward(160, 1, 0)); 
		MOBS.Add(20066, new ChanceReward(170, 1, 0)); 
		MOBS.Add(20070, new ChanceReward(180, 1, 0)); 
		MOBS.Add(20074, new ChanceReward(195, 1, 0)); 
		MOBS.Add(20077, new ChanceReward(205, 1, 0)); 
		MOBS.Add(20078, new ChanceReward(205, 1, 0)); 
		MOBS.Add(20079, new ChanceReward(205, 1, 0)); 
		MOBS.Add(20080, new ChanceReward(220, 1, 0)); 
		MOBS.Add(20081, new ChanceReward(370, 1, 0)); 
		MOBS.Add(20083, new ChanceReward(245, 1, 0)); 
		MOBS.Add(20084, new ChanceReward(255, 1, 0)); 
		MOBS.Add(20085, new ChanceReward(265, 1, 0)); 
		MOBS.Add(20087, new ChanceReward(565, 1, 0)); 
		MOBS.Add(20088, new ChanceReward(605, 1, 0)); 
		MOBS.Add(20089, new ChanceReward(250, 1, 0)); 
		MOBS.Add(20100, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20105, new ChanceReward(110, 1, 0)); 
		MOBS.Add(20115, new ChanceReward(190, 1, 0)); 
		MOBS.Add(20120, new ChanceReward(20, 1, 0)); 
		MOBS.Add(20131, new ChanceReward(45, 1, 0)); 
		MOBS.Add(20132, new ChanceReward(70, 1, 0)); 
		MOBS.Add(20135, new ChanceReward(360, 1, 0)); 
		MOBS.Add(20157, new ChanceReward(235, 1, 0)); 
		MOBS.Add(20162, new ChanceReward(195, 1, 0)); 
		MOBS.Add(20176, new ChanceReward(280, 1, 0)); 
		MOBS.Add(20225, new ChanceReward(160, 1, 0)); 
		MOBS.Add(20227, new ChanceReward(180, 1, 0)); 
		MOBS.Add(20230, new ChanceReward(260, 1, 0)); 
		MOBS.Add(20232, new ChanceReward(245, 1, 0)); 
		MOBS.Add(20234, new ChanceReward(1000, 1, 0)); 
		MOBS.Add(20241, new ChanceReward(700, 1, 0)); 
		MOBS.Add(20267, new ChanceReward(215, 1, 0)); 
		MOBS.Add(20268, new ChanceReward(295, 1, 0)); 
		MOBS.Add(20269, new ChanceReward(255, 1, 0)); 
		MOBS.Add(20270, new ChanceReward(365, 1, 0)); 
		MOBS.Add(20271, new ChanceReward(295, 1, 0)); 
		MOBS.Add(20286, new ChanceReward(700, 1, 0)); 
		MOBS.Add(20308, new ChanceReward(110, 1, 0)); 
		MOBS.Add(20312, new ChanceReward(45, 1, 0)); 
		MOBS.Add(20317, new ChanceReward(20, 1, 0)); 
		MOBS.Add(20324, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20333, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20341, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20346, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20349, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20356, new ChanceReward(165, 1, 0)); 
		MOBS.Add(20357, new ChanceReward(140, 1, 0)); 
		MOBS.Add(20363, new ChanceReward(70, 1, 0)); 
		MOBS.Add(20368, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20386, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20389, new ChanceReward(90, 1, 0)); 
		MOBS.Add(20403, new ChanceReward(110, 1, 0)); 
		MOBS.Add(20404, new ChanceReward(95, 1, 0)); 
		MOBS.Add(20433, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20448, new ChanceReward(45, 1, 0)); 
		MOBS.Add(20456, new ChanceReward(20, 1, 0)); 
		MOBS.Add(20463, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20470, new ChanceReward(45, 1, 0)); 
		MOBS.Add(20471, new ChanceReward(85, 1, 0)); 
		MOBS.Add(20475, new ChanceReward(20, 1, 0)); 
		MOBS.Add(20487, new ChanceReward(90, 1, 0)); 
		MOBS.Add(20511, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20525, new ChanceReward(20, 1, 0)); 
		MOBS.Add(20528, new ChanceReward(100, 1, 0)); 
		MOBS.Add(20536, new ChanceReward(15, 1, 0)); 
		MOBS.Add(20537, new ChanceReward(15, 1, 0)); 
		MOBS.Add(20538, new ChanceReward(15, 1, 0)); 
		MOBS.Add(20539, new ChanceReward(15, 1, 0)); 
		MOBS.Add(20544, new ChanceReward(15, 1, 0)); 
		MOBS.Add(20550, new ChanceReward(300, 1, 0)); 
		MOBS.Add(20551, new ChanceReward(300, 1, 0)); 
		MOBS.Add(20552, new ChanceReward(650, 1, 0)); 
		MOBS.Add(20553, new ChanceReward(335, 1, 0)); 
		MOBS.Add(20554, new ChanceReward(390, 1, 0)); 
		MOBS.Add(20555, new ChanceReward(350, 1, 0)); 
		MOBS.Add(20557, new ChanceReward(390, 1, 0)); 
		MOBS.Add(20559, new ChanceReward(420, 1, 0)); 
		MOBS.Add(20560, new ChanceReward(440, 1, 0)); 
		MOBS.Add(20562, new ChanceReward(485, 1, 0)); 
		MOBS.Add(20573, new ChanceReward(545, 1, 0)); 
		MOBS.Add(20575, new ChanceReward(645, 1, 0)); 
		MOBS.Add(20630, new ChanceReward(350, 1, 0)); 
		MOBS.Add(20632, new ChanceReward(475, 1, 0)); 
		MOBS.Add(20634, new ChanceReward(960, 1, 0)); 
		MOBS.Add(20636, new ChanceReward(495, 1, 0)); 
		MOBS.Add(20638, new ChanceReward(540, 1, 0)); 
		MOBS.Add(20639, new ChanceReward(280, 2, 1)); 
		MOBS.Add(20641, new ChanceReward(680, 1, 0)); 
		MOBS.Add(20643, new ChanceReward(660, 1, 0)); 
		MOBS.Add(20644, new ChanceReward(645, 1, 0)); 
		MOBS.Add(20648, new ChanceReward(120, 2, 1)); 
		MOBS.Add(20650, new ChanceReward(460, 2, 1)); 
		MOBS.Add(20651, new ChanceReward(260, 2, 1)); 
		MOBS.Add(20652, new ChanceReward(335, 2, 1)); 
		MOBS.Add(20655, new ChanceReward(110, 3, 2)); 
		MOBS.Add(20656, new ChanceReward(150, 3, 2)); 
		MOBS.Add(20657, new ChanceReward(630, 2, 1)); 
		MOBS.Add(20658, new ChanceReward(570, 2, 1)); 
		MOBS.Add(20659, new ChanceReward(440, 1, 0)); 
		MOBS.Add(20661, new ChanceReward(575, 1, 0)); 
		MOBS.Add(20663, new ChanceReward(525, 1, 0)); 
		MOBS.Add(20665, new ChanceReward(680, 1, 0)); 
		MOBS.Add(20667, new ChanceReward(730, 1, 0)); 
		MOBS.Add(20772, new ChanceReward(105, 3, 2)); 
		MOBS.Add(20781, new ChanceReward(270, 1, 0)); 
		MOBS.Add(20783, new ChanceReward(140, 1, 0)); 
		MOBS.Add(20784, new ChanceReward(155, 1, 0)); 
		MOBS.Add(20786, new ChanceReward(170, 1, 0)); 
		MOBS.Add(20788, new ChanceReward(325, 1, 0)); 
		MOBS.Add(20790, new ChanceReward(390, 1, 0)); 
		MOBS.Add(20792, new ChanceReward(620, 1, 0)); 
		MOBS.Add(20794, new ChanceReward(635, 1, 0)); 
		MOBS.Add(20796, new ChanceReward(640, 1, 0)); 
		MOBS.Add(20798, new ChanceReward(850, 1, 0)); 
		MOBS.Add(20800, new ChanceReward(740, 1, 0)); 
		MOBS.Add(20802, new ChanceReward(900, 1, 0)); 
		MOBS.Add(20804, new ChanceReward(775, 1, 0)); 
		MOBS.Add(20806, new ChanceReward(805, 1, 0)); 
		MOBS.Add(20808, new ChanceReward(50, 2, 1)); 
		MOBS.Add(20809, new ChanceReward(865, 2, 1)); 
		MOBS.Add(20810, new ChanceReward(50, 3, 2)); 
		MOBS.Add(20812, new ChanceReward(490, 3, 2)); 
		MOBS.Add(20814, new ChanceReward(775, 3, 2)); 
		MOBS.Add(20815, new ChanceReward(205, 4, 3)); 
		MOBS.Add(20816, new ChanceReward(875, 3, 2)); 
		MOBS.Add(20819, new ChanceReward(280, 3, 2)); 
		MOBS.Add(20822, new ChanceReward(100, 4, 3)); 
		MOBS.Add(20824, new ChanceReward(665, 4, 3)); 
		MOBS.Add(20825, new ChanceReward(620, 4, 3)); 
		MOBS.Add(20828, new ChanceReward(935, 5, 4)); 
		MOBS.Add(20829, new ChanceReward(115, 7, 6)); 
		MOBS.Add(20833, new ChanceReward(455, 1, 0)); 
		MOBS.Add(20834, new ChanceReward(680, 1, 0)); 
		MOBS.Add(20836, new ChanceReward(785, 1, 0)); 
		MOBS.Add(20837, new ChanceReward(835, 1, 0)); 
		MOBS.Add(20839, new ChanceReward(430, 1, 0)); 
		MOBS.Add(20841, new ChanceReward(460, 1, 0)); 
		MOBS.Add(20845, new ChanceReward(605, 1, 0)); 
		MOBS.Add(20847, new ChanceReward(570, 1, 0)); 
		MOBS.Add(20849, new ChanceReward(585, 1, 0)); 
		MOBS.Add(20859, new ChanceReward(890, 9, 8)); 
		MOBS.Add(20936, new ChanceReward(290, 1, 0)); 
		MOBS.Add(20937, new ChanceReward(315, 1, 0)); 
		MOBS.Add(20939, new ChanceReward(385, 1, 0)); 
		MOBS.Add(20940, new ChanceReward(500, 1, 0)); 
		MOBS.Add(20941, new ChanceReward(460, 1, 0)); 
		MOBS.Add(20943, new ChanceReward(345, 1, 0)); 
		MOBS.Add(20944, new ChanceReward(335, 1, 0)); 
		MOBS.Add(20978, new ChanceReward(555, 3, 2)); 
		MOBS.Add(20979, new ChanceReward(980, 2, 1)); 
		MOBS.Add(20983, new ChanceReward(205, 4, 3)); 
		MOBS.Add(20991, new ChanceReward(665, 2, 1)); 
		MOBS.Add(20994, new ChanceReward(590, 2, 1)); 
		MOBS.Add(21023, new ChanceReward(170, 1, 0)); 
		MOBS.Add(21024, new ChanceReward(175, 1, 0)); 
		MOBS.Add(21025, new ChanceReward(185, 1, 0)); 
		MOBS.Add(21026, new ChanceReward(200, 1, 0)); 
		MOBS.Add(21034, new ChanceReward(195, 1, 0)); 
		MOBS.Add(21058, new ChanceReward(355, 3, 2)); 
		MOBS.Add(21060, new ChanceReward(45, 3, 2)); 
		MOBS.Add(21061, new ChanceReward(530, 5, 4)); 
		MOBS.Add(21066, new ChanceReward(5, 6, 5)); 
		MOBS.Add(21068, new ChanceReward(565, 12, 11)); 
		MOBS.Add(21071, new ChanceReward(400, 13, 12)); 
		MOBS.Add(21075, new ChanceReward(110, 3, 2)); 
		MOBS.Add(21078, new ChanceReward(610, 3, 2)); 
		MOBS.Add(21081, new ChanceReward(955, 3, 2)); 
		MOBS.Add(21100, new ChanceReward(125, 1, 0)); 
		MOBS.Add(21101, new ChanceReward(155, 1, 0)); 
		MOBS.Add(21103, new ChanceReward(215, 1, 0)); 
		MOBS.Add(21105, new ChanceReward(310, 1, 0)); 
		MOBS.Add(21107, new ChanceReward(600, 1, 0)); 
		MOBS.Add(21117, new ChanceReward(120, 1, 0)); 
		MOBS.Add(21125, new ChanceReward(120, 1, 0)); 
		MOBS.Add(21261, new ChanceReward(650, 1, 0)); 
		MOBS.Add(21263, new ChanceReward(795, 2, 1)); 
		MOBS.Add(21264, new ChanceReward(920, 3, 2)); 
		MOBS.Add(21314, new ChanceReward(145, 4, 3)); 
		MOBS.Add(21316, new ChanceReward(235, 4, 3)); 
		MOBS.Add(21318, new ChanceReward(280, 4, 3)); 
		MOBS.Add(21320, new ChanceReward(355, 4, 3)); 
		MOBS.Add(21322, new ChanceReward(430, 4, 3)); 
		MOBS.Add(21376, new ChanceReward(280, 4, 3)); 
		MOBS.Add(21378, new ChanceReward(375, 4, 3)); 
		MOBS.Add(21380, new ChanceReward(375, 4, 3)); 
		MOBS.Add(21382, new ChanceReward(125, 5, 4)); 
		MOBS.Add(21384, new ChanceReward(400, 5, 4)); 
		MOBS.Add(21387, new ChanceReward(640, 4, 3)); 
		MOBS.Add(21390, new ChanceReward(750, 5, 4)); 
		MOBS.Add(21393, new ChanceReward(935, 4, 3)); 
		MOBS.Add(21395, new ChanceReward(855, 4, 3)); 
		MOBS.Add(21508, new ChanceReward(10, 2, 1)); 
		MOBS.Add(21510, new ChanceReward(280, 2, 1)); 
		MOBS.Add(21511, new ChanceReward(995, 2, 1)); 
		MOBS.Add(21512, new ChanceReward(995, 2, 1)); 
		MOBS.Add(21514, new ChanceReward(185, 2, 1)); 
		MOBS.Add(21516, new ChanceReward(495, 2, 1)); 
		MOBS.Add(21517, new ChanceReward(495, 2, 1)); 
		MOBS.Add(21518, new ChanceReward(255, 2, 1)); 
		MOBS.Add(21520, new ChanceReward(880, 1, 0)); 
		MOBS.Add(21526, new ChanceReward(970, 1, 0)); 
		MOBS.Add(21536, new ChanceReward(985, 1, 0)); 
		MOBS.Add(21605, new ChanceReward(620, 1, 0)); 
		MOBS.Add(21606, new ChanceReward(875, 1, 0)); 
		MOBS.Add(21611, new ChanceReward(590, 1, 0)); 
		MOBS.Add(21612, new ChanceReward(835, 1, 0)); 
		MOBS.Add(21617, new ChanceReward(615, 1, 0)); 
		MOBS.Add(21618, new ChanceReward(875, 1, 0)); 
		MOBS.Add(21635, new ChanceReward(775, 1, 0)); 
		MOBS.Add(21636, new ChanceReward(95, 2, 1)); 
		MOBS.Add(21638, new ChanceReward(165, 1, 0)); 
		MOBS.Add(21639, new ChanceReward(185, 1, 0)); 
		MOBS.Add(21641, new ChanceReward(195, 1, 0)); 
		MOBS.Add(21644, new ChanceReward(170, 1, 0)); 
		MOBS.Add(21652, new ChanceReward(375, 4, 3)); 
		MOBS.Add(21654, new ChanceReward(400, 5, 4)); 
		MOBS.Add(21655, new ChanceReward(640, 4, 3)); 
		MOBS.Add(21656, new ChanceReward(750, 5, 4)); 
		MOBS.Add(21657, new ChanceReward(935, 4, 3)); 
		MOBS.Add(22231, new ChanceReward(10, 1, 0)); 
		MOBS.Add(22233, new ChanceReward(20, 1, 0)); 
		MOBS.Add(22234, new ChanceReward(30, 1, 0)); 
		MOBS.Add(22235, new ChanceReward(35, 1, 0)); 
		MOBS.Add(22237, new ChanceReward(55, 1, 0)); 
		MOBS.Add(22238, new ChanceReward(70, 1, 0)); 
		MOBS.Add(22241, new ChanceReward(80, 1, 0)); 
		MOBS.Add(22244, new ChanceReward(90, 1, 0)); 
		MOBS.Add(22247, new ChanceReward(90, 1, 0)); 
		MOBS.Add(22250, new ChanceReward(90, 1, 0)); 
		MOBS.Add(22252, new ChanceReward(95, 1, 0)); 
	}
	
	private const int SWEET_FLUID = 7586;
	
	public Q00426_QuestForFishingShot()
	{
		Id=426;
		addStartNpc(NPC);
		addTalkId(NPC);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(SWEET_FLUID);
	}
	
	internal class ChanceReward
	{
		public readonly int chance;
		public readonly int reward;
		public readonly int rewardMiss;
		
		public ChanceReward(int chance, int reward, int rewardMiss)
		{
			this.chance = chance;
			this.reward = reward;
			this.rewardMiss = rewardMiss;
		}
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "QUEST_ACEPT":
			{
				qs.startQuest();
				return "03.htm";
			}
			case "1":
			{
				return "06.html";
			}
			case "2":
			{
				return "07.html";
			}
			case "3":
			{
				qs.exitQuest(true);
				return "08.html";
			}
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		QuestState qs = getQuestState(player, true);
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				return "01.htm";
			}
			case Phase.STARTED:
			{
				if (!hasQuestItems(player, SWEET_FLUID))
				{
					return "04.html";
				}
				
				return "05.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		ChanceReward drop = MOBS[npc.getId()];
		int count = (getRandom(1000) < drop.chance) ? drop.reward : drop.rewardMiss;
		if (count == 0)
		{
			return;
		}
		
		rewardItems(qs.getPlayer(), SWEET_FLUID, count);
		qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
