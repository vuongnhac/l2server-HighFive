#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Jude : NpcScript
{
	
	private const int JUDE = 32356;
	private const int NATIVE_TREASURE = 9684;
	private const int RING_OF_WIND_MASTERY = 9677;
	
	
	public Jude()
	{
		addGreetingId(JUDE);
		addStartNpc(JUDE);
		addTalkId(JUDE);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if ("TreasureSacks".equalsIgnoreCase(evt))
		{
			if ((Scene.Hellbound.getLevel() == 3) && (getQuestItemsCount(player, NATIVE_TREASURE) >= 40))
			{
				takeItems(player, NATIVE_TREASURE, 40);
				giveItems(player, RING_OF_WIND_MASTERY, 1);
				return "32356-02.htm";
			}
			
			return "32356-02a.htm";
		}
		
		return null;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		switch (Scene.Hellbound.getLevel())
		{
			case 0:
			case 1:
			case 2:
			{
				return "32356-01.htm";
			}
			case 3:
			case 4:
			{
				return "32356-01c.htm";
			}
			case 5:
			{
				return "32356-01a.htm";
			}
			default:
			{
				return "32356-01b.htm";
			}
		}
	}
}
