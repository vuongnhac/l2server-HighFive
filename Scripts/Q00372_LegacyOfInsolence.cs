#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00372_LegacyOfInsolence : Quest
{
	
	private const int TRADER_HOLLY = 30839;
	private const int WAREHOUSE_KEEPER_WALDERAL = 30844;
	private const int MAGISTER_DESMOND = 30855;
	private const int ANTIQUE_DEALER_PATRIN = 30929;
	private const int CLAUDIA_ATHEBALDT = 31001;
	
	
	private const int ANCIENT_RED_PAPYRUS = 5966;
	private const int ANCIENT_BLUE_PAPYRUS = 5967;
	private const int ANCIENT_BLACK_PAPYRUS = 5968;
	private const int ANCIENT_WHITE_PAPYRUS = 5969;
	private const int REVELATION_OF_THE_SEALS_CHAPTER_OF_AVARICE = 5972;
	private const int REVELATION_OF_THE_SEALS_CHAPTER_OF_GNOSIS = 5973;
	private const int REVELATION_OF_THE_SEALS_CHAPTER_OF_STRIFE = 5974;
	private const int REVELATION_OF_THE_SEALS_CHAPTER_OF_VENGEANCE = 5975;
	private const int REVELATION_OF_THE_SEALS_CHAPTER_OF_AWEKENING = 5976;
	private const int REVELATION_OF_THE_SEALS_CHAPTER_OF_CALAMITY = 5977;
	private const int REVELATION_OF_THE_SEALS_CHAPTER_OF_DESCENT = 5978;
	private const int ANCIENT_EPIC_CHAPTER_1 = 5979;
	private const int ANCIENT_EPIC_CHAPTER_2 = 5980;
	private const int ANCIENT_EPIC_CHAPTER_3 = 5981;
	private const int ANCIENT_EPIC_CHAPTER_4 = 5982;
	private const int ANCIENT_EPIC_CHAPTER_5 = 5983;
	private const int IMPERIAL_GENEALOGY_1 = 5984;
	private const int IMPERIAL_GENEALOGY_2 = 5985;
	private const int IMPERIAL_GENEALOGY_3 = 5986;
	private const int IMPERIAL_GENEALOGY_4 = 5987;
	private const int IMPERIAL_GENEALOGY_5 = 5988;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR = 5989;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR = 5990;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR = 5991;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR = 5992;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR = 5993;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR = 5994;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR = 5995;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR = 5996;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR = 5997;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR = 5998;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR = 5999;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR = 6000;
	private const int BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR = 6001;
	
	
	private const int RECIPE_SEALED_DARK_CRYSTAL_BOOTS_60 = 5368;
	private const int RECIPE_SEALED_TALLUM_BOOTS_60 = 5370;
	private const int RECIPE_SEALED_BOOTS_OF_NIGHTMARE_60 = 5380;
	private const int RECIPE_SEALED_MAJESTIC_BOOTS_60 = 5382;
	private const int RECIPE_SEALED_DARK_CRYSTAL_GLOVES_60 = 5392;
	private const int RECIPE_SEALED_TALLUM_GLOVES_60 = 5394;
	private const int RECIPE_SEALED_GAUNTLETS_OF_NIGHTMARE_60 = 5404;
	private const int RECIPE_SEALED_MAJESTIC_GAUNTLETS_60 = 5406;
	private const int RECIPE_SEALED_DARK_CRYSTAL_HELMET_60 = 5426;
	private const int RECIPE_SEALED_TALLUM_HELMET_60 = 5428;
	private const int RECIPE_SEALED_HELM_OF_NIGHTMARE_60 = 5430;
	private const int RECIPE_SEALED_MAJESTIC_CIRCLET_60 = 5432;
	private const int SEALED_DARK_CRYSTAL_BOOTS_LINING = 5496;
	private const int SEALED_TALLUM_BOOTS_LINING = 5497;
	private const int SEALED_BOOTS_OF_NIGHTMARE_LINING = 5502;
	private const int SEALED_MAJESTIC_BOOTS_LINING = 5503;
	private const int SEALED_DARK_CRYSTAL_GLOVES_DESIGN = 5508;
	private const int SEALED_TALLUM_GLOVES_DESIGN = 5509;
	private const int SEALED_GAUNTLETS_OF_NIGHTMARE_DESIGN = 5514;
	private const int SEALED_MAJESTIC_GAUNTLETS_DESIGN = 5515;
	private const int SEALED_DARK_CRYSTAL_HELMET_DESIGN = 5525;
	private const int SEALED_TALLUM_HELM_DESIGN = 5526;
	private const int SEALED_HELM_OF_NIGHTMARE_DESIGN = 5527;
	private const int SEALED_MAJESTIC_CIRCLET_DESIGN = 5528;
	
	
	private const int HALLATES_INSPECTOR = 20825;
	private const int PLATINUM_TRIBE_LORD = 20829;
	private static readonly Dictionary<int, ItemChanceHolder> MONSTER_REWARDS = new();
	static Q00372_LegacyOfInsolence()
 {
		MONSTER_REWARDS.Add(20817, new ItemChanceHolder(ANCIENT_RED_PAPYRUS, 302, 1));
		MONSTER_REWARDS.Add(20821, new ItemChanceHolder(ANCIENT_RED_PAPYRUS, 410, 1));
		MONSTER_REWARDS.Add(HALLATES_INSPECTOR, new ItemChanceHolder(ANCIENT_RED_PAPYRUS, 447, 1));
		MONSTER_REWARDS.Add(PLATINUM_TRIBE_LORD, new ItemChanceHolder(ANCIENT_BLUE_PAPYRUS, 451, 1));
		MONSTER_REWARDS.Add(21063, new ItemChanceHolder(ANCIENT_WHITE_PAPYRUS, 290, 1));
		MONSTER_REWARDS.Add(21069, new ItemChanceHolder(ANCIENT_BLACK_PAPYRUS, 280, 1));
	}
	
	
	private const int MIN_LEVEL = 59;
	
	public Q00372_LegacyOfInsolence()
	{
		Id=372;
		addStartNpc(WAREHOUSE_KEEPER_WALDERAL);
		addTalkId(WAREHOUSE_KEEPER_WALDERAL, TRADER_HOLLY, MAGISTER_DESMOND, ANTIQUE_DEALER_PATRIN, CLAUDIA_ATHEBALDT);
		addKillId(MONSTER_REWARDS.Keys.ToArray());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		int chance = getRandom(100);
		
		string htmltext = null;
		switch (evt)
		{
			case "whouse_keeper_walderal_q0372_04.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "whouse_keeper_walderal_q0372_07.html":
			{
				if (hasQuestItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR))
				{
					htmltext = evt;
				}
				else
				{
					htmltext = "whouse_keeper_walderal_q0372_06.html";
				}
				break;
			}
			case "whouse_keeper_walderal_q0372_09.html":
			{
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "whouse_keeper_walderal_q0372_07a.html":
			{
				if (hasQuestItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR))
				{
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR, 1);
					if (chance < 10)
					{
						giveItems(player, SEALED_DARK_CRYSTAL_BOOTS_LINING, 1);
					}
					else if (chance < 20)
					{
						giveItems(player, SEALED_DARK_CRYSTAL_GLOVES_DESIGN, 1);
					}
					else if (chance < 30)
					{
						giveItems(player, SEALED_DARK_CRYSTAL_HELMET_DESIGN, 1);
					}
					else if (chance < 40)
					{
						giveItems(player, SEALED_DARK_CRYSTAL_BOOTS_LINING, 1);
						giveItems(player, SEALED_DARK_CRYSTAL_GLOVES_DESIGN, 1);
						giveItems(player, SEALED_DARK_CRYSTAL_HELMET_DESIGN, 1);
					}
					else if (chance < 51)
					{
						giveItems(player, RECIPE_SEALED_DARK_CRYSTAL_BOOTS_60, 1);
					}
					else if (chance < 62)
					{
						giveItems(player, RECIPE_SEALED_DARK_CRYSTAL_GLOVES_60, 1);
					}
					else if (chance < 79)
					{
						giveItems(player, RECIPE_SEALED_DARK_CRYSTAL_HELMET_60, 1);
					}
					else if (chance < 100)
					{
						giveItems(player, RECIPE_SEALED_DARK_CRYSTAL_BOOTS_60, 1);
						giveItems(player, RECIPE_SEALED_DARK_CRYSTAL_GLOVES_60, 1);
						giveItems(player, RECIPE_SEALED_DARK_CRYSTAL_HELMET_60, 1);
					}
					
					htmltext = evt;
				}
				else
				{
					htmltext = "whouse_keeper_walderal_q0372_07e.html";
				}
				break;
			}
			case "whouse_keeper_walderal_q0372_07b.html":
			{
				if (hasQuestItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR))
				{
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR, 1);
					if (chance < 10)
					{
						giveItems(player, SEALED_TALLUM_BOOTS_LINING, 1);
					}
					else if (chance < 20)
					{
						giveItems(player, SEALED_TALLUM_GLOVES_DESIGN, 1);
					}
					else if (chance < 30)
					{
						giveItems(player, SEALED_TALLUM_HELM_DESIGN, 1);
					}
					else if (chance < 40)
					{
						giveItems(player, SEALED_TALLUM_BOOTS_LINING, 1);
						giveItems(player, SEALED_TALLUM_GLOVES_DESIGN, 1);
						giveItems(player, SEALED_TALLUM_HELM_DESIGN, 1);
					}
					else if (chance < 51)
					{
						giveItems(player, RECIPE_SEALED_TALLUM_BOOTS_60, 1);
					}
					else if (chance < 62)
					{
						giveItems(player, RECIPE_SEALED_TALLUM_GLOVES_60, 1);
					}
					else if (chance < 79)
					{
						giveItems(player, RECIPE_SEALED_TALLUM_HELMET_60, 1);
					}
					else if (chance < 100)
					{
						giveItems(player, RECIPE_SEALED_TALLUM_BOOTS_60, 1);
						giveItems(player, RECIPE_SEALED_TALLUM_GLOVES_60, 1);
						giveItems(player, RECIPE_SEALED_TALLUM_HELMET_60, 1);
					}
					
					htmltext = evt;
				}
				else
				{
					htmltext = "whouse_keeper_walderal_q0372_07e.html";
				}
				break;
			}
			case "whouse_keeper_walderal_q0372_07c.html":
			{
				if (hasQuestItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR))
				{
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR, 1);
					if (chance < 17)
					{
						giveItems(player, SEALED_BOOTS_OF_NIGHTMARE_LINING, 1);
					}
					else if (chance < 34)
					{
						giveItems(player, SEALED_GAUNTLETS_OF_NIGHTMARE_DESIGN, 1);
					}
					else if (chance < 49)
					{
						giveItems(player, SEALED_HELM_OF_NIGHTMARE_DESIGN, 1);
					}
					else if (chance < 58)
					{
						giveItems(player, SEALED_BOOTS_OF_NIGHTMARE_LINING, 1);
						giveItems(player, SEALED_GAUNTLETS_OF_NIGHTMARE_DESIGN, 1);
						giveItems(player, SEALED_HELM_OF_NIGHTMARE_DESIGN, 1);
					}
					else if (chance < 70)
					{
						giveItems(player, RECIPE_SEALED_BOOTS_OF_NIGHTMARE_60, 1);
					}
					else if (chance < 82)
					{
						giveItems(player, RECIPE_SEALED_GAUNTLETS_OF_NIGHTMARE_60, 1);
					}
					else if (chance < 92)
					{
						giveItems(player, RECIPE_SEALED_HELM_OF_NIGHTMARE_60, 1);
					}
					else if (chance < 100)
					{
						giveItems(player, RECIPE_SEALED_BOOTS_OF_NIGHTMARE_60, 1);
						giveItems(player, RECIPE_SEALED_GAUNTLETS_OF_NIGHTMARE_60, 1);
						giveItems(player, RECIPE_SEALED_HELM_OF_NIGHTMARE_60, 1);
					}
					
					htmltext = evt;
				}
				else
				{
					htmltext = "whouse_keeper_walderal_q0372_07e.html";
				}
				break;
			}
			case "whouse_keeper_walderal_q0372_07d.html":
			{
				if (hasQuestItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 
					BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR))
				{
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_1ST_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_2ND_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_3RD_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_4TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_5TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_6TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_7TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_8TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_9TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_10TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_11TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_12TH_FLOOR, 1);
					takeItems(player, BLUEPRINT_TOWER_OF_INSOLENCE_13TH_FLOOR, 1);
					if (chance < 17)
					{
						giveItems(player, SEALED_MAJESTIC_BOOTS_LINING, 1);
					}
					else if (chance < 34)
					{
						giveItems(player, SEALED_MAJESTIC_GAUNTLETS_DESIGN, 1);
					}
					else if (chance < 49)
					{
						giveItems(player, SEALED_MAJESTIC_CIRCLET_DESIGN, 1);
					}
					else if (chance < 58)
					{
						giveItems(player, SEALED_MAJESTIC_BOOTS_LINING, 1);
						giveItems(player, SEALED_MAJESTIC_GAUNTLETS_DESIGN, 1);
						giveItems(player, SEALED_MAJESTIC_CIRCLET_DESIGN, 1);
					}
					else if (chance < 70)
					{
						giveItems(player, RECIPE_SEALED_MAJESTIC_BOOTS_60, 1);
					}
					else if (chance < 82)
					{
						giveItems(player, RECIPE_SEALED_MAJESTIC_GAUNTLETS_60, 1);
					}
					else if (chance < 92)
					{
						giveItems(player, RECIPE_SEALED_MAJESTIC_CIRCLET_60, 1);
					}
					else if (chance < 100)
					{
						giveItems(player, RECIPE_SEALED_MAJESTIC_BOOTS_60, 1);
						giveItems(player, RECIPE_SEALED_MAJESTIC_GAUNTLETS_60, 1);
						giveItems(player, RECIPE_SEALED_MAJESTIC_CIRCLET_60, 1);
					}
					
					htmltext = evt;
				}
				else
				{
					htmltext = "whouse_keeper_walderal_q0372_07e.html";
				}
				break;
			}
			case "whouse_keeper_walderal_q0372_05b.html":
			{
				qs.setCond(2);
				htmltext = evt;
				break;
			}
			case "whouse_keeper_walderal_q0372_03.htm":
			case "whouse_keeper_walderal_q0372_05.html":
			case "whouse_keeper_walderal_q0372_05a.html":
			case "whouse_keeper_walderal_q0372_08.html":
			case "whouse_keeper_walderal_q0372_11.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int chance = getRandom(100);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (npc.getId() == WAREHOUSE_KEEPER_WALDERAL)
			{
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "whouse_keeper_walderal_q0372_01.htm";
				}
				else
				{
					htmltext = "whouse_keeper_walderal_q0372_02.htm";
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case WAREHOUSE_KEEPER_WALDERAL:
				{
					htmltext = "whouse_keeper_walderal_q0372_05.html";
					break;
				}
				case TRADER_HOLLY:
				{
					if (hasQuestItems(player, IMPERIAL_GENEALOGY_1, IMPERIAL_GENEALOGY_2, IMPERIAL_GENEALOGY_3, IMPERIAL_GENEALOGY_4, IMPERIAL_GENEALOGY_5))
					{
						takeItems(player, IMPERIAL_GENEALOGY_1, 1);
						takeItems(player, IMPERIAL_GENEALOGY_2, 1);
						takeItems(player, IMPERIAL_GENEALOGY_3, 1);
						takeItems(player, IMPERIAL_GENEALOGY_4, 1);
						takeItems(player, IMPERIAL_GENEALOGY_5, 1);
						if (chance < 30)
						{
							giveItems(player, SEALED_DARK_CRYSTAL_BOOTS_LINING, 1);
						}
						else if (chance < 60)
						{
							giveItems(player, SEALED_DARK_CRYSTAL_GLOVES_DESIGN, 1);
						}
						else if (chance < 80)
						{
							giveItems(player, SEALED_DARK_CRYSTAL_HELMET_DESIGN, 1);
						}
						else if (chance < 90)
						{
							giveItems(player, SEALED_DARK_CRYSTAL_BOOTS_LINING, 1);
							giveItems(player, SEALED_DARK_CRYSTAL_GLOVES_DESIGN, 1);
							giveItems(player, SEALED_DARK_CRYSTAL_HELMET_DESIGN, 1);
						}
						else if (chance < 100)
						{
							giveAdena(player, 4000, true);
						}
						
						htmltext = "trader_holly_q0372_02.html";
					}
					else
					{
						htmltext = "trader_holly_q0372_01.html";
					}
					break;
				}
				case MAGISTER_DESMOND:
				{
					if (hasQuestItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_AVARICE, REVELATION_OF_THE_SEALS_CHAPTER_OF_GNOSIS, REVELATION_OF_THE_SEALS_CHAPTER_OF_STRIFE, 
						REVELATION_OF_THE_SEALS_CHAPTER_OF_VENGEANCE, REVELATION_OF_THE_SEALS_CHAPTER_OF_AWEKENING, REVELATION_OF_THE_SEALS_CHAPTER_OF_CALAMITY, 
						REVELATION_OF_THE_SEALS_CHAPTER_OF_DESCENT))
					{
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_AVARICE, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_GNOSIS, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_STRIFE, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_VENGEANCE, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_AWEKENING, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_CALAMITY, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_DESCENT, 1);
						if (chance < 31)
						{
							giveItems(player, SEALED_MAJESTIC_BOOTS_LINING, 1);
						}
						else if (chance < 62)
						{
							giveItems(player, SEALED_MAJESTIC_GAUNTLETS_DESIGN, 1);
						}
						else if (chance < 75)
						{
							giveItems(player, SEALED_MAJESTIC_CIRCLET_DESIGN, 1);
						}
						else if (chance < 83)
						{
							giveItems(player, SEALED_MAJESTIC_BOOTS_LINING, 1);
							giveItems(player, SEALED_MAJESTIC_GAUNTLETS_DESIGN, 1);
							giveItems(player, SEALED_MAJESTIC_CIRCLET_DESIGN, 1);
						}
						else if (chance < 100)
						{
							giveAdena(player, 4000, true);
						}
						
						htmltext = "magister_desmond_q0372_02.html";
					}
					else
					{
						htmltext = "magister_desmond_q0372_01.html";
					}
					break;
				}
				case ANTIQUE_DEALER_PATRIN:
				{
					if (hasQuestItems(player, ANCIENT_EPIC_CHAPTER_1, ANCIENT_EPIC_CHAPTER_2, ANCIENT_EPIC_CHAPTER_3, ANCIENT_EPIC_CHAPTER_4, ANCIENT_EPIC_CHAPTER_5))
					{
						takeItems(player, ANCIENT_EPIC_CHAPTER_1, 1);
						takeItems(player, ANCIENT_EPIC_CHAPTER_2, 1);
						takeItems(player, ANCIENT_EPIC_CHAPTER_3, 1);
						takeItems(player, ANCIENT_EPIC_CHAPTER_4, 1);
						takeItems(player, ANCIENT_EPIC_CHAPTER_5, 1);
						if (chance < 30)
						{
							giveItems(player, SEALED_TALLUM_BOOTS_LINING, 1);
						}
						else if (chance < 60)
						{
							giveItems(player, SEALED_TALLUM_GLOVES_DESIGN, 1);
						}
						else if (chance < 80)
						{
							giveItems(player, SEALED_TALLUM_HELM_DESIGN, 1);
						}
						else if (chance < 90)
						{
							giveItems(player, SEALED_TALLUM_BOOTS_LINING, 1);
							giveItems(player, SEALED_TALLUM_GLOVES_DESIGN, 1);
							giveItems(player, SEALED_TALLUM_HELM_DESIGN, 1);
						}
						else if (chance < 100)
						{
							giveAdena(player, 4000, true);
						}
						
						htmltext = "patrin_q0372_02.html";
					}
					else
					{
						htmltext = "patrin_q0372_02.html";
					}
					break;
				}
				case CLAUDIA_ATHEBALDT:
				{
					if (hasQuestItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_AVARICE, REVELATION_OF_THE_SEALS_CHAPTER_OF_GNOSIS, REVELATION_OF_THE_SEALS_CHAPTER_OF_STRIFE, 
						REVELATION_OF_THE_SEALS_CHAPTER_OF_VENGEANCE, REVELATION_OF_THE_SEALS_CHAPTER_OF_AWEKENING, REVELATION_OF_THE_SEALS_CHAPTER_OF_CALAMITY, 
						REVELATION_OF_THE_SEALS_CHAPTER_OF_DESCENT))
					{
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_AVARICE, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_GNOSIS, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_STRIFE, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_VENGEANCE, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_AWEKENING, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_CALAMITY, 1);
						takeItems(player, REVELATION_OF_THE_SEALS_CHAPTER_OF_DESCENT, 1);
						if (chance < 31)
						{
							giveItems(player, SEALED_BOOTS_OF_NIGHTMARE_LINING, 1);
						}
						else if (chance < 62)
						{
							giveItems(player, SEALED_GAUNTLETS_OF_NIGHTMARE_DESIGN, 1);
						}
						else if (chance < 75)
						{
							giveItems(player, SEALED_HELM_OF_NIGHTMARE_DESIGN, 1);
						}
						else if (chance < 83)
						{
							giveItems(player, SEALED_BOOTS_OF_NIGHTMARE_LINING, 1);
							giveItems(player, SEALED_GAUNTLETS_OF_NIGHTMARE_DESIGN, 1);
							giveItems(player, SEALED_HELM_OF_NIGHTMARE_DESIGN, 1);
						}
						else if (chance < 100)
						{
							giveAdena(player, 4000, true);
						}
						
						htmltext = "claudia_a_q0372_02.html";
					}
					else
					{
						htmltext = "claudia_a_q0372_01.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int npcId = npc.getId();
		ItemChanceHolder item = MONSTER_REWARDS[npcId];
		if ((npcId == HALLATES_INSPECTOR) || (npcId == PLATINUM_TRIBE_LORD))
		{
			if (getRandom(1000) < item.getChance())
			{
				QuestState qs = getQuestState(killer, false);
				if ((qs != null) && qs.isStarted())
				{
					giveItems(qs.getPlayer(), item.getId(), item.getCount());
					qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
				}
			}
			return;
		}
		
		if (LocationUtil.checkIfInRange(1500, npc, killer, true) && (getRandom(1000) < item.getChance()))
		{
			Player rewardedPlayer = null;
			if (!killer.isInParty())
			{
				QuestState qs = getQuestState(killer, false);
				if ((qs != null) && qs.isStarted())
				{
					rewardedPlayer = killer;
				}
			}
			else
			{
				int chance = 0;
				foreach (Player partyMember in killer.getParty().getMembers())
				{
					QuestState partyMemberQuestState = getQuestState(partyMember, false);
					if ((partyMemberQuestState != null) && partyMemberQuestState.isStarted())
					{
						int chance2 = getRandom(1000);
						if (chance < chance2)
						{
							chance = chance2;
							rewardedPlayer = partyMember;
						}
					}
				}
			}
			
			if ((rewardedPlayer != null) && LocationUtil.checkIfInRange(1500, npc, rewardedPlayer, true))
			{
				giveItems(rewardedPlayer, item.getId(), item.getCount());
				rewardedPlayer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
			}
		}
	}
}
