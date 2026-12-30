#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00698_BlockTheLordsEscape : Quest
{
	
	private const int TEPIOS = 32603;
	
	
	private const int VESPER_STONE = 14052;
	
	
	private const int MIN_LEVEL = 80;
	private const int RESURRECTION_STAGE = 6;
	
	public Q00698_BlockTheLordsEscape()
	{
		Id=698;
		addStartNpc(TEPIOS);
		addTalkId(TEPIOS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		bool briefing = evt.Equals("32603-02.html");
		if (!briefing && !evt.Equals("32603-03.html"))
		{
			return null;
		}
		
		
		if (Scene.Seed.getCurrentStage() != RESURRECTION_STAGE)
		{
			return "32603-00a.html";
		}
		
		if (briefing)
		{
			return evt;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32603-01.htm" : "32603-00.html";
		}
		
		if (!qs.isStarted() || !qs.isCond(1))
		{
			return getNoQuestMsg(player);
		}
		
		if (qs.getInt("defenceDone") == 0)
		{
			return "32603-04.html";
		}
		
		
		giveItems(player, VESPER_STONE, 8 + getRandom(getRandom(2) == 0 ? 5 : 19) + getRandom(4));
		qs.exitQuest(true, true);
		return "32603-05.html";
	}
}
