#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00608_SlayTheEnemyCommanderKetra : Quest
{
	
	private const int KADUN = 31370;
	
	
	private const int MOS = 25312;
	
	
	private const int MOS_HEAD = 7236;
	private const int WISDOM_TOTEM = 7220;
	private const int KETRA_ALLIANCE_FOUR = 7214;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q00608_SlayTheEnemyCommanderKetra()
	{
		Id=608;
		addStartNpc(KADUN);
		addTalkId(KADUN);
		addKillId(MOS);
		registerQuestItems(MOS_HEAD);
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
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, KETRA_ALLIANCE_FOUR))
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
		
		if (!qs.isCond(2) || !hasQuestItems(player, MOS_HEAD))
		{
			return getNoQuestMsg(player);
		}
		
		giveItems(player, WISDOM_TOTEM, 1);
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
			
			return hasQuestItems(player, KETRA_ALLIANCE_FOUR) ? "31370-01.htm" : "31370-02.htm";
		}
		
		if (qs.isStarted())
		{
			return (qs.isCond(2) && hasQuestItems(player, MOS_HEAD)) ? "31370-05.html" : "31370-06.html";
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
		
		giveItems(player, MOS_HEAD, 1);
		qs.setCond(2, true);
	}
}
