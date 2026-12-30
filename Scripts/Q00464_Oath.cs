#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00464_Oath : Quest
{
	
	private static readonly int[][] NPC =
	{
		
		new int[] { 32596,	0, 0, 0 },
		new int[] { 30657,	15449, 17696, 42910 },
		new int[] { 30839, 189377, 21692, 52599 },
		new int[] { 30899,	249180, 28542, 69210 },
		new int[] { 31350, 249180, 28542, 69210 },
		new int[] { 30539,	19408, 47062, 169442 },
		new int[] { 30297,	24146, 58551, 210806 },
		new int[] { 31960,	15449, 17696, 42910 },
		new int[] { 31588,	15449, 17696, 42910 }
	};
	
	
	
	private static readonly Dictionary<int, string> PAGES = new();
	static Q00464_Oath(){
		PAGES.Add(32596, "director_sophia_q0464_");
		PAGES.Add(30657, "cardinal_seresin_q0464_");
		PAGES.Add(30839, "trader_holly_q0464_");
		PAGES.Add(30899, "gatekeeper_flauen_q0464_");
		PAGES.Add(31350, "falsepriest_dominic_q0464_");
		PAGES.Add(30539, "chichirin_q0464_");
		PAGES.Add(30297, "master_tobias_q0464_");
		PAGES.Add(31960, "blacksmith_buryun_q0464_");
		PAGES.Add(31588, "saint_agnes_q0464_");
	
		MOBS.Add(22799, 9);
		MOBS.Add(22794, 6);
		MOBS.Add(22800, 10);
		MOBS.Add(22796, 9);
		MOBS.Add(22798, 9);
		MOBS.Add(22795, 8);
		MOBS.Add(22797, 7);
		MOBS.Add(22789, 5);
		MOBS.Add(22791, 4);
		MOBS.Add(22790, 5);
		MOBS.Add(22792, 4);
		MOBS.Add(22793, 5);
	}
	
	
	private const int STRONGBOX = 15537;
	private const int BOOK = 15538;
	private const int BOOK2 = 15539;
	
	
	private const int MIN_LEVEL = 82;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	
	
	public Q00464_Oath()
	{
		Id=464;
		foreach (int[] npc in NPC)
		{
			addTalkId(npc[0]);
		}
		
		addKillId(MOBS.Keys.ToArray());
		addItemTalkId(STRONGBOX);
		registerQuestItems(BOOK, BOOK2);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return null;
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "director_sophia_q0464_04.html":
			{
				if (!hasQuestItems(player, BOOK))
				{
					return getNoQuestMsg(player);
				}
				
				int cond = getRandom(2, 9);
				qs.set("npc", Convert.ToString(NPC[cond - 1][0]));
				qs.setCond(cond, true);
				takeItems(player, BOOK, 1);
				giveItems(player, BOOK2, 1);
				switch (cond)
				{
					case 2:
					{
						htmltext = "director_sophia_q0464_04.html";
						break;
					}
					case 3:
					{
						htmltext = "director_sophia_q0464_04a.html";
						break;
					}
					case 4:
					{
						htmltext = "director_sophia_q0464_04b.html";
						break;
					}
					case 5:
					{
						htmltext = "director_sophia_q0464_04c.html";
						break;
					}
					case 6:
					{
						htmltext = "director_sophia_q0464_04d.html";
						break;
					}
					case 7:
					{
						htmltext = "director_sophia_q0464_04e.html";
						break;
					}
					case 8:
					{
						htmltext = "director_sophia_q0464_04f.html";
						break;
					}
					case 9:
					{
						htmltext = "director_sophia_q0464_04g.html";
						break;
					}
				}
				break;
			}
			case "end_quest":
			{
				if (!hasQuestItems(player, BOOK2))
				{
					return getNoQuestMsg(player);
				}
				
				int i = qs.getCond() - 1;
				addExpAndSp(player, NPC[i][1], NPC[i][2]);
				giveAdena(player, NPC[i][3], true);
				qs.exitQuest(QuestFinishType.DAILY, true);
				htmltext = PAGES[npc.getId()] + "02.html";
				break;
			}
			case "director_sophia_q0464_02.html":
			case "director_sophia_q0464_03.html":
			{
				break;
			}
			default:
			{
				htmltext = null;
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isStarted())
		{
			int npcId = npc.getId();
			if (npcId == NPC[0][0])
			{
				switch (qs.getCond())
				{
					case 1:
					{
						htmltext = "director_sophia_q0464_01.html";
						break;
					}
					case 2:
					{
						htmltext = "director_sophia_q0464_05.html";
						break;
					}
					case 3:
					{
						htmltext = "director_sophia_q0464_05a.html";
						break;
					}
					case 4:
					{
						htmltext = "director_sophia_q0464_05b.html";
						break;
					}
					case 5:
					{
						htmltext = "director_sophia_q0464_05c.html";
						break;
					}
					case 6:
					{
						htmltext = "director_sophia_q0464_05d.html";
						break;
					}
					case 7:
					{
						htmltext = "director_sophia_q0464_05e.html";
						break;
					}
					case 8:
					{
						htmltext = "director_sophia_q0464_05f.html";
						break;
					}
					case 9:
					{
						htmltext = "director_sophia_q0464_05g.html";
						break;
					}
				}
			}
			else if ((qs.getCond() > 1) && (qs.getInt("npc") == npcId))
			{
				htmltext = PAGES[npcId] + "01.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override string onItemTalk(Item item, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		bool startQuest = false;
		switch (qs.getState())
		{
			case Phase.CREATED:
			{
				startQuest = true;
				break;
			}
			case Phase.STARTED:
			{
				htmltext = "strongbox_of_promise_q0464_06.html";
				break;
			}
			case Phase.COMPLETED:
			{
				if (qs.isNowAvailable())
				{
					qs.setState(Phase.CREATED);
					startQuest = true;
				}
				else
				{
					htmltext = "strongbox_of_promise_q0464_07.html";
				}
				break;
			}
		}
		
		if (startQuest)
		{
			if (player.getLevel() >= MIN_LEVEL)
			{
				qs.startQuest();
				takeItems(player, STRONGBOX, 1);
				giveItems(player, BOOK, 1);
				htmltext = "strongbox_of_promise_q0464_05.htm";
			}
			else
			{
				htmltext = "strongbox_of_promise_q0464_04.htm";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		if (getRandom(1000) < MOBS[npc.getId()])
		{
			npc.dropItem(killer, STRONGBOX, 1);
		}
	}
}
