#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00601_WatchingEyes : Quest
{
	
	private const int EYE_OF_ARGOS = 31683;
	
	
	private const int PROOF_OF_AVENGER = 7188;
	
	
	private const int MIN_LEVEL = 71;
	private const int REQUIRED_PROOFS = 100;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00601_WatchingEyes()
 {
		MOBS.Add(21308, 790);
		MOBS.Add(21309, 820);
		MOBS.Add(21306, 850);
		MOBS.Add(21310, 680);
		MOBS.Add(21311, 630);
	}
	
	
	private static readonly int[][] REWARD =
	{
		
		new int[] { 6699, 90000, 200 },
		new int[] { 6698, 80000, 400 },
		new int[] { 6700, 40000, 500 },
		new int[] { 0, 230000, 1000 }
		
	};
	
	public Q00601_WatchingEyes()
	{
		Id=601;
		addStartNpc(EYE_OF_ARGOS);
		addTalkId(EYE_OF_ARGOS);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(PROOF_OF_AVENGER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31683-02.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("31683-05.html") || !qs.isStarted())
		{
			return null;
		}
		
		if (getQuestItemsCount(player, PROOF_OF_AVENGER) < REQUIRED_PROOFS)
		{
			return "31683-06.html";
		}
		
		int roll = getRandom(1000);
		foreach (int[] reward in REWARD)
		{
			if (roll >= reward[2])
			{
				continue;
			}
			
			if (reward[0] != 0)
			{
				giveItems(player, reward[0], 5);
				addExpAndSp(player, 120000, 10000);
			}
			
			giveAdena(player, reward[1], true);
			break;
		}
		
		qs.exitQuest(true, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "31683-01.htm" : "31683-00.htm";
		}
		
		if (qs.isStarted())
		{
			return qs.isCond(1) ? "31683-03.html" : "31683-04.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || (getRandom(1000) >= MOBS[npc.getId()]))
		{
			return;
		}
		
		giveItems(player, PROOF_OF_AVENGER, 1);
		if (getQuestItemsCount(player, PROOF_OF_AVENGER) >= REQUIRED_PROOFS)
		{
			qs.setCond(2, true);
		}
		else
		{
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
