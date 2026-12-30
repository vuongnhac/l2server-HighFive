#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00604_DaimonTheWhiteEyedPart2 : Quest
{
	
	private const int DAIMONS_ALTAR = 31541;
	private const int EYE_OF_ARGOS = 31683;
	
	
	private const int DAIMON_THE_WHITE_EYED = 25290;
	
	
	private const int UNFINISHED_SUMMON_CRYSTAL = 7192;
	private const int SUMMON_CRYSTAL = 7193;
	private const int ESSENCE_OF_DAIMON = 7194;
	
	
	private const int DYE_I2M2_C = 4595; 
	private const int DYE_I2W2_C = 4596; 
	private const int DYE_M2I2_C = 4597; 
	private const int DYE_M2W2_C = 4598; 
	private const int DYE_W2I2_C = 4599; 
	private const int DYE_W2M2_C = 4600; 
	
	
	private static readonly Location DAIMON_THE_WHITE_EYED_LOC = new Location(186320, -43904, -3175);
	
	
	private const string DAIMON_THE_WHITE_EYED_RESPAWN_TIME = "DAIMON_THE_WHITE_EYED_RESPAWN_TIME";
	private const int MIN_LEVEL = 73;
	
	public Q00604_DaimonTheWhiteEyedPart2()
	{
		Id=604;
		addStartNpc(EYE_OF_ARGOS);
		addTalkId(EYE_OF_ARGOS, DAIMONS_ALTAR);
		addSpawnId(DAIMON_THE_WHITE_EYED);
		addKillId(DAIMON_THE_WHITE_EYED);
		registerQuestItems(SUMMON_CRYSTAL, ESSENCE_OF_DAIMON);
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
			case "31683-04.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, UNFINISHED_SUMMON_CRYSTAL))
				{
					break;
				}
				
				takeItems(player, UNFINISHED_SUMMON_CRYSTAL, 1);
				qs.startQuest();
				qs.setMemoState(11);
				giveItems(player, SUMMON_CRYSTAL, 1);
				htmltext = evt;
				break;
			}
			case "31683-07.html":
			{
				if (!qs.isStarted() || !hasQuestItems(player, ESSENCE_OF_DAIMON))
				{
					htmltext = "31683-08.html";
					break;
				}
				
				int reward;
				int random = getRandom(1000);
				takeItems(player, ESSENCE_OF_DAIMON, -1);
				if (random < 167)
				{
					reward = DYE_I2M2_C;
				}
				else if (random < 334)
				{
					reward = DYE_I2W2_C;
				}
				else if (random < 501)
				{
					reward = DYE_M2I2_C;
				}
				else if (random < 668)
				{
					reward = DYE_M2W2_C;
				}
				else if (random < 835)
				{
					reward = DYE_W2I2_C;
				}
				else
				{
					reward = DYE_W2M2_C;
				}
				
				rewardItems(player, reward, 5);
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "31541-02.html":
			{
				if (!qs.isMemoState(11))
				{
					break;
				}
				
				if (!hasQuestItems(player, SUMMON_CRYSTAL))
				{
					htmltext = "31541-04.html";
					break;
				}
				
				if (isDaimonSpawned())
				{
					htmltext = "31541-03.html";
					break;
				}
				
				takeItems(player, SUMMON_CRYSTAL, -1);
				addSpawn(DAIMON_THE_WHITE_EYED, DAIMON_THE_WHITE_EYED_LOC);
				qs.setMemoState(21);
				qs.setCond(2, true);
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if ("DESPAWN".Equals(evt))
		{
			if (isDaimonSpawned())
			{
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, (npc.Body?.T.Display??npc.Id), NpcStringId.CAN_LIGHT_EXIST_WITHOUT_DARKNESS));
				npc.deleteMe();
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			if (player.getLevel() < MIN_LEVEL)
			{
				htmltext = "31683-01.htm";
			}
			else if (!hasQuestItems(player, UNFINISHED_SUMMON_CRYSTAL))
			{
				htmltext = "31683-02.htm";
			}
			else
			{
				htmltext = "31683-03.htm";
			}
		}
		else if (qs.isStarted())
		{
			if (npc.getId() == EYE_OF_ARGOS)
			{
				if (qs.isMemoState(11))
				{
					htmltext = "31683-05.html";
				}
				else if ((qs.getMemoState() >= 22) && hasQuestItems(player, ESSENCE_OF_DAIMON))
				{
					htmltext = "31683-06.html";
				}
				else
				{
					htmltext = "31683-09.html";
				}
			}
			else 
			{
				if (qs.isMemoState(11))
				{
					if (isDaimonSpawned())
					{
						htmltext = "31541-05.html";
					}
					else if (hasQuestItems(player, SUMMON_CRYSTAL))
					{
						htmltext = "31541-01.html";
					}
					else
					{
						htmltext = "31541-04.html";
					}
				}
				else if (qs.isMemoState(21))
				{
					
					if (isDaimonSpawned())
					{
						htmltext = "31541-03.html";
					}
					else
					{
						addSpawn(DAIMON_THE_WHITE_EYED, DAIMON_THE_WHITE_EYED_LOC);
						htmltext = "31541-02.html";
					}
				}
				else if (qs.getMemoState() >= 22)
				{
					htmltext = "31541-05.html";
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("DESPAWN", 1200000, npc);
		npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, (npc.Body?.T.Display??npc.Id), NpcStringId.WHO_IS_CALLING_ME));
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, false);
		
		Scene.Globals.set(DAIMON_THE_WHITE_EYED_RESPAWN_TIME, UtcMillis() + getRandom((int) (43200000 * 1.0), (int) (129600000 * 1.0)));
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return;
		}
		
		int memoState = qs.getMemoState();
		if ((memoState >= 11) && (memoState <= 21) && LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			qs.setCond(3, true);
			qs.setMemoState(22);
			giveItems(player, ESSENCE_OF_DAIMON, 1);
			player.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
		}
	}
	
	private bool isDaimonSpawned()
	{
		if (UtcMillis() <= Scene.Globals.getLong(DAIMON_THE_WHITE_EYED_RESPAWN_TIME, 0))
		{
			return true;
		}
		
		foreach (Npc unit in Scene.Units.Values.Where(n=>!n.isDead()))
		{
			if (unit.getId() == DAIMON_THE_WHITE_EYED)
			{
				return true;
			}
		}
		
		return false;
	}
}
