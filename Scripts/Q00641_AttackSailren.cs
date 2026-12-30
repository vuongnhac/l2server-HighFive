#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00641_AttackSailren : Quest
{
	
	private const int SHILENS_STONE_STATUE = 32109;
	
	
	private const int GAZKH_FRAGMENT = 8782;
	private const int GAZKH = 8784;
	
	
	private static readonly int[] MOBS =
	{
		22196, 
		22197, 
		22198, 
		22218, 
		22223, 
		22199, 
	};
	
	
	private const int MIN_LEVEL = 77;
	private const int GAZKH_FRAGMENT_COUNT = 30;
	
	public Q00641_AttackSailren()
	{
		Id=641;
		addStartNpc(SHILENS_STONE_STATUE);
		addTalkId(SHILENS_STONE_STATUE);
		addKillId(MOBS);
		registerQuestItems(GAZKH_FRAGMENT);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("32109-0c.htm") || evt.Equals("32109-1.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasSpokenTheNameOfEvil(player))
			{
				return null;
			}
			
			
			if (evt.Equals("32109-1.html"))
			{
				qs.startQuest();
			}
			
			return evt;
		}
		
		if (evt.Equals("32109-2a.html"))
		{
			if (!qs.isCond(2) || (getQuestItemsCount(player, GAZKH_FRAGMENT) < GAZKH_FRAGMENT_COUNT))
			{
				return null;
			}
			
			giveItems(player, GAZKH, 1);
			qs.exitQuest(true, true);
			return evt;
		}
		
		return null;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		if (qs.isCreated())
		{
			
			bool spoken = hasSpokenTheNameOfEvil(player);
			if (player.getLevel() < MIN_LEVEL)
			{
				return spoken ? "32109-0.htm" : getNoQuestMsg(player);
			}
			
			return spoken ? "32109-0a.htm" : "32109-0b.htm";
		}
		
		if (qs.isStarted())
		{
			return qs.isCond(1) ? "32109-1a.html" : "32109-2.html";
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
		
		
		if (giveItemRandomly(qs.getPlayer(), npc, GAZKH_FRAGMENT, 1, GAZKH_FRAGMENT_COUNT, 1, true) && qs.isCond(1))
		{
			qs.setCond(2);
		}
	}
	
	private static bool hasSpokenTheNameOfEvil(Player player)
	{
		QuestState qs = player.getQuestState("Q00126_TheNameOfEvil2");
		return (qs != null) && qs.isCompleted();
	}
}
