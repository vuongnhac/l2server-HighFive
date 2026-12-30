#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10268_ToTheSeedOfInfinity : Quest
{
	
	private const int KEUCEREUS = 32548;
	private const int TEPIOS = 32603;
	
	
	private const int INTRODUCTION = 13811;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q10268_ToTheSeedOfInfinity()
	{
		Id=10268;
		addStartNpc(KEUCEREUS);
		addTalkId(KEUCEREUS, TEPIOS);
		registerQuestItems(INTRODUCTION);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		switch (evt)
		{
			case "32548-02.htm":
			case "32548-03.html":
			case "32548-04.htm":
			{
				return evt;
			}
			case "32548-05.html":
			{
				qs.startQuest();
				giveItems(player, INTRODUCTION, 1);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == TEPIOS)
		{
			if (qs.isCompleted())
			{
				return "32530-02.html";
			}
			
			
			if (!qs.isCond(1) || !hasQuestItems(player, INTRODUCTION))
			{
				return getNoQuestMsg(player);
			}
			
			giveAdena(player, 16671, true);
			addExpAndSp(player, 100640, 10098);
			qs.exitQuest(false, true);
			return "32530-01.html";
		}
		
		if (qs.isCompleted())
		{
			return "32548-0a.html";
		}
		
		if (qs.isStarted())
		{
			return "32548-06.html";
		}
		
		return player.getLevel() < MIN_LEVEL ? "32548-00.html" : "32548-01.htm";
	}
}
