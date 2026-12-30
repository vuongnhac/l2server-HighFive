#nullable disable
#pragma warning disable 0162,0414,0219,0108,0649
namespace HighFiveQuests;
internal sealed class Q00509_AClansFame : Quest
{
	
	private const int VALDIS = 31331;
	
	private static readonly Dictionary<int, List<int>> REWARD_POINTS = new();
	static Q00509_AClansFame()
 {
		REWARD_POINTS.Add(1, Arrays.asList(25290, 8489, 1378)); 
		REWARD_POINTS.Add(2, Arrays.asList(25293, 8490, 1378)); 
		REWARD_POINTS.Add(3, Arrays.asList(25523, 8491, 1070)); 
		REWARD_POINTS.Add(4, Arrays.asList(25322, 8492, 782)); 
		REWARD_POINTS.Add(5, Arrays.asList(25671, 8493, 1348)); 
	}
	
	
	private const int CLAN_MIN_LEVEL = 6;
	
	public Q00509_AClansFame()
	{
		Id=509;
		addStartNpc(VALDIS);
		addTalkId(VALDIS);
		foreach (List<int> rewardPoints in REWARD_POINTS.Values)
		{
			addKillId(rewardPoints[0]);
		}
	}
	
	
	public override string onEvent(string evt, Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, false);
		if (qs == null)
		{
			return getNoQuestMsg(player);
		}
		
		switch (evt)
		{
			case "31331-0c.htm":
			{
				if (!qs.isCreated() || !player.isClanLeader() || (player.getClan().getLevel() < CLAN_MIN_LEVEL))
				{
					return null;
				}
				
				break;
			}
			case "31331-0.html":
			{
				if (qs.isCreated())
				{
					if (!player.isClanLeader() || (player.getClan().getLevel() < CLAN_MIN_LEVEL))
					{
						return null;
					}
					
					qs.startQuest();
				}
				else
				{
					qs.set("raid", "0");
				}
				break;
			}
			case "31331-1.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "1");
				player.sendPacket(new RadarControl(0, 2, 186304, -43744, -3193));
				break;
			}
			case "31331-2.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "2");
				player.sendPacket(new RadarControl(0, 2, 134672, -115600, -1216));
				break;
			}
			case "31331-3.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "3");
				player.sendPacket(new RadarControl(0, 2, 170000, -60000, -3500));
				break;
			}
			case "31331-4.html":
			{
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "4");
				player.sendPacket(new RadarControl(0, 2, 93296, -75104, -1824));
				break;
			}
			case "31331-5.html":
			{
				
				if (!canSelectRaid(qs, player))
				{
					return null;
				}
				
				qs.set("raid", "5");
				break;
			}
			case "31331-7.html":
			{
				if (!qs.isStarted())
				{
					return null;
				}
				
				qs.exitQuest(true, true);
				break;
			}
			default:
			{
				return null;
			}
		}
		
		return evt;
	}
	
	
	public override string onTalk(Npc npc, Player player)
	{
		QuestState qs = getQuestState(player, true);
		string htmltext = getNoQuestMsg(player);
		if (qs.isCreated())
		{
			htmltext = (!player.isClanLeader() || (player.getClan().getLevel() < CLAN_MIN_LEVEL)) ? "31331-0a.htm" : "31331-0b.htm";
		}
		else if (qs.isStarted())
		{
			if (!player.isClanLeader())
			{
				qs.exitQuest(true);
				return "31331-6.html";
			}
			
			int raid = qs.getInt("raid");
			List<int> rewardPoints = REWARD_POINTS[raid];
			if (rewardPoints == null)
			{
				return "31331-0.html";
			}
			
			if (!hasQuestItems(player, rewardPoints[1]))
			{
				return "31331-" + raid + "a.html";
			}
			
			htmltext = "31331-" + raid + "b.html";
			player.Sounds.Add("ITEMSOUND_QUEST_FANFARE_1");
			takeItems(player, rewardPoints[1], -1);
			
			Clan clan = player.getClan();
			int rep = rewardPoints[2];
			clan.addReputationScore(rep);
			player.sendPacket(new SystemMessage(SystemMessageId.YOU_HAVE_SUCCESSFULLY_COMPLETED_A_CLAN_QUEST_S1_POINTS_HAVE_BEEN_ADDED_TO_YOUR_CLAN_S_REPUTATION_SCORE).addInt(rep));
			clan.broadcastToOnlineMembers(new PledgeShowInfoUpdate(clan));
			qs.set("raid", "0");
		}
		
		return htmltext;
	}
	
	
	public override void onKill(Npc npc, Player player, bool isSummon)
	{
		Clan clan = player.getClan();
		if (clan == null)
		{
			return;
		}
		
		Player leader = clan.getLeader().getPlayer();
		if ((leader == null) || !leader.isInsideRadius3D(npc, 1500))
		{
			return;
		}
		
		QuestState qs = leader.getQuestState(getName());
		if ((qs == null) || !qs.isStarted())
		{
			return;
		}
		
		List<int> rewardPoints = REWARD_POINTS.GetValueOrDefault(qs.getInt("raid"));
		if ((rewardPoints == null) || (npc.getId() != rewardPoints[0]) || hasQuestItems(leader, rewardPoints[1]))
		{
			return;
		}
		
		rewardItems(leader, rewardPoints[1], 1);
		leader.Sounds.Add("ITEMSOUND_QUEST_ITEMGET");
	}
	
	
	private static bool canSelectRaid(QuestState qs, Player player)
	{
		return qs.isStarted() && player.isClanLeader() && !REWARD_POINTS.ContainsKey(qs.getInt("raid"));
	}
}
