#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DwarfBlacksmithChange1 : NpcScript
{
	
	private static int[] NPCS =
	{
		30499, 
		30504, 
		30595, 
		32093, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE = 8869;
	private const int FINAL_PASS_CERTIFICATE = 1635;
	
	
	private const int ARTISAN = 56;
	
	
	private DwarfBlacksmithChange1()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30499-01.htm": 
			case "30499-02.htm": 
			case "30499-03.htm": 
			case "30499-04.htm": 
			case "30504-01.htm": 
			case "30504-02.htm": 
			case "30504-03.htm": 
			case "30504-04.htm": 
			case "30595-01.htm": 
			case "30595-02.htm": 
			case "30595-03.htm": 
			case "30595-04.htm": 
			case "32093-01.htm": 
			case "32093-02.htm": 
			case "32093-03.htm": 
			case "32093-04.htm": 
			{
				htmltext = evt;
				break;
			}
			case "56":
			{
				htmltext = ClassChangeRequested(player, npc, int.Parse(evt));
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private string ClassChangeRequested(Player player, Npc npc, int classId)
	{
		string htmltext = null;
		if (player.isInCategory("SECOND_CLASS_GROUP"))
		{
			htmltext = npc.getId() + "-06.htm"; 
		}
		else if (player.isInCategory("THIRD_CLASS_GROUP"))
		{
			htmltext = npc.getId() + "-07.htm"; 
		}
		else if (player.isInCategory("FOURTH_CLASS_GROUP"))
		{
			htmltext = "30499-12.htm"; 
		}
		else if ((classId == ARTISAN) && (player.getPlayerClass() == PlayerClass.DWARVEN_FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, FINAL_PASS_CERTIFICATE))
				{
					htmltext = npc.getId() + "-08.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-09.htm"; 
				}
			}
			else if (hasQuestItems(player, FINAL_PASS_CERTIFICATE))
			{
				takeItems(player, FINAL_PASS_CERTIFICATE, -1);
				player.setPlayerClass(ARTISAN);
				player.setBaseClass(ARTISAN);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-10.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-11.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("WARSMITH_GROUP"))
		{
			htmltext = npc.getId() + "-01.htm"; 
		}
		else
		{
			htmltext = npc.getId() + "-05.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
