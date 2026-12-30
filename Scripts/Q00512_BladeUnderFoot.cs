#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00512_BladeUnderFoot : Quest
{
	
	private static readonly int[] WARDEN =
	{
		36403, 
		36404, 
		36405, 
		36406, 
		36407, 
		36408, 
		36409, 
		36410, 
		36411, 
	};
	
	
	private const int MIN_LEVEL = 70;
	
	
	private const int FRAGMENT_OF_THE_DUNGEON_LEADER_MARK = 9798;
	
	
	private const int KNIGHTS_EPAULETTE = 9912;
	
	
	private static readonly Dictionary<int, int[]> RAID_BOSSES = new();
	static Q00512_BladeUnderFoot()
 {
		RAID_BOSSES.Add(25563, new int[]
		{
			175,
			1443
		}); 
		RAID_BOSSES.Add(25566, new int[]
		{
			176,
			1447
		}); 
		RAID_BOSSES.Add(25569, new int[]
		{
			177,
			1450
		}); 
	}
	
	public Q00512_BladeUnderFoot()
	{
		Id=512;
		addStartNpc(WARDEN);
		addTalkId(WARDEN);
		addKillId(RAID_BOSSES.Keys.ToArray());
		registerQuestItems(FRAGMENT_OF_THE_DUNGEON_LEADER_MARK);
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
			case "36403-02.htm":
			{
				if (!qs.isCreated() || (player.getLevel() < MIN_LEVEL))
				{
					break;
				}
				
				if (!ownsThisCastle(npc, player))
				{
					htmltext = "36403-03.htm";
					break;
				}
				
				qs.startQuest();
				htmltext = evt;
				break;
			}
			case "36403-04.html":
			case "36403-05.html":
			case "36403-06.html":
			case "36403-07.html":
			case "36403-10.html":
			{
				htmltext = evt;
				break;
			}
			case "36403-11.html":
			{
				qs.exitQuest(true, true);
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
		if (qs.isCreated())
		{
			if (player.getLevel() >= MIN_LEVEL)
			{
				htmltext = ownsThisCastle(npc, player) ? "36403-01.htm" : "36403-03.htm";
			}
			else
			{
				htmltext = "36403-08.htm";
			}
		}
		else if (qs.isStarted())
		{
			if (hasQuestItems(player, FRAGMENT_OF_THE_DUNGEON_LEADER_MARK))
			{
				giveItems(player, KNIGHTS_EPAULETTE, getQuestItemsCount(player, FRAGMENT_OF_THE_DUNGEON_LEADER_MARK));
				takeItems(player, FRAGMENT_OF_THE_DUNGEON_LEADER_MARK, -1);
				htmltext = "36403-09.html";
			}
			else
			{
				htmltext = "36403-12.html";
			}
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		QuestState qs = getQuestState(player, false);
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		int[] marks = RAID_BOSSES[npc.getId()];
		Party party = player.getParty();
		if (party == null)
		{
			giveItems(player, FRAGMENT_OF_THE_DUNGEON_LEADER_MARK, marks[0]);
			player.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
			return;
		}
		
		
		List<Player> members = party.getMembers();
		int questing = 0;
		foreach (Player member in members)
		{
			QuestState memberQs = getQuestState(member, false);
			if ((memberQs != null) && memberQs.isStarted())
			{
				questing++;
			}
		}
		
		
		int itemCount = marks[1] / questing;
		foreach (Player member in members)
		{
			QuestState memberQs = getQuestState(member, false);
			if ((memberQs != null) && memberQs.isStarted() && LocationUtil.checkIfInRange(1500, npc, member, false))
			{
				giveItems(member, FRAGMENT_OF_THE_DUNGEON_LEADER_MARK, itemCount);
				member.Sounds.Add("ITEMSOUND_QUEST_MIDDLE");
			}
		}
	}
	
	
	private static bool ownsThisCastle(Npc npc, Player player)
	{
		if (npc.isMyLord(player))
		{
			return true;
		}
		
		Clan clan = player.getClan();
		if (clan == null)
		{
			return false;
		}
		
		int castleId = clan.getCastleId();
		return (castleId > 0) && (castleId == npc.getCastle().getResidenceId());
	}
}
