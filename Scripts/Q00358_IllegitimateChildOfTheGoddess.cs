#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00358_IllegitimateChildOfTheGoddess : Quest
{
	
	private const int OLTRAN = 30862;
	
	
	private const int SNAKE_SCALE = 5868;
	
	
	private const int MIN_LEVEL = 63;
	private const int SNAKE_SCALE_COUNT = 108;
	
	
	private static readonly int[] REWARDS =
	{
		5364, 
		5366, 
		6329, 
		6331, 
		6333, 
		6335, 
		6337, 
		6339, 
	};
	
	
	private static readonly Dictionary<int, Double> MOBS = new();
	static Q00358_IllegitimateChildOfTheGoddess()
 {
		MOBS.Add(20672, 0.71); 
		MOBS.Add(20673, 0.74); 
	}
	
	public Q00358_IllegitimateChildOfTheGoddess()
	{
		Id=358;
		addStartNpc(OLTRAN);
		addTalkId(OLTRAN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(SNAKE_SCALE);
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
			case "30862-02.htm":
			case "30862-03.htm":
			{
				htmltext = evt;
				break;
			}
			case "30862-04.htm":
			{
				qs.startQuest();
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
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "30862-01.htm" : "30862-05.html");
		}
		else if (qs.isStarted())
		{
			if (getQuestItemsCount(player, SNAKE_SCALE) < SNAKE_SCALE_COUNT)
			{
				htmltext = "30862-06.html";
			}
			else
			{
				rewardItems(player, getRandomEntry(REWARDS), 1);
				qs.exitQuest(true, true);
				htmltext = "30862-07.html";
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
		giveItemRandomly(rewarded, npc, SNAKE_SCALE, 1, SNAKE_SCALE_COUNT, MOBS[npc.getId()], true);
		
		if (getQuestItemsCount(rewarded, SNAKE_SCALE) >= SNAKE_SCALE_COUNT)
		{
			qs.setCond(2, true);
		}
	}
}
