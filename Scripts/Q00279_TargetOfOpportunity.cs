#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00279_TargetOfOpportunity : Quest
{
	
	private const int JERIAN = 32302;
	private static readonly int[] MONSTERS =
	{
		22373,
		22374,
		22375,
		22376
	};
	
	
	private static readonly int[] SEAL_COMPONENTS =
	{
		15517,
		15518,
		15519,
		15520
	};
	private static readonly int[] SEAL_BREAKERS =
	{
		15515,
		15516
	};
	
	
	private const int MIN_LEVEL = 82;
	private const int COMPONENT_CHANCE = 311;
	
	public Q00279_TargetOfOpportunity()
	{
		Id=279;
		addStartNpc(JERIAN);
		addTalkId(JERIAN);
		addKillId(MONSTERS);
		registerQuestItems(SEAL_COMPONENTS);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.equalsIgnoreCase("32302-05.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
			{
				return null;
			}
			
			qs.startQuest();
			qs.set("progress", "1");
			return "32302-05.html";
		}
		
		if (evt.equalsIgnoreCase("32302-08.html"))
		{
			if (!qs.isStarted() || (qs.getInt("progress") != 1) || !hasAllComponents(player))
			{
				return null;
			}
			
			giveItems(player, SEAL_BREAKERS[0], 1);
			giveItems(player, SEAL_BREAKERS[1], 1);
			qs.exitQuest(true, true);
			return "32302-08.html";
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "32302-01.htm" : "32302-02.html";
		}
		
		if (!qs.isStarted() || (qs.getInt("progress") != 1))
		{
			return getNoQuestMsg(player);
		}
		
		return hasAllComponents(player) ? "32302-07.html" : "32302-06.html";
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		int idx = Array.BinarySearch(MONSTERS, npc.getId());
		if ((idx < 0) || (getRandom(1000) >= COMPONENT_CHANCE))
		{
			return;
		}
		
		
		QuestState qs = getRandomPartyMemberState(player, -1, 3, npc);
		if (qs == null)
		{
			return;
		}
		
		Player member = qs.getPlayer();
		if (hasQuestItems(member, SEAL_COMPONENTS[idx]))
		{
			return;
		}
		
		
		giveItems(member, SEAL_COMPONENTS[idx], 1);
		if (hasAllComponents(member))
		{
			qs.setCond(2, true);
		}
		else
		{
			member.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private static bool hasAllComponents(Player player)
	{
		foreach (int component in SEAL_COMPONENTS)
		{
			if (!hasQuestItems(player, component))
			{
				return false;
			}
		}
		
		return true;
	}
}
