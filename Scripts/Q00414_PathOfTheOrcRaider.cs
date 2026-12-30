#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00414_PathOfTheOrcRaider : Quest
{
	
	private const int PREFECT_KARUKIA = 30570;
	private const int PREFRCT_KASMAN = 30501;
	private const int PREFRCT_TAZEER = 31978;
	
	
	private const int GREEN_BLOOD = 1578;
	private const int GOBLIN_DWELLING_MAP = 1579;
	private const int KURUKA_RATMAN_TOOTH = 1580;
	private const int BETRAYER_UMBAR_REPORT = 1589;
	private const int BETRAYER_ZAKAN_REPORT = 1590;
	private const int HEAD_OF_BETRAYER = 1591;
	private const int TIMORA_ORC_HEAD = 8544;
	
	
	private const int MARK_OF_RAIDER = 1592;
	
	
	private const int KURUKA_RATMAN_LEADER = 27045;
	private const int UMBAR_ORC = 27054;
	private const int TIMORA_ORC = 27320;
	
	
	private const int GOBLIN_TOMB_RAIDER_LEADER = 20320;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00414_PathOfTheOrcRaider()
	{
		Id=414;
		addStartNpc(PREFECT_KARUKIA);
		addTalkId(PREFECT_KARUKIA, PREFRCT_KASMAN, PREFRCT_TAZEER);
		addKillId(KURUKA_RATMAN_LEADER, UMBAR_ORC, TIMORA_ORC, GOBLIN_TOMB_RAIDER_LEADER);
		addAttackId(KURUKA_RATMAN_LEADER, UMBAR_ORC, GOBLIN_TOMB_RAIDER_LEADER);
		registerQuestItems(GREEN_BLOOD, GOBLIN_DWELLING_MAP, KURUKA_RATMAN_TOOTH, BETRAYER_UMBAR_REPORT, BETRAYER_ZAKAN_REPORT, HEAD_OF_BETRAYER, TIMORA_ORC_HEAD);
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
				if (player.getPlayerClass() == PlayerClass.ORC_FIGHTER)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, MARK_OF_RAIDER))
						{
							htmltext = "prefect_karukia_q0414_04.htm";
						}
						else
						{
							if (!hasQuestItems(player, GOBLIN_DWELLING_MAP))
							{
								giveItems(player, GOBLIN_DWELLING_MAP, 1);
							}
							
							qs.startQuest();
							htmltext = "prefect_karukia_q0414_05.htm";
						}
					}
					else
					{
						htmltext = "prefect_karukia_q0414_02.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.ORC_RAIDER)
				{
					htmltext = "prefect_karukia_q0414_02a.htm";
				}
				else
				{
					htmltext = "prefect_karukia_q0414_03.htm";
				}
				break;
			}
			case "prefect_karukia_q0414_07a.html":
			{
				if (hasQuestItems(player, GOBLIN_DWELLING_MAP) && (getQuestItemsCount(player, KURUKA_RATMAN_TOOTH) >= 10))
				{
					takeItems(player, GOBLIN_DWELLING_MAP, -1);
					takeItems(player, KURUKA_RATMAN_TOOTH, -1);
					giveItems(player, BETRAYER_UMBAR_REPORT, 1);
					giveItems(player, BETRAYER_ZAKAN_REPORT, 1);
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "prefect_karukia_q0414_07b.html":
			{
				if (hasQuestItems(player, GOBLIN_DWELLING_MAP) && (getQuestItemsCount(player, KURUKA_RATMAN_TOOTH) >= 10))
				{
					takeItems(player, GOBLIN_DWELLING_MAP, -1);
					takeItems(player, KURUKA_RATMAN_TOOTH, -1);
					qs.setCond(5, true);
					qs.setMemoState(2);
					htmltext = evt;
				}
				break;
			}
			case "prefect_tazar_q0414_01b.html":
			{
				if (qs.isMemoState(2))
				{
					htmltext = evt;
				}
				break;
			}
			case "prefect_tazar_q0414_02.html":
			{
				if (qs.isMemoState(2))
				{
					qs.setMemoState(3);
					qs.setCond(6, true);
					htmltext = evt;
				}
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
			if (npc.getId() == PREFECT_KARUKIA)
			{
				htmltext = "prefect_karukia_q0414_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case PREFECT_KARUKIA:
				{
					if (hasQuestItems(player, GOBLIN_DWELLING_MAP) && (getQuestItemsCount(player, KURUKA_RATMAN_TOOTH) < 10))
					{
						htmltext = "prefect_karukia_q0414_06.html";
					}
					else if (hasQuestItems(player, GOBLIN_DWELLING_MAP) && (getQuestItemsCount(player, KURUKA_RATMAN_TOOTH) >= 10))
					{
						if (!hasAtLeastOneQuestItem(player, BETRAYER_UMBAR_REPORT, BETRAYER_ZAKAN_REPORT))
						{
							htmltext = "prefect_karukia_q0414_07.html";
						}
					}
					else if (hasQuestItems(player, HEAD_OF_BETRAYER) || hasAtLeastOneQuestItem(player, BETRAYER_UMBAR_REPORT, BETRAYER_ZAKAN_REPORT))
					{
						htmltext = "prefect_karukia_q0414_08.html";
					}
					else if (qs.isMemoState(2))
					{
						htmltext = "prefect_karukia_q0414_07b.html";
					}
					break;
				}
				case PREFRCT_KASMAN:
				{
					if (!hasQuestItems(player, HEAD_OF_BETRAYER) && (getQuestItemsCount(player, BETRAYER_UMBAR_REPORT, BETRAYER_ZAKAN_REPORT) >= 2))
					{
						htmltext = "prefect_kasman_q0414_01.html";
					}
					else if (getQuestItemsCount(player, HEAD_OF_BETRAYER) >= 1)
					{
						htmltext = "prefect_kasman_q0414_02.html";
					}
					else if (getQuestItemsCount(player, HEAD_OF_BETRAYER) >= 2)
					{
						giveAdena(player, 163800, true);
						giveItems(player, MARK_OF_RAIDER, 1);
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 320534, 21312);
						}
						else if (level == 19)
						{
							addExpAndSp(player, 456128, 28010);
						}
						else
						{
							addExpAndSp(player, 591724, 34708);
						}
						
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "prefect_kasman_q0414_03.html";
					}
					break;
				}
				case PREFRCT_TAZEER:
				{
					if (qs.isMemoState(2))
					{
						htmltext = "prefect_tazar_q0414_01.html";
					}
					else if (qs.isMemoState(3))
					{
						if (!hasQuestItems(player, TIMORA_ORC_HEAD))
						{
							htmltext = "prefect_tazar_q0414_03.html";
						}
						else
						{
							giveAdena(player, 81900, true);
							giveItems(player, MARK_OF_RAIDER, 1);
							int level = player.getLevel();
							if (level >= 20)
							{
								addExpAndSp(player, 160267, 10656);
							}
							else if (level == 19)
							{
								addExpAndSp(player, 228064, 14005);
							}
							else
							{
								addExpAndSp(player, 295862, 17354);
							}
							
							qs.exitQuest(false, true);
							player.sendPacket(new SocialAction(player.getObjectId(), 3));
							htmltext = "prefect_tazar_q0414_05.html";
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		
		if (getQuestState(attacker, false) == null)
		{
			return;
		}
		
		switch (npc.getScriptValue())
		{
			case 0:
			{
				npc.setScriptValue(1);
				npc.getVariables().set("firstAttacker", attacker.getObjectId());
				break;
			}
			case 1:
			{
				if (npc.getVariables().getInt("firstAttacker") != attacker.getObjectId())
				{
					npc.setScriptValue(2);
				}
				break;
			}
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs != null) && qs.isStarted() && LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			switch (npc.getId())
			{
				case GOBLIN_TOMB_RAIDER_LEADER:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, GOBLIN_DWELLING_MAP) && (getQuestItemsCount(killer, KURUKA_RATMAN_TOOTH) < 10) && (getQuestItemsCount(killer, GREEN_BLOOD) <= 20))
					{
						if (getRandom(100) < (getQuestItemsCount(killer, GREEN_BLOOD) * 5))
						{
							takeItems(killer, GREEN_BLOOD, -1);
							addAttackDesire(addSpawn(KURUKA_RATMAN_LEADER, npc, true, 0, true), killer);
						}
						else
						{
							giveItems(killer, GREEN_BLOOD, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case KURUKA_RATMAN_LEADER:
				{
					if (npc.isScriptValue(1) && hasQuestItems(killer, GOBLIN_DWELLING_MAP) && (getQuestItemsCount(killer, KURUKA_RATMAN_TOOTH) < 10))
					{
						takeItems(killer, GREEN_BLOOD, -1);
						if (getQuestItemsCount(killer, KURUKA_RATMAN_TOOTH) >= 9)
						{
							giveItems(killer, KURUKA_RATMAN_TOOTH, 1);
							qs.setCond(2, true);
						}
						else
						{
							giveItems(killer, KURUKA_RATMAN_TOOTH, 1);
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case UMBAR_ORC:
				{
					if (npc.isScriptValue(1) && hasAtLeastOneQuestItem(killer, BETRAYER_UMBAR_REPORT, BETRAYER_ZAKAN_REPORT) && (getQuestItemsCount(killer, HEAD_OF_BETRAYER) < 2) && (getRandom(10) < 2))
					{
						giveItems(killer, HEAD_OF_BETRAYER, 1);
						if (hasQuestItems(killer, BETRAYER_ZAKAN_REPORT))
						{
							takeItems(killer, BETRAYER_ZAKAN_REPORT, -1);
						}
						else if (hasQuestItems(killer, BETRAYER_UMBAR_REPORT))
						{
							takeItems(killer, BETRAYER_UMBAR_REPORT, -1);
						}
						
						if (getQuestItemsCount(killer, HEAD_OF_BETRAYER) >= 2)
						{
							qs.setCond(4, true);
						}
						else
						{
							killer.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
						}
					}
					break;
				}
				case TIMORA_ORC:
				{
					if (qs.isMemoState(3) && !hasQuestItems(killer, TIMORA_ORC_HEAD) && (getRandom(100) < 60))
					{
						giveItems(killer, TIMORA_ORC_HEAD, 1);
						qs.setCond(7, true);
					}
					break;
				}
			}
		}
	}
}
