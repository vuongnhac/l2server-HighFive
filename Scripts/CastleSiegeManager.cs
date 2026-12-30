#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CastleSiegeManager : NpcScript
{
	
	private static readonly int[] SIEGE_MANAGER =
	{
		35104, 
		35146, 
		35188, 
		35232, 
		35278, 
		35320, 
		35367, 
		35513, 
		35559, 
		35639, 
		35420, 
	};
	
	
	private CastleSiegeManager()
	{
		addGreetingId(SIEGE_MANAGER);addTalkId(SIEGE_MANAGER);
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isClanLeader() && (player.getClanId() == npc.getCastle().getOwnerId()))
		{
			if (isInSiege(npc))
			{
				htmltext = "CastleSiegeManager.html";
			}
			else
			{
				htmltext = "CastleSiegeManager-01.html";
			}
		}
		else if (isInSiege(npc))
		{
			htmltext = "CastleSiegeManager-02.html";
		}
		else if (npc.getConquerableHall() != null)
		{
			npc.getConquerableHall()!.showSiegeInfo(player);
		}
		else
		{
			npc.getCastle().showSiegeInfo(player);
		}
		
		return htmltext;
	}
	
	
	private bool isInSiege(Npc npc)
	{
		if ((npc.getConquerableHall() != null) && npc.getConquerableHall()!.isInSiege())
		{
			return true;
		}
		else if (npc.getCastle().getSiege().isInProgress())
		{
			return true;
		}
		
		return false;
	}
	
	
	
}
