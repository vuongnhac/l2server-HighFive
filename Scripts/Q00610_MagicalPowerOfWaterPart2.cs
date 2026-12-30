#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00610_MagicalPowerOfWaterPart2 : Quest
{
	
	private const int ASEFA = 31372;
	private const int VARKA_TOTEM = 31560;
	
	
	private const int ASHUTAR = 25316;
	
	
	private const int GREEN_TOTEM = 7238;
	private const int ASHUTAR_HEART = 7239;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q00610_MagicalPowerOfWaterPart2()
	{
		Id=610;
		addStartNpc(ASEFA);
		addTalkId(ASEFA, VARKA_TOTEM);
		addKillId(ASHUTAR);
		registerQuestItems(GREEN_TOTEM, ASHUTAR_HEART);
		
		}
 public override void Initialize(){ long test = Scene.Globals.getLong("Q00610_respawn", 0);
		long remain = test != 0 ? test - UtcMillis() : 0;
		if (remain > 0)
		{
			startScriptTimer("spawn_npc", remain);
		}
		else
		{
			spawnVarkaTotem();
		}
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		if (player == null)
		{
			return null;
		}
		
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		if (evt.Equals("31372-02.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, GREEN_TOTEM))
			{
				return null;
			}
			
			qs.startQuest();
			return evt;
		}
		
		if (!qs.isStarted())
		{
			return null;
		}
		
		if (evt.Equals("give_heart"))
		{
			if (!hasQuestItems(player, ASHUTAR_HEART))
			{
				return "31372-07.html";
			}
			
			addExpAndSp(player, 10000, 0);
			qs.exitQuest(true, true);
			return "31372-06.html";
		}
		
		if (evt.Equals("spawn_totem"))
		{
			return hasQuestItems(player, GREEN_TOTEM) ? spawnAshutar(npc, qs) : "31560-04.html";
		}
		
		return null;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("despawn_ashutar"))
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.THE_POWER_OF_CONSTRAINT_IS_GETTING_WEAKER_YOUR_RITUAL_HAS_FAILED));
			npc.deleteMe();
			spawnVarkaTotem();
		}
		
		if (evt.Equals("spawn_npc"))
		{
			spawnVarkaTotem();
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		if (npcId == ASEFA)
		{
			if (qs.isCreated())
			{
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "31372-00b.html";
				}
				else
				{
					htmltext = hasQuestItems(player, GREEN_TOTEM) ? "31372-01.htm" : "31372-00a.html";
				}
			}
			else if (qs.isStarted())
			{
				if (qs.isCond(1))
				{
					htmltext = "31372-03.html";
				}
				else
				{
					htmltext = hasQuestItems(player, ASHUTAR_HEART) ? "31372-04.html" : "31372-05.html";
				}
			}
		}
		else if ((npcId == VARKA_TOTEM) && qs.isStarted())
		{
			switch (qs.getCond())
			{
				case 1:
				{
					htmltext = "31560-01.html";
					break;
				}
				case 2:
				{
					htmltext = spawnAshutar(npc, qs);
					break;
				}
				case 3:
				{
					htmltext = "31560-05.html";
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		if (npc.getId() != ASHUTAR)
		{
			return;
		}
		
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, npc, player, false))
		{
			return;
		}
		
		int cond = qs.getCond();
		if ((cond != 1) && (cond != 2))
		{
			return;
		}
		
		if (cond == 1)
		{
			takeItems(player, GREEN_TOTEM, 1);
		}
		
		if (!hasQuestItems(player, ASHUTAR_HEART))
		{
			giveItems(player, ASHUTAR_HEART, 1);
		}
		
		qs.setCond(3, true);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int respawnDelay = getRandom((int) (43200000 * 1.0), (int) (129600000 * 1.0));
		cancelScriptTimer("despawn_ashutar", npc);
		Scene.Globals.set("Q00610_respawn", Convert.ToString(UtcMillis() + respawnDelay));
		startScriptTimer("spawn_npc", respawnDelay);
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
	
	private string spawnAshutar(Npc npc, QuestState qs)
	{
		if (hasScriptTimer("spawn_npc"))
		{
			return "31560-03.html";
		}
		
		if (qs.isCond(1))
		{
			takeItems(qs.getPlayer(), GREEN_TOTEM, 1);
			qs.setCond(2, true);
		}
		
		npc.deleteMe();
		Npc ashutar = addSpawn(ASHUTAR, 104825, -36926, -1136, 0, false, 0);
		ashutar.broadcastPacket(new NpcSay(ashutar, ChatType.NPC_GENERAL, NpcStringId.THE_MAGICAL_POWER_OF_WATER_COMES_FROM_THE_POWER_OF_STORM_AND_HAIL_IF_YOU_DARE_TO_CONFRONT_IT_ONLY_DEATH_WILL_AWAIT_YOU));
		startScriptTimer("despawn_ashutar", 1200000, ashutar);
		return "31560-02.html";
	}
	
	private void spawnVarkaTotem()
	{
		addSpawn(VARKA_TOTEM, 105452, -36775, -1050, 34000, false, 0, true);
	}
}
