#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00163_LegacyOfThePoet : Quest
{
	
	private const int STARDEN = 30220;
	
	
	private static readonly int[] MONSTERS =
	{
		20372, 
		20373, 
	};
	
	
	private const int RUMIELS_1ST_POEM = 1038;
	private const int RUMIELS_2ND_POEM = 1039;
	private const int RUMIELS_3RD_POEM = 1040;
	private const int RUMIELS_4TH_POEM = 1041;
	
	
	private const int MIN_LEVEL = 11;
	
	public Q00163_LegacyOfThePoet()
	{
		Id=163;
		addStartNpc(STARDEN);
		addTalkId(STARDEN);
		addKillId(MONSTERS);
		registerQuestItems(RUMIELS_1ST_POEM, RUMIELS_2ND_POEM, RUMIELS_3RD_POEM, RUMIELS_4TH_POEM);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("sentinel_stardyen_q0315_07.htm"))
		{
			qs.startQuest();
			return evt;
		}
		
		return (evt.Equals("sentinel_stardyen_q0315_04.html") || evt.Equals("sentinel_stardyen_q0315_06.html")) ? evt : null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				htmltext = (player.getRace() != Race.DARK_ELF) ? (player.getLevel() >= MIN_LEVEL) ? "sentinel_stardyen_q0315_03.htm" : "sentinel_stardyen_q0315_02.htm" : "sentinel_stardyen_q0315_00.htm";
				break;
			}
			case Phase.STARTED:
			{
				if (hasQuestItems(player, RUMIELS_1ST_POEM, RUMIELS_2ND_POEM, RUMIELS_3RD_POEM, RUMIELS_4TH_POEM))
				{
					addExpAndSp(player, 21643, 943);
					giveAdena(player, 13890, true);
					qs.exitQuest(false, true);
					htmltext = "sentinel_stardyen_q0315_09.html";
				}
				else
				{
					htmltext = "sentinel_stardyen_q0315_08.html";
				}
				break;
			}
			case Phase.COMPLETED:
			{
				htmltext = getAlreadyCompletedMsg(player);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isCond(1))
		{
			return;
		}
		
		if ((getRandom(10) == 0) && !hasQuestItems(killer, RUMIELS_1ST_POEM))
		{
			giveItems(killer, RUMIELS_1ST_POEM, 1);
			if (hasQuestItems(killer, RUMIELS_2ND_POEM, RUMIELS_3RD_POEM, RUMIELS_4TH_POEM))
			{
				qs.setCond(2, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
		
		if ((getRandom(10) > 7) && !hasQuestItems(killer, RUMIELS_2ND_POEM))
		{
			giveItems(killer, RUMIELS_2ND_POEM, 1);
			if (hasQuestItems(killer, RUMIELS_1ST_POEM, RUMIELS_3RD_POEM, RUMIELS_4TH_POEM))
			{
				qs.setCond(2, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
		
		if ((getRandom(10) > 7) && !hasQuestItems(killer, RUMIELS_3RD_POEM))
		{
			giveItems(killer, RUMIELS_3RD_POEM, 1);
			if (hasQuestItems(killer, RUMIELS_1ST_POEM, RUMIELS_2ND_POEM, RUMIELS_4TH_POEM))
			{
				qs.setCond(2, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
		
		if ((getRandom(10) > 5) && !hasQuestItems(killer, RUMIELS_4TH_POEM))
		{
			giveItems(killer, RUMIELS_4TH_POEM, 1);
			if (hasQuestItems(killer, RUMIELS_1ST_POEM, RUMIELS_2ND_POEM, RUMIELS_3RD_POEM))
			{
				qs.setCond(2, true);
			}
			else
			{
				killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
