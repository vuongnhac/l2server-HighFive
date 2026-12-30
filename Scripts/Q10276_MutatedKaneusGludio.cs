#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10276_MutatedKaneusGludio : Quest
{
	
	private const int BATHIS = 30332;
	private const int ROHMER = 30344;
	private const int TOMLAN_KAMOS = 18554;
	private const int OL_ARIOSH = 18555;
	
	
	private const int TISSUE_TK = 13830;
	private const int TISSUE_OA = 13831;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q10276_MutatedKaneusGludio()
	{
		Id=10276;
		addStartNpc(BATHIS);
		addTalkId(BATHIS, ROHMER);
		addKillId(TOMLAN_KAMOS, OL_ARIOSH);
		registerQuestItems(TISSUE_TK, TISSUE_OA);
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
			case "30332-02.htm":
			{
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "30332-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30344-03.htm":
			{
				if (!qs.isStarted() || !hasQuestItems(player, TISSUE_TK, TISSUE_OA))
				{
					return null;
				}
				
				giveAdena(player, 8500, true);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == ROHMER)
		{
			if (qs.isCompleted())
			{
				return getAlreadyCompletedMsg(player);
			}
			
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			return hasQuestItems(player, TISSUE_TK, TISSUE_OA) ? "30344-02.htm" : "30344-01.htm";
		}
		
		if (qs.isCompleted())
		{
			return "30332-06.htm";
		}
		
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30332-01.htm" : "30332-00.htm";
		}
		
		return hasQuestItems(player, TISSUE_TK, TISSUE_OA) ? "30332-05.htm" : "30332-04.htm";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int tissue = (npc.getId() == TOMLAN_KAMOS) ? TISSUE_TK : TISSUE_OA;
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
