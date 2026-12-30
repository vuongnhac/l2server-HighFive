#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00642_APowerfulPrimevalCreature : Quest
{
	
	private const int DINN = 32105;
	
	
	private const int DINOSAUR_TISSUE = 8774;
	private const int DINOSAUR_EGG = 8775;
	
	
	private const int MIN_LEVEL = 75;
	private const int ADENA_PER_TISSUE = 5000;
	
	
	private const int ANCIENT_EGG = 18344;
	
	private static readonly Dictionary<int, Double> MOBS_TISSUE = new();
	static Q00642_APowerfulPrimevalCreature()
 {
		MOBS_TISSUE.Add(22196, 0.309); 
		MOBS_TISSUE.Add(22197, 0.309); 
		MOBS_TISSUE.Add(22198, 0.309); 
		MOBS_TISSUE.Add(22199, 0.309); 
		MOBS_TISSUE.Add(22215, 0.988); 
		MOBS_TISSUE.Add(22216, 0.988); 
		MOBS_TISSUE.Add(22217, 0.988); 
		MOBS_TISSUE.Add(22218, 0.309); 
		MOBS_TISSUE.Add(22223, 0.309); 
	}
	
	public Q00642_APowerfulPrimevalCreature()
	{
		Id=642;
		addStartNpc(DINN);
		addTalkId(DINN);
		addKillId(ANCIENT_EGG);
		addKillId(MOBS_TISSUE.Keys.ToArray());
		registerQuestItems(DINOSAUR_TISSUE, DINOSAUR_EGG);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		switch (evt)
		{
			case "32105-03.htm":
			case "32105-04.htm":
			{
				return qs.isCreated() && (player.getLevel() >= MIN_LEVEL) ? evt : null;
			}
			case "32105-05.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32105-06.htm":
			{
				return qs.isCreated() ? evt : null;
			}
			case "32105-09.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				long tissue = getQuestItemsCount(player, DINOSAUR_TISSUE);
				if (tissue == 0)
				{
					return "32105-14.html";
				}
				
				giveAdena(player, ADENA_PER_TISSUE * tissue, true);
				takeItems(player, DINOSAUR_TISSUE, -1);
				return evt;
			}
			case "32105-10.html":
			case "32105-11.html":
			{
				return qs.isStarted() ? evt : null;
			}
			case "exit":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				
				string htmltext = hasAtLeastOneQuestItem(player, DINOSAUR_TISSUE, DINOSAUR_EGG) ? "32105-12.html" : "32105-13.html";
				long tissue = getQuestItemsCount(player, DINOSAUR_TISSUE);
				if (tissue > 0)
				{
					giveAdena(player, ADENA_PER_TISSUE * tissue, true);
				}
				
				qs.exitQuest(true, true);
				return htmltext;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return player.getLevel() < MIN_LEVEL ? "32105-01.htm" : "32105-02.htm";
		}
		
		if (qs.isStarted())
		{
			return hasAtLeastOneQuestItem(player, DINOSAUR_TISSUE, DINOSAUR_EGG) ? "32105-08.html" : "32105-07.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		if (!MOBS_TISSUE.TryGetValue(npc.getId(),out var chance))
		{
			giveItemRandomly(qs.getPlayer(), npc, DINOSAUR_EGG, 1, 0, 1, true);
			return;
		}
		
		giveItemRandomly(qs.getPlayer(), npc, DINOSAUR_TISSUE, 1, 0, chance, true);
	}
}
