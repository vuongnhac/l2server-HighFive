#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00293_TheHiddenVeins : Quest
{
	
	private const int FILAUR = 30535;
	private const int CHICHIRIN = 30539;
	
	
	private static readonly int[] MONSTERS =
	{
		20446,
		20447,
		20448,
	};
	
	
	private const int CHRYSOLITE_ORE = 1488;
	private const int TORN_MAP_FRAGMENT = 1489;
	private const int HIDDEN_ORE_MAP = 1490;
	private static readonly ItemHolder SOULSHOTS_NO_GRADE_FOR_ROOKIES = new ItemHolder(5789, 6000);
	
	
	private const int MIN_LEVEL = 6;
	private const int REQUIRED_TORN_MAP_FRAGMENT = 4;
	private const int GUIDE_MISSION = 41;
	private const int SOULSHOT_REWARD_FLAG = 57;
	
	public Q00293_TheHiddenVeins()
	{
		Id=293;
		addStartNpc(FILAUR);
		addTalkId(FILAUR, CHICHIRIN);
		addKillId(MONSTERS);
		registerQuestItems(CHRYSOLITE_ORE, TORN_MAP_FRAGMENT, HIDDEN_ORE_MAP);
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
			case "30535-04.htm":
			{
				if (!qs.isCreated() || (player.getRace() != Race.DWARF) || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30535-07.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				qs.exitQuest(true, true);
				return evt;
			}
			case "30535-08.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				return evt;
			}
			case "30539-03.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (getQuestItemsCount(player, TORN_MAP_FRAGMENT) < REQUIRED_TORN_MAP_FRAGMENT)
				{
					return "30539-02.html";
				}
				
				giveItems(player, HIDDEN_ORE_MAP, 1);
				takeItems(player, TORN_MAP_FRAGMENT, REQUIRED_TORN_MAP_FRAGMENT);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == CHICHIRIN)
		{
			return qs.isStarted() ? "30539-01.html" : getNoQuestMsg(player);
		}
		
		if (qs.isCreated())
		{
			if (player.getRace() != Race.DWARF)
			{
				return "30535-01.htm";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "30535-03.htm" : "30535-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (!hasAtLeastOneQuestItem(player, CHRYSOLITE_ORE, HIDDEN_ORE_MAP))
		{
			return "30535-05.html";
		}
		
		long ores = getQuestItemsCount(player, CHRYSOLITE_ORE);
		long maps = getQuestItemsCount(player, HIDDEN_ORE_MAP);
		
		
		giveAdena(player, (ores * 5) + (maps * 500) + (((maps > 0) ? (maps >= 10) : (ores >= 10)) ? 2000 : 0), true);
		takeItems(player, -1, CHRYSOLITE_ORE, HIDDEN_ORE_MAP);
		rewardNewbieSupport(player);
		return (ores > 0) ? ((maps > 0) ? "30535-10.html" : "30535-06.html") : "30535-09.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		int chance = getRandom(100);
		if (chance > 50)
		{
			giveItems(killer, CHRYSOLITE_ORE, 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
		else if (chance < 5)
		{
			giveItems(killer, TORN_MAP_FRAGMENT, 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	
	private void rewardNewbieSupport(Player player)
	{
		
		if ((player.getLevel() < 25) && !player.isMageClass() && (getOneTimeQuestFlag(player, SOULSHOT_REWARD_FLAG) == 0))
		{
			giveItems(player, SOULSHOTS_NO_GRADE_FOR_ROOKIES);
			player.Sounds.Add("tutorial_voice_026");
			setOneTimeQuestFlag(player, SOULSHOT_REWARD_FLAG, 1);
		}
		
		
		Quest newbieGuide = Guide;
		if (newbieGuide == null)
		{
			return;
		}
		
		QuestState newbieGuideQs = newbieGuide.getQuestState(player, true);
		if (!haveNRMemo(newbieGuideQs, GUIDE_MISSION))
		{
			setNRMemo(newbieGuideQs, GUIDE_MISSION);
			setNRMemoState(newbieGuideQs, GUIDE_MISSION, 1000);
		}
		else
		{
			int memoState = getNRMemoState(newbieGuideQs, GUIDE_MISSION);
			if (((memoState % 10000) / 1000) == 1)
			{
				return;
			}
			
			setNRMemoState(newbieGuideQs, GUIDE_MISSION, memoState + 1000);
		}
		
		showOnScreenMsg(player, NpcStringId.ACQUISITION_OF_SOULSHOT_FOR_BEGINNERS_COMPLETE_N_GO_FIND_THE_NEWBIE_GUIDE, 2, 5000);
	}
}
