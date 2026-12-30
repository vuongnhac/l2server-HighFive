#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Abercrombie : NpcScript
{
	
	private const int ABERCROMBIE = 31555;
	
	
	private const int GOLDEN_RAM_BADGE_RECRUIT = 7246;
	private const int GOLDEN_RAM_BADGE_SOLDIER = 7247;
	
	
	public Abercrombie()
	{
		addGreetingId(ABERCROMBIE);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext;
		if (hasQuestItems(player, GOLDEN_RAM_BADGE_SOLDIER))
		{
			htmltext = "31555-07.html";
		}
		else if (hasQuestItems(player, GOLDEN_RAM_BADGE_RECRUIT))
		{
			htmltext = "31555-01.html";
		}
		else
		{
			htmltext = "31555-09.html";
		}
		
		return htmltext;
	}
	
	
	
}
