#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Jinia : NpcScript
{
	
	private const int JINIA = 32781;
	
	
	private const int FROZEN_CORE = 15469;
	private const int BLACK_FROZEN_CORE = 15470;
	
	
	private const int MIN_LEVEL = 82;
	
	
	private Jinia()
	{
		addStartNpc(JINIA);
		addGreetingId(JINIA);
		addTalkId(JINIA);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		if ("check".Equals(evt))
		{
			if (hasAtLeastOneQuestItem(player, FROZEN_CORE, BLACK_FROZEN_CORE))
			{
				htmltext = "32781-03.html";
			}
			else
			{
				QuestState qs = player.getQuestState("Q10286_ReunionWithSirra");
				if ((qs != null) && qs.isCompleted())
				{
					giveItems(player, FROZEN_CORE, 1);
				}
				else
				{
					giveItems(player, BLACK_FROZEN_CORE, 1);
				}
				
				htmltext = "32781-04.html";
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = player.getQuestState("Q10286_ReunionWithSirra");
		if ((qs != null) && (player.getLevel() >= MIN_LEVEL))
		{
			if (qs.isCond(5) || qs.isCond(6))
			{
				return "32781-09.html";
			}
			else if (qs.isCond(7))
			{
				return "32781-01.html";
			}
		}
		
		return "32781-02.html";
	}
	
	
	
}
