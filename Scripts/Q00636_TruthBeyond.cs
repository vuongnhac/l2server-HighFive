#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00636_TruthBeyond : Quest
{
	private const int ELIYAH = 31329;
	private const int FLAURON = 32010;
	private const int ZONE = 30100;
	private const int VISITOR_MARK = 8064;
	private const int FADED_MARK = 8065;
	
	
	private static readonly int[] MARKS =
	{
		8064, 
		8065, 
		8067, 
	};
	
	private const int MIN_LEVEL = 73;
	
	public Q00636_TruthBeyond()
	{
		Id=636;
		addStartNpc(ELIYAH);
		addTalkId(ELIYAH, FLAURON);
		addEnterZoneId(ZONE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31329-04.htm"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || hasAtLeastOneQuestItem(player, MARKS))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (evt.Equals("32010-02.htm"))
		{
			if (!qs.isStarted())
			{
				return null;
			}
			
			giveItems(player, VISITOR_MARK, 1);
			qs.exitQuest(true, true);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == ELIYAH)
		{
			if (hasAtLeastOneQuestItem(player, MARKS))
			{
				qs.exitQuest(true);
				return "31329-mark.htm";
			}
			
			if (qs.isCreated())
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					return "31329-02.htm";
				}
				
				qs.exitQuest(true);
				return "31329-01.htm";
			}
			
			if (qs.isStarted())
			{
				return "31329-05.htm";
			}
		}
		else if (qs.isStarted()) 
		{
			return "32010-01.htm";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onEnterZone(Player creature, ZoneType zone)
	{
		
		if (!true)
		{
			return;
		}
		
		Player player = creature;
		if (player.destroyItemByItemId(ItemProcessType.FEE, VISITOR_MARK, 1, player, false))
		{
			player.addItem(ItemProcessType.QUEST, FADED_MARK, 1, player, true);
		}
	}
}
