#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00272_WrathOfAncestors : Quest
{
	
	private const int LIVINA = 30572;
	
	
	private const int GRAVE_ROBBERS_HEAD = 1474;
	
	
	private static readonly int[] MONSTERS =
	{
		20319, 
		20320, 
	};
	
	
	private const int MIN_LEVEL = 5;
	private const int REQUIRED_HEADS = 50;
	
	public Q00272_WrathOfAncestors()
	{
		Id=272;
		addStartNpc(LIVINA);
		addTalkId(LIVINA);
		addKillId(MONSTERS);
		registerQuestItems(GRAVE_ROBBERS_HEAD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.equalsIgnoreCase("30572-04.htm") || (player.getRace() != Race.ORC) || (player.getLevel() < MIN_LEVEL))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCreated())
		{
			return null;
		}
		
		qs.startQuest();
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			if (player.getRace() != Race.ORC)
			{
				return "30572-01.htm";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "30572-03.htm" : "30572-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (getQuestItemsCount(player, GRAVE_ROBBERS_HEAD) < REQUIRED_HEADS)
		{
			return "30572-05.html";
		}
		
		giveAdena(player, 1500, true);
		qs.exitQuest(true, true);
		return "30572-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		giveItems(killer, GRAVE_ROBBERS_HEAD, 1);
		if (getQuestItemsCount(killer, GRAVE_ROBBERS_HEAD) >= REQUIRED_HEADS)
		{
			qs.setCond(2, true);
		}
		else
		{
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
