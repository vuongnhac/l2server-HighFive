#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00292_BrigandsSweep : Quest
{
	
	private const int SPIRON = 30532;
	private const int BALANKI = 30533;
	
	
	private const int GOBLIN_NECKLACE = 1483;
	private const int GOBLIN_PENDANT = 1484;
	private const int GOBLIN_LORD_PENDANT = 1485;
	private const int SUSPICIOUS_MEMO = 1486;
	private const int SUSPICIOUS_CONTRACT = 1487;
	
	
	private static readonly Dictionary<int,int> MOB_ITEM_DROP = new();
	static Q00292_BrigandsSweep()
 {
		MOB_ITEM_DROP.Add(20322, GOBLIN_NECKLACE); 
		MOB_ITEM_DROP.Add(20323, GOBLIN_PENDANT); 
		MOB_ITEM_DROP.Add(20324, GOBLIN_NECKLACE); 
		MOB_ITEM_DROP.Add(20327, GOBLIN_NECKLACE); 
		MOB_ITEM_DROP.Add(20528, GOBLIN_LORD_PENDANT); 
	}
	
	
	private const int MIN_LEVEL = 5;
	
	public Q00292_BrigandsSweep()
	{
		Id=292;
		addStartNpc(SPIRON);
		addTalkId(SPIRON, BALANKI);
		addKillId(MOB_ITEM_DROP.Keys.ToArray());
		registerQuestItems(GOBLIN_NECKLACE, GOBLIN_PENDANT, GOBLIN_LORD_PENDANT, SUSPICIOUS_MEMO, SUSPICIOUS_CONTRACT);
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
			case "30532-03.htm":
			{
				if (!qs.isCreated() || (player.getRace() != Race.DWARF) || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				html = evt;
				break;
			}
			case "30532-06.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					html = evt;
				}
				break;
			}
			case "30532-07.html":
			{
				if (qs.isStarted())
				{
					html = evt;
				}
				break;
			}
		}
		
		return html;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (npc.getId() == BALANKI)
		{
			if (!qs.isStarted())
			{
				return getNoQuestMsg(talker);
			}
			
			if (!hasQuestItems(talker, SUSPICIOUS_CONTRACT))
			{
				return "30533-01.html";
			}
			
			giveAdena(talker, 620, true);
			takeItems(talker, SUSPICIOUS_CONTRACT, -1);
			return "30533-02.html";
		}
		
		if (qs.isCreated())
		{
			if (talker.getRace() != Race.DWARF)
			{
				return "30532-00.htm";
			}
			
			return (talker.getLevel() >= MIN_LEVEL) ? "30532-02.htm" : "30532-01.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		if (!hasAtLeastOneQuestItem(talker, getRegisteredItemIds()))
		{
			return "30532-04.html";
		}
		
		long necklaces = getQuestItemsCount(talker, GOBLIN_NECKLACE);
		long pendants = getQuestItemsCount(talker, GOBLIN_PENDANT);
		long lordPendants = getQuestItemsCount(talker, GOBLIN_LORD_PENDANT);
		long sum = necklaces + pendants + lordPendants;
		if (sum > 0)
		{
			giveAdena(talker, (necklaces * 12) + (pendants * 36) + (lordPendants * 33) + (sum >= 10 ? 1000 : 0), true);
			takeItems(talker, -1, GOBLIN_NECKLACE, GOBLIN_PENDANT, GOBLIN_LORD_PENDANT);
		}
		
		if ((sum > 0) && !hasAtLeastOneQuestItem(talker, SUSPICIOUS_MEMO, SUSPICIOUS_CONTRACT))
		{
			return "30532-05.html";
		}
		
		long memos = getQuestItemsCount(talker, SUSPICIOUS_MEMO);
		if ((memos == 0) && hasQuestItems(talker, SUSPICIOUS_CONTRACT))
		{
			
			giveAdena(talker, 1120, true);
			takeItems(talker, -1, SUSPICIOUS_CONTRACT);
			return "30532-10.html";
		}
		
		if (memos == 1)
		{
			return "30532-08.html";
		}
		
		return (memos >= 2) ? "30532-09.html" : getNoQuestMsg(talker);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		int chance = getRandom(10);
		if (chance > 5)
		{
			giveItemRandomly(killer, npc, MOB_ITEM_DROP[npc.getId()], 1, 0, 1, true);
			return;
		}
		
		if ((chance != 5) || hasQuestItems(killer, SUSPICIOUS_CONTRACT))
		{
			return;
		}
		
		
		if (getQuestItemsCount(killer, SUSPICIOUS_MEMO) < 3)
		{
			giveItems(killer, SUSPICIOUS_MEMO, 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			return;
		}
		
		giveItems(killer, SUSPICIOUS_CONTRACT, 1);
		takeItems(killer, SUSPICIOUS_MEMO, -1);
		qs.setCond(2, true);
	}
}
