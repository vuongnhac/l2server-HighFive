#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00371_ShrieksOfGhosts : Quest
{
	
	private const int REVA = 30867;
	private const int PATRIN = 30929;
	
	
	private const int ANCIENT_ASH_URN = 5903;
	private const int ANCIENT_PORCELAIN = 6002;
	private const int ANCIENT_PORCELAIN_EXCELLENT = 6003;
	private const int ANCIENT_PORCELAIN_HIGH_QUALITY = 6004;
	private const int ANCIENT_PORCELAIN_LOW_QUALITY = 6005;
	private const int ANCIENT_PORCELAIN_LOWEST_QUALITY = 6006;
	
	
	private const int MIN_LEVEL = 59;
	
	private const int HALLATES_COMMANDER = 20824;
	private static readonly Dictionary<int, DropInfo> MOBS = new();
	static Q00371_ShrieksOfGhosts()
 {
		MOBS.Add(20818, new DropInfo(350, 400)); 
		MOBS.Add(20820, new DropInfo(583, 673)); 
		MOBS.Add(HALLATES_COMMANDER, new DropInfo(458, 538));
	}
	
	public Q00371_ShrieksOfGhosts()
	{
		Id=371;
		addStartNpc(REVA);
		addTalkId(REVA, PATRIN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(ANCIENT_ASH_URN);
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
			case "30867-02.htm":
			{
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "30867-05.html":
			{
				long ancientAshUrnCount = getQuestItemsCount(player, ANCIENT_ASH_URN);
				if (ancientAshUrnCount < 1)
				{
					htmltext = evt;
				}
				else if (ancientAshUrnCount < 100)
				{
					giveAdena(player, (ancientAshUrnCount * 1000) + 15000, true);
					takeItems(player, ANCIENT_ASH_URN, -1);
					htmltext = "30867-06.html";
				}
				else
				{
					giveAdena(player, (ancientAshUrnCount * 1000) + 37700, true);
					takeItems(player, ANCIENT_ASH_URN, -1);
					htmltext = "30867-07.html";
				}
				break;
			}
			case "30867-08.html":
			case "30929-01.html":
			case "30929-02.html":
			{
				htmltext = evt;
				break;
			}
			case "30867-09.html":
			{
				giveAdena(player, getQuestItemsCount(player, ANCIENT_ASH_URN) * 1000, true);
				qs.exitQuest(true, true);
				htmltext = "30867-09.html";
				break;
			}
			case "30929-03.html":
			{
				if (!hasQuestItems(player, ANCIENT_PORCELAIN))
				{
					htmltext = evt;
				}
				else
				{
					int random = getRandom(100);
					if (random < 2)
					{
						giveItems(player, ANCIENT_PORCELAIN_EXCELLENT, 1);
						htmltext = "30929-04.html";
					}
					else if (random < 32)
					{
						giveItems(player, ANCIENT_PORCELAIN_HIGH_QUALITY, 1);
						htmltext = "30929-05.html";
					}
					else if (random < 62)
					{
						giveItems(player, ANCIENT_PORCELAIN_LOW_QUALITY, 1);
						htmltext = "30929-06.html";
					}
					else if (random < 77)
					{
						giveItems(player, ANCIENT_PORCELAIN_LOWEST_QUALITY, 1);
						htmltext = "30929-07.html";
					}
					else
					{
						htmltext = "30929-08.html";
					}
					
					takeItems(player, ANCIENT_PORCELAIN, 1);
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
			htmltext = (player.getLevel() >= MIN_LEVEL) ? "30867-01.htm" : "30867-03.html";
		}
		else if (qs.isStarted())
		{
			if (npc.getId() == REVA)
			{
				htmltext = hasQuestItems(player, ANCIENT_PORCELAIN) ? "30867-04.html" : "30867-10.html";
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
		
		int npcId = npc.getId();
		QuestState qs = (npcId == HALLATES_COMMANDER) ? getQuestState(killer, false) : getRandomPartyMemberState(killer, -1, 1, npc);
		if ((qs == null) || !qs.isStarted() || !LocationUtil.checkIfInRange(1500, npc, killer, true))
		{
			return;
		}
		
		Player rewarded = qs.getPlayer();
		DropInfo info = MOBS[npcId];
		int random = getRandom(1000);
		if (random < info.getFirstChance())
		{
			giveItemRandomly(rewarded, npc, ANCIENT_ASH_URN, 1, 0, 1, true);
		}
		else if (random < info.getSecondChance())
		{
			giveItemRandomly(rewarded, npc, ANCIENT_PORCELAIN, 1, 0, 1, true);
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
