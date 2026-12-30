#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00385_YokeOfThePast : Quest
{
	
	
	private static readonly int[] ZIGGURATS =
	{
		31095, 31096, 31097, 31098, 31099, 31100, 31101,
		31102, 31103, 31104, 31105, 31106, 31107, 31108,
		31109, 31110, 31114, 31115, 31116, 31117, 31118,
		31119, 31120, 31121, 31122, 31123, 31124, 31125
	};
	
	
	
	private const int SCROLL_OF_ANCIENT_MAGIC = 5902;
	
	
	private const int BLANK_SCROLL = 5965;
	
	
	private static readonly Dictionary<int, Double> MONSTER_CHANCES = new();
	static Q00385_YokeOfThePast(){
		MONSTER_CHANCES.Add(21144, 0.306); 
		MONSTER_CHANCES.Add(21156, 0.994); 
		MONSTER_CHANCES.Add(21208, 0.146); 
		MONSTER_CHANCES.Add(21209, 0.166); 
		MONSTER_CHANCES.Add(21210, 0.202); 
		MONSTER_CHANCES.Add(21211, 0.212); 
		MONSTER_CHANCES.Add(21213, 0.274); 
		MONSTER_CHANCES.Add(21214, 1.0); 
		MONSTER_CHANCES.Add(21215, 0.360); 
		MONSTER_CHANCES.Add(21217, 0.460); 
		MONSTER_CHANCES.Add(21218, 0.558); 
		MONSTER_CHANCES.Add(21219, 0.578); 
		MONSTER_CHANCES.Add(21221, 0.710); 
		MONSTER_CHANCES.Add(21222, 0.842); 
		MONSTER_CHANCES.Add(21223, 0.862); 
		MONSTER_CHANCES.Add(21224, 0.940); 
		MONSTER_CHANCES.Add(21236, 0.238); 
		MONSTER_CHANCES.Add(21237, 0.274); 
		MONSTER_CHANCES.Add(21238, 0.342); 
		MONSTER_CHANCES.Add(21239, 0.360); 
		MONSTER_CHANCES.Add(21240, 0.410); 
		MONSTER_CHANCES.Add(21241, 0.460); 
		MONSTER_CHANCES.Add(21242, 0.558); 
		MONSTER_CHANCES.Add(21243, 1.0); 
		MONSTER_CHANCES.Add(21244, 0.642); 
		MONSTER_CHANCES.Add(21245, 0.710); 
		MONSTER_CHANCES.Add(21246, 0.842); 
		MONSTER_CHANCES.Add(21247, 0.862); 
		MONSTER_CHANCES.Add(21248, 0.940); 
	
		DOUBLE_CHANCES.Add(21225, 30); 
		DOUBLE_CHANCES.Add(21226, 202); 
		DOUBLE_CHANCES.Add(21227, 290); 
		DOUBLE_CHANCES.Add(21228, 316); 
		DOUBLE_CHANCES.Add(21229, 426); 
		DOUBLE_CHANCES.Add(21230, 646); 
		DOUBLE_CHANCES.Add(21231, 654); 
		DOUBLE_CHANCES.Add(21249, 960); 
		DOUBLE_CHANCES.Add(21250, 797); 
		DOUBLE_CHANCES.Add(21251, 700); 
		DOUBLE_CHANCES.Add(21252, 683); 
		DOUBLE_CHANCES.Add(21253, 573); 
		DOUBLE_CHANCES.Add(21254, 353); 
		DOUBLE_CHANCES.Add(21255, 240); 
	}
	
	
	private static readonly Dictionary<int,int> DOUBLE_CHANCES = new();
	
	
	
	private const int MIN_LEVEL = 20;
	
	public Q00385_YokeOfThePast()
	{
		Id=385;
		addStartNpc(ZIGGURATS);
		addTalkId(ZIGGURATS);
		addKillId(MONSTER_CHANCES.Keys.ToArray());
		addKillId(DOUBLE_CHANCES.Keys.ToArray());
		registerQuestItems(SCROLL_OF_ANCIENT_MAGIC);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs != null)
		{
			switch (evt)
			{
				case "ziggurat-03.htm":
				case "ziggurat-04.htm":
				case "ziggurat-06.htm":
				case "ziggurat-07.htm":
				{
					htmltext = evt;
					break;
				}
				case "ziggurat-05.htm":
				{
					if (qs.isCreated())
					{
						qs.startQuest();
					}
					
					htmltext = evt;
					break;
				}
				case "ziggurat-10.html":
				{
					qs.exitQuest(true, true);
					htmltext = evt;
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (talker.getLevel() >= MIN_LEVEL) ? "ziggurat-01.htm" : "ziggurat-02.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (hasQuestItems(talker, SCROLL_OF_ANCIENT_MAGIC))
				{
					rewardItems(talker, BLANK_SCROLL, getQuestItemsCount(talker, SCROLL_OF_ANCIENT_MAGIC));
					takeItems(talker, SCROLL_OF_ANCIENT_MAGIC, -1);
					htmltext = "ziggurat-09.html";
				}
				else
				{
					htmltext = "ziggurat-08.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		Player rewarded = qs.getPlayer();
		int npcId = npc.getId();
		if (!DOUBLE_CHANCES.TryGetValue(npcId,out var doubleChance))
		{
			giveItemRandomly(rewarded, npc, SCROLL_OF_ANCIENT_MAGIC, 1, 0, MONSTER_CHANCES[npcId], true);
			return;
		}
		
		giveItemRandomly(rewarded, npc, SCROLL_OF_ANCIENT_MAGIC, (getRandom(1000) < doubleChance) ? 2 : 1, 0, 1, true);
	}
}
