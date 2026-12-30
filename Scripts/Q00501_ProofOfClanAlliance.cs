#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00501_ProofOfClanAlliance : Quest
{
	
	private const int SIR_KRISTOF_RODEMAI = 30756;
	private const int STATUE_OF_OFFERING = 30757;
	private const int ATHREA = 30758;
	private const int KALIS = 30759;
	
	
	private const int OEL_MAHUM_WITCH_DOCTOR = 20576;
	private const int HARIT_LIZARDMAN_SHAMAN = 20644;
	private const int VANOR_SILENOS_SHAMAN = 20685;
	private const int BOX_OF_ATHREA_1 = 27173;
	private const int BOX_OF_ATHREA_2 = 27174;
	private const int BOX_OF_ATHREA_3 = 27175;
	private const int BOX_OF_ATHREA_4 = 27176;
	private const int BOX_OF_ATHREA_5 = 27177;
	
	
	private const int HERB_OF_HARIT = 3832;
	private const int HERB_OF_VANOR = 3833;
	private const int HERB_OF_OEL_MAHUM = 3834;
	private const int BLOOD_OF_EVA = 3835;
	private const int ATHREAS_COIN = 3836;
	private const int SYMBOL_OF_LOYALTY = 3837;
	private const int ANTIDOTE_RECIPE_LIST = 3872;
	private const int VOUCHER_OF_FAITH = 3873;
	private const int ALLIANCE_MANIFESTO = 3874;
	private const int POTION_OF_RECOVERY = 3889;
	
	
	private static readonly SkillHolder POISON_OF_DEATH = new SkillHolder(4082, 1);
	private static readonly SkillHolder DIE_YOU_FOOL = new SkillHolder(4083, 1);
	
	
	
	private static readonly List<Location> LOCS = Arrays.asList(
		new Location(102273, 103433, -3512),
		new Location(102190, 103379, -3524),
		new Location(102107, 103325, -3533),
		new Location(102024, 103271, -3500),
		new Location(102327, 103350, -3511),
		new Location(102244, 103296, -3518),
		new Location(102161, 103242, -3529),
		new Location(102078, 103188, -3500),
		new Location(102381, 103267, -3538),
		new Location(102298, 103213, -3532),
		new Location(102215, 103159, -3520),
		new Location(102132, 103105, -3513),
		new Location(102435, 103184, -3515),
		new Location(102352, 103130, -3522),
		new Location(102269, 103076, -3533),
		new Location(102186, 103022, -3541));
	
	
	
	private const int CLAN_MIN_LEVEL = 3;
	private const int CLAN_MEMBER_MIN_LEVEL = 40;
	private const int ADENA_TO_RESTART_GAME = 10000;
	
	public Q00501_ProofOfClanAlliance()
	{
		Id=501;
		addStartNpc(SIR_KRISTOF_RODEMAI, STATUE_OF_OFFERING);
		addTalkId(SIR_KRISTOF_RODEMAI, STATUE_OF_OFFERING, ATHREA, KALIS);
		addKillId(OEL_MAHUM_WITCH_DOCTOR, HARIT_LIZARDMAN_SHAMAN, VANOR_SILENOS_SHAMAN, BOX_OF_ATHREA_1, BOX_OF_ATHREA_2, BOX_OF_ATHREA_3, BOX_OF_ATHREA_4, BOX_OF_ATHREA_5);
		registerQuestItems(ANTIDOTE_RECIPE_LIST, VOUCHER_OF_FAITH, HERB_OF_HARIT, HERB_OF_VANOR, HERB_OF_OEL_MAHUM, BLOOD_OF_EVA, ATHREAS_COIN, SYMBOL_OF_LOYALTY);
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
			case "30756-06.html":
			case "30756-08.html":
			case "30757-05.html":
			case "30758-02.html":
			case "30758-04.html":
			case "30759-02.html":
			case "30759-04.html":
			{
				htmltext = evt;
				break;
			}
			case "30756-07.html":
			{
				if (qs.isCreated() && player.isClanLeader() && (player.getClan().getLevel() == CLAN_MIN_LEVEL))
				{
					qs.startQuest();
					qs.setMemoState(1);
					htmltext = evt;
				}
				break;
			}
			case "30757-04.html":
			{
				if (getRandom(10) > 5)
				{
					if (qs.getInt("flag") != 2501)
					{
						giveItems(player, SYMBOL_OF_LOYALTY, 1);
						qs.set("flag", 2501);
					}
					
					htmltext = evt;
				}
				else
				{
					npc.setTarget(player);
					npc.doCast(DIE_YOU_FOOL.getSkill());
					startScriptTimer("SYMBOL_OF_LOYALTY", 4000, npc, player);
					htmltext = "30757-03.html";
				}
				break;
			}
			case "30758-03.html":
			{
				QuestState lqs = getLeaderQuestState(player, getName());
				if (lqs != null)
				{
					if (npc.getSummonedNpcCount() < 4)
					{
						lqs.setMemoState(4);
						lqs.set("flag", 0);
						npc.setScriptValue(0);
						foreach (Location loc in LOCS)
						{
							Npc box = addSpawn(npc, getRandom(BOX_OF_ATHREA_1, BOX_OF_ATHREA_5), loc, false, 300000);
							box.disableCoreAI(true);
							box.setRandomWalking(false);
						}
						
						htmltext = evt;
					}
					else
					{
						htmltext = "30758-03a.html";
					}
				}
				break;
			}
			case "30758-07.html":
			{
				if (player.getAdena() >= ADENA_TO_RESTART_GAME)
				{
					if (npc.getSummonedNpcCount() < 4)
					{
						takeItems(player, Inventory.ADENA_ID, ADENA_TO_RESTART_GAME);
					}
					
					htmltext = evt;
				}
				else
				{
					htmltext = "30758-06.html";
				}
				break;
			}
			case "30759-03.html":
			{
				if (qs.isMemoState(1))
				{
					qs.setCond(2, true);
					qs.setMemoState(2);
					htmltext = evt;
				}
				break;
			}
			case "30759-07.html":
			{
				if (qs.isMemoState(2) && (getQuestItemsCount(player, SYMBOL_OF_LOYALTY) >= 3))
				{
					takeItems(player, SYMBOL_OF_LOYALTY, -1);
					giveItems(player, ANTIDOTE_RECIPE_LIST, 1);
					npc.setTarget(player);
					npc.doCast(POISON_OF_DEATH.getSkill());
					qs.setCond(3, true);
					qs.setMemoState(3);
					htmltext = evt;
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return;
		}
		
		switch (evt)
		{
			case "SYMBOL_OF_LOYALTY":
			{
				if (player.isDead() && (qs.getInt("flag") != 2501))
				{
					giveItems(player, SYMBOL_OF_LOYALTY, 1);
					qs.set("flag", 2501);
				}
				break;
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		QuestState lqs = getLeaderQuestState(player, getName());
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case SIR_KRISTOF_RODEMAI:
			{
				if (qs.isCreated())
				{
					if (player.isClanLeader())
					{
						int clanLevel = player.getClan().getLevel();
						if (clanLevel < CLAN_MIN_LEVEL)
						{
							htmltext = "30756-01.html";
						}
						else if (clanLevel == CLAN_MIN_LEVEL)
						{
							if (hasQuestItems(player, ALLIANCE_MANIFESTO))
							{
								htmltext = "30756-03.html";
							}
							else
							{
								htmltext = "30756-04.html";
							}
						}
						else
						{
							htmltext = "30756-02.html";
						}
					}
					else
					{
						htmltext = "30756-05.html";
					}
				}
				else if (qs.isStarted())
				{
					if (qs.isMemoState(6) && hasQuestItems(player, VOUCHER_OF_FAITH))
					{
						takeItems(player, VOUCHER_OF_FAITH, -1);
						giveItems(player, ALLIANCE_MANIFESTO, 1);
						addExpAndSp(player, 0, 120000);
						qs.exitQuest(false);
						htmltext = "30756-09.html";
					}
					else
					{
						htmltext = "30756-10.html";
					}
				}
				break;
			}
			case STATUE_OF_OFFERING:
			{
				if ((lqs != null) && lqs.isMemoState(2))
				{
					if (!player.isClanLeader())
					{
						if (player.getLevel() >= CLAN_MEMBER_MIN_LEVEL)
						{
							htmltext = (qs.getInt("flag") != 2501) ? "30757-01.html" : "30757-01b.html";
						}
						else
						{
							htmltext = "30757-02.html";
						}
					}
					else
					{
						htmltext = "30757-01a.html";
					}
				}
				else
				{
					htmltext = "30757-06.html";
				}
				break;
			}
			case ATHREA:
			{
				if (lqs != null)
				{
					switch (lqs.getMemoState())
					{
						case 3:
						{
							Player leader = lqs.getPlayer();
							if (hasQuestItems(leader, ANTIDOTE_RECIPE_LIST) && !hasQuestItems(leader, BLOOD_OF_EVA))
							{
								lqs.set("flag", 0);
								htmltext = "30758-01.html";
							}
							break;
						}
						case 4:
						{
							if (lqs.getInt("flag") < 4)
							{
								htmltext = "30758-05.html";
							}
							else
							{
								giveItems(player, BLOOD_OF_EVA, 1);
								lqs.setMemoState(5);
								htmltext = "30758-08.html";
							}
							break;
						}
						case 5:
						{
							htmltext = "30758-09.html";
							break;
						}
					}
				}
				break;
			}
			case KALIS:
			{
				int memoState = qs.getMemoState();
				if ((memoState == 1) && !hasQuestItems(player, SYMBOL_OF_LOYALTY))
				{
					htmltext = "30759-01.html";
				}
				else if ((memoState == 2) && (getQuestItemsCount(player, SYMBOL_OF_LOYALTY) < 3))
				{
					htmltext = "30759-05.html";
				}
				else if ((getQuestItemsCount(player, SYMBOL_OF_LOYALTY) >= 3) && !hasAbnormal(player))
				{
					htmltext = "30759-06.html";
				}
				else if ((memoState == 5) && hasQuestItems(player, BLOOD_OF_EVA, HERB_OF_VANOR, HERB_OF_HARIT, HERB_OF_OEL_MAHUM) && hasAbnormal(player))
				{
					giveItems(player, VOUCHER_OF_FAITH, 1);
					giveItems(player, POTION_OF_RECOVERY, 1);
					takeItems(player, BLOOD_OF_EVA, -1);
					takeItems(player, ANTIDOTE_RECIPE_LIST, -1);
					takeItems(player, HERB_OF_OEL_MAHUM, -1);
					takeItems(player, HERB_OF_HARIT, -1);
					takeItems(player, HERB_OF_VANOR, -1);
					qs.setCond(4, true);
					qs.setMemoState(6);
					htmltext = "30759-08.html";
				}
				else if ((memoState >= 3) && (memoState < 6) && !hasAbnormal(player))
				{
					takeItems(player, ANTIDOTE_RECIPE_LIST, -1);
					qs.setMemoState(1);
					htmltext = "30759-09.html";
				}
				else if ((memoState >= 3) && (memoState < 6) && !hasQuestItems(player, BLOOD_OF_EVA, HERB_OF_VANOR, HERB_OF_HARIT, HERB_OF_OEL_MAHUM) && hasAbnormal(player))
				{
					htmltext = "30759-10.html";
				}
				else if (memoState == 6)
				{
					htmltext = "30759-11.html";
				}
				else if ((lqs != null) && !player.isClanLeader())
				{
					htmltext = "30759-12.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	protected override QuestState getRandomPartyMemberState(Player player, int condition, int playerChance, Npc target)
	{
		if ((player == null) || (playerChance < 1))
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if (!player.isInParty())
		{
			if (!LocationUtil.checkIfInRange(1500, player, target, true))
			{
				return null;
			}
			
			return qs;
		}
		
		List<QuestState> candidates = new();
		if ((qs != null) && (playerChance > 0))
		{
			for (int i = 0; i < playerChance; i++)
			{
				candidates.Add(qs);
			}
		}
		
		foreach (Player member in player.getParty().getMembers())
		{
			if (member == player)
			{
				continue;
			}
			
			qs = getQuestState(member, false);
			if (qs != null)
			{
				candidates.Add(qs);
			}
		}
		
		qs = getRandomEntry(candidates);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, qs.getPlayer(), target, true))
		{
			return null;
		}
		
		return qs;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		if (isSummon)
		{
			return;
		}
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		Player player = qs.getPlayer();
		QuestState lqs = getLeaderQuestState(player, getName());
		if (lqs == null)
		{
			return;
		}
		
		switch (npc.getId())
		{
			case OEL_MAHUM_WITCH_DOCTOR:
			{
				int memoState = lqs.getMemoState();
				if ((memoState >= 3) && (memoState < 6) && (getRandom(10) == 1))
				{
					giveItemRandomly(player, npc, HERB_OF_OEL_MAHUM, 1, 0, 1, true);
				}
				break;
			}
			case HARIT_LIZARDMAN_SHAMAN:
			{
				int memoState = lqs.getMemoState();
				if ((memoState >= 3) && (memoState < 6) && (getRandom(10) == 1))
				{
					giveItemRandomly(player, npc, HERB_OF_HARIT, 1, 0, 1, true);
				}
				break;
			}
			case VANOR_SILENOS_SHAMAN:
			{
				int memoState = lqs.getMemoState();
				if ((memoState >= 3) && (memoState < 6) && (getRandom(10) == 1))
				{
					giveItemRandomly(player, npc, HERB_OF_VANOR, 1, 0, 1, true);
				}
				break;
			}
			case BOX_OF_ATHREA_1:
			case BOX_OF_ATHREA_2:
			case BOX_OF_ATHREA_3:
			case BOX_OF_ATHREA_4:
			case BOX_OF_ATHREA_5:
			{
				Npc summoner = npc.Summoner;
				if ((summoner != null) && lqs.isMemoState(4))
				{
					Npc arthea = summoner;
					int flag = lqs.getInt("flag");
					if (((flag == 3) && arthea.isScriptValue(15)) || ((flag == 2) && arthea.isScriptValue(14)) || ((flag == 1) && arthea.isScriptValue(13)) || ((flag == 0) && arthea.isScriptValue(12)) || ((flag < 4) && (getRandom(4) == 0)))
					{
						lqs.set("flag", flag + 1);
						npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.BINGO));
					}
					
					arthea.setScriptValue(arthea.getScriptValue() + 1);
				}
				break;
			}
		}
	}
	
	
	private static bool hasAbnormal(Player player)
	{
		return player.isAffectedBySkill(4082);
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
