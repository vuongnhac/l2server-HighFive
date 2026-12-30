#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00644_GraveRobberAnnihilation : Quest
{
	
	private const int KARUDA = 32017;
	
	
	private const int ORC_GOODS = 8088;
	
	
	private const int MIN_LEVEL = 20;
	private const int ORC_GOODS_REQUIRED_COUNT = 120;
	
	
	private static readonly Dictionary<int, Double> MONSTER_DROP_CHANCES = new();
	static Q00644_GraveRobberAnnihilation(){
		MONSTER_DROP_CHANCES.Add(22003, 0.714); 
		MONSTER_DROP_CHANCES.Add(22004, 0.841); 
		MONSTER_DROP_CHANCES.Add(22005, 0.746); 
		MONSTER_DROP_CHANCES.Add(22006, 0.778); 
		MONSTER_DROP_CHANCES.Add(22008, 0.810); 
	
		REWARDS.Add("varnish", new ItemHolder(1865, 30)); 
		REWARDS.Add("animalskin", new ItemHolder(1867, 40)); 
		REWARDS.Add("animalbone", new ItemHolder(1872, 40)); 
		REWARDS.Add("charcoal", new ItemHolder(1871, 30)); 
		REWARDS.Add("coal", new ItemHolder(1870, 30)); 
		REWARDS.Add("ironore", new ItemHolder(1869, 30)); 
	}
	
	
	private static readonly Dictionary<string, ItemHolder> REWARDS = new();
	
	
	public Q00644_GraveRobberAnnihilation()
	{
		Id=644;
		addStartNpc(KARUDA);
		addTalkId(KARUDA);
		addKillId(MONSTER_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(ORC_GOODS);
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
			case "32017-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32017-06.html":
			{
				return qs.isCond(2) && (getQuestItemsCount(player, ORC_GOODS) >= ORC_GOODS_REQUIRED_COUNT) ? evt : null;
			}
			case "varnish":
			case "animalskin":
			case "animalbone":
			case "charcoal":
			case "coal":
			case "ironore":
			{
				if (!qs.isCond(2) || (getQuestItemsCount(player, ORC_GOODS) < ORC_GOODS_REQUIRED_COUNT))
				{
					return null;
				}
				
				ItemHolder reward = REWARDS[evt];
				giveItems(player, reward.getId(), reward.getCount());
				qs.exitQuest(true, true);
				return "32017-07.html";
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32017-01.htm" : "32017-02.htm";
		}
		
		if (qs.isStarted())
		{
			return qs.isCond(2) && (getQuestItemsCount(player, ORC_GOODS) >= ORC_GOODS_REQUIRED_COUNT) ? "32017-04.html" : "32017-05.html";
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
		
		
		if (giveItemRandomly(qs.getPlayer(), npc, ORC_GOODS, 1, ORC_GOODS_REQUIRED_COUNT, MONSTER_DROP_CHANCES[npc.getId()], true))
		{
			qs.setCond(2);
		}
	}
}
