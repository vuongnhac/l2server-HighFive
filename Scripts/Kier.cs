#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Kier : NpcScript
{
	
	private const int KIER = 32022;
	
	
	private Kier()
	{
		addGreetingId(KIER);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		QuestState qs115 = player.getQuestState("Q00115_TheOtherSideOfTruth");
		if (qs115 == null)
		{
			htmltext = "32022-02.html";
		}
		else if (!qs115.isCompleted())
		{
			htmltext = "32022-01.html";
		}
		
		QuestState qs10283 = player.getQuestState("Q10283_RequestOfIceMerchant");
		if (qs10283 != null)
		{
			if (qs10283.isMemoState(2))
			{
				htmltext = "32022-03.html";
			}
			else if (qs10283.isCompleted())
			{
				htmltext = "32022-04.html";
			}
		}
		
		return htmltext;
	}
	
	
	
}
