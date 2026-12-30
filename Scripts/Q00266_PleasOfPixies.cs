#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00266_PleasOfPixies : Quest
{
	
	private const int PIXY_MURIKA = 31852;
	
	
	private const int PREDATORS_FANG = 1334;
	
	
	private const int ELDER_RED_KELTIR = 20537;
	private const int GRAY_WOLF = 20525;
	
	
	private static readonly Dictionary<int, List<FangDrop>> MONSTERS = new();
	static Q00266_PleasOfPixies(){
		MONSTERS.Add(ELDER_RED_KELTIR, Arrays.asList(new FangDrop(10, 2)));
		MONSTERS.Add(GRAY_WOLF, Arrays.asList(new FangDrop(5, 2), new FangDrop(10, 3)));
		MONSTERS.Add(20534, Arrays.asList(new FangDrop(6, 1))); 
		MONSTERS.Add(20530, Arrays.asList(new FangDrop(8, 1))); 
	
		REWARDS.Add(0, Arrays.asList(new ItemHolder(1337, 1), new ItemHolder(3032, 1))); 
		REWARDS.Add(1, Arrays.asList(new ItemHolder(2176, 1), new ItemHolder(1338, 1))); 
		REWARDS.Add(2, Arrays.asList(new ItemHolder(1339, 1), new ItemHolder(1061, 1))); 
		REWARDS.Add(3, Arrays.asList(new ItemHolder(1336, 1), new ItemHolder(1060, 1))); 
	}
	
	
	private static readonly Dictionary<int, List<ItemHolder>> REWARDS = new();
	
	
	
	private const int MIN_LEVEL = 3;
	private const int REQUIRED_FANGS = 100;
	
	public Q00266_PleasOfPixies()
	{
		Id=266;
		addStartNpc(PIXY_MURIKA);
		addTalkId(PIXY_MURIKA);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(PREDATORS_FANG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals("31852-04.htm") || (player.getRace() != Race.ELF) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated())
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			if (player.getRace() != Race.ELF)
			{
				return "31852-01.htm";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "31852-03.htm" : "31852-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (getQuestItemsCount(player, PREDATORS_FANG) < REQUIRED_FANGS)
		{
			return "31852-05.html";
		}
		
		int chance = getRandom(100);
		int reward;
		if (chance < 2)
		{
			reward = 0;
			player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
		}
		else if (chance < 20)
		{
			reward = 1;
		}
		else if (chance < 45)
		{
			reward = 2;
		}
		else
		{
			reward = 3;
		}
		
		foreach (ItemHolder item in REWARDS[reward])
		{
			rewardItems(player, item);
		}
		
		qs.exitQuest(true, true);
		return "31852-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		int npcId = npc.getId();
		QuestState qs = ((npcId == ELDER_RED_KELTIR) || (npcId == GRAY_WOLF)) ? getRandomPartyMemberState(killer, 1, 1, npc) : getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		int chance = getRandom(10);
		foreach (FangDrop drop in MONSTERS[npcId])
		{
			if (chance >= drop.getChance())
			{
				continue;
			}
			
			if (giveItemRandomly(qs.getPlayer(), npc, PREDATORS_FANG, drop.getCount(), REQUIRED_FANGS, 1, true))
			{
				qs.setCond(2);
			}
			break;
		}
	}
	
	internal class FangDrop
	{
		private int _chance;
		private int _count;
		
		public FangDrop(int chance, int count)
		{
			_chance = chance;
			_count = count;
		}
		
		public int getChance()
		{
			return _chance;
		}
		
		public int getCount()
		{
			return _count;
		}
	}
}
