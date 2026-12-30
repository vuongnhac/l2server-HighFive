#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DwarfBlacksmithChange2 : NpcScript
{
	
	private static int[] NPCS =
	{
		30512, 
		30677, 
		30687, 
		30847, 
		30897, 
		31272, 
		31317, 
		31961, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private const int MARK_OF_MAESTRO = 2867; 
	private const int MARK_OF_GUILDSMAN = 3119; 
	private const int MARK_OF_PROSPERITY = 3238; 
	
	
	private const int WARSMITH = 57;
	
	
	private DwarfBlacksmithChange2()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30512-03.htm": 
			case "30512-04.htm": 
			case "30512-05.htm": 
			{
				htmltext = evt;
				break;
			}
			case "57":
			{
				htmltext = ClassChangeRequested(player, int.Parse(evt));
				break;
			}
		}
		
		return htmltext;
	}
	
	
	private string ClassChangeRequested(Player player, int classId)
	{
		string htmltext = null;
		if (player.isInCategory("THIRD_CLASS_GROUP"))
		{
			htmltext = "30512-08.htm"; 
		}
		else if ((classId == WARSMITH) && (player.getPlayerClass() == PlayerClass.ARTISAN))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_GUILDSMAN, MARK_OF_PROSPERITY, MARK_OF_MAESTRO))
				{
					htmltext = "30512-09.htm"; 
				}
				else
				{
					htmltext = "30512-10.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_GUILDSMAN, MARK_OF_PROSPERITY, MARK_OF_MAESTRO))
			{
				takeItems(player, -1, MARK_OF_GUILDSMAN, MARK_OF_PROSPERITY, MARK_OF_MAESTRO);
				player.setPlayerClass(WARSMITH);
				player.setBaseClass(WARSMITH);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30512-11.htm"; 
			}
			else
			{
				htmltext = "30512-12.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("FOURTH_CLASS_GROUP"))
		{
			htmltext = "30512-01.htm"; 
		}
		else if (player.isInCategory("WARSMITH_GROUP"))
		{
			PlayerClass playerClass = player.getPlayerClass();
			if ((playerClass == PlayerClass.ARTISAN) || (playerClass == PlayerClass.WARSMITH))
			{
				htmltext = "30512-02.htm"; 
			}
			else
			{
				htmltext = "30512-06.htm"; 
			}
		}
		else
		{
			htmltext = "30512-07.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
