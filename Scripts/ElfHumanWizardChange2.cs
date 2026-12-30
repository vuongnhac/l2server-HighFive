#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class ElfHumanWizardChange2 : NpcScript
{
	
	private static int[] NPCS =
	{
		30115, 
		30174, 
		30176, 
		30694, 
		30854, 
		31331, 
		31755, 
		31996, 
	};
	
	
	private const int SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE = 8870;
	private const int MARK_OF_SCHOLAR = 2674; 
	private const int MARK_OF_TRUST = 2734; 
	private const int MARK_OF_MAGUS = 2840; 
	private const int MARK_OF_WITCHCRAFT = 3307; 
	private const int MARK_OF_SUMMONER = 3336; 
	private const int MARK_OF_LIFE = 3140; 
	
	private const int SORCERER = 12;
	private const int NECROMANCER = 13;
	private const int WARLOCK = 14;
	private const int SPELLSINGER = 27;
	private const int ELEMENTAL_SUMMONER = 28;
	
	
	private ElfHumanWizardChange2()
	{
		addStartNpc(NPCS);
		addTalkId(NPCS);
	}
	
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		string htmltext = null;
		switch (evt)
		{
			case "30115-02.htm": 
			case "30115-03.htm": 
			case "30115-04.htm": 
			case "30115-05.htm": 
			case "30115-06.htm": 
			case "30115-07.htm": 
			case "30115-08.htm": 
			case "30115-09.htm": 
			case "30115-10.htm": 
			case "30115-11.htm": 
			case "30115-12.htm": 
			case "30115-13.htm": 
			case "30115-14.htm": 
			case "30115-15.htm": 
			case "30115-16.htm": 
			case "30115-17.htm": 
			case "30115-18.htm": 
			{
				htmltext = evt;
				break;
			}
			case "12":
			case "13":
			case "14":
			case "27":
			case "28":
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
			htmltext = "30115-21.htm"; 
		}
		else if ((classId == SORCERER) && (player.getPlayerClass() == PlayerClass.WIZARD))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_MAGUS))
				{
					htmltext = "30115-22.htm"; 
				}
				else
				{
					htmltext = "30115-23.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_MAGUS))
			{
				takeItems(player, -1, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_MAGUS);
				player.setPlayerClass(SORCERER);
				player.setBaseClass(SORCERER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30115-24.htm"; 
			}
			else
			{
				htmltext = "30115-25.htm"; 
			}
		}
		else if ((classId == NECROMANCER) && (player.getPlayerClass() == PlayerClass.WIZARD))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_WITCHCRAFT))
				{
					htmltext = "30115-26.htm"; 
				}
				else
				{
					htmltext = "30115-27.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_WITCHCRAFT))
			{
				takeItems(player, -1, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_WITCHCRAFT);
				player.setPlayerClass(NECROMANCER);
				player.setBaseClass(NECROMANCER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30115-28.htm"; 
			}
			else
			{
				htmltext = "30115-29.htm"; 
			}
		}
		else if ((classId == WARLOCK) && (player.getPlayerClass() == PlayerClass.WIZARD))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_SUMMONER))
				{
					htmltext = "30115-30.htm"; 
				}
				else
				{
					htmltext = "30115-31.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_SUMMONER))
			{
				takeItems(player, -1, MARK_OF_SCHOLAR, MARK_OF_TRUST, MARK_OF_SUMMONER);
				player.setPlayerClass(WARLOCK);
				player.setBaseClass(WARLOCK);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30115-32.htm"; 
			}
			else
			{
				htmltext = "30115-33.htm"; 
			}
		}
		else if ((classId == SPELLSINGER) && (player.getPlayerClass() == PlayerClass.ELVEN_WIZARD))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_LIFE, MARK_OF_MAGUS))
				{
					htmltext = "30115-34.htm"; 
				}
				else
				{
					htmltext = "30115-35.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_LIFE, MARK_OF_MAGUS))
			{
				takeItems(player, -1, MARK_OF_SCHOLAR, MARK_OF_LIFE, MARK_OF_MAGUS);
				player.setPlayerClass(SPELLSINGER);
				player.setBaseClass(SPELLSINGER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30115-36.htm"; 
			}
			else
			{
				htmltext = "30115-37.htm"; 
			}
		}
		else if ((classId == ELEMENTAL_SUMMONER) && (player.getPlayerClass() == PlayerClass.ELVEN_WIZARD))
		{
			if (player.getLevel() < 40)
			{
				if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_LIFE, MARK_OF_SUMMONER))
				{
					htmltext = "30115-38.htm"; 
				}
				else
				{
					htmltext = "30115-39.htm"; 
				}
			}
			else if (hasQuestItems(player, MARK_OF_SCHOLAR, MARK_OF_LIFE, MARK_OF_SUMMONER))
			{
				takeItems(player, -1, MARK_OF_SCHOLAR, MARK_OF_LIFE, MARK_OF_SUMMONER);
				player.setPlayerClass(ELEMENTAL_SUMMONER);
				player.setBaseClass(ELEMENTAL_SUMMONER);
				
				
				
				giveItems(player, SHADOW_ITEM_EXCHANGE_COUPON_C_GRADE, 15);
				htmltext = "30115-40.htm"; 
			}
			else
			{
				htmltext = "30115-41.htm"; 
			}
		}
		
		return htmltext;
	}
	
	
	
	public override string onTalk(Npc npc, Player player)
	{
		string htmltext = null;
		if (player.isInCategory("WIZARD_GROUP") && player.isInCategory("FOURTH_CLASS_GROUP") && (player.isInCategory("HUMAN_MALL_CLASS") || player.isInCategory("ELF_MALL_CLASS")))
		{
			htmltext = "30115-01.htm"; 
		}
		else if (player.isInCategory("WIZARD_GROUP") && (player.isInCategory("HUMAN_MALL_CLASS") || player.isInCategory("ELF_MALL_CLASS")))
		{
			PlayerClass playerClass = player.getPlayerClass();
			switch (playerClass)
			{
				case PlayerClass.WIZARD:
				case PlayerClass.SORCERER:
				case PlayerClass.NECROMANCER:
				case PlayerClass.WARLOCK:
				{
					htmltext = "30115-02.htm"; 
					break;
				}
				case PlayerClass.ELVEN_WIZARD:
				case PlayerClass.SPELLSINGER:
				case PlayerClass.ELEMENTAL_SUMMONER:
				{
					htmltext = "30115-12.htm"; 
					break;
				}
				default:
				{
					htmltext = "30115-19.htm"; 
					break;
				}
			}
		}
		else
		{
			htmltext = "30115-20.htm"; 
		}
		
		return htmltext;
	}
	
	
	
}
