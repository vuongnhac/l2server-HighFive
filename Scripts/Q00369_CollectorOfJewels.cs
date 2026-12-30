#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00369_CollectorOfJewels : Quest
{
	
	private const int NELL = 30376;
	
	
	private const int FLARE_SHARD = 5882;
	private const int FREEZING_SHARD = 5883;
	
	
	private const int MIN_LEVEL = 25;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MOBS_DROP_CHANCES = new();
	static Q00369_CollectorOfJewels()
 {
		MOBS_DROP_CHANCES.Add(20609, new ItemChanceHolder(FLARE_SHARD, 75, 1)); 
		MOBS_DROP_CHANCES.Add(20612, new ItemChanceHolder(FLARE_SHARD, 91, 1)); 
		MOBS_DROP_CHANCES.Add(20749, new ItemChanceHolder(FLARE_SHARD, 100, 2)); 
		MOBS_DROP_CHANCES.Add(20616, new ItemChanceHolder(FREEZING_SHARD, 80, 1)); 
		MOBS_DROP_CHANCES.Add(20619, new ItemChanceHolder(FREEZING_SHARD, 87, 1)); 
		MOBS_DROP_CHANCES.Add(20747, new ItemChanceHolder(FREEZING_SHARD, 100, 2)); 
	}
	
	public Q00369_CollectorOfJewels()
	{
		Id=369;
		addStartNpc(NELL);
		addTalkId(NELL);
		addKillId(MOBS_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(FLARE_SHARD, FREEZING_SHARD);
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
			case "30376-02.htm":
			{
				qs.startQuest();
				qs.setMemoState(1);
				htmltext = evt;
				break;
			}
			case "30376-05.html":
			{
				htmltext = evt;
				break;
			}
			case "30376-06.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "30376-07.html":
			{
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
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "30376-01.htm" : "30376-03.html";
		}
		else if (qs.isStarted())
		{
			switch (qs.getMemoState())
			{
				case 1:
				{
					if (getQuestItemsCount(player, FLARE_SHARD, FREEZING_SHARD) >= 100)
					{
						giveAdena(player, 31810, true);
						takeItems(player, -1, FLARE_SHARD, FREEZING_SHARD);
						qs.setMemoState(2);
						htmltext = "30376-04.html";
					}
					else
					{
						htmltext = "30376-08.html";
					}
					break;
				}
				case 2:
				{
					htmltext = "30376-09.html";
					break;
				}
				case 3:
				{
					if (getQuestItemsCount(player, FLARE_SHARD, FREEZING_SHARD) >= 400)
					{
						giveAdena(player, 84415, true);
						takeItems(player, -1, FLARE_SHARD, FREEZING_SHARD);
						qs.exitQuest(true, true);
						htmltext = "30376-10.html";
					}
					else
					{
						htmltext = "30376-11.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override bool checkPartyMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		return ((qs != null) && (qs.isMemoState(1) || qs.isMemoState(3)));
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		ItemChanceHolder item = MOBS_DROP_CHANCES[npc.getId()];
		if (getRandom(100) < item.getChance())
		{
			Player luckyPlayer = getRandomPartyMember(player, npc);
			if (luckyPlayer != null)
			{
				QuestState qs = getQuestState(luckyPlayer, false);
				int itemCount = (qs.isMemoState(1) ? 50 : 200);
				int cond = (qs.isMemoState(1) ? 2 : 4);
				if (giveItemRandomly(luckyPlayer, npc, item.getId(), item.getCount(), itemCount, 1, true) 
					&& (getQuestItemsCount(luckyPlayer, FLARE_SHARD, FREEZING_SHARD) >= (itemCount * 2)))
				{
					qs.setCond(cond);
				}
			}
		}
	}
}
