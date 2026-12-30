#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00366_SilverHairedShaman : Quest
{
	
	private const int DIETER = 30111;
	
	
	private const int SAIRONS_SILVER_HAIR = 5874;
	
	
	private const int MIN_LEVEL = 48;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00366_SilverHairedShaman()
 {
		MOBS.Add(20986, 80); 
		MOBS.Add(20987, 73); 
		MOBS.Add(20988, 80); 
	}
	
	public Q00366_SilverHairedShaman()
	{
		Id=366;
		addStartNpc(DIETER);
		addTalkId(DIETER);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(SAIRONS_SILVER_HAIR);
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
			case "30111-02.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "30111-05.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "30111-06.html":
			{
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
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "30111-01.htm" : "30111-03.html";
		}
		else if (qs.isStarted())
		{
			if (hasQuestItems(player, SAIRONS_SILVER_HAIR))
			{
				long itemCount = getQuestItemsCount(player, SAIRONS_SILVER_HAIR);
				giveAdena(player, (itemCount * 500) + 29000, true);
				takeItems(player, SAIRONS_SILVER_HAIR, -1);
				htmltext = "30111-04.html";
			}
			else
			{
				htmltext = "30111-07.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override bool checkPartyMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		return ((qs != null) && qs.isStarted());
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if ((qs != null) && (getRandom(100) < MOBS[npc.getId()]))
		{
			giveItemRandomly(qs.getPlayer(), npc, SAIRONS_SILVER_HAIR, 1, 0, 1, true);
		}
	}
}
