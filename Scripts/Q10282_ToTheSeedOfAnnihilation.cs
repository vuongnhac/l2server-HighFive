#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10282_ToTheSeedOfAnnihilation : Quest
{
	
	private const int KBALDIR = 32733;
	private const int KLEMIS = 32734;
	
	
	private const int SOA_ORDERS = 15512;
	
	
	private const int MIN_LEVEL = 84;
	
	public Q10282_ToTheSeedOfAnnihilation()
	{
		Id=10282;
		addStartNpc(KBALDIR);
		addTalkId(KBALDIR, KLEMIS);
		registerQuestItems(SOA_ORDERS);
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
			case "32733-02.htm":
			case "32733-03.htm":
			case "32733-04.htm":
			case "32733-05.htm":
			case "32733-06.htm":
			{
				
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "32733-07.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				giveItems(player, SOA_ORDERS, 1);
				return evt;
			}
			case "32734-02.htm":
			{
				if (!qs.isCond(1) || !hasQuestItems(player, SOA_ORDERS))
				{
					return null;
				}
				
				giveAdena(player, 212182, true);
				addExpAndSp(player, 1148480, 99110);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == KLEMIS)
		{
			if (qs.isCompleted())
			{
				return "32734-03.htm";
			}
			
			if (!qs.isCond(1))
			{
				return getNoQuestMsg(player);
			}
			
			
			return hasQuestItems(player, SOA_ORDERS) ? "32734-01.htm" : "32734-04.htm";
		}
		
		if (qs.isCompleted())
		{
			return "32733-09.htm";
		}
		
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "32733-01.htm" : "32733-00.htm";
		}
		
		return qs.isCond(1) ? "32733-08.htm" : getNoQuestMsg(player);
	}
}
