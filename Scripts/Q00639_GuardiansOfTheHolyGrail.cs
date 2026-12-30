#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00639_GuardiansOfTheHolyGrail : Quest
{
	
	private const int DOMINIC = 31350;
	
	public Q00639_GuardiansOfTheHolyGrail()
	{
		Id=639;
		addStartNpc(DOMINIC);
		addTalkId(DOMINIC);
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		getQuestState(player, true).exitQuest(true);
		return "31350-01.html";
	}
}
