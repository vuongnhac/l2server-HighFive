#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00259_RequestFromTheFarmOwner : Quest
{
	
	private const int EDMOND = 30497;
	private const int MARIUS = 30405;
	
	
	private static readonly int[] MONSTERS =
	{
		20103, 
		20106, 
		20108, 
	};
	
	
	private const int SPIDER_SKIN = 1495;
	
	
	private const int MIN_LEVEL = 15;
	private const int SKIN_COUNT = 10;
	private const int SKIN_REWARD = 25;
	private const int SKIN_BONUS = 250;
	private static readonly Dictionary<string, ItemHolder> CONSUMABLES = new();
	static Q00259_RequestFromTheFarmOwner()
 {
		CONSUMABLES.Add("30405-04.html", new ItemHolder(1061, 2)); 
		CONSUMABLES.Add("30405-05.html", new ItemHolder(17, 250)); 
		CONSUMABLES.Add("30405-05a.html", new ItemHolder(1835, 60)); 
		CONSUMABLES.Add("30405-05c.html", new ItemHolder(2509, 30)); 
	}
	
	public Q00259_RequestFromTheFarmOwner()
	{
		Id=259;
		addStartNpc(EDMOND);
		addTalkId(EDMOND, MARIUS);
		addKillId(MONSTERS);
		registerQuestItems(SPIDER_SKIN);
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
			case "30405-03.html":
			case "30405-05b.html":
			case "30405-05d.html":
			case "30497-07.html":
			{
				htmltext = evt;
				break;
			}
			case "30405-04.html":
			case "30405-05.html":
			case "30405-05a.html":
			case "30405-05c.html":
			{
				if (getQuestItemsCount(player, SPIDER_SKIN) >= SKIN_COUNT)
				{
					giveItems(player, CONSUMABLES[evt]);
					takeItems(player, SPIDER_SKIN, SKIN_COUNT);
					htmltext = evt;
				}
				break;
			}
			case "30405-06.html":
			{
				htmltext = (getQuestItemsCount(player, SPIDER_SKIN) >= SKIN_COUNT) ? evt : "30405-07.html";
				break;
			}
			case "30497-03.html":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30497-06.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		if (npcId == EDMOND)
		{
			if (qs.isCreated())
			{
				htmltext = (player.getLevel() >= MIN_LEVEL) ? "30497-02.htm" : "30497-01.html";
			}
			else if (qs.isStarted())
			{
				long skins = getQuestItemsCount(player, SPIDER_SKIN);
				if (skins > 0)
				{
					giveAdena(player, (skins * SKIN_REWARD) + ((skins >= SKIN_COUNT) ? SKIN_BONUS : 0), true);
					takeItems(player, SPIDER_SKIN, -1);
					htmltext = "30497-05.html";
				}
				else
				{
					htmltext = "30497-04.html";
				}
			}
		}
		
		else if ((npcId == MARIUS) && qs.isStarted())
		{
			htmltext = (getQuestItemsCount(player, SPIDER_SKIN) >= SKIN_COUNT) ? "30405-02.html" : "30405-01.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		giveItems(member, SPIDER_SKIN, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
