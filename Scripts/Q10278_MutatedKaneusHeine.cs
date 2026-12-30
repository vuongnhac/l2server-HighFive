#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q10278_MutatedKaneusHeine : Quest
{
	
	private const int GOSTA = 30916;
	private const int MINEVIA = 30907;
	private const int BLADE_OTIS = 18562;
	private const int WEIRD_BUNEI = 18564;
	
	
	private const int TISSUE_BO = 13834;
	private const int TISSUE_WB = 13835;
	
	
	private const int MIN_LEVEL = 38;
	
	public Q10278_MutatedKaneusHeine()
	{
		Id=10278;
		addStartNpc(GOSTA);
		addTalkId(GOSTA, MINEVIA);
		addKillId(BLADE_OTIS, WEIRD_BUNEI);
		registerQuestItems(TISSUE_BO, TISSUE_WB);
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
			case "30916-02.htm":
			{
				return (qs.isCreated() && (player.getLevel() >= MIN_LEVEL)) ? evt : null;
			}
			case "30916-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				qs.startQuest();
				return evt;
			}
			case "30907-03.htm":
			{
				if (!qs.isStarted() || !hasQuestItems(player, TISSUE_BO, TISSUE_WB))
				{
					return null;
				}
				
				giveAdena(player, 50000, true);
				qs.exitQuest(false, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (npc.getId() == MINEVIA)
		{
			if (qs.isCompleted())
			{
				return getAlreadyCompletedMsg(player);
			}
			
			if (!qs.isStarted())
			{
				return getNoQuestMsg(player);
			}
			
			return hasQuestItems(player, TISSUE_BO, TISSUE_WB) ? "30907-02.htm" : "30907-01.htm";
		}
		
		if (qs.isCompleted())
		{
			return "30916-06.htm";
		}
		
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "30916-01.htm" : "30916-00.htm";
		}
		
		return hasQuestItems(player, TISSUE_BO, TISSUE_WB) ? "30916-05.htm" : "30916-04.htm";
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int tissue = (npc.getId() == BLADE_OTIS) ? TISSUE_BO : TISSUE_WB;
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
