#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00455_WingsOfSand : Quest
{
	
	private static readonly int[] SEPARATED_SOULS =
	{
		32864,
		32865,
		32866,
		32867,
		32868,
		32869,
		32870,
		32891
	};
	
	
	private const int EMERALD_HORN = 25718;
	private const int DUST_RIDER = 25719;
	private const int BLEEDING_FLY = 25720;
	private const int BLACK_DAGGER_WING = 25721;
	private const int SHADOW_SUMMONER = 25722;
	private const int SPIKE_SLASHER = 25723;
	private const int MUSCLE_BOMBER = 25724;
	
	
	private const int LARGE_BABY_DRAGON = 17250;
	private static readonly List<int> ARMOR_PARTS = Arrays.asList(15660, 15661, 15662, 15663, 15664, 15665, 15666, 15667, 15668, 15669, 15670, 15671, 15672, 15673, 15674, 15675, 15691);
	
	
	private const int MIN_LEVEL = 80;
	
	public Q00455_WingsOfSand()
	{
		Id=455;
		addStartNpc(SEPARATED_SOULS);
		addTalkId(SEPARATED_SOULS);
		addKillId(EMERALD_HORN, DUST_RIDER, BLEEDING_FLY, BLACK_DAGGER_WING, SHADOW_SUMMONER, SPIKE_SLASHER, MUSCLE_BOMBER);
		registerQuestItems(LARGE_BABY_DRAGON);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		if (player.getLevel() >= MIN_LEVEL)
		{
			switch (evt)
			{
				case "32864-02.htm":
				case "32864-03.htm":
				case "32864-04.htm":
				{
					htmltext = evt;
					break;
				}
				case "32864-05.htm":
				{
					qs.startQuest();
					htmltext = evt;
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					htmltext = "32864-01.htm";
				}
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "32864-06.html";
						break;
					}
					case 2:
					{
						giveItems(qs);
						htmltext = "32864-07.html";
						break;
					}
					case 3:
					{
						giveItems(qs);
						htmltext = "32864-07.html";
						break;
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				if (!qs.isNowAvailable())
				{
					htmltext = "32864-08.html";
				}
				else
				{
					qs.setState(Phase.CREATED);
					if (player.getLevel() >= MIN_LEVEL)
					{
						htmltext = "32864-01.htm";
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private void giveItems(QuestState qs)
	{
		Player player = qs.getPlayer();
		int chance;
		int parts;
		for (int i = 1; i <= (qs.getCond() - 1); i++)
		{
			chance = getRandom(1000);
			parts = getRandom(1, 2);
			if (chance < 50)
			{
				giveItems(player, getRandom(15815, 15825), 1); 
			}
			else if (chance < 100)
			{
				giveItems(player, getRandom(15792, 15808), parts); 
			}
			else if (chance < 150)
			{
				giveItems(player, getRandom(15809, 15811), parts); 
			}
			else if (chance < 250)
			{
				giveItems(player, getRandomEntry(ARMOR_PARTS), parts); 
			}
			else if (chance < 500)
			{
				giveItems(player, getRandom(15634, 15644), parts); 
			}
			else if (chance < 750)
			{
				giveItems(player, getRandom(15769, 15771), parts); 
			}
			else if (chance < 900)
			{
				giveItems(player, getRandom(9552, 9557), 1); 
			}
			else if (chance < 970)
			{
				giveItems(player, 6578, 1); 
			}
			else
			{
				giveItems(player, 6577, 1); 
			}
		}
		
		qs.exitQuest(QuestFinishType.DAILY, true);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || (getQuestItemsCount(player, LARGE_BABY_DRAGON) >= 2) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		giveItems(player, LARGE_BABY_DRAGON, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		qs.setCond((getQuestItemsCount(player, LARGE_BABY_DRAGON) >= 1) ? 2 : 3, true);
	}
}
