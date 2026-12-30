#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00353_PowerOfDarkness : Quest
{
	
	private const int GALMAN = 31044;
	
	
	private const int STONE = 5862;
	
	
	private const int MIN_LEVEL = 55;
	
	
	private static readonly Dictionary<int, Double> MOBS = new();
	static Q00353_PowerOfDarkness()
 {
		MOBS.Add(20244, 0.70); 
		MOBS.Add(20245, 0.72); 
		MOBS.Add(20283, 0.70); 
		MOBS.Add(20284, 0.72); 
	}
	
	public Q00353_PowerOfDarkness()
	{
		Id=353;
		registerQuestItems(STONE);
		addStartNpc(GALMAN);
		addTalkId(GALMAN);
		addKillId(MOBS.Keys.ToArray());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return htmltext;
		}
		
		if (evt.Equals("31044-04.htm"))
		{
			qs.startQuest();
		}
		else if (evt.Equals("31044-08.htm"))
		{
			qs.exitQuest(true, true);
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = getNoQuestMsg(player);
		QuestState qs = getQuestState(player, true);
		
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getLevel() < MIN_LEVEL) ? "31044-01.htm" : "31044-02.htm";
				break;
			}
			case Phase.STARTED:
			{
				long stones = getQuestItemsCount(player, STONE);
				if (stones == 0)
				{
					htmltext = "31044-05.htm";
				}
				else
				{
					htmltext = "31044-06.htm";
					takeItems(player, STONE, -1);
					giveAdena(player, 11540 + (230 * stones), true);
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs != null)
		{
			giveItemRandomly(qs.getPlayer(), npc, STONE, 1, 0, MOBS[npc.getId()], true);
		}
	}
}
