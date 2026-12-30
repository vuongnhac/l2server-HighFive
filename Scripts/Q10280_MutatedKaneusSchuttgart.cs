#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10280_MutatedKaneusSchuttgart : Quest
{
	
	private const int VISHOTSKY = 31981;
	private const int ATRAXIA = 31972;
	private const int VENOMOUS_STORACE = 18571;
	private const int KEL_BILETTE = 18573;
	
	
	private const int TISSUE_VS = 13838;
	private const int TISSUE_KB = 13839;
	
	
	private const int MIN_LEVEL = 58;
	
	public Q10280_MutatedKaneusSchuttgart()
	{
		Id=10280;
		addStartNpc(VISHOTSKY);
		addTalkId(VISHOTSKY, ATRAXIA);
		addKillId(VENOMOUS_STORACE, KEL_BILETTE);
		registerQuestItems(TISSUE_VS, TISSUE_KB);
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
			case "31981-02.htm":
			{
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "31981-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "31972-03.htm":
			{
				if (!qs.isStarted() || !hasQuestItems(player, TISSUE_VS, TISSUE_KB))
				{
					return null;
				}
				
				giveAdena(player, 210000, true);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == ATRAXIA)
		{
			if (qs.isCompleted())
			{
				return getAlreadyCompletedMsg(player);
			}
			
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			return hasQuestItems(player, TISSUE_VS, TISSUE_KB) ? "31972-02.htm" : "31972-01.htm";
		}
		
		if (qs.isCompleted())
		{
			return "31981-06.htm";
		}
		
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "31981-01.htm" : "31981-00.htm";
		}
		
		return hasQuestItems(player, TISSUE_VS, TISSUE_KB) ? "31981-05.htm" : "31981-04.htm";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int tissue = (npc.getId() == VENOMOUS_STORACE) ? TISSUE_VS : TISSUE_KB;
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
