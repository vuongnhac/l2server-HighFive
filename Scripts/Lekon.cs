#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Lekon : NpcScript
{
	
	private const int LEKON = 32557;
	
	
	private const int LICENCE = 13559; 
	private const int STONE = 13277; 
	
	
	private const int MIN_CLAN_LV = 5;
	private const int STONE_COUNT = 10;
	
	
	public Lekon()
	{
		addGreetingId(LEKON);
		addTalkId(LEKON);
		addStartNpc(LEKON);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "32557-01.html":
			{
				htmltext = evt;
				break;
			}
			case "licence":
			{
				Clan clan = player.getClan();
				if ((clan == null) || !player.isClanLeader() || (clan.getLevel() < MIN_CLAN_LV))
				{
					htmltext = "32557-02.html";
				}
				else if (hasAtLeastOneQuestItem(player, LICENCE))
				{
					htmltext = "32557-04.html";
				}
				else if (clan.AirshipLicensed)
				{
					player.sendPacket(SystemMessageId.THE_AIRSHIP_SUMMON_LICENSE_HAS_ALREADY_BEEN_ACQUIRED);
				}
				else if (getQuestItemsCount(player, STONE) >= STONE_COUNT)
				{
					takeItems(player, STONE, STONE_COUNT);
					giveItems(player, LICENCE, 1);
				}
				else
				{
					htmltext = "32557-03.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return npc.getId() + ".html";
	}
}
