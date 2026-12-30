#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00607_ProveYourCourageKetra : Quest
{
	
	private const int KADUN = 31370;
	
	
	private const int SHADITH = 25309;
	
	
	private const int SHADITH_HEAD = 7235;
	private const int VALOR_TOTEM = 7219;
	private const int KETRA_ALLIANCE_THREE = 7213;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q00607_ProveYourCourageKetra()
	{
		Id=607;
		addStartNpc(KADUN);
		addTalkId(KADUN);
		addKillId(SHADITH);
		registerQuestItems(SHADITH_HEAD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31370-04.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, KETRA_ALLIANCE_THREE))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!evt.Equals("31370-07.html"))
		{
			return null;
		}
		
		if (!qs.isCond(2) || !hasQuestItems(player, SHADITH_HEAD))
		{
			return getNoQuestMsg(player);
		}
		
		giveItems(player, VALOR_TOTEM, 1);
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
				return "31370-03.htm";
			}
			
			return hasQuestItems(player, KETRA_ALLIANCE_THREE) ? "31370-01.htm" : "31370-02.htm";
		}
		
		if (qs.isStarted())
		{
			return (qs.isCond(2) && hasQuestItems(player, SHADITH_HEAD)) ? "31370-05.html" : "31370-06.html";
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
		
		giveItems(player, SHADITH_HEAD, 1);
		qs.setCond(2, true);
	}
}
