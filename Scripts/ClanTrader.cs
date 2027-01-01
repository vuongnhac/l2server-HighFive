#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ClanTrader : NpcScript
{
	
	private static readonly int[] CLAN_TRADER =
	{
		32024, 
		32025, 
	};
	
	
	private const int BLOOD_ALLIANCE = 9911; 
	private const int BLOOD_ALLIANCE_COUNT = 1; 
	private const int BLOOD_OATH = 9910; 
	private const int BLOOD_OATH_COUNT = 10; 
	private const int KNIGHTS_EPAULETTE = 9912; 
	private const int KNIGHTS_EPAULETTE_COUNT = 100; 
	
	
	private ClanTrader()
	{
		addStartNpc(CLAN_TRADER);
		addTalkId(CLAN_TRADER);
		addGreetingId(CLAN_TRADER);
	}
	
	
	private string giveReputation(Npc npc, Player player, int count, int itemId, int itemCount)
	{
		if (getQuestItemsCount(player, itemId) >= itemCount)
		{
			takeItems(player, itemId, itemCount);
			player.getClan().addReputationScore(count);
			
			SystemMessage sm = new SystemMessage(SystemMessageId.YOUR_CLAN_HAS_ADDED_1S_POINTS_TO_ITS_CLAN_REPUTATION_SCORE);
			sm.addInt(count);
			player.sendPacket(sm);
			return npc.getId() + "-04.html";
		}
		
		return npc.getId() + "-03.html";
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if(!player.hasAccess(ClanAccess.MEMBER_FAME))return null; string htmltext = null;
		switch (evt)
		{
			case "32024.html":
			case "32024-02.html":
			case "32025.html":
			case "32025-02.html":
			{
				htmltext = evt;
				break;
			}
			case "repinfo":
			{
				int npcId = npc.getId();
				htmltext = (player.getClan().getLevel() > 4) ? npcId + "-02.html" : npcId + "-05.html";
				break;
			}
			case "exchange-ba":
			{
				htmltext = giveReputation(npc, player, HighFiveWorld.FeatureConfig.BLOODALLIANCE_POINTS, BLOOD_ALLIANCE, BLOOD_ALLIANCE_COUNT);
				break;
			}
			case "exchange-bo":
			{
				htmltext = giveReputation(npc, player, HighFiveWorld.FeatureConfig.BLOODOATH_POINTS, BLOOD_OATH, BLOOD_OATH_COUNT);
				break;
			}
			case "exchange-ke":
			{
				htmltext = giveReputation(npc, player, HighFiveWorld.FeatureConfig.KNIGHTSEPAULETTE_POINTS, KNIGHTS_EPAULETTE, KNIGHTS_EPAULETTE_COUNT);
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		if (player.isClanLeader() || player.hasAccess(ClanAccess.MEMBER_FAME))
		{
			return npc.getId() + ".html";
		}
		
		return npc.getId() + "-01.html";
	}
	
	
	
}
