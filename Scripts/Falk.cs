#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Falk : NpcScript
{
	
	private const int FALK = 32297;
	
	
	private const int DARION_BADGE = 9674;
	private const int BASIC_CERT = 9850; 
	private const int STANDART_CERT = 9851; 
	private const int PREMIUM_CERT = 9852; 
	
	
	public Falk()
	{
		addFirstTalkId(FALK);
		addStartNpc(FALK);
		addTalkId(FALK);
	}
	
	
	
	public override string onFirstTalk(Npc npc, Player player)
	{
		if (hasAtLeastOneQuestItem(player, BASIC_CERT, STANDART_CERT, PREMIUM_CERT))
		{
			return "32297-01a.htm";
		}
		
		return "32297-01.htm";
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (hasAtLeastOneQuestItem(player, BASIC_CERT, STANDART_CERT, PREMIUM_CERT))
		{
			return "32297-01a.htm";
		}
		
		return "32297-02.htm";
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (evt.equalsIgnoreCase("badges") && !hasAtLeastOneQuestItem(player, BASIC_CERT, STANDART_CERT, PREMIUM_CERT))
		{
			if (getQuestItemsCount(player, DARION_BADGE) >= 20)
			{
				takeItems(player, DARION_BADGE, 20);
				giveItems(player, BASIC_CERT, 1);
				return "32297-02a.htm";
			}
			
			return "32297-02b.htm";
		}
		
		return null;
	}
}
