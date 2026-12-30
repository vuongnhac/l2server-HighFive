#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00241_PossessorOfAPreciousSoul1 : Quest
{
	
	private const int STEDMIEL = 30692;
	private const int GABRIELLE = 30753;
	private const int GILMORE = 30754;
	private const int KANTABILON = 31042;
	private const int RAHORAKTI = 31336;
	private const int TALIEN = 31739;
	private const int CARADINE = 31740;
	private const int VIRGIL = 31742;
	private const int KASSANDRA = 31743;
	private const int OGMAR = 31744;
	
	
	private const int BARAHAM = 27113;
	private const int MALRUK_SUCCUBUS_1 = 20244;
	private const int MALRUK_SUCCUBUS_TUREN_1 = 20245;
	private const int MALRUK_SUCCUBUS_2 = 20283;
	private const int MALRUK_SUCCUBUS_TUREN_2 = 20284;
	private const int TAIK_ORC_SUPPLY_LEADER = 20669;
	
	
	private const int LEGEND_OF_SEVENTEEN = 7587;
	private const int MALRUK_SUCCUBUS_CLAW = 7597;
	private const int ECHO_CRYSTAL = 7589;
	private const int POETRY_BOOK = 7588;
	private const int CRIMSON_MOSS = 7598;
	private const int RAHORAKTIS_MEDICINE = 7599;
	private const int VIRGILS_LETTER = 7677;
	
	
	private const int CLAW_COUNT = 10;
	private const int MOSS_COUNT = 5;
	private const int MIN_LEVEL = 50;
	
	
	private const int CRIMSON_MOSS_CHANCE = 100;
	private const int MALRUK_SUCCUBUS_CLAW_CHANCE = 100;
	
	public Q00241_PossessorOfAPreciousSoul1()
	{
		Id=241;
		addStartNpc(TALIEN);
		addTalkId(TALIEN, STEDMIEL, GABRIELLE, GILMORE, KANTABILON, RAHORAKTI, CARADINE, KASSANDRA, VIRGIL, OGMAR);
		addKillId(BARAHAM, MALRUK_SUCCUBUS_1, MALRUK_SUCCUBUS_TUREN_1, MALRUK_SUCCUBUS_2, MALRUK_SUCCUBUS_TUREN_2, TAIK_ORC_SUPPLY_LEADER);
		registerQuestItems(LEGEND_OF_SEVENTEEN, MALRUK_SUCCUBUS_CLAW, ECHO_CRYSTAL, POETRY_BOOK, CRIMSON_MOSS, RAHORAKTIS_MEDICINE);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (!player.isSubClassActive())
		{
			return "no_sub.html";
		}
		
		string htmltext = null;
		switch (evt)
		{
			case "31739-02.html":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL))
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "30753-02.html":
			{
				if (qs.isCond(1))
				{
					qs.setCond(2, true);
					htmltext = evt;
				}
				break;
			}
			case "30754-02.html":
			{
				if (qs.isCond(2))
				{
					qs.setCond(3, true);
					htmltext = evt;
				}
				break;
			}
			case "31739-05.html":
			{
				if (qs.isCond(4) && hasQuestItems(player, LEGEND_OF_SEVENTEEN))
				{
					takeItems(player, LEGEND_OF_SEVENTEEN, -1);
					qs.setCond(5, true);
					htmltext = evt;
				}
				break;
			}
			case "31042-02.html":
			{
				if (qs.isCond(5))
				{
					qs.setCond(6, true);
					htmltext = evt;
				}
				break;
			}
			case "31042-05.html":
			{
				if (qs.isCond(7) && (getQuestItemsCount(player, MALRUK_SUCCUBUS_CLAW) >= CLAW_COUNT))
				{
					takeItems(player, MALRUK_SUCCUBUS_CLAW, -1);
					giveItems(player, ECHO_CRYSTAL, 1);
					qs.setCond(8, true);
					htmltext = evt;
				}
				break;
			}
			case "31739-08.html":
			{
				if (qs.isCond(8) && hasQuestItems(player, ECHO_CRYSTAL))
				{
					takeItems(player, ECHO_CRYSTAL, -1);
					qs.setCond(9, true);
					htmltext = evt;
				}
				break;
			}
			case "30692-02.html":
			{
				if (qs.isCond(9) && !hasQuestItems(player, POETRY_BOOK))
				{
					giveItems(player, POETRY_BOOK, 1);
					qs.setCond(10, true);
					htmltext = evt;
				}
				break;
			}
			case "31739-11.html":
			{
				if (qs.isCond(10) && hasQuestItems(player, POETRY_BOOK))
				{
					takeItems(player, POETRY_BOOK, -1);
					qs.setCond(11, true);
					htmltext = evt;
				}
				break;
			}
			case "31742-02.html":
			{
				if (qs.isCond(11))
				{
					qs.setCond(12, true);
					htmltext = evt;
				}
				break;
			}
			case "31744-02.html":
			{
				if (qs.isCond(12))
				{
					qs.setCond(13, true);
					htmltext = evt;
				}
				break;
			}
			case "31336-02.html":
			{
				if (qs.isCond(13))
				{
					qs.setCond(14, true);
					htmltext = evt;
				}
				break;
			}
			case "31336-05.html":
			{
				if (qs.isCond(15) && (getQuestItemsCount(player, CRIMSON_MOSS) >= MOSS_COUNT))
				{
					takeItems(player, CRIMSON_MOSS, -1);
					giveItems(player, RAHORAKTIS_MEDICINE, 1);
					qs.setCond(16, true);
					htmltext = evt;
				}
				break;
			}
			case "31743-02.html":
			{
				if (qs.isCond(16) && hasQuestItems(player, RAHORAKTIS_MEDICINE))
				{
					takeItems(player, RAHORAKTIS_MEDICINE, -1);
					qs.setCond(17, true);
					htmltext = evt;
				}
				break;
			}
			case "31742-05.html":
			{
				if (qs.isCond(17))
				{
					qs.setCond(18, true);
					htmltext = evt;
				}
				break;
			}
			case "31740-04.html":
			{
				if (qs.getCond() >= 18)
				{
					htmltext = evt;
				}
				break;
			}
			case "31740-05.html":
			{
				if (qs.getCond() >= 18)
				{
					giveItems(player, VIRGILS_LETTER, 1);
					addExpAndSp(player, 263043, 0);
					qs.exitQuest(false, true);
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
		if (qs.isStarted() && !player.isSubClassActive())
		{
			return "no_sub.html";
		}
		
		string htmltext = getNoQuestMsg(player);
		
		switch (npc.getId())
		{
			case TALIEN:
			{
				switch (qs.getState())
				{
					case Phase.CREATED:
					{
						htmltext = (((player.getLevel() >= MIN_LEVEL) && player.isSubClassActive()) ? "31739-01.htm" : "31739-00.htm");
						break;
					}
					case Phase.STARTED:
					{
						switch (qs.getCond())
						{
							case 1:
							{
								htmltext = "31739-03.html";
								break;
							}
							case 4:
							{
								if (hasQuestItems(player, LEGEND_OF_SEVENTEEN))
								{
									htmltext = "31739-04.html";
								}
								break;
							}
							case 5:
							{
								htmltext = "31739-06.html";
								break;
							}
							case 8:
							{
								if (hasQuestItems(player, ECHO_CRYSTAL))
								{
									htmltext = "31739-07.html";
								}
								break;
							}
							case 9:
							{
								htmltext = "31739-09.html";
								break;
							}
							case 10:
							{
								if (hasQuestItems(player, POETRY_BOOK))
								{
									htmltext = "31739-10.html";
								}
								break;
							}
							case 11:
							{
								htmltext = "31739-12.html";
								break;
							}
						}
						break;
					}
					case Phase.COMPLETED:
					{
						htmltext = getAlreadyCompletedMsg(player);
						break;
					}
				}
				break;
			}
			case GABRIELLE:
			{
				if (qs.isCond(1))
				{
					htmltext = "30753-01.html";
				}
				else if (qs.isCond(2))
				{
					htmltext = "30753-03.html";
				}
				break;
			}
			case GILMORE:
			{
				if (qs.isCond(2))
				{
					htmltext = "30754-01.html";
				}
				else if (qs.isCond(3))
				{
					htmltext = "30754-03.html";
				}
				break;
			}
			case KANTABILON:
			{
				switch (qs.getCond())
				{
					case 5:
					{
						htmltext = "31042-01.html";
						break;
					}
					case 6:
					{
						htmltext = "31042-04.html";
						break;
					}
					case 7:
					{
						if (getQuestItemsCount(player, MALRUK_SUCCUBUS_CLAW) >= CLAW_COUNT)
						{
							htmltext = "31042-03.html";
						}
						break;
					}
					case 8:
					{
						htmltext = "31042-06.html";
						break;
					}
				}
				break;
			}
			case STEDMIEL:
			{
				if (qs.isCond(9))
				{
					htmltext = "30692-01.html";
				}
				else if (qs.isCond(10))
				{
					htmltext = "30692-03.html";
				}
				break;
			}
			case VIRGIL:
			{
				switch (qs.getCond())
				{
					case 11:
					{
						htmltext = "31742-01.html";
						break;
					}
					case 12:
					{
						htmltext = "31742-03.html";
						break;
					}
					case 17:
					{
						htmltext = "31742-04.html";
						break;
					}
					case 18:
					{
						htmltext = "31742-06.html";
						break;
					}
				}
				break;
			}
			case OGMAR:
			{
				if (qs.isCond(12))
				{
					htmltext = "31744-01.html";
				}
				else if (qs.isCond(13))
				{
					htmltext = "31744-03.html";
				}
				break;
			}
			case RAHORAKTI:
			{
				switch (qs.getCond())
				{
					case 13:
					{
						htmltext = "31336-01.html";
						break;
					}
					case 14:
					{
						htmltext = "31336-04.html";
						break;
					}
					case 15:
					{
						if (getQuestItemsCount(player, CRIMSON_MOSS) >= MOSS_COUNT)
						{
							htmltext = "31336-03.html";
						}
						break;
					}
					case 16:
					{
						htmltext = "31336-06.html";
						break;
					}
				}
				break;
			}
			case KASSANDRA:
			{
				if (qs.isCond(16) && hasQuestItems(player, RAHORAKTIS_MEDICINE))
				{
					htmltext = "31743-01.html";
				}
				else if (qs.isCond(17))
				{
					htmltext = "31743-03.html";
				}
				break;
			}
			case CARADINE:
			{
				if (qs.getCond() >= 18)
				{
					htmltext = "31740-01.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		switch (npc.getId())
		{
			case BARAHAM:
			{
				Player partyMember = getRandomPartyMember(player, 3);
				if (partyMember == null)
				{
					return;
				}
				
				giveItems(partyMember, LEGEND_OF_SEVENTEEN, 1);
				getQuestState(partyMember, false).setCond(4, true);
				break;
			}
			case MALRUK_SUCCUBUS_1:
			case MALRUK_SUCCUBUS_TUREN_1:
			case MALRUK_SUCCUBUS_2:
			case MALRUK_SUCCUBUS_TUREN_2:
			{
				collect(player, 6, MALRUK_SUCCUBUS_CLAW, CLAW_COUNT, MALRUK_SUCCUBUS_CLAW_CHANCE, 7);
				break;
			}
			case TAIK_ORC_SUPPLY_LEADER:
			{
				collect(player, 14, CRIMSON_MOSS, MOSS_COUNT, CRIMSON_MOSS_CHANCE, 15);
				break;
			}
		}
	}
	
	
	private void collect(Player killer, int cond, int itemId, int count, int chance, int nextCond)
	{
		Player partyMember = getRandomPartyMember(killer, cond);
		if ((partyMember == null) || (getRandom(1000) >= chance) || (getQuestItemsCount(partyMember, itemId) >= count))
		{
			return;
		}
		
		giveItems(partyMember, itemId, 1);
		if (getQuestItemsCount(partyMember, itemId) >= count)
		{
			getQuestState(partyMember, false).setCond(nextCond, true);
		}
		else
		{
			partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
}
