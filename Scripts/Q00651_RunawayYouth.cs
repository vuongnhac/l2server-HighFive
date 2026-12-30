#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00651_RunawayYouth : Quest
{
	
	private const int BATIDAE = 31989;
	private const int IVAN = 32014;
	
	
	private const int SOE = 736;
	
	
	private const int MIN_LEVEL = 26;
	private const int ADENA_REWARD = 2883;
	private const int DESPAWN_DELAY = 3000;
	
	public Q00651_RunawayYouth()
	{
		Id=651;
		addStartNpc(IVAN);
		addTalkId(BATIDAE, IVAN);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32014-03.html"))
		{
			return qs.isCreated() ? evt : null;
		}
		
		if (!evt.Equals("32014-04.htm"))
		{
			return null;
		}
		
		if (!qs.isCreated())
		{
			return null;
		}
		
		if (!hasQuestItems(player, SOE))
		{
			return "32014-05.htm";
		}
		
		
		if (!npc.isScriptValue(0))
		{
			return "32014-06.htm";
		}
		
		npc.setScriptValue(1);
		takeItems(player, SOE, 1);
		qs.startQuest();
		startScriptTimer("DESPAWN", DESPAWN_DELAY, npc);
		return evt;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("DESPAWN"))
		{
			npc.deleteMe();
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == BATIDAE)
		{
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			giveAdena(player, ADENA_REWARD, true);
			qs.exitQuest(true, true);
			return "31989-01.html";
		}
		
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32014-01.htm" : "32014-01a.htm";
		}
		
		return qs.isStarted() ? "32014-02.html" : getNoQuestMsg(player);
	}
}
