#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00661_MakingTheHarvestGroundsSafe : Quest
{
	
	private const int NORMAN = 30210;
	
	
	private const int BIG_HORNET_STING = 8283;
	private const int CLOUD_GEM = 8284;
	private const int YOUNG_ARANEID_CLAW = 8285;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MONSTER_CHANCES = new();
	static Q00661_MakingTheHarvestGroundsSafe()
 {
		MONSTER_CHANCES.Add(21095, new ItemChanceHolder(BIG_HORNET_STING, 0.508)); 
		MONSTER_CHANCES.Add(21096, new ItemChanceHolder(CLOUD_GEM, 0.5)); 
		MONSTER_CHANCES.Add(21097, new ItemChanceHolder(YOUNG_ARANEID_CLAW, 0.516)); 
	}
	
	
	private const int MIN_LEVEL = 21;
	private const int STING_PRICE = 57;
	private const int GEM_PRICE = 56;
	private const int CLAW_PRICE = 60;
	private const int BONUS_COUNT = 10;
	private const int ADENA_BONUS = 5773;
	
	public Q00661_MakingTheHarvestGroundsSafe()
	{
		Id=661;
		addStartNpc(NORMAN);
		addTalkId(NORMAN);
		addKillId(MONSTER_CHANCES.Keys.ToArray());
		registerQuestItems(BIG_HORNET_STING, CLOUD_GEM, YOUNG_ARANEID_CLAW);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("30210-03.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		switch (evt)
		{
			case "30210-06.html":
			{
				return evt;
			}
			case "30210-08.html":
			{
				long stings = getQuestItemsCount(player, BIG_HORNET_STING);
				long gems = getQuestItemsCount(player, CLOUD_GEM);
				long claws = getQuestItemsCount(player, YOUNG_ARANEID_CLAW);
				long proofs = stings + gems + claws;
				if (proofs == 0)
				{
					return "30210-07.html";
				}
				
				
				takeItems(player, -1, BIG_HORNET_STING, CLOUD_GEM, YOUNG_ARANEID_CLAW);
				giveAdena(player, (STING_PRICE * stings) + (GEM_PRICE * gems) + (CLAW_PRICE * claws) + (proofs >= BONUS_COUNT ? ADENA_BONUS : 0), true);
				return evt;
			}
			case "30210-09.html":
			{
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "30210-01.htm" : "30210-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return hasAtLeastOneQuestItem(player, BIG_HORNET_STING, CLOUD_GEM, YOUNG_ARANEID_CLAW) ? "30210-04.html" : "30210-05.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		ItemChanceHolder item = MONSTER_CHANCES[npc.getId()];
		giveItemRandomly(qs.getPlayer(), npc, item.getId(), item.getCount(), 0, item.getChance(), true);
	}
}
