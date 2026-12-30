#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10281_MutatedKaneusRune : Quest
{
	
	private const int MATHIAS = 31340;
	private const int KAYAN = 31335;
	private const int WHITE_ALLOSCE = 18577;
	
	
	private const int TISSUE_WA = 13840;
	
	
	private const int MIN_LEVEL = 68;
	
	public Q10281_MutatedKaneusRune()
	{
		Id=10281;
		addStartNpc(MATHIAS);
		addTalkId(MATHIAS, KAYAN);
		addKillId(WHITE_ALLOSCE);
		registerQuestItems(TISSUE_WA);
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
			case "31340-02.htm":
			{
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "31340-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "31335-03.htm":
			{
				if (!qs.isStarted() || !hasQuestItems(player, TISSUE_WA))
				{
					return null;
				}
				
				giveAdena(player, 360000, true);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == KAYAN)
		{
			if (qs.isCompleted())
			{
				return getAlreadyCompletedMsg(player);
			}
			
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			return hasQuestItems(player, TISSUE_WA) ? "31335-02.htm" : "31335-01.htm";
		}
		
		if (qs.isCompleted())
		{
			return "31340-06.htm";
		}
		
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "31340-01.htm" : "31340-00.htm";
		}
		
		return hasQuestItems(player, TISSUE_WA) ? "31340-05.htm" : "31340-04.htm";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || hasQuestItems(player, TISSUE_WA) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		giveItems(player, TISSUE_WA, 1);
		player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
}
