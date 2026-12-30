#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00355_FamilyHonor : Quest
{
	
	private const int GALIBREDO = 30181;
	private const int PATRIN = 30929;
	
	
	private const int GALFREDO_ROMERS_BUST = 4252;
	private const int SCULPTOR_BERONA = 4350;
	private const int ANCIENT_STATUE_PROTOTYPE = 4351;
	private const int ANCIENT_STATUE_ORIGINAL = 4352;
	private const int ANCIENT_STATUE_REPLICA = 4353;
	private const int ANCIENT_STATUE_FORGERY = 4354;
	
	
	private const int MIN_LEVEL = 36;
	
	private static readonly Dictionary<int, DropInfo> MOBS = new();
	static Q00355_FamilyHonor()
 {
		MOBS.Add(20767, new DropInfo(560, 684)); 
		MOBS.Add(20768, new DropInfo(530, 650)); 
		MOBS.Add(20769, new DropInfo(420, 516)); 
		MOBS.Add(20770, new DropInfo(440, 560)); 
	}
	
	public Q00355_FamilyHonor()
	{
		Id=355;
		addStartNpc(GALIBREDO);
		addTalkId(GALIBREDO, PATRIN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(GALFREDO_ROMERS_BUST);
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
			case "30181-02.htm":
			case "30181-09.html":
			case "30929-01.html":
			case "30929-02.html":
			{
				htmltext = evt;
				break;
			}
			case "30181-03.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "30181-06.html":
			{
				long galfredoRomersBustCount = getQuestItemsCount(player, GALFREDO_ROMERS_BUST);
				if (galfredoRomersBustCount < 1)
				{
					htmltext = evt;
				}
				else if (galfredoRomersBustCount >= 100)
				{
					giveAdena(player, (galfredoRomersBustCount * 120) + 7800, true);
					takeItems(player, GALFREDO_ROMERS_BUST, -1);
					htmltext = "30181-07.html";
				}
				else
				{
					giveAdena(player, (galfredoRomersBustCount * 120) + 2800, true);
					takeItems(player, GALFREDO_ROMERS_BUST, -1);
					htmltext = "30181-08.html";
				}
				break;
			}
			case "30181-10.html":
			{
				long galfredoRomersBustCount = getQuestItemsCount(player, GALFREDO_ROMERS_BUST);
				if (galfredoRomersBustCount > 0)
				{
					giveAdena(player, galfredoRomersBustCount * 120, true);
				}
				
				takeItems(player, GALFREDO_ROMERS_BUST, -1);
				qs.exitQuest(true, true);
				htmltext = evt;
				break;
			}
			case "30929-03.html":
			{
				int random = getRandom(100);
				if (hasQuestItems(player, SCULPTOR_BERONA))
				{
					if (random < 2)
					{
						giveItems(player, ANCIENT_STATUE_PROTOTYPE, 1);
						htmltext = evt;
					}
					else if (random < 32)
					{
						giveItems(player, ANCIENT_STATUE_ORIGINAL, 1);
						htmltext = "30929-04.html";
					}
					else if (random < 62)
					{
						giveItems(player, ANCIENT_STATUE_REPLICA, 1);
						htmltext = "30929-05.html";
					}
					else if (random < 77)
					{
						giveItems(player, ANCIENT_STATUE_FORGERY, 1);
						htmltext = "30929-06.html";
					}
					else
					{
						htmltext = "30929-07.html";
					}
					
					takeItems(player, SCULPTOR_BERONA, 1);
				}
				else
				{
					htmltext = "30929-08.html";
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
		if (qs.isCreated())
		{
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "30181-01.htm" : "30181-04.html";
		}
		else if (qs.isStarted())
		{
			if (npc.getId() == GALIBREDO)
			{
				if (hasQuestItems(player, SCULPTOR_BERONA))
				{
					htmltext = "30181-11.html";
				}
				else
				{
					htmltext = "30181-05.html";
				}
			}
			else
			{
				htmltext = "30929-01.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(killer, -1, 1, npc);
		if ((qs == null) || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		Player rewarded = qs.getPlayer();
		DropInfo info = MOBS[npc.getId()];
		int random = getRandom(1000);
		if (random < info.getFirstChance())
		{
			giveItemRandomly(rewarded, npc, GALFREDO_ROMERS_BUST, 1, 0, 1, true);
		}
		else if (random < info.getSecondChance())
		{
			giveItemRandomly(rewarded, npc, SCULPTOR_BERONA, 1, 0, 1, true);
		}
	}
	
	internal class DropInfo
	{
		public int _firstChance;
		public int _secondChance;
		
		public DropInfo(int firstChance, int secondChance)
		{
			_firstChance = firstChance;
			_secondChance = secondChance;
		}
		
		public int getFirstChance()
		{
			return _firstChance;
		}
		
		public int getSecondChance()
		{
			return _secondChance;
		}
	}
}
