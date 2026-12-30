#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00299_GatherIngredientsForPie : Quest
{
	
	private const int LARS = 30063;
	private const int BRIGHT = 30466;
	private const int EMILLY = 30620;
	
	
	private static readonly Dictionary<int,int> MONSTERS_CHANCES = new(2);
	
	
	private const int FRUIT_BASKET = 7136;
	private const int AVELLAN_SPICE = 7137;
	private const int HONEY_POUCH = 7138;
	
	
	private static readonly List<ItemChanceHolder> REWARDS = new(5);
	
	
	private const int MIN_LEVEL = 34;
	private const int HONEY_COUNT = 100;
	static Q00299_GatherIngredientsForPie()
 {
		MONSTERS_CHANCES.Add(20934, 700); 
		MONSTERS_CHANCES.Add(20935, 770); 
		REWARDS.Add(new ItemChanceHolder(57, 400, 25000)); 
		REWARDS.Add(new ItemChanceHolder(1865, 550, 50)); 
		REWARDS.Add(new ItemChanceHolder(1870, 700, 50)); 
		REWARDS.Add(new ItemChanceHolder(1869, 850, 50)); 
		REWARDS.Add(new ItemChanceHolder(1871, 1000, 50)); 
	}
	
	public Q00299_GatherIngredientsForPie()
	{
		Id=299;
		addStartNpc(EMILLY);
		addTalkId(LARS, BRIGHT, EMILLY);
		addKillId(MONSTERS_CHANCES.Keys.ToArray());
		registerQuestItems(FRUIT_BASKET, HONEY_POUCH, AVELLAN_SPICE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string html = null;
		
		switch (evt)
		{
			case "30063-02.html":
			{
				if (qs.isCond(3))
				{
					giveItems(player, AVELLAN_SPICE, 1);
					qs.setCond(4, true);
					html = evt;
				}
				break;
			}
			case "30466-02.html":
			{
				if (qs.isCond(5))
				{
					giveItems(player, FRUIT_BASKET, 1);
					qs.setCond(6, true);
					html = evt;
				}
				break;
			}
			case "30620-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				html = evt;
				break;
			}
			case "30620-06.html":
			{
				if (qs.isCond(2) && (getQuestItemsCount(player, HONEY_POUCH) >= HONEY_COUNT))
				{
					takeItems(player, HONEY_POUCH, -1);
					qs.setCond(3, true);
					html = evt;
				}
				else
				{
					html = "30620-07.html";
				}
				break;
			}
			case "30620-10.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, AVELLAN_SPICE))
				{
					takeItems(player, AVELLAN_SPICE, -1);
					qs.setCond(5, true);
					html = evt;
				}
				else
				{
					html = "30620-11.html";
				}
				break;
			}
			case "30620-14.html":
			{
				if (qs.isCond(6) && hasQuestItems(player, FRUIT_BASKET))
				{
					takeItems(player, FRUIT_BASKET, -1);
					int chance = getRandom(1000);
					foreach (ItemChanceHolder holder in REWARDS)
					{
						if (holder.getChance() > chance)
						{
							rewardItems(player, holder);
							break;
						}
					}
					
					qs.exitQuest(true, true);
					html = evt;
				}
				else
				{
					html = "30620-15.html";
				}
				break;
			}
		}
		
		return html;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		int npcId = npc.getId();
		if (npcId == LARS)
		{
			if (qs.isCond(3))
			{
				return "30063-01.html";
			}
			
			return qs.isCond(4) ? "30063-03.html" : getNoQuestMsg(talker);
		}
		
		if (npcId == BRIGHT)
		{
			if (qs.isCond(5))
			{
				return "30466-01.html";
			}
			
			return qs.isCond(6) ? "30466-03.html" : getNoQuestMsg(talker);
		}
		
		if (qs.isCreated())
		{
			return (talker.getLevel() >= MIN_LEVEL) ? "30620-01.htm" : "30620-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		switch (qs.getCond())
		{
			case 1:
			{
				return "30620-05.html";
			}
			case 2:
			{
				return (getQuestItemsCount(talker, HONEY_POUCH) >= HONEY_COUNT) ? "30620-04.html" : getNoQuestMsg(talker);
			}
			case 3:
			{
				return "30620-08.html";
			}
			case 4:
			{
				return hasQuestItems(talker, AVELLAN_SPICE) ? "30620-09.html" : getNoQuestMsg(talker);
			}
			case 5:
			{
				return "30620-12.html";
			}
			case 6:
			{
				return hasQuestItems(talker, FRUIT_BASKET) ? "30620-13.html" : getNoQuestMsg(talker);
			}
		}
		
		return getNoQuestMsg(talker);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		if ((getRandom(1000) < MONSTERS_CHANCES[npc.getId()]) 
			&& (getQuestItemsCount(member, HONEY_POUCH) < HONEY_COUNT) 
			&& giveItemRandomly(member, npc, HONEY_POUCH, 1, HONEY_COUNT, 1, true))
		{
			qs.setCond(2);
		}
	}
}
