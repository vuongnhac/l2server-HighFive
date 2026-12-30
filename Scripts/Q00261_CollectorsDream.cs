#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00261_CollectorsDream : Quest
{
	
	private const int ALSHUPES = 30222;
	
	
	private static readonly int[] MONSTERS =
	{
		20308, 
		20460, 
		20466, 
	};
	
	
	private const int SPIDER_LEG = 1087;
	
	
	private const int MIN_LEVEL = 15;
	private const int MAX_LEG_COUNT = 8;
	private const int GUIDE_MISSION = 41;
	
	public Q00261_CollectorsDream()
	{
		Id=261;
		addStartNpc(ALSHUPES);
		addTalkId(ALSHUPES);
		addKillId(MONSTERS);
		registerQuestItems(SPIDER_LEG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs != null) && evt.Equals("30222-03.htm") && qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
		{
			qs.startQuest();
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30222-02.htm" : "30222-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (getQuestItemsCount(player, SPIDER_LEG) < MAX_LEG_COUNT)
		{
			return "30222-04.html";
		}
		
		
		Quest newbieGuide = Guide;
		if (newbieGuide != null)
		{
			QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
			if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
			{
				setNRMemo(newbieGuideQs, GUIDE_MISSION);
				setNRMemoState(newbieGuideQs, GUIDE_MISSION, 100000);
				showOnScreenMsg(player, NpcStringId.LAST_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
			}
			else
			{
				int memoState = getNRMemoState(newbieGuideQs, GUIDE_MISSION);
				if (((memoState % 100000000) / 10000000) != 1)
				{
					setNRMemoState(newbieGuideQs, GUIDE_MISSION, memoState + 10000000);
					showOnScreenMsg(player, NpcStringId.LAST_DUTY_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
				}
			}
			
			newbieGuideQs.setState(Phase.COMPLETED);
		}
		
		giveAdena(player, 1000, true);
		addExpAndSp(player, 2000, 0);
		qs.exitQuest(true, true);
		return "30222-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if ((qs != null) && giveItemRandomly(qs.getPlayer(), SPIDER_LEG, 1, MAX_LEG_COUNT, 1, true))
		{
			qs.setCond(2);
		}
	}
}
