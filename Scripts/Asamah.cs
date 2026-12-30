#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Asamah : NpcScript
{
	
	private const int ASAMAH = 32115;
	
	
	public Asamah()
	{
		addGreetingId(ASAMAH);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		if (evt.Equals("32115-03.htm") || evt.Equals("32115-04.htm"))
		{
			htmltext = evt;
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = player.getQuestState("Q00111_ElrokianHuntersProof");
		return ((qs != null) && (qs.isCompleted())) ? "32115-01.htm" : "32115-02.htm";
	}
	
	
	
}
