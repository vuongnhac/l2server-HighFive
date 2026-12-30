#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00404_PathOfTheHumanWizard : Quest
{
	
	private const int PARINA = 30391;
	private const int EARTH_SNAKE = 30409;
	private const int WASTELAND_LIZARDMAN = 30410;
	private const int FLAME_SALAMANDER = 30411;
	private const int WIND_SYLPH = 30412;
	private const int WATER_UNDINE = 30413;
	
	
	private const int MAP_OF_LUSTER = 1280;
	private const int KEY_OF_FLAME = 1281;
	private const int FLAME_EARING = 1282;
	private const int BROKEN_BRONZE_MIRROR = 1283;
	private const int WIND_FEATHER = 1284;
	private const int WIND_BANGLE = 1285;
	private const int RAMAS_DIARY = 1286;
	private const int SPARKLE_PEBBLE = 1287;
	private const int WATER_NECKLACE = 1288;
	private const int RUSTY_COIN = 1289;
	private const int RED_SOIL = 1290;
	private const int EARTH_RING = 1291;
	
	
	private const int BEAD_OF_SEASON = 1292;
	
	
	private const int RED_BEAR = 20021;
	private const int RATMAN_WARRIOR = 20359;
	
	
	private const int WATER_SEER = 27030;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00404_PathOfTheHumanWizard()
	{
		Id=404;
		addStartNpc(PARINA);
		addTalkId(PARINA, EARTH_SNAKE, WASTELAND_LIZARDMAN, FLAME_SALAMANDER, WIND_SYLPH, WATER_UNDINE);
		addKillId(RED_BEAR, RATMAN_WARRIOR, WATER_SEER);
		registerQuestItems(MAP_OF_LUSTER, KEY_OF_FLAME, FLAME_EARING, BROKEN_BRONZE_MIRROR, WIND_FEATHER, WIND_BANGLE, RAMAS_DIARY, SPARKLE_PEBBLE, WATER_NECKLACE, RUSTY_COIN, RED_SOIL, EARTH_RING);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "ACCEPT":
			{
				if (player.getPlayerClass() == PlayerClass.MAGE)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, BEAD_OF_SEASON))
						{
							htmltext = "parina_q0404_03.htm";
						}
						else
						{
							qs.startQuest();
							htmltext = "parina_q0404_08.htm";
						}
					}
					else
					{
						htmltext = "parina_q0404_02.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.WIZARD)
				{
					htmltext = "parina_q0404_02a.htm";
				}
				else
				{
					htmltext = "parina_q0404_01.htm";
				}
				break;
			}
			case "Lizardman_of_wasteland_q0404_02.html":
			{
				htmltext = evt;
				break;
			}
			case "lizardman_of_wasteland_q0404_03.html":
			{
				giveItems(player, WIND_FEATHER, 1);
				qs.setCond(6, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated() || qs.isCompleted())
		{
			if (npc.getId() == PARINA)
			{
				htmltext = "parina_q0404_04.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case PARINA:
				{
					if (!hasQuestItems(player, FLAME_EARING, WIND_BANGLE, WATER_NECKLACE, EARTH_RING))
					{
						htmltext = "parina_q0404_05.html";
					}
					else
					{
						giveAdena(player, 163800, true);
						takeItems(player, FLAME_EARING, -1);
						takeItems(player, WIND_BANGLE, -1);
						takeItems(player, WATER_NECKLACE, -1);
						takeItems(player, EARTH_RING, -1);
						if (!hasQuestItems(player, BEAD_OF_SEASON))
						{
							giveItems(player, BEAD_OF_SEASON, 1);
						}
						
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 320534, 23152);
						}
						else if (level == 19)
						{
							addExpAndSp(player, 456128, 29850);
						}
						else
						{
							addExpAndSp(player, 591724, 36548);
						}
						
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "parina_q0404_06.html";
					}
					break;
				}
				case EARTH_SNAKE:
				{
					if (hasQuestItems(player, WATER_NECKLACE) && !hasAtLeastOneQuestItem(player, RUSTY_COIN, EARTH_RING))
					{
						if (!hasQuestItems(player, RUSTY_COIN))
						{
							giveItems(player, RUSTY_COIN, 1);
						}
						
						qs.setCond(11, true);
						htmltext = "earth_snake_q0404_01.html";
					}
					else if (hasQuestItems(player, RUSTY_COIN))
					{
						if (!hasQuestItems(player, RED_SOIL))
						{
							htmltext = "earth_snake_q0404_02.html";
						}
						else
						{
							takeItems(player, RUSTY_COIN, -1);
							takeItems(player, RED_SOIL, -1);
							if (!hasQuestItems(player, EARTH_RING))
							{
								giveItems(player, EARTH_RING, 1);
							}
							
							qs.setCond(13, true);
							htmltext = "earth_snake_q0404_03.html";
						}
					}
					else if (hasQuestItems(player, EARTH_RING))
					{
						htmltext = "earth_snake_q0404_04.html";
					}
					break;
				}
				case WASTELAND_LIZARDMAN:
				{
					if (hasQuestItems(player, BROKEN_BRONZE_MIRROR))
					{
						if (!hasQuestItems(player, WIND_FEATHER))
						{
							htmltext = "lizardman_of_wasteland_q0404_01.html";
						}
						else
						{
							htmltext = "lizardman_of_wasteland_q0404_04.html";
						}
					}
					break;
				}
				case FLAME_SALAMANDER:
				{
					if (!hasAtLeastOneQuestItem(player, MAP_OF_LUSTER, FLAME_EARING))
					{
						if (!hasQuestItems(player, MAP_OF_LUSTER))
						{
							giveItems(player, MAP_OF_LUSTER, 1);
						}
						
						qs.setCond(2, true);
						htmltext = "flame_salamander_q0404_01.html";
					}
					else if (hasQuestItems(player, MAP_OF_LUSTER))
					{
						if (!hasQuestItems(player, KEY_OF_FLAME))
						{
							htmltext = "flame_salamander_q0404_02.html";
						}
						else
						{
							takeItems(player, MAP_OF_LUSTER, -1);
							takeItems(player, KEY_OF_FLAME, -1);
							if (!hasQuestItems(player, FLAME_EARING))
							{
								giveItems(player, FLAME_EARING, 1);
							}
							
							qs.setCond(4, true);
							htmltext = "flame_salamander_q0404_03.html";
						}
					}
					else if (hasQuestItems(player, FLAME_EARING))
					{
						htmltext = "flame_salamander_q0404_04.html";
					}
					break;
				}
				case WIND_SYLPH:
				{
					if (hasQuestItems(player, FLAME_EARING) && !hasAtLeastOneQuestItem(player, BROKEN_BRONZE_MIRROR, WIND_BANGLE))
					{
						if (!hasQuestItems(player, BROKEN_BRONZE_MIRROR))
						{
							giveItems(player, BROKEN_BRONZE_MIRROR, 1);
						}
						
						qs.setCond(5, true);
						htmltext = "wind_sylph_q0404_01.html";
					}
					else if (hasQuestItems(player, BROKEN_BRONZE_MIRROR))
					{
						if (!hasQuestItems(player, WIND_FEATHER))
						{
							htmltext = "wind_sylph_q0404_02.html";
						}
						else
						{
							takeItems(player, BROKEN_BRONZE_MIRROR, -1);
							takeItems(player, WIND_FEATHER, -1);
							if (!hasQuestItems(player, WIND_BANGLE))
							{
								giveItems(player, WIND_BANGLE, 1);
							}
							
							qs.setCond(7, true);
							htmltext = "wind_sylph_q0404_03.html";
						}
					}
					else if (hasQuestItems(player, WIND_BANGLE))
					{
						htmltext = "wind_sylph_q0404_04.html";
					}
					break;
				}
				case WATER_UNDINE:
				{
					if (hasQuestItems(player, WIND_BANGLE) && !hasAtLeastOneQuestItem(player, RAMAS_DIARY, WATER_NECKLACE))
					{
						if (!hasQuestItems(player, RAMAS_DIARY))
						{
							giveItems(player, RAMAS_DIARY, 1);
						}
						
						qs.setCond(8, true);
						htmltext = "water_undine_q0404_01.html";
					}
					else if (hasQuestItems(player, RAMAS_DIARY))
					{
						if (getQuestItemsCount(player, SPARKLE_PEBBLE) < 2)
						{
							htmltext = "water_undine_q0404_02.html";
						}
						else
						{
							takeItems(player, RAMAS_DIARY, -1);
							takeItems(player, SPARKLE_PEBBLE, -1);
							if (!hasQuestItems(player, WATER_NECKLACE))
							{
								giveItems(player, WATER_NECKLACE, 1);
							}
							
							qs.setCond(10, true);
							htmltext = "water_undine_q0404_03.html";
						}
					}
					else if (hasQuestItems(player, WATER_NECKLACE))
					{
						htmltext = "water_undine_q0404_04.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			switch (npc.getId())
			{
				case RED_BEAR:
				{
					if (hasQuestItems(killer, RUSTY_COIN) && !hasQuestItems(killer, RED_SOIL) && (getRandom(100) < 20))
					{
						giveItems(killer, RED_SOIL, 1);
						qs.setCond(12, true);
					}
					break;
				}
				case RATMAN_WARRIOR:
				{
					if (hasQuestItems(killer, MAP_OF_LUSTER) && !hasQuestItems(killer, KEY_OF_FLAME) && (getRandom(100) < 80))
					{
						giveItems(killer, KEY_OF_FLAME, 1);
						qs.setCond(3, true);
					}
					break;
				}
				case WATER_SEER:
				{
					if (hasQuestItems(killer, RAMAS_DIARY) && (getQuestItemsCount(killer, SPARKLE_PEBBLE) < 2) && (getRandom(100) < 80))
					{
						giveItems(killer, SPARKLE_PEBBLE, 1);
						if (getQuestItemsCount(killer, SPARKLE_PEBBLE) >= 2)
						{
							qs.setCond(9, true);
						}
						else
						{
							qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
			}
		}
	}
}
