#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00222_TestOfTheDuelist : Quest
{
	
	private const int DUELIST_KAIEN = 30623;
	
	
	private const int ORDER_GLUDIO = 2763;
	private const int ORDER_DION = 2764;
	private const int ORDER_GIRAN = 2765;
	private const int ORDER_OREN = 2766;
	private const int ORDER_ADEN = 2767;
	private const int PUNCHERS_SHARD = 2768;
	private const int NOBLE_ANTS_FEELER = 2769;
	private const int DRONES_CHITIN = 2770;
	private const int DEAD_SEEKER_FANG = 2771;
	private const int OVERLORD_NECKLACE = 2772;
	private const int FETTERED_SOULS_CHAIN = 2773;
	private const int CHIEDS_AMULET = 2774;
	private const int ENCHANTED_EYE_MEAT = 2775;
	private const int TAMRIN_ORCS_RING = 2776;
	private const int TAMRIN_ORCS_ARROW = 2777;
	private const int FINAL_ORDER = 2778;
	private const int EXCUROS_SKIN = 2779;
	private const int KRATORS_SHARD = 2780;
	private const int GRANDIS_SKIN = 2781;
	private const int TIMAK_ORCS_BELT = 2782;
	private const int LAKINS_MACE = 2783;
	
	
	private const int MARK_OF_DUELIST = 2762;
	private const int DIMENSIONAL_DIAMOND = 7562;
	
	
	private const int PUNCHER = 20085;
	private const int NOBLE_ANT_LEADER = 20090;
	private const int DEAD_SEEKER = 20202;
	private const int EXCURO = 20214;
	private const int KRATOR = 20217;
	private const int MARSH_STAKATO_DRONE = 20234;
	private const int BREKA_ORC_OVERLORD = 20270;
	private const int FETTERED_SOUL = 20552;
	private const int GRANDIS = 20554;
	private const int ENCHANTED_MONSTEREYE = 20564;
	private const int LETO_LIZARDMAN_OVERLORD = 20582;
	private const int TIMAK_ORC_OVERLORD = 20588;
	private const int TAMLIN_ORC = 20601;
	private const int TAMLIN_ORC_ARCHER = 20602;
	private const int LAKIN = 20604;
	
	
	private const int MIN_LEVEL = 39;
	
	public Q00222_TestOfTheDuelist()
	{
		Id=222;
		addStartNpc(DUELIST_KAIEN);
		addTalkId(DUELIST_KAIEN);
		addKillId(PUNCHER, NOBLE_ANT_LEADER, DEAD_SEEKER, EXCURO, KRATOR, MARSH_STAKATO_DRONE, BREKA_ORC_OVERLORD, FETTERED_SOUL, GRANDIS, ENCHANTED_MONSTEREYE, LETO_LIZARDMAN_OVERLORD, TIMAK_ORC_OVERLORD, TAMLIN_ORC, TAMLIN_ORC_ARCHER, LAKIN);
		registerQuestItems(ORDER_GLUDIO, ORDER_DION, ORDER_GIRAN, ORDER_OREN, ORDER_ADEN, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW, FINAL_ORDER, EXCUROS_SKIN, KRATORS_SHARD, GRANDIS_SKIN, TIMAK_ORCS_BELT, LAKINS_MACE);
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
				if (qs.isCreated())
				{
					qs.startQuest();
					qs.setMemoState(1);
					giveItems(player, ORDER_GLUDIO, 1);
					giveItems(player, ORDER_DION, 1);
					giveItems(player, ORDER_GIRAN, 1);
					giveItems(player, ORDER_OREN, 1);
					giveItems(player, ORDER_ADEN, 1);
					player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
					if (player.getVariables().getInt("2ND_CLASS_DIAMOND_REWARD", 0) == 0)
					{
						if (player.getPlayerClass() == PlayerClass.PALUS_KNIGHT)
						{
							giveItems(player, DIMENSIONAL_DIAMOND, 104);
						}
						else
						{
							giveItems(player, DIMENSIONAL_DIAMOND, 72);
						}
						
						player.getVariables().set("2ND_CLASS_DIAMOND_REWARD", 1);
						htmltext = "30623-07a.htm";
					}
					else
					{
						htmltext = "30623-07.htm";
					}
				}
				break;
			}
			case "30623-04.htm":
			{
				if (player.getRace() != Race.ORC)
				{
					htmltext = evt;
				}
				else
				{
					htmltext = "30623-05.htm";
				}
				break;
			}
			case "30623-06.htm":
			case "30623-07.html":
			case "30623-09.html":
			case "30623-10.html":
			case "30623-11.html":
			case "30623-12.html":
			case "30623-15.html":
			{
				htmltext = evt;
				break;
			}
			case "30623-08.html":
			{
				qs.setCond(2, true);
				htmltext = evt;
				break;
			}
			case "30623-16.html":
			{
				takeItems(player, PUNCHERS_SHARD, -1);
				takeItems(player, NOBLE_ANTS_FEELER, -1);
				takeItems(player, DEAD_SEEKER_FANG, -1);
				takeItems(player, DRONES_CHITIN, -1);
				takeItems(player, OVERLORD_NECKLACE, -1);
				takeItems(player, FETTERED_SOULS_CHAIN, -1);
				takeItems(player, CHIEDS_AMULET, -1);
				takeItems(player, ENCHANTED_EYE_MEAT, -1);
				takeItems(player, TAMRIN_ORCS_RING, -1);
				takeItems(player, TAMRIN_ORCS_ARROW, -1);
				takeItems(player, ORDER_GLUDIO, -1);
				takeItems(player, ORDER_DION, -1);
				takeItems(player, ORDER_GIRAN, -1);
				takeItems(player, ORDER_OREN, -1);
				takeItems(player, ORDER_ADEN, -1);
				giveItems(player, FINAL_ORDER, 1);
				qs.setMemoState(2);
				qs.setCond(4, true);
				htmltext = evt;
				break;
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
				case PUNCHER:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_GLUDIO))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, PUNCHERS_SHARD, 1, 10, 1, true) && (getQuestItemsCount(killer, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case NOBLE_ANT_LEADER:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_GLUDIO))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, NOBLE_ANTS_FEELER, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case DEAD_SEEKER:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_DION))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, DEAD_SEEKER_FANG, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case EXCURO:
				{
					if (qs.isMemoState(2) && hasQuestItems(killer, FINAL_ORDER))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, EXCUROS_SKIN, 1, 3, 1, true) && (getQuestItemsCount(killer, KRATORS_SHARD, LAKINS_MACE, GRANDIS_SKIN, TIMAK_ORCS_BELT) >= 12))
						{
							if (i0 >= 5)
							{
								qs.setCond(5);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case KRATOR:
				{
					if (qs.isMemoState(2) && hasQuestItems(killer, FINAL_ORDER))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, KRATORS_SHARD, 1, 3, 1, true) && (getQuestItemsCount(killer, EXCUROS_SKIN, LAKINS_MACE, GRANDIS_SKIN, TIMAK_ORCS_BELT) >= 12))
						{
							if (i0 >= 5)
							{
								qs.setCond(5);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case MARSH_STAKATO_DRONE:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_DION))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, DRONES_CHITIN, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case BREKA_ORC_OVERLORD:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_GIRAN))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, OVERLORD_NECKLACE, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case FETTERED_SOUL:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_GIRAN))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, FETTERED_SOULS_CHAIN, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case GRANDIS:
				{
					if (qs.isMemoState(2) && hasQuestItems(killer, FINAL_ORDER))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, GRANDIS_SKIN, 1, 3, 1, true) && (getQuestItemsCount(killer, EXCUROS_SKIN, KRATORS_SHARD, LAKINS_MACE, TIMAK_ORCS_BELT) >= 12))
						{
							if (i0 >= 5)
							{
								qs.setCond(5);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case ENCHANTED_MONSTEREYE:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_OREN))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, ENCHANTED_EYE_MEAT, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case LETO_LIZARDMAN_OVERLORD:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_OREN))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, CHIEDS_AMULET, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case TIMAK_ORC_OVERLORD:
				{
					if (qs.isMemoState(2) && hasQuestItems(killer, FINAL_ORDER))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, TIMAK_ORCS_BELT, 1, 3, 1, true) && (getQuestItemsCount(killer, EXCUROS_SKIN, KRATORS_SHARD, LAKINS_MACE, GRANDIS_SKIN) >= 12))
						{
							if (i0 >= 5)
							{
								qs.setCond(5);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case TAMLIN_ORC:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_ADEN))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, TAMRIN_ORCS_RING, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_ARROW) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case TAMLIN_ORC_ARCHER:
				{
					if (qs.isMemoState(1) && hasQuestItems(killer, ORDER_ADEN))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, TAMRIN_ORCS_ARROW, 1, 10, 1, true) && (getQuestItemsCount(killer, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING) >= 90))
						{
							if (i0 >= 9)
							{
								qs.setCond(3);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
				case LAKIN:
				{
					if (qs.isMemoState(2) && hasQuestItems(killer, FINAL_ORDER))
					{
						int i0 = qs.getMemoStateEx(1);
						qs.setMemoStateEx(1, i0 + 1);
						if (giveItemRandomly(killer, npc, LAKINS_MACE, 1, 3, 1, true) && (getQuestItemsCount(killer, EXCUROS_SKIN, KRATORS_SHARD, GRANDIS_SKIN, TIMAK_ORCS_BELT) >= 12))
						{
							if (i0 >= 5)
							{
								qs.setCond(5);
							}
							
							qs.setMemoStateEx(1, 0);
						}
					}
					break;
				}
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if ((player.getPlayerClass() == PlayerClass.WARRIOR) || (player.getPlayerClass() == PlayerClass.ELVEN_KNIGHT) || (player.getPlayerClass() == PlayerClass.PALUS_KNIGHT) || (player.getPlayerClass() == PlayerClass.ORC_MONK))
			{
				if (player.getLevel() >= MIN_LEVEL)
				{
					htmltext = "30623-03.htm";
				}
				else
				{
					htmltext = "30623-01.html";
				}
			}
			else
			{
				htmltext = "30623-02.html";
			}
		}
		else if (qs.isStarted())
		{
			if (hasQuestItems(player, ORDER_GLUDIO, ORDER_DION, ORDER_GIRAN, ORDER_OREN, ORDER_ADEN))
			{
				if (getQuestItemsCount(player, PUNCHERS_SHARD, NOBLE_ANTS_FEELER, DRONES_CHITIN, DEAD_SEEKER_FANG, OVERLORD_NECKLACE, FETTERED_SOULS_CHAIN, CHIEDS_AMULET, ENCHANTED_EYE_MEAT, TAMRIN_ORCS_RING, TAMRIN_ORCS_ARROW) >= 100)
				{
					htmltext = "30623-13.html";
				}
				else
				{
					htmltext = "30623-14.html";
				}
			}
			else if (hasQuestItems(player, FINAL_ORDER))
			{
				if (getQuestItemsCount(player, EXCUROS_SKIN, KRATORS_SHARD, LAKINS_MACE, GRANDIS_SKIN, TIMAK_ORCS_BELT) >= 15)
				{
					giveAdena(player, 161806, true);
					giveItems(player, MARK_OF_DUELIST, 1);
					addExpAndSp(player, 894888, 61408);
					qs.exitQuest(false, true);
					player.sendPacket(new SocialAction(player.getObjectId(), 3));
					htmltext = "30623-18.html";
				}
				else
				{
					htmltext = "30623-17.html";
				}
			}
		}
		else if (qs.isCompleted())
		{
			htmltext = getAlreadyCompletedMsg(player);
		}
		
		return htmltext;
	}
}
