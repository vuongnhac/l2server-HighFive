#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00640_TheZeroHour : Quest
{static Q00640_TheZeroHour(){
		MOBS.Add(22617, new int[]
		{
			727,
			1,
			0
		}); 
		MOBS.Add(22618, new int[]
		{
			750,
			1,
			0
		}); 
		MOBS.Add(22619, new int[]
		{
			773,
			1,
			0
		}); 
		MOBS.Add(22620, new int[]
		{
			77,
			2,
			1
		}); 
		MOBS.Add(22621, new int[]
		{
			63,
			2,
			1
		}); 
		MOBS.Add(22622, new int[]
		{
			806,
			1,
			0
		}); 
		MOBS.Add(22623, new int[]
		{
			776,
			1,
			0
		}); 
		MOBS.Add(22625, new int[]
		{
			235,
			2,
			1
		}); 
		MOBS.Add(22626, new int[]
		{
			829,
			1,
			0
		}); 
		MOBS.Add(22627, new int[]
		{
			682,
			1,
			0
		}); 
		MOBS.Add(22628, new int[]
		{
			702,
			1,
			0
		}); 
		MOBS.Add(22629, new int[]
		{
			723,
			1,
			0
		}); 
		MOBS.Add(22630, new int[]
		{
			982,
			1,
			0
		}); 
		MOBS.Add(22631, new int[]
		{
			727,
			1,
			0
		}); 
		MOBS.Add(22633, new int[]
		{
			704,
			1,
			0
		}); 
	
		EXCHANGES.Add("1", new int[]
		{
			12,
			4042,
			1
		}); 
		EXCHANGES.Add("2", new int[]
		{
			6,
			4043,
			1
		}); 
		EXCHANGES.Add("3", new int[]
		{
			6,
			4044,
			1
		}); 
		EXCHANGES.Add("4", new int[]
		{
			81,
			1887,
			10
		}); 
		EXCHANGES.Add("5", new int[]
		{
			33,
			1888,
			5
		}); 
		EXCHANGES.Add("6", new int[]
		{
			30,
			1889,
			10
		}); 
		EXCHANGES.Add("7", new int[]
		{
			150,
			5550,
			10
		}); 
		EXCHANGES.Add("8", new int[]
		{
			131,
			1890,
			10
		}); 
		EXCHANGES.Add("9", new int[]
		{
			123,
			1893,
			5
		}); 
	}
	
	private const int KAHMAN = 31554;
	
	
	private const int FANG_OF_STAKATO = 8085;
	
	
	private static readonly Dictionary<int, int[]> MOBS = new();
	
	
	
	private static readonly Dictionary<string, int[]> EXCHANGES = new();
	
	
	
	private const int MIN_LEVEL = 66;
	
	public Q00640_TheZeroHour()
	{
		Id=640;
		addStartNpc(KAHMAN);
		addTalkId(KAHMAN);
		addKillId(MOBS.Keys.ToArray());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31554-02.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasFoundTheNest(player))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!qs.isCond(1))
		{
			return null;
		}
		
		if (EXCHANGES.TryGetValue(evt,out var exchange))
		{
			if (getQuestItemsCount(player, FANG_OF_STAKATO) < exchange[0])
			{
				return "31554-06.htm";
			}
			
			takeItems(player, FANG_OF_STAKATO, exchange[0]);
			giveItems(player, exchange[1], exchange[2]);
			return "31554-09.htm";
		}
		
		if (evt.Equals("31554-08.htm"))
		{
			qs.exitQuest(true, true);
			return evt;
		}
		
		if (evt.Equals("31554-05.htm") || evt.Equals("31554-07.htm"))
		{
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "31554-00.htm";
			}
			
			return hasFoundTheNest(player) ? "31554-01.htm" : "31554-10.htm";
		}
		
		if (qs.isCond(1))
		{
			return hasQuestItems(player, FANG_OF_STAKATO) ? "31554-04.htm" : "31554-03.htm";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		
		int[] drop = MOBS[npc.getId()];
		int count = getRandom(1000) < drop[0] ? drop[1] : drop[2];
		if (count == 0)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, FANG_OF_STAKATO, count);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private static bool hasFoundTheNest(Player player)
	{
		QuestState qs = player.getQuestState("Q00109_InSearchOfTheNest");
		return (qs != null) && qs.isCompleted();
	}
}
