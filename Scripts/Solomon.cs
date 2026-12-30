#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Solomon : NpcScript
{
	
	private const int SOLOMON = 32355;
	
	
	public Solomon()
	{
		addGreetingId(SOLOMON);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (Scene.Hellbound.getLevel() == 5)
		{
			return "32355-01.htm";
		}
		else if (Scene.Hellbound.getLevel() > 5)
		{
			return "32355-01a.htm";
		}
		
		return base.onTalk(npc, player);
	}
}
