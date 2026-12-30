#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00283_TheFewTheProudTheBrave : Quest
{
	
	private const int PERWAN = 32133;
	
	
	private const int CRIMSON_SPIDER_CLAW = 9747;
	
	
	private const int CRIMSON_SPIDER = 22244;
	
	
	private const int CLAW_PRICE = 45;
	private const int BONUS = 2187;
	private const int MIN_LEVEL = 15;
	private const int GUIDE_MISSION = 41;
	
	public Q00283_TheFewTheProudTheBrave()
	{
		Id=283;
		addKillId(CRIMSON_SPIDER);
		addStartNpc(PERWAN);
		addTalkId(PERWAN);
		registerQuestItems(CRIMSON_SPIDER_CLAW);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "32133-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32133-06.html":
			{
				return evt;
			}
			case "32133-08.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (!hasQuestItems(player, CRIMSON_SPIDER_CLAW))
				{
					return "32133-07.html";
				}
				
				long claws = getQuestItemsCount(player, CRIMSON_SPIDER_CLAW);
				giveAdena(player, (claws * CLAW_PRICE) + ((claws >= 10) ? BONUS : 0), true);
				takeItems(player, CRIMSON_SPIDER_CLAW, -1);
				
				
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
				
				return evt;
			}
			case "32133-09.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (qs.isCreated())
		{
			return (talker.getLevel() >= MIN_LEVEL) ? "32133-01.htm" : "32133-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		return hasQuestItems(talker, CRIMSON_SPIDER_CLAW) ? "32133-04.html" : "32133-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		giveItemRandomly(qs.getPlayer(), npc, CRIMSON_SPIDER_CLAW, 1, 0, 0.6, true);
	}
}
