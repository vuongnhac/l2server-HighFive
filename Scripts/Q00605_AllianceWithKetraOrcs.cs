#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00605_AllianceWithKetraOrcs : Quest
{
	
	private const int WAHKAN = 31371;
	
	
	private const int VARKA_BADGE_SOLDIER = 7216;
	private const int VARKA_BADGE_OFFICER = 7217;
	private const int VARKA_BADGE_CAPTAIN = 7218;
	private const int VALOR_TOTEM = 7219;
	private const int WISDOM_TOTEM = 7220;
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
	static Q00605_AllianceWithKetraOrcs()
 {
		
		MOBS.Add(21350, new int[] { 500, 1, VARKA_BADGE_SOLDIER }); 
		MOBS.Add(21351, new int[] { 500, 1, VARKA_BADGE_SOLDIER }); 
		MOBS.Add(21353, new int[] { 509, 1, VARKA_BADGE_SOLDIER }); 
		MOBS.Add(21354, new int[] { 521, 1, VARKA_BADGE_SOLDIER }); 
		MOBS.Add(21355, new int[] { 519, 1, VARKA_BADGE_SOLDIER }); 
		MOBS.Add(21357, new int[] { 500, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21358, new int[] { 500, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21360, new int[] { 509, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21361, new int[] { 518, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21362, new int[] { 518, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21364, new int[] { 527, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21365, new int[] { 500, 3, VARKA_BADGE_CAPTAIN }); 
		MOBS.Add(21366, new int[] { 500, 3, VARKA_BADGE_CAPTAIN }); 
		MOBS.Add(21368, new int[] { 508, 3, VARKA_BADGE_CAPTAIN }); 
		MOBS.Add(21369, new int[] { 628, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21370, new int[] { 604, 2, VARKA_BADGE_OFFICER }); 
		MOBS.Add(21371, new int[] { 627, 3, VARKA_BADGE_CAPTAIN }); 
		MOBS.Add(21372, new int[] { 604, 3, VARKA_BADGE_CAPTAIN }); 
		MOBS.Add(21373, new int[] { 649, 3, VARKA_BADGE_CAPTAIN }); 
		MOBS.Add(21374, new int[] { 626, 3, VARKA_BADGE_CAPTAIN }); 
		MOBS.Add(21375, new int[] { 626, 3, VARKA_BADGE_CAPTAIN }); 
		
	}
	
	public Q00605_AllianceWithKetraOrcs()
	{
		Id=605;
		addStartNpc(WAHKAN);
		addTalkId(WAHKAN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(VARKA_BADGE_SOLDIER, VARKA_BADGE_OFFICER, VARKA_BADGE_CAPTAIN);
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
			case "31371-12a.html":
			case "31371-12b.html":
			case "31371-25.html":
			{
				break;
			}
			case "31371-04.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return null;
				}
				
				if (hasAtLeastOneQuestItem(player, VARKA_MARKS))
				{
					return "31371-03.htm";
				}
				
				qs.setState(Phase.STARTED);
				player.Sounds.Add("ITEMSOUND_QUEST_ACCEPT");
				for (int i = 0; i < KETRA_MARKS.Length; i++)
				{
					if (hasQuestItems(player, KETRA_MARKS[i]))
					{
						qs.setCond(i + 2);
						return "31371-0" + (i + 5) + ".htm";
					}
				}
				
				qs.setCond(1);
				break;
			}
			case "31371-12.html":
			{
				if (!qs.isCond(1) || getQuestItemsCount(player, VARKA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[0])
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, VARKA_BADGE_SOLDIER, -1);
				giveItems(player, KETRA_MARKS[0], 1);
				qs.setCond(2, true);
				break;
			}
			case "31371-15.html":
			{
				if (!qs.isCond(2) || !hasQuestItems(player, KETRA_MARKS[0]) || (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[1]) || (getQuestItemsCount(player, VARKA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[1]))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, -1, VARKA_BADGE_SOLDIER, VARKA_BADGE_OFFICER, KETRA_MARKS[0]);
				giveItems(player, KETRA_MARKS[1], 1);
				qs.setCond(3, true);
				break;
			}
			case "31371-18.html":
			{
				if (!qs.isCond(3) || !hasQuestItems(player, KETRA_MARKS[1]) || (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[2]) || (getQuestItemsCount(player, VARKA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[2]) || (getQuestItemsCount(player, VARKA_BADGE_CAPTAIN) < CAPTAIN_BADGE_COUNT[2]))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, -1, VARKA_BADGE_SOLDIER, VARKA_BADGE_OFFICER, VARKA_BADGE_CAPTAIN, KETRA_MARKS[1]);
				giveItems(player, KETRA_MARKS[2], 1);
				qs.setCond(4, true);
				break;
			}
			case "31371-21.html":
			{
				if (!qs.isCond(4) || !hasQuestItems(player, KETRA_MARKS[2], VALOR_TOTEM) || (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[3]) || (getQuestItemsCount(player, VARKA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[3]) || (getQuestItemsCount(player, VARKA_BADGE_CAPTAIN) < CAPTAIN_BADGE_COUNT[3]))
				{
					return getNoQuestMsg(player);
				}
				
				takeItems(player, -1, VARKA_BADGE_SOLDIER, VARKA_BADGE_OFFICER, VARKA_BADGE_CAPTAIN, VALOR_TOTEM, KETRA_MARKS[2]);
				giveItems(player, KETRA_MARKS[3], 1);
				qs.setCond(5, true);
				break;
			}
			case "31371-26.html":
			{
				if (!qs.isCond(6))
				{
					return null;
				}
				
				takeItems(player, -1, KETRA_MARKS);
				takeItems(player, -1, VALOR_TOTEM, WISDOM_TOTEM);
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
			return (player.getLevel() >= MIN_LEVEL) ? "31371-01.htm" : "31371-02.htm";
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
				htmltext = (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[0]) ? "31371-11.html" : "31371-10.html";
				break;
			}
			case 2:
			{
				htmltext = (hasQuestItems(player, KETRA_MARKS[0]) && (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[1]) && (getQuestItemsCount(player, VARKA_BADGE_OFFICER) >= OFFICER_BADGE_COUNT[1])) ? "31371-14.html" : "31371-13.html";
				break;
			}
			case 3:
			{
				htmltext = (hasQuestItems(player, KETRA_MARKS[1]) && (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[2]) && (getQuestItemsCount(player, VARKA_BADGE_OFFICER) >= OFFICER_BADGE_COUNT[2]) && (getQuestItemsCount(player, VARKA_BADGE_CAPTAIN) >= CAPTAIN_BADGE_COUNT[2])) ? "31371-17.html" : "31371-16.html";
				break;
			}
			case 4:
			{
				htmltext = (hasQuestItems(player, KETRA_MARKS[2], VALOR_TOTEM) && (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) >= SOLDIER_BADGE_COUNT[3]) && (getQuestItemsCount(player, VARKA_BADGE_OFFICER) >= OFFICER_BADGE_COUNT[3]) && (getQuestItemsCount(player, VARKA_BADGE_CAPTAIN) >= CAPTAIN_BADGE_COUNT[3])) ? "31371-20.html" : "31371-19.html";
				break;
			}
			case 5:
			{
				if (!hasQuestItems(player, KETRA_MARKS[3]) || !hasQuestItems(player, WISDOM_TOTEM) || (getQuestItemsCount(player, VARKA_BADGE_SOLDIER) < SOLDIER_BADGE_COUNT[4]) || (getQuestItemsCount(player, VARKA_BADGE_OFFICER) < OFFICER_BADGE_COUNT[4]) || (getQuestItemsCount(player, VARKA_BADGE_CAPTAIN) < CAPTAIN_BADGE_COUNT[4]))
				{
					return "31371-22.html";
				}
				
				qs.setCond(6, true);
				takeItems(player, -1, VARKA_BADGE_SOLDIER, VARKA_BADGE_OFFICER, VARKA_BADGE_CAPTAIN, WISDOM_TOTEM, KETRA_MARKS[3]);
				giveItems(player, KETRA_MARKS[4], 1);
				htmltext = "31371-23.html";
				break;
			}
			case 6:
			{
				if (hasQuestItems(player, KETRA_MARKS[4]))
				{
					htmltext = "31371-24.html";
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
			case VARKA_BADGE_SOLDIER:
			{
				count = SOLDIER_BADGE_COUNT[qs.getCond() - 1];
				break;
			}
			case VARKA_BADGE_OFFICER:
			{
				count = OFFICER_BADGE_COUNT[qs.getCond() - 1];
				break;
			}
			case VARKA_BADGE_CAPTAIN:
			{
				count = CAPTAIN_BADGE_COUNT[qs.getCond() - 1];
				break;
			}
		}
		
		return getQuestItemsCount(qs.getPlayer(), itemId) < count;
	}
}
