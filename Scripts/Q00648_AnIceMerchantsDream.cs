#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00648_AnIceMerchantsDream : Quest
{
	
	private const int RAFFORTY = 32020;
	private const int ICE_SHELF = 32023;
	
	
	private const int SILVER_HEMOCYTE = 8057;
	private const int SILVER_ICE_CRYSTAL = 8077;
	private const int BLACK_ICE_CRYSTAL = 8078;
	
	
	private const int MIN_LEVEL = 53;
	private const int SILVER_PRICE = 300;
	private const int BLACK_PRICE = 1200;
	
	
	private static readonly Dictionary<int, DropInfo> MONSTERS = new();
	static Q00648_AnIceMerchantsDream()
 {
		MONSTERS.Add(22080, new DropInfo(0.285, 0.048)); 
		MONSTERS.Add(22081, new DropInfo(0.443, 0)); 
		MONSTERS.Add(22082, new DropInfo(0.510, 0)); 
		MONSTERS.Add(22084, new DropInfo(0.477, 0.049)); 
		MONSTERS.Add(22085, new DropInfo(0.420, 0.043)); 
		MONSTERS.Add(22086, new DropInfo(0.490, 0.050)); 
		MONSTERS.Add(22087, new DropInfo(0.787, 0.081)); 
		MONSTERS.Add(22088, new DropInfo(0.480, 0.049)); 
		MONSTERS.Add(22089, new DropInfo(0.550, 0.056)); 
		MONSTERS.Add(22090, new DropInfo(0.570, 0.058)); 
		MONSTERS.Add(22092, new DropInfo(0.623, 0)); 
		MONSTERS.Add(22093, new DropInfo(0.910, 0.093)); 
		MONSTERS.Add(22094, new DropInfo(0.553, 0.057)); 
		MONSTERS.Add(22096, new DropInfo(0.593, 0.061)); 
		MONSTERS.Add(22097, new DropInfo(0.693, 0.071)); 
		MONSTERS.Add(22098, new DropInfo(0.717, 0.074)); 
	}
	
	public Q00648_AnIceMerchantsDream()
	{
		Id=648;
		addStartNpc(RAFFORTY);
		addTalkId(RAFFORTY, ICE_SHELF);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(SILVER_HEMOCYTE, SILVER_ICE_CRYSTAL, BLACK_ICE_CRYSTAL);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("ACCEPT"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			
			
			if (!hasHeardTheTruth(player))
			{
				return "32020-04.htm";
			}
			
			qs.setCond(2);
			return "32020-05.htm";
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		bool heard = hasHeardTheTruth(player);
		switch (evt)
		{
			case "ASK":
			{
				return heard ? "32020-15.html" : "32020-14.html";
			}
			case "LATER":
			{
				return heard ? "32020-20.html" : "32020-19.html";
			}
			case "REWARD":
			{
				long silver = getQuestItemsCount(player, SILVER_ICE_CRYSTAL);
				long black = getQuestItemsCount(player, BLACK_ICE_CRYSTAL);
				if ((silver + black) == 0)
				{
					return "32020-18.html";
				}
				
				giveAdena(player, (silver * SILVER_PRICE) + (black * BLACK_PRICE), true);
				takeItems(player, -1, SILVER_ICE_CRYSTAL, BLACK_ICE_CRYSTAL);
				return heard ? "32020-17.html" : "32020-16.html";
			}
			case "QUIT":
			{
				
				if (heard)
				{
					return "32020-22.html";
				}
				
				qs.exitQuest(true, true);
				return "32020-21.html";
			}
			case "32020-06.html":
			case "32020-07.html":
			case "32020-08.html":
			case "32020-09.html":
			{
				return evt;
			}
			case "32020-23.html":
			{
				qs.exitQuest(true, true);
				return evt;
			}
			case "101":
			{
				if (!hasQuestItems(player, SILVER_ICE_CRYSTAL))
				{
					return null;
				}
				
				
				takeItems(player, SILVER_ICE_CRYSTAL, 1);
				if (getRandom(1000) < 250)
				{
					giveItems(player, BLACK_ICE_CRYSTAL, 1);
					player.Sounds.Add("ITEMSOUND_ENCHANT_SUCCESS");
				}
				
				return "32023-03.html";
			}
			case "102":
			{
				if (getQuestItemsCount(player, SILVER_ICE_CRYSTAL) <= 10)
				{
					return null;
				}
				
				takeItems(player, SILVER_ICE_CRYSTAL, 10);
				int roll = getRandom(1000);
				giveItems(player, BLACK_ICE_CRYSTAL, (roll < 30) ? 5 : (roll < 80) ? 3 : 2);
				player.Sounds.Add("ITEMSOUND_ENCHANT_SUCCESS");
				return "32023-03.html";
			}
			case "103":
			{
				long silver = getQuestItemsCount(player, SILVER_ICE_CRYSTAL);
				if (silver == 0)
				{
					return null;
				}
				
				takeItems(player, SILVER_ICE_CRYSTAL, -1);
				int roll = getRandom(1000);
				giveItems(player, BLACK_ICE_CRYSTAL, silver / ((roll < 30) ? 2 : (roll < 80) ? 3 : 5));
				player.Sounds.Add("ITEMSOUND_ENCHANT_SUCCESS");
				return "32023-03.html";
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == ICE_SHELF)
		{
			if (!qs.isStarted())
			{
				return "32023-01.html";
			}
			
			return hasQuestItems(player, SILVER_ICE_CRYSTAL) ? "32023-03.html" : "32023-02.html";
		}
		
		bool heard = hasHeardTheTruth(player);
		if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				return "32020-01.htm";
			}
			
			return heard ? "32020-02.htm" : "32020-03.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		bool carrying = getQuestItemsCount(player, SILVER_ICE_CRYSTAL, BLACK_ICE_CRYSTAL) > 0;
		if (!heard)
		{
			return carrying ? "32020-12.html" : "32020-10.html";
		}
		
		
		if (qs.isCond(1))
		{
			qs.setCond(2, true);
		}
		
		return carrying ? "32020-13.html" : "32020-11.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		DropInfo info = MONSTERS[npc.getId()];
		giveItemRandomly(member, npc, SILVER_ICE_CRYSTAL, 1, 0, info.silverChance, true);
		
		double hemocyteChance = info.hemocyteChance;
		if ((hemocyteChance > 0) && qs.isCond(2) && hasHeardTheTruth(member))
		{
			giveItemRandomly(member, npc, SILVER_HEMOCYTE, 1, 0, hemocyteChance, true);
		}
	}
	
	private static bool hasHeardTheTruth(Player player)
	{
		QuestState qs = player.getQuestState("Q00115_TheOtherSideOfTruth");
		return (qs != null) && qs.isCompleted();
	}
	
	private record DropInfo(double silverChance, double hemocyteChance)
	{
	}
}
