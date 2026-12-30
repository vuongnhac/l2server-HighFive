#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00613_ProveYourCourageVarka : Quest
{
	
	private const int ASHAS = 31377;
	
	
	private const int HEKATON = 25299;
	
	
	private const int HEKATON_HEAD = 7240;
	private const int VALOR_FEATHER = 7229;
	private const int VARKA_ALLIANCE_THREE = 7223;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q00613_ProveYourCourageVarka()
	{
		Id=613;
		addStartNpc(ASHAS);
		addTalkId(ASHAS);
		addKillId(HEKATON);
		registerQuestItems(HEKATON_HEAD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31377-04.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, VARKA_ALLIANCE_THREE))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("31377-07.html"))
		{
			return null;
		}
		
		if (!qs.isCond(2) || !hasQuestItems(player, HEKATON_HEAD))
		{
			return getNoQuestMsg(player);
		}
		
		giveItems(player, VALOR_FEATHER, 1);
		addExpAndSp(player, 10000, 0);
		qs.exitQuest(true, true);
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "31377-03.htm";
			}
			
			return hasQuestItems(player, VARKA_ALLIANCE_THREE) ? "31377-01.htm" : "31377-02.htm";
		}
		
		if (qs.isStarted())
		{
			return (qs.isCond(2) && hasQuestItems(player, HEKATON_HEAD)) ? "31377-05.html" : "31377-06.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		giveItems(player, HEKATON_HEAD, 1);
		qs.setCond(2, true);
	}
}
