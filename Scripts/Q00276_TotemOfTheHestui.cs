#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00276_TotemOfTheHestui : Quest
{
	
	private const int TANAPI = 30571;
	
	
	private const int KASHA_PARASITE = 1480;
	private const int KASHA_CRYSTAL = 1481;
	
	
	private const int KASHA_BEAR = 20479;
	private const int KASHA_BEAR_TOTEM = 27044;
	
	
	private static readonly int[] REWARDS =
	{
		29,
		1500,
	};
	
	
	private static readonly TotemChance[] SPAWN_CHANCES =
	{
		new TotemChance(79, 100),
		new TotemChance(69, 20),
		new TotemChance(59, 15),
		new TotemChance(49, 10),
		new TotemChance(39, 2),
	};
	
	
	private const int MIN_LEVEL = 15;
	private const int GUIDE_MISSION = 41;
	
	public Q00276_TotemOfTheHestui()
	{
		Id=276;
		addStartNpc(TANAPI);
		addTalkId(TANAPI);
		addKillId(KASHA_BEAR, KASHA_BEAR_TOTEM);
		registerQuestItems(KASHA_PARASITE, KASHA_CRYSTAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (!evt.Equals("30571-03.htm") || (player.getRace() != Race.ORC) || (player.getLevel() < MIN_LEVEL))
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
				return "30571-00.htm";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "30571-02.htm" : "30571-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (!hasQuestItems(player, KASHA_CRYSTAL))
		{
			return "30571-04.html";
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
		
		foreach (int reward in REWARDS)
		{
			rewardItems(player, reward, 1);
		}
		
		qs.exitQuest(true, true);
		return "30571-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1) || !LocationUtil.checkIfInRange(1500, killer, npc, true))
		{
			return;
		}
		
		if (npc.getId() == KASHA_BEAR_TOTEM)
		{
			if (giveItemRandomly(killer, KASHA_CRYSTAL, 1, 1, 1, true))
			{
				qs.setCond(2);
			}
			return;
		}
		
		
		long parasites = getQuestItemsCount(killer, KASHA_PARASITE);
		int roll = getRandom(100);
		foreach (TotemChance spawn in SPAWN_CHANCES)
		{
			if ((parasites >= spawn.getParasites()) && (roll <= spawn.getChance()))
			{
				addSpawn(KASHA_BEAR_TOTEM, killer);
				takeItems(killer, KASHA_PARASITE, -1);
				return;
			}
		}
		
		giveItemRandomly(killer, KASHA_PARASITE, 1, 0, 1, true);
	}
	
	internal class TotemChance
	{
		private int _parasites;
		private int _chance;
		
		public TotemChance(int parasites, int chance)
		{
			_parasites = parasites;
			_chance = chance;
		}
		
		public int getParasites()
		{
			return _parasites;
		}
		
		public int getChance()
		{
			return _chance;
		}
	}
}
