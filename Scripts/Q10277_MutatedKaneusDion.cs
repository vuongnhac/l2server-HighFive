#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10277_MutatedKaneusDion : Quest
{
	
	private const int LUKAS = 30071;
	private const int MIRIEN = 30461;
	private const int CRIMSON_HATU = 18558;
	private const int SEER_FLOUROS = 18559;
	
	
	private const int TISSUE_CH = 13832;
	private const int TISSUE_SF = 13833;
	
	
	private const int MIN_LEVEL = 28;
	
	public Q10277_MutatedKaneusDion()
	{
		Id=10277;
		addStartNpc(LUKAS);
		addTalkId(LUKAS, MIRIEN);
		addKillId(CRIMSON_HATU, SEER_FLOUROS);
		registerQuestItems(TISSUE_CH, TISSUE_SF);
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
			case "30071-02.htm":
			{
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "30071-03.html":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30461-03.html":
			{
				if (!qs.isStarted() || !hasQuestItems(player, TISSUE_CH, TISSUE_SF))
				{
					return null;
				}
				
				giveAdena(player, 20000, true);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == MIRIEN)
		{
			if (qs.isCompleted())
			{
				return getAlreadyCompletedMsg(player);
			}
			
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			return hasQuestItems(player, TISSUE_CH, TISSUE_SF) ? "30461-02.html" : "30461-01.html";
		}
		
		if (qs.isCompleted())
		{
			return "30071-06.html";
		}
		
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30071-01.htm" : "30071-00.html";
		}
		
		return hasQuestItems(player, TISSUE_CH, TISSUE_SF) ? "30071-05.html" : "30071-04.html";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int tissue = (npc.getId() == CRIMSON_HATU) ? TISSUE_CH : TISSUE_SF;
		if (hasQuestItems(player, tissue))
		{
			return;
		}
		
		giveItems(player, tissue, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
}
