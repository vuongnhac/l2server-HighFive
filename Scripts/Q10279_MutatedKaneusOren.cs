#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10279_MutatedKaneusOren : Quest
{
	
	private const int MOUEN = 30196;
	private const int ROVIA = 30189;
	private const int KAIM_ABIGORE = 18566;
	private const int KNIGHT_MONTAGNAR = 18568;
	
	
	private const int TISSUE_KA = 13836;
	private const int TISSUE_KM = 13837;
	
	
	private const int MIN_LEVEL = 48;
	
	public Q10279_MutatedKaneusOren()
	{
		Id=10279;
		addStartNpc(MOUEN);
		addTalkId(MOUEN, ROVIA);
		addKillId(KAIM_ABIGORE, KNIGHT_MONTAGNAR);
		registerQuestItems(TISSUE_KA, TISSUE_KM);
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
			case "30196-02.htm":
			{
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "30196-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30189-03.htm":
			{
				if (!qs.isStarted() || !hasQuestItems(player, TISSUE_KA, TISSUE_KM))
				{
					return null;
				}
				
				giveAdena(player, 100000, true);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == ROVIA)
		{
			if (qs.isCompleted())
			{
				return getAlreadyCompletedMsg(player);
			}
			
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			return hasQuestItems(player, TISSUE_KA, TISSUE_KM) ? "30189-02.htm" : "30189-01.htm";
		}
		
		if (qs.isCompleted())
		{
			return "30196-06.htm";
		}
		
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30196-01.htm" : "30196-00.htm";
		}
		
		return hasQuestItems(player, TISSUE_KA, TISSUE_KM) ? "30196-05.htm" : "30196-04.htm";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int tissue = (npc.getId() == KAIM_ABIGORE) ? TISSUE_KA : TISSUE_KM;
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
