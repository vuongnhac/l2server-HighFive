#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00617_GatherTheFlames : Quest
{
	
	private const int HILDA = 31271;
	private const int VULCAN = 31539;
	private const int ROONEY = 32049;
	
	
	private const int TORCH = 7264;
	
	
	private static readonly int[] REWARD =
	{
		6881,
		6883,
		6885,
		6887,
		6891,
		6893,
		6895,
		6897,
		6899,
		7580
	};
	
	
	private const int MIN_LEVEL = 74;
	
	
	private static readonly Dictionary<int,int> MOBS = new();
	static Q00617_GatherTheFlames()
 {
		MOBS.Add(22634, 639);
		MOBS.Add(22635, 611);
		MOBS.Add(22636, 649);
		MOBS.Add(22637, 639);
		MOBS.Add(22638, 639);
		MOBS.Add(22639, 645);
		MOBS.Add(22640, 559);
		MOBS.Add(22641, 588);
		MOBS.Add(22642, 537);
		MOBS.Add(22643, 618);
		MOBS.Add(22644, 633);
		MOBS.Add(22645, 550);
		MOBS.Add(22646, 593);
		MOBS.Add(22647, 688);
		MOBS.Add(22648, 632);
		MOBS.Add(22649, 685);
	}
	
	public Q00617_GatherTheFlames()
	{
		Id=617;
		addStartNpc(HILDA, VULCAN);
		addTalkId(ROONEY, HILDA, VULCAN);
		addKillId(MOBS.Keys.ToArray());
		registerQuestItems(TORCH);
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		string htmltext = evt;
		switch (evt)
		{
			case "31539-03.htm":
			case "31271-03.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					return getNoQuestMsg(player);
				}
				
				qs.startQuest();
				break;
			}
			case "32049-02.html":
			case "31539-04.html":
			case "31539-06.html":
			{
				break;
			}
			case "31539-07.html":
			{
				if ((getQuestItemsCount(player, TORCH) < 1000) || !qs.isStarted())
				{
					return getNoQuestMsg(player);
				}
				
				giveItems(player, getRandomEntry(REWARD), 1);
				takeItems(player, TORCH, 1000);
				break;
			}
			case "31539-08.html":
			{
				if (!qs.isStarted())
				{
					return getNoQuestMsg(player);
				}
				
				qs.exitQuest(true, true);
				break;
			}
			case "6883":
			case "6885":
			case "7580":
			case "6891":
			case "6893":
			case "6895":
			case "6897":
			case "6899":
			{
				if ((getQuestItemsCount(player, TORCH) < 1200) || !qs.isStarted())
				{
					return getNoQuestMsg(player);
				}
				
				giveItems(player, int.Parse(evt), 1);
				takeItems(player, TORCH, 1200);
				htmltext = "32049-04.html";
				break;
			}
			case "6887":
			case "6881":
			{
				if ((getQuestItemsCount(player, TORCH) < 1200) || !qs.isStarted())
				{
					return getNoQuestMsg(player);
				}
				
				giveItems(player, int.Parse(evt), 1);
				takeItems(player, TORCH, 1200);
				htmltext = "32049-03.html";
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
		switch (npc.getId())
		{
			case ROONEY:
			{
				if (qs.isStarted())
				{
					htmltext = (getQuestItemsCount(player, TORCH) >= 1200) ? "32049-02.html" : "32049-01.html";
				}
				break;
			}
			case VULCAN:
			{
				if (qs.isCreated())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "31539-01.htm" : "31539-02.htm";
				}
				else
				{
					htmltext = (getQuestItemsCount(player, TORCH) >= 1000) ? "31539-04.html" : "31539-05.html";
				}
				break;
			}
			case HILDA:
			{
				if (qs.isCreated())
				{
					htmltext = (player.getLevel() >= MIN_LEVEL) ? "31271-01.htm" : "31271-02.htm";
				}
				else
				{
					htmltext = "31271-04.html";
				}
				break;
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		
		QuestState qs = getRandomPartyMemberState(player, 1, 2, npc);
		if (qs == null)
		{
			return;
		}
		
		Player partyMember = qs.getPlayer();
		if (getRandom(1000) < MOBS[npc.getId()])
		{
			giveItems(partyMember, TORCH, 2);
		}
		else
		{
			giveItems(partyMember, TORCH, 1);
		}
		
		partyMember.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
}
