#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00325_GrimCollector : Quest
{
	
	private const int GUARD_CURTIZ = 30336;
	private const int VARSAK = 30342;
	private const int SAMED = 30434;
	
	
	private const int ANATOMY_DIAGRAM = 1349;
	private const int ZOMBIE_HEAD = 1350;
	private const int ZOMBIE_HEART = 1351;
	private const int ZOMBIE_LIVER = 1352;
	private const int SKULL = 1353;
	private const int RIB_BONE = 1354;
	private const int SPINE = 1355;
	private const int ARM_BONE = 1356;
	private const int THIGH_BONE = 1357;
	private const int COMPLETE_SKELETON = 1358;
	
	
	private const int MIN_LEVEL = 15;
	
	
	private static readonly Dictionary<int, List<ItemChanceHolder>> MONSTER_DROPS = new();
	static Q00325_GrimCollector()
 {
		MONSTER_DROPS.Add(20026, Arrays.asList(new ItemChanceHolder(ZOMBIE_HEAD, 30), new ItemChanceHolder(ZOMBIE_HEART, 50), new ItemChanceHolder(ZOMBIE_LIVER, 75)));
		MONSTER_DROPS.Add(20029, Arrays.asList(new ItemChanceHolder(ZOMBIE_HEAD, 30), new ItemChanceHolder(ZOMBIE_HEART, 52), new ItemChanceHolder(ZOMBIE_LIVER, 75)));
		MONSTER_DROPS.Add(20035, Arrays.asList(new ItemChanceHolder(SKULL, 5), new ItemChanceHolder(RIB_BONE, 15), new ItemChanceHolder(SPINE, 29), new ItemChanceHolder(THIGH_BONE, 79)));
		MONSTER_DROPS.Add(20042, Arrays.asList(new ItemChanceHolder(SKULL, 6), new ItemChanceHolder(RIB_BONE, 19), new ItemChanceHolder(ARM_BONE, 69), new ItemChanceHolder(THIGH_BONE, 86)));
		MONSTER_DROPS.Add(20045, Arrays.asList(new ItemChanceHolder(SKULL, 9), new ItemChanceHolder(SPINE, 59), new ItemChanceHolder(ARM_BONE, 77), new ItemChanceHolder(THIGH_BONE, 97)));
		MONSTER_DROPS.Add(20051, Arrays.asList(new ItemChanceHolder(SKULL, 9), new ItemChanceHolder(RIB_BONE, 59), new ItemChanceHolder(SPINE, 79), new ItemChanceHolder(ARM_BONE, 100)));
		MONSTER_DROPS.Add(20457, Arrays.asList(new ItemChanceHolder(ZOMBIE_HEAD, 40), new ItemChanceHolder(ZOMBIE_HEART, 60), new ItemChanceHolder(ZOMBIE_LIVER, 80)));
		MONSTER_DROPS.Add(20458, Arrays.asList(new ItemChanceHolder(ZOMBIE_HEAD, 40), new ItemChanceHolder(ZOMBIE_HEART, 70), new ItemChanceHolder(ZOMBIE_LIVER, 100)));
		MONSTER_DROPS.Add(20514, Arrays.asList(new ItemChanceHolder(SKULL, 6), new ItemChanceHolder(RIB_BONE, 21), new ItemChanceHolder(SPINE, 30), new ItemChanceHolder(ARM_BONE, 31), new ItemChanceHolder(THIGH_BONE, 64)));
		MONSTER_DROPS.Add(20515, Arrays.asList(new ItemChanceHolder(SKULL, 5), new ItemChanceHolder(RIB_BONE, 20), new ItemChanceHolder(SPINE, 31), new ItemChanceHolder(ARM_BONE, 33), new ItemChanceHolder(THIGH_BONE, 69)));
	}
	
	public Q00325_GrimCollector()
	{
		Id=325;
		addStartNpc(GUARD_CURTIZ);
		addTalkId(GUARD_CURTIZ, VARSAK, SAMED);
		addKillId(MONSTER_DROPS.Keys.ToArray());
		registerQuestItems(ANATOMY_DIAGRAM, ZOMBIE_HEAD, ZOMBIE_HEART, ZOMBIE_LIVER, SKULL, RIB_BONE, SPINE, ARM_BONE, THIGH_BONE, COMPLETE_SKELETON);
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
			case "guard_curtiz_q0325_03.htm":
			{
				if (qs.isCreated())
				{
					qs.startQuest();
					htmltext = evt;
				}
				break;
			}
			case "assembleSkeleton":
			{
				if (!hasQuestItems(player, SPINE, ARM_BONE, SKULL, RIB_BONE, THIGH_BONE))
				{
					htmltext = "varsak_q0325_02.html";
				}
				else
				{
					takeItems(player, 1, SPINE, ARM_BONE, SKULL, RIB_BONE, THIGH_BONE);
					if (getRandom(5) < 4)
					{
						giveItems(player, COMPLETE_SKELETON, 1);
						htmltext = "varsak_q0325_03.html";
					}
					else
					{
						htmltext = "varsak_q0325_04.html";
					}
				}
				break;
			}
			case "samed_q0325_02.htm":
			{
				htmltext = evt;
				break;
			}
			case "samed_q0325_03.html":
			{
				giveItems(player, ANATOMY_DIAGRAM, 1);
				htmltext = evt;
				break;
			}
			case "samed_q0325_06.html":
			case "samed_q0325_07.html":
			{
				long head = getQuestItemsCount(player, ZOMBIE_HEAD);
				long heart = getQuestItemsCount(player, ZOMBIE_HEART);
				long liver = getQuestItemsCount(player, ZOMBIE_LIVER);
				long skull = getQuestItemsCount(player, SKULL);
				long rib = getQuestItemsCount(player, RIB_BONE);
				long spine = getQuestItemsCount(player, SPINE);
				long arm = getQuestItemsCount(player, ARM_BONE);
				long thigh = getQuestItemsCount(player, THIGH_BONE);
				long complete = getQuestItemsCount(player, COMPLETE_SKELETON);
				long totalCount = (head + heart + liver + skull + rib + spine + arm + thigh + complete);
				if (totalCount > 0)
				{
					long sum = ((head * 30) + (heart * 20) + (liver * 20) + (skull * 100) + (rib * 40) + (spine * 14) + (arm * 14) + (thigh * 14));
					if (totalCount >= 10)
					{
						sum += 1629;
					}
					
					if (complete > 0)
					{
						sum += 543 + (complete * 341);
					}
					
					giveAdena(player, sum, true);
				}
				
				takeItems(player, -1, ZOMBIE_HEAD, ZOMBIE_HEART, ZOMBIE_LIVER, SKULL, RIB_BONE, SPINE, ARM_BONE, THIGH_BONE, COMPLETE_SKELETON);
				
				if (evt.Equals("samed_q0325_06.html"))
				{
					qs.exitQuest(true, true);
				}
				
				htmltext = evt;
				break;
			}
			case "samed_q0325_09.html":
			{
				long complete = getQuestItemsCount(player, COMPLETE_SKELETON);
				if (complete > 0)
				{
					giveAdena(player, ((complete * 341) + 543), true);
					takeItems(player, COMPLETE_SKELETON, -1);
				}
				
				htmltext = evt;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		switch (npc.getId())
		{
			case GUARD_CURTIZ:
			{
				if (qs.isCreated())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "guard_curtiz_q0325_02.htm" : "guard_curtiz_q0325_01.htm";
				}
				else if (qs.isStarted())
				{
					htmltext = hasQuestItems(player, ANATOMY_DIAGRAM) ? "guard_curtiz_q0325_05.html" : "guard_curtiz_q0325_04.html";
				}
				break;
			}
			case VARSAK:
			{
				if (qs.isStarted() && hasQuestItems(player, ANATOMY_DIAGRAM))
				{
					htmltext = "varsak_q0325_01.html";
				}
				break;
			}
			case SAMED:
			{
				if (!qs.isStarted())
				{
					break;
				}
				
				if (!hasQuestItems(player, ANATOMY_DIAGRAM))
				{
					htmltext = "samed_q0325_01.html";
				}
				else if (!hasAtLeastOneQuestItem(player, getRegisteredItemIds()))
				{
					htmltext = "samed_q0325_04.html";
				}
				else if (!hasQuestItems(player, COMPLETE_SKELETON))
				{
					htmltext = "samed_q0325_05.html";
				}
				else
				{
					htmltext = "samed_q0325_08.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		QuestState qs = getQuestState(killer, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		if (!LocationUtil.checkIfInRange(1500, killer, npc, true) || !hasQuestItems(killer, ANATOMY_DIAGRAM))
		{
			return;
		}
		
		int rnd = getRandom(100);
		foreach (ItemChanceHolder drop in MONSTER_DROPS[npc.getId()])
		{
			if (rnd < drop.getChance())
			{
				giveItemRandomly(killer, npc, drop.getId(), 1, 0, 1, true);
				break;
			}
		}
	}
}
