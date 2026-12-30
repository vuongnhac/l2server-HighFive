#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class EkimusMouth : NpcScript
{
	
	private const int EKIMUS_MOUTH = 32537;
	
	
	public EkimusMouth()
	{
		addStartNpc(EKIMUS_MOUTH);
		addGreetingId(EKIMUS_MOUTH);
		addTalkId(EKIMUS_MOUTH);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		
		
		if (evt.equalsIgnoreCase("hos_enter"))
		{
			int currentStage = Scene.Seed.getCurrentStage();
			if (currentStage == 1)
			{
				htmltext = "32537-1.htm";
			}
			else if (currentStage == 4)
			{
				htmltext = "32537-2.htm";
			}
		}
		else if (evt.equalsIgnoreCase("hoe_enter"))
		{
			int currentStage = Scene.Seed.getCurrentStage();
			if (currentStage == 1)
			{
				htmltext = "32537-3.htm";
			}
			else if (currentStage == 4)
			{
				htmltext = "32537-4.htm";
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		
		
		return "32537.htm";
	}
}
