#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00649_ALooterAndARailroadMan : Quest
{
	
	private const int RAILMAN_OBI = 32052;
	
	
	private const int THIEF_GUILD_MARK = 8099;
	
	
	private const int MIN_LEVEL = 30;
	private const int MARK_COUNT = 200;
	private const int ADENA_REWARD = 21698;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00649_ALooterAndARailroadMan()
 {
		MONSTERS.Add(22017, 529); 
		MONSTERS.Add(22018, 452); 
		MONSTERS.Add(22019, 606); 
		MONSTERS.Add(22021, 615); 
		MONSTERS.Add(22022, 721); 
		MONSTERS.Add(22023, 827); 
		MONSTERS.Add(22024, 779); 
		MONSTERS.Add(22026, 1000); 
	}
	
	public Q00649_ALooterAndARailroadMan()
	{
		Id=649;
		addStartNpc(RAILMAN_OBI);
		addTalkId(RAILMAN_OBI);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(THIEF_GUILD_MARK);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32052-03.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (evt.Equals("32052-06.html"))
		{
			if (!qs.isCond(2) || (getQuestItemsCount(player, THIEF_GUILD_MARK) < MARK_COUNT))
			{
				return null;
			}
			
			giveAdena(player, ADENA_REWARD, true);
			qs.exitQuest(true, true);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32052-01.htm" : "32052-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return qs.isCond(2) && (getQuestItemsCount(player, THIEF_GUILD_MARK) >= MARK_COUNT) ? "32052-04.html" : "32052-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		
		if (giveItemRandomly(qs.getPlayer(), npc, THIEF_GUILD_MARK, 1, MARK_COUNT, MONSTERS[npc.getId()] / 1000.0, true))
		{
			qs.setCond(2);
		}
	}
}
