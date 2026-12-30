#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Rafforty : NpcScript
{
	
	private const int RAFFORTY = 32020;
	
	
	private const int NECKLACE = 16025;
	private const int BLESSED_NECKLACE = 16026;
	private const int BOTTLE = 16027;
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		switch (evt)
		{
			case "32020-01.html":
			{
				if (!hasQuestItems(player, NECKLACE))
				{
					htmltext = "32020-02.html";
				}
				break;
			}
			case "32020-04.html":
			{
				if (!hasQuestItems(player, BOTTLE))
				{
					htmltext = "32020-05.html";
				}
				break;
			}
			case "32020-07.html":
			{
				if (!hasQuestItems(player, BOTTLE, NECKLACE))
				{
					return "32020-08.html";
				}
				
				takeItems(player, NECKLACE, 1);
				takeItems(player, BOTTLE, 1);
				giveItems(player, BLESSED_NECKLACE, 1);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private Rafforty()
	{
		addStartNpc(RAFFORTY);
		addGreetingId(RAFFORTY);
		addTalkId(RAFFORTY);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
	
	
	
}
