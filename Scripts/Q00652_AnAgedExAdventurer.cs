#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00652_AnAgedExAdventurer : Quest
{
	
	private const int TANTAN = 32012;
	private const int SARA = 30180;
	
	
	private const int SOULSHOT_C = 1464;
	private const int ENCHANT_ARMOR_D = 956;
	
	
	private const int MIN_LEVEL = 46;
	private const int SOULSHOT_COUNT = 100;
	private const int DESPAWN_DELAY = 3000;
	
	public Q00652_AnAgedExAdventurer()
	{
		Id=652;
		addStartNpc(TANTAN);
		addTalkId(TANTAN, SARA);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32012-03.html"))
		{
			return qs.isCreated() ? evt : null;
		}
		
		if (!evt.Equals("32012-04.htm"))
		{
			return null;
		}
		
		if (!qs.isCreated())
		{
			return null;
		}
		
		
		long soulshots = getQuestItemsCount(player, SOULSHOT_C);
		if (soulshots < SOULSHOT_COUNT)
		{
			return soulshots == 0 ? "32012-05.htm" : "32012-05a.htm";
		}
		
		
		if (!npc.isScriptValue(0))
		{
			return "32012-06.htm";
		}
		
		npc.setScriptValue(1);
		takeItems(player, SOULSHOT_C, SOULSHOT_COUNT);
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
		if (npc.getId() == SARA)
		{
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			
			bool unharmed = getRandom(10) <= 4;
			if (unharmed)
			{
				giveItems(player, ENCHANT_ARMOR_D, 1);
			}
			
			giveAdena(player, unharmed ? 5026 : 10000, true);
			qs.exitQuest(true, true);
			return unharmed ? "30180-01.html" : "30180-02.html";
		}
		
		if (qs.isCreated())
		{
			return player.getLevel() >= MIN_LEVEL ? "32012-01.htm" : "32012-01a.htm";
		}
		
		return qs.isStarted() ? "32012-02.html" : getNoQuestMsg(player);
	}
}
