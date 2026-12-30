#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00616_MagicalPowerOfFirePart2 : Quest
{
	
	private const int UDAN = 31379;
	private const int KETRA_TOTEM = 31558;
	
	
	private const int NASTRON = 25306;
	
	
	private const int RED_TOTEM = 7243;
	private const int NASTRON_HEART = 7244;
	
	
	private const int MIN_LEVEL = 75;
	
	public Q00616_MagicalPowerOfFirePart2()
	{
		Id=616;
		addStartNpc(UDAN);
		addTalkId(UDAN, KETRA_TOTEM);
		addKillId(NASTRON);
		registerQuestItems(RED_TOTEM, NASTRON_HEART);
		
		}
 public override void Initialize(){ long test = Scene.Globals.getLong("Q00616_respawn", 0);
		long remain = test != 0 ? test - UtcMillis() : 0;
		if (remain > 0)
		{
			startScriptTimer("spawn_npc", remain);
		}
		else
		{
			spawnKetraTotem();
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
		
		if (evt.Equals("31379-02.html"))
		{
			if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL) || !hasQuestItems(player, RED_TOTEM))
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
			if (!hasQuestItems(player, NASTRON_HEART))
			{
				return "31379-07.html";
			}
			
			addExpAndSp(player, 10000, 0);
			qs.exitQuest(true, true);
			return "31379-06.html";
		}
		
		if (evt.Equals("spawn_totem"))
		{
			return hasQuestItems(player, RED_TOTEM) ? spawnNastron(npc, qs) : "31558-04.html";
		}
		
		return null;
	}
	
	
	public override void onTimerEvent(string evt, Npc npc, Player player)
	{
		if (evt.Equals("despawn_nastron"))
		{
			npc.broadcastPacket(new NpcSay(npc, ChatType.NPC_GENERAL, NpcStringId.THE_POWER_OF_CONSTRAINT_IS_GETTING_WEAKER_YOUR_RITUAL_HAS_FAILED));
			npc.deleteMe();
			spawnKetraTotem();
		}
		
		if (evt.Equals("spawn_npc"))
		{
			spawnKetraTotem();
		}
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		int npcId = npc.getId();
		string htmltext = getNoQuestMsg(player);
		if (npcId == UDAN)
		{
			if (qs.isCreated())
			{
				if (player.getLevel() < MIN_LEVEL)
				{
					htmltext = "31379-00b.html";
				}
				else
				{
					htmltext = hasQuestItems(player, RED_TOTEM) ? "31379-01.htm" : "31379-00a.html";
				}
			}
			else if (qs.isStarted())
			{
				if (qs.isCond(1))
				{
					htmltext = "31379-03.html";
				}
				else
				{
					htmltext = hasQuestItems(player, NASTRON_HEART) ? "31379-04.html" : "31379-05.html";
				}
			}
		}
		else if ((npcId == KETRA_TOTEM) && qs.isStarted())
		{
			switch (qs.getCond())
			{
				case 1:
				{
					htmltext = "31558-01.html";
					break;
				}
				case 2:
				{
					htmltext = spawnNastron(npc, qs);
					break;
				}
				case 3:
				{
					htmltext = "31558-05.html";
					break;
				}
			}
		}
		
		return htmltext;
	}
	
	
	public override void actionForEachPlayer(Player player, Npc npc, bool isSummon)
	{
		if (npc.getId() != NASTRON)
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
			takeItems(player, RED_TOTEM, 1);
		}
		
		if (!hasQuestItems(player, NASTRON_HEART))
		{
			giveItems(player, NASTRON_HEART, 1);
		}
		
		qs.setCond(3, true);
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		int respawnDelay = getRandom((int) (43200000 * 1.0), (int) (129600000 * 1.0));
		cancelScriptTimer("despawn_nastron", npc);
		Scene.Globals.set("Q00616_respawn", Convert.ToString(UtcMillis() + respawnDelay));
		startScriptTimer("spawn_npc", respawnDelay);
		executeForEachPlayer(killer, npc, isSummon, true, false);
	}
	
	private string spawnNastron(Npc npc, QuestState qs)
	{
		if (hasScriptTimer("spawn_npc"))
		{
			return "31558-03.html";
		}
		
		if (qs.isCond(1))
		{
			takeItems(qs.getPlayer(), RED_TOTEM, 1);
			qs.setCond(2, true);
		}
		
		npc.deleteMe();
		Npc nastron = addSpawn(NASTRON, 142528, -82528, -6496, 0, false, 0);
		nastron.broadcastPacket(new NpcSay(nastron, ChatType.NPC_GENERAL, NpcStringId.THE_MAGICAL_POWER_OF_FIRE_IS_ALSO_THE_POWER_OF_FLAMES_AND_LAVA_IF_YOU_DARE_TO_CONFRONT_IT_ONLY_DEATH_WILL_AWAIT_YOU));
		startScriptTimer("despawn_nastron", 1200000, nastron);
		return "31558-02.html";
	}
	
	private void spawnKetraTotem()
	{
		addSpawn(KETRA_TOTEM, 142368, -82512, -6487, 58000, false, 0, true);
	}
}
