#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00628_HuntGoldenRam : Quest
{
	
	private const int KAHMAN = 31554;
	
	
	private const int GOLDEN_RAM_BADGE_RECRUIT = 7246;
	private const int GOLDEN_RAM_BADGE_SOLDIER = 7247;
	private const int SPLINTER_STAKATO_CHITIN = 7248;
	private const int NEEDLE_STAKATO_CHITIN = 7249;
	
	
	private const int REQUIRED_ITEM_COUNT = 100;
	private const int MIN_LEVEL = 66;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MOBS_DROP_CHANCES = new();
	static Q00628_HuntGoldenRam()
 {
		MOBS_DROP_CHANCES.Add(21508, new ItemChanceHolder(SPLINTER_STAKATO_CHITIN, 0.500, 1)); 
		MOBS_DROP_CHANCES.Add(21509, new ItemChanceHolder(SPLINTER_STAKATO_CHITIN, 0.430, 1)); 
		MOBS_DROP_CHANCES.Add(21510, new ItemChanceHolder(SPLINTER_STAKATO_CHITIN, 0.521, 1)); 
		MOBS_DROP_CHANCES.Add(21511, new ItemChanceHolder(SPLINTER_STAKATO_CHITIN, 0.575, 1)); 
		MOBS_DROP_CHANCES.Add(21512, new ItemChanceHolder(SPLINTER_STAKATO_CHITIN, 0.746, 1)); 
		MOBS_DROP_CHANCES.Add(21513, new ItemChanceHolder(NEEDLE_STAKATO_CHITIN, 0.500, 2)); 
		MOBS_DROP_CHANCES.Add(21514, new ItemChanceHolder(NEEDLE_STAKATO_CHITIN, 0.430, 2)); 
		MOBS_DROP_CHANCES.Add(21515, new ItemChanceHolder(NEEDLE_STAKATO_CHITIN, 0.520, 2)); 
		MOBS_DROP_CHANCES.Add(21516, new ItemChanceHolder(NEEDLE_STAKATO_CHITIN, 0.531, 2)); 
		MOBS_DROP_CHANCES.Add(21517, new ItemChanceHolder(NEEDLE_STAKATO_CHITIN, 0.744, 2)); 
	}
	
	public Q00628_HuntGoldenRam()
	{
		Id=628;
		addStartNpc(KAHMAN);
		addTalkId(KAHMAN);
		addKillId(MOBS_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(SPLINTER_STAKATO_CHITIN, NEEDLE_STAKATO_CHITIN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "accept":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					if (hasQuestItems(player, GOLDEN_RAM_BADGE_SOLDIER))
					{
						qs.setCond(3);
						htmltext = "31554-05.htm";
					}
					else if (hasQuestItems(player, GOLDEN_RAM_BADGE_RECRUIT))
					{
						qs.setCond(2);
						htmltext = "31554-04.htm";
					}
					else
					{
						htmltext = "31554-03.htm";
					}
				}
				break;
			}
			case "31554-08.html":
			{
				if (qs.isCond(1) && (getQuestItemsCount(player, SPLINTER_STAKATO_CHITIN) >= REQUIRED_ITEM_COUNT))
				{
					giveItems(player, GOLDEN_RAM_BADGE_RECRUIT, 1);
					takeItems(player, SPLINTER_STAKATO_CHITIN, -1);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "31554-12.html":
			case "31554-13.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
			case "31554-14.html":
			{
				if (qs.isStarted())
				{
					takeItems(player, -1, GOLDEN_RAM_BADGE_RECRUIT, GOLDEN_RAM_BADGE_SOLDIER);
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
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "31554-01.htm" : "31554-02.htm");
		}
		else if (qs.isStarted())
		{
			long itemCountSplinter = getQuestItemsCount(player, SPLINTER_STAKATO_CHITIN);
			switch (qs.getCond())
			{
				case 1:
				{
					htmltext = ((itemCountSplinter >= REQUIRED_ITEM_COUNT) ? "31554-07.html" : "31554-06.html");
					break;
				}
				case 2:
				{
					if (hasQuestItems(player, GOLDEN_RAM_BADGE_RECRUIT))
					{
						if ((itemCountSplinter >= REQUIRED_ITEM_COUNT) && (getQuestItemsCount(player, NEEDLE_STAKATO_CHITIN) >= REQUIRED_ITEM_COUNT))
						{
							takeItems(player, GOLDEN_RAM_BADGE_RECRUIT, -1);
							takeItems(player, SPLINTER_STAKATO_CHITIN, -1);
							takeItems(player, NEEDLE_STAKATO_CHITIN, -1);
							giveItems(player, GOLDEN_RAM_BADGE_SOLDIER, 1);
							qs.setCond(3, true);
							htmltext = "31554-10.html";
						}
						else
						{
							htmltext = "31554-09.html";
						}
					}
					else
					{
						qs.setCond(1);
						htmltext = ((itemCountSplinter >= REQUIRED_ITEM_COUNT) ? "31554-07.html" : "31554-06.html");
					}
					break;
				}
				case 3:
				{
					if (hasQuestItems(player, GOLDEN_RAM_BADGE_SOLDIER))
					{
						htmltext = "31554-11.html";
					}
					else
					{
						qs.setCond(1);
						htmltext = ((itemCountSplinter >= REQUIRED_ITEM_COUNT) ? "31554-07.html" : "31554-06.html");
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if ((qs == null) || qs.isCond(3))
		{
			return;
		}
		
		
		ItemChanceHolder item = MOBS_DROP_CHANCES[npc.getId()];
		if (item.getCount() <= qs.getCond())
		{
			giveItemRandomly(qs.getPlayer(), npc, item.getId(), 1, REQUIRED_ITEM_COUNT, item.getChance(), true);
		}
	}
}
