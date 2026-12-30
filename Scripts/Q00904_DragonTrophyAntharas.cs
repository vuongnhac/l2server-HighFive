#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00904_DragonTrophyAntharas : Quest
{
	
	private const int THEODRIC = 30755;
	
	
	private const int ANTHARAS = 29068;
	
	
	private const int MEDAL_OF_GLORY = 21874;
	private const int PORTAL_STONE = 3865;
	
	
	private const int MIN_LEVEL = 84;
	private const int MEDAL_COUNT = 30;
	private const int DRAGON_RANGE = 8000; 
	
	public Q00904_DragonTrophyAntharas()
	{
		Id=904;
		addStartNpc(THEODRIC);
		addTalkId(THEODRIC);
		addKillId(ANTHARAS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, PORTAL_STONE))
		{
			return null;
		}
		
		switch (evt)
		{
			case "30755-05.htm":
			case "30755-06.htm":
			{
				return evt;
			}
			case "30755-07.html":
			{
				qs.startQuest();
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCompleted())
		{
			if (!qs.isNowAvailable())
			{
				return "30755-03.html";
			}
			
			qs.setState(Phase.CREATED);
		}
		
		if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "30755-02.html";
			}
			
			return hasQuestItems(player, PORTAL_STONE) ? "30755-01.htm" : "30755-04.html";
		}
		
		if (qs.isCond(1))
		{
			return "30755-08.html";
		}
		
		if (!qs.isCond(2))
		{
			return getNoQuestMsg(player);
		}
		
		giveItems(player, MEDAL_OF_GLORY, MEDAL_COUNT);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		qs.exitQuest(QuestFinishType.DAILY, true);
		return "30755-09.html";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && qs.isCond(1) && LocationUtil.checkIfInRange(DRAGON_RANGE, npc, player, true))
		{
			qs.setCond(2, true);
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, true);
	}
}
