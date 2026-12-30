#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00298_LizardmensConspiracy : Quest
{
	
	private const int GUARD_PRAGA = 30333;
	private const int MAGISTER_ROHMER = 30344;
	
	
	private const int PATROLS_REPORT = 7182;
	private const int SHINING_GEM = 7183;
	private const int SHINING_RED_GEM = 7184;
	
	
	private static readonly Dictionary<int, ItemChanceHolder> MONSTERS = new();
	static Q00298_LizardmensConspiracy()
 {
		MONSTERS.Add(20922, new ItemChanceHolder(SHINING_GEM, 0.49, 1)); 
		MONSTERS.Add(20923, new ItemChanceHolder(SHINING_GEM, 0.70, 1)); 
		MONSTERS.Add(20924, new ItemChanceHolder(SHINING_GEM, 0.75, 1)); 
		MONSTERS.Add(20926, new ItemChanceHolder(SHINING_RED_GEM, 0.54, 1)); 
		MONSTERS.Add(20927, new ItemChanceHolder(SHINING_RED_GEM, 0.54, 1)); 
	}
	
	
	private const int MIN_LEVEL = 25;
	private const int GEM_COUNT = 50;
	
	public Q00298_LizardmensConspiracy()
	{
		Id=298;
		addStartNpc(GUARD_PRAGA);
		addTalkId(GUARD_PRAGA, MAGISTER_ROHMER);
		addKillId(MONSTERS.Keys.ToArray());
		registerQuestItems(PATROLS_REPORT, SHINING_GEM, SHINING_RED_GEM);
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
			case "30333-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				qs.startQuest();
				giveItems(player, PATROLS_REPORT, 1);
				return evt;
			}
			case "30344-04.html":
			{
				if (!qs.isCond(1))
				{
					break;
				}
				
				
				if (!hasQuestItems(player, PATROLS_REPORT))
				{
					return "30344-05.html";
				}
				
				takeItems(player, PATROLS_REPORT, -1);
				qs.setCond(2, true);
				return evt;
			}
			case "30344-06.html":
			{
				if (!qs.isCond(3))
				{
					return "30344-07.html";
				}
				
				addExpAndSp(player, 0, 42000);
				qs.exitQuest(true, true);
				return evt;
			}
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		if (qs.isCreated())
		{
			if (npc.getId() != GUARD_PRAGA)
			{
				return getNoQuestMsg(talker);
			}
			
			return (talker.getLevel() >= MIN_LEVEL) ? "30333-01.htm" : "30333-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(talker);
		}
		
		if (npc.getId() == GUARD_PRAGA)
		{
			return hasQuestItems(talker, PATROLS_REPORT) ? "30333-04.html" : getNoQuestMsg(talker);
		}
		
		switch (qs.getCond())
		{
			case 1:
			{
				return "30344-01.html";
			}
			case 2:
			{
				return "30344-02.html";
			}
			case 3:
			{
				return "30344-03.html";
			}
		}
		
		return getNoQuestMsg(talker);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, 2, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		ItemChanceHolder item = MONSTERS[npc.getId()];
		Player member = qs.getPlayer();
		if (giveItemRandomly(member, npc, item.getId(), item.getCount(), GEM_COUNT, item.getChance(), true) 
			&& (getQuestItemsCount(member, SHINING_GEM) >= GEM_COUNT) 
			&& (getQuestItemsCount(member, SHINING_RED_GEM) >= GEM_COUNT))
		{
			qs.setCond(3, true);
		}
	}
}
