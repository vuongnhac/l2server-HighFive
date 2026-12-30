#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00186_ContractExecution : Quest
{
	
	private const int MAESTRO_NIKOLA = 30621;
	private const int RESEARCHER_LORAIN = 30673;
	private const int BLUEPRINT_SELLER_LUKA = 31437;
	
	
	private const int LORAINES_CERTIFICATE = 10362;
	private const int METALLOGRAPH_RESEARCH_REPORT = 10366;
	private const int LETO_LIZARDMAN_ACCESSORY = 10367;
	
	
	private const int MIN_LEVEL = 41;
	private const int MAX_LEVEL_FOR_EXP_SP = 47;
	
	
	private static readonly Dictionary<int,int> MONSTERS = new();
	static Q00186_ContractExecution()
 {
		MONSTERS.Add(20577, 40); 
		MONSTERS.Add(20578, 44); 
		MONSTERS.Add(20579, 46); 
		MONSTERS.Add(20580, 88); 
		MONSTERS.Add(20581, 50); 
		MONSTERS.Add(20582, 100); 
	}
	
	public Q00186_ContractExecution()
	{
		Id=186;
		addStartNpc(RESEARCHER_LORAIN);
		addTalkId(RESEARCHER_LORAIN, BLUEPRINT_SELLER_LUKA, MAESTRO_NIKOLA);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(METALLOGRAPH_RESEARCH_REPORT, LETO_LIZARDMAN_ACCESSORY);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "researcher_lorain_q0186_03.htm":
			{
				if ((player.getLevel() >= MIN_LEVEL) && hasQuestItems(player, LORAINES_CERTIFICATE))
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, METALLOGRAPH_RESEARCH_REPORT, 1);
					takeItems(player, LORAINES_CERTIFICATE, -1);
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0186_02.html":
			{
				if (qs.isMemoState(1))
				{
					htmltext = evt;
				}
				break;
			}
			case "maestro_nikola_q0186_03.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setMemoState(2);
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "blueprint_seller_luka_q0186_03.html":
			{
				if (qs.isMemoState(2) && hasQuestItems(player, LETO_LIZARDMAN_ACCESSORY))
				{
					htmltext = evt;
				}
				break;
			}
			case "blueprint_seller_luka_q0186_04.html":
			{
				if (qs.isMemoState(2) && hasQuestItems(player, LETO_LIZARDMAN_ACCESSORY))
				{
					qs.setMemoState(3);
					htmltext = evt;
				}
				break;
			}
			case "blueprint_seller_luka_q0186_06.html":
			{
				if (qs.isMemoState(3))
				{
					giveAdena(player, 105083, true);
					if (player.getLevel() < MAX_LEVEL_FOR_EXP_SP)
					{
						addExpAndSp(player, 285935, 18711);
					}
					
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isMemoState(2) && LocationUtil.checkIfInRange(1500, npc, killer, false) && (getRandom(100) < MONSTERS[npc.getId()]) && !hasQuestItems(killer, LETO_LIZARDMAN_ACCESSORY))
		{
			giveItems(killer, LETO_LIZARDMAN_ACCESSORY, 1);
			killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int memoState = qs.getMemoState();
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == RESEARCHER_LORAIN)
			{
				QuestState q184 = player.getQuestState("Q00184_ArtOfPersuasion");
				if ((q184 != null) && q184.isCompleted() && hasQuestItems(player, LORAINES_CERTIFICATE))
				{
					htmltext = player.getLevel() >= MIN_LEVEL ? "researcher_lorain_q0186_01.htm" : "researcher_lorain_q0186_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case RESEARCHER_LORAIN:
				{
					if (memoState >= 1)
					{
						htmltext = "researcher_lorain_q0186_04.html";
					}
					break;
				}
				case MAESTRO_NIKOLA:
				{
					if (memoState == 1)
					{
						htmltext = "maestro_nikola_q0186_01.html";
					}
					else if (memoState == 2)
					{
						htmltext = "maestro_nikola_q0186_04.html";
					}
					break;
				}
				case BLUEPRINT_SELLER_LUKA:
				{
					if (memoState == 2)
					{
						htmltext = hasQuestItems(player, LETO_LIZARDMAN_ACCESSORY) ? "blueprint_seller_luka_q0186_02.html" : "blueprint_seller_luka_q0186_01.html";
					}
					else if (memoState == 3)
					{
						htmltext = "blueprint_seller_luka_q0186_05.html";
					}
					break;
				}
			}
		}
		else if (qs.isCompleted() && (npc.getId() == RESEARCHER_LORAIN))
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
