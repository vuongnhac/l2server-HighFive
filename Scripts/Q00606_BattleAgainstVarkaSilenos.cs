#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00606_BattleAgainstVarkaSilenos : Quest
{
	
	private const int KADUN = 31370;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00606_BattleAgainstVarkaSilenos()
 {
		MOBS.Add(21350, 500); 
		MOBS.Add(21353, 510); 
		MOBS.Add(21354, 522); 
		MOBS.Add(21355, 519); 
		MOBS.Add(21357, 529); 
		MOBS.Add(21358, 529); 
		MOBS.Add(21360, 539); 
		MOBS.Add(21362, 539); 
		MOBS.Add(21364, 558); 
		MOBS.Add(21365, 568); 
		MOBS.Add(21366, 568); 
		MOBS.Add(21368, 568); 
		MOBS.Add(21369, 664); 
		MOBS.Add(21371, 713); 
		MOBS.Add(21373, 738); 
	}
	
	
	private const int HORN = 7186;
	private const int MANE = 7233;
	
	
	private const int MIN_LEVEL = 74;
	private const int MANE_COUNT = 100;
	
	public Q00606_BattleAgainstVarkaSilenos()
	{
		Id=606;
		addStartNpc(KADUN);
		addTalkId(KADUN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(MANE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "31370-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				break;
			}
			case "31370-06.html":
			{
				break;
			}
			case "31370-07.html":
			{
				if (!qs.isStarted() || (getQuestItemsCount(player, MANE) < MANE_COUNT))
				{
					return "31370-08.html";
				}
				
				takeItems(player, MANE, MANE_COUNT);
				giveItems(player, HORN, 20);
				break;
			}
			case "31370-09.html":
			{
				qs.exitQuest(true, true);
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "31370-01.htm" : "31370-02.htm";
		}
		
		if (qs.isStarted())
		{
			return hasQuestItems(player, MANE) ? "31370-04.html" : "31370-05.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player member = getRandomPartyMember(killer, 1);
		if ((member == null) || (getRandom(1000) >= MOBS[npc.getId()]))
		{
			return;
		}
		
		giveItems(member, MANE, 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
