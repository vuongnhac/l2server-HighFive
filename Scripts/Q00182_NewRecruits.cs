#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00182_NewRecruits : Quest
{
	
	private const int KEKROPUS = 32138;
	private const int MENACING_MACHINE = 32258;
	
	
	private const int RED_CRESCENT_EARRING = 10122;
	private const int RING_OF_DEVOTION = 10124;
	
	public Q00182_NewRecruits()
	{
		Id=182;
		addStartNpc(KEKROPUS);
		addTalkId(KEKROPUS, MENACING_MACHINE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (npc.getId() == KEKROPUS)
		{
			if (evt.Equals("kekrops_q0182_06.html"))
			{
				qs.startQuest();
				return evt;
			}
			
			return null;
		}
		
		if ((npc.getId() != MENACING_MACHINE) || !qs.isCond(1))
		{
			return null;
		}
		
		if (evt.Equals("mother_nornil_q0182_04.html"))
		{
			giveItems(player, RED_CRESCENT_EARRING, 2);
			qs.exitQuest(false, true);
			return evt;
		}
		
		if (evt.Equals("mother_nornil_q0182_05.html"))
		{
			giveItems(player, RING_OF_DEVOTION, 2);
			qs.exitQuest(false, true);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		
		int npcId = npc.getId();
		if (npcId == KEKROPUS)
		{
			switch (qs.getState())
			{
				case Phase.CREATED:
				{
					int level = player.getLevel();
					if (player.getRace() == Race.KAMAEL)
					{
						htmltext = "kekrops_q0182_03.html";
					}
					else if ((level >= 17) && (level <= 21) && (player.classTier() == 0))
					{
						htmltext = "kekrops_q0182_01.htm";
					}
					else
					{
						htmltext = "kekrops_q0182_02a.html";
					}
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						htmltext = "kekrops_q0182_05.html";
					}
					break;
				}
				case Phase.COMPLETED:
				{
					htmltext = getAlreadyCompletedMsg(player);
					break;
				}
			}
		}
		else if ((npcId == MENACING_MACHINE) && qs.isStarted())
		{
			htmltext = "mother_nornil_q0182_01.html";
		}
		
		return htmltext;
	}
}
