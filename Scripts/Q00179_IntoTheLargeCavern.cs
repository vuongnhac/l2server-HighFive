#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00179_IntoTheLargeCavern : Quest
{
	
	private const int KEKROPUS = 32138;
	private const int MENACING_MACHINE = 32258;
	
	
	private const int PUMA_SKIN_SHIRT = 10021;
	private const int PUMA_SKIN_GAITERS = 10022;
	private const int RED_CRESCENT_EARRING = 10122;
	private const int NECKLACE_OF_DEVOTION = 10123;
	private const int RING_OF_DEVOTION = 10124;
	
	
	private const int MIN_LEVEL = 17;
	private const int MAX_LEVEL = 21;
	
	public Q00179_IntoTheLargeCavern()
	{
		Id=179;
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
			if (evt.Equals("kekrops_q0179_06.html"))
			{
				qs.startQuest();
				return evt;
			}
			
			return (evt.Equals("kekrops_q0179_08.html") && qs.isCond(1)) ? evt : null;
		}
		
		if ((npc.getId() != MENACING_MACHINE) || !qs.isCond(1))
		{
			return null;
		}
		
		if (evt.Equals("mother_nornil_q0179_08.html"))
		{
			giveItems(player, PUMA_SKIN_SHIRT, 1);
			giveItems(player, PUMA_SKIN_GAITERS, 1);
			qs.exitQuest(false, true);
			return evt;
		}
		
		if (evt.Equals("mother_nornil_q0179_09.html"))
		{
			giveItems(player, RED_CRESCENT_EARRING, 2);
			giveItems(player, NECKLACE_OF_DEVOTION, 1);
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
		if (npc.getId() == KEKROPUS)
		{
			switch (qs.getState())
			{
				case Phase.CREATED:
				{
					if (player.getRace() != Race.KAMAEL)
					{
						htmltext = "kekrops_q0179_04.html";
					}
					else
					{
						QuestState prev = player.getQuestState("Q00178_IconicTrinity");
						int level = player.getLevel();
						if ((prev != null) && prev.isCompleted() && (level >= MIN_LEVEL) && (level <= MAX_LEVEL) && (player.classTier() == 0))
						{
							htmltext = "kekrops_q0179_01.htm";
						}
						else if (level < 17)
						{
							htmltext = "kekrops_q0179_02.html";
						}
						else
						{
							htmltext = "kekrops_q0179_02a.html";
						}
					}
					break;
				}
				case Phase.STARTED:
				{
					if (qs.isCond(1))
					{
						htmltext = "kekrops_q0179_07.html";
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
		else if ((npc.getId() == MENACING_MACHINE) && (qs.getState() == Phase.STARTED))
		{
			htmltext = "mother_nornil_q0179_01.html";
		}
		
		return htmltext;
	}
}
