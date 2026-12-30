#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00906_TheCallOfValakas : Quest
{
	
	private const int KLEIN = 31540;
	
	
	private const int LAVASAURUS_ALPHA = 29029;
	
	
	private const int LAVASAURUS_ALPHA_FRAGMENT = 21993;
	private const int SCROLL_VALAKAS_CALL = 21895;
	private const int VACUALITE_FLOATING_STONE = 7267;
	
	
	private const int MIN_LEVEL = 83;
	private const int DRAGON_RANGE = 8000; 
	
	public Q00906_TheCallOfValakas()
	{
		Id=906;
		addStartNpc(KLEIN);
		addTalkId(KLEIN);
		addKillId(LAVASAURUS_ALPHA);
		registerQuestItems(LAVASAURUS_ALPHA_FRAGMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, VACUALITE_FLOATING_STONE))
		{
			return null;
		}
		
		if (evt.Equals("31540-05.htm"))
		{
			return evt;
		}
		
		if (!evt.Equals("31540-06.html"))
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
				return "31540-02.html";
			}
			
			qs.setState(Phase.CREATED);
		}
		
		if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "31540-03.html";
			}
			
			return hasQuestItems(player, VACUALITE_FLOATING_STONE) ? "31540-01.htm" : "31540-04.html";
		}
		
		if (qs.isCond(1))
		{
			return "31540-07.html";
		}
		
		if (!qs.isCond(2))
		{
			return getNoQuestMsg(player);
		}
		
		giveItems(player, SCROLL_VALAKAS_CALL, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		qs.exitQuest(QuestFinishType.DAILY, true);
		return "31540-08.html";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(1) || hasQuestItems(player, LAVASAURUS_ALPHA_FRAGMENT) || !LocationUtil.checkIfInRange(DRAGON_RANGE, npc, player, true))
		{
			return;
		}
		
		giveItems(player, LAVASAURUS_ALPHA_FRAGMENT, 1);
		qs.setCond(2, true);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, true);
	}
}
