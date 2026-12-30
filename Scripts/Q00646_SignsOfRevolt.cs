#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00646_SignsOfRevolt : Quest
{
	
	private const int TORRANT = 32016;
	
	
	private const int MIN_LEVEL = 80;
	
	public Q00646_SignsOfRevolt()
	{
		Id=646;
		addStartNpc(TORRANT);
		addTalkId(TORRANT);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		
		QuestState qs = getQuestState(player, false);
		if (qs != null)
		{
			qs.exitQuest(true);
		}
		
		return player.getLevel() >= MIN_LEVEL ? "32016-01.html" : "32016-02.html";
	}
}
