#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00370_AnElderSowsSeeds : Quest
{
	
	private const int CASIAN = 30612;
	
	
	private const int SPELLBOOK_PAGE = 5916;
	private const int CHAPTER_OF_FIRE = 5917;
	private const int CHAPTER_OF_WATER = 5918;
	private const int CHAPTER_OF_WIND = 5919;
	private const int CHAPTER_OF_EARTH = 5920;
	
	
	private const int MIN_LEVEL = 28;
	
	
	private static readonly Dictionary<int,int> MOBS1 = new();
	private static readonly Dictionary<int, Double> MOBS2 = new();
	static Q00370_AnElderSowsSeeds()
 {
		MOBS1.Add(20082, 9); 
		MOBS1.Add(20086, 9); 
		MOBS1.Add(20090, 22); 
		MOBS2.Add(20084, 0.101); 
		MOBS2.Add(20089, 0.100); 
	}
	
	public Q00370_AnElderSowsSeeds()
	{
		Id=370;
		addStartNpc(CASIAN);
		addTalkId(CASIAN);
		addKillId(MOBS1.Keys.ToArray());
		addKillId(MOBS2.Keys.ToArray());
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
			case "sage_kasian_q0370_03.htm":
			case "sage_kasian_q0370_04.htm":
			case "sage_kasian_q0370_06.html":
			case "sage_kasian_q0370_06a.html":
			case "sage_kasian_q0370_09.html":
			{
				htmltext = evt;
				break;
			}
			case "sage_kasian_q0370_05.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "REWARD":
			{
				if (qs.isStarted())
				{
					if (exchangeChapters(player, false))
					{
						htmltext = "sage_kasian_q0370_08.html";
					}
					else
					{
						htmltext = "sage_kasian_q0370_07.html";
					}
				}
				break;
			}
			case "sage_kasian_q0370_10.html":
			{
				if (qs.isStarted())
				{
					exchangeChapters(player, true);
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "sage_kasian_q0370_02.htm" : "sage_kasian_q0370_01.html";
		}
		else if (qs.isStarted())
		{
			htmltext = "sage_kasian_q0370_06.html";
		}
		
		return htmltext;
	}
	
	private bool exchangeChapters(Player player, bool takeAllItems)
	{
		long waterChapters = getQuestItemsCount(player, CHAPTER_OF_WATER);
		long earthChapters = getQuestItemsCount(player, CHAPTER_OF_EARTH);
		long windChapters = getQuestItemsCount(player, CHAPTER_OF_WIND);
		long fireChapters = getQuestItemsCount(player, CHAPTER_OF_FIRE);
		long minCount = new[]{waterChapters, earthChapters, windChapters, fireChapters}.Min();
		if (minCount > 0)
		{
			giveAdena(player, minCount * 3600, true);
		}
		
		long countToTake = (takeAllItems ? -1 : minCount);
		takeItems(player, (int) countToTake, CHAPTER_OF_WATER, CHAPTER_OF_EARTH, CHAPTER_OF_WIND, CHAPTER_OF_FIRE);
		return (minCount > 0);
	}
	
	
	public override bool checkPartyMember(Player member, Npc npc)
	{
		QuestState qs = getQuestState(member, false);
		return ((qs != null) && qs.isStarted());
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs != null)
		{
			int npcId = npc.getId();
			if (MOBS1.TryGetValue(npcId,out var mobs1Chance))
			{
				if (getRandom(100) < mobs1Chance)
				{
					Player luckyPlayer = getRandomPartyMember(player, npc);
					if (luckyPlayer != null)
					{
						giveItemRandomly(luckyPlayer, npc, SPELLBOOK_PAGE, 1, 0, 1, true);
					}
				}
			}
			else
			{
				giveItemRandomly(qs.getPlayer(), npc, SPELLBOOK_PAGE, 1, 0, MOBS2[npcId], true);
			}
		}
	}
}
