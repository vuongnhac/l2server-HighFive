#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00903_TheCallOfAntharas : Quest
{
	
	private const int THEODRIC = 30755;
	
	
	private const int BEHEMOTH_DRAGON = 29069;
	private const int TARASK_DRAGON = 29190;
	
	
	private const int TARASK_DRAGONS_LEATHER_FRAGMENT = 21991;
	private const int BEHEMOTH_DRAGON_LEATHER = 21992;
	private const int SCROLL_ANTHARAS_CALL = 21897;
	private const int PORTAL_STONE = 3865;
	
	
	private const int MIN_LEVEL = 83;
	private const int DRAGON_RANGE = 8000; 
	
	public Q00903_TheCallOfAntharas()
	{
		Id=903;
		addStartNpc(THEODRIC);
		addTalkId(THEODRIC);
		addKillId(BEHEMOTH_DRAGON, TARASK_DRAGON);
		registerQuestItems(TARASK_DRAGONS_LEATHER_FRAGMENT, BEHEMOTH_DRAGON_LEATHER);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, PORTAL_STONE))
		{
			return null;
		}
		
		if (evt.Equals("30755-05.htm"))
		{
			return evt;
		}
		
		if (!evt.Equals("30755-06.html"))
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCompleted())
		{
			if (!qs.isNowAvailable())
			{
				return "30755-02.html";
			}
			
			qs.setState(Phase.CREATED);
		}
		
		if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "30755-03.html";
			}
			
			return hasQuestItems(player, PORTAL_STONE) ? "30755-01.htm" : "30755-04.html";
		}
		
		if (qs.isCond(1))
		{
			return "30755-07.html";
		}
		
		if (!qs.isCond(2))
		{
			return getNoQuestMsg(player);
		}
		
		giveItems(player, SCROLL_ANTHARAS_CALL, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		qs.exitQuest(QuestFinishType.DAILY, true);
		return "30755-08.html";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(DRAGON_RANGE, npc, player, true))
		{
			return;
		}
		
		int leather = npc.getId() == BEHEMOTH_DRAGON ? BEHEMOTH_DRAGON_LEATHER : TARASK_DRAGONS_LEATHER_FRAGMENT;
		if (hasQuestItems(player, leather))
		{
			return;
		}
		
		giveItems(player, leather, 1);
		
		
		if (hasQuestItems(player, BEHEMOTH_DRAGON_LEATHER, TARASK_DRAGONS_LEATHER_FRAGMENT))
		{
			qs.setCond(2, true);
			return;
		}
		
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, true);
	}
}
