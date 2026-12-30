#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00317_CatchTheWind : Quest
{
	
	private const int RIZRAELL = 30361;
	
	
	private const int WIND_SHARD = 1078;
	
	
	private const int MIN_LEVEL = 18;
	private const double DROP_CHANCE = 0.5;
	
	
	private static readonly int[] MONSTERS =
	{
		20036, 
		20044, 
	};
	
	public Q00317_CatchTheWind()
	{
		Id=317;
		addStartNpc(RIZRAELL);
		addTalkId(RIZRAELL);
		addKillId(MONSTERS);
		registerQuestItems(WIND_SHARD);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "rizraell_q0317_04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "rizraell_q0317_08.html":
			case "rizraell_q0317_09.html":
			{
				long shardCount = getQuestItemsCount(player, WIND_SHARD);
				if (shardCount > 0)
				{
					giveAdena(player, ((shardCount * 40) + (shardCount >= 10 ? 2988 : 0)), true);
					takeItems(player, WIND_SHARD, -1);
				}
				
				if (evt.Equals("rizraell_q0317_08.html"))
				{
					qs.exitQuest(true, true);
				}
				
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "rizraell_q0317_03.htm" : "rizraell_q0317_02.htm";
		}
		else if (qs.isStarted())
		{
			htmltext = hasQuestItems(player, WIND_SHARD) ? "rizraell_q0317_07.html" : "rizraell_q0317_05.html";
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getRandomPartyMemberState(killer, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		giveItemRandomly(qs.getPlayer(), npc, WIND_SHARD, 1, 0, DROP_CHANCE, true);
	}
}
