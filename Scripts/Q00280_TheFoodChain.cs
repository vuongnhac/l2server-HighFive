#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00280_TheFoodChain : Quest
{
	
	private const int BIXON = 32175;
	
	
	private const int GREY_KELTIR_TOOTH = 9809;
	private const int BLACK_WOLF_TOOTH = 9810;
	
	
	private static readonly Dictionary<int,int> MONSTER_ITEM = new();
	private static readonly Dictionary<int, List<ToothDrop>> MONSTER_CHANCE = new();
	static Q00280_TheFoodChain()
 {
		MONSTER_ITEM.Add(22229, GREY_KELTIR_TOOTH);
		MONSTER_ITEM.Add(22230, GREY_KELTIR_TOOTH);
		MONSTER_ITEM.Add(22231, GREY_KELTIR_TOOTH);
		MONSTER_ITEM.Add(22232, BLACK_WOLF_TOOTH);
		MONSTER_ITEM.Add(22233, BLACK_WOLF_TOOTH);
		MONSTER_CHANCE.Add(22229, Arrays.asList(new ToothDrop(1000, 1)));
		MONSTER_CHANCE.Add(22230, Arrays.asList(new ToothDrop(500, 1), new ToothDrop(1000, 2)));
		MONSTER_CHANCE.Add(22231, Arrays.asList(new ToothDrop(1000, 2)));
		MONSTER_CHANCE.Add(22232, Arrays.asList(new ToothDrop(1000, 3)));
		MONSTER_CHANCE.Add(22233, Arrays.asList(new ToothDrop(500, 3), new ToothDrop(1000, 4)));
	}
	
	
	private static readonly int[] REWARDS =
	{
		28,
		35,
		41,
		48,
		116,
	};
	
	
	private const int MIN_LEVEL = 3;
	private const int TEETH_COUNT = 25;
	
	public Q00280_TheFoodChain()
	{
		Id=280;
		addStartNpc(BIXON);
		addTalkId(BIXON);
		addKillId(MONSTER_ITEM.Keys.ToArray());
		registerQuestItems(GREY_KELTIR_TOOTH, BLACK_WOLF_TOOTH);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "32175-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "32175-06.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (hasAtLeastOneQuestItem(player, getRegisteredItemIds()))
				{
					giveAdena(player, 2 * (getQuestItemsCount(player, GREY_KELTIR_TOOTH) + getQuestItemsCount(player, BLACK_WOLF_TOOTH)), true);
					takeItems(player, -1, GREY_KELTIR_TOOTH, BLACK_WOLF_TOOTH);
					htmltext = evt;
				}
				else
				{
					htmltext = "32175-07.html";
				}
				break;
			}
			case "32175-08.html":
			{
				htmltext = evt;
				break;
			}
			case "32175-09.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "32175-11.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				long greyTeeth = getQuestItemsCount(player, GREY_KELTIR_TOOTH);
				if ((greyTeeth + getQuestItemsCount(player, BLACK_WOLF_TOOTH)) < TEETH_COUNT)
				{
					htmltext = "32175-10.html";
					break;
				}
				
				
				if (greyTeeth >= TEETH_COUNT)
				{
					takeItems(player, GREY_KELTIR_TOOTH, TEETH_COUNT);
				}
				else
				{
					takeItems(player, GREY_KELTIR_TOOTH, greyTeeth);
					takeItems(player, BLACK_WOLF_TOOTH, TEETH_COUNT - greyTeeth);
				}
				
				rewardItems(player, REWARDS[getRandom(REWARDS.Length)], 1);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (qs.isCreated())
		{
			return (talker.getLevel() >= MIN_LEVEL) ? "32175-01.htm" : "32175-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		return hasAtLeastOneQuestItem(talker, getRegisteredItemIds()) ? "32175-05.html" : "32175-04.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int npcId = npc.getId();
		int chance = getRandom(1000);
		foreach (ToothDrop drop in MONSTER_CHANCE[npcId])
		{
			if (chance < drop.getRollCeiling())
			{
				giveItemRandomly(killer, MONSTER_ITEM[npcId], drop.getCount(), 0, 1, true);
				return;
			}
		}
	}
	
	internal class ToothDrop
	{
		private int _rollCeiling;
		private int _count;
		
		public ToothDrop(int rollCeiling, int count)
		{
			_rollCeiling = rollCeiling;
			_count = count;
		}
		
		public int getRollCeiling()
		{
			return _rollCeiling;
		}
		
		public int getCount()
		{
			return _count;
		}
	}
}
