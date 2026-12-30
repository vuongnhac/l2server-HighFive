#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Budenka : NpcScript
{
	
	private const int BUDENKA = 32294;
	
	
	private const int STANDART_CERT = 9851;
	private const int PREMIUM_CERT = 9852;
	
	
	public Budenka()
	{
		addStartNpc(BUDENKA);
		addGreetingId(BUDENKA);
		addTalkId(BUDENKA);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "Budenka-02.html":
			case "Budenka-03.html":
			case "Budenka-04.html":
			case "Budenka-05.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (hasQuestItems(player, STANDART_CERT, PREMIUM_CERT))
		{
			htmltext = "Budenka-07.html";
		}
		else if (hasQuestItems(player, STANDART_CERT))
		{
			htmltext = "Budenka-06.html";
		}
		else
		{
			htmltext = "Budenka-01.html";
		}
		
		return htmltext;
	}
}
