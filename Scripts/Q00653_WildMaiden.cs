#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00653_WildMaiden : Quest
{
	
	private const int GALIBREDO = 30181;
	private const int SUKI = 32013;
	
	
	private const int SOE = 736;
	
	
	private const int MIN_LEVEL = 36;
	private const int ADENA_REWARD = 2553;
	private const int DESPAWN_DELAY = 3000;
	
	public Q00653_WildMaiden()
	{
		Id=653;
		addStartNpc(SUKI);
		addTalkId(GALIBREDO, SUKI);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32013-03.html"))
		{
			return qs.isCreated() ? evt : null;
		}
		
		if (!evt.Equals("32013-04.htm"))
		{
			return null;
		}
		
		if (!qs.isCreated())
		{
			return null;
		}
		
		if (!hasQuestItems(player, SOE))
		{
			return "32013-05.htm";
		}
		
		
		if (!npc.isScriptValue(0))
		{
			return "32013-06.htm";
		}
		
		npc.setScriptValue(1);
		takeItems(player, SOE, 1);
		qs.startQuest();
		startScriptTimer("DESPAWN", DESPAWN_DELAY, npc);
		return getRandom(2) == 0 ? evt : "32013-04a.htm";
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
		if (npc.getId() == GALIBREDO)
		{
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			giveAdena(player, ADENA_REWARD, true);
			qs.exitQuest(true, true);
			return "30181-01.html";
		}
		
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32013-01.htm" : "32013-01a.htm";
		}
		
		return qs.isStarted() ? "32013-02.htm" : getNoQuestMsg(player);
	}
}
