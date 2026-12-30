#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00637_ThroughOnceMore : Quest
{
	private const int FLAURON = 32010;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00637_ThroughOnceMore()
 {
		MOBS.Add(21565, 84); 
		MOBS.Add(21566, 92); 
		MOBS.Add(21567, 100); 
	}
	private const int VISITOR_MARK = 8064;
	private const int FADED_MARK = 8065;
	private const int NECRO_HEART = 8066;
	private const int SCROLL_OF_ESCAPE_PAGAN_TEMPLE = 8273;
	private const int MARK = 8067;
	
	private const int MIN_LEVEL = 73;
	private const int REQUIRED_HEART_COUNT = 10;
	
	public Q00637_ThroughOnceMore()
	{
		Id=637;
		addStartNpc(FLAURON);
		addTalkId(FLAURON);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(NECRO_HEART);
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
			case "32010-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, FADED_MARK) || hasQuestItems(player, MARK))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32010-10.htm":
			{
				qs.exitQuest(true);
				return evt;
			}
			case "32010-06.htm":
			case "32010-07.htm":
			case "32010-08.htm":
			case "32010-09.htm":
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
			if (hasQuestItems(player, MARK))
			{
				return "32010-0.htm";
			}
			
			if (hasQuestItems(player, FADED_MARK))
			{
				return (player.getLevel() >= MIN_LEVEL) ? "32010-02.htm" : "32010-01b.htm";
			}
			
			if (hasQuestItems(player, VISITOR_MARK))
			{
				return "32010-01a.htm";
			}
			
			return "32010-01.htm";
		}
		
		if (qs.isStarted())
		{
			if (!qs.isCond(2) || (getQuestItemsCount(player, NECRO_HEART) < REQUIRED_HEART_COUNT))
			{
				return "32010-04.htm";
			}
			
			takeItems(player, NECRO_HEART, REQUIRED_HEART_COUNT);
			takeItems(player, FADED_MARK, 1);
			giveItems(player, MARK, 1);
			giveItems(player, SCROLL_OF_ESCAPE_PAGAN_TEMPLE, 10);
			qs.exitQuest(true, true);
			return "32010-05.htm";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		long count = getQuestItemsCount(player, NECRO_HEART);
		if ((count >= REQUIRED_HEART_COUNT) || (getRandom(100) >= MOBS[npc.getId()]))
		{
			return;
		}
		
		giveItems(player, NECRO_HEART, 1);
		if ((count + 1) < REQUIRED_HEART_COUNT)
		{
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			return;
		}
		
		qs.setCond(2, true);
	}
}
