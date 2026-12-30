#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class DwarfWarehouseChange2 : NpcScript
{
	
	private static int[] NPCS =
	{
		30511, 
		30676, 
		30685, 
		30845, 
		30894, 
		31269, 
		31314, 
		31958, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private const int MARK_OF_SEARCHER = 2809; 
	private const int MARK_OF_GUILDSMAN = 3119; 
	private const int MARK_OF_PROSPERITY = 3238; 
	
	
	private const int BOUNTY_HUNTER = 55;
	
	
	private DwarfWarehouseChange2()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30511-03.htm": 
			case "30511-04.htm": 
			case "30511-05.htm": 
			{
				htmltext = evt;
				break;
			}
			case "55":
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
			htmltext = "30511-08.htm"; 
		}
		else if ((classId == BOUNTY_HUNTER) && (player.getPlayerClass() == PlayerClass.SCAVENGER))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_GUILDSMAN, MARK_OF_PROSPERITY, MARK_OF_SEARCHER))
				{
					htmltext = "30511-09.htm"; 
				}
				else
				{
					htmltext = "30511-10.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_GUILDSMAN, MARK_OF_PROSPERITY, MARK_OF_SEARCHER))
			{
				takeItems(player, -1, MARK_OF_GUILDSMAN, MARK_OF_PROSPERITY, MARK_OF_SEARCHER);
				player.setPlayerClass(BOUNTY_HUNTER);
				player.setBaseClass(BOUNTY_HUNTER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30511-11.htm"; 
			}
			else
			{
				htmltext = "30511-12.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("FOURTH_CLASS_GROUP") && player.isInCategory("BOUNTY_HUNTER_GROUP"))
		{
			htmltext = "30511-01.htm"; 
		}
		else if (player.isInCategory("BOUNTY_HUNTER_GROUP"))
		{
			PlayerClass playerClass = player.getPlayerClass();
			if ((playerClass == PlayerClass.SCAVENGER) || (playerClass == PlayerClass.BOUNTY_HUNTER))
			{
				htmltext = "30511-02.htm"; 
			}
			else
			{
				htmltext = "30511-06.htm"; 
			}
		}
		else
		{
			htmltext = "30511-07.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
