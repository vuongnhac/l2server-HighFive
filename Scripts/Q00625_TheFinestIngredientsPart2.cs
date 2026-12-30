#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00625_TheFinestIngredientsPart2 : Quest
{
	
	private const int JEREMY = 31521;
	private const int YETIS_TABLE = 31542;
	
	
	private const int ICICLE_EMPEROR_BUMBALUMP = 25296;
	
	
	private static readonly ItemHolder SOY_SOURCE_JAR = new ItemHolder(7205, 1);
	
	
	private static readonly ItemHolder FOOD_FOR_BUMBALUMP = new ItemHolder(7209, 1);
	private static readonly ItemHolder SPECIAL_YETI_MEAT = new ItemHolder(7210, 1);
	
	
	private static readonly ItemHolder GREATER_DYE_OF_STR_1 = new ItemHolder(4589, 5);
	private static readonly ItemHolder GREATER_DYE_OF_STR_2 = new ItemHolder(4590, 5);
	private static readonly ItemHolder GREATER_DYE_OF_CON_1 = new ItemHolder(4591, 5);
	private static readonly ItemHolder GREATER_DYE_OF_CON_2 = new ItemHolder(4592, 5);
	private static readonly ItemHolder GREATER_DYE_OF_DEX_1 = new ItemHolder(4593, 5);
	private static readonly ItemHolder GREATER_DYE_OF_DEX_2 = new ItemHolder(4594, 5);
	
	
	private static readonly Location ICICLE_EMPEROR_BUMBALUMP_LOC = new Location(158240, -121536, -2222);
	
	
	private const string ICICLE_EMPEROR_BUMBALUMP_RESPAWN_TIME = "ICICLE_EMPEROR_BUMBALUMP_RESPAWN_TIME";
	private const int MIN_LEVEL = 73;
	
	public Q00625_TheFinestIngredientsPart2()
	{
		Id=625;
		addStartNpc(JEREMY);
		addTalkId(JEREMY, YETIS_TABLE);
		addSpawnId(ICICLE_EMPEROR_BUMBALUMP);
		addKillId(ICICLE_EMPEROR_BUMBALUMP);
		registerQuestItems(FOOD_FOR_BUMBALUMP.getId(), SPECIAL_YETI_MEAT.getId());
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		string htmltext = null;
		if (qs == null)
		{
			return htmltext;
		}
		
		switch (evt)
		{
			case "31521-04.htm":
			{
				if (qs.isCreated() && (player.getLevel() >= MIN_LEVEL) && hasItem(player, SOY_SOURCE_JAR))
				{
					qs.startQuest();
					takeItem(player, SOY_SOURCE_JAR);
					giveItems(player, FOOD_FOR_BUMBALUMP);
					htmltext = evt;
				}
				break;
			}
			case "31521-08.html":
			{
				if (qs.isCond(3))
				{
					if (hasItem(player, SPECIAL_YETI_MEAT))
					{
						int random = getRandom(1000);
						if (random < 167)
						{
							giveItems(player, GREATER_DYE_OF_STR_1);
						}
						else if (random < 334)
						{
							giveItems(player, GREATER_DYE_OF_STR_2);
						}
						else if (random < 501)
						{
							giveItems(player, GREATER_DYE_OF_CON_1);
						}
						else if (random < 668)
						{
							giveItems(player, GREATER_DYE_OF_CON_2);
						}
						else if (random < 835)
						{
							giveItems(player, GREATER_DYE_OF_DEX_1);
						}
						else
						{
							giveItems(player, GREATER_DYE_OF_DEX_2);
						}
						
						qs.exitQuest(true, true);
						htmltext = evt;
					}
					else
					{
						htmltext = "31521-09.html";
					}
				}
				break;
			}
			case "31542-02.html":
			{
				if (qs.isCond(1))
				{
					if (hasItem(player, FOOD_FOR_BUMBALUMP))
					{
						qs.setCond(2, true);
						if (!isBumbalumpSpawned())
						{
							takeItem(player, FOOD_FOR_BUMBALUMP);
							addSpawn(ICICLE_EMPEROR_BUMBALUMP, ICICLE_EMPEROR_BUMBALUMP_LOC);
							htmltext = evt;
						}
						else
						{
							htmltext = "31542-03.html";
						}
					}
					else
					{
						htmltext = "31542-04.html";
					}
				}
				else if (qs.isCond(2))
				{
					if (hasItem(player, FOOD_FOR_BUMBALUMP))
					{
						if (!isBumbalumpSpawned())
						{
							takeItem(player, FOOD_FOR_BUMBALUMP);
							addSpawn(ICICLE_EMPEROR_BUMBALUMP, ICICLE_EMPEROR_BUMBALUMP_LOC);
							htmltext = evt;
						}
						else
						{
							htmltext = "31542-03.html";
						}
					}
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("NPC_TALK"))
		{
			if (isBumbalumpSpawned())
			{
				npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, (npc.Body?.T.Display??npc.Id), NpcStringId.OOOH));
			}
		}
	}
	
	
	public override string onTalk(Npc npc, Player talker)
	{
		QuestState qs = getQuestState(talker, true);
		string htmltext = getNoQuestMsg(talker);
		if (npc.getId() == JEREMY)
		{
			if (qs.isCreated())
			{
				if (talker.getLevel() >= MIN_LEVEL)
				{
					htmltext = hasItem(talker, SOY_SOURCE_JAR) ? "31521-01.htm" : "31521-02.htm";
				}
				else
				{
					htmltext = "31521-03.htm";
				}
			}
			else if (qs.isStarted())
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "31521-05.html";
						break;
					}
					case 2:
					{
						htmltext = "31521-06.html";
						break;
					}
					case 3:
					{
						htmltext = "31521-07.html";
						break;
					}
				}
			}
			else if (qs.isCompleted())
			{
				htmltext = getAlreadyCompletedMsg(talker);
			}
		}
		else
		{
			switch (qs.getCond())
			{
				case 1:
				{
					if (!isBumbalumpSpawned())
					{
						htmltext = "31542-01.html";
					}
					else
					{
						htmltext = "31542-05.html";
					}
					break;
				}
				case 2:
				{
					if (!isBumbalumpSpawned())
					{
						if (hasItem(talker, FOOD_FOR_BUMBALUMP))
						{
							takeItem(talker, FOOD_FOR_BUMBALUMP);
							addSpawn(ICICLE_EMPEROR_BUMBALUMP, ICICLE_EMPEROR_BUMBALUMP_LOC);
							htmltext = "31542-02.html";
						}
						else
						{
							htmltext = "31542-04.html";
						}
					}
					else
					{
						htmltext = "31542-03.html";
					}
					break;
				}
				case 3:
				{
					htmltext = "31542-05.html";
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isCond(2) || !LocationUtil.checkIfInRange(1500, npc, player, true))
		{
			return;
		}
		
		
		takeItem(player, FOOD_FOR_BUMBALUMP);
		giveItems(player, SPECIAL_YETI_MEAT);
		qs.setCond(3, true);
	}
	
	
	public override void onSpawn(Npc npc)
	{
		startScriptTimer("NPC_TALK", 1000 * 1200, npc);
		npc.broadcastPacket(new NpcSay(npc.getObjectId(), ChatType.NPC_GENERAL, (npc.Body?.T.Display??npc.Id), NpcStringId.I_SMELL_SOMETHING_DELICIOUS));
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		executeForEachPlayer(killer, npc, isSummon, true, false);
		
		Scene.Globals.set(ICICLE_EMPEROR_BUMBALUMP_RESPAWN_TIME, UtcMillis() + getRandom((int) (43200000 * 1.0), (int) (129600000 * 1.0)));
	}
	
	private bool isBumbalumpSpawned()
	{
		if (UtcMillis() <= Scene.Globals.getLong(ICICLE_EMPEROR_BUMBALUMP_RESPAWN_TIME, 0))
		{
			return true;
		}
		
		foreach (Npc unit in Scene.Units.Values.Where(n=>!n.isDead()))
		{
			if (unit.getId() == ICICLE_EMPEROR_BUMBALUMP)
			{
				return true;
			}
		}
		
		return false;
	}
}
