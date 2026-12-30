#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00267_WrathOfVerdure : Quest
{
	
	private const int TREANT_BREMEC = 31853;
	
	
	private const int GOBLIN_CLUB = 1335;
	
	
	private const int GOBLIN_RAIDER = 20325;
	
	
	private const int SILVERY_LEAF = 1340;
	
	
	private const int MIN_LEVEL = 4;
	
	public Q00267_WrathOfVerdure()
	{
		Id=267;
		addStartNpc(TREANT_BREMEC);
		addTalkId(TREANT_BREMEC);
		addKillId(GOBLIN_RAIDER);
		registerQuestItems(GOBLIN_CLUB);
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
			case "31853-04.htm":
			{
				if (qs.isCreated() && (player.getRace() == Race.ELF) && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					return evt;
				}
				break;
			}
			case "31853-07.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					return evt;
				}
				break;
			}
			case "31853-08.html":
			{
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
			if (player.getRace() != Race.ELF)
			{
				return "31853-01.htm";
			}
			
			return (player.getLevel() >= MIN_LEVEL) ? "31853-03.htm" : "31853-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		long count = getQuestItemsCount(player, GOBLIN_CLUB);
		if (count == 0)
		{
			return "31853-05.html";
		}
		
		rewardItems(player, SILVERY_LEAF, count);
		if (count >= 10)
		{
			giveAdena(player, 600, true);
		}
		
		takeItems(player, GOBLIN_CLUB, -1);
		return "31853-06.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || (getRandom(10) >= 5))
		{
			return;
		}
		
		giveItems(killer, GOBLIN_CLUB, 1);
		killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
