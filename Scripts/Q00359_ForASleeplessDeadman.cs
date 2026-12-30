#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00359_ForASleeplessDeadman : Quest
{
	
	private const int ORVEN = 30857;
	
	
	private const int REMAINS_OF_ADEN_RESIDENTS = 5869;
	
	
	private const int MIN_LEVEL = 60;
	private const int REMAINS_COUNT = 60;
	
	
	private static readonly int[] REWARDS =
	{
		5494, 
		5495, 
		6341, 
		6342, 
		6343, 
		6344, 
		6345, 
		6346, 
	};
	
	
	private static readonly Dictionary<int, Double> MOBS = new();
	static Q00359_ForASleeplessDeadman()
 {
		MOBS.Add(21006, 0.365); 
		MOBS.Add(21007, 0.392); 
		MOBS.Add(21008, 0.503); 
	}
	
	public Q00359_ForASleeplessDeadman()
	{
		Id=359;
		addStartNpc(ORVEN);
		addTalkId(ORVEN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(REMAINS_OF_ADEN_RESIDENTS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "highpriest_orven_q0359_03.htm":
			case "highpriest_orven_q0359_04.htm":
			case "highpriest_orven_q0359_05.htm":
			{
				htmltext = evt;
				break;
			}
			case "highpriest_orven_q0359_06.htm":
			{
				qs.setMemoState(1);
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "highpriest_orven_q0359_10.html":
			{
				rewardItems(player, getRandomEntry(REWARDS), 4);
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "highpriest_orven_q0359_02.htm" : "highpriest_orven_q0359_01.html";
		}
		else if (qs.isStarted())
		{
			if (qs.isMemoState(1))
			{
				if (getQuestItemsCount(player, REMAINS_OF_ADEN_RESIDENTS) < REMAINS_COUNT)
				{
					htmltext = "highpriest_orven_q0359_07.html";
				}
				else
				{
					takeItems(player, REMAINS_OF_ADEN_RESIDENTS, -1);
					qs.setMemoState(2);
					qs.setCond(3, true);
					htmltext = "highpriest_orven_q0359_08.html";
				}
			}
			else if (qs.isMemoState(2))
			{
				htmltext = "highpriest_orven_q0359_09.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, 1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		Player rewarded = qs.getPlayer();
		giveItemRandomly(rewarded, npc, REMAINS_OF_ADEN_RESIDENTS, 1, REMAINS_COUNT, MOBS[npc.getId()], true);
		
		if (getQuestItemsCount(rewarded, REMAINS_OF_ADEN_RESIDENTS) >= REMAINS_COUNT)
		{
			qs.setCond(2, true);
		}
	}
}
