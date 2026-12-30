#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00407_PathOfTheElvenScout : Quest
{
	
	private const int MASTER_REORIA = 30328;
	private const int GUARD_BABENCO = 30334;
	private const int GUARD_MORETTI = 30337;
	private const int PRIAS = 30426;
	
	
	private const int REISAS_LETTER = 1207;
	private const int PRIASS_1ND_TORN_LETTER = 1208;
	private const int PRIASS_2ND_TORN_LETTER = 1209;
	private const int PRIASS_3ND_TORN_LETTER = 1210;
	private const int PRIASS_4ND_TORN_LETTER = 1211;
	private const int MORETTIES_HERB = 1212;
	private const int MORETTIS_LETTER = 1214;
	private const int PRIASS_LETTER = 1215;
	private const int HONORARY_GUARD = 1216;
	private const int REISAS_RECOMMENDATION = 1217;
	private const int RUSTED_KEY = 1293;
	
	
	private const int OL_MAHUM_PATROL = 20053;
	
	
	private const int OL_MAHUM_SENTRY = 27031;
	
	
	private const int MIN_LEVEL = 18;
	
	public Q00407_PathOfTheElvenScout()
	{
		Id=407;
		addStartNpc(MASTER_REORIA);
		addTalkId(MASTER_REORIA, GUARD_BABENCO, GUARD_MORETTI, PRIAS);
		addKillId(OL_MAHUM_PATROL, OL_MAHUM_SENTRY);
		addAttackId(OL_MAHUM_PATROL, OL_MAHUM_SENTRY);
		registerQuestItems(REISAS_LETTER, PRIASS_1ND_TORN_LETTER, PRIASS_2ND_TORN_LETTER, PRIASS_3ND_TORN_LETTER, PRIASS_4ND_TORN_LETTER, MORETTIES_HERB, MORETTIS_LETTER, PRIASS_LETTER, HONORARY_GUARD, RUSTED_KEY);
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
				if (player.getPlayerClass() == PlayerClass.ELVEN_FIGHTER)
				{
					if (player.getLevel() >= MIN_LEVEL)
					{
						if (hasQuestItems(player, REISAS_RECOMMENDATION))
						{
							htmltext = "master_reoria_q0407_04.htm";
						}
						else
						{
							qs.startQuest();
							qs.unset("variable");
							giveItems(player, REISAS_LETTER, 1);
							htmltext = "master_reoria_q0407_05.htm";
						}
					}
					else
					{
						htmltext = "master_reoria_q0407_03.htm";
					}
				}
				else if (player.getPlayerClass() == PlayerClass.ELVEN_SCOUT)
				{
					htmltext = "master_reoria_q0407_02a.htm";
				}
				else
				{
					htmltext = "master_reoria_q0407_02.htm";
				}
				break;
			}
			case "guard_moretti_q0407_02.html":
			{
				htmltext = evt;
				break;
			}
			case "guard_moretti_q0407_03.html":
			{
				if (hasQuestItems(player, REISAS_LETTER))
				{
					takeItems(player, REISAS_LETTER, -1);
					qs.set("variable", 1);
					qs.setCond(2, true);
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
			if (npc.getId() == MASTER_REORIA)
			{
				htmltext = "master_reoria_q0407_01.htm";
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case MASTER_REORIA:
				{
					if (hasQuestItems(player, REISAS_LETTER))
					{
						htmltext = "master_reoria_q0407_06.html";
					}
					else if ((qs.getInt("variable") == 1) && !hasAtLeastOneQuestItem(player, REISAS_LETTER, HONORARY_GUARD))
					{
						htmltext = "master_reoria_q0407_08.html";
					}
					else if (hasQuestItems(player, HONORARY_GUARD))
					{
						takeItems(player, HONORARY_GUARD, -1);
						giveItems(player, REISAS_RECOMMENDATION, 1);
						int level = player.getLevel();
						if (level >= 20)
						{
							addExpAndSp(player, 320534, 19932);
						}
						else if (level == 19)
						{
							addExpAndSp(player, 456128, 26630);
						}
						else
						{
							addExpAndSp(player, 591724, 33328);
						}
						
						giveAdena(player, 163800, true);
						qs.exitQuest(false, true);
						player.sendPacket(new SocialAction(player.getObjectId(), 3));
						htmltext = "master_reoria_q0407_07.html";
					}
					break;
				}
				case GUARD_BABENCO:
				{
					if (qs.getInt("variable") == 1)
					{
						htmltext = "guard_babenco_q0407_01.html";
					}
					break;
				}
				case GUARD_MORETTI:
				{
					long letterCount = getQuestItemsCount(player, PRIASS_1ND_TORN_LETTER, PRIASS_2ND_TORN_LETTER, PRIASS_3ND_TORN_LETTER, PRIASS_4ND_TORN_LETTER);
					if (hasQuestItems(player, REISAS_LETTER) && (letterCount == 0))
					{
						htmltext = "guard_moretti_q0407_01.html";
					}
					else if ((qs.getInt("variable") == 1) && !hasAtLeastOneQuestItem(player, MORETTIS_LETTER, PRIASS_LETTER, HONORARY_GUARD))
					{
						if (letterCount == 0)
						{
							htmltext = "guard_moretti_q0407_04.html";
						}
						else if (letterCount < 4)
						{
							htmltext = "guard_moretti_q0407_05.html";
						}
						else
						{
							takeItems(player, -1, PRIASS_1ND_TORN_LETTER, PRIASS_2ND_TORN_LETTER, PRIASS_3ND_TORN_LETTER, PRIASS_4ND_TORN_LETTER);
							giveItems(player, MORETTIES_HERB, 1);
							giveItems(player, MORETTIS_LETTER, 1);
							qs.setCond(4, true);
							htmltext = "guard_moretti_q0407_06.html";
						}
					}
					else if (hasQuestItems(player, PRIASS_LETTER))
					{
						takeItems(player, PRIASS_LETTER, -1);
						giveItems(player, HONORARY_GUARD, 1);
						qs.setCond(8, true);
						htmltext = "guard_moretti_q0407_07.html";
					}
					else if (hasQuestItems(player, MORETTIES_HERB, MORETTIS_LETTER))
					{
						htmltext = "guard_moretti_q0407_09.html";
					}
					else if (hasQuestItems(player, HONORARY_GUARD))
					{
						htmltext = "guard_moretti_q0407_08.html";
					}
					break;
				}
				case PRIAS:
				{
					if (hasQuestItems(player, MORETTIS_LETTER, MORETTIES_HERB))
					{
						if (!hasQuestItems(player, RUSTED_KEY))
						{
							qs.setCond(5, true);
							htmltext = "prigun_q0407_01.html";
						}
						else
						{
							takeItems(player, -1, RUSTED_KEY, MORETTIES_HERB, MORETTIS_LETTER);
							giveItems(player, PRIASS_LETTER, 1);
							qs.setCond(7, true);
							htmltext = "prigun_q0407_02.html";
						}
					}
					else if (hasQuestItems(player, PRIASS_LETTER))
					{
						htmltext = "prigun_q0407_04.html";
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onAttack(Npc npc, Player attacker, int damage, bool isSummon)
	{
		QuestState qs = getQuestState(attacker, false);
		if ((qs != null) && qs.isStarted())
		{
			npc.setScriptValue(attacker.getObjectId());
		}
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (npc.isScriptValue(killer.getObjectId()) && LocationUtil.checkIfInRange(1500, npc, killer, false))
		{
			QuestState qs = getQuestState(killer, false);
			if (qs == null)
			{
				return;
			}
			
			if (npc.getId() == OL_MAHUM_SENTRY)
			{
				if (qs.isCond(5) && (getRandom(10) < 6) && hasQuestItems(qs.getPlayer(), MORETTIES_HERB, MORETTIS_LETTER) && !hasQuestItems(qs.getPlayer(), RUSTED_KEY))
				{
					giveItems(qs.getPlayer(), RUSTED_KEY, 1);
					qs.setCond(6, true);
				}
			}
			else if (qs.isCond(2))
			{
				bool has1stLetter = hasQuestItems(qs.getPlayer(), PRIASS_1ND_TORN_LETTER);
				bool has2ndLetter = hasQuestItems(qs.getPlayer(), PRIASS_2ND_TORN_LETTER);
				bool has3rdLetter = hasQuestItems(qs.getPlayer(), PRIASS_3ND_TORN_LETTER);
				bool has4thLetter = hasQuestItems(qs.getPlayer(), PRIASS_4ND_TORN_LETTER);
				if (!(has1stLetter && has2ndLetter && has3rdLetter && has4thLetter))
				{
					if (!has1stLetter)
					{
						giveLetterAndCheckState(PRIASS_1ND_TORN_LETTER, qs);
					}
					else if (!has2ndLetter)
					{
						giveLetterAndCheckState(PRIASS_2ND_TORN_LETTER, qs);
					}
					else if (!has3rdLetter)
					{
						giveLetterAndCheckState(PRIASS_3ND_TORN_LETTER, qs);
					}
					else if (!has4thLetter)
					{
						giveLetterAndCheckState(PRIASS_4ND_TORN_LETTER, qs);
					}
				}
			}
		}
	}
	
	private void giveLetterAndCheckState(int letterId, QuestState qs)
	{
		giveItems(qs.getPlayer(), letterId, 1);
		if (getQuestItemsCount(qs.getPlayer(), PRIASS_1ND_TORN_LETTER, PRIASS_2ND_TORN_LETTER, PRIASS_3ND_TORN_LETTER, PRIASS_4ND_TORN_LETTER) >= 4)
		{
			qs.setCond(3, true);
		}
		else
		{
			qs.getPlayer().Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
