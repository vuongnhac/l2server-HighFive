#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00284_MuertosFeather : Quest
{
	
	private const int TREVOR = 32166;
	
	
	private const int MUERTOS_FEATHER = 9748;
	
	
	private static readonly Dictionary<int, Double> MOB_DROP_CHANCE = new();
	static Q00284_MuertosFeather()
 {
		MOB_DROP_CHANCE.Add(22239, 0.500); 
		MOB_DROP_CHANCE.Add(22240, 0.533); 
		MOB_DROP_CHANCE.Add(22242, 0.566); 
		MOB_DROP_CHANCE.Add(22243, 0.600); 
		MOB_DROP_CHANCE.Add(22245, 0.633); 
		MOB_DROP_CHANCE.Add(22246, 0.633); 
	}
	
	
	private const int FEATHER_PRICE = 45;
	private const int MIN_LEVEL = 11;
	
	public Q00284_MuertosFeather()
	{
		Id=284;
		addStartNpc(TREVOR);
		addTalkId(TREVOR);
		addKillId(MOB_DROP_CHANCE.Keys.ToArray());
		registerQuestItems(MUERTOS_FEATHER);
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
			case "32166-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				return evt;
			}
			case "32166-06.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				return evt;
			}
			case "32166-08.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (!hasQuestItems(player, MUERTOS_FEATHER))
				{
					return "32166-07.html";
				}
				
				giveAdena(player, getQuestItemsCount(player, MUERTOS_FEATHER) * FEATHER_PRICE, true);
				takeItems(player, MUERTOS_FEATHER, -1);
				return evt;
			}
			case "32166-09.html":
			{
				if (!qs.isStarted())
				{
					break;
				}
				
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
			return (player.getLevel() >= MIN_LEVEL) ? "32166-01.htm" : "32166-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		return hasQuestItems(player, MUERTOS_FEATHER) ? "32166-05.html" : "32166-04.html";
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		giveItemRandomly(qs.getPlayer(), npc, MUERTOS_FEATHER, 1, 0, MOB_DROP_CHANCE[npc.getId()], true);
	}
}
