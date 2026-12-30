#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00632_NecromancersRequest : Quest
{
	
	private const int MYSTERIOUS_WIZARD = 31522;
	
	
	private const int VAMPIRES_HEART = 7542;
	private const int ZOMBIES_BRAIN = 7543;
	
	
	private const int MIN_LEVEL = 63;
	private const int REQUIRED_ITEM_COUNT = 200;
	
	
	private static readonly Dictionary<int, Double> BRAIN_MONSTERS = new();
	private static readonly Dictionary<int, Double> HEART_MONSTERS = new();
	static Q00632_NecromancersRequest()
 {
		BRAIN_MONSTERS.Add(21547, 0.565); 
		BRAIN_MONSTERS.Add(21548, 0.484); 
		BRAIN_MONSTERS.Add(21549, 0.585); 
		BRAIN_MONSTERS.Add(21550, 0.597); 
		BRAIN_MONSTERS.Add(21551, 0.673); 
		BRAIN_MONSTERS.Add(21552, 0.637); 
		BRAIN_MONSTERS.Add(21555, 0.575); 
		BRAIN_MONSTERS.Add(21556, 0.560); 
		BRAIN_MONSTERS.Add(21562, 0.631); 
		BRAIN_MONSTERS.Add(21571, 0.758); 
		BRAIN_MONSTERS.Add(21576, 0.647); 
		BRAIN_MONSTERS.Add(21577, 0.625); 
		BRAIN_MONSTERS.Add(21579, 0.766); 
		
		HEART_MONSTERS.Add(21568, 0.452); 
		HEART_MONSTERS.Add(21569, 0.342); 
		HEART_MONSTERS.Add(21573, 0.499); 
		HEART_MONSTERS.Add(21582, 0.522); 
		HEART_MONSTERS.Add(21585, 0.413); 
		HEART_MONSTERS.Add(21586, 0.496); 
		HEART_MONSTERS.Add(21587, 0.519); 
		HEART_MONSTERS.Add(21588, 0.428); 
		HEART_MONSTERS.Add(21589, 0.439); 
		HEART_MONSTERS.Add(21590, 0.428); 
		HEART_MONSTERS.Add(21591, 0.502); 
		HEART_MONSTERS.Add(21592, 0.370); 
		HEART_MONSTERS.Add(21593, 0.592); 
		HEART_MONSTERS.Add(21594, 0.554); 
		HEART_MONSTERS.Add(21595, 0.392); 
	}
	
	public Q00632_NecromancersRequest()
	{
		Id=632;
		addStartNpc(MYSTERIOUS_WIZARD);
		addTalkId(MYSTERIOUS_WIZARD);
		addKillId(BRAIN_MONSTERS.Keys.ToArray());
		addKillId(HEART_MONSTERS.Keys.ToArray());
		registerQuestItems(VAMPIRES_HEART);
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
			case "31522-104.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					qs.setMemoState(11);
					htmltext = evt;
				}
				break;
			}
			case "31522-201.html":
			{
				htmltext = evt;
				break;
			}
			case "31522-202.html":
			{
				if (qs.isStarted() && (getQuestItemsCount(player, VAMPIRES_HEART) >= REQUIRED_ITEM_COUNT))
				{
					takeItems(player, VAMPIRES_HEART, -1);
					giveAdena(player, 120000, true);
					qs.setMemoState(11);
					htmltext = evt;
				}
				else
				{
					htmltext = "31522-203.html";
				}
				break;
			}
			case "31522-204.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				takeItems(player, VAMPIRES_HEART, -1);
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
			htmltext = player.getLevel() >= MIN_LEVEL ? "31522-101.htm" : "31522-103.htm";
		}
		else if (qs.isStarted())
		{
			if (qs.isMemoState(11))
			{
				htmltext = "31522-106.html";
			}
			else if (qs.isMemoState(12) && (getQuestItemsCount(player, VAMPIRES_HEART) >= REQUIRED_ITEM_COUNT))
			{
				htmltext = "31522-105.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(player, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		int npcId = npc.getId();
		if (BRAIN_MONSTERS.TryGetValue(npcId,out var brainChance))
		{
			giveItemRandomly(member, npc, ZOMBIES_BRAIN, 1, 0, brainChance, true);
			return;
		}
		
		if (giveItemRandomly(member, npc, VAMPIRES_HEART, 1, REQUIRED_ITEM_COUNT, HEART_MONSTERS[npcId], true))
		{
			qs.setCond(2);
			qs.setMemoState(12);
		}
	}
}
