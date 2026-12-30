#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00633_InTheForgottenVillage : Quest
{
	
	private const int MINA = 31388;
	
	
	private const int RIB_BONE_OF_A_BLACK_MAGUS = 7544;
	private const int ZOMBIES_LIVER = 7545;
	
	
	private const int MIN_LEVEL = 65;
	private const int RIB_BONE_REQUIRED_COUNT = 200;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MOBS_DROP_CHANCES = new();
	static Q00633_InTheForgottenVillage()
 {
		MOBS_DROP_CHANCES.Add(21553, new ItemChanceHolder(ZOMBIES_LIVER, 0.417)); 
		MOBS_DROP_CHANCES.Add(21554, new ItemChanceHolder(ZOMBIES_LIVER, 0.417)); 
		MOBS_DROP_CHANCES.Add(21557, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.394)); 
		MOBS_DROP_CHANCES.Add(21558, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.394)); 
		MOBS_DROP_CHANCES.Add(21559, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.436)); 
		MOBS_DROP_CHANCES.Add(21560, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.430)); 
		MOBS_DROP_CHANCES.Add(21561, new ItemChanceHolder(ZOMBIES_LIVER, 0.538)); 
		MOBS_DROP_CHANCES.Add(21563, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.436)); 
		MOBS_DROP_CHANCES.Add(21564, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.414)); 
		MOBS_DROP_CHANCES.Add(21565, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.420)); 
		MOBS_DROP_CHANCES.Add(21566, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.460)); 
		MOBS_DROP_CHANCES.Add(21567, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.549)); 
		MOBS_DROP_CHANCES.Add(21570, new ItemChanceHolder(ZOMBIES_LIVER, 0.508)); 
		MOBS_DROP_CHANCES.Add(21572, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.465)); 
		MOBS_DROP_CHANCES.Add(21574, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.586)); 
		MOBS_DROP_CHANCES.Add(21575, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.329)); 
		MOBS_DROP_CHANCES.Add(21578, new ItemChanceHolder(ZOMBIES_LIVER, 0.649)); 
		MOBS_DROP_CHANCES.Add(21580, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.462)); 
		MOBS_DROP_CHANCES.Add(21581, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.505)); 
		MOBS_DROP_CHANCES.Add(21583, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.475)); 
		MOBS_DROP_CHANCES.Add(21584, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.475)); 
		MOBS_DROP_CHANCES.Add(21596, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.543)); 
		MOBS_DROP_CHANCES.Add(21597, new ItemChanceHolder(ZOMBIES_LIVER, 0.510)); 
		MOBS_DROP_CHANCES.Add(21598, new ItemChanceHolder(ZOMBIES_LIVER, 0.572)); 
		MOBS_DROP_CHANCES.Add(21599, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.580)); 
		MOBS_DROP_CHANCES.Add(21600, new ItemChanceHolder(ZOMBIES_LIVER, 0.561)); 
		MOBS_DROP_CHANCES.Add(21601, new ItemChanceHolder(RIB_BONE_OF_A_BLACK_MAGUS, 0.677)); 
	}
	
	public Q00633_InTheForgottenVillage()
	{
		Id=633;
		addStartNpc(MINA);
		addTalkId(MINA);
		addKillId(MOBS_DROP_CHANCES.Keys.ToArray());
		registerQuestItems(RIB_BONE_OF_A_BLACK_MAGUS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "31388-03.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "31388-04.html":
			case "31388-05.html":
			case "31388-06.html":
			{
				if (qs.isStarted())
				{
					htmltext = evt;
				}
				break;
			}
			case "31388-07.html":
			{
				if (qs.isCond(2))
				{
					if (getQuestItemsCount(player, RIB_BONE_OF_A_BLACK_MAGUS) >= RIB_BONE_REQUIRED_COUNT)
					{
						giveAdena(player, 25000, true);
						addExpAndSp(player, 305235, 0);
						takeItems(player, RIB_BONE_OF_A_BLACK_MAGUS, -1);
						qs.setCond(1, true);
						htmltext = evt;
					}
					else
					{
						htmltext = "31388-08.html";
					}
				}
				break;
			}
			case "31388-09.html":
			{
				if (qs.isStarted())
				{
					qs.exitQuest(true, true);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = ((player.getLevel() >= MIN_LEVEL) ? "31388-01.htm" : "31388-02.htm");
		}
		else if (qs.isStarted())
		{
			htmltext = ((getQuestItemsCount(player, RIB_BONE_OF_A_BLACK_MAGUS) >= RIB_BONE_REQUIRED_COUNT) ? "31388-04.html" : "31388-05.html");
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if (qs == null)
		{
			return;
		}
		
		ItemChanceHolder info = MOBS_DROP_CHANCES[npc.getId()];
		if (info.getId() == ZOMBIES_LIVER)
		{
			giveItemRandomly(qs.getPlayer(), npc, ZOMBIES_LIVER, 1, 0, info.getChance(), true);
			return;
		}
		
		if (qs.isCond(1) && giveItemRandomly(qs.getPlayer(), npc, RIB_BONE_OF_A_BLACK_MAGUS, 1, RIB_BONE_REQUIRED_COUNT, info.getChance(), true))
		{
			qs.setCond(2);
		}
	}
}
