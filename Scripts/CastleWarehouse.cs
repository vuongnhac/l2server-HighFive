#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class CastleWarehouse : NpcScript
{
	
	private static readonly int[] NPCS =
	{
		35099, 
		35141, 
		35183, 
		35225, 
		35273, 
		35315, 
		35362, 
		35508, 
		35554, 
	};
	
	
	private const int BLOOD_OATH = 9910;
	private const int BLOOD_ALLIANCE = 9911;
	
	
	private CastleWarehouse()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
		addGreetingId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = evt;
		switch (evt)
		{
			case "warehouse-01.html":
			case "warehouse-02.html":
			case "warehouse-03.html":
			{
				break;
			}
			case "warehouse-04.html":
			{
				htmltext = !npc.isMyLord(player) ? "warehouse-no.html" : getHtm(player, "warehouse-04.html").Replace("%blood%", Convert.ToString(player.getClan().getBloodAllianceCount()));
				break;
			}
			case "Receive":
			{
				Clan clan = player.getClan();
				if (!npc.isMyLord(player))
				{
					htmltext = "warehouse-no.html";
				}
				else if (clan.getBloodAllianceCount() == 0)
				{
					htmltext = "warehouse-05.html";
				}
				else
				{
					giveItems(player, BLOOD_ALLIANCE, clan.getBloodAllianceCount());
					clan.resetBloodAllianceCount();
					htmltext = "warehouse-06.html";
				}
				break;
			}
			case "Exchange":
			{
				if (!npc.isMyLord(player))
				{
					htmltext = "warehouse-no.html";
				}
				else if (!hasQuestItems(player, BLOOD_ALLIANCE))
				{
					htmltext = "warehouse-08.html";
				}
				else
				{
					takeItems(player, BLOOD_ALLIANCE, 1);
					giveItems(player, BLOOD_OATH, 30);
					htmltext = "warehouse-07.html";
				}
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		return "warehouse-01.html";
	}
	
	
	
}
