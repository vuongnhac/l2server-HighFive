#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00660_AidingTheFloranVillage : Quest
{
	
	private const int ALEX = 30291;
	private const int MARIA = 30608;
	
	
	private const int SCROLL_ENCHANT_WEAPON_D_GRADE = 955;
	private const int SCROLL_ENCHANT_ARMOR_D_GRADE = 956;
	private const int WATCHING_EYES = 8074;
	private const int ROUGHLY_HEWN_ROCK_GOLEM_SHARD = 8075;
	private const int DELU_LIZARDMANS_SCALE = 8076;
	
	
	private static readonly int[] PROOFS =
	{
		WATCHING_EYES,
		ROUGHLY_HEWN_ROCK_GOLEM_SHARD,
		DELU_LIZARDMANS_SCALE
	};
	
	
	private const int MIN_LEVEL = 30;
	private const int ADENA_PER_PROOF = 100;
	private const int ADENA_REWARD_1 = 13000;
	private const int ADENA_REWARD_2 = 1000;
	private const int ADENA_REWARD_3 = 20000;
	private const int ADENA_REWARD_4 = 2000;
	private const int ADENA_REWARD_5 = 45000;
	private const int ADENA_REWARD_6 = 5000;
	private const int DELU_LIZARDMAN_COMMANDER_DOUBLE_ITEM_CHANCE = 33;
	
	
	private const int DELU_LIZARDMAN_COMMANDER = 21107; 
	
	private static readonly Dictionary<int, ItemChanceHolder> MONSTERS = new();
	static Q00660_AidingTheFloranVillage()
 {
		MONSTERS.Add(21102, new ItemChanceHolder(WATCHING_EYES, 0.500)); 
		MONSTERS.Add(21106, new ItemChanceHolder(WATCHING_EYES, 0.630)); 
		MONSTERS.Add(21103, new ItemChanceHolder(ROUGHLY_HEWN_ROCK_GOLEM_SHARD, 0.520)); 
		MONSTERS.Add(20781, new ItemChanceHolder(DELU_LIZARDMANS_SCALE, 0.650)); 
		MONSTERS.Add(21104, new ItemChanceHolder(DELU_LIZARDMANS_SCALE, 0.650)); 
		MONSTERS.Add(21105, new ItemChanceHolder(DELU_LIZARDMANS_SCALE, 0.750)); 
	}
	
	public Q00660_AidingTheFloranVillage()
	{
		Id=660;
		addStartNpc(MARIA, ALEX);
		addTalkId(MARIA, ALEX);
		addKillId(MONSTERS.Keys.ToArray());
		addKillId(DELU_LIZARDMAN_COMMANDER);
		registerQuestItems(WATCHING_EYES, ROUGHLY_HEWN_ROCK_GOLEM_SHARD, DELU_LIZARDMANS_SCALE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("30608-06.htm"))
		{
			if (!qs.isCreated())
			{
				return null;
			}
			
			if (player.getLevel() < MIN_LEVEL)
			{
				return "30608-06a.htm";
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (evt.Equals("30291-03.htm"))
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "30291-02.htm";
			}
			
			
			if (qs.isCreated())
			{
				qs.setState(Phase.STARTED);
				qs.setCond(2);
				player.Sounds.Add("ITEMSOUND_QUEST_ACCEPT");
			}
			
			return evt;
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		switch (evt)
		{
			case "30608-02.htm":
			case "30608-03.html":
			case "30291-07.html":
			case "30291-09.html":
			case "30291-10.html":
			case "30291-14.html":
			case "30291-18.html":
			{
				return evt;
			}
			case "30291-06.html":
			{
				long proofs = getProofCount(player);
				if (proofs == 0)
				{
					return "30291-08.html";
				}
				
				giveAdena(player, proofs * ADENA_PER_PROOF, true);
				takeItems(player, -1, WATCHING_EYES, ROUGHLY_HEWN_ROCK_GOLEM_SHARD, DELU_LIZARDMANS_SCALE);
				return evt;
			}
			case "30291-08a.html":
			{
				takeItems(player, -1, WATCHING_EYES, ROUGHLY_HEWN_ROCK_GOLEM_SHARD, DELU_LIZARDMANS_SCALE);
				qs.exitQuest(true, true);
				return evt;
			}
			case "30291-12.html":
			{
				if (getProofCount(player) < 100)
				{
					return "30291-11.html";
				}
				
				takeProofs(player, 100);
				if (getRandom(99) <= 50)
				{
					giveAdena(player, ADENA_REWARD_2, true);
					return "30291-13.html";
				}
				
				giveItems(player, SCROLL_ENCHANT_ARMOR_D_GRADE, 1);
				giveAdena(player, ADENA_REWARD_1, true);
				return evt;
			}
			case "30291-16.html":
			{
				if (getProofCount(player) < 200)
				{
					return "30291-15.html";
				}
				
				takeProofs(player, 200);
				if (getRandom(100) < 50)
				{
					giveAdena(player, ADENA_REWARD_4, true);
					return "30291-17.html";
				}
				
				if (getRandom(2) == 0)
				{
					giveItems(player, SCROLL_ENCHANT_ARMOR_D_GRADE, 1);
					giveAdena(player, ADENA_REWARD_3, true);
				}
				else
				{
					giveItems(player, SCROLL_ENCHANT_WEAPON_D_GRADE, 1);
				}
				
				return evt;
			}
			case "30291-20.html":
			{
				if (getProofCount(player) < 500)
				{
					return "30291-19.html";
				}
				
				takeProofs(player, 500);
				if (getRandom(100) < 50)
				{
					giveAdena(player, ADENA_REWARD_6, true);
					return "30291-21.html";
				}
				
				giveItems(player, SCROLL_ENCHANT_WEAPON_D_GRADE, 1);
				giveAdena(player, ADENA_REWARD_5, true);
				return evt;
			}
			case "30291-22.html":
			{
				long proofs = getProofCount(player);
				if (proofs > 0)
				{
					giveAdena(player, proofs * ADENA_PER_PROOF, true);
				}
				
				takeItems(player, -1, WATCHING_EYES, ROUGHLY_HEWN_ROCK_GOLEM_SHARD, DELU_LIZARDMANS_SCALE);
				qs.exitQuest(true, true);
				return proofs > 0 ? evt : "30291-23.html";
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		if (qs.isCreated())
		{
			if (npcId == MARIA)
			{
				return player.getLevel() >= MIN_LEVEL ? "30608-01.htm" : "30608-04.html";
			}
			
			return player.getLevel() >= MIN_LEVEL ? "30291-01.htm" : "30291-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		if (npcId == MARIA)
		{
			return "30608-05.html";
		}
		
		
		if (qs.isCond(1))
		{
			qs.setCond(2, true);
			return "30291-04.html";
		}
		
		return qs.isCond(2) ? "30291-05.html" : getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 2, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		if (MONSTERS.TryGetValue(npc.getId(),out var item))
		{
			giveItemRandomly(member, npc, item.getId(), item.getCount(), 0, item.getChance(), true);
			return;
		}
		
		
		giveItems(member, DELU_LIZARDMANS_SCALE, getRandom(100) < DELU_LIZARDMAN_COMMANDER_DOUBLE_ITEM_CHANCE ? 2 : 1);
		member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	private long getProofCount(Player player)
	{
		return getQuestItemsCount(player, WATCHING_EYES, ROUGHLY_HEWN_ROCK_GOLEM_SHARD, DELU_LIZARDMANS_SCALE);
	}
	
	private void takeProofs(Player player, long required)
	{
		long left = required;
		foreach (int itemId in PROOFS)
		{
			long taken = Math.Min(getQuestItemsCount(player, itemId), left);
			takeItems(player, itemId, taken);
			left -= taken;
			if (left == 0)
			{
				return;
			}
		}
	}
}
