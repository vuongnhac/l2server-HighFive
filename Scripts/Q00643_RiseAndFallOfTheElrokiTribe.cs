#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00643_RiseAndFallOfTheElrokiTribe : Quest
{
	
	private const int SINGSING = 32106;
	private const int KARAKAWEI = 32117;
	
	
	private const int BONES_OF_A_PLAINS_DINOSAUR = 8776;
	
	
	private const int MIN_LEVEL = 75;
	private const int CHANCE_MOBS1 = 116;
	private const int CHANCE_MOBS2 = 360;
	private const int CHANCE_DEINO = 558;
	private const int BONES_FOR_RITUAL = 300;
	private const int ADENA_PER_BONE = 1374;
	
	
	private static readonly int[] PIECE =
	{
		8712, 
		8713, 
		8714, 
		8715, 
		8716, 
		8717, 
		8718, 
		8719, 
		8720, 
		8721, 
		8722, 
	};
	
	
	private static readonly int[] MOBS1 =
	{
		22200, 
		22201, 
		22202, 
		22204, 
		22205, 
		22208, 
		22209, 
		22210, 
		22211, 
		22212, 
		22213, 
		22219, 
		22220, 
		22221, 
		22222, 
		22224, 
		22225, 
		22226, 
		22227, 
	};
	
	private static readonly int[] MOBS2 =
	{
		22742, 
		22743, 
		22744, 
		22745, 
	};
	
	private const int DEINONYCHUS = 22203;
	
	public Q00643_RiseAndFallOfTheElrokiTribe()
	{
		Id=643;
		addStartNpc(SINGSING);
		addTalkId(SINGSING, KARAKAWEI);
		addKillId(MOBS1);
		addKillId(MOBS2);
		addKillId(DEINONYCHUS);
		registerQuestItems(BONES_OF_A_PLAINS_DINOSAUR);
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
			case "32106-02.htm":
			{
				return qs.isCreated() && (player.getLevel() >= MIN_LEVEL) ? evt : null;
			}
			case "32106-04.htm":
			{
				return qs.isCreated() ? evt : null;
			}
			case "quest_accept":
			{
				if (!qs.isCreated())
				{
					return null;
				}
				
				if (player.getLevel() < MIN_LEVEL)
				{
					return "32106-07.html";
				}
				
				qs.startQuest();
				return "32106-03.html";
			}
			case "32106-05.html":
			case "32106-10.html":
			case "32106-13.html":
			case "32117-06.html":
			case "32117-07.html":
			{
				return qs.isStarted() ? evt : null;
			}
			case "32117-02.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				
				qs.setCond(2);
				return evt;
			}
			case "32106-09.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				long bones = getQuestItemsCount(player, BONES_OF_A_PLAINS_DINOSAUR);
				if (bones == 0)
				{
					return null;
				}
				
				giveAdena(player, ADENA_PER_BONE * bones, true);
				takeItems(player, BONES_OF_A_PLAINS_DINOSAUR, -1);
				return evt;
			}
			case "exit":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				long bones = getQuestItemsCount(player, BONES_OF_A_PLAINS_DINOSAUR);
				if (bones > 0)
				{
					giveAdena(player, ADENA_PER_BONE * bones, true);
				}
				
				qs.exitQuest(true, true);
				return bones > 0 ? "32106-12.html" : "32106-11.html";
			}
			case "exchange":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				if (getQuestItemsCount(player, BONES_OF_A_PLAINS_DINOSAUR) < BONES_FOR_RITUAL)
				{
					return "32117-04.html";
				}
				
				giveItems(player, getRandomEntry(PIECE), 5);
				takeItems(player, BONES_OF_A_PLAINS_DINOSAUR, BONES_FOR_RITUAL);
				player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
				return "32117-05.html";
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		if (qs.isCreated())
		{
			
			if (npcId != SINGSING)
			{
				return getNoQuestMsg(player);
			}
			
			return player.getLevel() >= MIN_LEVEL ? "32106-01.htm" : "32106-06.html";
		}
		
		if (qs.isStarted())
		{
			if (npcId == SINGSING)
			{
				return hasQuestItems(player, BONES_OF_A_PLAINS_DINOSAUR) ? "32106-08.html" : "32106-14.html";
			}
			
			
			return qs.isCond(2) ? "32117-03.html" : "32117-01.html";
		}
		
		return getNoQuestMsg(player);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		int npcId = npc.getId();
		if (MOBS1.Contains(npcId))
		{
			
			giveItems(member, BONES_OF_A_PLAINS_DINOSAUR, getRandom(1000) < CHANCE_MOBS1 ? 2 : 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			return;
		}
		
		if (MOBS2.Contains(npcId))
		{
			if (getRandom(1000) < CHANCE_MOBS2)
			{
				giveItems(member, BONES_OF_A_PLAINS_DINOSAUR, 1);
				member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
			
			return;
		}
		
		if (getRandom(1000) < CHANCE_DEINO)
		{
			giveItems(member, BONES_OF_A_PLAINS_DINOSAUR, 1);
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
