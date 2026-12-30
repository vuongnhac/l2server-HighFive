#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00296_TarantulasSpiderSilk : Quest
{
	
	private const int TRADER_MION = 30519;
	private const int DEFENDER_NATHAN = 30548;
	
	
	private static readonly int[] MONSTERS =
	{
		20394,
		20403,
		20508,
	};
	
	
	private const int TARANTULA_SPIDER_SILK = 1493;
	private const int TARANTULA_SPINNERETTE = 1494;
	
	
	private const int MIN_LEVEL = 15;
	private const int GUIDE_MISSION = 41;
	
	public Q00296_TarantulasSpiderSilk()
	{
		Id=296;
		addStartNpc(TRADER_MION);
		addTalkId(TRADER_MION, DEFENDER_NATHAN);
		addKillId(MONSTERS);
		registerQuestItems(TARANTULA_SPIDER_SILK, TARANTULA_SPINNERETTE);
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
			case "30519-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30519-06.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				qs.exitQuest(true, true);
				return evt;
			}
			case "30519-07.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				return evt;
			}
			case "30548-03.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (!hasQuestItems(player, TARANTULA_SPINNERETTE))
				{
					return "30548-02.html";
				}
				
				
				giveItems(player, TARANTULA_SPIDER_SILK, (15 + getRandom(9)) * getQuestItemsCount(player, TARANTULA_SPINNERETTE));
				takeItems(player, TARANTULA_SPINNERETTE, -1);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (npc.getId() == DEFENDER_NATHAN)
		{
			return qs.isStarted() ? "30548-01.html" : getNoQuestMsg(talker);
		}
		
		if (qs.isCreated())
		{
			return (talker.getLevel() >= MIN_LEVEL) ? "30519-02.htm" : "30519-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		long silk = getQuestItemsCount(talker, TARANTULA_SPIDER_SILK);
		if (silk < 1)
		{
			return "30519-04.html";
		}
		
		giveAdena(talker, (silk * 30) + ((silk >= 10) ? 2000 : 0), true);
		takeItems(talker, TARANTULA_SPIDER_SILK, -1);
		rewardNewbieGuide(talker);
		return "30519-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int chance = getRandom(100);
		if (chance > 95)
		{
			giveItemRandomly(killer, npc, TARANTULA_SPINNERETTE, 1, 0, 1, true);
		}
		else if (chance > 45)
		{
			giveItemRandomly(killer, npc, TARANTULA_SPIDER_SILK, 1, 0, 1, true);
		}
	}
	
	
	private void rewardNewbieGuide(Player player)
	{
		Quest newbieGuide = Guide;
		if (newbieGuide == null)
		{
			return;
		}
		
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
}
