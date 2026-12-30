#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00659_IdRatherBeCollectingFairyBreath : Quest
{
	
	private const int GALATEA = 30634;
	
	
	private const int FAIRY_BREATH = 8286;
	
	
	private const int MIN_LEVEL = 26;
	private const int BONUS_COUNT = 10;
	private const int ADENA_PER_BREATH = 50;
	private const int ADENA_BONUS = 5365;
	
	
	private static readonly Dictionary<int, Double> MOBS = new();
	static Q00659_IdRatherBeCollectingFairyBreath()
 {
		MOBS.Add(20078, 0.98); 
		MOBS.Add(21023, 0.82); 
		MOBS.Add(21024, 0.86); 
		MOBS.Add(21025, 0.90); 
		MOBS.Add(21026, 0.96); 
	}
	
	public Q00659_IdRatherBeCollectingFairyBreath()
	{
		Id=659;
		addStartNpc(GALATEA);
		addTalkId(GALATEA);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(FAIRY_BREATH);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("30634-02.htm"))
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
			case "REWARD":
			{
				long count = getQuestItemsCount(player, FAIRY_BREATH);
				if (count == 0)
				{
					return "30634-06.html";
				}
				
				
				takeItems(player, FAIRY_BREATH, -1);
				giveAdena(player, (count * ADENA_PER_BREATH) + (count >= BONUS_COUNT ? ADENA_BONUS : 0), true);
				return "30634-05.html";
			}
			case "30634-07.html":
			{
				return evt;
			}
			case "30634-08.html":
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
			return player.getLevel() >= MIN_LEVEL ? "30634-01.htm" : "30634-03.html";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return hasQuestItems(player, FAIRY_BREATH) ? "30634-04.html" : "30634-09.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, 1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		giveItemRandomly(qs.getPlayer(), npc, FAIRY_BREATH, 1, 0, MOBS[npc.getId()], true);
	}
}
