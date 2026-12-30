#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Kanaf : NpcScript
{
	
	private const int KANAF = 32346;
	
	
	public Kanaf()
	{
		addStartNpc(KANAF);
		addTalkId(KANAF);
		addGreetingId(KANAF);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("info"))
		{
			return "32346-0" + getRandom(1, 3) + ".htm";
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
}
