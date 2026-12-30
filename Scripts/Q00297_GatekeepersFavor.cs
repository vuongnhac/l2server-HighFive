#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00297_GatekeepersFavor : Quest
{
	
	private const int WIRPHY = 30540;
	
	
	private const int WHINSTONE_GOLEM = 20521;
	
	
	private const int STARSTONE = 1573;
	private const int GATEKEEPER_TOKEN = 1659;
	
	
	private const int MIN_LEVEL = 15;
	private const int STARSTONE_COUNT = 20;
	
	public Q00297_GatekeepersFavor()
	{
		Id=297;
		addStartNpc(WIRPHY);
		addTalkId(WIRPHY);
		addKillId(WHINSTONE_GOLEM);
		registerQuestItems(STARSTONE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.equalsIgnoreCase("30540-03.htm"))
		{
			return null;
		}
		
		if (!qs.isCreated())
		{
			return null;
		}
		
		if (player.getLevel() < MIN_LEVEL)
		{
			return "30540-01.htm";
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return "30540-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (qs.isCond(1))
		{
			return "30540-04.html";
		}
		
		if (!qs.isCond(2) || (getQuestItemsCount(player, STARSTONE) < STARSTONE_COUNT))
		{
			return getNoQuestMsg(player);
		}
		
		giveItems(player, GATEKEEPER_TOKEN, 2);
		qs.exitQuest(true, true);
		return "30540-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || (getQuestItemsCount(killer, STARSTONE) >= STARSTONE_COUNT))
		{
			return;
		}
		
		
		if (getRandom(2) != 0)
		{
			return;
		}
		
		giveItems(killer, STARSTONE, 1);
		if (getQuestItemsCount(killer, STARSTONE) >= STARSTONE_COUNT)
		{
			qs.setCond(2, true);
		}
		else
		{
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
