#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00611_AllianceWithVarkaSilenos : Quest
{
	
	private const int NARAN_ASHANUK = 31378;
	
	
	private const int KETRA_BADGE_SOLDIER = 7226;
	private const int KETRA_BADGE_OFFICER = 7227;
	private const int KETRA_BADGE_CAPTAIN = 7228;
	private const int VALOR_FEATHER = 7229;
	private const int WISDOM_FEATHER = 7230;
	private static readonly int[] KETRA_MARKS =
	{
		7211, 
		7212, 
		7213, 
		7214, 
		7215, 
	};
	private static readonly int[] VARKA_MARKS =
	{
		7221, 
		7222, 
		7223, 
		7224, 
		7225, 
	};
	
	
	private const int MIN_LEVEL = 74;
	private static readonly int[] SOLDIER_BADGE_COUNT =
	{
		100, 
		200, 
		300, 
		300, 
		400, 
	};
	private static readonly int[] OFFICER_BADGE_COUNT =
	{
		0, 
		100, 
		200, 
		300, 
		400, 
	};
	private static readonly int[] CAPTAIN_BADGE_COUNT =
	{
		0, 
		0, 
		100, 
		200, 
		200, 
	};
	
	
	
	private static readonly Dictionary<int, int[]> MOBS = new();
	static Q00611_AllianceWithVarkaSilenos()
 {
		
		MOBS.Add(21324, new int[] { 500, 1, KETRA_BADGE_SOLDIER }); 
		MOBS.Add(21325, new int[] { 500, 1, KETRA_BADGE_SOLDIER }); 
		MOBS.Add(21327, new int[] { 509, 1, KETRA_BADGE_SOLDIER }); 
		MOBS.Add(21328, new int[] { 521, 1, KETRA_BADGE_SOLDIER }); 
		MOBS.Add(21329, new int[] { 519, 1, KETRA_BADGE_SOLDIER }); 
		MOBS.Add(21331, new int[] { 500, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21332, new int[] { 500, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21334, new int[] { 509, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21335, new int[] { 518, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21336, new int[] { 518, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21338, new int[] { 527, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21339, new int[] { 500, 3, KETRA_BADGE_CAPTAIN }); 
		MOBS.Add(21340, new int[] { 500, 3, KETRA_BADGE_CAPTAIN }); 
		MOBS.Add(21342, new int[] { 508, 3, KETRA_BADGE_CAPTAIN }); 
		MOBS.Add(21343, new int[] { 628, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21344, new int[] { 604, 2, KETRA_BADGE_OFFICER }); 
		MOBS.Add(21345, new int[] { 627, 3, KETRA_BADGE_CAPTAIN }); 
		MOBS.Add(21346, new int[] { 604, 3, KETRA_BADGE_CAPTAIN }); 
		MOBS.Add(21347, new int[] { 649, 3, KETRA_BADGE_CAPTAIN }); 
		MOBS.Add(21348, new int[] { 626, 3, KETRA_BADGE_CAPTAIN }); 
		MOBS.Add(21349, new int[] { 626, 3, KETRA_BADGE_CAPTAIN }); 
		
	}
	
	public Q00611_AllianceWithVarkaSilenos()
	{
		Id=611;
		addStartNpc(NARAN_ASHANUK);
		addTalkId(NARAN_ASHANUK);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(KETRA_BADGE_CAPTAIN, KETRA_BADGE_OFFICER, KETRA_BADGE_SOLDIER);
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
			case "31378-12a.html":
			case "31378-12b.html":
			case "31378-25.html":
			{
				break;
			}
			case "31378-04.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				if (hasAtLeastOneQuestItem(player, KETRA_MARKS))
				{
					return "31378-03.htm";
				}
				
				qs.setState(Phase.STARTED);
				player.Sounds.Add("ITEMSOUND_QUEST_ACCEPT");
				for (int i = 0; i < VARKA_MARKS.Length; i++)
				{
					if (hasQuestItems(player, VARKA_MARKS[i]))
					{
						qs.setCond(i + 2);
						return "31378-0" + (i + 5) + ".htm";
					}
				}
				
				qs.setCond(1);
				break;
			}
			case "31378-12.html":
			{
				if (!qs.isCond(1) || getQuestItemsCount(player, KETRA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[0])
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, KETRA_BADGE_SOLDIER, -1);
				giveItems(player, VARKA_MARKS[0], 1);
				qs.setCond(2, true);
				break;
			}
			case "31378-15.html":
			{
				if (!qs.isCond(2) || !hasQuestItems(player, VARKA_MARKS[0]) || (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[1]) || (getQuestItemsCount(player, KETRA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[1]))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, -1, KETRA_BADGE_SOLDIER, KETRA_BADGE_OFFICER, VARKA_MARKS[0]);
				giveItems(player, VARKA_MARKS[1], 1);
				qs.setCond(3, true);
				break;
			}
			case "31378-18.html":
			{
				if (!qs.isCond(3) || !hasQuestItems(player, VARKA_MARKS[1]) || (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[2]) || (getQuestItemsCount(player, KETRA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[2]) || (getQuestItemsCount(player, KETRA_BADGE_CAPTAIN) < CAPTAIN_BADGE_COUNT[2]))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, -1, KETRA_BADGE_SOLDIER, KETRA_BADGE_OFFICER, KETRA_BADGE_CAPTAIN, VARKA_MARKS[1]);
				giveItems(player, VARKA_MARKS[2], 1);
				qs.setCond(4, true);
				break;
			}
			case "31378-21.html":
			{
				if (!qs.isCond(4) || !hasQuestItems(player, VARKA_MARKS[2], VALOR_FEATHER) || (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[3]) || (getQuestItemsCount(player, KETRA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[3]) || (getQuestItemsCount(player, KETRA_BADGE_CAPTAIN) < CAPTAIN_BADGE_COUNT[3]))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, -1, KETRA_BADGE_SOLDIER, KETRA_BADGE_OFFICER, KETRA_BADGE_CAPTAIN, VALOR_FEATHER, VARKA_MARKS[2]);
				giveItems(player, VARKA_MARKS[3], 1);
				qs.setCond(5, true);
				break;
			}
			case "31378-26.html":
			{
				if (!qs.isCond(6))
				{
					return null;
				}
				
				takeItems(player, -1, VARKA_MARKS);
				takeItems(player, -1, VALOR_FEATHER, WISDOM_FEATHER);
				qs.exitQuest(true, true);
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
		if (qs.isCreated())
		{
			return (player.getLevel() >= MIN_LEVEL) ? "31378-01.htm" : "31378-02.htm";
		}
		
		if (!qs.isStarted())
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = getNoQuestMsg(player);
		switch (qs.getCond())
		{
			case 1:
			{
				htmltext = (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[0]) ? "31378-11.html" : "31378-10.html";
				break;
			}
			case 2:
			{
				htmltext = (hasQuestItems(player, VARKA_MARKS[0]) && (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[1]) && (getQuestItemsCount(player, KETRA_BADGE_OFFICER) >= OFFICER_BADGE_COUNT[1])) ? "31378-14.html" : "31378-13.html";
				break;
			}
			case 3:
			{
				htmltext = (hasQuestItems(player, VARKA_MARKS[1]) && (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[2]) && (getQuestItemsCount(player, KETRA_BADGE_OFFICER) >= OFFICER_BADGE_COUNT[2]) && (getQuestItemsCount(player, KETRA_BADGE_CAPTAIN) >= CAPTAIN_BADGE_COUNT[2])) ? "31378-17.html" : "31378-16.html";
				break;
			}
			case 4:
			{
				htmltext = (hasQuestItems(player, VARKA_MARKS[2], VALOR_FEATHER) && (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[3]) && (getQuestItemsCount(player, KETRA_BADGE_OFFICER) >= OFFICER_BADGE_COUNT[3]) && (getQuestItemsCount(player, KETRA_BADGE_CAPTAIN) >= CAPTAIN_BADGE_COUNT[3])) ? "31378-20.html" : "31378-19.html";
				break;
			}
			case 5:
			{
				if (!hasQuestItems(player, VARKA_MARKS[3]) || !hasQuestItems(player, WISDOM_FEATHER) || (getQuestItemsCount(player, KETRA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[4]) || (getQuestItemsCount(player, KETRA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[4]) || (getQuestItemsCount(player, KETRA_BADGE_CAPTAIN) < CAPTAIN_BADGE_COUNT[4]))
				{
					return "31378-22.html";
				}
				
				qs.setCond(6, true);
				takeItems(player, -1, KETRA_BADGE_SOLDIER, KETRA_BADGE_OFFICER, KETRA_BADGE_CAPTAIN, WISDOM_FEATHER, VARKA_MARKS[3]);
				giveItems(player, VARKA_MARKS[4], 1);
				htmltext = "31378-23.html";
				break;
			}
			case 6:
			{
				if (hasQuestItems(player, VARKA_MARKS[4]))
				{
					htmltext = "31378-24.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player killer, bool isSummon)
	{
		Player member = getRandomPartyMemberState(killer, Phase.STARTED);
		if (member == null)
		{
			return;
		}
		
		QuestState qs = getQuestState(member, false);
		int[] info = MOBS[npc.getId()];
		int cond = qs.getCond();
		int badgeId = info[2];
		if ((cond >= info[1]) && (cond < 6) && canGetItem(qs, badgeId) && (getRandom(1000) < info[0]))
		{
			giveItems(member, badgeId, 1);
		}
	}
	
	private bool canGetItem(QuestState qs, int itemId)
	{
		int count = 0;
		switch (itemId)
		{
			case KETRA_BADGE_SOLDIER:
			{
				count = SOLDIER_BADGE_COUNT[qs.getCond() - 1];
				break;
			}
			case KETRA_BADGE_OFFICER:
			{
				count = OFFICER_BADGE_COUNT[qs.getCond() - 1];
				break;
			}
			case KETRA_BADGE_CAPTAIN:
			{
				count = CAPTAIN_BADGE_COUNT[qs.getCond() - 1];
				break;
			}
		}
		
		return getQuestItemsCount(qs.getPlayer(), itemId) < count;
	}
}
