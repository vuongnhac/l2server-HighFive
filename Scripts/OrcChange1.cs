#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class OrcChange1 : NpcScript
{
	
	private static int[] NPCS =
	{
		30500, 
		30505, 
		30508, 
		32097, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE = 8869;
	private const int MARK_OF_RAIDER = 1592;
	private const int KHAVATARI_TOTEM = 1615;
	private const int MASK_OF_MEDIUM = 1631;
	
	
	private OrcChange1()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30500-01.htm": 
			case "30500-02.htm": 
			case "30500-03.htm": 
			case "30500-04.htm": 
			case "30500-05.htm": 
			case "30500-06.htm": 
			case "30500-07.htm": 
			case "30500-08.htm": 
			case "30505-01.htm": 
			case "30505-02.htm": 
			case "30505-03.htm": 
			case "30505-04.htm": 
			case "30505-05.htm": 
			case "30505-06.htm": 
			case "30505-07.htm": 
			case "30505-08.htm": 
			case "30508-01.htm": 
			case "30508-02.htm": 
			case "30508-03.htm": 
			case "30508-04.htm": 
			case "30508-05.htm": 
			case "30508-06.htm": 
			case "30508-07.htm": 
			case "30508-08.htm": 
			case "32097-01.htm": 
			case "32097-02.htm": 
			case "32097-03.htm": 
			case "32097-04.htm": 
			case "32097-05.htm": 
			case "32097-06.htm": 
			case "32097-07.htm": 
			case "32097-08.htm": 
			{
				htmltext = evt;
				break;
			}
			case "45":
			case "47":
			case "50":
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
			htmltext = npc.getId() + "-09.htm"; 
		}
		else if (player.isInCategory("THIRD_CLASS_GROUP"))
		{
			htmltext = npc.getId() + "-10.htm"; 
		}
		else if (player.isInCategory("FOURTH_CLASS_GROUP"))
		{
			htmltext = "30500-24.htm"; 
		}
		else if ((classId == PlayerClass.ORC_RAIDER.getId()) && (player.getPlayerClass() == PlayerClass.ORC_FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, MARK_OF_RAIDER))
				{
					htmltext = npc.getId() + "-11.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-12.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_RAIDER))
			{
				takeItems(player, MARK_OF_RAIDER, -1);
				player.setPlayerClass(45);
				player.setBaseClass(45);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-14.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-13.htm"; 
			}
		}
		else if ((classId == PlayerClass.ORC_MONK.getId()) && (player.getPlayerClass() == PlayerClass.ORC_FIGHTER))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, KHAVATARI_TOTEM))
				{
					htmltext = npc.getId() + "-15.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-16.htm"; 
				}
			}
			else if (hasQuestItems(player, KHAVATARI_TOTEM))
			{
				takeItems(player, KHAVATARI_TOTEM, -1);
				player.setPlayerClass(47);
				player.setBaseClass(47);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-18.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-17.htm"; 
			}
		}
		else if ((classId == PlayerClass.ORC_SHAMAN.getId()) && (player.getPlayerClass() == PlayerClass.ORC_MAGE))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, MASK_OF_MEDIUM))
				{
					htmltext = npc.getId() + "-19.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-20.htm"; 
				}
			}
			else if (hasQuestItems(player, MASK_OF_MEDIUM))
			{
				takeItems(player, MASK_OF_MEDIUM, -1);
				player.setPlayerClass(50);
				player.setBaseClass(50);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-22.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-21.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.getRace() == Race.ORC)
		{
			int npcId = npc.getId();
			if (player.isInCategory("FIGHTER_GROUP"))
			{
				htmltext = npcId + "-01.htm"; 
			}
			else if (player.isInCategory("MAGE_GROUP"))
			{
				htmltext = npcId + "-06.htm"; 
			}
		}
		else
		{
			htmltext = npc.getId() + "-23.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
