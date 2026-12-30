#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00264_KeenClaws : Quest
{
	
	private const int PAINT = 30136;
	
	
	private const int WOLF_CLAW = 1367;
	
	
	private const int ADENA = 57;
	private const int CLOTH_SHOES = 35;
	private const int QUICK_STEP_POTION = 734;
	private const int SWIFT_ATTACK_POTION = 735;
	private const int SCROLL_OF_RESURRECTION = 737;
	private const int RED_SOUL_CRYSTAL = 4633;
	private const int SPIRITSHOT_NO_GRADE = 5140;
	
	
	private static readonly Dictionary<int, List<ClawDrop>> MONSTER_CHANCES = new();
	
	
	private const int MIN_LEVEL = 3;
	private const int WOLF_CLAW_COUNT = 50;
	static Q00264_KeenClaws()
 {
		MONSTER_CHANCES.Add(20003, Arrays.asList(new ClawDrop(25, 2), new ClawDrop(50, 8)));
		MONSTER_CHANCES.Add(20456, Arrays.asList(new ClawDrop(80, 1), new ClawDrop(100, 2)));
	}
	
	public Q00264_KeenClaws()
	{
		Id=264;
		addStartNpc(PAINT);
		addTalkId(PAINT);
		addKillId(MONSTER_CHANCES.Keys.ToArray());
		registerQuestItems(WOLF_CLAW);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !evt.Equals("30136-03.htm") || !qs.isCreated() || (player.getLevel() < MIN_LEVEL))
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
			return (player.getLevel() >= MIN_LEVEL) ? "30136-02.htm" : "30136-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		
		if (getQuestItemsCount(player, WOLF_CLAW) < WOLF_CLAW_COUNT)
		{
			return "30136-04.html";
		}
		
		
		int chance = getRandom(17);
		if (chance == 0)
		{
			rewardItems(player, RED_SOUL_CRYSTAL, 1);
			player.Sounds.Add("ITEMSOUND_QUEST_JACKPOT");
		}
		else if (chance < 2)
		{
			rewardItems(player, ADENA, 2000);
		}
		else if (chance < 5)
		{
			rewardItems(player, SPIRITSHOT_NO_GRADE, 1);
		}
		else if (chance < 8)
		{
			rewardItems(player, SWIFT_ATTACK_POTION, 1);
			rewardItems(player, ADENA, 50);
		}
		else if (chance < 11)
		{
			rewardItems(player, SCROLL_OF_RESURRECTION, 1);
		}
		else if (chance < 14)
		{
			rewardItems(player, QUICK_STEP_POTION, 1);
		}
		else
		{
			rewardItems(player, CLOTH_SHOES, 1);
			rewardItems(player, ADENA, 50);
		}
		
		qs.exitQuest(true, true);
		return "30136-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		int random = getRandom(100);
		foreach (ClawDrop drop in MONSTER_CHANCES[npc.getId()])
		{
			if (random >= drop.getChance())
			{
				continue;
			}
			
			if (giveItemRandomly(killer, WOLF_CLAW, drop.getCount(), WOLF_CLAW_COUNT, 1, true))
			{
				qs.setCond(2);
			}
			break;
		}
	}
	
	internal class ClawDrop
	{
		private int _chance;
		private int _count;
		
		public ClawDrop(int chance, int count)
		{
			_chance = chance;
			_count = count;
		}
		
		public int getChance()
		{
			return _chance;
		}
		
		public int getCount()
		{
			return _count;
		}
	}
}
