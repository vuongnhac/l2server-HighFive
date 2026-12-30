#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00380_BringOutTheFlavorOfIngredients : Quest
{
	
	private const int ROLLAND = 30069;
	
	
	private const int ANTIDOTE = 1831;
	private const int RITRON_FRUIT = 5895;
	private const int MOON_FLOWER = 5896;
	private const int LEECH_FLUIDS = 5897;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MONSTER_CHANCES = new();
	static Q00380_BringOutTheFlavorOfIngredients()
 {
		MONSTER_CHANCES.Add(20205, new ItemChanceHolder(RITRON_FRUIT, 0.1, 4)); 
		MONSTER_CHANCES.Add(20206, new ItemChanceHolder(MOON_FLOWER, 0.5, 20)); 
		MONSTER_CHANCES.Add(20225, new ItemChanceHolder(LEECH_FLUIDS, 0.5, 10)); 
	}
	
	
	private const int RITRON_RECIPE = 5959;
	private const int RITRON_DESSERT = 5960;
	
	
	private const int MIN_LEVEL = 24;
	
	public Q00380_BringOutTheFlavorOfIngredients()
	{
		Id=380;
		addStartNpc(ROLLAND);
		addTalkId(ROLLAND);
		addKillId(MONSTER_CHANCES.Keys.ToArray());
		registerQuestItems(RITRON_FRUIT, MOON_FLOWER, LEECH_FLUIDS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs != null)
		{
			switch (evt)
			{
				case "30069-03.htm":
				case "30069-04.htm":
				case "30069-06.html":
				{
					htmltext = evt;
					break;
				}
				case "30069-05.htm":
				{
					if (qs.isCreated())
					{
						qs.startQuest();
						htmltext = evt;
					}
					break;
				}
				case "30069-13.html":
				{
					if (qs.isCond(6))
					{
						rewardItems(player, RITRON_RECIPE, 1);
						qs.exitQuest(true, true);
						htmltext = evt;
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (talker.getLevel() >= MIN_LEVEL) ? "30069-02.htm" : "30069-01.htm";
				break;
			}
			case Phase.STARTED:
			{
				switch (qs.getCond())
				{
					case 1:
					case 2:
					{
						if ((getQuestItemsCount(talker, ANTIDOTE) >= 2) && (getQuestItemsCount(talker, RITRON_FRUIT) >= 4) && (getQuestItemsCount(talker, MOON_FLOWER) >= 20) && (getQuestItemsCount(talker, LEECH_FLUIDS) >= 10))
						{
							takeItems(talker, ANTIDOTE, 2);
							takeItems(talker, -1, RITRON_FRUIT, MOON_FLOWER, LEECH_FLUIDS);
							qs.setCond(3, true);
							htmltext = "30069-08.html";
						}
						else
						{
							htmltext = "30069-07.html";
						}
						break;
					}
					case 3:
					{
						qs.setCond(4, true);
						htmltext = "30069-09.html";
						break;
					}
					case 4:
					{
						qs.setCond(5, true);
						htmltext = "30069-10.html";
						break;
					}
					case 5:
					{
						qs.setCond(6, true);
						htmltext = "30069-11.html";
						break;
					}
					case 6:
					{
						
						rewardItems(talker, RITRON_DESSERT, 1);
						if (getRandom(100) < 56)
						{
							htmltext = "30069-12.html";
						}
						else
						{
							htmltext = "30069-15.html";
							qs.exitQuest(true, true);
						}
						break;
					}
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(talker);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		Player rewarded = qs.getPlayer();
		ItemChanceHolder item = MONSTER_CHANCES[npc.getId()];
		int itemId = item.getId();
		if (!giveItemRandomly(rewarded, npc, itemId, 1, item.getCount(), item.getChance(), false))
		{
			return;
		}
		
		if ((getQuestItemsCount(rewarded, RITRON_FRUIT) >= 4) && (getQuestItemsCount(rewarded, MOON_FLOWER) >= 20) && (getQuestItemsCount(rewarded, LEECH_FLUIDS) >= 10))
		{
			qs.setCond(2, true);
		}
		else
		{
			rewarded.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
