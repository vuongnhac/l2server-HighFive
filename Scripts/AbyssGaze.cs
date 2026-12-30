#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class AbyssGaze : NpcScript
{
	
	private const int ABYSS_GATEKEEPER = 32539;
	
	
	public AbyssGaze()
	{
		addStartNpc(ABYSS_GATEKEEPER);
		addGreetingId(ABYSS_GATEKEEPER);
		addTalkId(ABYSS_GATEKEEPER);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		
		
		if (evt.Equals("request_permission"))
		{
			int currentStage = Scene.Seed.getCurrentStage();
			if ((currentStage == 2) || (currentStage == 5))
			{
				htmltext = "32539-2.htm";
			}
			else if ((currentStage == 3) && Scene.Seed.isSeedOpen())
			{
				htmltext = "32539-3.htm";
			}
			else
			{
				htmltext = "32539-1.htm";
			}
		}
		else if (evt.Equals("enter_seed") && (Scene.Seed.getCurrentStage() == 3))
		{
			return null;
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		
		
		return "32539.htm";
	}
}
