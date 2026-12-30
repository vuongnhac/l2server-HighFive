#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ElfHumanWizardChange1 : NpcScript
{
	
	private static int[] NPCS =
	{
		30037, 
		30070, 
		30289, 
		32095, 
		32098, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE = 8869;
	private const int MARK_OF_FAITH = 1201;
	private const int ETERNITY_DIAMOND = 1230;
	private const int LEAF_OF_ORACLE = 1235;
	private const int BEAD_OF_SEASON = 1292;
	
	
	private const int WIZARD = 11;
	private const int CLERIC = 15;
	private const int ELVEN_WIZARD = 26;
	private const int ORACLE = 29;
	
	
	private ElfHumanWizardChange1()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30037-01.htm": 
			case "30037-02.htm": 
			case "30037-03.htm": 
			case "30037-04.htm": 
			case "30037-05.htm": 
			case "30037-06.htm": 
			case "30037-07.htm": 
			case "30037-08.htm": 
			case "30037-09.htm": 
			case "30037-10.htm": 
			case "30037-11.htm": 
			case "30037-12.htm": 
			case "30037-13.htm": 
			case "30037-14.htm": 
			case "30070-01.htm": 
			case "30070-02.htm": 
			case "30070-03.htm": 
			case "30070-04.htm": 
			case "30070-05.htm": 
			case "30070-06.htm": 
			case "30070-07.htm": 
			case "30070-08.htm": 
			case "30070-09.htm": 
			case "30070-10.htm": 
			case "30070-11.htm": 
			case "30070-12.htm": 
			case "30070-13.htm": 
			case "30070-14.htm": 
			case "30289-01.htm": 
			case "30289-02.htm": 
			case "30289-03.htm": 
			case "30289-04.htm": 
			case "30289-05.htm": 
			case "30289-06.htm": 
			case "30289-07.htm": 
			case "30289-08.htm": 
			case "30289-09.htm": 
			case "30289-10.htm": 
			case "30289-11.htm": 
			case "30289-12.htm": 
			case "30289-13.htm": 
			case "30289-14.htm": 
			case "32095-01.htm": 
			case "32095-02.htm": 
			case "32095-03.htm": 
			case "32095-04.htm": 
			case "32095-05.htm": 
			case "32095-06.htm": 
			case "32095-07.htm": 
			case "32095-08.htm": 
			case "32095-09.htm": 
			case "32095-10.htm": 
			case "32095-11.htm": 
			case "32095-12.htm": 
			case "32095-13.htm": 
			case "32095-14.htm": 
			case "32098-01.htm": 
			case "32098-02.htm": 
			case "32098-03.htm": 
			case "32098-04.htm": 
			case "32098-05.htm": 
			case "32098-06.htm": 
			case "32098-07.htm": 
			case "32098-08.htm": 
			case "32098-09.htm": 
			case "32098-10.htm": 
			case "32098-11.htm": 
			case "32098-12.htm": 
			case "32098-13.htm": 
			case "32098-14.htm": 
			{
				htmltext = evt;
				break;
			}
			case "11":
			case "15":
			case "26":
			case "29":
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
			htmltext = npc.getId() + "-16.htm"; 
		}
		else if (player.isInCategory("THIRD_CLASS_GROUP"))
		{
			htmltext = npc.getId() + "-17.htm"; 
		}
		else if (player.isInCategory("FOURTH_CLASS_GROUP"))
		{
			htmltext = "30037-34.htm"; 
		}
		else if ((classId == WIZARD) && (player.getPlayerClass() == PlayerClass.MAGE))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, BEAD_OF_SEASON))
				{
					htmltext = npc.getId() + "-18.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-19.htm"; 
				}
			}
			else if (hasQuestItems(player, BEAD_OF_SEASON))
			{
				takeItems(player, BEAD_OF_SEASON, -1);
				player.setPlayerClass(WIZARD);
				player.setBaseClass(WIZARD);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-20.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-21.htm"; 
			}
		}
		else if ((classId == CLERIC) && (player.getPlayerClass() == PlayerClass.MAGE))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, MARK_OF_FAITH))
				{
					htmltext = npc.getId() + "-22.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-23.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_FAITH))
			{
				takeItems(player, MARK_OF_FAITH, -1);
				player.setPlayerClass(CLERIC);
				player.setBaseClass(CLERIC);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-24.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-25.htm"; 
			}
		}
		else if ((classId == ELVEN_WIZARD) && (player.getPlayerClass() == PlayerClass.ELVEN_MAGE))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, ETERNITY_DIAMOND))
				{
					htmltext = npc.getId() + "-26.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-27.htm"; 
				}
			}
			else if (hasQuestItems(player, ETERNITY_DIAMOND))
			{
				takeItems(player, ETERNITY_DIAMOND, -1);
				player.setPlayerClass(ELVEN_WIZARD);
				player.setBaseClass(ELVEN_WIZARD);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-28.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-29.htm"; 
			}
		}
		else if ((classId == ORACLE) && (player.getPlayerClass() == PlayerClass.ELVEN_MAGE))
		{
			if (player.getLevel() < 20)
			{
				if (hasQuestItems(player, LEAF_OF_ORACLE))
				{
					htmltext = npc.getId() + "-30.htm"; 
				}
				else
				{
					htmltext = npc.getId() + "-31.htm"; 
				}
			}
			else if (hasQuestItems(player, LEAF_OF_ORACLE))
			{
				takeItems(player, LEAF_OF_ORACLE, -1);
				player.setPlayerClass(ORACLE);
				player.setBaseClass(ORACLE);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_D_GRADE, 15);
				htmltext = npc.getId() + "-32.htm"; 
			}
			else
			{
				htmltext = npc.getId() + "-33.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		Race playerRace = player.getRace();
		if (player.isInCategory("MAGE_GROUP") && ((playerRace == Race.HUMAN) || (playerRace == Race.ELF)))
		{
			int npcId = npc.getId();
			if (playerRace == Race.HUMAN)
			{
				htmltext = npcId + "-01.htm"; 
			}
			else
			{
				htmltext = npcId + "-08.htm"; 
			}
		}
		else
		{
			htmltext = npc.getId() + "-15.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
