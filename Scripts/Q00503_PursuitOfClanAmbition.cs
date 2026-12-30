#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00503_PursuitOfClanAmbition : Quest
{
	
	private const int HEAD_BLACKSMITH_KUSTO = 30512;
	private const int MARTIEN = 30645;
	private const int WITCH_ATHREA = 30758;
	private const int WITCH_KALIS = 30759;
	private const int SIR_GUSTAV_ATHEBALDT = 30760;
	private const int CORPSE_OF_FRITZ = 30761;
	private const int CORPSE_OF_LUTZ = 30762;
	private const int CORPSE_OF_KURTZ = 30763;
	private const int BALTHAZAR = 30764;
	private const int IMPERIAL_COFFER = 30765;
	private const int WITCH_CLEO = 30766;
	private const int SIR_ERIC_RODEMAI = 30868;
	
	
	private const int MIST_DRAKES_EGG = 3839;
	private const int BLITZ_WYRM_EGG = 3840;
	private const int DRAKES_EGG = 3841;
	private const int THUNDER_WYRM_EGG = 3842;
	private const int BROOCH_OF_THE_MAGPIE = 3843;
	private const int IMPERIAL_KEY = 3847;
	private const int GUSTAVS_1ST_LETTER = 3866;
	private const int GUSTAVS_2ND_LETTER = 3867;
	private const int GUSTAVS_3RD_LETTER = 3868;
	private const int SCEPTER_OF_JUDGMENT = 3869;
	private const int BLACK_ANVIL_COIN = 3871;
	private const int RECIPE_SPITEFUL_SOUL_ENERGY = 14854;
	private const int SPITEFUL_SOUL_ENERGY = 14855;
	private const int SPITEFUL_SOUL_VENGEANCE = 14856;
	
	
	private const int SEAL_OF_ASPIRATION = 3870;
	
	
	private const int DRAKE = 20137;
	private const int DRAKE2 = 20285;
	private const int THUNDER_WYRM = 20243;
	private const int THUNDER_WYRM2 = 20282;
	private const int GRAVE_GUARD = 20668;
	private const int SPITEFUL_SOUL_LEADER = 20974;
	
	
	private const int GRAVE_KEYMASTER = 27179;
	private const int IMPERIAL_GRAVEKEEPER = 27181;
	private const int BLITZ_WYRM = 27178;
	
	public Q00503_PursuitOfClanAmbition()
	{
		Id=503;
		addStartNpc(SIR_GUSTAV_ATHEBALDT);
		addTalkId(SIR_GUSTAV_ATHEBALDT, HEAD_BLACKSMITH_KUSTO, MARTIEN, WITCH_ATHREA, WITCH_KALIS, CORPSE_OF_FRITZ, CORPSE_OF_LUTZ, CORPSE_OF_KURTZ, BALTHAZAR, IMPERIAL_COFFER, WITCH_CLEO, SIR_ERIC_RODEMAI);
		addKillId(DRAKE, DRAKE2, THUNDER_WYRM, THUNDER_WYRM2, GRAVE_GUARD, SPITEFUL_SOUL_LEADER, GRAVE_KEYMASTER, BLITZ_WYRM, IMPERIAL_GRAVEKEEPER);
		registerQuestItems(MIST_DRAKES_EGG, BLITZ_WYRM_EGG, DRAKES_EGG, THUNDER_WYRM_EGG, BROOCH_OF_THE_MAGPIE, IMPERIAL_KEY, GUSTAVS_1ST_LETTER, GUSTAVS_2ND_LETTER, GUSTAVS_3RD_LETTER, SCEPTER_OF_JUDGMENT, BLACK_ANVIL_COIN, RECIPE_SPITEFUL_SOUL_ENERGY, SPITEFUL_SOUL_ENERGY, SPITEFUL_SOUL_VENGEANCE);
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
			case "30760-08.html":
			{
				if (qs.isCreated())
				{
					giveItems(player, GUSTAVS_1ST_LETTER, 1);
					qs.startQuest();
					qs.setMemoState(1000);
					htmltext = evt;
				}
				break;
			}
			case "30760-12.html":
			{
				giveItems(player, GUSTAVS_2ND_LETTER, 1);
				qs.setMemoState(4000);
				qs.setCond(4);
				htmltext = evt;
				break;
			}
			case "30760-16.html":
			{
				giveItems(player, GUSTAVS_3RD_LETTER, 1);
				qs.setMemoState(7000);
				qs.setCond(7);
				htmltext = evt;
				break;
			}
			case "30760-20.html":
			{
				if (hasQuestItems(player, SCEPTER_OF_JUDGMENT))
				{
					giveItems(player, SEAL_OF_ASPIRATION, 1);
					addExpAndSp(player, 0, 250000);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "30760-22.html":
			{
				qs.setMemoState(10000);
				qs.setCond(12);
				htmltext = evt;
				break;
			}
			case "30760-23.html":
			{
				if (hasQuestItems(player, SCEPTER_OF_JUDGMENT))
				{
					giveItems(player, SEAL_OF_ASPIRATION, 1);
					addExpAndSp(player, 0, 250000);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "30512-03.html":
			{
				if (hasQuestItems(player, BROOCH_OF_THE_MAGPIE))
				{
					takeItems(player, BROOCH_OF_THE_MAGPIE, -1);
					giveItems(player, BLACK_ANVIL_COIN, 1);
				}
				
				htmltext = evt;
				break;
			}
			case "30645-03.html":
			{
				takeItems(player, GUSTAVS_1ST_LETTER, -1);
				qs.setMemoState(2000);
				qs.setCond(2, true);
				htmltext = evt;
				break;
			}
			case "30761-02.html":
			{
				if (qs.isMemoState(2000) || qs.isMemoState(2011) || qs.isMemoState(2010) || qs.isMemoState(2001))
				{
					giveItems(player, BLITZ_WYRM_EGG, 3);
					qs.setMemoState(qs.getMemoState() + 100);
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					startScriptTimer("DESPAWN", 10000, npc, player);
					htmltext = evt;
				}
				else if (qs.isMemoState(2100) || qs.isMemoState(2111) || qs.isMemoState(2110) || qs.isMemoState(2101))
				{
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					startScriptTimer("DESPAWN", 10000, npc, player);
					htmltext = "30761-03.html";
				}
				break;
			}
			case "30762-02.html":
			{
				if (qs.isMemoState(2000) || qs.isMemoState(2101) || qs.isMemoState(2001) || qs.isMemoState(2100))
				{
					giveItems(player, BLITZ_WYRM_EGG, 3);
					giveItems(player, MIST_DRAKES_EGG, 4);
					qs.setMemoState(qs.getMemoState() + 10);
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					startScriptTimer("DESPAWN", 10000, npc, player);
					htmltext = evt;
				}
				else if (qs.isMemoState(2100) || qs.isMemoState(2111) || qs.isMemoState(2011) || qs.isMemoState(2110))
				{
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					addAttackDesire(addSpawn(BLITZ_WYRM, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000), player);
					startScriptTimer("DESPAWN", 10000, npc, player);
					htmltext = "30762-03.html";
				}
				break;
			}
			case "30763-02.html":
			{
				if (qs.isMemoState(2000) || qs.isMemoState(2110) || qs.isMemoState(2010) || qs.isMemoState(2100))
				{
					giveItems(player, BROOCH_OF_THE_MAGPIE, 1);
					giveItems(player, MIST_DRAKES_EGG, 6);
					qs.setMemoState(qs.getMemoState() + 1);
					npc.deleteMe();
					htmltext = evt;
				}
				break;
			}
			case "30764-03.html":
			{
				takeItems(player, GUSTAVS_2ND_LETTER, -1);
				qs.setMemoState(5000);
				qs.setCond(5, true);
				htmltext = evt;
				break;
			}
			case "30764-06.html":
			{
				takeItems(player, GUSTAVS_2ND_LETTER, -1);
				takeItems(player, BLACK_ANVIL_COIN, -1);
				giveItems(player, RECIPE_SPITEFUL_SOUL_ENERGY, 1);
				qs.setMemoState(5000);
				qs.setCond(5, true);
				htmltext = evt;
				break;
			}
			case "30765-04.html":
			{
				takeItems(player, IMPERIAL_KEY, -1);
				giveItems(player, SCEPTER_OF_JUDGMENT, 1);
				qs.setMemoState(8700);
				htmltext = evt;
				break;
			}
			case "30766-04.html":
			{
				qs.setMemoState(8100);
				qs.setCond(9, true);
				npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.BLOOD_AND_HONOR));
				startScriptTimer("SPAWN_WITCH", 5000, npc, player);
				htmltext = evt;
				break;
			}
			case "30766-08.html":
			{
				if (hasQuestItems(player, SCEPTER_OF_JUDGMENT))
				{
					giveItems(player, SEAL_OF_ASPIRATION, 1);
					addExpAndSp(player, 0, 250000);
					qs.exitQuest(false, true);
					htmltext = evt;
				}
				break;
			}
			case "30868-04.html":
			{
				takeItems(player, GUSTAVS_3RD_LETTER, -1);
				qs.setMemoState(8000);
				qs.setCond(8, true);
				htmltext = evt;
				break;
			}
			case "30868-10.html":
			{
				qs.setMemoState(9000);
				qs.setCond(11, true);
				htmltext = evt;
				break;
			}
			case "30645-06.html":
			case "30760-05.html":
			case "30760-06.html":
			case "30760-07.html":
			case "30760-21.html":
			case "30764-05.html":
			case "30765-02.html":
			case "30765-05a.html":
			case "30766-03.html":
			case "30868-03.html":
			case "30868-06a.html":
			{
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (getQuestState(player, false) == null)
		{
			return;
		}
		
		switch (evt)
		{
			case "SPAWN_WITCH":
			{
				Npc athrea = addSpawn(WITCH_ATHREA, 160688, 21296, -3714, 0, false, 180000);
				athrea.broadcastPacket(new NpcSay(athrea, ChatType.NPC_GENERAL, NpcStringId.WAR_AND_DEATH));
				Npc kalis = addSpawn(WITCH_KALIS, 160690, 21176, -3712, 0, false, 180000);
				kalis.broadcastPacket(new NpcSay(kalis, ChatType.NPC_GENERAL, NpcStringId.AMBITION_AND_POWER));
				break;
			}
			case "DESPAWN":
			{
				npc.deleteMe();
				break;
			}
			default:
			{
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		QuestState lqs = getLeaderQuestState(player, getName());
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated() || qs.isCompleted())
		{
			if ((npc.getId() == SIR_GUSTAV_ATHEBALDT) && (lqs != null))
			{
				if (!player.isClanLeader())
				{
					htmltext = "30760-04t.html";
				}
				else
				{
					int clanLevel = player.getClan().getLevel();
					if (clanLevel < 4)
					{
						htmltext = "30760-01.html";
					}
					else if (clanLevel >= 5)
					{
						htmltext = "30760-02.html";
					}
					else if (hasQuestItems(player, SEAL_OF_ASPIRATION))
					{
						htmltext = "30760-03.html";
					}
					else
					{
						htmltext = "30760-04.html";
					}
				}
			}
		}
		else if (qs.isStarted())
		{
			switch (npc.getId())
			{
				case SIR_GUSTAV_ATHEBALDT:
				{
					if (lqs != null)
					{
						int memoState = qs.getMemoState();
						if (memoState == 1000)
						{
							htmltext = "30760-09.html";
						}
						else if (memoState == 2000)
						{
							htmltext = "30760-10.html";
						}
						else if (memoState == 3000)
						{
							htmltext = player.isClanLeader() ? "30760-11.html" : "30760-11t.html";
						}
						else if (memoState == 4000)
						{
							htmltext = "30760-13.html";
						}
						else if (memoState == 5000)
						{
							htmltext = "30760-14.html";
						}
						else if (memoState == 6000)
						{
							htmltext = player.isClanLeader() ? "30760-15.html" : "30760-15t.html";
						}
						else if (memoState == 7000)
						{
							htmltext = "30760-17.html";
						}
						else if ((memoState >= 8000) && (memoState < 8700))
						{
							htmltext = "30760-18.html";
						}
						else if ((memoState >= 8700) && (memoState < 10000) && player.isClanLeader())
						{
							htmltext = "30760-19.html";
						}
						else if ((memoState == 9000) && !player.isClanLeader())
						{
							htmltext = "30760-19t.html";
						}
						else if (memoState == 10000)
						{
							htmltext = player.isClanLeader() ? "30760-24.html" : "30760-24t.html";
						}
					}
					break;
				}
				case HEAD_BLACKSMITH_KUSTO:
				{
					if ((lqs != null) && !player.isClanLeader())
					{
						htmltext = "30512-01a.html";
					}
					else if (!hasAtLeastOneQuestItem(player, BROOCH_OF_THE_MAGPIE, BLACK_ANVIL_COIN))
					{
						htmltext = "30512-01.html";
					}
					else if (hasQuestItems(player, BROOCH_OF_THE_MAGPIE))
					{
						htmltext = "30512-02.html";
					}
					else if ((lqs != null) && hasQuestItems(player, BLACK_ANVIL_COIN) && !hasQuestItems(player, BROOCH_OF_THE_MAGPIE))
					{
						htmltext = "30512-04.html";
					}
					break;
				}
				case MARTIEN:
				{
					if (lqs != null)
					{
						int memoState = qs.getMemoState();
						if (memoState == 1000)
						{
							htmltext = player.isClanLeader() ? "30645-02.html" : "30645-01.html";
						}
						else if ((memoState >= 2000) && (memoState < 3000))
						{
							if ((getQuestItemsCount(player, MIST_DRAKES_EGG) < 10) || (getQuestItemsCount(player, BLITZ_WYRM_EGG) < 10) || (getQuestItemsCount(player, THUNDER_WYRM_EGG) < 10) || (getQuestItemsCount(player, DRAKES_EGG) < 10))
							{
								htmltext = "30645-04.html";
							}
							else
							{
								takeItems(player, MIST_DRAKES_EGG, -1);
								takeItems(player, BLITZ_WYRM_EGG, -1);
								takeItems(player, DRAKES_EGG, -1);
								takeItems(player, THUNDER_WYRM_EGG, -1);
								qs.setMemoState(3000);
								qs.setCond(3, true);
								htmltext = "30645-05.html";
							}
						}
						else if (memoState == 3000)
						{
							htmltext = "30645-07.html";
						}
						else if (memoState > 3000)
						{
							htmltext = "30645-08.html";
						}
					}
					break;
				}
				case WITCH_ATHREA:
				{
					if (lqs != null)
					{
						htmltext = "30758-01.html";
					}
					break;
				}
				case WITCH_KALIS:
				{
					if (lqs != null)
					{
						htmltext = "30759-01.html";
					}
					break;
				}
				case CORPSE_OF_FRITZ:
				{
					int memoState = qs.getMemoState();
					if ((memoState >= 2000) && (memoState < 3000))
					{
						htmltext = "30761-01.html";
					}
					break;
				}
				case CORPSE_OF_LUTZ:
				{
					int memoState = qs.getMemoState();
					if ((memoState >= 2000) && (memoState < 3000))
					{
						htmltext = "30762-01.html";
					}
					break;
				}
				case CORPSE_OF_KURTZ:
				{
					int memoState = qs.getMemoState();
					if ((memoState == 2000) || (memoState == 2110) || (memoState == 2010) || (memoState == 2100))
					{
						htmltext = "30763-01.html";
					}
					else if ((memoState == 2001) || (memoState == 2111) || (memoState == 2011) || (memoState == 2101))
					{
						htmltext = "30763-03.html";
					}
					break;
				}
				case BALTHAZAR:
				{
					if (lqs != null)
					{
						int memoState = qs.getMemoState();
						if (memoState == 4000)
						{
							if (!player.isClanLeader())
							{
								htmltext = "30764-01.html";
							}
							else if (hasQuestItems(player, BLACK_ANVIL_COIN))
							{
								htmltext = "30764-04.html";
							}
							else
							{
								htmltext = "30764-02.html";
							}
						}
						else if (memoState == 5000)
						{
							if (getQuestItemsCount(player, SPITEFUL_SOUL_ENERGY) < 10)
							{
								htmltext = "30764-07a.html";
							}
							else
							{
								takeItems(player, SPITEFUL_SOUL_ENERGY, -1);
								qs.setMemoState(6000);
								qs.setCond(6, true);
								htmltext = "30764-08a.html";
							}
						}
						else if (memoState >= 6000)
						{
							htmltext = "30764-09.html";
						}
					}
					break;
				}
				case IMPERIAL_COFFER:
				{
					if (lqs != null)
					{
						int memoState = qs.getMemoState();
						if ((memoState >= 8500) && (memoState < 8700))
						{
							if (getQuestItemsCount(player, IMPERIAL_KEY) >= 6)
							{
								htmltext = player.isClanLeader() ? "30765-03.html" : "30765-01.html";
							}
						}
						else if (memoState >= 8700)
						{
							htmltext = "30765-05.html";
						}
					}
					break;
				}
				case WITCH_CLEO:
				{
					if (lqs != null)
					{
						int memoState = qs.getMemoState();
						if (!player.isClanLeader())
						{
							htmltext = "30766-01.html";
						}
						else if (memoState == 8000)
						{
							htmltext = "30766-02.html";
						}
						else if (memoState == 8100)
						{
							htmltext = "30766-05.html";
						}
						else if ((memoState > 8100) && (memoState < 10000))
						{
							htmltext = "30766-06.html";
						}
						else if (memoState == 10000)
						{
							htmltext = "30766-07.html";
						}
					}
					break;
				}
				case SIR_ERIC_RODEMAI:
				{
					if (lqs != null)
					{
						int memoState = qs.getMemoState();
						if (memoState == 7000)
						{
							htmltext = player.isClanLeader() ? "30868-02.html" : "30868-01.html";
						}
						else if (memoState == 8000)
						{
							htmltext = "30868-05.html";
						}
						else if (memoState == 8100)
						{
							if (player.isClanLeader())
							{
								qs.setMemoState(8500);
								qs.setCond(10, true);
								htmltext = "30868-06.html";
							}
							else
							{
								htmltext = "30868-07.html";
							}
						}
						else if ((memoState >= 8500) && (memoState < 8511))
						{
							htmltext = "30868-08.html";
						}
						else if (memoState == 8700)
						{
							htmltext = "30868-09.html";
						}
						else if (memoState >= 9000)
						{
							htmltext = "30868-11.html";
						}
					}
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		if (isSummon)
		{
			return;
		}
		
		if (!LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		QuestState leaderQS = getLeaderQuestState(killer, getName());
		if ((leaderQS == null) || !leaderQS.isStarted())
		{
			return;
		}
		
		Player leader = leaderQS.getPlayer();
		if (!LocationUtil.checkIfInRange(1500, npc, leader, true))
		{
			return;
		}
		
		int memoState = leaderQS.getMemoState();
		switch (npc.getId())
		{
			case DRAKE:
			case DRAKE2:
			{
				if ((memoState >= 2000) && (memoState < 3000))
				{
					giveItemRandomly(leader, MIST_DRAKES_EGG, 1, 10, 0.1, true);
					giveItemRandomly(leader, DRAKES_EGG, 1, 10, 0.5, true);
				}
				break;
			}
			case THUNDER_WYRM:
			case THUNDER_WYRM2:
			{
				if ((memoState >= 2000) && (memoState < 3000))
				{
					giveItemRandomly(leader, THUNDER_WYRM_EGG, 1, 10, 0.5, true);
				}
				break;
			}
			case GRAVE_GUARD:
			{
				if ((memoState >= 8500) && (memoState < 8511))
				{
					int newMemoState = memoState + 1;
					leaderQS.setMemoState(newMemoState);
					if (((newMemoState >= 8505) && (getRandom(100) < 50)) || (newMemoState >= 8510))
					{
						leaderQS.setMemoState(8500);
						addSpawn(GRAVE_KEYMASTER, npc, true, 0, false);
					}
				}
				break;
			}
			case SPITEFUL_SOUL_LEADER:
			{
				if (memoState == 5000)
				{
					int rand = getRandom(100);
					if (rand < 10)
					{
						giveItemRandomly(leader, SPITEFUL_SOUL_ENERGY, 1, 10, 1, false);
					}
					else if (rand < 60)
					{
						giveItems(leader, SPITEFUL_SOUL_VENGEANCE, 1);
					}
				}
				break;
			}
			case BLITZ_WYRM:
			{
				if ((memoState >= 2000) && (memoState < 3000))
				{
					giveItemRandomly(leader, BLITZ_WYRM_EGG, 1, 10, 1, true);
				}
				break;
			}
			case GRAVE_KEYMASTER:
			{
				if (memoState >= 8500)
				{
					giveItemRandomly(leader, IMPERIAL_KEY, 1, 6, 1, true);
				}
				break;
			}
			case IMPERIAL_GRAVEKEEPER:
			{
				if ((memoState >= 8500) && (memoState < 8511))
				{
					Npc coffer = addSpawn(IMPERIAL_COFFER, npc.getX(), npc.getY(), npc.getZ(), 0, true, 180000);
					coffer.broadcastPacket(new NpcSay(coffer, ChatType.NPC_GENERAL, NpcStringId.CURSE_OF_THE_GODS_ON_THE_ONE_THAT_DEFILES_THE_PROPERTY_OF_THE_EMPIRE));
				}
				break;
			}
		}
	}
	
	private static QuestState getLeaderQuestState(Player player, string quest)
	{
		Clan clan = player.getClan();
		if (clan == null)
		{
			return null;
		}
		
		Player leader = clan.getLeader().getPlayer();
		return leader == null ? null : leader.getQuestState(quest);
	}
}
